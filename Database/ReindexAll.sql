-- Script sắp xếp lại ID từ 1 cho tất cả bảng
USE SportsClubDB;
GO

PRINT 'Bắt đầu sắp xếp lại ID...';
GO

-- 1. Reindex Members
PRINT 'Đang sắp xếp Members...';

-- Tạo bảng mapping
SELECT ROW_NUMBER() OVER (ORDER BY MemberId) AS NewId, 
       MemberId AS OldId, FullName, DateOfBirth, PhoneNumber, Email, SportId, JoinDate
INTO #TempMembers
FROM Members;

-- Cập nhật Attendance với new MemberId
UPDATE a
SET a.MemberId = t.NewId
FROM Attendance a
INNER JOIN #TempMembers t ON a.MemberId = t.OldId;

-- Xóa tất cả members
DELETE FROM Members;

-- Reset identity
DBCC CHECKIDENT ('Members', RESEED, 0);

-- Insert lại với thứ tự mới
INSERT INTO Members (FullName, DateOfBirth, PhoneNumber, Email, SportId, JoinDate)
SELECT FullName, DateOfBirth, PhoneNumber, Email, SportId, JoinDate 
FROM #TempMembers ORDER BY NewId;

-- Drop temp table
DROP TABLE #TempMembers;

PRINT 'Members: Hoàn tất!';
GO

-- 2. Reindex Schedules
PRINT 'Đang sắp xếp Schedules...';

-- Tạo bảng mapping
SELECT ROW_NUMBER() OVER (ORDER BY ScheduleId) AS NewId,
       ScheduleId AS OldId, SportId, SessionDate, StartTime, EndTime, Location, Instructor
INTO #TempSchedules
FROM Schedules;

-- Cập nhật Attendance với new ScheduleId
UPDATE a
SET a.ScheduleId = t.NewId
FROM Attendance a
INNER JOIN #TempSchedules t ON a.ScheduleId = t.OldId;

-- Xóa tất cả schedules
DELETE FROM Schedules;

-- Reset identity
DBCC CHECKIDENT ('Schedules', RESEED, 0);

-- Insert lại với thứ tự mới
INSERT INTO Schedules (SportId, SessionDate, StartTime, EndTime, Location, Instructor)
SELECT SportId, SessionDate, StartTime, EndTime, Location, Instructor
FROM #TempSchedules ORDER BY NewId;

-- Drop temp table
DROP TABLE #TempSchedules;

PRINT 'Schedules: Hoàn tất!';
GO

-- 3. Reindex Sports
PRINT 'Đang sắp xếp Sports...';

-- Tạo bảng mapping
SELECT ROW_NUMBER() OVER (ORDER BY SportId) AS NewId, SportId AS OldId, SportName, Description
INTO #TempSports
FROM Sports;

-- Cập nhật Members với new SportId
UPDATE m
SET m.SportId = t.NewId
FROM Members m
INNER JOIN #TempSports t ON m.SportId = t.OldId;

-- Cập nhật Schedules với new SportId
UPDATE s
SET s.SportId = t.NewId
FROM Schedules s
INNER JOIN #TempSports t ON s.SportId = t.OldId;

-- Xóa tất cả sports
DELETE FROM Sports;

-- Reset identity
DBCC CHECKIDENT ('Sports', RESEED, 0);

-- Insert lại với thứ tự mới
INSERT INTO Sports (SportName, Description)
SELECT SportName, Description FROM #TempSports ORDER BY NewId;

-- Drop temp table
DROP TABLE #TempSports;

PRINT 'Sports: Hoàn tất!';
GO

PRINT '';
PRINT '========================================';
PRINT 'ĐÃ SẮP XẾP LẠI TẤT CẢ ID TỪ 1!';
PRINT '========================================';
GO
