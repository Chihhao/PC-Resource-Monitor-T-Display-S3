using System;
using System.Linq;
using System.Diagnostics;
using LibreHardwareMonitor.Hardware;
using System.Net;
using System.Net.NetworkInformation;
using Microsoft.VisualBasic.Devices;
using System.Management;
using System.Threading;

namespace OpenInfo_TDisplayS3_Win.Services {
    public class HardwareSnapshot {
        public double CpuLoad { get; set; }
        public double CpuTemp { get; set; }
        public double CpuFreq { get; set; }  // MHz
        public double RamLoad { get; set; }
        public double RamUsedGB { get; set; }
        public double RamTotalGB { get; set; }
        public double DiskReadMBps { get; set; }
        public double DiskWriteMBps { get; set; }
        public double NetDownloadMBps { get; set; }
        public double NetUploadMBps { get; set; }
    }

    public class HardwareMonitorService {
        private readonly LibreHardwareMonitor.Hardware.Computer _computer;

        // 磁碟效能計數器 (_Total 聚合)
        private PerformanceCounter _pcDiskRead;
        private PerformanceCounter _pcDiskWrite;
        private bool _pcDiskInited = false;

        // CPU 目前頻率 (MHz)
        private PerformanceCounter _pcCpuFreq;
        private bool _pcCpuFreqInited = false;
        // % of Maximum Frequency
        private PerformanceCounter _pcCpuMaxPct;
        private bool _pcCpuMaxPctInited = false;
        // CPU 最大時脈 (MHz) from WMI
        private int _cpuMaxMHz = 0;
        // % Processor Performance (可超過 100%)
        private PerformanceCounter _pcCpuPerfPct;
        private bool _pcCpuPerfPctInited = false;

        private double _totalRamGB = 0;

        public HardwareMonitorService() {
            _computer = new LibreHardwareMonitor.Hardware.Computer {
                IsCpuEnabled = true,
                IsMemoryEnabled = true,
                IsStorageEnabled = true,
                IsNetworkEnabled = true,
                IsMotherboardEnabled = true,
                IsControllerEnabled = false      // 修改後
            };
        }

        public void Open() {
            _computer.Open();
            Debug.WriteLine("[Hardware] Computer opened.");

            // 取得總實體記憶體 (GB)
            try {
                var ci = new ComputerInfo();
                _totalRamGB = ci.TotalPhysicalMemory / 1024.0 / 1024.0 / 1024.0;
                Debug.WriteLine($"[Memory] Total RAM: {_totalRamGB:F1} GB");
            }
            catch (Exception ex) {
                Debug.WriteLine($"[Memory] Total RAM detect failed: {ex.Message}");
            }

            // 初始化一次主要 NIC
            RefreshPrimaryNicKeyword();

            try {
                _pcDiskRead = new PerformanceCounter("PhysicalDisk", "Disk Read Bytes/sec", "_Total");
                _pcDiskWrite = new PerformanceCounter("PhysicalDisk", "Disk Write Bytes/sec", "_Total");
                _pcDiskRead.ReadOnly = true;
                _pcDiskWrite.ReadOnly = true;

                // 暖機：第一次 NextValue 通常為 0
                _pcDiskRead.NextValue();
                _pcDiskWrite.NextValue();

                _pcDiskInited = true;
                // Debug.WriteLine("[Disk] PerformanceCounter initialized (_Total).");
            }
            catch (Exception ex) {
                _pcDiskInited = false;
                Debug.WriteLine($"[Disk] PerfCounter init failed: {ex.Message}");
            }

            // 初始化 CPU 頻率計數器 (Processor Information → Processor Frequency, _Total)
            try {
                _pcCpuFreq = new PerformanceCounter("Processor Information", "Processor Frequency", "_Total");
                _pcCpuFreq.ReadOnly = true;

                // 暖機：第一次 NextValue 通常為 0
                _pcCpuFreq.NextValue();

                _pcCpuFreqInited = true;
                Debug.WriteLine("[CPU] Processor Frequency counter initialized.");
            }
            catch (Exception ex) {
                _pcCpuFreqInited = false;
                Debug.WriteLine($"[CPU] Processor Frequency init failed: {ex.Message}");
            }

            // 初始化 % of Maximum Frequency 計數器
            try {
                _pcCpuMaxPct = new PerformanceCounter("Processor Information", "% of Maximum Frequency", "_Total");
                _pcCpuMaxPct.ReadOnly = true;
                _pcCpuMaxPct.NextValue(); // 暖機
                _pcCpuMaxPctInited = true;
                Debug.WriteLine("[CPU] % of Maximum Frequency counter initialized.");
            }
            catch (Exception ex) {
                _pcCpuMaxPctInited = false;
                Debug.WriteLine($"[CPU] % of Maximum Frequency init failed: {ex.Message}");
            }

            // 讀取 CPU 最大時脈 (MHz) - WMI
            try {
                using (var searcher = new ManagementObjectSearcher("select MaxClockSpeed from Win32_Processor")) {
                    foreach (ManagementObject obj in searcher.Get()) {
                        var v = obj["MaxClockSpeed"];
                        if (v != null) {
                            int mhz = Convert.ToInt32(v);
                            if (mhz > _cpuMaxMHz) _cpuMaxMHz = mhz;
                        }
                    }
                }
                if (_cpuMaxMHz > 0) Debug.WriteLine($"[CPU] MaxClockSpeed: {_cpuMaxMHz} MHz");
                else Debug.WriteLine("[CPU] MaxClockSpeed not found.");
            }
            catch (Exception ex) {
                Debug.WriteLine($"[CPU] MaxClockSpeed WMI error: {ex.Message}");
            }

            // 初始化 % Processor Performance 計數器
            try {
                _pcCpuPerfPct = new PerformanceCounter("Processor Information", "% Processor Performance", "_Total");
                _pcCpuPerfPct.ReadOnly = true;
                _pcCpuPerfPct.NextValue(); // 暖機
                _pcCpuPerfPctInited = true;
                Debug.WriteLine("[CPU] % Processor Performance counter initialized.");
            }
            catch (Exception ex) {
                _pcCpuPerfPctInited = false;
                Debug.WriteLine($"[CPU] % Processor Performance init failed: {ex.Message}");
            }

        }

        // 過濾：僅保留啟用且為乙太或 Wi-Fi 的介面
        private static bool IsPhysicalUp(NetworkInterface nic) {
            if (nic == null || nic.OperationalStatus != OperationalStatus.Up) return false;
            return nic.NetworkInterfaceType == NetworkInterfaceType.Ethernet
                || nic.NetworkInterfaceType == NetworkInterfaceType.Wireless80211;
        }

        // 選出主要 NIC，優先有 Gateway 的乙太/Wi-Fi
        private void RefreshPrimaryNicKeyword() {
            try {
                _primaryNicName = null;
                _primaryNicDesc = null;

                var nics = NetworkInterface.GetAllNetworkInterfaces()
                                           .Where(IsPhysicalUp)
                                           .ToList();

                // 優先：有預設閘道的介面
                var primaryByGateway = nics.FirstOrDefault(nic => {
                    try {
                        var ip = nic.GetIPProperties();
                        return ip != null && ip.GatewayAddresses?.Any(g => g?.Address != null && !IPAddress.IsLoopback(g.Address)) == true;
                    }
                    catch { return false; }
                });

                var chosen = primaryByGateway ?? nics.FirstOrDefault();

                if (chosen != null) {
                    _primaryNicName = (chosen.Name ?? string.Empty).Trim();
                    _primaryNicDesc = (chosen.Description ?? string.Empty).Trim();
                    Debug.WriteLine($"[Net] Primary NIC chosen: Name='{_primaryNicName}', Desc='{_primaryNicDesc}'");
                }
                else {
                    Debug.WriteLine("[Net] No physical NIC found (Ethernet/Wi-Fi).");
                }
            }
            catch (Exception ex) {
                Debug.WriteLine($"[Net] RefreshPrimaryNicKeyword error: {ex.Message}");
            }
        }

        // 檢查 LHM 的 Network 硬體是否匹配主要 NIC
        private bool MatchPrimaryNic(string hwName) {
            if (string.IsNullOrEmpty(hwName)) return false;
            if (!string.IsNullOrEmpty(_primaryNicName) &&
                hwName.IndexOf(_primaryNicName, StringComparison.OrdinalIgnoreCase) >= 0) return true;
            if (!string.IsNullOrEmpty(_primaryNicDesc) &&
                hwName.IndexOf(_primaryNicDesc, StringComparison.OrdinalIgnoreCase) >= 0) return true;
            return false;
        }

        // 主要 NIC 關鍵字 (用來匹配 LHM 的 Network 硬體名稱)
        private string _primaryNicName = null;
        private string _primaryNicDesc = null;

        public HardwareSnapshot ReadSnapshot() {
            var snap = new HardwareSnapshot();

            foreach (var hw in _computer.Hardware) {
                try {
                    hw.Update();

                    // 更新子硬體，避免子節點感測器維持未刷新狀態
                    foreach (var sh in hw.SubHardware) {
                        try { sh.Update(); } catch { }
                    }

                    if (hw.HardwareType == HardwareType.Cpu) {
                        // CPU 總負載 (%)
                        var totalLoad = hw.Sensors
                            .Where(s => s.SensorType == SensorType.Load && s.Name.IndexOf("Total", StringComparison.OrdinalIgnoreCase) >= 0)
                            .Select(s => s.Value.GetValueOrDefault())
                            .DefaultIfEmpty(0).Max();
                        if (totalLoad <= 0) {
                            var loads = hw.Sensors.Where(s => s.SensorType == SensorType.Load)
                                                  .Select(s => s.Value.GetValueOrDefault())
                                                  .ToArray();
                            if (loads.Length > 0) totalLoad = loads.Average();
                        }
                        snap.CpuLoad = totalLoad;

                        // 以 LHM 的 Clock 感測器取最大值 (頂層 + 子硬體)，更貼近工作管理員顯示
                        double freqMHz = 0;

                        // 蒐集所有 Clock 值
                        var clkTop = hw.Sensors
                            .Where(s => s.SensorType == SensorType.Clock)
                            .Select(s => s.Value.GetValueOrDefault())
                            .Where(v => v > 0)
                            .ToList();

                        var clkSub = hw.SubHardware
                            .SelectMany(sh => sh.Sensors
                                .Where(s => s.SensorType == SensorType.Clock)
                                .Select(s => s.Value.GetValueOrDefault()))
                            .Where(v => v > 0)
                            .ToList();

                        var clkAll = clkTop.Concat(clkSub).ToList();
                        if (clkAll.Count > 0) {
                            freqMHz = clkAll.Max();
                            // Debug.WriteLine($"[CPU] LHM Clock max: {freqMHz:F0} MHz");
                        }

                        if (freqMHz > 0) {
                            snap.CpuFreq = freqMHz; // MHz
                        }

                    }
                    else if (hw.HardwareType == HardwareType.Memory) {
                        // 記憶體負載 (%)
                        var memLoad = hw.Sensors
                            .Where(s => s.SensorType == SensorType.Load && s.Name.IndexOf("Memory", StringComparison.OrdinalIgnoreCase) >= 0)
                            .Select(s => s.Value.GetValueOrDefault())
                            .DefaultIfEmpty(0).Max();
                        snap.RamLoad = memLoad;

                        // 記憶體用量/總量 (GB)
                        double usedGB = 0;
                        var usedSensor = hw.Sensors.FirstOrDefault(s => s.SensorType == SensorType.Data && s.Name.IndexOf("Used", StringComparison.OrdinalIgnoreCase) >= 0);
                        if (usedSensor != null) usedGB = usedSensor.Value.GetValueOrDefault();
                        else if (_totalRamGB > 0 && memLoad > 0) usedGB = _totalRamGB * memLoad / 100.0;

                        snap.RamUsedGB = usedGB;
                        if (_totalRamGB > 0) snap.RamTotalGB = _totalRamGB;
                    }
                    else if (hw.HardwareType == HardwareType.Storage) {
                        // Disk read/write rate: SensorType.Throughput, names "Read Rate"/"Write Rate"
                        var read = hw.Sensors.Where(s => s.SensorType == SensorType.Throughput && s.Name.Contains("Read"))
                                             .Sum(s => s.Value.GetValueOrDefault());
                        var write = hw.Sensors.Where(s => s.SensorType == SensorType.Throughput && s.Name.Contains("Write"))
                                              .Sum(s => s.Value.GetValueOrDefault());

                        snap.DiskReadMBps += read;
                        snap.DiskWriteMBps += write;
                    }
                    else if (hw.HardwareType == HardwareType.Network) {
                        // 僅累計主要 NIC 的吞吐
                        var isPrimary = MatchPrimaryNic(hw.Name);
                        if (isPrimary) {
                            var dlBps = hw.Sensors
                                .Where(s => s.SensorType == SensorType.Throughput &&
                                            (s.Name.IndexOf("Download", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                             s.Name.IndexOf("Received", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                             s.Name.IndexOf("Receive", StringComparison.OrdinalIgnoreCase) >= 0))
                                .Sum(s => s.Value.GetValueOrDefault());
                            var ulBps = hw.Sensors
                                .Where(s => s.SensorType == SensorType.Throughput &&
                                            (s.Name.IndexOf("Upload", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                             s.Name.IndexOf("Sent", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                             s.Name.IndexOf("Transmit", StringComparison.OrdinalIgnoreCase) >= 0))
                                .Sum(s => s.Value.GetValueOrDefault());

                            // 轉為 MB/s
                            snap.NetDownloadMBps += dlBps / 1024.0 / 1024.0;
                            snap.NetUploadMBps += ulBps / 1024.0 / 1024.0;
                        }
                    }
                }
                catch (Exception ex) {
                    Debug.WriteLine($"[Hardware] Update error on {hw.Name}: {ex.Message}");
                }
            }

            // 使用效能計數器覆蓋 LHM 的磁碟吞吐，單位：MB/s
            if (_pcDiskInited) {
                try {
                    float rBps = _pcDiskRead.NextValue();
                    float wBps = _pcDiskWrite.NextValue();

                    double rMBps = rBps / 1024.0 / 1024.0;
                    double wMBps = wBps / 1024.0 / 1024.0;

                    snap.DiskReadMBps = rMBps;
                    snap.DiskWriteMBps = wMBps;

                    // Debug.WriteLine($"[Disk-PC] read={rMBps:F3} MB/s, write={wMBps:F3} MB/s");
                }
                catch (Exception ex) {
                    Debug.WriteLine($"[Disk-PC] read error: {ex.Message}");
                    // 保留 LHM 值作為備援
                }
            }

            // 覆寫：使用 CPU 頻率 (MHz)
            // 優先使用：% Processor Performance × MaxClockSpeed；若不可用則退回現有路徑
            if (snap.CpuFreq <= 0) {
                try {
                    double speedMHz = 0;

                    // 方案 1：% Processor Performance × 基準頻率 (可超過 3600)
                    if (_pcCpuPerfPctInited && _cpuMaxMHz > 0) {
                        float perfPct = _pcCpuPerfPct.NextValue(); // 可能 > 100
                        if (perfPct > 0) {
                            speedMHz = _cpuMaxMHz * (perfPct / 100.0);
                            // Debug.WriteLine($"[CPU] PerfPct={perfPct:F1}% -> {speedMHz:F0} MHz (base={_cpuMaxMHz})");
                        }
                    }

                    // 方案 2：% of Maximum Frequency × MaxClockSpeed (部分平台僅到 100%)
                    if (speedMHz <= 0 && _pcCpuMaxPctInited && _cpuMaxMHz > 0) {
                        float pct = _pcCpuMaxPct.NextValue();
                        if (pct > 0) speedMHz = _cpuMaxMHz * (pct / 100.0);
                    }

                    // 方案 3：Processor Frequency (常為基準頻率)
                    if (speedMHz <= 0 && _pcCpuFreqInited) {
                        float mhz = _pcCpuFreq.NextValue();
                        if (mhz > 0) speedMHz = mhz;
                    }

                    if (speedMHz > 0) {
                        snap.CpuFreq = speedMHz;
                        // Debug.WriteLine($"[CPU] Speed: {speedMHz:F0} MHz (base={_cpuMaxMHz})");
                    }
                }
                catch (Exception ex) {
                    Debug.WriteLine($"[CPU] Speed compute error: {ex.Message}");
                }
            }

            return snap;
        }

        // 列印 CPU/Motherboard 上的 Clock 感測器，協助診斷可用來源
        public void DumpClockSensors(int warmupRounds = 2) {
            try {
                Debug.WriteLine("[Diag] Begin clock sensor dump.");
                for (int r = 0; r < warmupRounds; r++) {
                    foreach (var hw in _computer.Hardware) {
                        try {
                            hw.Update();
                            foreach (var sh in hw.SubHardware) { try { sh.Update(); } catch { } }

                            // 頂層 Clock 感測器
                            var topClocks = hw.Sensors
                                .Where(s => s.SensorType == SensorType.Clock)
                                .ToList();

                            foreach (var s in topClocks) {
                                string id = null;
                                try { id = s.Identifier?.ToString(); } catch { }
                                Debug.WriteLine($"[Diag] {hw.HardwareType}/{hw.Name} | {s.Name} = {s.Value?.ToString() ?? "null"} MHz | id={id}");
                            }

                            // 子硬體 Clock 感測器
                            foreach (var sh in hw.SubHardware) {
                                var subClocks = sh.Sensors
                                    .Where(s => s.SensorType == SensorType.Clock)
                                    .ToList();
                                foreach (var s in subClocks) {
                                    string id = null;
                                    try { id = s.Identifier?.ToString(); } catch { }
                                    Debug.WriteLine($"[Diag] {hw.HardwareType}/{hw.Name} -> {sh.Name} | {s.Name} = {s.Value?.ToString() ?? "null"} MHz | id={id}");
                                }
                            }
                        }
                        catch (Exception ex) {
                            Debug.WriteLine($"[Diag] Update error on {hw.Name}: {ex.Message}");
                        }
                    }
                    Thread.Sleep(300);
                }
                Debug.WriteLine("[Diag] End clock sensor dump.");
            }
            catch (Exception ex) {
                Debug.WriteLine($"[Diag] DumpClockSensors error: {ex.Message}");
            }
        }

    }
}
