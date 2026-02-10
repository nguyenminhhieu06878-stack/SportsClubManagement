# Hướng dẫn thêm dữ liệu mẫu

## Cách chạy

### Từ Command Line
```bash
.\bin\Debug\net8.0-windows\SportsClubManagement.exe --seed
```

### Từ PowerShell (trong thư mục SportsClubManagement)
```powershell
.\bin\Debug\net8.0-windows\SportsClubManagement.exe --seed
```

## Dữ liệu mẫu được thêm

### 📋 8 Môn tập
1. **Bóng đá** - Môn thể thao tập thể, rèn luyện sức khỏe và tinh thần đồng đội
2. **Bơi lội** - Môn thể thao dưới nước, tốt cho sức khỏe tim mạch
3. **Cầu lông** - Môn thể thao trong nhà, rèn luyện phản xạ
4. **Võ thuật** - Môn tự vệ, rèn luyện thể lực và tinh thần
5. **Yoga** - Môn thể dục thư giãn, tăng cường sức khỏe tinh thần
6. **Chạy bộ** - Môn thể thao cá nhân, tốt cho sức khỏe tim mạch
7. **Gym** - Tập luyện sức mạnh, xây dựng cơ bắp
8. **Tennis** - Môn thể thao quần vợt, rèn luyện thể lực

### 👥 12 Thành viên
1. Nguyễn Văn An - Bóng đá
2. Trần Thị Bình - Bơi lội
3. Lê Văn Cường - Cầu lông
4. Phạm Thị Dung - Võ thuật
5. Hoàng Văn Em - Yoga
6. Võ Thị Phương - Bóng đá
7. Đặng Văn Giang - Bơi lội
8. Bùi Thị Hoa - Chạy bộ
9. Trương Văn Inh - Gym
10. Lý Thị Kim - Tennis
11. Phan Văn Long - Cầu lông
12. Đinh Thị Mai - Võ thuật

### 📅 15 Lịch tập (tuần này)
- **Hôm nay**: Bóng đá (17:00-19:00), Bơi lội (06:00-08:00)
- **Ngày mai**: Cầu lông (18:00-20:00), Võ thuật (19:00-21:00)
- **Ngày kia**: Yoga (07:00-09:00), Bóng đá (17:00-19:00)
- **3 ngày nữa**: Bơi lội (06:00-08:00), Chạy bộ (05:30-07:00)
- **4 ngày nữa**: Gym (16:00-18:00), Tennis (18:30-20:30)
- **5 ngày nữa**: Cầu lông (18:00-20:00), Võ thuật (19:00-21:00)
- **6 ngày nữa**: Yoga (07:00-09:00), Bóng đá (17:00-19:00), Bơi lội (06:00-08:00)

## Kiểm tra dữ liệu

Sau khi chạy seed, mở ứng dụng và:

1. **Quản lý Môn tập** - Sẽ thấy 8 môn tập
2. **Quản lý Thành viên** - Sẽ thấy 12 thành viên
3. **Quản lý Lịch tập** - Sẽ thấy 15 lịch tập trong tuần

## Test các tính năng

### Tìm kiếm thành viên theo môn
- Chọn "Bóng đá" → Sẽ thấy 2 thành viên (Nguyễn Văn An, Võ Thị Phương)
- Chọn "Bơi lội" → Sẽ thấy 2 thành viên (Trần Thị Bình, Đặng Văn Giang)

### Lọc lịch tập theo ngày
- Chọn ngày hôm nay → Sẽ thấy 2 lịch tập
- Chọn ngày mai → Sẽ thấy 2 lịch tập

### Xuất lịch tuần ra CSV
- Click "Xuất lịch tuần" → Sẽ có 15 lịch tập trong file CSV

## Xóa dữ liệu mẫu

Nếu muốn xóa và thêm lại:
1. Xóa database: `sqllocaldb stop MSSQLLocalDB; sqllocaldb delete MSSQLLocalDB`
2. Tạo lại: `sqllocaldb create MSSQLLocalDB; sqllocaldb start MSSQLLocalDB`
3. Chạy seed lại: `.\bin\Debug\net8.0-windows\SportsClubManagement.exe --seed`

## Lưu ý

- Dữ liệu mẫu sẽ được thêm vào database hiện tại
- Nếu đã có dữ liệu, seed sẽ thêm thêm vào (không xóa dữ liệu cũ)
- Lịch tập được tạo dựa trên ngày hiện tại (hôm nay + 6 ngày)
