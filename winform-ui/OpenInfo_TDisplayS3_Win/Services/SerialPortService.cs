using System;
using System.Diagnostics;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.IO;
using System.Text.RegularExpressions;
using System.Collections.Generic;

namespace OpenInfo_TDisplayS3_Win.Services {
    public class SerialPortService {
        private SerialPort _port;
        public string ActivePortName { get; private set; }

        public event Action<bool, string> ConnectionStateChanged;

        // 將 ESP32 的字串輸出逐行回傳到 UI
        public event Action<string> LineReceived;
        // 累積接收緩衝，按 \n 分行
        private readonly StringBuilder _rxBuf = new StringBuilder();

        // 防止重入的重連旗標
        private volatile bool _reconnecting = false;

        // 對外提供目前連線狀態
        public bool IsConnected => _port != null && _port.IsOpen;

        // 偵測旗標與同步鎖
        private volatile bool _detecting = false;
        private readonly object _sync = new object();

        private System.Threading.Timer _watchTimer;

        public async Task<bool> AutoDetectAsync() {
            return await Task.Run(() => {
                try {
                    _detecting = true;

                    // 多輪重試枚舉 COM 埠，避免裝置插入/驅動載入延遲導致漏掃
                    const int rounds = 10;       // 總共重列 10 次
                    const int waitMs = 300;      // 每輪間隔 300 ms

                    for (int round = 0; round < rounds; round++) {
                        // 每一輪重建 scanned，避免早期輪次的失敗阻止後續輪次重試新出現的埠
                        var scanned = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                        var ports = SerialPort.GetPortNames()
                                              .Distinct(StringComparer.OrdinalIgnoreCase)   // 去重
                                              .OrderByDescending(p => GetComNumber(p))
                                              .ThenByDescending(p => p)
                                              .ToArray();

                        Debug.WriteLine($"[Serial] Ports (round {round + 1}/{rounds}): {string.Join(",", ports)}");

                        foreach (var p in ports) {
                            if (scanned.Contains(p)) continue; // 這個埠在本輪已試過

                            try {
                                var testPort = new SerialPort(p, 115200) {
                                    ReadTimeout = 1500,
                                    WriteTimeout = 1500,
                                    NewLine = "\n",
                                    DtrEnable = false,
                                    RtsEnable = false,
                                    Encoding = Encoding.UTF8
                                };
                                testPort.Open();
                                Debug.WriteLine($"[Serial] Opened {p}");

                                Thread.Sleep(600);
                                string boot = string.Empty;
                                try { boot = testPort.ReadExisting(); } catch { }
                                                           
                                if (!string.IsNullOrEmpty(boot))
                                    Debug.WriteLine($"[Serial] Drain {p}: {boot.Length} chars");

                                if (!string.IsNullOrEmpty(boot) &&
                                    boot.IndexOf("TDISPLAYS3", StringComparison.OrdinalIgnoreCase) >= 0) {
                                    lock (_sync) {
                                        _port = testPort;
                                        ActivePortName = p;
                                    }
                                    try { _port.DataReceived += Port_DataReceived; } catch { }
                                    _detecting = false;
                                    Debug.WriteLine("[Serial] Detected by boot drain (TDISPLAYS3).");
                                    StartWatch();

                                    return true;
                                }

                                // 嘗試握手
                                if (TryHandshake(testPort)) {
                                    lock (_sync) {
                                        _port = testPort;     // 成功：指派為活動埠
                                        ActivePortName = p;
                                    }
                                    try { _port.DataReceived += Port_DataReceived; } catch { }
                                    _detecting = false;
                                    Debug.WriteLine("[Serial] T-Display S3 detected.");
                                    StartWatch();
                                    return true;
                                }

                                try { testPort.Close(); } catch { }
                                testPort.Dispose();
                                scanned.Add(p);
                            }
                            catch (TimeoutException) {
                                Debug.WriteLine($"[Serial] Timeout on {p}");
                                scanned.Add(p);
                            }
                            catch (IOException ex) {
                                Debug.WriteLine($"[Serial] IO Error on {p}: {ex.Message}");
                                scanned.Add(p);
                            }
                            catch (Exception ex) {
                                Debug.WriteLine($"[Serial] Error on {p}: {ex.Message}");
                                scanned.Add(p);
                            }
                        }

                        Thread.Sleep(waitMs);
                    }

                    return false;
                }
                catch (Exception ex) {
                    Debug.WriteLine($"[Serial] AutoDetect failed: {ex}");
                    return false;
                }
                finally {
                    _detecting = false;
                }
            });
        }


        // 握手方法，累積 ReadExisting，忽略 boot 訊息，在時間窗內搜尋目標字串
        private bool TryHandshake(SerialPort sp) {
            const string targetA = "TDISPLAYS3";

            for (int attempt = 0; attempt < 3; attempt++) {
                try {
                    sp.WriteLine("WHO");
                }
                catch (Exception ex) {
                    Debug.WriteLine($"[Serial] Write WHO error: {ex.Message}");
                }

                var sw = Stopwatch.StartNew();
                var buf = new StringBuilder();

                while (sw.ElapsedMilliseconds < 3000) { // 加長至 3000ms
                    try {
                        var s = sp.ReadExisting();
                        if (!string.IsNullOrEmpty(s)) {
                            buf.Append(s);
                            string hay = buf.ToString();

                            // 忽略常見 boot 訊息 (ESP-ROM, SPIWP:, load:, entry )
                            // 直接檢查是否出現目標字串
                            if (hay.IndexOf(targetA, StringComparison.OrdinalIgnoreCase) >= 0) {
                                return true;
                            }
                        }
                    }
                    catch (TimeoutException) { /* 繼續輪詢 */ }
                    catch (Exception ex) {
                        Debug.WriteLine($"[Serial] ReadExisting error: {ex.Message}");
                        break;
                    }
                    Thread.Sleep(80); // 稍放慢輪詢，降低 CPU
                }
            }
            return false;
        }

        // 解析 "COM<number>"，返回數字；若非標準命名則回傳 -1
        private static int GetComNumber(string name) {
            var m = Regex.Match(name ?? string.Empty, @"^COM(\d+)$", RegexOptions.IgnoreCase);
            return m.Success ? int.Parse(m.Groups[1].Value) : -1;
        }

        // 檢查指定 COM 埠是否仍存在於系統
        private static bool PortExists(string name) {
            try {
                return SerialPort.GetPortNames().Any(p => string.Equals(p, name, StringComparison.OrdinalIgnoreCase));
            }
            catch {
                return false;
            }
        }

        // 啟動背景監看
        private void StartWatch() {
            try {
                StopWatch(); // 保險：先停再起
                _watchTimer = new System.Threading.Timer(_ => {
                    try {
                        // 避免偵測/重連期間重入
                        if (_detecting || _reconnecting) return;

                        // 尚未連線，不監看
                        if (_port == null || string.IsNullOrEmpty(ActivePortName)) return;

                        // 檢查埠是否存在或仍開啟
                        bool missing = !PortExists(ActivePortName) || !_port.IsOpen;
                        if (missing) {
                            Debug.WriteLine("[Serial] Watcher: port missing, scheduling reconnect.");
                            // 讓 UI 立即反映
                            ConnectionStateChanged?.Invoke(false, null);
                            // 啟動重連 (內部會 Disconnect)
                            ScheduleReconnect("watcher-missing");
                        }
                    }
                    catch (Exception ex) {
                        Debug.WriteLine($"[Serial] Watcher error: {ex.Message}");
                    }
                }, null, 300, 300); // 每 300ms 監看
            }
            catch (Exception ex) {
                Debug.WriteLine($"[Serial] StartWatch error: {ex.Message}");
            }
        }

        // 停止背景監看
        private void StopWatch() {
            try {
                _watchTimer?.Change(System.Threading.Timeout.Infinite, System.Threading.Timeout.Infinite);
                _watchTimer?.Dispose();
                _watchTimer = null;
            }
            catch { }
        }

        public void Disconnect() {
            try {
                StopWatch();
                if (_port != null) {
                    lock (_sync) {
                        if (_port != null) {
                            try { _port.DataReceived -= Port_DataReceived; } catch { }
                            _rxBuf.Clear();
                            if (_port.IsOpen) _port.Close();
                            _port.Dispose();
                            _port = null;
                            ActivePortName = null;
                        }
                    }
                    ConnectionStateChanged?.Invoke(false, null);
                }
            }
            catch (Exception ex) {
                Debug.WriteLine($"[Serial] Disconnect error: {ex.Message}");
            }
        }

        public void SendLine(string line) {
            lock (_sync) {
                if (_port == null || !_port.IsOpen) {
                    ScheduleReconnect("port-not-open");
                    return;
                }

                // 若 ActivePortName 已不在系統埠清單，視為拔除
                if (!string.IsNullOrEmpty(ActivePortName) && !PortExists(ActivePortName)) {
                    Debug.WriteLine("[Serial] Active port vanished.");
                    ConnectionStateChanged?.Invoke(false, null); // 讓 UI 立即反映未連線
                    ScheduleReconnect("port-removed");
                    return;
                }

                // 嘗試觸發 OS 層斷線例外（部分狀況 IsOpen 仍為 true）
                try {
                    var _ = _port.BytesToRead; // 讀屬性即可；拔線時常拋出 IOException
                }
                catch (Exception ex) {
                    Debug.WriteLine($"[Serial] Port health check failed: {ex.Message}");
                    ConnectionStateChanged?.Invoke(false, null);
                    ScheduleReconnect("health-check-failed");
                    return;
                }

                try {
                    _port.WriteLine(line);
                }
                catch (Exception ex) {
                    Debug.WriteLine($"[Serial] Send error: {ex.Message}");
                    ScheduleReconnect("send-error");
                }
            }
        }

        // 背景重連 (有退避，防重入)
        private async void ScheduleReconnect(string reason) {
            if (_reconnecting) return;
            if (_detecting) {
                Debug.WriteLine("[Serial] Skip ScheduleReconnect: detecting in progress.");
                return;
            }

            _reconnecting = true;
            Debug.WriteLine($"[Serial] ScheduleReconnect due to {reason}");
            StopWatch(); // 避免監看在重連過程中重入

            try {
                // 先斷線，避免占用舊 Port
                Disconnect();

                bool ok = false;
                for (int i = 0; i < 5 && !ok; i++) {
                    ok = await AutoDetectAsync();
                    if (!ok) await Task.Delay(1000); // 1 秒退避
                }

                if (ok) {
                    Debug.WriteLine($"[Serial] Reconnected on {ActivePortName}");
                    ConnectionStateChanged?.Invoke(true, ActivePortName);
                    StartWatch(); // 新連線建立後重新啟動監看

                }
                else {
                    Debug.WriteLine("[Serial] Reconnect failed after retries.");
                    ConnectionStateChanged?.Invoke(false, null);
                }
            }
            catch (Exception ex) {
                Debug.WriteLine($"[Serial] Reconnect error: {ex.Message}");
                ConnectionStateChanged?.Invoke(false, null);
            }
            finally {
                _reconnecting = false;
            }
        }

        // 對外提供的手動重連介面 (防重入)
        public async Task<bool> ReconnectAsync() {
            if (_reconnecting) {
                Debug.WriteLine("[Serial] Reconnect already in progress.");
                return false;
            }
            _reconnecting = true;
            try {
                // 若目前已連線且埠仍存在，先以現有連線做握手測試，不關閉/重開埠
                if (IsConnected && !string.IsNullOrEmpty(ActivePortName) && PortExists(ActivePortName)) {
                    try {
                        if (TryHandshake(_port)) {
                            Debug.WriteLine($"[Serial] Handshake OK on existing port: {ActivePortName}");
                            ConnectionStateChanged?.Invoke(true, ActivePortName);
                            StartWatch();

                            return true;
                        }
                    }
                    catch (Exception ex) {
                        Debug.WriteLine($"[Serial] Existing port handshake failed: {ex.Message}");
                        // 繼續走斷線重掃
                    }
                }

                Disconnect();
                var ok = await AutoDetectAsync();
                if (ok) {
                    Debug.WriteLine($"[Serial] Manual reconnect success: {ActivePortName}");
                    ConnectionStateChanged?.Invoke(true, ActivePortName);
                    StartWatch();

                }
                else {
                    Debug.WriteLine("[Serial] Manual reconnect failed.");
                    ConnectionStateChanged?.Invoke(false, null);
                }
                return ok;
            }
            catch (Exception ex) {
                Debug.WriteLine($"[Serial] ReconnectAsync error: {ex.Message}");
                ConnectionStateChanged?.Invoke(false, null);
                return false;
            }
            finally {
                _reconnecting = false;
            }
        }

        // 將 ReadExisting 的字串按換行分段，逐行回傳
        private void Port_DataReceived(object sender, SerialDataReceivedEventArgs e) {
            try {
                string chunk = null;
                lock (_sync) {
                    if (_port == null || !_port.IsOpen) return;
                    try { chunk = _port.ReadExisting(); }
                    catch { return; }
                }
                if (string.IsNullOrEmpty(chunk)) return;

                _rxBuf.Append(chunk);
                var buf = _rxBuf.ToString();

                // 找到最後一個換行，避免半行被截斷
                int lastNl = buf.LastIndexOf('\n');
                if (lastNl >= 0) {
                    var linesPart = buf.Substring(0, lastNl).Replace("\r", "");
                    var lines = linesPart.Split('\n');
                    foreach (var line in lines) {
                        var ln = line?.Trim();
                        if (!string.IsNullOrEmpty(ln)) {
                            try { LineReceived?.Invoke(ln); }
                            catch (Exception ex) { Debug.WriteLine($"[Serial] LineReceived handler error: {ex.Message}"); }
                        }
                    }
                    // 保留未完成的最後半行
                    _rxBuf.Clear();
                    _rxBuf.Append(buf.Substring(lastNl + 1));
                }
            }
            catch (Exception ex) {
                Debug.WriteLine($"[Serial] DataReceived error: {ex.Message}");
            }
        }

    }
}
