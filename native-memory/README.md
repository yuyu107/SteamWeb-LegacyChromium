# SteamWeb NativeMemory v0.2.0

## 简体中文
适用于 **2024 年 11 月版 Steam 客户端（Chromium 109）**，面向 Windows 7/8.1。只支持已登记、通过 SHA-256 与内存特征校验的原版 CEF 构建；并非所有旧 Steam 客户端都支持。不要用于 2026-01-22 客户端等未验证构建。

### 使用
1. 下载并解压对应 CEF 位数的 ZIP（x86 或 x64）。
2. 正常启动 Steam，打开 EXE，先点击“只读检测”，确认 READY / OK，再点击“开始修复”。
3. 工具会持续监测新建的渲染进程。最小化或关闭窗口隐藏到托盘；右键托盘图标退出。
4. 可选“登录时自动启动并修复”，默认关闭，启用前请将程序放在固定目录。
5. 停止监测不会撤销已修改的进程；完全退出 Steam 后内存修改即失效。无需启动 Steam 调试参数，不修改 Steam 文件，也不会由工具启动或更新 Steam。

需求：.NET Framework 3.5（CLR 2.0；Windows 7 通常已包含，Windows 8.1 可能需要启用系统功能）。无需 Python、PowerShell 编译器或开发环境。若 Steam 与工具运行权限不同，先确认是否存在访问权限错误。不要关闭安全软件。

诊断：READY = 可修复；APPLIED / OK = 已启用；WAIT = CEF 未加载；SKIP = 构建或内存校验不符；ERROR = 访问或其他错误。报告问题时提供客户端日期、CEF 位数及工具日志，不要提交账户信息。该工具只修复 CSSPseudoDir 兼容问题，不修复所有网页 API 或创意工坊下载协议。

## English
For the **November 2024 Steam client (Chromium 109)** on Windows 7/8.1. Only the exact original CEF builds recognized by the hash and memory signature checks are supported. Other client versions are not covered.

1. Extract the ZIP matching the CEF architecture (x86 or x64).
2. Start Steam normally. Open the EXE, select **Read-only check**, then **Start fix** when READY / OK is reported.
3. The tool monitors new renderer processes. Closing or minimizing hides it in the tray; right-click the tray icon to exit.
4. Optional start-and-fix at sign-in is off by default. Move the EXE to a permanent folder before enabling it.
5. Stopping monitoring does not undo existing memory changes. Fully exit Steam to reset. No debugging flag or modification of Steam files; the tool neither starts nor updates Steam.

Requires .NET Framework 3.5 (CLR 2.0). Windows 8.1 may require enabling that Windows feature. The UI follows the Windows display language (Chinese or English). READY means compatible; APPLIED / OK means enabled; WAIT means pending CEF load; SKIP means validation failed; ERROR means an access or other error.

This is a narrowly scoped CSS direction-selector compatibility fix, not a general Chromium upgrade or Workshop download fix. Unofficial and not affiliated with Valve.

The v0.2-test1 GUI was user-tested, including restarting Steam. v0.2.0 retains the memory core; localized UI and packaging have changed. Both architectures are built and checked by Windows CI; not every architecture/OS combination has been independently runtime-tested.

For developers: Build.cmd is a legacy local compiler fallback. The Windows CI project targets net35 with Microsoft's reference assemblies.
