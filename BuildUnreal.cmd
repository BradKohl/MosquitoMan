@echo off
setlocal EnableExtensions
cd /d "%~dp0"
if not defined UE58 set "UE58=C:\Program Files\Epic Games\UE_5.8"
set "ENGINE=%UE58%\Engine"
set "DOTNET=%ENGINE%\Binaries\ThirdParty\DotNet\10.0\win-x64\dotnet.exe"
set "UBT=%ENGINE%\Binaries\DotNET\UnrealBuildTool\UnrealBuildTool.dll"
set "EDITOR=%ENGINE%\Binaries\Win64\UnrealEditor.exe"
set "PROJECT=%~dp0MosquitoMan.uproject"
set "OUT=%~dp0Saved\FirstBlood"
if not exist "%OUT%\Temp" mkdir "%OUT%\Temp"
if not exist "%OUT%\Temp" goto failed
for %%G in ("%DOTNET%" "%UBT%" "%EDITOR%" "%PROJECT%" "%~dp0Content\Yard\yard.csv" "%~dp0Content\Yard\insect.csv") do if not exist "%%~G" (
 echo Missing required file %%~G
 goto failed
)
echo Unreal 5.8 and project files found.
set "VSWHERE=%ProgramFiles(x86)%\Microsoft Visual Studio\Installer\vswhere.exe"
call :detect
if /i "%~1"=="check" exit /b %errorlevel%
if /i "%~1"=="build" goto build
if defined READY goto build
echo Installing Microsoft Visual Studio 2022 Build Tools, x64 C++ Windows SDK 22621 and .NET Framework SDK 4.8.
echo Approve the Microsoft installer when Windows prompts you.
set "BOOT=%OUT%\vs_BuildTools.exe"
powershell.exe -NoProfile -Command "$ErrorActionPreference='Stop'; $ProgressPreference='SilentlyContinue'; [Net.ServicePointManager]::SecurityProtocol=[Net.SecurityProtocolType]::Tls12; if(!(Test-Path -LiteralPath $env:BOOT)){Invoke-WebRequest -UseBasicParsing 'https://aka.ms/vs/17/release/vs_BuildTools.exe' -OutFile $env:BOOT}; $sig=Get-AuthenticodeSignature -LiteralPath $env:BOOT; if($sig.Status -ne 'Valid' -or $sig.SignerCertificate.GetNameInfo('SimpleName',$false) -ne 'Microsoft Corporation'){throw 'Installer signature check failed'}"
if errorlevel 1 goto failed
set "MODE="
if defined BT set MODE=modify --installPath "%BT%"
start "" /wait "%BOOT%" %MODE% --wait --passive --norestart --add Microsoft.VisualStudio.Workload.VCTools --add Microsoft.VisualStudio.Component.VC.Tools.x86.x64 --add Microsoft.VisualStudio.Component.Windows11SDK.22621 --add Microsoft.Net.Component.4.8.SDK
set "RESULT=%errorlevel%"
if "%RESULT%"=="3010" (
 echo Windows requires a restart. Restart and run this file again.
 pause
 exit /b 3010
)
if not "%RESULT%"=="0" (
 echo Microsoft installer returned %RESULT%.
 goto failed
)
call :detect
if not defined READY goto failed
:build
set "TEMP=%OUT%\Temp"
set "TMP=%TEMP%"
set "DOTNET_CLI_HOME=%OUT%"
echo Building MosquitoManEditor. The first build can take several minutes.
"%DOTNET%" "%UBT%" MosquitoManEditor Win64 Development -Project="%PROJECT%" -WaitMutex -NoUBA -Log="%OUT%\Build.log" > "%OUT%\Console.log" 2>&1
set "RESULT=%errorlevel%"
type "%OUT%\Console.log"
if not "%RESULT%"=="0" goto failed
if /i "%~1"=="build" exit /b 0
echo Launching Mosquito Man in Unreal game mode.
start "" "%EDITOR%" "%PROJECT%" -game -windowed -ResX=1280 -ResY=720 -abslog="%OUT%\Game.log"
exit /b %errorlevel%
:detect
set "READY="
set "BT="
set "VC="
set "SDK="
if exist "%VSWHERE%" (
 pushd "%ProgramFiles(x86)%\Microsoft Visual Studio\Installer"
 for /f "delims=" %%I in ('.\vswhere.exe -latest -products Microsoft.VisualStudio.Product.BuildTools -version "[17.0,18.0)" -property installationPath') do set "BT=%%I"
 for /f "delims=" %%I in ('.\vswhere.exe -latest -products * -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -property installationPath') do set "VC=%%I"
 popd
)
for /d %%D in ("%ProgramFiles(x86)%\Windows Kits\10\Include\10.*") do if exist "%%D\um\Windows.h" if exist "%ProgramFiles(x86)%\Windows Kits\10\Lib\%%~nxD\um\x64\kernel32.lib" set "SDK=%%~nxD"
if not defined VC echo Missing MSVC x64 compiler.
if not defined SDK echo Missing Windows SDK.
set "NETFX="
for /d %%D in ("%ProgramFiles(x86)%\Windows Kits\NETFXSDK\4.*") do if exist "%%D\Include\um\mscoree.h" set "NETFX=%%~nxD"
if not defined NETFX echo Missing .NET Framework SDK.
if defined VC if defined SDK if defined NETFX set "READY=1"
if defined READY exit /b 0
exit /b 1
:failed
echo Setup or build stopped. Diagnostics folder is "%OUT%".
if /i "%~1"=="build" exit /b 1
if /i "%~1"=="check" exit /b 1
pause
exit /b 1



