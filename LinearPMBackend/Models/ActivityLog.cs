using System.ComponentModel.DataAnnotations;

namespace LinearPMBackend.Models
{
    public class ActivityLog
    {
        public int Id { get; set; }

        public int? ProjectId { get; set; }
        public Project? Project { get; set; }

        public int? TaskId { get; set; }
        public TaskItem? Task { get; set; }

        public int? ActorId { get; set; }
        public User? Actor { get; set; }

        [Required, MaxLength(80)]
        public string Action { get; set; } = string.Empty;

        [MaxLength(512)]
        public string? Details { get; set; }

        [Required, MaxLength(120)]
        public string ActorName { get; set; } = "System";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}









