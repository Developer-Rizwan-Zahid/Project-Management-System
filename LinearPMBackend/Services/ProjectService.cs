using LinearPMBackend.Data;
using LinearPMBackend.DTOs.Projects;
using LinearPMBackend.Hubs;
using LinearPMBackend.Models;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace LinearPMBackend.Services
{
    public class ProjectService
    {
        private readonly AppDbContext _db;
        private readonly ActivityLogService _activity;
        private readonly IHubContext<RealtimeHub> _hub;

        public ProjectService(AppDbContext db, ActivityLogService activity, IHubContext<RealtimeHub> hub)
        {
            _db = db;
            _activity = activity;
            _hub = hub;
        }

        public async Task<ProjectResponse> CreateProjectAsync(CreateProjectRequest req)
        {
            // Validate Team exists
            var team = await _db.Teams.FindAsync(req.TeamId);
            if (team == null)
                throw new Exception("Team not found");

            // Validate Lead (User) exists
            var lead = await _db.Users.FindAsync(req.LeadId);
            if (lead == null)
                throw new Exception("Lead user not found. Please ensure the user exists.");

            // Validate Lead is a member of the team
            var isTeamMember = await _db.TeamMembers
                .AnyAsync(tm => tm.TeamId == req.TeamId && tm.UserId == req.LeadId);
            if (!isTeamMember)
                throw new Exception("Lead must be a member of the selected team");

            var project = new Project
            {
                Name = req.Name,
                Description = req.Description,
                TeamId = req.TeamId,
                LeadId = req.LeadId,
            };

            try
            {
                _db.Projects.Add(project);
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateException dbEx)
            {
                // Surface the real database error to the caller for quicker diagnosis
                var rootMessage = dbEx.InnerException?.Message ?? dbEx.Message;
                throw new Exception(rootMessage, dbEx);
            }

            // Activity log and realtime notifications (guarded to avoid blocking creation)
            try
            {
                await _activity.LogAsync(project.Id, null, null, "ProjectCreated", $"Project '{project.Name}' created");
                await PublishProjectEvent(project.Id, "ProjectUpdated", new { projectId = project.Id });
            }
            catch
            {
                // Ignore logging errors to avoid blocking core creation flow
            }

            return Map(project);
        }

        public async Task<List<ProjectResponse>> FilterProjectsAsync(int userId, string? status)
        {
            // Get all teams user is member of
            var userTeamIds = await _db.TeamMembers
                .Where(tm => tm.UserId == userId)
                .Select(tm => tm.TeamId)
                .ToListAsync();

            var query = _db.Projects
                .Where(p => userTeamIds.Contains(p.TeamId))
                .AsQueryable();

            if (status?.ToLower() == "active")
            {
                query = query.Where(p => !p.IsArchived);
            }
            else if (status?.ToLower() == "archived")
            {
                query = query.Where(p => p.IsArchived);
            }

            var list = await query
                .OrderByDescending(p => p.Createdat)
                .ToListAsync();

            return list.Select(Map).ToList();
        }

        public async Task<List<ProjectResponse>> GetProjectsByTeamAsync(int teamId)
        {
            var list = await _db.Projects
                .Where(p => p.TeamId == teamId)
                .OrderByDescending(p => p.Createdat)
                .ToListAsync();

            return list.Select(Map).ToList();
        }

        public async Task<ProjectResponse> GetProjectByIdAsync(int projectId)
        {
            var p = await _db.Projects.FindAsync(projectId)
                ?? throw new Exception("Project not found");

            return Map(p);
        }

        public async Task<ProjectResponse> UpdateProjectAsync(int projectId, UpdateProjectRequest req)
        {
            var p = await _db.Projects.FindAsync(projectId)
                ?? throw new Exception("Project not found");

            if (!string.IsNullOrWhiteSpace(req.Name))
                p.Name = req.Name;

            if (req.Description != null)
                p.Description = req.Description;

            if (req.LeadId.HasValue)
                p.LeadId = req.LeadId.Value;

            await _db.SaveChangesAsync();

            await _activity.LogAsync(p.Id, null, null, "ProjectUpdated", $"Project '{p.Name}' updated");
            await PublishProjectEvent(p.Id, "ProjectUpdated", new { projectId = p.Id });

            return Map(p);
        }

        public async Task<ProjectResponse> ArchiveProjectAsync(int projectId)
        {
            var p = await _db.Projects.FindAsync(projectId)
                ?? throw new Exception("Project not found");

            p.IsArchived = true;
            await _db.SaveChangesAsync();

            await _activity.LogAsync(p.Id, null, null, "ProjectArchived", $"Project '{p.Name}' archived");
            await PublishProjectEvent(p.Id, "ProjectUpdated", new { projectId = p.Id, archived = true });

            return Map(p);
        }

        public async Task<ProjectResponse> RestoreProjectAsync(int projectId)
        {
            var p = await _db.Projects.FindAsync(projectId)
                ?? throw new Exception("Project not found");

            p.IsArchived = false;
            await _db.SaveChangesAsync();

            await _activity.LogAsync(p.Id, null, null, "ProjectRestored", $"Project '{p.Name}' restored");
            await PublishProjectEvent(p.Id, "ProjectUpdated", new { projectId = p.Id, archived = false });

            return Map(p);
        }

        public async Task DeleteProjectAsync(int projectId)
        {
            var p = await _db.Projects.FindAsync(projectId)
                ?? throw new Exception("Project not found");

            _db.Projects.Remove(p);
            await _db.SaveChangesAsync();

            await _activity.LogAsync(p.Id, null, null, "ProjectDeleted", $"Project '{p.Name}' deleted");
            await PublishProjectEvent(p.Id, "ProjectUpdated", new { projectId = p.Id, deleted = true });
        }

        private Task PublishProjectEvent(int projectId, string eventName, object payload)
        {
            var group = $"{RealtimeHub.ProjectGroupPrefix}{projectId}";
            return _hub.Clients.Group(group).SendAsync(eventName, payload);
        }

        private ProjectResponse Map(Project p) => new ProjectResponse
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            TeamId = p.TeamId,
            LeadId = p.LeadId,
            IsArchived = p.IsArchived,
            CreatedAt = p.Createdat
        };
    }
}
