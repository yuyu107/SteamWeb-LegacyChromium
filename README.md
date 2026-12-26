# SteamWeb-LegacyChromium

Steam 网页旧 Chromium 内核兼容扩展 / Steam web compatibility extension for legacy Chromium.

## 功能 / Features
修复旧内核调用 `Element.matches(':dir(rtl)')` 或 `:dir(ltr)` 时的异常。基于 test2 已验证的网页脚本注入方案，无需油猴，不修改 Steam 或浏览器文件，不主动发送网络请求。

Fixes standalone direction selectors on Steam Store and Community pages. No userscript manager required. No additional network requests.

## 安装 / Installation
1. 解压 ZIP / Extract the ZIP.
2. 打开 `chrome://extensions/` 或 `edge://extensions/`.
3. 启用开发者模式 / Enable Developer mode.
4. 加载已解压的扩展程序，选择包含 manifest.json 的目录 / Load unpacked and select the directory containing manifest.json.
5. 刷新 Steam 网页 / Reload Steam pages.

如已安装 test2，请先移除旧扩展。Remove test2 before installing.

## 兼容性 / Compatibility
- Chrome 109: test2 已实测年度回顾及创意工坊修复；正式包保持核心逻辑不变。
- Edge 109: 目标支持，尚未独立验证。
- Steam 内置 CEF: 暂不支持。
- 仅支持独立 :dir() 选择器，不是完整标准实现；Popover API 尚未实现。
- CSP 或脚本加载时序可能影响注入。

## 诊断 / Troubleshooting
在网页控制台执行 `document.documentElement.matches(':dir(rtl)')`，中文页面应返回 false 而非抛出异常。报告问题时请提供浏览器版本、页面及控制台错误，避免包含账户敏感信息。

Unofficial project; not affiliated with Valve.
