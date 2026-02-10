using System;
using SportsClubManagement.Data;
using SportsClubManagement.Models;

namespace SportsClubManagement
{
    public class SeedData
    {
        public static void AddSampleData()
        {
            var db = new DatabaseHelper();
            
            Console.WriteLine("=== THÊM DỮ LIỆU MẪU ===\n");

            // 1. Thêm Môn tập
            Console.WriteLine("--- Thêm Môn tập ---");
            
            // Kiểm tra đã có dữ liệu chưa
            var existingSports = db.GetAllSports();
            if (existingSports.Count > 0)
            {
                Console.WriteLine($"⚠ Đã có {existingSports.Count} môn tập trong database. Bỏ qua bước thêm môn tập.");
            }
            else
            {
                var sports = new[]
                {
                    new Sport { SportName = "Bóng đá", Description = "Môn thể thao tập thể, rèn luyện sức khỏe và tinh thần đồng đội" },
                    new Sport { SportName = "Bơi lội", Description = "Môn thể thao dưới nước, tốt cho sức khỏe tim mạch" },
                    new Sport { SportName = "Cầu lông", Description = "Môn thể thao trong nhà, rèn luyện phản xạ" },
                    new Sport { SportName = "Võ thuật", Description = "Môn tự vệ, rèn luyện thể lực và tinh thần" },
                    new Sport { SportName = "Yoga", Description = "Môn thể dục thư giãn, tăng cường sức khỏe tinh thần" },
                    new Sport { SportName = "Chạy bộ", Description = "Môn thể thao cá nhân, tốt cho sức khỏe tim mạch" },
                    new Sport { SportName = "Gym", Description = "Tập luyện sức mạnh, xây dựng cơ bắp" },
                    new Sport { SportName = "Tennis", Description = "Môn thể thao quần vợt, rèn luyện thể lực" }
                };

                foreach (var sport in sports)
                {
                    try
                    {
                        db.AddSport(sport);
                        Console.WriteLine($"✓ Đã thêm: {sport.SportName}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"⚠ Bỏ qua: {sport.SportName} ({ex.Message})");
                    }
                }
            }

            // Lấy danh sách môn tập vừa thêm
            var allSports = db.GetAllSports();
            Console.WriteLine($"\n✓ Tổng cộng: {allSports.Count} môn tập\n");

            // 2. Thêm Thành viên
            Console.WriteLine("--- Thêm Thành viên ---");
            var members = new[]
            {
                new Member { FullName = "Nguyễn Văn An", DateOfBirth = new DateTime(1995, 5, 15), PhoneNumber = "0901234567", Email = "nguyenvanan@email.com", SportId = allSports[0].SportId, JoinDate = new DateTime(2024, 1, 10) },
                new Member { FullName = "Trần Thị Bình", DateOfBirth = new DateTime(1998, 8, 20), PhoneNumber = "0912345678", Email = "tranthibinh@email.com", SportId = allSports[1].SportId, JoinDate = new DateTime(2024, 1, 15) },
                new Member { FullName = "Lê Văn Cường", DateOfBirth = new DateTime(1997, 3, 10), PhoneNumber = "0923456789", Email = "levancuong@email.com", SportId = allSports[2].SportId, JoinDate = new DateTime(2024, 2, 1) },
                new Member { FullName = "Phạm Thị Dung", DateOfBirth = new DateTime(1999, 11, 25), PhoneNumber = "0934567890", Email = "phamthidung@email.com", SportId = allSports[3].SportId, JoinDate = new DateTime(2024, 2, 5) },
                new Member { FullName = "Hoàng Văn Em", DateOfBirth = new DateTime(1996, 7, 30), PhoneNumber = "0945678901", Email = "hoangvanem@email.com", SportId = allSports[4].SportId, JoinDate = new DateTime(2024, 2, 10) },
                new Member { FullName = "Võ Thị Phương", DateOfBirth = new DateTime(2000, 2, 14), PhoneNumber = "0956789012", Email = "vothiphuong@email.com", SportId = allSports[0].SportId, JoinDate = new DateTime(2024, 2, 12) },
                new Member { FullName = "Đặng Văn Giang", DateOfBirth = new DateTime(1994, 9, 8), PhoneNumber = "0967890123", Email = "dangvangiang@email.com", SportId = allSports[1].SportId, JoinDate = new DateTime(2024, 2, 15) },
                new Member { FullName = "Bùi Thị Hoa", DateOfBirth = new DateTime(2001, 4, 22), PhoneNumber = "0978901234", Email = "buithihoa@email.com", SportId = allSports[5].SportId, JoinDate = new DateTime(2024, 2, 18) },
                new Member { FullName = "Trương Văn Inh", DateOfBirth = new DateTime(1993, 12, 5), PhoneNumber = "0989012345", Email = "truongvaninh@email.com", SportId = allSports[6].SportId, JoinDate = new DateTime(2024, 2, 20) },
                new Member { FullName = "Lý Thị Kim", DateOfBirth = new DateTime(1998, 6, 18), PhoneNumber = "0990123456", Email = "lythikim@email.com", SportId = allSports[7].SportId, JoinDate = new DateTime(2024, 2, 22) },
                new Member { FullName = "Phan Văn Long", DateOfBirth = new DateTime(1996, 10, 30), PhoneNumber = "0901112233", Email = "phanvanlong@email.com", SportId = allSports[2].SportId, JoinDate = new DateTime(2024, 2, 25) },
                new Member { FullName = "Đinh Thị Mai", DateOfBirth = new DateTime(1999, 1, 12), PhoneNumber = "0912223344", Email = "dinhthimai@email.com", SportId = allSports[3].SportId, JoinDate = new DateTime(2024, 2, 28) }
            };

            foreach (var member in members)
            {
                db.AddMember(member);
                Console.WriteLine($"✓ Đã thêm: {member.FullName}");
            }

            var allMembers = db.GetAllMembers();
            Console.WriteLine($"\n✓ Tổng cộng: {allMembers.Count} thành viên\n");

            // 3. Thêm Lịch tập
            Console.WriteLine("--- Thêm Lịch tập ---");
            var today = DateTime.Now.Date;
            var schedules = new[]
            {
                // Tuần này
                new Schedule { SportId = allSports[0].SportId, SessionDate = today, StartTime = new TimeSpan(17, 0, 0), EndTime = new TimeSpan(19, 0, 0), Location = "Sân bóng A", Instructor = "HLV Nguyễn Văn A" },
                new Schedule { SportId = allSports[1].SportId, SessionDate = today, StartTime = new TimeSpan(6, 0, 0), EndTime = new TimeSpan(8, 0, 0), Location = "Bể bơi Olympic", Instructor = "HLV Trần Thị B" },
                new Schedule { SportId = allSports[2].SportId, SessionDate = today.AddDays(1), StartTime = new TimeSpan(18, 0, 0), EndTime = new TimeSpan(20, 0, 0), Location = "Nhà thi đấu C", Instructor = "HLV Lê Văn C" },
                new Schedule { SportId = allSports[3].SportId, SessionDate = today.AddDays(1), StartTime = new TimeSpan(19, 0, 0), EndTime = new TimeSpan(21, 0, 0), Location = "Phòng tập D", Instructor = "HLV Phạm Văn D" },
                new Schedule { SportId = allSports[4].SportId, SessionDate = today.AddDays(2), StartTime = new TimeSpan(7, 0, 0), EndTime = new TimeSpan(9, 0, 0), Location = "Phòng Yoga E", Instructor = "HLV Hoàng Thị E" },
                new Schedule { SportId = allSports[0].SportId, SessionDate = today.AddDays(2), StartTime = new TimeSpan(17, 0, 0), EndTime = new TimeSpan(19, 0, 0), Location = "Sân bóng A", Instructor = "HLV Nguyễn Văn A" },
                new Schedule { SportId = allSports[1].SportId, SessionDate = today.AddDays(3), StartTime = new TimeSpan(6, 0, 0), EndTime = new TimeSpan(8, 0, 0), Location = "Bể bơi Olympic", Instructor = "HLV Trần Thị B" },
                new Schedule { SportId = allSports[5].SportId, SessionDate = today.AddDays(3), StartTime = new TimeSpan(5, 30, 0), EndTime = new TimeSpan(7, 0, 0), Location = "Công viên Thống Nhất", Instructor = "HLV Võ Văn F" },
                new Schedule { SportId = allSports[6].SportId, SessionDate = today.AddDays(4), StartTime = new TimeSpan(16, 0, 0), EndTime = new TimeSpan(18, 0, 0), Location = "Phòng Gym G", Instructor = "HLV Đặng Văn G" },
                new Schedule { SportId = allSports[7].SportId, SessionDate = today.AddDays(4), StartTime = new TimeSpan(18, 30, 0), EndTime = new TimeSpan(20, 30, 0), Location = "Sân Tennis H", Instructor = "HLV Bùi Thị H" },
                new Schedule { SportId = allSports[2].SportId, SessionDate = today.AddDays(5), StartTime = new TimeSpan(18, 0, 0), EndTime = new TimeSpan(20, 0, 0), Location = "Nhà thi đấu C", Instructor = "HLV Lê Văn C" },
                new Schedule { SportId = allSports[3].SportId, SessionDate = today.AddDays(5), StartTime = new TimeSpan(19, 0, 0), EndTime = new TimeSpan(21, 0, 0), Location = "Phòng tập D", Instructor = "HLV Phạm Văn D" },
                new Schedule { SportId = allSports[4].SportId, SessionDate = today.AddDays(6), StartTime = new TimeSpan(7, 0, 0), EndTime = new TimeSpan(9, 0, 0), Location = "Phòng Yoga E", Instructor = "HLV Hoàng Thị E" },
                new Schedule { SportId = allSports[0].SportId, SessionDate = today.AddDays(6), StartTime = new TimeSpan(17, 0, 0), EndTime = new TimeSpan(19, 0, 0), Location = "Sân bóng A", Instructor = "HLV Nguyễn Văn A" },
                new Schedule { SportId = allSports[1].SportId, SessionDate = today.AddDays(6), StartTime = new TimeSpan(6, 0, 0), EndTime = new TimeSpan(8, 0, 0), Location = "Bể bơi Olympic", Instructor = "HLV Trần Thị B" }
            };

            foreach (var schedule in schedules)
            {
                db.AddSchedule(schedule);
                var sportName = allSports.Find(s => s.SportId == schedule.SportId)?.SportName ?? "";
                Console.WriteLine($"✓ Đã thêm: {sportName} - {schedule.SessionDate:dd/MM/yyyy} {schedule.StartTime}");
            }

            var allSchedules = db.GetAllSchedules();
            Console.WriteLine($"\n✓ Tổng cộng: {allSchedules.Count} lịch tập\n");

            Console.WriteLine("=== HOÀN THÀNH THÊM DỮ LIỆU MẪU ===");
            Console.WriteLine($"\n📊 Tổng kết:");
            Console.WriteLine($"   - {allSports.Count} môn tập");
            Console.WriteLine($"   - {allMembers.Count} thành viên");
            Console.WriteLine($"   - {allSchedules.Count} lịch tập");
        }
    }
}
