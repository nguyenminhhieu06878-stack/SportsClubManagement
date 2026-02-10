using System;

namespace SportsClubManagement.Models
{
    public class Member
    {
        public int MemberId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public string PhoneNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int SportId { get; set; }
        public string SportName { get; set; } = string.Empty;
        public DateTime JoinDate { get; set; }
    }
}
