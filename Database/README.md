# Hướng dẫn cài đặt Database

## Cách 1: Tự động (Khuyến nghị)
Chỉ cần chạy ứng dụng, database sẽ tự động được tạo thông qua code trong `DatabaseHelper.cs`.

## Cách 2: Chạy SQL thủ công

### Bước 1: Mở SQL Server Management Studio (SSMS)
1. Kết nối đến SQL Server của bạn
2. Mở file `CreateDatabase.sql`
3. Nhấn F5 hoặc Execute để chạy script

### Bước 2: Thêm dữ liệu mẫu (Tùy chọn)
1. Mở file `SampleData.sql`
2. Nhấn F5 để chạy script thêm dữ liệu mẫu

## Cấu trúc Database

### Bảng Sports
- SportId (INT, PK, IDENTITY)
- SportName (NVARCHAR(100))
- Description (NVARCHAR(500))

### Bảng Members
- MemberId (INT, PK, IDENTITY)
- FullName (NVARCHAR(100))
- DateOfBirth (DATE)
- PhoneNumber (NVARCHAR(20))
- Email (NVARCHAR(100))
- SportId (INT, FK -> Sports)
- JoinDate (DATE)

### Bảng Schedules
- ScheduleId (INT, PK, IDENTITY)
- SportId (INT, FK -> Sports)
- SessionDate (DATE)
- StartTime (TIME)
- EndTime (TIME)
- Location (NVARCHAR(200))
- Instructor (NVARCHAR(100))

## Connection String

Mặc định trong code:
```
Server=localhost;Database=SportsClubDB;Integrated Security=true;
```

Nếu cần thay đổi, sửa trong file `DatabaseHelper.cs`.
