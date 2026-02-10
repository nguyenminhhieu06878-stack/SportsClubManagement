using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using SportsClubManagement.Models;

namespace SportsClubManagement.Data
{
    public class DatabaseHelper
    {
        private readonly string connectionString = @"Server=(localdb)\mssqllocaldb;Database=SportsClubDB;Integrated Security=true;Trusted_Connection=True;";

        public DatabaseHelper()
        {
            try
            {
                InitializeDatabase();
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(
                    $"Lỗi khởi tạo database:\n{ex.Message}\n\nỨng dụng sẽ tiếp tục nhưng có thể không hoạt động đúng.",
                    "Cảnh báo",
                    System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Warning);
            }
        }

        private void InitializeDatabase()
        {
            try
            {
                // Thử kết nối và kiểm tra table Sports
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string checkTableQuery = "SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Sports'";
                    using (SqlCommand cmd = new SqlCommand(checkTableQuery, conn))
                    {
                        int tableCount = (int)cmd.ExecuteScalar();
                        if (tableCount == 0)
                        {
                            // Database tồn tại nhưng chưa có tables
                            CreateTables();
                        }
                    }
                }
            }
            catch
            {
                // Database chưa tồn tại, tạo mới
                CreateDatabase();
            }
        }

        private void CreateDatabase()
        {
            string masterConn = @"Server=(localdb)\mssqllocaldb;Database=master;Integrated Security=true;Trusted_Connection=True;";
            using (SqlConnection conn = new SqlConnection(masterConn))
            {
                conn.Open();
                string createDbQuery = @"
                    IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'SportsClubDB')
                    BEGIN
                        CREATE DATABASE SportsClubDB
                    END";
                using (SqlCommand cmd = new SqlCommand(createDbQuery, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }

            // Đợi database được tạo xong
            System.Threading.Thread.Sleep(1000);
            
            CreateTables();
        }

        private void CreateTables()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string createTablesQuery = @"
                    IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Sports')
                    CREATE TABLE Sports (
                        SportId INT PRIMARY KEY IDENTITY(1,1),
                        SportName NVARCHAR(100) NOT NULL,
                        Description NVARCHAR(500)
                    );

                    IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Members')
                    CREATE TABLE Members (
                        MemberId INT PRIMARY KEY IDENTITY(1,1),
                        FullName NVARCHAR(100) NOT NULL,
                        DateOfBirth DATE,
                        PhoneNumber NVARCHAR(20),
                        Email NVARCHAR(100),
                        SportId INT FOREIGN KEY REFERENCES Sports(SportId),
                        JoinDate DATE DEFAULT GETDATE()
                    );

                    IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Schedules')
                    CREATE TABLE Schedules (
                        ScheduleId INT PRIMARY KEY IDENTITY(1,1),
                        SportId INT FOREIGN KEY REFERENCES Sports(SportId),
                        SessionDate DATE NOT NULL,
                        StartTime TIME NOT NULL,
                        EndTime TIME NOT NULL,
                        Location NVARCHAR(200),
                        Instructor NVARCHAR(100)
                    );

                    IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Attendance')
                    CREATE TABLE Attendance (
                        AttendanceId INT PRIMARY KEY IDENTITY(1,1),
                        ScheduleId INT FOREIGN KEY REFERENCES Schedules(ScheduleId),
                        MemberId INT FOREIGN KEY REFERENCES Members(MemberId),
                        IsPresent BIT NOT NULL DEFAULT 1,
                        CheckInTime DATETIME DEFAULT GETDATE(),
                        Notes NVARCHAR(500)
                    );";

                using (SqlCommand cmd = new SqlCommand(createTablesQuery, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // CRUD Members
        public List<Member> GetAllMembers()
        {
            List<Member> members = new List<Member>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT m.*, s.SportName FROM Members m 
                               LEFT JOIN Sports s ON m.SportId = s.SportId";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    members.Add(new Member
                    {
                        MemberId = (int)reader["MemberId"],
                        FullName = reader["FullName"].ToString() ?? "",
                        DateOfBirth = reader["DateOfBirth"] != DBNull.Value ? (DateTime)reader["DateOfBirth"] : DateTime.Now,
                        PhoneNumber = reader["PhoneNumber"].ToString() ?? "",
                        Email = reader["Email"].ToString() ?? "",
                        SportId = reader["SportId"] != DBNull.Value ? (int)reader["SportId"] : 0,
                        SportName = reader["SportName"].ToString() ?? "",
                        JoinDate = reader["JoinDate"] != DBNull.Value ? (DateTime)reader["JoinDate"] : DateTime.Now
                    });
                }
            }
            return members;
        }

        public void AddMember(Member member)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO Members (FullName, DateOfBirth, PhoneNumber, Email, SportId, JoinDate) 
                               VALUES (@FullName, @DateOfBirth, @PhoneNumber, @Email, @SportId, @JoinDate)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@FullName", member.FullName);
                cmd.Parameters.AddWithValue("@DateOfBirth", member.DateOfBirth);
                cmd.Parameters.AddWithValue("@PhoneNumber", member.PhoneNumber);
                cmd.Parameters.AddWithValue("@Email", member.Email);
                cmd.Parameters.AddWithValue("@SportId", member.SportId);
                cmd.Parameters.AddWithValue("@JoinDate", member.JoinDate);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateMember(Member member)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"UPDATE Members SET FullName=@FullName, DateOfBirth=@DateOfBirth, 
                               PhoneNumber=@PhoneNumber, Email=@Email, SportId=@SportId 
                               WHERE MemberId=@MemberId";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MemberId", member.MemberId);
                cmd.Parameters.AddWithValue("@FullName", member.FullName);
                cmd.Parameters.AddWithValue("@DateOfBirth", member.DateOfBirth);
                cmd.Parameters.AddWithValue("@PhoneNumber", member.PhoneNumber);
                cmd.Parameters.AddWithValue("@Email", member.Email);
                cmd.Parameters.AddWithValue("@SportId", member.SportId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteMember(int memberId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // Xóa dữ liệu điểm danh trước
                        string deleteAttendance = "DELETE FROM Attendance WHERE MemberId=@MemberId";
                        using (SqlCommand cmd = new SqlCommand(deleteAttendance, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@MemberId", memberId);
                            cmd.ExecuteNonQuery();
                        }

                        // Sau đó xóa thành viên
                        string deleteMember = "DELETE FROM Members WHERE MemberId=@MemberId";
                        using (SqlCommand cmd = new SqlCommand(deleteMember, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@MemberId", memberId);
                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
            
            // KHÔNG tự động reindex vì sẽ gây lỗi foreign key với Attendance
            // Người dùng cần nhấn nút "Sắp xếp ID" thủ công khi cần
        }

        public List<Member> SearchMembersBySport(int sportId)
        {
            List<Member> members = new List<Member>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT m.*, s.SportName FROM Members m 
                               LEFT JOIN Sports s ON m.SportId = s.SportId 
                               WHERE m.SportId = @SportId";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@SportId", sportId);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    members.Add(new Member
                    {
                        MemberId = (int)reader["MemberId"],
                        FullName = reader["FullName"].ToString() ?? "",
                        DateOfBirth = (DateTime)reader["DateOfBirth"],
                        PhoneNumber = reader["PhoneNumber"].ToString() ?? "",
                        Email = reader["Email"].ToString() ?? "",
                        SportId = (int)reader["SportId"],
                        SportName = reader["SportName"].ToString() ?? "",
                        JoinDate = (DateTime)reader["JoinDate"]
                    });
                }
            }
            return members;
        }

        // CRUD Sports
        public List<Sport> GetAllSports()
        {
            List<Sport> sports = new List<Sport>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Sports";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    sports.Add(new Sport
                    {
                        SportId = (int)reader["SportId"],
                        SportName = reader["SportName"].ToString() ?? "",
                        Description = reader["Description"].ToString() ?? ""
                    });
                }
            }
            return sports;
        }

        public void AddSport(Sport sport)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                // Kiểm tra trùng tên
                string checkQuery = "SELECT COUNT(*) FROM Sports WHERE SportName = @SportName";
                SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                checkCmd.Parameters.AddWithValue("@SportName", sport.SportName);
                conn.Open();
                int count = (int)checkCmd.ExecuteScalar();
                
                if (count > 0)
                {
                    throw new Exception($"Môn tập '{sport.SportName}' đã tồn tại!");
                }
                
                string query = "INSERT INTO Sports (SportName, Description) VALUES (@SportName, @Description)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@SportName", sport.SportName);
                cmd.Parameters.AddWithValue("@Description", sport.Description);
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateSport(Sport sport)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "UPDATE Sports SET SportName=@SportName, Description=@Description WHERE SportId=@SportId";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@SportId", sport.SportId);
                cmd.Parameters.AddWithValue("@SportName", sport.SportName);
                cmd.Parameters.AddWithValue("@Description", sport.Description);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteSport(int sportId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // Cập nhật members có sport này về NULL TRƯỚC TIÊN
                        string updateMembers = "UPDATE Members SET SportId=NULL WHERE SportId=@SportId";
                        using (SqlCommand cmd = new SqlCommand(updateMembers, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@SportId", sportId);
                            cmd.ExecuteNonQuery();
                        }

                        // Xóa attendance của các schedule thuộc sport này
                        string deleteAttendance = @"DELETE FROM Attendance 
                                                   WHERE ScheduleId IN (SELECT ScheduleId FROM Schedules WHERE SportId=@SportId)";
                        using (SqlCommand cmd = new SqlCommand(deleteAttendance, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@SportId", sportId);
                            cmd.ExecuteNonQuery();
                        }

                        // Xóa schedules của sport này
                        string deleteSchedules = "DELETE FROM Schedules WHERE SportId=@SportId";
                        using (SqlCommand cmd = new SqlCommand(deleteSchedules, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@SportId", sportId);
                            cmd.ExecuteNonQuery();
                        }

                        // Xóa sport
                        string deleteSport = "DELETE FROM Sports WHERE SportId=@SportId";
                        using (SqlCommand cmd = new SqlCommand(deleteSport, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@SportId", sportId);
                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
            
            // KHÔNG tự động reindex vì có thể gây lỗi foreign key
            // Người dùng cần nhấn nút "Sắp xếp ID" thủ công khi cần
        }

        // CRUD Schedules
        public List<Schedule> GetAllSchedules()
        {
            List<Schedule> schedules = new List<Schedule>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT sc.*, s.SportName FROM Schedules sc 
                               LEFT JOIN Sports s ON sc.SportId = s.SportId";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    schedules.Add(new Schedule
                    {
                        ScheduleId = (int)reader["ScheduleId"],
                        SportId = (int)reader["SportId"],
                        SportName = reader["SportName"].ToString() ?? "",
                        SessionDate = (DateTime)reader["SessionDate"],
                        StartTime = (TimeSpan)reader["StartTime"],
                        EndTime = (TimeSpan)reader["EndTime"],
                        Location = reader["Location"].ToString() ?? "",
                        Instructor = reader["Instructor"].ToString() ?? ""
                    });
                }
            }
            return schedules;
        }

        public void AddSchedule(Schedule schedule)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO Schedules (SportId, SessionDate, StartTime, EndTime, Location, Instructor) 
                               VALUES (@SportId, @SessionDate, @StartTime, @EndTime, @Location, @Instructor)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@SportId", schedule.SportId);
                cmd.Parameters.AddWithValue("@SessionDate", schedule.SessionDate);
                cmd.Parameters.AddWithValue("@StartTime", schedule.StartTime);
                cmd.Parameters.AddWithValue("@EndTime", schedule.EndTime);
                cmd.Parameters.AddWithValue("@Location", schedule.Location);
                cmd.Parameters.AddWithValue("@Instructor", schedule.Instructor);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateSchedule(Schedule schedule)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"UPDATE Schedules SET SportId=@SportId, SessionDate=@SessionDate, 
                               StartTime=@StartTime, EndTime=@EndTime, Location=@Location, Instructor=@Instructor 
                               WHERE ScheduleId=@ScheduleId";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ScheduleId", schedule.ScheduleId);
                cmd.Parameters.AddWithValue("@SportId", schedule.SportId);
                cmd.Parameters.AddWithValue("@SessionDate", schedule.SessionDate);
                cmd.Parameters.AddWithValue("@StartTime", schedule.StartTime);
                cmd.Parameters.AddWithValue("@EndTime", schedule.EndTime);
                cmd.Parameters.AddWithValue("@Location", schedule.Location);
                cmd.Parameters.AddWithValue("@Instructor", schedule.Instructor);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteSchedule(int scheduleId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // Xóa attendance của schedule này trước
                        string deleteAttendance = "DELETE FROM Attendance WHERE ScheduleId=@ScheduleId";
                        using (SqlCommand cmd = new SqlCommand(deleteAttendance, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@ScheduleId", scheduleId);
                            cmd.ExecuteNonQuery();
                        }

                        // Sau đó xóa schedule
                        string deleteSchedule = "DELETE FROM Schedules WHERE ScheduleId=@ScheduleId";
                        using (SqlCommand cmd = new SqlCommand(deleteSchedule, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@ScheduleId", scheduleId);
                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
            
            // KHÔNG tự động reindex vì có thể gây lỗi foreign key
            // Người dùng cần nhấn nút "Sắp xếp ID" thủ công khi cần
        }

        public List<Schedule> FilterSchedulesByDate(DateTime date)
        {
            List<Schedule> schedules = new List<Schedule>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT sc.*, s.SportName FROM Schedules sc 
                               LEFT JOIN Sports s ON sc.SportId = s.SportId 
                               WHERE sc.SessionDate = @Date";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Date", date.Date);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    schedules.Add(new Schedule
                    {
                        ScheduleId = (int)reader["ScheduleId"],
                        SportId = (int)reader["SportId"],
                        SportName = reader["SportName"].ToString() ?? "",
                        SessionDate = (DateTime)reader["SessionDate"],
                        StartTime = (TimeSpan)reader["StartTime"],
                        EndTime = (TimeSpan)reader["EndTime"],
                        Location = reader["Location"].ToString() ?? "",
                        Instructor = reader["Instructor"].ToString() ?? ""
                    });
                }
            }
            return schedules;
        }

        public List<Schedule> GetWeeklySchedule(DateTime startDate)
        {
            List<Schedule> schedules = new List<Schedule>();
            DateTime endDate = startDate.AddDays(7);
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT sc.*, s.SportName FROM Schedules sc 
                               LEFT JOIN Sports s ON sc.SportId = s.SportId 
                               WHERE sc.SessionDate >= @StartDate AND sc.SessionDate < @EndDate 
                               ORDER BY sc.SessionDate, sc.StartTime";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@StartDate", startDate.Date);
                cmd.Parameters.AddWithValue("@EndDate", endDate.Date);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    schedules.Add(new Schedule
                    {
                        ScheduleId = (int)reader["ScheduleId"],
                        SportId = (int)reader["SportId"],
                        SportName = reader["SportName"].ToString() ?? "",
                        SessionDate = (DateTime)reader["SessionDate"],
                        StartTime = (TimeSpan)reader["StartTime"],
                        EndTime = (TimeSpan)reader["EndTime"],
                        Location = reader["Location"].ToString() ?? "",
                        Instructor = reader["Instructor"].ToString() ?? ""
                    });
                }
            }
            return schedules;
        }

        // REINDEX Methods - Sắp xếp lại ID sau khi xóa
        public void ReindexSports()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // Xóa tất cả dữ liệu liên quan trước
                        string deleteAttendance = "DELETE FROM Attendance";
                        using (SqlCommand cmd = new SqlCommand(deleteAttendance, conn, transaction))
                        {
                            cmd.ExecuteNonQuery();
                        }

                        string deleteSchedules = "DELETE FROM Schedules";
                        using (SqlCommand cmd = new SqlCommand(deleteSchedules, conn, transaction))
                        {
                            cmd.ExecuteNonQuery();
                        }

                        string updateMembers = "UPDATE Members SET SportId = NULL";
                        using (SqlCommand cmd = new SqlCommand(updateMembers, conn, transaction))
                        {
                            cmd.ExecuteNonQuery();
                        }

                        // Tạo bảng temp
                        string createTempTable = @"
                            SELECT ROW_NUMBER() OVER (ORDER BY SportId) AS NewId, SportName, Description
                            INTO #TempSports
                            FROM Sports";
                        using (SqlCommand cmd = new SqlCommand(createTempTable, conn, transaction))
                        {
                            cmd.ExecuteNonQuery();
                        }

                        // Xóa tất cả sports
                        string deleteOld = "DELETE FROM Sports";
                        using (SqlCommand cmd = new SqlCommand(deleteOld, conn, transaction))
                        {
                            cmd.ExecuteNonQuery();
                        }

                        // Reset identity
                        string resetIdentity = "DBCC CHECKIDENT ('Sports', RESEED, 0)";
                        using (SqlCommand cmd = new SqlCommand(resetIdentity, conn, transaction))
                        {
                            cmd.ExecuteNonQuery();
                        }

                        // Insert lại với thứ tự mới
                        string insertNew = @"
                            INSERT INTO Sports (SportName, Description)
                            SELECT SportName, Description FROM #TempSports ORDER BY NewId";
                        using (SqlCommand cmd = new SqlCommand(insertNew, conn, transaction))
                        {
                            cmd.ExecuteNonQuery();
                        }

                        // Reset identity về giá trị cuối cùng
                        string getMaxId = "SELECT ISNULL(MAX(SportId), 0) FROM Sports";
                        using (SqlCommand cmd = new SqlCommand(getMaxId, conn, transaction))
                        {
                            int maxId = (int)cmd.ExecuteScalar();
                            string reseedFinal = $"DBCC CHECKIDENT ('Sports', RESEED, {maxId})";
                            using (SqlCommand reseedCmd = new SqlCommand(reseedFinal, conn, transaction))
                            {
                                reseedCmd.ExecuteNonQuery();
                            }
                        }

                        // Drop temp table
                        string dropTemp = "DROP TABLE #TempSports";
                        using (SqlCommand cmd = new SqlCommand(dropTemp, conn, transaction))
                        {
                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public void ReindexMembers()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // Tạo bảng mapping giữa old ID và new ID
                        string createTempTable = @"
                            SELECT ROW_NUMBER() OVER (ORDER BY MemberId) AS NewId, 
                                   MemberId AS OldId, FullName, DateOfBirth, PhoneNumber, Email, SportId, JoinDate
                            INTO #TempMembers
                            FROM Members";
                        using (SqlCommand cmd = new SqlCommand(createTempTable, conn, transaction))
                        {
                            cmd.ExecuteNonQuery();
                        }

                        // Cập nhật Attendance với new MemberId
                        string updateAttendance = @"
                            UPDATE a
                            SET a.MemberId = t.NewId
                            FROM Attendance a
                            INNER JOIN #TempMembers t ON a.MemberId = t.OldId";
                        using (SqlCommand cmd = new SqlCommand(updateAttendance, conn, transaction))
                        {
                            cmd.ExecuteNonQuery();
                        }

                        // Xóa tất cả members
                        string deleteOld = "DELETE FROM Members";
                        using (SqlCommand cmd = new SqlCommand(deleteOld, conn, transaction))
                        {
                            cmd.ExecuteNonQuery();
                        }

                        // Reset identity
                        string resetIdentity = "DBCC CHECKIDENT ('Members', RESEED, 0)";
                        using (SqlCommand cmd = new SqlCommand(resetIdentity, conn, transaction))
                        {
                            cmd.ExecuteNonQuery();
                        }

                        // Insert lại với thứ tự mới
                        string insertNew = @"
                            INSERT INTO Members (FullName, DateOfBirth, PhoneNumber, Email, SportId, JoinDate)
                            SELECT FullName, DateOfBirth, PhoneNumber, Email, SportId, JoinDate 
                            FROM #TempMembers ORDER BY NewId";
                        using (SqlCommand cmd = new SqlCommand(insertNew, conn, transaction))
                        {
                            cmd.ExecuteNonQuery();
                        }

                        // Reset identity về giá trị cuối cùng
                        string getMaxId = "SELECT ISNULL(MAX(MemberId), 0) FROM Members";
                        using (SqlCommand cmd = new SqlCommand(getMaxId, conn, transaction))
                        {
                            int maxId = (int)cmd.ExecuteScalar();
                            string reseedFinal = $"DBCC CHECKIDENT ('Members', RESEED, {maxId})";
                            using (SqlCommand reseedCmd = new SqlCommand(reseedFinal, conn, transaction))
                            {
                                reseedCmd.ExecuteNonQuery();
                            }
                        }

                        // Drop temp table
                        string dropTemp = "DROP TABLE #TempMembers";
                        using (SqlCommand cmd = new SqlCommand(dropTemp, conn, transaction))
                        {
                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public void ReindexSchedules()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // Tạo bảng mapping giữa old ID và new ID
                        string createTempTable = @"
                            SELECT ROW_NUMBER() OVER (ORDER BY ScheduleId) AS NewId,
                                   ScheduleId AS OldId, SportId, SessionDate, StartTime, EndTime, Location, Instructor
                            INTO #TempSchedules
                            FROM Schedules";
                        using (SqlCommand cmd = new SqlCommand(createTempTable, conn, transaction))
                        {
                            cmd.ExecuteNonQuery();
                        }

                        // Cập nhật Attendance với new ScheduleId
                        string updateAttendance = @"
                            UPDATE a
                            SET a.ScheduleId = t.NewId
                            FROM Attendance a
                            INNER JOIN #TempSchedules t ON a.ScheduleId = t.OldId";
                        using (SqlCommand cmd = new SqlCommand(updateAttendance, conn, transaction))
                        {
                            cmd.ExecuteNonQuery();
                        }

                        // Xóa tất cả schedules
                        string deleteOld = "DELETE FROM Schedules";
                        using (SqlCommand cmd = new SqlCommand(deleteOld, conn, transaction))
                        {
                            cmd.ExecuteNonQuery();
                        }

                        // Reset identity
                        string resetIdentity = "DBCC CHECKIDENT ('Schedules', RESEED, 0)";
                        using (SqlCommand cmd = new SqlCommand(resetIdentity, conn, transaction))
                        {
                            cmd.ExecuteNonQuery();
                        }

                        // Insert lại với thứ tự mới
                        string insertNew = @"
                            INSERT INTO Schedules (SportId, SessionDate, StartTime, EndTime, Location, Instructor)
                            SELECT SportId, SessionDate, StartTime, EndTime, Location, Instructor
                            FROM #TempSchedules ORDER BY NewId";
                        using (SqlCommand cmd = new SqlCommand(insertNew, conn, transaction))
                        {
                            cmd.ExecuteNonQuery();
                        }

                        // Reset identity về giá trị cuối cùng
                        string getMaxId = "SELECT ISNULL(MAX(ScheduleId), 0) FROM Schedules";
                        using (SqlCommand cmd = new SqlCommand(getMaxId, conn, transaction))
                        {
                            int maxId = (int)cmd.ExecuteScalar();
                            string reseedFinal = $"DBCC CHECKIDENT ('Schedules', RESEED, {maxId})";
                            using (SqlCommand reseedCmd = new SqlCommand(reseedFinal, conn, transaction))
                            {
                                reseedCmd.ExecuteNonQuery();
                            }
                        }

                        // Drop temp table
                        string dropTemp = "DROP TABLE #TempSchedules";
                        using (SqlCommand cmd = new SqlCommand(dropTemp, conn, transaction))
                        {
                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        // CRUD Attendance (Điểm danh)
        public void AddAttendance(Attendance attendance)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO Attendance (ScheduleId, MemberId, IsPresent, CheckInTime, Notes) 
                               VALUES (@ScheduleId, @MemberId, @IsPresent, @CheckInTime, @Notes)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ScheduleId", attendance.ScheduleId);
                cmd.Parameters.AddWithValue("@MemberId", attendance.MemberId);
                cmd.Parameters.AddWithValue("@IsPresent", attendance.IsPresent);
                cmd.Parameters.AddWithValue("@CheckInTime", attendance.CheckInTime);
                cmd.Parameters.AddWithValue("@Notes", attendance.Notes);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<Attendance> GetAttendanceBySchedule(int scheduleId)
        {
            List<Attendance> attendances = new List<Attendance>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT a.*, m.FullName as MemberName, s.SportName, sc.SessionDate, sc.StartTime
                               FROM Attendance a
                               INNER JOIN Members m ON a.MemberId = m.MemberId
                               INNER JOIN Schedules sc ON a.ScheduleId = sc.ScheduleId
                               INNER JOIN Sports s ON sc.SportId = s.SportId
                               WHERE a.ScheduleId = @ScheduleId";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ScheduleId", scheduleId);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    attendances.Add(new Attendance
                    {
                        AttendanceId = (int)reader["AttendanceId"],
                        ScheduleId = (int)reader["ScheduleId"],
                        MemberId = (int)reader["MemberId"],
                        MemberName = reader["MemberName"].ToString() ?? "",
                        SportName = reader["SportName"].ToString() ?? "",
                        SessionDate = (DateTime)reader["SessionDate"],
                        StartTime = (TimeSpan)reader["StartTime"],
                        IsPresent = (bool)reader["IsPresent"],
                        CheckInTime = (DateTime)reader["CheckInTime"],
                        Notes = reader["Notes"].ToString() ?? ""
                    });
                }
            }
            return attendances;
        }

        public List<Attendance> GetAttendanceByMember(int memberId)
        {
            List<Attendance> attendances = new List<Attendance>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT a.*, m.FullName as MemberName, s.SportName, sc.SessionDate, sc.StartTime
                               FROM Attendance a
                               INNER JOIN Members m ON a.MemberId = m.MemberId
                               INNER JOIN Schedules sc ON a.ScheduleId = sc.ScheduleId
                               INNER JOIN Sports s ON sc.SportId = s.SportId
                               WHERE a.MemberId = @MemberId
                               ORDER BY sc.SessionDate DESC, sc.StartTime DESC";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MemberId", memberId);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    attendances.Add(new Attendance
                    {
                        AttendanceId = (int)reader["AttendanceId"],
                        ScheduleId = (int)reader["ScheduleId"],
                        MemberId = (int)reader["MemberId"],
                        MemberName = reader["MemberName"].ToString() ?? "",
                        SportName = reader["SportName"].ToString() ?? "",
                        SessionDate = (DateTime)reader["SessionDate"],
                        StartTime = (TimeSpan)reader["StartTime"],
                        IsPresent = (bool)reader["IsPresent"],
                        CheckInTime = (DateTime)reader["CheckInTime"],
                        Notes = reader["Notes"].ToString() ?? ""
                    });
                }
            }
            return attendances;
        }

        public bool CheckAttendanceExists(int scheduleId, int memberId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT COUNT(*) FROM Attendance WHERE ScheduleId = @ScheduleId AND MemberId = @MemberId";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ScheduleId", scheduleId);
                cmd.Parameters.AddWithValue("@MemberId", memberId);
                conn.Open();
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }

        public void DeleteAllAttendance()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Attendance";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
