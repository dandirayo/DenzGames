@echo off
setlocal

pushd "%~dp0"

where dotnet >nul 2>&1
if errorlevel 1 (
    echo .NET 8 SDK tidak ditemukan.
    echo Install .NET 8 SDK, lalu jalankan file ini lagi.
    echo.
    pause
    popd
    exit /b 1
)

dotnet run --project "launcher\DenzGames.Launcher\DenzGames.Launcher.csproj"
set "launcherExitCode=%errorlevel%"

if not "%launcherExitCode%"=="0" (
    echo.
    echo Launcher gagal dijalankan. Kode error: %launcherExitCode%
    pause
)

popd
exit /b %launcherExitCode%
