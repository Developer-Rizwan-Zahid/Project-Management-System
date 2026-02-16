using LinearPMBackend.Data;
using LinearPMBackend.DTOs.Files;
using Microsoft.EntityFrameworkCore;

namespace LinearPMBackend.Services
{
    public class FileService
    {
        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;

        public FileService(AppDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        public async Task<FileAttachmentResponse> UploadAsync(int userId, UploadFileRequest request, string scheme, string host)
        {
            var file = request.File;
            if (file == null || file.Length == 0)
                throw new Exception("No file uploaded");

            var task = await _db.Tasks
                .Include(t => t.Project)
                .FirstOrDefaultAsync(t => t.Id == request.TaskId)
                ?? throw new Exception("Task not found");

            await EnsureTeamMember(task.Project.TeamId, userId);

            var storedName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var filesDir = Path.Combine(_env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"), "files");
            Directory.CreateDirectory(filesDir);
            var physicalPath = Path.Combine(filesDir, storedName);

            using (var stream = File.Create(physicalPath))
            {
                await file.CopyToAsync(stream);
            }

            var attachment = new Models.FileAttachment
            {
                TaskId = task.Id,
                UploadedById = userId,
                OriginalFileName = file.FileName,
                StoredFileName = storedName,
                ContentType = file.ContentType,
                SizeBytes = file.Length
            };

            _db.FileAttachments.Add(attachment);
            await _db.SaveChangesAsync();
            await _db.Entry(attachment).Reference(a => a.UploadedBy).LoadAsync();

            return MapToResponse(attachment, scheme, host);
        }

        public async Task<List<FileAttachmentResponse>> GetFilesForTaskAsync(int taskId, int requesterId, string scheme, string host)
        {
            var task = await _db.Tasks
                .Include(t => t.Project)
                .FirstOrDefaultAsync(t => t.Id == taskId)
                ?? throw new Exception("Task not found");

            await EnsureTeamMember(task.Project.TeamId, requesterId);

            var files = await _db.FileAttachments
                .Where(f => f.TaskId == taskId)
                .Include(f => f.UploadedBy)
                .OrderByDescending(f => f.UploadedAt)
                .ToListAsync();

            return files.Select(f => MapToResponse(f, scheme, host)).ToList();
        }

        public async Task<FileAttachmentResponse> GetMetadataAsync(int fileId, int requesterId, string scheme, string host)
        {
            var attachment = await _db.FileAttachments
                .Include(f => f.Task).ThenInclude(t => t.Project)
                .Include(f => f.UploadedBy)
                .FirstOrDefaultAsync(f => f.Id == fileId)
                ?? throw new Exception("File not found");

            await EnsureTeamMember(attachment.Task.Project.TeamId, requesterId);

            return MapToResponse(attachment, scheme, host);
        }

        public async Task<(string path, string contentType, string downloadName)> DownloadAsync(int fileId, int requesterId)
        {
            var attachment = await _db.FileAttachments
                .Include(f => f.Task).ThenInclude(t => t.Project)
                .FirstOrDefaultAsync(f => f.Id == fileId)
                ?? throw new Exception("File not found");

            await EnsureTeamMember(attachment.Task.Project.TeamId, requesterId);

            var filesDir = Path.Combine(_env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"), "files");
            var physicalPath = Path.Combine(filesDir, attachment.StoredFileName);

            if (!File.Exists(physicalPath))
                throw new Exception("File content missing on server");

            return (physicalPath, attachment.ContentType, attachment.OriginalFileName);
        }

        public async Task DeleteAsync(int fileId, int requesterId)
        {
            var attachment = await _db.FileAttachments
                .Include(f => f.Task).ThenInclude(t => t.Project)
                .FirstOrDefaultAsync(f => f.Id == fileId)
                ?? throw new Exception("File not found");

            await EnsureTeamMember(attachment.Task.Project.TeamId, requesterId);

            var filesDir = Path.Combine(_env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"), "files");
            var physicalPath = Path.Combine(filesDir, attachment.StoredFileName);

            if (File.Exists(physicalPath))
            {
                File.Delete(physicalPath);
            }

            _db.FileAttachments.Remove(attachment);
            await _db.SaveChangesAsync();
        }

        private async Task EnsureTeamMember(int teamId, int userId)
        {
            var isMember = await _db.TeamMembers.AnyAsync(tm => tm.TeamId == teamId && tm.UserId == userId);
            if (!isMember)
                throw new Exception("Not authorized");
        }

        private static FileAttachmentResponse MapToResponse(Models.FileAttachment entity, string scheme, string host) =>
            new()
            {
                Id = entity.Id,
                TaskId = entity.TaskId,
                FileName = entity.OriginalFileName,
                ContentType = entity.ContentType,
                SizeBytes = entity.SizeBytes,
                UploadedAt = entity.UploadedAt,
                UploadedBy = entity.UploadedBy?.Name ?? $"User {entity.UploadedById}",
                Url = $"{scheme}://{host}/files/{entity.StoredFileName}"
            };
    }
}

