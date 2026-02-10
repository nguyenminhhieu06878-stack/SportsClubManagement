-- Tạo Database
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'SportsClubDB')
BEGIN
    CREATE DATABASE SportsClubDB;
END
GO

USE SportsClubDB;
GO

-- Tạo bảng Sports (Môn tập)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Sports')
BEGIN
    CREATE TABLE Sports (
        SportId INT PRIMARY KEY IDENTITY(1,1),
        SportName NVARCHAR(100) NOT NULL,
        Description NVARCHAR(500)
    );
END
GO

-- Tạo bảng Members (Thành viên)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Members')
BEGIN
    CREATE TABLE Members (
        MemberId INT PRIMARY KEY IDENTITY(1,1),
        FullName NVARCHAR(100) NOT NULL,
        DateOfBirth DATE,
        PhoneNumber NVARCHAR(20),
        Email NVARCHAR(100),
        SportId INT FOREIGN KEY REFERENCES Sports(SportId),
        JoinDate DATE DEFAULT GETDATE()
    );
END
GO

-- Tạo bảng Schedules (Lịch tập)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Schedules')
BEGIN
    CREATE TABLE Schedules (
        ScheduleId INT PRIMARY KEY IDENTITY(1,1),
        SportId INT FOREIGN KEY REFERENCES Sports(SportId),
        SessionDate DATE NOT NULL,
        StartTime TIME NOT NULL,
        EndTime TIME NOT NULL,
        Location NVARCHAR(200),
        Instructor NVARCHAR(100)
    );
END
GO

PRINT 'Database và tables đã được tạo thành công!';
