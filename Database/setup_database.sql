-- Chạy script này trong SQL Server Management Studio hoặc sqlcmd
-- Hoặc chạy: sqlcmd -S (localdb)\mssqllocaldb -i setup_database.sql

USE master;
GO

-- Xóa database cũ nếu tồn tại
IF EXISTS (SELECT * FROM sys.databases WHERE name = 'SportsClubDB')
BEGIN
    ALTER DATABASE SportsClubDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE SportsClubDB;
END
GO

-- Tạo database mới
CREATE DATABASE SportsClubDB;
GO

USE SportsClubDB;
GO

-- Tạo bảng Sports
CREATE TABLE Sports (
    SportId INT PRIMARY KEY IDENTITY(1,1),
    SportName NVARCHAR(100) NOT NULL,
    SportName NVARCHAR(100) NOT NULL,
    Description NVARCHAR(500)
);
GO

-- Tạo bảng Members
CREATE TABLE Members (
    MemberId INT PRIMARY KEY IDENTITY(1,1),
    FullName NVARCHAR(100) NOT NULL,
    DateOfBirth DATE,
    PhoneNumber NVARCHAR(20),
    Email NVARCHAR(100),
    SportId INT FOREIGN KEY REFERENCES Sports(SportId),
    JoinDate DATE DEFAULT GETDATE()
);
GO

-- Tạo bảng Schedules
CREATE TABLE Schedules (
    ScheduleId INT PRIMARY KEY IDENTITY(1,1),
    SportId INT FOREIGN KEY REFERENCES Sports(SportId),
    SessionDate DATE NOT NULL,
    StartTime TIME NOT NULL,
    EndTime TIME NOT NULL,
    Location NVARCHAR(200),
    Instructor NVARCHAR(100)
);
GO

PRINT 'Database và tables đã được tạo thành công!';
