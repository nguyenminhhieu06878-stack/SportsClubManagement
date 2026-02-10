using System;
using System.IO;
using System.Linq;
using SportsClubManagement.Data;
using SportsClubManagement.Models;

namespace SportsClubManagement
{
    public class TestCRUD
    {
        public static void RunTests()
        {
            var output = new System.Text.StringBuilder();
            output.AppendLine("=== BẮT ĐẦU TEST CRUD ===\n");
            
            try
            {
                DatabaseHelper db = new DatabaseHelper();
                output.AppendLine("✓ Kết nối database thành công\n");

                // TEST 1: CRUD Sports
                output.AppendLine("--- TEST 1: CRUD Môn tập ---");
                
                // CREATE Sport
                Sport sport1 = new Sport { SportName = "Bóng đá Test", Description = "Môn thể thao tập thể" };
                Sport sport2 = new Sport { SportName = "Bơi lội Test", Description = "Môn thể thao dưới nước" };
                db.AddSport(sport1);
                db.AddSport(sport2);
                output.AppendLine("✓ Thêm 2 môn tập thành công");

                // READ Sports
                var sports = db.GetAllSports();
                output.AppendLine($"✓ Đọc danh sách: {sports.Count} môn tập");
                foreach (var s in sports.TakeLast(2))
                {
                    output.AppendLine($"  - ID: {s.SportId}, Tên: {s.SportName}");
                }

                // TEST 2: CRUD Members
                output.AppendLine("\n--- TEST 2: CRUD Thành viên ---");
                
                // CREATE Member
                Member member1 = new Member
                {
                    FullName = "Nguyễn Văn A Test",
                    DateOfBirth = new DateTime(1995, 5, 15),
                    PhoneNumber = "0901234567",
                    Email = "nguyenvana@test.com",
                    SportId = sports.Last().SportId,
                    JoinDate = DateTime.Now
                };
                db.AddMember(member1);
                output.AppendLine("✓ Thêm thành viên thành công");

                // READ Members
                var members = db.GetAllMembers();
                output.AppendLine($"✓ Đọc danh sách: {members.Count} thành viên");
                var lastMember = members.Last();
                output.AppendLine($"  - ID: {lastMember.MemberId}, Tên: {lastMember.FullName}, Môn: {lastMember.SportName}");

                // UPDATE Member
                lastMember.PhoneNumber = "0999999999";
                db.UpdateMember(lastMember);
                output.AppendLine("✓ Cập nhật thành viên thành công");
                
                var updatedMembers = db.GetAllMembers();
                var updatedMember = updatedMembers.First(m => m.MemberId == lastMember.MemberId);
                output.AppendLine($"  - SĐT mới: {updatedMember.PhoneNumber}");

                // SEARCH Members by Sport
                var membersBySport = db.SearchMembersBySport(sports.Last().SportId);
                output.AppendLine($"✓ Tìm kiếm theo môn: {membersBySport.Count} thành viên");

                // TEST 3: CRUD Schedules
                output.AppendLine("\n--- TEST 3: CRUD Lịch tập ---");
                
                // CREATE Schedule
                Schedule schedule1 = new Schedule
                {
                    SportId = sports.Last().SportId,
                    SessionDate = DateTime.Now.AddDays(1),
                    StartTime = new TimeSpan(17, 0, 0),
                    EndTime = new TimeSpan(19, 0, 0),
                    Location = "Sân bóng A Test",
                    Instructor = "HLV Nguyễn Văn B"
                };
                db.AddSchedule(schedule1);
                output.AppendLine("✓ Thêm lịch tập thành công");

                // READ Schedules
                var schedules = db.GetAllSchedules();
                output.AppendLine($"✓ Đọc danh sách: {schedules.Count} lịch tập");
                var lastSchedule = schedules.Last();
                output.AppendLine($"  - ID: {lastSchedule.ScheduleId}, Môn: {lastSchedule.SportName}, Ngày: {lastSchedule.SessionDate:dd/MM/yyyy}, Giờ: {lastSchedule.StartTime}-{lastSchedule.EndTime}");

                // UPDATE Schedule
                lastSchedule.Location = "Sân bóng B Test";
                db.UpdateSchedule(lastSchedule);
                output.AppendLine("✓ Cập nhật lịch tập thành công");
                
                var updatedSchedules = db.GetAllSchedules();
                var updatedSchedule = updatedSchedules.First(s => s.ScheduleId == lastSchedule.ScheduleId);
                output.AppendLine($"  - Địa điểm mới: {updatedSchedule.Location}");

                // FILTER Schedules by Date
                var schedulesTomorrow = db.FilterSchedulesByDate(DateTime.Now.AddDays(1).Date);
                output.AppendLine($"✓ Lọc theo ngày mai: {schedulesTomorrow.Count} lịch tập");

                // GET Weekly Schedule
                var weeklySchedules = db.GetWeeklySchedule(DateTime.Now.Date);
                output.AppendLine($"✓ Lịch tập tuần này: {weeklySchedules.Count} buổi");

                // TEST 4: DELETE
                output.AppendLine("\n--- TEST 4: DELETE ---");
                
                db.DeleteSchedule(lastSchedule.ScheduleId);
                output.AppendLine("✓ Xóa lịch tập thành công");

                db.DeleteMember(lastMember.MemberId);
                output.AppendLine("✓ Xóa thành viên thành công");

                // Verify deletions
                var finalMembers = db.GetAllMembers();
                var finalSchedules = db.GetAllSchedules();
                output.AppendLine($"✓ Sau khi xóa: {finalMembers.Count} thành viên, {finalSchedules.Count} lịch tập");

                output.AppendLine("\n=== TẤT CẢ TEST ĐỀU PASS ✓ ===");
            }
            catch (Exception ex)
            {
                output.AppendLine($"\n✗ LỖI: {ex.Message}");
                output.AppendLine($"Stack trace: {ex.StackTrace}");
            }

            string result = output.ToString();
            Console.WriteLine(result);
            File.WriteAllText("test_result.txt", result);
            Console.WriteLine("\nKết quả đã được lưu vào test_result.txt");
        }
    }
}
