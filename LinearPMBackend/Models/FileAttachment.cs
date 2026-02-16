using System.ComponentModel.DataAnnotations;

namespace LinearPMBackend.Models
{
    public class FileAttachment
    {
        public int Id { get; set; }

        [Required]
        public int TaskId { get; set; }
        public TaskItem Task { get; set; } = null!;

        [Required]
        public int UploadedById { get; set; }
        public User UploadedBy { get; set; } = null!;

        [Required, MaxLength(260)]
        public string OriginalFileName { get; set; } = string.Empty;

        [Required, MaxLength(260)]
        public string StoredFileName { get; set; } = string.Empty;

        [Required, MaxLength(120)]
        public string ContentType { get; set; } = string.Empty;

        public long SizeBytes { get; set; }

        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    }
}









