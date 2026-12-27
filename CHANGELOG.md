# Changelog

## v0.2.0 — NativeMemory
- Added a standalone WinForms tool for the November 2024 Steam client (Chromium 109).
- Validates the exact supported CEF builds and memory signatures before enabling CSSPseudoDir in renderers.
- Read-only detection, automatic renderer monitoring, tray operation and optional sign-in startup.
- Chinese and English GUI and documentation; precompiled x86 and x64 packages targeting CLR 2.0 / .NET Framework 3.5.
- The v0.2-test1 core was user-tested, including Steam restart; this release preserves the core. Other client versions are unsupported.
- The external browser extension remains v0.1.0 and is maintained separately in the same repository.

## v0.1.0
- First stable release based on the user-tested test2 injection method.
- Standalone direction selector compatibility for Steam Store and Community.
- Native support detection and injection diagnostics.
- No Tampermonkey dependency.
