-- Script đơn giản: Xóa Attendance và reindex tất cả
USE SportsClubDB;
GO

PRINT '========================================';
PRINT 'SẮP XẾP LẠI ID TỪ 1';
PRINT '========================================';
PRINT '';
PRINT 'LƯU Ý: Tất cả dữ liệu điểm danh sẽ bị xóa!';
PRINT '';
GO

-- Xóa tất cả Attendance
PRINT '1. Đang xóa dữ liệu điểm danh...';
DELETE FROM Attendance;
PRINT '   ✓ Đã xóa Attendance';
PRINT '';
GO

-- Reindex Members
PRINT '2. Đang sắp xếp Members...';

SELECT ROW_NUMBER() OVER (ORDER BY MemberId) AS NewId, 
       FullName, DateOfBirth, PhoneNumber, Email, SportId, JoinDate
INTO #TempMembers
FROM Members;

DELETE FROM Members;
DBCC CHECKIDENT ('Members', RESEED, 0);

INSERT INTO Members (FullName, DateOfBirth, PhoneNumber, Email, SportId, JoinDate)
SELECT FullName, DateOfBirth, PhoneNumber, Email, SportId, JoinDate 
FROM #TempMembers ORDER BY NewId;

DROP TABLE #TempMembers;

PRINT '   ✓ Members: 1, 2, 3...';
PRINT '';
GO

-- Reindex Schedules
PRINT '3. Đang sắp xếp Schedules...';

SELECT ROW_NUMBER() OVER (ORDER BY ScheduleId) AS NewId,
       SportId, SessionDate, StartTime, EndTime, Location, Instructor
INTO #TempSchedules
FROM Schedules;

DELETE FROM Schedules;
DBCC CHECKIDENT ('Schedules', RESEED, 0);

INSERT INTO Schedules (SportId, SessionDate, StartTime, EndTime, Location, Instructor)
SELECT SportId, SessionDate, StartTime, EndTime, Location, Instructor
FROM #TempSchedules ORDER BY NewId;

DROP TABLE #TempSchedules;

PRINT '   ✓ Schedules: 1, 2, 3...';
PRINT '';
GO

-- Reindex Sports
PRINT '4. Đang sắp xếp Sports...';

-- Lưu mapping SportId cũ và mới
SELECT s.SportId AS OldId, 
       ROW_NUMBER() OVER (ORDER BY s.SportId) AS NewId,
       s.SportName, s.Description
INTO #TempSports
FROM Sports s;

-- Cập nhật Members trước (set NULL tạm)
UPDATE Members SET SportId = NULL WHERE SportId IS NOT NULL;

-- Cập nhật Schedules với new SportId
UPDATE sch
SET sch.SportId = ts.NewId
FROM Schedules sch
INNER JOIN #TempSports ts ON sch.SportId = ts.OldId;

-- Xóa và tạo lại Sports
DELETE FROM Sports;
DBCC CHECKIDENT ('Sports', RESEED, 0);

INSERT INTO Sports (SportName, Description)
SELECT SportName, Description FROM #TempSports ORDER BY NewId;

-- Cập nhật lại Members với SportId mới
UPDATE m
SET m.SportId = s.SportId
FROM Members m
CROSS APPLY (
    SELECT TOP 1 ts.NewId
    FROM #TempSports ts
    WHERE ts.OldId = (
        SELECT TOP 1 SportId 
        FROM (VALUES 
            (1, 'Bóng đá'), (2, 'Bóng rổ'), (3, 'Cầu lông'), 
            (4, 'Tennis'), (5, 'Bơi lội'), (6, 'Yoga'),
            (7, 'Gym'), (8, 'Võ thuật'), (9, 'Chạy bộ'),
            (10, 'Bóng chuyền'), (11, 'Bóng bàn'), (12, 'Bóng đá Test')
        ) AS SportList(SportId, SportName)
        WHERE SportList.SportName = (
            SELECT SportName FROM #TempSports WHERE NewId = ts.NewId
        )
    )
) AS mapping
INNER JOIN Sports s ON s.SportId = mapping.NewId;

DROP TABLE #TempSports;

PRINT '   ✓ Sports: 1, 2, 3...';
PRINT '';
GO

PRINT '========================================';
PRINT 'HOÀN TẤT! TẤT CẢ ID ĐÃ ĐƯỢC SẮP XẾP TỪ 1';
PRINT '========================================';
GO
