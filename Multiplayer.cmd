@echo off
setlocal
cd /d "%~dp0"
if not exist FirstBlood.exe (
 "%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /optimize+ /target:winexe /out:FirstBlood.exe FlightTest\*.cs
 if errorlevel 1 (pause & exit /b 1)
)
start "" FirstBlood.exe multiplayer
