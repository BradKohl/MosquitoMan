@echo off
setlocal
cd /d "%~dp0"
"%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /optimize+ /out:FlightCheck.exe FlightTest\Flight.cs FlightTest\Camera.cs FlightTest\Camp.cs FlightTest\Wings.cs FlightTest\Valley.cs FlightTest\Senses.cs FlightTest\Xbox.cs FlightTest\Living.cs FlightTest\Swarm.cs FlightTest\Evolution.cs FlightTest\Inheritance.cs FlightTest\People.cs FlightTest\Shore.cs FlightTest\Heat.cs FlightTest\Pierce.cs FlightTest\Ripple.cs FlightTest\Surge.cs FlightTest\Preview.cs FlightTest\Coast.cs FlightTest\River.cs FlightTest\Ecology.cs FlightTest\Divide.cs FlightTest\Weather.cs FlightTest\WeatherModel.cs FlightTest\Deprivation.cs FlightTest\Macro.cs FlightTest\Hunt.cs FlightTest\HuntHud.cs FlightTest\WorldMacro.cs FlightTest\Families.cs FlightTest\Gold.cs FlightTest\Frontier.cs FlightTest\Wastes.cs FlightTest\Treasures.cs FlightTest\Trophies.cs FlightTest\Multiplayer.cs
if errorlevel 1 exit /b 1
FlightCheck.exe swarm-test
if errorlevel 1 exit /b 1
FlightCheck.exe soundtrack
if errorlevel 1 exit /b 1
set MM_CAPTURE=1
FlightCheck.exe expedition
if errorlevel 1 exit /b 1
FlightCheck.exe breeze
if errorlevel 1 exit /b 1
FlightCheck.exe gold
if errorlevel 1 exit /b 1
FlightCheck.exe render



