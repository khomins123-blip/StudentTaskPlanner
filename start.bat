@echo off
chcp 65001 >nul
cd /d "%~dp0"
echo Запуск планувальника навчальних завдань на http://localhost:5050
echo Браузер відкриється сам приблизно через 1 хвилину.
echo Для зупинки сервера натисніть Ctrl+C.
start "" cmd /c "timeout /t 60 /nobreak >nul & start http://localhost:5050"
dotnet run
pause
