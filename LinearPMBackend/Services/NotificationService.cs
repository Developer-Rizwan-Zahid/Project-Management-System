using LinearPMBackend.Data;
using LinearPMBackend.DTOs.Notifications;
using Microsoft.EntityFrameworkCore;

namespace LinearPMBackend.Services
{
    public class NotificationService
    {
        private readonly AppDbContext _db;

        public NotificationService(AppDbContext db)
        {
            _db = db;
        }

        public async Task NotifyAsync(int userId, string message)
        {
            _db.Notifications.Add(new Models.Notification
            {
                UserId = userId,
                Message = message
            });

            await _db.SaveChangesAsync();
        }

        public async Task<List<NotificationResponse>> GetUnreadAsync(int userId)
        {
            try
            {
                var list = await _db.Notifications
                    .Where(n => n.UserId == userId && !n.IsRead)
                    .OrderByDescending(n => n.CreatedAt)
                    .Take(100) // Limit to prevent large queries
                    .ToListAsync();

                return list.Select(Map).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting unread notifications: {ex.Message}", ex);
            }
        }

        public async Task<List<NotificationResponse>> GetAllAsync(int userId)
        {
            try
            {
                var list = await _db.Notifications
                    .Where(n => n.UserId == userId)
                    .OrderByDescending(n => n.CreatedAt)
                    .Take(100) // Limit to prevent large queries
                    .ToListAsync();

                return list.Select(Map).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting all notifications: {ex.Message}", ex);
            }
        }

        public async Task MarkReadAsync(int userId, int notificationId)
        {
            var notification = await _db.Notifications
                .FirstOrDefaultAsync(n => n.Id == notificationId && n.UserId == userId)
                ?? throw new Exception("Notification not found");

            notification.IsRead = true;
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int userId, int notificationId)
        {
            var notification = await _db.Notifications
                .FirstOrDefaultAsync(n => n.Id == notificationId && n.UserId == userId)
                ?? throw new Exception("Notification not found");

            _db.Notifications.Remove(notification);
            await _db.SaveChangesAsync();
        }

        private static NotificationResponse Map(Models.Notification n) => new()
        {
            Id = n.Id,
            Message = n.Message,
            IsRead = n.IsRead,
            CreatedAt = n.CreatedAt
        };
    }
}




