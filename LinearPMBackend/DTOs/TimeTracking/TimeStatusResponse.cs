namespace LinearPMBackend.DTOs.TimeTracking
{
    public class TimerStatusResponse
    {
        public bool HasActive { get; set; }
        public int? EntryId { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? LastHeartBeat { get; set; }
           public DateTime? LastHeartbeat { get; set; } 
        public int ElapsedSeconds { get; set; }
    }
}