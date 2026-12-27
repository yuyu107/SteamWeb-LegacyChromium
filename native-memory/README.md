# NativeMemory v0.2-test1 (experimental GUI)
For the November 2024 Steam client, Chromium 109, on Windows 7/8.1. Only the specific original CEF builds recognized by the existing core are supported.
- Launch Steam normally; open the EXE matching the CEF architecture, select read-only detection, then start the fix.
- The tool does not write Steam installation files or launch/update Steam. No debugging flag is required.
- Closing/minimizing hides the GUI in the system tray. Right-click Exit to quit. Login auto-start is opt-in.
- Stopping monitoring does not reverse memory changes already made; exit Steam completely to reset them.
- Target: .NET Framework 3.5 / CLR 2.0. The normal local Build.cmd is also retained as a fallback. The GitHub Actions build is experimental, not a stable release, and requires runtime testing on Win7/8.1.
