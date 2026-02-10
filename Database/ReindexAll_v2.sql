-- Script sắp xếp lại ID từ 1 cho tất cả bảng (Version 2)
USE SportsClubDB;
GO

PRINT 'Bắt đầu sắp xếp lại ID...';
PRINT 'LƯU Ý: Tất cả dữ liệu điểm danh sẽ bị xóa!';
GO

BEGIN TRANSACTION;

-- XÓA TẤT CẢ ATTENDANCE TRƯỚC
PRINT 'Đang xóa tất cả dữ liệu điểm danh...';
DELETE FROM Attendance;
PRINT 'Đã xóa Attendance!';

-- 1. Reindex Members
PRINT 'Đang sắp xếp Members...';

-- Tạo bảng temp
SELECT ROW_NUMBER() OVER (ORDER BY MemberId) AS NewId, 
       FullName, DateOfBirth, PhoneNumber, Email, SportId, JoinDate
INTO #TempMembers
FROM Members;

-- Xóa tất cả members
DELETE FROM Members;

-- Reset identity
DBCC CHECKIDENT ('Members', RESEED, 0);

-- Insert lại với thứ tự mới
INSERT INTO Members (FullName, DateOfBirth, PhoneNumber, Email, SportId, JoinDate)
SELECT FullName, DateOfBirth, PhoneNumber, Email, SportId, JoinDate 
FROM #TempMembers ORDER BY NewId;

DROP TABLE #TempMembers;

PRINT 'Members: Hoàn tất!';

-- 2. Reindex Schedules
PRINT 'Đang sắp xếp Schedules...';

-- Tạo bảng temp
SELECT ROW_NUMBER() OVER (ORDER BY ScheduleId) AS NewId,
       SportId, SessionDate, StartTime, EndTime, Location, Instructor
INTO #TempSchedules
FROM Schedules;

-- Xóa tất cả schedules
DELETE FROM Schedules;

-- Reset identity
DBCC CHECKIDENT ('Schedules', RESEED, 0);

-- Insert lại với thứ tự mới
INSERT INTO Schedules (SportId, SessionDate, StartTime, EndTime, Location, Instructor)
SELECT SportId, SessionDate, StartTime, EndTime, Location, Instructor
FROM #TempSchedules ORDER BY NewId;

DROP TABLE #TempSchedules;

PRINT 'Schedules: Hoàn tất!';

-- 3. Reindex Sports
PRINT 'Đang sắp xếp Sports...';

-- Tạo bảng temp
SELECT ROW_NUMBER() OVER (ORDER BY SportId) AS NewId, SportName, Description
INTO #TempSports
FROM Sports;

-- Cập nhật Members để tránh lỗi foreign key (set NULL tạm thời)
UPDATE Members SET SportId = NULL;

-- Cập nhật Schedules (lưu mapping)
SELECT s.ScheduleId, sp.NewId as NewSportId
INTO #ScheduleSportMapping
FROM Schedules s
INNER JOIN Sports sp_old ON s.SportId = sp_old.SportId
INNER JOIN #TempSports sp ON sp_old.SportName = sp.SportName;

-- Xóa tất cả sports
DELETE FROM Sports;

-- Reset identity
DBCC CHECKIDENT ('Sports', RESEED, 0);

-- Insert lại với thứ tự mới
INSERT INTO Sports (SportName, Description)
SELECT SportName, Description FROM #TempSports ORDER BY NewId;

-- Cập nhật lại SportId cho Members
UPDATE m
SET m.SportId = s.SportId
FROM Members m
INNER JOIN #TempMembers tm ON m.FullName = tm.FullName
INNER JOIN #TempSports ts ON tm.SportId = ts.NewId
INNER JOIN Sports s ON ts.SportName = s.SportName;

-- Cập nhật lại SportId cho Schedules
UPDATE s
SET s.SportId = sp.SportId
FROM Schedules s
INNER JOIN #ScheduleSportMapping ssm ON s.ScheduleId = ssm.ScheduleId
INNER JOIN Sports sp ON sp.SportId = ssm.NewSportId;

DROP TABLE #TempSports;
DROP TABLE #ScheduleSportMapping;

PRINT 'Sports: Hoàn tất!';

COMMIT TRANSACTION;

PRINT '';
PRINT '========================================';
PRINT 'ĐÃ SẮP XẾP LẠI TẤT CẢ ID TỪ 1!';
PRINT 'LƯU Ý: Dữ liệu điểm danh đã bị xóa.';
PRINT '========================================';
GO
