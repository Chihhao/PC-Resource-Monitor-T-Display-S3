# 🖥️ PC Resource Monitor for T-Display S3

[![License](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)  [![Platform](https://img.shields.io/badge/platform-ESP32--S3-green.svg)](https://www.espressif.com/)  [![Language](https://img.shields.io/badge/language-C%2B%2B%20%7C%20C%23-orange.svg)]()  

![Project Demo](images/demo.gif)  

這是一個基於 **LILYGO T-Display S3** 開發板的電腦資源監控專案。  
透過 USB Serial 連接，配合 Windows 端應用程式，將電腦的 CPU、RAM、Disk、Network 等硬體資訊即時顯示在 ESP32-S3 的彩色螢幕上。  

## 📸 截圖 (Screenshots)

### 儀表板模式  
![Dashboard](images/dashboard.jpg)  

### 時鐘模式  
![Clock](images/clock.jpg)  

### 大圖監控模式  
![Graph](images/graph.jpg)  

### Windows 監控軟體介面
![Windows Client UI](images/win_ui.png)

## 📂 專案結構 (Project Structure)

- **`arduino-code/`**: ESP32-S3 的韌體原始碼 (.ino)。
- **`winform-ui/`**: Windows 端監控軟體原始碼 (C#)。
- **`mac-test-py/`**: Mac/Linux 測試用的 Python 腳本。
- **`images/`**: 專案截圖與資源。

## ✨ 功能特色 (Features)

### **Windows 監控客戶端**：
- 使用 C# (WinForms) 開發，基於 `LibreHardwareMonitor` 函式庫。
- 支援自動偵測並傳送 CPU、GPU、記憶體 (RAM) 等關鍵數據。
- 透過 Serial Port (USB) 與開發板通訊。

### **T-Display S3 顯示**：
- **即時儀表板**：充分利用 170x320 IPS 彩色螢幕顯示各項硬體數值。
- **高效能繪圖**：使用 `TFT_eSPI` 函式庫進行流暢的畫面更新。
- **硬體資訊解析**：接收並解析來自 PC 端的數據封包。

## 🛠️ 硬體需求 (Hardware Required)

- **LILYGO T-Display S3** (Touch 或 Non-Touch 版本)
- USB Type-C 傳輸線 (需支援資料傳輸)
- Windows PC

## 📦 軟體依賴 (Software Dependencies)

### 1. 韌體端 (Firmware)
- **開發環境**: Arduino IDE (v2.3.7) 或 PlatformIO
- **ESP32 Board Manager**: v2.0.11
- **必要函式庫**:
  - `TFT_eSPI` (v2.5.43): 用於驅動 ST7789 螢幕。
  - `ArduinoJson` (v7.4.2): 用於解析 JSON 數據。

### 2. 電腦端 (PC Client)
- **作業系統**: Windows 10 / 11
- **執行環境**: .NET Framework 4.7.2
- **核心組件**: `LibreHardwareMonitorLib` (已包含於專案中)

## 🚀 安裝與使用指南 (Installation)

### 步驟 1: 燒錄韌體 (Firmware)
1. 使用 Arduino IDE 開啟本專案的韌體代碼。
2. 設定 `TFT_eSPI` 函式庫：
   - 開啟 `User_Setup_Select.h` 檔案。
   - **註解掉**：`#include <User_Setup.h>`。
   - **取消註解**：`#include <User_Setups/Setup206_LilyGo_T_Display_S3.h>`。
3. 將 T-Display S3 連接至電腦，選擇對應的 COM Port 並上傳程式。

### 步驟 2: 執行監控程式 (PC App)
1. 進入 `winform-ui/OpenInfo_TDisplayS3_Win` 資料夾。
2. 編譯或直接執行應用程式 (通常位於 `bin/Debug` 或 `bin/Release` 下的 `.exe` 檔)。
3. 應用程式將會自動尋找已連接的 T-Display S3 並開始傳送監控資料。

## 🎮 功能操作 (Controls)

- **實體按鈕操作**：
  - **Boot 按鈕 (GPIO 0)**: 短按切換顯示主題 (Dashboard / Clock / Graph)。
  - **IO14 按鈕**: 短按翻轉螢幕方向 (180度)。
- **軟體控制 (PC端)**：
  - **亮度調節**：支援透過軟體介面即時調整螢幕背光亮度。
  - **模式切換**：可直接點選切換三種儀表板主題 (Dashboard / Clock / Graph)。
  - **睡眠控制**：支援一鍵關閉螢幕進入省電模式。
  - **自動排程**：具備定時自動切換顯示模式的功能。

## 3D 列印外殼 (3D Printed Case)

![3D Case](images/case.png)  
* **模型連結**: [Tinkercad - T-Display S3 Case](https://www.tinkercad.com/things/lBB5gIldjSL-t-display-s3-case)

## 🐧 Mac / Linux 使用者
本專案主要支援 Windows。若您使用 macOS 或 Linux，可參考 `mac-test-py` 資料夾中的 Python 腳本 (`test.py`) 進行測試，或作為開發 Python 客戶端的基礎。

## ❓ 常見問題 (Troubleshooting)

**Q: 燒錄後螢幕全黑或無法顯示？**
A: 請務必檢查 `TFT_eSPI` 的 `User_Setup_Select.h` 檔案，確認已取消註解 `Setup206_LilyGo_T_Display_S3.h`。

**Q: 電腦端顯示 "Access Denied" 或無法連線？**
A: 請確認沒有其他軟體 (如 Arduino Serial Monitor 或 Cura) 正在佔用該 COM Port。ß