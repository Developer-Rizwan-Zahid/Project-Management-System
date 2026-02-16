
using System.ComponentModel.DataAnnotations;

namespace LinearPMBackend.Models
{
    public class TaskComment
    {
        public int Id { get; set; }

        [Required]
        public int TaskId { get; set; }
        public TaskItem? Task { get; set; } = null;

        [Required]
        public int UserId {get; set; }
        public User? User { get; set; } = null;

        [Required]
        public string Content { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}