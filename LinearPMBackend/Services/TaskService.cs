using LinearPMBackend.Data;
using LinearPMBackend.DTOs.Tasks;
using LinearPMBackend.Models;
using Microsoft.EntityFrameworkCore;
using ModelTaskStatus = LinearPMBackend.Models.TaskStatus;   
using LinearPMBackend.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace LinearPMBackend.Services
{
    public class TaskService
    {
        private readonly AppDbContext _db;
        private readonly ActivityLogService _activity;
        private readonly NotificationService _notifications;
        private readonly IHubContext<RealtimeHub> _hub;

        public TaskService(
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

        // Create
        public async Task<TaskResponse> CreateTaskAsync(CreateTaskRequest req, int creatorUserId)
        {
            var project = await _db.Projects.Include(p => p.Team).FirstOrDefaultAsync(p => p.Id == req.ProjectId)
                ?? throw new Exception("Project not found");

            var isMember = await _db.TeamMembers.AnyAsync(tm => tm.TeamId == project.TeamId && tm.UserId == creatorUserId);
            if (!isMember) throw new Exception("Not authorized to add task to this project");

            if (req.AssigneeId.HasValue)
            {
                var user = await _db.Users.FindAsync(req.AssigneeId.Value);
                if (user == null) throw new Exception("Assignee user not found");
            }

            if (!Enum.TryParse<TaskPriority>(req.Priority, true, out var priority))
                priority = TaskPriority.Medium;

            var task = new TaskItem
            {
                Title = req.Title,
                Description = req.Description,
                ProjectId = req.ProjectId,
                AssigneeId = req.AssigneeId,
                Priority = priority,
                Deadline = req.Deadline
            };

            _db.Tasks.Add(task);
            await _db.SaveChangesAsync();

            await _activity.LogAsync(project.Id, task.Id, creatorUserId, "TaskCreated", $"Task '{task.Title}' created");
            await PublishTaskEvent("TaskCreated", new { taskId = task.Id }, project.Id, task.Id);

            if (task.AssigneeId.HasValue && task.AssigneeId.Value != creatorUserId)
            {
                await _notifications.NotifyAsync(task.AssigneeId.Value, $"You were assigned to task '{task.Title}'");
            }

            return await MapAsync(task);
        }

        // Filter tasks
        public async Task<List<TaskResponse>> FilterTasksAsync(int userId, string? status, string? priority, int? assignee, int? projectId)
        {
            var query = _db.Tasks
                .Include(t => t.Assignee)
                .Include(t => t.Project)
                .AsQueryable();

            // Filter by project and check team membership
            if (projectId.HasValue)
            {
                var project = await _db.Projects.FirstOrDefaultAsync(p => p.Id == projectId.Value);
                if (project != null)
                {
                    var isMember = await _db.TeamMembers.AnyAsync(tm => tm.TeamId == project.TeamId && tm.UserId == userId);
                    if (!isMember) throw new Exception("Not authorized to view tasks for this project");
                    query = query.Where(t => t.ProjectId == projectId.Value);
                }
            }
            else
            {
                // Get all teams user is member of
                var userTeamIds = await _db.TeamMembers
                    .Where(tm => tm.UserId == userId)
                    .Select(tm => tm.TeamId)
                    .ToListAsync();

                var accessibleProjectIds = await _db.Projects
                    .Where(p => userTeamIds.Contains(p.TeamId))
                    .Select(p => p.Id)
                    .ToListAsync();

                query = query.Where(t => accessibleProjectIds.Contains(t.ProjectId));
            }

            // Apply filters
            if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<ModelTaskStatus>(status, true, out var statusEnum))
            {
                query = query.Where(t => t.Status == statusEnum);
            }

            if (!string.IsNullOrWhiteSpace(priority) && Enum.TryParse<TaskPriority>(priority, true, out var priorityEnum))
            {
                query = query.Where(t => t.Priority == priorityEnum);
            }

            if (assignee.HasValue)
            {
                query = query.Where(t => t.AssigneeId == assignee.Value);
            }

            // Only show non-archived tasks by default
            query = query.Where(t => !t.IsArchived);

            var tasks = await query
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();

            return (await Task.WhenAll(tasks.Select(t => MapAsync(t)))).ToList();
        }

        // Get all tasks for a project
        public async Task<List<TaskResponse>> GetTasksByProjectAsync(int projectId, int requesterUserId)
        {
            var project = await _db.Projects.FirstOrDefaultAsync(p => p.Id == projectId)
                ?? throw new Exception("Project not found");

            var isMember = await _db.TeamMembers.AnyAsync(tm => tm.TeamId == project.TeamId && tm.UserId == requesterUserId);
            if (!isMember) throw new Exception("Not authorized to view tasks for this project");

            var tasks = await _db.Tasks
                .Where(t => t.ProjectId == projectId)
                .Include(t => t.Assignee)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();

            // ⬅ FIX: Convert array -> List
            return (await Task.WhenAll(tasks.Select(t => MapAsync(t)))).ToList();
        }

        // Get single task
        public async Task<TaskResponse> GetTaskByIdAsync(int taskId, int requesterUserId)
        {
            var t = await _db.Tasks
                .Include(tt => tt.Project)
                .Include(tt => tt.Assignee)
                .FirstOrDefaultAsync(tt => tt.Id == taskId)
                ?? throw new Exception("Task not found");

            var isMember = await _db.TeamMembers.AnyAsync(tm => tm.TeamId == t.Project.TeamId && tm.UserId == requesterUserId);
            if (!isMember) throw new Exception("Not authorized to view this task");

            return await MapAsync(t);
        }

        // Update
        public async Task<TaskResponse> UpdateTaskAsync(int taskId, UpdateTaskRequest req, int requesterUserId)
        {
            var t = await _db.Tasks.Include(tt => tt.Project).FirstOrDefaultAsync(tt => tt.Id == taskId)
                ?? throw new Exception("Task not found");

            var isMember = await _db.TeamMembers.AnyAsync(tm => tm.TeamId == t.Project.TeamId && tm.UserId == requesterUserId);
            if (!isMember) throw new Exception("Not authorized to update this task");

            if (!string.IsNullOrWhiteSpace(req.Title)) t.Title = req.Title;
            if (req.Description != null) t.Description = req.Description;
            if (req.Deadline.HasValue) t.Deadline = req.Deadline;

            if (!string.IsNullOrWhiteSpace(req.Priority) && Enum.TryParse<TaskPriority>(req.Priority, true, out var pr))
                t.Priority = pr;

            await _db.SaveChangesAsync();
            await _activity.LogAsync(t.ProjectId, t.Id, requesterUserId, "TaskUpdated", $"Task '{t.Title}' updated");
            await PublishTaskEvent("TaskUpdated", new { taskId = t.Id }, t.ProjectId, t.Id);
            return await MapAsync(t);
        }

        // Change status
        public async Task<TaskResponse> ChangeStatusAsync(int taskId, ChangeStatusRequest req, int requesterUserId)
        {
            var t = await _db.Tasks.Include(tt => tt.Project).FirstOrDefaultAsync(tt => tt.Id == taskId)
                ?? throw new Exception("Task not found");

            var isMember = await _db.TeamMembers.AnyAsync(tm => tm.TeamId == t.Project.TeamId && tm.UserId == requesterUserId);
            if (!isMember) throw new Exception("Not authorized to change status");

            // ⬅ FIX: use aliased TaskStatus
            if (!Enum.TryParse<ModelTaskStatus>(req.Status, true, out var status))
                throw new Exception("Invalid status");

            t.Status = status;
            await _db.SaveChangesAsync();

            await _activity.LogAsync(t.ProjectId, t.Id, requesterUserId, "TaskStatusChanged", $"Status -> {status}");
            await PublishTaskEvent("TaskMoved", new { taskId = t.Id, status = status.ToString() }, t.ProjectId, t.Id);

            return await MapAsync(t);
        }

        // Change assignee
        public async Task<TaskResponse> ChangeAssigneeAsync(int taskId, ChangeAssigneeRequest req, int requesterUserId)
        {
            var t = await _db.Tasks.Include(tt => tt.Project).FirstOrDefaultAsync(tt => tt.Id == taskId)
                ?? throw new Exception("Task not found");

            var isMember = await _db.TeamMembers.AnyAsync(tm => tm.TeamId == t.Project.TeamId && tm.UserId == requesterUserId);
            if (!isMember) throw new Exception("Not authorized to change assignee");

            if (req.AssigneeId.HasValue)
            {
                var user = await _db.Users.FindAsync(req.AssigneeId.Value);
                if (user == null) throw new Exception("Assignee not found");

                var isAssigneeMember = await _db.TeamMembers.AnyAsync(tm => tm.TeamId == t.Project.TeamId && tm.UserId == req.AssigneeId.Value);
                if (!isAssigneeMember) throw new Exception("Assignee is not a member of the project team");
            }

            var oldAssignee = t.AssigneeId;
            t.AssigneeId = req.AssigneeId;
            await _db.SaveChangesAsync();

            await _activity.LogAsync(t.ProjectId, t.Id, requesterUserId, "TaskAssigneeChanged", $"Assignee -> {req.AssigneeId}");

            if (req.AssigneeId.HasValue && req.AssigneeId != oldAssignee)
            {
                await _notifications.NotifyAsync(req.AssigneeId.Value, $"You were assigned to task '{t.Title}'");
            }

            await PublishTaskEvent("TaskUpdated", new { taskId = t.Id, assigneeId = req.AssigneeId }, t.ProjectId, t.Id);

            return await MapAsync(t);
        }

        // Move to project
        public async Task<TaskResponse> MoveToProjectAsync(int taskId, MoveProjectRequest req, int requesterUserId)
        {
            var t = await _db.Tasks.Include(tt => tt.Project).FirstOrDefaultAsync(tt => tt.Id == taskId)
                ?? throw new Exception("Task not found");

            var isMemberSource = await _db.TeamMembers.AnyAsync(tm => tm.TeamId == t.Project.TeamId && tm.UserId == requesterUserId);
            if (!isMemberSource) throw new Exception("Not authorized to move this task");

            var destProject = await _db.Projects.Include(p => p.Team).FirstOrDefaultAsync(p => p.Id == req.ProjectId)
                ?? throw new Exception("Destination project not found");

            var isMemberDest = await _db.TeamMembers.AnyAsync(tm => tm.TeamId == destProject.TeamId && tm.UserId == requesterUserId);
            if (!isMemberDest) throw new Exception("Not authorized to move to destination project");

            t.ProjectId = req.ProjectId;
            await _db.SaveChangesAsync();

            await _activity.LogAsync(destProject.Id, t.Id, requesterUserId, "TaskMovedProject", $"Moved to project {destProject.Id}");
            await PublishTaskEvent("TaskMoved", new { taskId = t.Id, projectId = req.ProjectId }, destProject.Id, t.Id);

            return await MapAsync(t);
        }

        // Archive
        public async Task<TaskResponse> ArchiveTaskAsync(int taskId, int requesterUserId)
        {
            var t = await _db.Tasks.Include(tt => tt.Project).FirstOrDefaultAsync(tt => tt.Id == taskId)
                ?? throw new Exception("Task not found");

            var isMember = await _db.TeamMembers.AnyAsync(tm => tm.TeamId == t.Project.TeamId && tm.UserId == requesterUserId);
            if (!isMember) throw new Exception("Not authorized to archive");

            t.IsArchived = true;
            await _db.SaveChangesAsync();

            await _activity.LogAsync(t.ProjectId, t.Id, requesterUserId, "TaskArchived", $"Task '{t.Title}' archived");
            await PublishTaskEvent("TaskUpdated", new { taskId = t.Id, archived = true }, t.ProjectId, t.Id);

            return await MapAsync(t);
        }

        // Restore
        public async Task<TaskResponse> RestoreTaskAsync(int taskId, int requesterUserId)
        {
            var t = await _db.Tasks.Include(tt => tt.Project).FirstOrDefaultAsync(tt => tt.Id == taskId)
                ?? throw new Exception("Task not found");

            var isMember = await _db.TeamMembers.AnyAsync(tm => tm.TeamId == t.Project.TeamId && tm.UserId == requesterUserId);
            if (!isMember) throw new Exception("Not authorized to restore");

            t.IsArchived = false;
            await _db.SaveChangesAsync();

            await _activity.LogAsync(t.ProjectId, t.Id, requesterUserId, "TaskRestored", $"Task '{t.Title}' restored");
            await PublishTaskEvent("TaskUpdated", new { taskId = t.Id, archived = false }, t.ProjectId, t.Id);

            return await MapAsync(t);
        }

        // Delete
        public async Task DeleteTaskAsync(int taskId, int requesterUserId)
        {
            var t = await _db.Tasks.Include(tt => tt.Project).FirstOrDefaultAsync(tt => tt.Id == taskId)
                ?? throw new Exception("Task not found");

            var isMember = await _db.TeamMembers.AnyAsync(tm => tm.TeamId == t.Project.TeamId && tm.UserId == requesterUserId);
            if (!isMember) throw new Exception("Not authorized to delete task");

            _db.Tasks.Remove(t);
            await _db.SaveChangesAsync();

            await _activity.LogAsync(t.ProjectId, t.Id, requesterUserId, "TaskDeleted", $"Task '{t.Title}' deleted");
            await PublishTaskEvent("TaskUpdated", new { taskId = t.Id, deleted = true }, t.ProjectId, t.Id);
        }

        // Mapping
        private async Task<TaskResponse> MapAsync(TaskItem t)
        {
            await Task.CompletedTask;
            return new TaskResponse
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                Status = t.Status.ToString(),
                Priority = t.Priority.ToString(),
                Deadline = t.Deadline,
                AssigneeId = t.AssigneeId,
                AssigneeName = t.Assignee?.Name,
                ProjectId = t.ProjectId,
                IsArchived = t.IsArchived,
                CreatedAt = t.CreatedAt
            };
        }

        private Task PublishTaskEvent(string eventName, object payload, int projectId, int taskId)
        {
            var taskGroup = $"{RealtimeHub.TaskGroupPrefix}{taskId}";
            var projectGroup = $"{RealtimeHub.ProjectGroupPrefix}{projectId}";
            return Task.WhenAll(
                _hub.Clients.Group(taskGroup).SendAsync(eventName, payload),
                _hub.Clients.Group(projectGroup).SendAsync(eventName, payload)
            );
        }
    }
}
