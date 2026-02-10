-- Script để thêm bảng Attendance vào database hiện có
USE SportsClubDB;
GO

-- Kiểm tra và tạo bảng Attendance nếu chưa có
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Attendance')
BEGIN
    CREATE TABLE Attendance (
        AttendanceId INT PRIMARY KEY IDENTITY(1,1),
        ScheduleId INT FOREIGN KEY REFERENCES Schedules(ScheduleId),
        MemberId INT FOREIGN KEY REFERENCES Members(MemberId),
        IsPresent BIT NOT NULL DEFAULT 1,
        CheckInTime DATETIME DEFAULT GETDATE(),
        Notes NVARCHAR(500)
    );
    PRINT 'Bảng Attendance đã được tạo thành công!';
END
ELSE
BEGIN
    PRINT 'Bảng Attendance đã tồn tại.';
END
GO
