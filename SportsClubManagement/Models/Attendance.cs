using System;

namespace SportsClubManagement.Models
{
    public class Attendance
    {
        public int AttendanceId { get; set; }
        public int ScheduleId { get; set; }
        public int MemberId { get; set; }
        public string MemberName { get; set; } = string.Empty;
        public string SportName { get; set; } = string.Empty;
        public DateTime SessionDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public bool IsPresent { get; set; }
        public DateTime CheckInTime { get; set; }
        public string Notes { get; set; } = string.Empty;
    }
}
