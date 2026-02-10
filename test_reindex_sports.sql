USE SportsClubDB;
GO

BEGIN TRANSACTION;

-- Tạo bảng mapping
SELECT ROW_NUMBER() OVER (ORDER BY SportId) AS NewId, SportId AS OldId, SportName, Description
INTO #TempSports
FROM Sports;

SELECT * FROM #TempSports;

-- Cập nhật Members
UPDATE m
SET m.SportId = t.NewId
FROM Members m
INNER JOIN #TempSports t ON m.SportId = t.OldId;

-- Cập nhật Schedules
UPDATE s
SET s.SportId = t.NewId
FROM Schedules s
INNER JOIN #TempSports t ON s.SportId = t.OldId;

-- Xóa Sports
DELETE FROM Sports;

-- Reset identity
DBCC CHECKIDENT ('Sports', RESEED, 0);

-- Insert lại
INSERT INTO Sports (SportName, Description)
SELECT SportName, Description FROM #TempSports ORDER BY NewId;

-- Check max ID và reseed
DECLARE @MaxId INT;
SELECT @MaxId = ISNULL(MAX(SportId), 0) FROM Sports;
DBCC CHECKIDENT ('Sports', RESEED, @MaxId);

DROP TABLE #TempSports;

COMMIT;

-- Kiểm tra kết quả
SELECT SportId, SportName FROM Sports ORDER BY SportId;
SELECT MemberId, FullName, SportId FROM Members WHERE SportId IS NOT NULL ORDER BY MemberId;
