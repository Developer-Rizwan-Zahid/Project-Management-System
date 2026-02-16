using System.ComponentModel.DataAnnotations;

namespace LinearPMBackend.Models
{
    public class TimeEntry
    {
        public int Id { get; set; }

        [Required]
        public int TaskId { get; set; }
        public TaskItem Task { get; set; } = null!;

        [Required]
        public int UserId { get; set; }
        public User User { get; set; } = null!;

        // When user started/resumed this entry
        public DateTime StartTime { get; set; }

        // When user paused/stopped (nullable if running)
        public DateTime? EndTime { get; set; }

        // Duration in seconds (cached) — null until EndTime is set
        public int? DurationSeconds { get; set; }

        // Last received heartbeat / activity time — used for inactivity auto-pause
        public DateTime LastHeartbeat { get; set; }

        public bool IsActive => EndTime == null;
    }
}
