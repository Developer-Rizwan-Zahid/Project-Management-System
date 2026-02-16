using System.Text.Json.Serialization;

namespace LinearPMBackend.Models
{
    public class TeamMember
    {
        public int Id { get; set; }

        public int TeamId { get; set; }
        [JsonIgnore]
        public Team Team { get; set; } = null!;

        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
    }
}
