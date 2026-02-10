@echo off
echo ========================================
echo SẮP XẾP LẠI TẤT CẢ ID TỪ 1
echo ========================================
echo.
echo LƯU Ý: Tất cả dữ liệu điểm danh sẽ bị xóa!
echo.
pause
echo.
echo Đang chạy...
dotnet run --project SportsClubManagement --reindex
echo.
pause
