# Steam Zhuyin Keycaps

Windows 上的 Steam 螢幕鍵盤注音提示工具。把台灣標準注音鍵位直接標在 Steam 預設深色 QWERTY 鍵帽上，適合在 Big Picture 使用手把打字。Steam Link 能否看到提示，取決於主機如何擷取畫面。

**v0.2.2-beta · Windows · MIT**

A Windows overlay for 41 Taiwanese Zhuyin (Bopomofo) key hints on the Steam virtual keyboard. Bring your own Chinese IME. See [English quick start](docs/EN.md).

![Steam Big Picture 完整鍵盤前後對照，上方為原始鍵盤，下方為開啟琥珀黃注音提示後](docs/keyboard-comparison.png)

## v0.2.2-beta 主要變更

- 重複儲存相同設定時略過寫入。切換 Windows 登入自啟時，會保留其他程式的同名捷徑。
- 如果儲存中途失敗，已套用的設定會保留。排除問題後可再次儲存，重啟工具後也能重試。
- 新增重複操作、同名捷徑衝突及寫入失敗後重試的自動化測試。GitHub Actions 會在 Windows 編譯、測試及檢查封裝。

## 先試一次

1. 前往 [v0.2.2-beta 發布頁面](https://github.com/jeterchou/steam-zhuyin-keycaps/releases/tag/v0.2.2-beta)，下載 [Windows ZIP](https://github.com/jeterchou/steam-zhuyin-keycaps/releases/download/v0.2.2-beta/SteamZhuyinKeycaps-v0.2.2-beta-Windows.zip) 和 [SHA256SUMS.txt](https://github.com/jeterchou/steam-zhuyin-keycaps/releases/download/v0.2.2-beta/SHA256SUMS.txt)。
2. 在下載資料夾用 PowerShell 執行下列命令，比對 Windows 壓縮檔的 SHA-256。檔案不符或安全軟體警告時請停止。此測試版未簽章，請勿關閉防護或新增例外。

   ```powershell
   Get-FileHash -LiteralPath .\SteamZhuyinKeycaps-v0.2.2-beta-Windows.zip -Algorithm SHA256
   ```

3. 解壓縮到固定位置，以一般使用者執行 `SteamZhuyinKeycaps.exe`。程式在通知區顯示青綠色鍵帽圖示，未開啟鍵盤時不會顯示主視窗。
4. 將 Windows 切換到微軟注音中文模式。在 Big Picture 開啟搜尋欄及 Steam 原生鍵盤，使用預設深色美式 QWERTY 或美式國際配置。讓 Steam 保持在前景，等候約一秒。
5. 確認 Q、U、1、3 分別標有 ㄆ、ㄧ、ㄅ、ˇ。試按 S、U、3 輸入「你」。需要換字時，試用 Shift → ↓ → 候選數字。候選順序由輸入法決定。按虛擬 Enter 後請檢查文字是否保留。

這個工具只顯示鍵位，不切換輸入法、不接管按鍵、不替你確認組字。不同搜尋欄的 Enter 行為可能不同。主程式不依賴 CEF 偵錯、CSSLoader Desktop 或 Steam 安裝目錄寫入權限。

## 設定與移除

![設定視窗，示範 140% 琥珀黃字](docs/settings.png)

雙擊通知區圖示，或右鍵選「設定…」。程式未執行時也能以 `SteamZhuyinKeycaps.exe --settings` 開啟。按「儲存」後切回 Steam。

- **注音大小** 可選 80%、100%、120%、140%。程式依鍵帽空間限制大小。電視上可先試 140% 琥珀黃字。
- **注音顏色** 可選冰晶藍、純粹白、琥珀黃、薄荷綠、櫻花粉。首次使用為 100% 冰晶藍透明底。反白鍵自動使用深色字，亦可勾選深藍底。
- **登入時啟動** 預設關閉。開啟後僅在目前使用者的啟動資料夾建立 `Steam Zhuyin Keycaps.lnk`，不會啟動 Steam。
- **升級** 請先取消登入自啟並儲存，從通知區退出舊版，再替換檔案。v0.1.6 的外觀設定會保留。舊版與新版共用單一執行個體鎖。
- **移除** 取消自啟、儲存並退出後，移除解壓縮的程式。若要清除偏好，再刪除 `%LOCALAPPDATA%\SteamZhuyinKeycaps\appearance.txt`。若程式已搬移，請在 Win+R 輸入 `shell:startup`，確認同名捷徑確實指向本程式後再刪除。

## 相容性與隱私

建議使用 Windows 10 或 11 的互動桌面、.NET Framework 4.8、微軟正黑體和預設縮放。實測範圍見 [測試紀錄](docs/TESTING.md)。本版沒有測遍各 Windows 版本。

- 顯示注音時，每 250 毫秒在本機記憶體分析 Steam 視窗下方區域的像素。該區域可能包含搜尋內容或其他重疊視窗。找不到鍵盤時降低頻率。主程式不保存截圖、不記錄按鍵、不連網，也不包含遙測。
- 看不到注音時請先回到 Steam 前景，解除 Shift，確認佈景和鍵盤配置。游標光暈、HDR、縮放、多螢幕或 Steam 更新可能造成誤差。非 QWERTY 配置即使外形相同仍可能標錯。
- 主機有注音而電視沒有時，請分別記下主機解析度、串流解析度及接收端裝置。只擷取遊戲視窗的模式可能略過外部覆蓋層。遊戲內、受保護畫面及聊天欄不保證支援。

## 從原始碼建置

在 Windows 原始碼根目錄執行 `.\build.cmd`，輸出 `bin\SteamZhuyinKeycaps.exe`。執行 `.\test.cmd` 可編譯並執行獨立測試。兩者使用 Windows .NET Framework 的 C# 編譯器，不需下載套件。已附原創 ICO，只有重建圖示時需要 Python 3 執行 `python assets\icon.py`。

[變更紀錄](CHANGELOG.md) · [回報問題](CONTRIBUTING.md) · [安全說明](SECURITY.md) · [Code signing policy](CODE_SIGNING.md) · [選用 CSS 主題](optional/README.md)

本專案由社群獨立開發，與 Valve 無隸屬或背書關係。程式及原創素材依 [MIT](LICENSE) 授權。Steam 名稱、商標和實機畫面中的第三方介面由各權利人所有。
