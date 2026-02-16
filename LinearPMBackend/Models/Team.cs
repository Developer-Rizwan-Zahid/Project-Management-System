using System.ComponentModel.DataAnnotations;

namespace LinearPMBackend.Models
{
    public class Team
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        // Team Owner
        public int OwnerId { get; set; }
        public User Owner { get; set; } = null!;

        // Members (TeamMember → join table)
        public List<TeamMember> Members { get; set; } = new();

        public bool IsArchived { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
