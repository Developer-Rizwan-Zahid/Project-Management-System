using LinearPMBackend.Data;
using LinearPMBackend.DTOs.TimeTracking;
using LinearPMBackend.Hubs;
using LinearPMBackend.Models;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace LinearPMBackend.Services
{
    public class TimeTrackingService
    {
        private readonly AppDbContext _db;
        private readonly TimeSpan _inactivityThreshold = TimeSpan.FromSeconds(60);
        private readonly ActivityLogService _activity;
        private readonly IHubContext<RealtimeHub> _hub;

        public TimeTrackingService(AppDbContext db, ActivityLogService activity, IHubContext<RealtimeHub> hub)
        {
            _db = db;
            _activity = activity;
            _hub = hub;
        }

        // Start a timer for user on a task
        public async Task<TimeEntryResponse> StartTimerAsync(int taskId, int userId)
        {
            var task = await _db.Tasks.Include(t => t.Project).FirstOrDefaultAsync(t => t.Id == taskId)
                ?? throw new Exception("Task not found");

            // Authorization: user must be member of task's team
            var isMember = await _db.TeamMembers.AnyAsync(tm => tm.TeamId == task.Project.TeamId && tm.UserId == userId);
            if (!isMember) throw new Exception("Not authorized");

            // Auto-pause any stale active timers for this user (global or for this task)
            await AutoPauseStaleTimersForUserAsync(userId);

            // Check if there's already an active entry for this task & user
            var existing = await _db.TimeEntries.FirstOrDefaultAsync(te => te.TaskId == taskId && te.UserId == userId && te.EndTime == null);
            if (existing != null)
                throw new Exception("Timer already running for this task");

            var now = DateTime.UtcNow;
            var entry = new TimeEntry
            {
                TaskId = taskId,
                UserId = userId,
                StartTime = now,
                LastHeartbeat = now,
                EndTime = null,
                DurationSeconds = null
            };

            _db.TimeEntries.Add(entry);
            await _db.SaveChangesAsync();

            var user = await _db.Users.FindAsync(userId);

            await _activity.LogAsync(task.ProjectId, task.Id, userId, "TimerStarted", "Timer started");
            await PublishTimerEvent(task.ProjectId, task.Id, "TimerUpdated", new { taskId, userId, status = "started" });

            return new TimeEntryResponse
            {
                Id = entry.Id,
                TaskId = entry.TaskId,
                UserId = entry.UserId,
                UserName = user?.Name ?? "",
                StartTime = entry.StartTime,
                EndTime = entry.EndTime,
                DurationSeconds = entry.DurationSeconds,
                IsActive = true
            };
        }

        // Pause active timer for user & task (set EndTime, Duration)
        public async Task<TimeEntryResponse> PauseTimerAsync(int taskId, int userId)
        {
            var entry = await _db.TimeEntries
                .Include(te => te.Task).ThenInclude(t => t.Project)
                .FirstOrDefaultAsync(te => te.TaskId == taskId && te.UserId == userId && te.EndTime == null);

            if (entry == null)
                throw new Exception("No active timer for this task");

            // Authorization
            var isMember = await _db.TeamMembers.AnyAsync(tm => tm.TeamId == entry.Task.Project.TeamId && tm.UserId == userId);
            if (!isMember) throw new Exception("Not authorized");

            // If last heartbeat older than threshold, auto-cap at LastHeartbeat + threshold
            var now = DateTime.UtcNow;
            DateTime actualEnd;
            if (entry.LastHeartbeat.Add(_inactivityThreshold) < now)
            {
                actualEnd = entry.LastHeartbeat.Add(_inactivityThreshold);
            }
            else
            {
                actualEnd = now;
            }

            entry.EndTime = actualEnd;
            entry.DurationSeconds = (int)Math.Max(0, (entry.EndTime.Value - entry.StartTime).TotalSeconds);

            await _db.SaveChangesAsync();

            var user = await _db.Users.FindAsync(userId);

            await _activity.LogAsync(entry.Task.ProjectId, entry.TaskId, userId, "TimerPaused", "Timer paused");
            await PublishTimerEvent(entry.Task.ProjectId, entry.TaskId, "TimerUpdated", new { taskId, userId, status = "paused" });

            return new TimeEntryResponse
            {
                Id = entry.Id,
                TaskId = entry.TaskId,
                UserId = entry.UserId,
                UserName = user?.Name ?? "",
                StartTime = entry.StartTime,
                EndTime = entry.EndTime,
                DurationSeconds = entry.DurationSeconds,
                IsActive = false
            };
        }

        // Stop is same as pause for our purposes (finalize)
        public async Task<TimeEntryResponse> StopTimerAsync(int taskId, int userId)
        {
            return await PauseTimerAsync(taskId, userId);
        }

        // Return timer status for this user on the task (auto-pause stale)
        public async Task<TimerStatusResponse> GetTimerStatusAsync(int taskId, int userId)
        {
            // Auto-pause stale timers for this user before reporting
            await AutoPauseStaleTimersForUserAsync(userId);

            var entry = await _db.TimeEntries.FirstOrDefaultAsync(te => te.TaskId == taskId && te.UserId == userId && te.EndTime == null);

            if (entry == null)
            {
                return new TimerStatusResponse
                {
                    HasActive = false,
                    EntryId = null,
                    StartTime = null,
                    LastHeartbeat = null,
                    ElapsedSeconds = 0
                };
            }

            var now = DateTime.UtcNow;
            var isStale = entry.LastHeartbeat.Add(_inactivityThreshold) < now;
            if (isStale)
            {
                entry.EndTime = entry.LastHeartbeat.Add(_inactivityThreshold);
                entry.DurationSeconds = (int)Math.Max(0, (entry.EndTime.Value - entry.StartTime).TotalSeconds);
                await _db.SaveChangesAsync();

                return new TimerStatusResponse
                {
                    HasActive = false,
                    EntryId = entry.Id,
                    StartTime = entry.StartTime,
                    LastHeartbeat = entry.LastHeartbeat,
                    ElapsedSeconds = entry.DurationSeconds ?? 0
                };
            }

            // still active
            var elapsed = (int)Math.Max(0, (now - entry.StartTime).TotalSeconds);
            return new TimerStatusResponse
            {
                HasActive = true,
                EntryId = entry.Id,
                StartTime = entry.StartTime,
                ElapsedSeconds = elapsed
            };
        }

        // Get all time entries for a task (optionally filtered by user)
        public async Task<List<TimeEntryResponse>> GetTimeEntriesAsync(int taskId, int requesterUserId, int? forUserId = null)
        {
            var task = await _db.Tasks.Include(t => t.Project).FirstOrDefaultAsync(t => t.Id == taskId)
                ?? throw new Exception("Task not found");

            // Authorization: must be team member
            var isMember = await _db.TeamMembers.AnyAsync(tm => tm.TeamId == task.Project.TeamId && tm.UserId == requesterUserId);
            if (!isMember) throw new Exception("Not authorized");

            var query = _db.TimeEntries.Where(te => te.TaskId == taskId);

            if (forUserId.HasValue) query = query.Where(te => te.UserId == forUserId.Value);

            var list = await query.Include(te => te.User).OrderByDescending(te => te.StartTime).ToListAsync();

            return list.Select(te => new TimeEntryResponse
            {
                Id = te.Id,
                TaskId = te.TaskId,
                UserId = te.UserId,
                UserName = te.User?.Name ?? "",
                StartTime = te.StartTime,
                EndTime = te.EndTime,
                DurationSeconds = te.DurationSeconds,
                IsActive = te.EndTime == null
            }).ToList();
        }

        // Optional: heartbeat to update LastHeartbeat (client should call every ~30s)
        public async Task HeartbeatAsync(int taskId, int userId)
        {
            var entry = await _db.TimeEntries.FirstOrDefaultAsync(te => te.TaskId == taskId && te.UserId == userId && te.EndTime == null);
            if (entry == null) throw new Exception("No active timer");

            entry.LastHeartbeat = DateTime.UtcNow;
            await _db.SaveChangesAsync();
        }

        // Helper: auto-pause stale active timers for the user across all tasks
        private async Task AutoPauseStaleTimersForUserAsync(int userId)
        {
            var now = DateTime.UtcNow;
            // EF cannot translate DateTime.Add in Where; pull ids then process
            var candidateIds = await _db.TimeEntries
                .Where(te => te.UserId == userId && te.EndTime == null)
                .Select(te => te.Id)
                .ToListAsync();

            if (!candidateIds.Any())
                return;

            var stale = await _db.TimeEntries
                .Include(te => te.Task).ThenInclude(t => t.Project)
                .Where(te => candidateIds.Contains(te.Id))
                .ToListAsync();

            stale = stale
                .Where(te => te.LastHeartbeat.Add(_inactivityThreshold) < now)
                .ToList();

            foreach (var entry in stale)
            {
                // Only pause if user is still member (should usually be)
                entry.EndTime = entry.LastHeartbeat.Add(_inactivityThreshold);
                entry.DurationSeconds = (int)Math.Max(0, (entry.EndTime.Value - entry.StartTime).TotalSeconds);
            }

            if (stale.Any())
                await _db.SaveChangesAsync();
        }

        private Task PublishTimerEvent(int projectId, int taskId, string eventName, object payload)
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
