@echo off
setlocal
cd /d "%~dp0"
set "FX=%WINDIR%\Microsoft.NET\Framework\v2.0.50727"
set "ARCH=x86"
if exist "%WINDIR%\Microsoft.NET\Framework64\v2.0.50727\csc.exe" (
 set "FX=%WINDIR%\Microsoft.NET\Framework64\v2.0.50727"
 set "ARCH=x64"
)
if not exist "%FX%\csc.exe" (
 echo .NET Framework 2.0 compiler not found. Enable .NET Framework 3.5 first.
 pause
 exit /b 1
)
"%FX%\csc.exe" /nologo /target:winexe /platform:%ARCH% /optimize+ /out:SteamWebNativeMemory.exe /reference:System.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /reference:System.Management.dll Program.cs NativeDir.cs
if errorlevel 1 (
 echo Build failed. Please send the compiler output.
 pause
 exit /b 1
)
echo Build successful: SteamWebNativeMemory.exe
pause
