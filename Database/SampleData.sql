USE SportsClubDB;
GO

-- Thêm dữ liệu mẫu cho Sports
INSERT INTO Sports (SportName, Description) VALUES
(N'Bóng đá', N'Môn thể thao tập thể, rèn luyện sức khỏe và tinh thần đồng đội'),
(N'Bơi lội', N'Môn thể thao dưới nước, tốt cho sức khỏe tim mạch'),
(N'Cầu lông', N'Môn thể thao trong nhà, rèn luyện phản xạ'),
(N'Võ thuật', N'Môn tự vệ, rèn luyện thể lực và tinh thần'),
(N'Yoga', N'Môn thể dục thư giãn, tăng cường sức khỏe tinh thần');
GO

-- Thêm dữ liệu mẫu cho Members
INSERT INTO Members (FullName, DateOfBirth, PhoneNumber, Email, SportId, JoinDate) VALUES
(N'Nguyễn Văn An', '1995-05-15', '0901234567', 'nguyenvanan@email.com', 1, '2024-01-10'),
(N'Trần Thị Bình', '1998-08-20', '0912345678', 'tranthibinh@email.com', 2, '2024-01-15'),
(N'Lê Văn Cường', '1997-03-10', '0923456789', 'levancuong@email.com', 3, '2024-02-01'),
(N'Phạm Thị Dung', '1999-11-25', '0934567890', 'phamthidung@email.com', 4, '2024-02-05'),
(N'Hoàng Văn Em', '1996-07-30', '0945678901', 'hoangvanem@email.com', 5, '2024-02-10');
GO

-- Thêm dữ liệu mẫu cho Schedules
INSERT INTO Schedules (SportId, SessionDate, StartTime, EndTime, Location, Instructor) VALUES
(1, '2024-02-12', '17:00:00', '19:00:00', N'Sân bóng A', N'HLV Nguyễn Văn A'),
(2, '2024-02-12', '06:00:00', '08:00:00', N'Bể bơi Olympic', N'HLV Trần Thị B'),
(3, '2024-02-13', '18:00:00', '20:00:00', N'Nhà thi đấu C', N'HLV Lê Văn C'),
(4, '2024-02-13', '19:00:00', '21:00:00', N'Phòng tập D', N'HLV Phạm Văn D'),
(5, '2024-02-14', '07:00:00', '09:00:00', N'Phòng Yoga E', N'HLV Hoàng Thị E'),
(1, '2024-02-14', '17:00:00', '19:00:00', N'Sân bóng A', N'HLV Nguyễn Văn A'),
(2, '2024-02-15', '06:00:00', '08:00:00', N'Bể bơi Olympic', N'HLV Trần Thị B'),
(3, '2024-02-15', '18:00:00', '20:00:00', N'Nhà thi đấu C', N'HLV Lê Văn C');
GO

PRINT 'Dữ liệu mẫu đã được thêm thành công!';
