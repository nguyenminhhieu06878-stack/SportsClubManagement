# Ứng dụng Quản lý Câu lạc bộ Thể thao

Ứng dụng WinForms C# để quản lý thành viên, môn tập và lịch tập của câu lạc bộ thể thao với giao diện hiện đại.

## ✨ Tính năng

### 🎯 Quản lý Thành viên
- ➕ Thêm thành viên mới với đầy đủ thông tin
- ✏️ Cập nhật thông tin thành viên
- 🗑️ Xóa thành viên
- 🔍 Tìm kiếm thành viên theo môn tập
- 📊 Hiển thị danh sách thành viên với DataGridView

### ⚽ Quản lý Môn tập
- ➕ Thêm môn tập mới
- 📝 Quản lý mô tả môn tập
- 📊 Xem danh sách tất cả môn tập

### 📅 Quản lý Lịch tập
- ➕ Tạo lịch tập mới
- ✏️ Cập nhật thông tin lịch tập
- 🗑️ Xóa lịch tập
- 🔍 Lọc lịch tập theo ngày
- 📥 Xuất lịch tập tuần ra file CSV
- 📊 Xem lịch tập theo tuần

## 🎨 Giao diện

- **Màu sắc hiện đại**: Sử dụng bảng màu xanh dương, xanh lá, vàng cam
- **Font chữ đẹp**: Segoe UI với kích thước phù hợp
- **Nút bấm**: Flat style với hiệu ứng hover
- **DataGridView**: Header màu xanh, dễ đọc
- **Icon**: Emoji cho các nút và tiêu đề

## 🚀 Cách chạy

### Từ Visual Studio
1. Mở file `SportsClubManagement.sln`
2. Nhấn **Ctrl+F5** (Start Without Debugging)

### Từ file exe
```bash
.\SportsClubManagement\bin\Debug\net8.0-windows\SportsClubManagement.exe
```

### Chạy test CRUD
```bash
.\SportsClubManagement\bin\Debug\net8.0-windows\SportsClubManagement.exe --test
```

## 💾 Database

- **SQL Server LocalDB** tự động tạo khi chạy lần đầu
- **Connection String**: `Server=(localdb)\mssqllocaldb;Database=SportsClubDB;...`
- **3 Tables**: Sports, Members, Schedules

### Cấu trúc Database

**Sports**
- SportId (INT, PK, IDENTITY)
- SportName (NVARCHAR(100))
- Description (NVARCHAR(500))

**Members**
- MemberId (INT, PK, IDENTITY)
- FullName (NVARCHAR(100))
- DateOfBirth (DATE)
- PhoneNumber (NVARCHAR(20))
- Email (NVARCHAR(100))
- SportId (INT, FK)
- JoinDate (DATE)

**Schedules**
- ScheduleId (INT, PK, IDENTITY)
- SportId (INT, FK)
- SessionDate (DATE)
- StartTime (TIME)
- EndTime (TIME)
- Location (NVARCHAR(200))
- Instructor (NVARCHAR(100))

## 🧪 Test Results

```
=== TẤT CẢ TEST ĐỀU PASS ✓ ===

✓ CREATE - Thêm môn tập, thành viên, lịch tập
✓ READ - Đọc danh sách, tìm kiếm, lọc
✓ UPDATE - Cập nhật thông tin
✓ DELETE - Xóa dữ liệu
```

## 📋 Yêu cầu hệ thống

- .NET 8.0 SDK
- SQL Server LocalDB (đi kèm Visual Studio)
- Windows 10/11

## 🛠️ Công nghệ

- **C# WinForms** - Giao diện desktop
- **ADO.NET** - Truy xuất database
- **SQL Server LocalDB** - Lưu trữ dữ liệu
- **Microsoft.Data.SqlClient** - SQL client library

## 📝 Hướng dẫn sử dụng

1. **Khởi động ứng dụng** - Chạy file exe hoặc từ Visual Studio
2. **Thêm môn tập** - Click "⚽ Quản lý Môn tập" → Nhập thông tin → "➕ Thêm môn tập"
3. **Thêm thành viên** - Click "👥 Quản lý Thành viên" → Chọn môn tập → Nhập thông tin → "Thêm"
4. **Tạo lịch tập** - Click "📅 Quản lý Lịch tập" → Chọn môn, ngày, giờ → "Thêm"
5. **Tìm kiếm** - Sử dụng dropdown "Tìm theo môn" và click "Tìm kiếm"
6. **Xuất CSV** - Chọn ngày → Click "Xuất lịch tuần"

## 🎯 Tính năng nổi bật

- ✅ Tự động tạo database và tables
- ✅ Giao diện đẹp, hiện đại
- ✅ CRUD đầy đủ cho tất cả entities
- ✅ Tìm kiếm và lọc dữ liệu
- ✅ Xuất báo cáo CSV
- ✅ Validation dữ liệu
- ✅ Error handling tốt

## 📞 Liên hệ

Nếu có vấn đề, hãy kiểm tra:
- SQL Server LocalDB đã cài đặt chưa
- File `debug.log` và `error.log` để xem lỗi chi tiết
- Connection string trong `DatabaseHelper.cs`

