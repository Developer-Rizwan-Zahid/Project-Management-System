using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LinearPMBackend.Models
{
    public class Project
    {
        public int Id { get; set; } 

        [Required, MaxLength(200)]
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int TeamId { get; set; } 
        public Team Team { get; set; } = null!;
        public int LeadId { get; set; } 
        public User Lead { get; set; } = null!;
        public bool IsArchived { get; set; } = false;
        public DateTime Createdat { get; set; } = DateTime.UtcNow;
    }
}