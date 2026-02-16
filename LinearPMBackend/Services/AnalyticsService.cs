using LinearPMBackend.Data;
using LinearPMBackend.DTOs.Analytics;
using Microsoft.EntityFrameworkCore;

namespace LinearPMBackend.Services
{
    public class AnalyticsService
    {
        private readonly AppDbContext _db;

        public AnalyticsService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<ProjectTimeSummaryResponse> GetProjectTimeAsync(int projectId, int requesterId)
        {
            await EnsureProjectAccess(projectId, requesterId);

            var entries = await _db.TimeEntries
                .Where(te => te.Task.ProjectId == projectId)
                .Include(te => te.Task)
                .ToListAsync();

            var totalSeconds = entries.Sum(CalculateDurationSeconds);

            return new ProjectTimeSummaryResponse
            {
                ProjectId = projectId,
                TotalSeconds = totalSeconds
            };
        }

        public async Task<List<TimeBreakdownItemResponse>> GetProjectTimeByUserAsync(int projectId, int requesterId)
        {
            await EnsureProjectAccess(projectId, requesterId);

            var entries = await _db.TimeEntries
                .Where(te => te.Task.ProjectId == projectId)
                .Include(te => te.User)
                .ToListAsync();

            return entries
                .GroupBy(te => te.UserId)
                .Select(g => new TimeBreakdownItemResponse
                {
                    ReferenceId = g.Key,
                    Label = g.First().User?.Name ?? $"User {g.Key}",
                    TotalSeconds = g.Sum(CalculateDurationSeconds)
                })
                .OrderByDescending(x => x.TotalSeconds)
                .ToList();
        }

        public async Task<List<TimeBreakdownItemResponse>> GetProjectTimeByTaskAsync(int projectId, int requesterId)
        {
            await EnsureProjectAccess(projectId, requesterId);

            var entries = await _db.TimeEntries
                .Where(te => te.Task.ProjectId == projectId)
                .Include(te => te.Task)
                .ToListAsync();

            return entries
                .GroupBy(te => te.TaskId)
                .Select(g => new TimeBreakdownItemResponse
                {
                    ReferenceId = g.Key,
                    Label = g.First().Task?.Title ?? $"Task {g.Key}",
                    TotalSeconds = g.Sum(CalculateDurationSeconds)
                })
                .OrderByDescending(x => x.TotalSeconds)
                .ToList();
        }

        private static long CalculateDurationSeconds(Models.TimeEntry entry)
        {
            if (entry.DurationSeconds.HasValue)
                return entry.DurationSeconds.Value;

            if (entry.EndTime.HasValue)
                return (long)Math.Max(0, (entry.EndTime.Value - entry.StartTime).TotalSeconds);

            return (long)Math.Max(0, (DateTime.UtcNow - entry.StartTime).TotalSeconds);
        }

        private async Task EnsureProjectAccess(int projectId, int requesterId)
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
    }
}









