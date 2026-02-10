@echo off
echo Dang dong tat ca instance cu...
taskkill /F /IM SportsClubManagement.exe 2>nul
timeout /t 2 /nobreak >nul

echo Dang chay ung dung moi...
start "" "SportsClubManagement\bin\Debug\net8.0-windows\SportsClubManagement.exe"

echo.
echo Da chay ung dung moi!
echo Thu xoa thanh vien co diem danh xem nhe.
pause
