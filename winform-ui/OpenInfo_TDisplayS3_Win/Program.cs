using System;
using System.Windows.Forms;

namespace OpenInfo_TDisplayS3_Win {
    static class Program {
        [STAThread]
        static void Main() {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
