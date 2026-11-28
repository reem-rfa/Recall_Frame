@echo off
setlocal
title RecallFrame - First-time setup
cd /d "%~dp0"
echo ============================================================
echo  RecallFrame - first-time setup
echo  Checks prerequisites, prepares the LocalDB database,
echo  restores NuGet packages and builds the application.
echo ============================================================
echo.
rem ExecutionPolicy Bypass applies to this one PowerShell process only (no system setting is changed).
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0Deployment\RecallFrame.Deploy.ps1" -Mode Setup %*
set "RC=%ERRORLEVEL%"
echo.
if "%RC%"=="0" (
  echo SETUP COMPLETED. Start RecallFrame with Launch_RecallFrame.bat
) else (
  echo SETUP FAILED. Read the "HOW TO FIX" line above. Logs: Deployment\Logs
)
echo.
pause
exit /b %RC%
