# English quick start

Steam Zhuyin Keycaps adds 41 Taiwanese Bopomofo labels to Steam’s standard dark QWERTY keyboard on Windows. It uses a separate desktop window and processes pixels locally. The app does not save screenshots, collect keystrokes, send data, modify Steam or enable CEF debugging.

1. Check the Windows ZIP against SHA256SUMS.txt, extract it to a stable folder and run SteamZhuyinKeycaps.exe as a regular user. This beta is unsigned. Stop if security software blocks it.
2. Select Microsoft Bopomofo in Chinese mode. Open the virtual keyboard in a Big Picture search field. Keep Steam in the foreground. Try S U 3 for 你. Windows handles composition and candidate selection.
3. Double-click the cyan tray icon for settings. The UI is in Traditional Chinese. 注音大小 controls size, 注音顏色 changes color, 顯示深藍底色 adds a dark background, and 登入 Windows 時自動啟動 toggles a per-user Startup shortcut. Choose 儲存 to save.
4. To uninstall, turn startup off, save, exit from the tray and remove the extracted files. Preferences are stored in %LOCALAPPDATA%\SteamZhuyinKeycaps\appearance.txt.

Steam Link depends on the capture path. Check the host first. Other layouts, scaling, HDR and multiple monitors may give inaccurate results. The app does not commit text on your behalf.

Build with build.cmd and run test.cmd from the repository root on Windows with .NET Framework 4.8. See [test coverage](TESTING.md).
