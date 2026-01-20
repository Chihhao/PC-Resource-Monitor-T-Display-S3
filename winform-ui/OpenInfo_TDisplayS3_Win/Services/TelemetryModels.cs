namespace OpenInfo_TDisplayS3_Win.Models {
    public class TelemetryPayload {
        public TelemetrySys sys { get; set; }
        public TelemetryCpu cpu { get; set; }
        public TelemetryRam ram { get; set; }
        public TelemetryDisk disk { get; set; }
        public TelemetryNet net { get; set; }
    }

    public class TelemetrySys {
        public string date { get; set; } // "YYYY/MM/DD (DAY)"
        public string time { get; set; } // "HH:MM:SS"
    }

    public class TelemetryCpu {
        public double load { get; set; } // %
        public double temp { get; set; } // °C
        public double freq { get; set; } // MHz 
    }

    public class TelemetryRam {
        public double load { get; set; } // %
        public double used { get; set; } // GB
        public double total { get; set; } // GB
    }

    public class TelemetryDisk {
        public double read { get; set; } // MB/s
        public double write { get; set; } // MB/s
    }

    public class TelemetryNet {
        public double dl { get; set; } // MB/s
        public double ul { get; set; } // MB/s
    }
}

