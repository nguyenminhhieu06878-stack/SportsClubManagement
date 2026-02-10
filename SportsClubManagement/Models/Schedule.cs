using System;

namespace SportsClubManagement.Models
{
    public class Schedule
    {
        public int ScheduleId { get; set; }
        public int SportId { get; set; }
        public string SportName { get; set; } = string.Empty;
        public DateTime SessionDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string Location { get; set; } = string.Empty;
        public string Instructor { get; set; } = string.Empty;
    }
}
