USE SportsClubDB;
GO

BEGIN TRANSACTION;

-- Tạo bảng mapping
SELECT ROW_NUMBER() OVER (ORDER BY SportId) AS NewId, SportId AS OldId, SportName, Description
INTO #TempSports
FROM Sports;

PRINT 'Mapping created:';
SELECT * FROM #TempSports;

-- Xóa Sports (set Members/Schedules SportId = NULL trước)
UPDATE Members SET SportId = NULL WHERE SportId IS NOT NULL;
UPDATE Schedules SET SportId = NULL WHERE SportId IS NOT NULL;

DELETE FROM Sports;
DBCC CHECKIDENT ('Sports', RESEED, 0);

-- Insert Sports với ID mới
INSERT INTO Sports (SportName, Description)
SELECT SportName, Description FROM #TempSports ORDER BY NewId;

PRINT 'Sports reindexed:';
SELECT SportId, SportName FROM Sports ORDER BY SportId;

-- Cập nhật Members với SportId mới
UPDATE m
SET m.SportId = s.SportId
FROM Members m
INNER JOIN #TempSports t ON m.MemberId IN (
    SELECT m2.MemberId 
    FROM Members m2 
    WHERE m2.MemberId = m.MemberId
)
INNER JOIN Sports s ON s.SportName = t.SportName
WHERE t.OldId IN (SELECT OldId FROM #TempSports);

-- Cập nhật Schedules với SportId mới  
UPDATE sch
SET sch.SportId = s.SportId
FROM Schedules sch
CROSS APPLY (
    SELECT TOP 1 t.OldId, t.SportName
    FROM #TempSports t
) AS temp
INNER JOIN Sports s ON s.SportName = temp.SportName;

-- Reset identity về max
DECLARE @MaxId INT;
SELECT @MaxId = ISNULL(MAX(SportId), 0) FROM Sports;
DBCC CHECKIDENT ('Sports', RESEED, @MaxId);

DROP TABLE #TempSports;

COMMIT;

PRINT 'Done! Results:';
SELECT SportId, SportName FROM Sports ORDER BY SportId;
