using LinearPMBackend.Data;
using LinearPMBackend.DTOs.Activity;
using Microsoft.EntityFrameworkCore;

namespace LinearPMBackend.Services
{
    public class ActivityLogService
    {
        private readonly AppDbContext _db;

        public ActivityLogService(AppDbContext db)
        {
            _db = db;
        }

        public async Task LogAsync(int? projectId, int? taskId, int? actorId, string action, string? details = null, string? actorName = null)
        {
            var resolvedActorName = actorName;
            if (string.IsNullOrWhiteSpace(resolvedActorName) && actorId.HasValue)
            {
                resolvedActorName = await _db.Users
                    .Where(u => u.Id == actorId.Value)
                    .Select(u => u.Name)
                    .FirstOrDefaultAsync();
            }

            _db.ActivityLogs.Add(new Models.ActivityLog
            {
                ProjectId = projectId,
                TaskId = taskId,
                ActorId = actorId,
                ActorName = resolvedActorName ?? "System",
                Action = action,
                Details = details
            });

            await _db.SaveChangesAsync();
        }

        public async Task<List<ActivityLogResponse>> GetTaskActivityAsync(int taskId, int requesterId)
        {
            await EnsureTaskAccessAsync(taskId, requesterId);

            var list = await _db.ActivityLogs
                .Where(a => a.TaskId == taskId)
                .OrderByDescending(a => a.CreatedAt)
                .Take(200)
                .ToListAsync();

            return list.Select(Map).ToList();
        }

        public async Task<List<ActivityLogResponse>> GetProjectActivityAsync(int projectId, int requesterId)
        {
            await EnsureProjectAccessAsync(projectId, requesterId);

            var list = await _db.ActivityLogs
                .Where(a => a.ProjectId == projectId)
                .OrderByDescending(a => a.CreatedAt)
                .Take(300)
                .ToListAsync();

            return list.Select(Map).ToList();
        }

        private async Task EnsureTaskAccessAsync(int taskId, int requesterId)
        {
            var projectId = await _db.Tasks
                .Where(t => t.Id == taskId)
                .Select(t => t.ProjectId)
                .FirstOrDefaultAsync();

            if (projectId == 0)
                throw new Exception("Task not found");

            await EnsureProjectAccessAsync(projectId, requesterId);
        }

        private async Task EnsureProjectAccessAsync(int projectId, int requesterId)
        {
            var teamId = await _db.Projects
                .Where(p => p.Id == projectId)
                .Select(p => p.TeamId)
                .FirstOrDefaultAsync();

            if (teamId == 0)
                throw new Exception("Project not found");

            var isMember = await _db.TeamMembers
                .AnyAsync(tm => tm.TeamId == teamId && tm.UserId == requesterId);

            if (!isMember)
                throw new Exception("Not authorized");
        }

        private static ActivityLogResponse Map(Models.ActivityLog log) => new()
        {
            Id = log.Id,
            ProjectId = log.ProjectId,
            TaskId = log.TaskId,
            Action = log.Action,
            ActorName = log.ActorName,
            Details = log.Details,
            CreatedAt = log.CreatedAt
        };
    }
}









