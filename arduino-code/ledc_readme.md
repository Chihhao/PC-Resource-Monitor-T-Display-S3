### LCD 背光控制 API 說明 (ESP32 LEDC)

#### 硬體對應與前置條件
- LCD_POWER_ON: IO15 (高電位啟用 LCD 電源與背光供電)
- LCD_BL: IO38 (以 LEDC PWM 控制背光亮度)
- 前置條件:
  - IO15 必須設為 OUTPUT 並拉高後才有背光電源。
  - LEDC 建議設定頻率 10 kHz、解析度 8-bit (占空比 0..255)。

---

### 介面總覽
- powerOnLCD(): 啟用 LCD 電源。
- powerOffLCD(): 關閉 LCD 電源。
- backlightInit(channel, freqHz, resolutionBits, pin): 初始化背光 PWM。
- setBrightnessDuty(duty): 以占空比設定亮度。
- setBrightnessPercent(percent, gamma): 以百分比設定亮度，可選擇 gamma 校正。
- getBrightnessDuty(): 取得目前占空比。
- getBrightnessPercent(): 取得目前百分比。

---

### 詳細規格

#### powerOnLCD()
- 功能: 將 IO15 設為高電位以開啟 LCD 電源。
- 前置: IO15 已配置為 OUTPUT。
- 副作用: LCD 與背光電源上電。未初始化 LEDC 前背光可能維持上次狀態或為默認值。

#### powerOffLCD()
- 功能: 將 IO15 設為低電位以關閉 LCD 電源。
- 副作用:
  - 背光與 LCD 關閉。
  - 重新開啟後需要確保已呼叫 backlightInit 與 setBrightnessDuty 或 setBrightnessPercent。

#### backlightInit(channel, freqHz, resolutionBits, pin)
- 功能: 初始化 LEDC PWM 並綁定 IO38 作為背光控制輸出。
- 參數:
  - channel: LEDC 通道 (建議使用 0)。
  - freqHz: PWM 頻率 (建議 10000)。
  - resolutionBits: 解析度位數 (建議 8)。
  - pin: 背光腳位 (固定為 IO38)。
- 行為:
  - 僅需在系統啟動時呼叫一次。
  - 初始化後若需改變亮度，使用 setBrightnessDuty 或 setBrightnessPercent。

#### setBrightnessDuty(duty)
- 功能: 以占空比直接設定亮度。
- 參數:
  - duty: 0..(2^resolutionBits - 1)，在 8-bit 時為 0..255。
- 建議範圍:
  - 50..240 (避免過暗導致誤判為熄滅，並避免過亮造成雜訊)。
- 相容性:
  - 若硬體為反相驅動 (低電位越亮)，可改為用 (maxDuty - duty) 的邏輯寫入。

#### setBrightnessPercent(percent, gamma)
- 功能: 以 0..100 百分比設定亮度，提供可選 gamma 校正以符合人眼感知。
- 參數:
  - percent: 0..100。
  - gamma: 浮點數 (常用 2.2)，若未提供則使用線性對應。
- 對應邏輯:
  - 線性: duty = minDuty + (percent / 100) * (maxDuty - minDuty)。
  - gamma: duty = minDuty + (percent / 100)^(1 / gamma) * (maxDuty - minDuty)。
- 建議 minDuty = 50、maxDuty = 240。

#### getBrightnessDuty()
- 功能: 取得目前使用中的占空比。
- 備註: 需由應用側維護當前 duty 數值或從 LEDC 狀態同步。

#### getBrightnessPercent()
- 功能: 取得目前百分比亮度。
- 備註: 依應用設定的 minDuty、maxDuty 與 gamma 反推計算。

---

### 呼叫順序與狀態管理
- 建議序列:
  1) powerOnLCD()
  2) backlightInit(channel, freqHz, resolutionBits, IO38)
  3) setBrightnessDuty 或 setBrightnessPercent
- 關機:
  - 可先將亮度降至安全值，再呼叫 powerOffLCD()。
- 重新開機:
  - 再次呼叫 powerOnLCD() 與 backlightInit()，並設定期望亮度。

---

### 建議設定與限制
- 頻率: 10 kHz 可避免可見閃爍並降低噪音。
- 解析度: 8-bit 足夠平滑且占用資源低。
- 亮度邊界: duty 建議在 50..240 間運作。
- 反相檢查: 若設定 duty 增加卻變暗，代表硬體反相，需採用反相寫入。
- 單次初始化: backlightInit 只需執行一次，改變亮度請僅用 setBrightnessDuty 或 setBrightnessPercent。

---

### 測試與驗證
- 通電測試:
  - 呼叫 powerOnLCD() 後背光應可被 setBrightnessDuty 改變。
- 亮度線性驗證:
  - 以 25%、50%、75%、100% 依序設定 percent，確認肉眼亮度遞增。
- Gamma 效果:
  - 設定 gamma = 2.2，在低亮度區應有更平滑變化。
- 反相檢測:
  - 連續提升 duty 或 percent，若亮度降低即為反相，調整寫入邏輯。