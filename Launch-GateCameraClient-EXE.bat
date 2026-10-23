@echo off
title VMS 4-Gate ANPR Standalone Client
echo ========================================================
echo   Launching VMS Gate Camera Client Standalone EXE
echo ========================================================
cd /d "%~dp0src\camera-client\dist\GateCameraClient"
start "" "GateCameraClient.exe"
exit
