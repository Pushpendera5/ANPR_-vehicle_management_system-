@echo off
title VMS Gate Camera Client (Python AI ANPR)
echo ========================================================
echo   Launching VMS Gate Camera Client (Dual AI Engine: LPRNet + YOLOv8)
echo ========================================================
cd /d "%~dp0src\camera-client"
python app.py
pause
