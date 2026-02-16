using LinearPMBackend.Data;
using LinearPMBackend.DTOs.Projects;
using LinearPMBackend.DTOs.Tasks;
using Microsoft.EntityFrameworkCore;

namespace LinearPMBackend.Services
{
    public class FilterService
    {
        private readonly AppDbContext _db;

        public FilterService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<TaskResponse>> FilterTasksAsync(int requesterId, string? status, string? priority, int? assigneeId, int? projectId)
        {
            var teamIds = await GetTeamIds(requesterId);

            var query = _db.Tasks
                .Include(t => t.Assignee)
                .Include(t => t.Project)
                .Where(t => teamIds.Contains(t.Project.TeamId));

            if (Enum.TryParse<Models.TaskStatus>(status, true, out var statusValue))
            {
                query = query.Where(t => t.Status == statusValue);
            }

            if (Enum.TryParse<Models.TaskPriority>(priority, true, out var priorityValue))
            {
                query = query.Where(t => t.Priority == priorityValue);
            }

            if (assigneeId.HasValue)
                query = query.Where(t => t.AssigneeId == assigneeId);

            if (projectId.HasValue)
                query = query.Where(t => t.ProjectId == projectId);

            var list = await query.OrderByDescending(t => t.CreatedAt).Take(200).ToListAsync();

            return list.Select(t => new TaskResponse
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
            }).ToList();
        }

        public async Task<List<ProjectResponse>> FilterProjectsAsync(int requesterId, string? status)
        {
            var teamIds = await GetTeamIds(requesterId);
            var query = _db.Projects.Where(p => teamIds.Contains(p.TeamId));

            if (!string.IsNullOrWhiteSpace(status))
            {
                if (status.Equals("archived", StringComparison.OrdinalIgnoreCase))
                    query = query.Where(p => p.IsArchived);
                else if (status.Equals("active", StringComparison.OrdinalIgnoreCase))
                    query = query.Where(p => !p.IsArchived);
            }

            var list = await query.OrderByDescending(p => p.Createdat).Take(200).ToListAsync();
            return list.Select(p => new ProjectResponse
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                TeamId = p.TeamId,
                LeadId = p.LeadId,
                IsArchived = p.IsArchived,
                CreatedAt = p.Createdat
            }).ToList();
        }

        private async Task<List<int>> GetTeamIds(int userId) =>
            await _db.TeamMembers
                .Where(tm => tm.UserId == userId)
                .Select(tm => tm.TeamId)
                .Distinct()
                .ToListAsync();
    }
}

