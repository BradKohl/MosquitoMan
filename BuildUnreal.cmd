@echo off
setlocal
if not defined UE58 set "UE58=C:\Program Files\Epic Games\UE_5.8"
call "%UE58%\Engine\Build\BatchFiles\Build.bat" MosquitoManEditor Win64 Development -Project="%~dp0MosquitoMan.uproject" -WaitMutex -NoUBA
if errorlevel 1 (pause & exit /b 1)
start "" "%UE58%\Engine\Binaries\Win64\UnrealEditor.exe" "%~dp0MosquitoMan.uproject" -game -windowed -ResX=1280 -ResY=720
