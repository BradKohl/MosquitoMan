@echo off
setlocal
cd /d "%~dp0"
if not defined UE58 set "UE58=C:\Program Files\Epic Games\UE_5.8"
if not exist "%~dp0Binaries\Win64\UnrealEditor-MosquitoMan.dll" (
 call "%~dp0BuildUnreal.cmd" build
 if errorlevel 1 (pause & exit /b 1)
)
if not exist "%~dp0Saved\FirstBlood" mkdir "%~dp0Saved\FirstBlood"
start "" "%UE58%\Engine\Binaries\Win64\UnrealEditor.exe" "%~dp0MosquitoMan.uproject" -game -windowed -ResX=1440 -ResY=900 -NoLiveCoding -abslog="%~dp0Saved\FirstBlood\Valley.log"
