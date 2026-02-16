namespace LinearPMBackend.DTOs.TimeTracking
{
    public class TimeEntryResponse
    {
        public int Id { get; set; }
        public int TaskId { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public int? DurationSeconds { get; set; }
        public bool IsActive { get; set; }
    }
}