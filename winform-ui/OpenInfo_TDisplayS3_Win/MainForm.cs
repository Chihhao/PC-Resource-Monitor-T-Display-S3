using System;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using OpenInfo_TDisplayS3_Win.Services;
using OpenInfo_TDisplayS3_Win.Models;
using Newtonsoft.Json;
using System.Globalization;
using System.Collections.Generic;

namespace OpenInfo_TDisplayS3_Win {
    public partial class MainForm : Form {
        private readonly HardwareMonitorService hardwareService = new HardwareMonitorService();
        private readonly SerialPortService serialService = new SerialPortService();

        private System.Windows.Forms.Timer timerSchedule;
        private DateTime _scheduleDay = DateTime.Today;
        private HashSet<string> _scheduleFired = new HashSet<string>();

        public MainForm() {
            InitializeComponent();
        }

        private async void MainForm_Load(object sender, EventArgs e) {
            try {
                Debug.Listeners.Add(new RichTextBoxTraceListener(rtbLog));

                hardwareService.Open();
                lblStatus.Text = "狀態：掃描裝置中...";
                Debug.WriteLine("[Init] Hardware service opened.");

                // hardwareService.DumpClockSensors(3);

                serialService.ConnectionStateChanged += OnSerialConnectionChanged;
                serialService.LineReceived += OnSerialLineReceived;

                // 啟動排程 Timer (每 5 秒檢查一次)
                timerSchedule = new Timer();
                timerSchedule.Interval = 5000;
                timerSchedule.Tick += TimerSchedule_Tick;
                timerSchedule.Start();

                // lbF1.Click += (s, ev) => SendUiCommand("BL-0");
                lbF1.Click += (s, ev) => SendUiCommand("SLEEP");
                lbF2.Click += (s, ev) => SendUiCommand("FLIP");
                lbF3.Click += (s, ev) => { SendUiCommand("MODE1"); SendUiCommand("BL-100"); };
                lbF4.Click += (s, ev) => { SendUiCommand("MODE2"); SendUiCommand("BL-50"); };
                lbF5.Click += (s, ev) => { SendUiCommand("MODE3"); SendUiCommand("BL-100"); };
                lbF6.Click += (s, ev) => SendUiCommand("BL-33");
                lbF7.Click += (s, ev) => SendUiCommand("BL-66");
                lbF8.Click += (s, ev) => SendUiCommand("BL-100");

                var ok = await serialService.AutoDetectAsync();
                if (ok) {
                    lblStatus.Text = $"狀態：已連線 ({serialService.ActivePortName})";
                    // notifyIcon.ShowBalloonTip(500);
                    timerSend.Start();
                }
                else {
                    lblStatus.Text = "狀態：未偵測到 T-Display S3";
                }
            }
            catch (Exception ex) {
                Debug.WriteLine($"[Error] MainForm_Load: {ex}");
                lblStatus.Text = $"狀態：錯誤 - {ex.Message}";
            }
        }

        private void timerSend_Tick(object sender, EventArgs e) {
            try {

                if (!serialService.IsConnected) return;

                var snap = hardwareService.ReadSnapshot();
                var payload = new TelemetryPayload {
                    sys = new TelemetrySys {
                        date = DateTime.Now.ToString("yyyy/MM/dd (ddd)", new CultureInfo("en-US")),
                        time = $"{DateTime.Now:HH:mm:ss}"
                    },
                    cpu = new TelemetryCpu {
                        load = Math.Round(snap.CpuLoad, 1),
                        freq = Math.Round(snap.CpuFreq, 0)   // MHz
                    },
                    ram = new TelemetryRam {
                        load = Math.Round(snap.RamLoad, 1),
                        used = Math.Round(snap.RamUsedGB, 1),
                        total = Math.Round(snap.RamTotalGB, 1)
                    },
                    disk = new TelemetryDisk {
                        // MB/s 保留 3 位小數，避免小流量被四捨五入為 0.0
                        read = Math.Round(snap.DiskReadMBps, 3),
                        write = Math.Round(snap.DiskWriteMBps, 3)
                    },
                    net = new TelemetryNet {
                        // MB/s 保留 3 位小數，ESP 端會自動換算顯示 K/M/G/s
                        dl = Math.Round(snap.NetDownloadMBps, 3),
                        ul = Math.Round(snap.NetUploadMBps, 3)
                    }
                };

                string json = JsonConvert.SerializeObject(payload);
                serialService.SendLine(json);
                if (chkShowTx.Checked) {
                    Debug.WriteLine($"[TX] {json}");
                }
            }
            catch (Exception ex) {
                Debug.WriteLine($"[Error] timerSend_Tick: {ex}");
                lblStatus.Text = $"狀態：傳送錯誤 - {ex.Message}";
            }
        }

        private async void btnReconnect_Click(object sender, EventArgs e) {
            try {
                timerSend.Stop();

                if (serialService.IsConnected) {
                    serialService.SendLine("BYE");
                    System.Threading.Thread.Sleep(50);
                    Debug.WriteLine("[TX] BYE (reconnect)");
                }

                serialService.Disconnect();
                lblStatus.Text = "狀態：重新掃描裝置...";
                var ok = await serialService.ReconnectAsync(); 
                if (ok) {
                    lblStatus.Text = $"狀態：已連線 ({serialService.ActivePortName})";
                    timerSend.Start();
                }
                else {
                    lblStatus.Text = "狀態：未偵測到 T-Display S3";
                }
            }
            catch (Exception ex) {
                Debug.WriteLine($"[Error] btnReconnect_Click: {ex}");
                lblStatus.Text = $"狀態：錯誤 - {ex.Message}";
            }
        }

        private void btnExit_Click(object sender, EventArgs e) {
            // 直接退出
            try {
                if (serialService.IsConnected) {
                    serialService.SendLine("BYE");
                    System.Threading.Thread.Sleep(50);
                    Debug.WriteLine("[TX] BYE (exit)");
                }
                timerSend.Stop();
                serialService.Disconnect();
            }
            catch { }
            Application.Exit();
        }

        private void btnMinimize_Click(object sender, EventArgs e) {
            this.Hide();
            // notifyIcon.ShowBalloonTip(1500);
        }

         private void notifyIcon_DoubleClick(object sender, EventArgs e) {
            ShowMainWindow();
        }

        private void trayShowItem_Click(object sender, EventArgs e) {
            ShowMainWindow();
        }

        private async void trayReconnectItem_Click(object sender, EventArgs e) {
            await DoReconnectAsync();
        }

        private void trayExitItem_Click(object sender, EventArgs e) {
            btnExit_Click(sender, e);
        }

        // 送出 UI 指令到 ESP32
        private void SendUiCommand(string cmd) {
            try {
                if (serialService.IsConnected) {
                    serialService.SendLine(cmd);
                    Debug.WriteLine($"[TX] {cmd}");
                }
                else {
                    Debug.WriteLine($"[TX] skipped ({cmd}) - not connected");
                }
            }
            catch (Exception ex) {
                Debug.WriteLine($"[Error] SendUiCommand({cmd}): {ex.Message}");
            }
        }

        // 顯示 ESP32 端傳來的每一行輸出
        private void OnSerialLineReceived(string line) {
            if (this.InvokeRequired) {
                this.BeginInvoke(new Action(() => OnSerialLineReceived(line)));
                return;
            }
            Debug.WriteLine($"[RX] {line}");
        }

        // 排程觸發 (周一至周五)
        // 08:00 → MODE1, 12:00 → MODE2, 12:59 → MODE1, 17:31 → SLEEP
        private void TimerSchedule_Tick(object sender, EventArgs e) {
            try {
                var now = DateTime.Now;

                // 跨日重置
                if (now.Date != _scheduleDay.Date) {
                    _scheduleDay = now.Date;
                    _scheduleFired.Clear();
                }

                // 僅周一至周五
                var dow = now.DayOfWeek;
                if (dow < DayOfWeek.Monday || dow > DayOfWeek.Friday) return;

                string hhmm = now.ToString("HH:mm");
                string cmd = null;
                if (hhmm == "08:00") cmd = "MODE1";
                else if (hhmm == "12:00") cmd = "MODE2";
                else if (hhmm == "12:59") cmd = "MODE1";
                else if (hhmm == "17:31") cmd = "SLEEP";

                if (cmd == null) return;

                string key = $"{now:yyyy-MM-dd} {hhmm} {cmd}";
                if (_scheduleFired.Contains(key)) return; // 避免同分鐘重複觸發

                SendUiCommand(cmd);
                _scheduleFired.Add(key);
                Debug.WriteLine($"[Schedule] Fired {cmd} at {hhmm}");
            }
            catch (Exception ex) {
                Debug.WriteLine($"[Error] TimerSchedule_Tick: {ex}");
            }
        }

        private async System.Threading.Tasks.Task DoReconnectAsync() {
            try {
                timerSend.Stop();
                if (serialService.IsConnected) {
                    serialService.SendLine("BYE");
                    System.Threading.Thread.Sleep(50);
                    Debug.WriteLine("[TX] BYE (tray-reconnect)");
                }

                serialService.Disconnect();
                lblStatus.Text = "狀態：背景重新連線...";
                var ok = await serialService.ReconnectAsync();  
                if (ok) {
                    lblStatus.Text = $"狀態：已連線 ({serialService.ActivePortName})";
                    timerSend.Start();
                }
                else {
                    lblStatus.Text = "狀態：未偵測到 T-Display S3";
                }
            }
            catch (Exception ex) {
                Debug.WriteLine($"[Error] DoReconnectAsync: {ex}");
                lblStatus.Text = $"狀態：錯誤 - {ex.Message}";
            }
        }

        private void OnSerialConnectionChanged(bool connected, string portName) {
            // 跨執行緒安全更新
            if (this.InvokeRequired) {
                this.BeginInvoke(new Action(() => OnSerialConnectionChanged(connected, portName)));
                return;
            }

            if (connected) {
                lblStatus.Text = $"狀態：已連線 ({portName})";
                if (!timerSend.Enabled) timerSend.Start();
                // notifyIcon.ShowBalloonTip(500);
            }
            else {
                lblStatus.Text = "狀態：連線中斷，嘗試重連中...";
                if (timerSend.Enabled) timerSend.Stop();
            }
        }

        private void ShowMainWindow() {
            this.Show();
            this.WindowState = FormWindowState.Normal;
            this.Activate();
        }



        private class RichTextBoxTraceListener : TraceListener {
            private readonly RichTextBox _rtb;

            public RichTextBoxTraceListener(RichTextBox rtb) {
                _rtb = rtb;
            }

            public override void Write(string message) {
                Append(message);
            }

            public override void WriteLine(string message) {
                Append(message + Environment.NewLine);
            }

            private void Append(string text) {
                if (_rtb == null || _rtb.IsDisposed) return;
                try {
                    if (_rtb.InvokeRequired) {
                        _rtb.BeginInvoke(new Action(() => Append(text)));
                    }
                    else {
                        _rtb.AppendText(text);
                        _rtb.SelectionStart = _rtb.TextLength;
                        _rtb.ScrollToCaret();
                    }
                }
                catch { /* 忽略 UI 關閉時的例外 */ }
            }
        }

        // 使無邊框視窗可拖曳
        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HTCAPTION = 0x2;

        // 非用戶端區 (Non-client) 相關
        private const int WM_NCCALCSIZE = 0x0083;
        private const int WM_NCPAINT = 0x0085;
        private const int WM_NCACTIVATE = 0x0086;

        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();
        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        private void panelTitleBar_MouseDown(object sender, MouseEventArgs e) {
            if (e.Button == MouseButtons.Left) {
                ReleaseCapture();
                SendMessage(this.Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
            }
        }

        // 右下角縮放狀態
        private bool _resizing = false;
        private Point _resizeStartMouse;
        private Size _resizeStartSize;

        // 右下角縮放三角形繪製
        private void pResizeGrip_Paint(object sender, PaintEventArgs e) {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            var rc = ((Control)sender).ClientRectangle;

            using (var pen = new Pen(Color.Gold, 1)) {
                // 畫三條斜線形成三角形視覺
                g.DrawLine(pen, rc.Right - 2, rc.Top + 6, rc.Left + 6, rc.Bottom - 2);
                g.DrawLine(pen, rc.Right - 2, rc.Top + 10, rc.Left + 10, rc.Bottom - 2);
                g.DrawLine(pen, rc.Right - 2, rc.Top + 14, rc.Left + 14, rc.Bottom - 2);
            }
        }

        // 按下開始縮放
        private void pResizeGrip_MouseDown(object sender, MouseEventArgs e) {
            if (e.Button == MouseButtons.Left) {
                _resizing = true;
                _resizeStartMouse = Control.MousePosition;
                _resizeStartSize = this.Size;
                ((Control)sender).Capture = true;
            }
        }

        // 拖曳縮放
        private void pResizeGrip_MouseMove(object sender, MouseEventArgs e) {
            if (_resizing) {
                var cur = Control.MousePosition;
                int dx = cur.X - _resizeStartMouse.X;
                int dy = cur.Y - _resizeStartMouse.Y;

                int newW = _resizeStartSize.Width + dx;
                int newH = _resizeStartSize.Height + dy;

                // 套用最小尺寸限制
                newW = Math.Max(this.MinimumSize.Width, newW);
                newH = Math.Max(this.MinimumSize.Height, newH);

                this.Size = new Size(newW, newH);
            }
        }

        // 放開停止縮放
        private void pResizeGrip_MouseUp(object sender, MouseEventArgs e) {
            _resizing = false;
            ((Control)sender).Capture = false;
        }


    }
}
