@echo off
setlocal
title RecallFrame - Launcher
cd /d "%~dp0"
if not exist "%~dp0Deployment\RecallFrame.Deploy.ps1" (
  echo ERROR: Deployment\RecallFrame.Deploy.ps1 is missing. Extract the complete ZIP again.
  pause
  exit /b 1
)
echo Starting RecallFrame (checking LocalDB and database first)...
rem ExecutionPolicy Bypass applies to this one PowerShell process only (no system setting is changed).
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0Deployment\RecallFrame.Deploy.ps1" -Mode Launch %*
set "RC=%ERRORLEVEL%"
if not "%RC%"=="0" (
  echo.
  echo RecallFrame could not be started. Read the "HOW TO FIX" line above.
  echo If this is a new computer, run Setup.bat first. Logs: Deployment\Logs
  pause
)
exit /b %RC%
