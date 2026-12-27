@echo off
setlocal
cd /d "%~dp0"
set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist bin mkdir bin
"%CSC%" /nologo /optimize+ /target:winexe /win32icon:assets\keycap.ico /out:bin\SteamZhuyinKeycaps.exe /r:System.Drawing.dll /r:System.Windows.Forms.dll src\*.cs
exit /b %errorlevel%
