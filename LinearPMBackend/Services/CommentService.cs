using LinearPMBackend.Data;
using LinearPMBackend.DTOs.Comments;
using LinearPMBackend.Hubs;
using LinearPMBackend.Models;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace LinearPMBackend.Services
{
    public class CommentService
    {
        private readonly AppDbContext _db;
        private readonly ActivityLogService _activity;
        private readonly NotificationService _notifications;
        private readonly IHubContext<RealtimeHub> _hub;

        public CommentService(
            AppDbContext db,
            ActivityLogService activity,
            NotificationService notifications,
            IHubContext<RealtimeHub> hub)
        {
            _db = db;
            _activity = activity;
            _notifications = notifications;
            _hub = hub;
        }

        // Get comments for a task
        public async Task<List<CommentResponse>> GetCommentsAsync(int taskId, int requesterUserId)
        {
            var task = await _db.Tasks
                .Include(t => t.Project)
                .FirstOrDefaultAsync(t => t.Id == taskId)
                ?? throw new Exception("Task not found");

            // Check membership
            var teamId = task.Project?.TeamId ?? throw new Exception("Task missing team");

            var isMember = await _db.TeamMembers.AnyAsync(tm =>
                tm.TeamId == teamId &&
                tm.UserId == requesterUserId
            );

            if (!isMember)
                throw new Exception("Not authorized");

            var comments = await _db.TaskComments
                .Where(c => c.TaskId == taskId)
                .Include(c => c.User)
                .OrderBy(c => c.CreatedAt)
                .ToListAsync();

            return comments.Select(c => new CommentResponse
            {
                Id = c.Id,
                TaskId = c.TaskId,
                UserId = c.UserId,
                UserName = c.User?.Name ?? "Unknown",
                Content = c.Content,
                CreatedAt = c.CreatedAt,
                UpdatedAt = c.UpdatedAt
            }).ToList();
        }

        // Add comment
        public async Task<CommentResponse> AddCommentAsync(int taskId, CreateCommentRequest req, int userId)
        {
            var task = await _db.Tasks
                .Include(t => t.Project)
                .FirstOrDefaultAsync(t => t.Id == taskId)
                ?? throw new Exception("Task not found");

            // Check membership
            var teamId = task.Project?.TeamId ?? throw new Exception("Task missing team");

            var isMember = await _db.TeamMembers.AnyAsync(tm =>
                tm.TeamId == teamId &&
                tm.UserId == userId
            );

            if (!isMember)
                throw new Exception("Not authorized");

            var comment = new TaskComment
            {
                TaskId = taskId,
                UserId = userId,
                Content = req.Content
            };

            _db.TaskComments.Add(comment);
            await _db.SaveChangesAsync();

            var user = await _db.Users.FindAsync(userId) ?? throw new Exception("User not found");

            await _activity.LogAsync(task.ProjectId, task.Id, userId, "CommentAdded", "New comment added");
            await PublishCommentEvent(task.ProjectId, task.Id, "CommentAdded", new { taskId, commentId = comment.Id });

            if (task.AssigneeId.HasValue && task.AssigneeId.Value != userId)
            {
                await _notifications.NotifyAsync(task.AssigneeId.Value, $"New comment on task '{task.Title}'");
            }

            return new CommentResponse
            {
                Id = comment.Id,
                TaskId = taskId,
                UserId = userId,
                UserName = user.Name,
                Content = comment.Content,
                CreatedAt = comment.CreatedAt
            };
        }

        // Edit comment
        public async Task<CommentResponse> UpdateCommentAsync(int commentId, UpdateCommentRequest req, int requesterUserId)
        {
            var comment = await _db.TaskComments
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.Id == commentId)
                ?? throw new Exception("Comment not found");

            // Only the owner can edit
            if (comment.UserId != requesterUserId)
                throw new Exception("Only comment owner can edit");

            comment.Content = req.Content;
            comment.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();

            var projectId = await _db.Tasks
                .Where(t => t.Id == comment.TaskId)
                .Select(t => t.ProjectId)
                .FirstOrDefaultAsync();

            if (projectId == 0)
                throw new Exception("Task missing project");

            await _activity.LogAsync(projectId, comment.TaskId, requesterUserId, "CommentUpdated", "Comment edited");
            await PublishCommentEvent(projectId, comment.TaskId, "CommentUpdated", new { commentId });

            return new CommentResponse
            {
                Id = comment.Id,
                TaskId = comment.TaskId,
                UserId = comment.UserId,
                UserName = comment.User?.Name ?? "Unknown",
                Content = comment.Content,
                CreatedAt = comment.CreatedAt,
                UpdatedAt = comment.UpdatedAt
            };
        }

        // Delete comment
        public async Task DeleteCommentAsync(int commentId, int requesterUserId)
        {
            var comment = await _db.TaskComments
                .FirstOrDefaultAsync(c => c.Id == commentId)
                ?? throw new Exception("Comment not found");

            if (comment.UserId != requesterUserId)
                throw new Exception("Only comment owner can delete");

            _db.TaskComments.Remove(comment);
            await _db.SaveChangesAsync();

            var projectIdDelete = await _db.Tasks
                .Where(t => t.Id == comment.TaskId)
                .Select(t => t.ProjectId)
                .FirstOrDefaultAsync();

            if (projectIdDelete == 0)
                throw new Exception("Task missing project");

            await _activity.LogAsync(projectIdDelete, comment.TaskId, requesterUserId, "CommentDeleted", "Comment deleted");
            await PublishCommentEvent(projectIdDelete, comment.TaskId, "CommentDeleted", new { commentId });
        }

        private Task PublishCommentEvent(int? projectId, int taskId, string eventName, object payload)
        {
            var tasks = new List<Task>
            {
                _hub.Clients.Group($"{RealtimeHub.TaskGroupPrefix}{taskId}").SendAsync(eventName, payload)
            };

            if (projectId.HasValue && projectId.Value > 0)
            {
                tasks.Add(_hub.Clients.Group($"{RealtimeHub.ProjectGroupPrefix}{projectId.Value}").SendAsync(eventName, payload));
            }

            return Task.WhenAll(tasks);
        }
    }
}
