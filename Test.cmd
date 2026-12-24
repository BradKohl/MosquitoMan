@echo off
setlocal
cd /d "%~dp0"
"%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /optimize+ /out:FlightCheck.exe FlightTest\Flight.cs
if errorlevel 1 exit /b 1
FlightCheck.exe render
