@echo off
REM ********** STATUS OF NTP SERVICE *************
echo (Auto-Refresh every 30s  --- CTRL+C to Cancel)
:showstatus
REM cls
echo [%time%] Checking current status of NTP service with ntpq -p 
ntpq -p
REM echo (Auto-Refresh every 10s  --- CTRL+C to Cancel)
ping -n 30 127.0.0.1 > NUL
goto showstatus
