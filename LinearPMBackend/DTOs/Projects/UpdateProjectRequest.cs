namespace LinearPMBackend.DTOs.Projects
{
    public class UpdateProjectRequest
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int? LeadId { get; set; }
    }
}
