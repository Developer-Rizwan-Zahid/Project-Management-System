using LinearPMBackend.Data;
using LinearPMBackend.DTOs.Search;
using Microsoft.EntityFrameworkCore;

namespace LinearPMBackend.Services
{
    public class SearchService
    {
        private readonly AppDbContext _db;

        public SearchService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<GlobalSearchResponse> GlobalSearchAsync(string query, int userId)
        {
            var normalized = query?.Trim() ?? string.Empty;
            var teamIds = await GetTeamIds(userId);

            var tasks = await _db.Tasks
                .Where(t => teamIds.Contains(t.Project.TeamId) &&
                            (EF.Functions.ILike(t.Title, $"%{normalized}%") ||
                             EF.Functions.ILike(t.Description ?? string.Empty, $"%{normalized}%")))
                .OrderByDescending(t => t.CreatedAt)
                .Take(20)
                .Select(t => new SearchResultItem
                {
                    Type = "task",
                    Id = t.Id,
                    Title = t.Title,
                    Snippet = t.Description ?? string.Empty
                })
                .ToListAsync();

            var projects = await _db.Projects
                .Where(p => teamIds.Contains(p.TeamId) &&
                            (EF.Functions.ILike(p.Name, $"%{normalized}%") ||
                             EF.Functions.ILike(p.Description ?? string.Empty, $"%{normalized}%")))
                .OrderByDescending(p => p.Createdat)
                .Take(20)
                .Select(p => new SearchResultItem
                {
                    Type = "project",
                    Id = p.Id,
                    Title = p.Name,
                    Snippet = p.Description
                })
                .ToListAsync();

            var comments = await (from c in _db.TaskComments
                                  join t in _db.Tasks on c.TaskId equals t.Id
                                  join p in _db.Projects on t.ProjectId equals p.Id
                                  where teamIds.Contains(p.TeamId)
                                  where EF.Functions.ILike(c.Content, $"%{normalized}%")
                                  orderby c.CreatedAt descending
                                  select new SearchResultItem
                                  {
                                      Type = "comment",
                                      Id = c.Id,
                                      Title = $"Comment on Task #{c.TaskId}",
                                      Snippet = c.Content
                                  })
                .Take(20)
                .ToListAsync();

            return new GlobalSearchResponse
            {
                Tasks = tasks,
                Projects = projects,
                Comments = comments
            };
        }

        public async Task<List<SearchResultItem>> SearchTasksAsync(string query, int userId)
        {
            var normalized = query?.Trim() ?? string.Empty;
            var teamIds = await GetTeamIds(userId);

            return await _db.Tasks
                .Where(t => teamIds.Contains(t.Project.TeamId) &&
                            (EF.Functions.ILike(t.Title, $"%{normalized}%") ||
                             EF.Functions.ILike(t.Description ?? string.Empty, $"%{normalized}%")))
                .OrderByDescending(t => t.CreatedAt)
                .Take(50)
                .Select(t => new SearchResultItem
                {
                    Type = "task",
                    Id = t.Id,
                    Title = t.Title,
                    Snippet = t.Description ?? string.Empty
                })
                .ToListAsync();
        }

        public async Task<List<SearchResultItem>> SearchProjectsAsync(string query, int userId)
        {
            var normalized = query?.Trim() ?? string.Empty;
            var teamIds = await GetTeamIds(userId);

            return await _db.Projects
                .Where(p => teamIds.Contains(p.TeamId) &&
                            (EF.Functions.ILike(p.Name, $"%{normalized}%") ||
                             EF.Functions.ILike(p.Description ?? string.Empty, $"%{normalized}%")))
                .OrderByDescending(p => p.Createdat)
                .Take(50)
                .Select(p => new SearchResultItem
                {
                    Type = "project",
                    Id = p.Id,
                    Title = p.Name,
                    Snippet = p.Description
                })
                .ToListAsync();
        }

        private async Task<List<int>> GetTeamIds(int userId) =>
            await _db.TeamMembers
                .Where(tm => tm.UserId == userId)
                .Select(tm => tm.TeamId)
                .Distinct()
                .ToListAsync();
    }
}

