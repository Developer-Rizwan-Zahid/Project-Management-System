using LinearPMBackend.Data;
using LinearPMBackend.DTOs;
using LinearPMBackend.Models;
using Microsoft.EntityFrameworkCore;

namespace LinearPMBackend.Services
{
    public class TeamService
    {
        private readonly AppDbContext _db;

        public TeamService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<Team> CreateTeamAsync(int ownerId, CreateTeamRequest request)
        {
            var team = new Team
            {
                Name = request.Name,
                OwnerId = ownerId
            };

            _db.Teams.Add(team);
            await _db.SaveChangesAsync();

            // Also add owner as member
            _db.TeamMembers.Add(new TeamMember
            {
                TeamId = team.Id,
                UserId = ownerId
            });

            await _db.SaveChangesAsync();

            return team;
        }

        public async Task<Team> GetTeamAsync(int teamId)
        {
            var team = await _db.Teams
                .Include(t => t.Members)
                .ThenInclude(m => m.User)
                .FirstOrDefaultAsync(t => t.Id == teamId);

            if (team == null) throw new Exception("Team not found");
            return team;
        }

        public async Task<Team> UpdateTeamAsync(int teamId, UpdateTeamRequest request)
        {
            var team = await _db.Teams.FindAsync(teamId);
            if (team == null) throw new Exception("Team not found");

            team.Name = request.Name;
            await _db.SaveChangesAsync();

            return team;
        }

        public async Task DeleteTeamAsync(int teamId)
        {
            var team = await _db.Teams.FindAsync(teamId);
            if (team == null) throw new Exception("Team not found");

            team.IsArchived = true;
            await _db.SaveChangesAsync();
        }

        public async Task<List<User>> GetTeamMembersAsync(int teamId)
        {
            return await _db.TeamMembers
                .Where(m => m.TeamId == teamId)
                .Include(m => m.User)
                .Select(m => m.User)
                .ToListAsync();
        }

        public async Task AddMemberAsync(int teamId, AddMemberRequest request)
        {
            var team = await _db.Teams.FindAsync(teamId);
            if (team == null) throw new Exception("Team not found");

            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
            if (user == null) throw new Exception("User not found");

            if (await _db.TeamMembers.AnyAsync(t => t.TeamId == teamId && t.UserId == user.Id))
                throw new Exception("User already a member");

            _db.TeamMembers.Add(new TeamMember
            {
                TeamId = teamId,
                UserId = user.Id
            });

            await _db.SaveChangesAsync();
        }

        public async Task RemoveMemberAsync(int teamId, int userId)
        {
            var member = await _db.TeamMembers
                .FirstOrDefaultAsync(m => m.TeamId == teamId && m.UserId == userId);

            if (member == null) throw new Exception("Member not found");

            _db.TeamMembers.Remove(member);
            await _db.SaveChangesAsync();
        }

        public async Task<List<Team>> GetUserTeamsAsync(int userId)
        {
            return await _db.TeamMembers
                .Where(tm => tm.UserId == userId)
                .Include(tm => tm.Team)
                .Select(tm => tm.Team)
                .Where(t => !t.IsArchived)
                .ToListAsync();
        }
    }
}
