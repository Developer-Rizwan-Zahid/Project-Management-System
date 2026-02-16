namespace LinearPMBackend.DTOs.Projects
{
    public class CreateProjectRequest
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int TeamId { get; set; }
        public int LeadId { get; set; }
    }
}
