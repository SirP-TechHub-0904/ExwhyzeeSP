@echo off
title ExwhyzeeSP - Update All Tenant Databases
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0update-all-tenants.ps1"
echo.
pause
