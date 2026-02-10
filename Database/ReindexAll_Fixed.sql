-- Script sắp xếp lại ID từ 1 cho tất cả bảng (Fixed version)
USE SportsClubDB;
GO

PRINT 'Bắt đầu sắp xếp lại ID...';
GO

-- Tắt tất cả foreign key constraints
ALTER TABLE Attendance NOCHECK CONSTRAINT ALL;
ALTER TABLE Members NOCHECK CONSTRAINT ALL;
ALTER TABLE Schedules NOCHECK CONSTRAINT ALL;
GO

-- 1. Reindex Members
PRINT 'Đang sắp xếp Members...';

BEGIN TRANSACTION;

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
TRUNCATE TABLE Members;

-- Reset identity
DBCC CHECKIDENT ('Members', RESEED, 0);

-- Insert lại với thứ tự mới
SET IDENTITY_INSERT Members ON;
INSERT INTO Members (MemberId, FullName, DateOfBirth, PhoneNumber, Email, SportId, JoinDate)
SELECT NewId, FullName, DateOfBirth, PhoneNumber, Email, SportId, JoinDate 
FROM #TempMembers ORDER BY NewId;
SET IDENTITY_INSERT Members OFF;

-- Drop temp table
DROP TABLE #TempMembers;

COMMIT TRANSACTION;

PRINT 'Members: Hoàn tất!';
GO

-- 2. Reindex Schedules
PRINT 'Đang sắp xếp Schedules...';

BEGIN TRANSACTION;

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
TRUNCATE TABLE Schedules;

-- Reset identity
DBCC CHECKIDENT ('Schedules', RESEED, 0);

-- Insert lại với thứ tự mới
SET IDENTITY_INSERT Schedules ON;
INSERT INTO Schedules (ScheduleId, SportId, SessionDate, StartTime, EndTime, Location, Instructor)
SELECT NewId, SportId, SessionDate, StartTime, EndTime, Location, Instructor
FROM #TempSchedules ORDER BY NewId;
SET IDENTITY_INSERT Schedules OFF;

-- Drop temp table
DROP TABLE #TempSchedules;

COMMIT TRANSACTION;

PRINT 'Schedules: Hoàn tất!';
GO

-- 3. Reindex Sports
PRINT 'Đang sắp xếp Sports...';

BEGIN TRANSACTION;

-- Tạo bảng mapping
SELECT ROW_NUMBER() OVER (ORDER BY SportId) AS NewId, SportId AS OldId, SportName, Description
INTO #TempSports
FROM Sports;

-- Cập nhật Members với new SportId
UPDATE m
SET m.SportId = t.NewId
FROM Members m
INNER JOIN #TempSports t ON m.SportId = t.OldId
WHERE t.OldId IS NOT NULL;

-- Cập nhật Schedules với new SportId
UPDATE s
SET s.SportId = t.NewId
FROM Schedules s
INNER JOIN #TempSports t ON s.SportId = t.OldId;

-- Xóa tất cả sports
TRUNCATE TABLE Sports;

-- Reset identity
DBCC CHECKIDENT ('Sports', RESEED, 0);

-- Insert lại với thứ tự mới
SET IDENTITY_INSERT Sports ON;
INSERT INTO Sports (SportId, SportName, Description)
SELECT NewId, SportName, Description FROM #TempSports ORDER BY NewId;
SET IDENTITY_INSERT Sports OFF;

-- Drop temp table
DROP TABLE #TempSports;

COMMIT TRANSACTION;

PRINT 'Sports: Hoàn tất!';
GO

-- Bật lại tất cả foreign key constraints
ALTER TABLE Attendance CHECK CONSTRAINT ALL;
ALTER TABLE Members CHECK CONSTRAINT ALL;
ALTER TABLE Schedules CHECK CONSTRAINT ALL;
GO

PRINT '';
PRINT '========================================';
PRINT 'ĐÃ SẮP XẾP LẠI TẤT CẢ ID TỪ 1!';
PRINT '========================================';
GO
