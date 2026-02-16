using LinearPMBackend.Data;
using LinearPMBackend.DTOs;
using LinearPMBackend.Models;
using Microsoft.EntityFrameworkCore;

namespace LinearPMBackend.Services
{
    public class UserService
    {
        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UserService(AppDbContext db, IWebHostEnvironment env, IHttpContextAccessor httpContextAccessor)
        {
            _db = db;
            _env = env;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<UserResponse> GetUserByIdAsync(int id)
        {
            var u = await _db.Users.FindAsync(id);
            if (u == null) throw new Exception("User not found");

            return Map(u);
        }

        public async Task<List<UserResponse>> GetUsersByTeamAsync(int teamId)
        {
            // Ensure team exists and return users who are members
            var users = await _db.TeamMembers
                .Where(tm => tm.TeamId == teamId)
                .Include(tm => tm.User)
                .Select(tm => tm.User)
                .ToListAsync();

            return users.Select(Map).ToList();
        }

        public async Task<UserResponse> UpdateUserAsync(int id, UpdateUserRequest req, int currentUserId)
        {
            if (id != currentUserId)
                throw new Exception("You can only update your own profile");

            var user = await _db.Users.FindAsync(id);
            if (user == null) throw new Exception("User not found");

            if (!string.IsNullOrWhiteSpace(req.Name)) user.Name = req.Name;
            if (req.Bio != null) user.Bio = req.Bio;

            await _db.SaveChangesAsync();

            return Map(user);
        }

        public async Task<UploadAvatarResponse> UploadAvatarAsync(int id, IFormFile file, int currentUserId, string requestScheme, string requestHost)
        {
            if (id != currentUserId)
                throw new Exception("You can only upload avatar for your own profile");

            var user = await _db.Users.FindAsync(id);
            if (user == null) throw new Exception("User not found");

            if (file == null || file.Length == 0)
                throw new Exception("Invalid file");

            // Validate file type (basic)
            var allowed = new[] { ".png", ".jpg", ".jpeg", ".webp", ".gif" };
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowed.Contains(ext)) throw new Exception("Unsupported file type");

            var avatarsDir = Path.Combine(_env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"), "avatars");
            if (!Directory.Exists(avatarsDir)) Directory.CreateDirectory(avatarsDir);

            var fileName = $"{Guid.NewGuid()}{ext}";
            var filePath = Path.Combine(avatarsDir, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // Build public URL (assuming app.UseStaticFiles and request host)
            var baseUrl = $"{requestScheme}://{requestHost}";
            var avatarUrl = $"{baseUrl}/avatars/{fileName}";

            user.AvatarUrl = avatarUrl;
            await _db.SaveChangesAsync();

            return new UploadAvatarResponse { AvatarUrl = avatarUrl };
        }

        public async Task<bool> IsMemberOfTeamAsync(int teamId, int userId)
        {
            return await _db.TeamMembers.AnyAsync(tm => tm.TeamId == teamId && tm.UserId == userId);
        }

        private UserResponse Map(User u) => new UserResponse
        {
            Id = u.Id,
            Name = u.Name,
            Email = u.Email,
            Bio = u.Bio,
            AvatarUrl = u.AvatarUrl,
            CreatedAt = u.CreatedAt
        };
    }
}
