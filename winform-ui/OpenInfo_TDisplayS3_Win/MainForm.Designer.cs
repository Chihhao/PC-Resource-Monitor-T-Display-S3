namespace OpenInfo_TDisplayS3_Win {
    partial class MainForm {
        private System.ComponentModel.IContainer components = null;

        // ----- 修改開始 -----
        private System.Windows.Forms.Panel panelTitleBar;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnMinimize;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Button btnReconnect;
        private System.Windows.Forms.Button btnExit;

        private System.Windows.Forms.NotifyIcon notifyIcon;
        private System.Windows.Forms.ContextMenuStrip trayMenu;
        private System.Windows.Forms.ToolStripMenuItem trayShowItem;
        private System.Windows.Forms.ToolStripMenuItem trayReconnectItem;
        private System.Windows.Forms.ToolStripMenuItem trayExitItem;

        private System.Windows.Forms.Timer timerSend;

        // ----- 修改結束 -----

        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) { components.Dispose(); }
            base.Dispose(disposing);
        }

        private void InitializeComponent() {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.panelTitleBar = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pHeaderActions = new System.Windows.Forms.Panel();
            this.btnMinimize = new System.Windows.Forms.Button();
            this.pSpace01 = new System.Windows.Forms.Panel();
            this.btnClose = new System.Windows.Forms.Button();
            this.pbIcon = new System.Windows.Forms.PictureBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnReconnect = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.notifyIcon = new System.Windows.Forms.NotifyIcon(this.components);
            this.trayMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.trayShowItem = new System.Windows.Forms.ToolStripMenuItem();
            this.trayReconnectItem = new System.Windows.Forms.ToolStripMenuItem();
            this.trayExitItem = new System.Windows.Forms.ToolStripMenuItem();
            this.timerSend = new System.Windows.Forms.Timer(this.components);
            this.pLeftBorder = new System.Windows.Forms.Panel();
            this.pRightBorder = new System.Windows.Forms.Panel();
            this.pBottomBorder = new System.Windows.Forms.Panel();
            this.pMainActions = new System.Windows.Forms.Panel();
            this.pSpace04 = new System.Windows.Forms.Panel();
            this.chkShowTx = new System.Windows.Forms.CheckBox();
            this.pSpace03 = new System.Windows.Forms.Panel();
            this.pSpace02 = new System.Windows.Forms.Panel();
            this.pFooter = new System.Windows.Forms.Panel();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.lbF1 = new System.Windows.Forms.Label();
            this.lbF2 = new System.Windows.Forms.Label();
            this.lbF3 = new System.Windows.Forms.Label();
            this.lbF4 = new System.Windows.Forms.Label();
            this.lbF5 = new System.Windows.Forms.Label();
            this.pResizeGrip = new System.Windows.Forms.Panel();
            this.rtbLog = new System.Windows.Forms.RichTextBox();
            this.lbF6 = new System.Windows.Forms.Label();
            this.lbF7 = new System.Windows.Forms.Label();
            this.lbF8 = new System.Windows.Forms.Label();
            this.panelTitleBar.SuspendLayout();
            this.pHeaderActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbIcon)).BeginInit();
            this.trayMenu.SuspendLayout();
            this.pMainActions.SuspendLayout();
            this.pFooter.SuspendLayout();
            this.flowLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTitleBar
            // 
            this.panelTitleBar.BackColor = System.Drawing.Color.Gold;
            this.panelTitleBar.Controls.Add(this.lblTitle);
            this.panelTitleBar.Controls.Add(this.pHeaderActions);
            this.panelTitleBar.Controls.Add(this.pbIcon);
            this.panelTitleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTitleBar.Location = new System.Drawing.Point(0, 0);
            this.panelTitleBar.Name = "panelTitleBar";
            this.panelTitleBar.Padding = new System.Windows.Forms.Padding(3);
            this.panelTitleBar.Size = new System.Drawing.Size(600, 36);
            this.panelTitleBar.TabIndex = 2;
            this.panelTitleBar.MouseDown += new System.Windows.Forms.MouseEventHandler(this.panelTitleBar_MouseDown);
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("微軟正黑體", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lblTitle.ForeColor = System.Drawing.Color.Black;
            this.lblTitle.Location = new System.Drawing.Point(33, 3);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(498, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "PC Monitor (T-Display S3)";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitle.MouseDown += new System.Windows.Forms.MouseEventHandler(this.panelTitleBar_MouseDown);
            // 
            // pHeaderActions
            // 
            this.pHeaderActions.Controls.Add(this.btnMinimize);
            this.pHeaderActions.Controls.Add(this.pSpace01);
            this.pHeaderActions.Controls.Add(this.btnClose);
            this.pHeaderActions.Dock = System.Windows.Forms.DockStyle.Right;
            this.pHeaderActions.Location = new System.Drawing.Point(531, 3);
            this.pHeaderActions.Name = "pHeaderActions";
            this.pHeaderActions.Padding = new System.Windows.Forms.Padding(6);
            this.pHeaderActions.Size = new System.Drawing.Size(66, 30);
            this.pHeaderActions.TabIndex = 4;
            // 
            // btnMinimize
            // 
            this.btnMinimize.BackColor = System.Drawing.Color.Green;
            this.btnMinimize.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnMinimize.FlatAppearance.BorderSize = 0;
            this.btnMinimize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMinimize.Font = new System.Drawing.Font("微軟正黑體", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnMinimize.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnMinimize.Location = new System.Drawing.Point(14, 6);
            this.btnMinimize.Name = "btnMinimize";
            this.btnMinimize.Size = new System.Drawing.Size(18, 18);
            this.btnMinimize.TabIndex = 1;
            this.btnMinimize.TabStop = false;
            this.btnMinimize.UseVisualStyleBackColor = false;
            this.btnMinimize.Click += new System.EventHandler(this.btnMinimize_Click);
            // 
            // pSpace01
            // 
            this.pSpace01.Dock = System.Windows.Forms.DockStyle.Right;
            this.pSpace01.Location = new System.Drawing.Point(32, 6);
            this.pSpace01.Name = "pSpace01";
            this.pSpace01.Size = new System.Drawing.Size(10, 18);
            this.pSpace01.TabIndex = 3;
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.Red;
            this.btnClose.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("微軟正黑體", 9.75F);
            this.btnClose.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnClose.Location = new System.Drawing.Point(42, 6);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(18, 18);
            this.btnClose.TabIndex = 2;
            this.btnClose.TabStop = false;
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // pbIcon
            // 
            this.pbIcon.Dock = System.Windows.Forms.DockStyle.Left;
            this.pbIcon.Image = ((System.Drawing.Image)(resources.GetObject("pbIcon.Image")));
            this.pbIcon.Location = new System.Drawing.Point(3, 3);
            this.pbIcon.Name = "pbIcon";
            this.pbIcon.Size = new System.Drawing.Size(30, 30);
            this.pbIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbIcon.TabIndex = 3;
            this.pbIcon.TabStop = false;
            // 
            // lblStatus
            // 
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatus.Font = new System.Drawing.Font("微軟正黑體", 14.25F, System.Drawing.FontStyle.Bold);
            this.lblStatus.Location = new System.Drawing.Point(3, 3);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(310, 32);
            this.lblStatus.TabIndex = 0;
            this.lblStatus.Text = "狀態：等待裝置...";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnReconnect
            // 
            this.btnReconnect.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnReconnect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReconnect.Font = new System.Drawing.Font("微軟正黑體", 14.25F);
            this.btnReconnect.Location = new System.Drawing.Point(428, 3);
            this.btnReconnect.Name = "btnReconnect";
            this.btnReconnect.Size = new System.Drawing.Size(98, 32);
            this.btnReconnect.TabIndex = 1;
            this.btnReconnect.Text = "重新連線";
            this.btnReconnect.Click += new System.EventHandler(this.btnReconnect_Click);
            // 
            // btnExit
            // 
            this.btnExit.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Font = new System.Drawing.Font("微軟正黑體", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnExit.Location = new System.Drawing.Point(529, 3);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(64, 32);
            this.btnExit.TabIndex = 2;
            this.btnExit.Text = "結束";
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // notifyIcon
            // 
            this.notifyIcon.BalloonTipText = "程式在背景執行中";
            this.notifyIcon.BalloonTipTitle = "OpenInfo T-Display S3";
            this.notifyIcon.ContextMenuStrip = this.trayMenu;
            this.notifyIcon.Icon = ((System.Drawing.Icon)(resources.GetObject("notifyIcon.Icon")));
            this.notifyIcon.Text = "OpenInfo T-Display S3";
            this.notifyIcon.Visible = true;
            this.notifyIcon.DoubleClick += new System.EventHandler(this.notifyIcon_DoubleClick);
            // 
            // trayMenu
            // 
            this.trayMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.trayShowItem,
            this.trayReconnectItem,
            this.trayExitItem});
            this.trayMenu.Name = "trayMenu";
            this.trayMenu.Size = new System.Drawing.Size(135, 70);
            // 
            // trayShowItem
            // 
            this.trayShowItem.Name = "trayShowItem";
            this.trayShowItem.Size = new System.Drawing.Size(134, 22);
            this.trayShowItem.Text = "顯示主視窗";
            this.trayShowItem.Click += new System.EventHandler(this.trayShowItem_Click);
            // 
            // trayReconnectItem
            // 
            this.trayReconnectItem.Name = "trayReconnectItem";
            this.trayReconnectItem.Size = new System.Drawing.Size(134, 22);
            this.trayReconnectItem.Text = "重新連線";
            this.trayReconnectItem.Click += new System.EventHandler(this.trayReconnectItem_Click);
            // 
            // trayExitItem
            // 
            this.trayExitItem.Name = "trayExitItem";
            this.trayExitItem.Size = new System.Drawing.Size(134, 22);
            this.trayExitItem.Text = "結束程式";
            this.trayExitItem.Click += new System.EventHandler(this.trayExitItem_Click);
            // 
            // timerSend
            // 
            this.timerSend.Tick += new System.EventHandler(this.timerSend_Tick);
            // 
            // pLeftBorder
            // 
            this.pLeftBorder.BackColor = System.Drawing.Color.Gold;
            this.pLeftBorder.Dock = System.Windows.Forms.DockStyle.Left;
            this.pLeftBorder.Location = new System.Drawing.Point(0, 36);
            this.pLeftBorder.Name = "pLeftBorder";
            this.pLeftBorder.Size = new System.Drawing.Size(2, 364);
            this.pLeftBorder.TabIndex = 3;
            // 
            // pRightBorder
            // 
            this.pRightBorder.BackColor = System.Drawing.Color.Gold;
            this.pRightBorder.Dock = System.Windows.Forms.DockStyle.Right;
            this.pRightBorder.Location = new System.Drawing.Point(598, 36);
            this.pRightBorder.Name = "pRightBorder";
            this.pRightBorder.Size = new System.Drawing.Size(2, 364);
            this.pRightBorder.TabIndex = 4;
            // 
            // pBottomBorder
            // 
            this.pBottomBorder.BackColor = System.Drawing.Color.Gold;
            this.pBottomBorder.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pBottomBorder.Location = new System.Drawing.Point(2, 398);
            this.pBottomBorder.Name = "pBottomBorder";
            this.pBottomBorder.Size = new System.Drawing.Size(596, 2);
            this.pBottomBorder.TabIndex = 4;
            // 
            // pMainActions
            // 
            this.pMainActions.Controls.Add(this.lblStatus);
            this.pMainActions.Controls.Add(this.pSpace04);
            this.pMainActions.Controls.Add(this.chkShowTx);
            this.pMainActions.Controls.Add(this.pSpace03);
            this.pMainActions.Controls.Add(this.btnReconnect);
            this.pMainActions.Controls.Add(this.pSpace02);
            this.pMainActions.Controls.Add(this.btnExit);
            this.pMainActions.Dock = System.Windows.Forms.DockStyle.Top;
            this.pMainActions.Location = new System.Drawing.Point(2, 36);
            this.pMainActions.Name = "pMainActions";
            this.pMainActions.Padding = new System.Windows.Forms.Padding(3);
            this.pMainActions.Size = new System.Drawing.Size(596, 38);
            this.pMainActions.TabIndex = 5;
            // 
            // pSpace04
            // 
            this.pSpace04.Dock = System.Windows.Forms.DockStyle.Right;
            this.pSpace04.Location = new System.Drawing.Point(313, 3);
            this.pSpace04.Name = "pSpace04";
            this.pSpace04.Size = new System.Drawing.Size(10, 32);
            this.pSpace04.TabIndex = 7;
            // 
            // chkShowTx
            // 
            this.chkShowTx.AutoSize = true;
            this.chkShowTx.Dock = System.Windows.Forms.DockStyle.Right;
            this.chkShowTx.Font = new System.Drawing.Font("微軟正黑體", 14.25F);
            this.chkShowTx.Location = new System.Drawing.Point(323, 3);
            this.chkShowTx.Name = "chkShowTx";
            this.chkShowTx.Size = new System.Drawing.Size(95, 32);
            this.chkShowTx.TabIndex = 6;
            this.chkShowTx.Text = "顯示 TX";
            this.chkShowTx.UseVisualStyleBackColor = true;
            // 
            // pSpace03
            // 
            this.pSpace03.Dock = System.Windows.Forms.DockStyle.Right;
            this.pSpace03.Location = new System.Drawing.Point(418, 3);
            this.pSpace03.Name = "pSpace03";
            this.pSpace03.Size = new System.Drawing.Size(10, 32);
            this.pSpace03.TabIndex = 5;
            // 
            // pSpace02
            // 
            this.pSpace02.Dock = System.Windows.Forms.DockStyle.Right;
            this.pSpace02.Location = new System.Drawing.Point(526, 3);
            this.pSpace02.Name = "pSpace02";
            this.pSpace02.Size = new System.Drawing.Size(3, 32);
            this.pSpace02.TabIndex = 4;
            // 
            // pFooter
            // 
            this.pFooter.Controls.Add(this.flowLayoutPanel1);
            this.pFooter.Controls.Add(this.pResizeGrip);
            this.pFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pFooter.Location = new System.Drawing.Point(2, 380);
            this.pFooter.Name = "pFooter";
            this.pFooter.Size = new System.Drawing.Size(596, 18);
            this.pFooter.TabIndex = 7;
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Controls.Add(this.lbF1);
            this.flowLayoutPanel1.Controls.Add(this.lbF2);
            this.flowLayoutPanel1.Controls.Add(this.lbF3);
            this.flowLayoutPanel1.Controls.Add(this.lbF4);
            this.flowLayoutPanel1.Controls.Add(this.lbF5);
            this.flowLayoutPanel1.Controls.Add(this.lbF6);
            this.flowLayoutPanel1.Controls.Add(this.lbF7);
            this.flowLayoutPanel1.Controls.Add(this.lbF8);
            this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.flowLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(578, 18);
            this.flowLayoutPanel1.TabIndex = 16;
            // 
            // lbF1
            // 
            this.lbF1.BackColor = System.Drawing.Color.Gold;
            this.lbF1.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbF1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lbF1.Location = new System.Drawing.Point(1, 1);
            this.lbF1.Margin = new System.Windows.Forms.Padding(1);
            this.lbF1.Name = "lbF1";
            this.lbF1.Size = new System.Drawing.Size(45, 16);
            this.lbF1.TabIndex = 14;
            this.lbF1.Text = "Sleep";
            this.lbF1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbF2
            // 
            this.lbF2.BackColor = System.Drawing.Color.Gold;
            this.lbF2.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbF2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lbF2.Location = new System.Drawing.Point(48, 1);
            this.lbF2.Margin = new System.Windows.Forms.Padding(1);
            this.lbF2.Name = "lbF2";
            this.lbF2.Size = new System.Drawing.Size(45, 16);
            this.lbF2.TabIndex = 15;
            this.lbF2.Text = "Flip";
            this.lbF2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbF3
            // 
            this.lbF3.BackColor = System.Drawing.Color.Gold;
            this.lbF3.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbF3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lbF3.Location = new System.Drawing.Point(95, 1);
            this.lbF3.Margin = new System.Windows.Forms.Padding(1);
            this.lbF3.Name = "lbF3";
            this.lbF3.Size = new System.Drawing.Size(45, 16);
            this.lbF3.TabIndex = 16;
            this.lbF3.Text = "Mode1";
            this.lbF3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbF4
            // 
            this.lbF4.BackColor = System.Drawing.Color.Gold;
            this.lbF4.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbF4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lbF4.Location = new System.Drawing.Point(142, 1);
            this.lbF4.Margin = new System.Windows.Forms.Padding(1);
            this.lbF4.Name = "lbF4";
            this.lbF4.Size = new System.Drawing.Size(45, 16);
            this.lbF4.TabIndex = 17;
            this.lbF4.Text = "Mode2";
            this.lbF4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbF5
            // 
            this.lbF5.BackColor = System.Drawing.Color.Gold;
            this.lbF5.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbF5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lbF5.Location = new System.Drawing.Point(189, 1);
            this.lbF5.Margin = new System.Windows.Forms.Padding(1);
            this.lbF5.Name = "lbF5";
            this.lbF5.Size = new System.Drawing.Size(45, 16);
            this.lbF5.TabIndex = 18;
            this.lbF5.Text = "Mode3";
            this.lbF5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pResizeGrip
            // 
            this.pResizeGrip.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(38)))));
            this.pResizeGrip.Cursor = System.Windows.Forms.Cursors.SizeNWSE;
            this.pResizeGrip.Dock = System.Windows.Forms.DockStyle.Right;
            this.pResizeGrip.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(38)))));
            this.pResizeGrip.Location = new System.Drawing.Point(578, 0);
            this.pResizeGrip.Name = "pResizeGrip";
            this.pResizeGrip.Size = new System.Drawing.Size(18, 18);
            this.pResizeGrip.TabIndex = 8;
            this.pResizeGrip.Paint += new System.Windows.Forms.PaintEventHandler(this.pResizeGrip_Paint);
            this.pResizeGrip.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pResizeGrip_MouseDown);
            this.pResizeGrip.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pResizeGrip_MouseMove);
            this.pResizeGrip.MouseUp += new System.Windows.Forms.MouseEventHandler(this.pResizeGrip_MouseUp);
            // 
            // rtbLog
            // 
            this.rtbLog.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(38)))));
            this.rtbLog.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbLog.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtbLog.ForeColor = System.Drawing.Color.White;
            this.rtbLog.Location = new System.Drawing.Point(2, 74);
            this.rtbLog.Name = "rtbLog";
            this.rtbLog.ReadOnly = true;
            this.rtbLog.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.ForcedVertical;
            this.rtbLog.Size = new System.Drawing.Size(596, 306);
            this.rtbLog.TabIndex = 8;
            this.rtbLog.TabStop = false;
            this.rtbLog.Text = "";
            this.rtbLog.WordWrap = false;
            // 
            // lbF6
            // 
            this.lbF6.BackColor = System.Drawing.Color.Gold;
            this.lbF6.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbF6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lbF6.Location = new System.Drawing.Point(236, 1);
            this.lbF6.Margin = new System.Windows.Forms.Padding(1);
            this.lbF6.Name = "lbF6";
            this.lbF6.Size = new System.Drawing.Size(45, 16);
            this.lbF6.TabIndex = 19;
            this.lbF6.Text = "33%";
            this.lbF6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbF7
            // 
            this.lbF7.BackColor = System.Drawing.Color.Gold;
            this.lbF7.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbF7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lbF7.Location = new System.Drawing.Point(283, 1);
            this.lbF7.Margin = new System.Windows.Forms.Padding(1);
            this.lbF7.Name = "lbF7";
            this.lbF7.Size = new System.Drawing.Size(45, 16);
            this.lbF7.TabIndex = 20;
            this.lbF7.Text = "66%";
            this.lbF7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbF8
            // 
            this.lbF8.BackColor = System.Drawing.Color.Gold;
            this.lbF8.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbF8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lbF8.Location = new System.Drawing.Point(330, 1);
            this.lbF8.Margin = new System.Windows.Forms.Padding(1);
            this.lbF8.Name = "lbF8";
            this.lbF8.Size = new System.Drawing.Size(45, 16);
            this.lbF8.TabIndex = 21;
            this.lbF8.Text = "100%";
            this.lbF8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // MainForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(38)))));
            this.ClientSize = new System.Drawing.Size(600, 400);
            this.Controls.Add(this.rtbLog);
            this.Controls.Add(this.pFooter);
            this.Controls.Add(this.pMainActions);
            this.Controls.Add(this.pBottomBorder);
            this.Controls.Add(this.pRightBorder);
            this.Controls.Add(this.pLeftBorder);
            this.Controls.Add(this.panelTitleBar);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(600, 400);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "OpenInfo_TDisplayS3_Win";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.panelTitleBar.ResumeLayout(false);
            this.pHeaderActions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbIcon)).EndInit();
            this.trayMenu.ResumeLayout(false);
            this.pMainActions.ResumeLayout(false);
            this.pMainActions.PerformLayout();
            this.pFooter.ResumeLayout(false);
            this.flowLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pHeaderActions;
        private System.Windows.Forms.PictureBox pbIcon;
        private System.Windows.Forms.Panel pSpace01;
        private System.Windows.Forms.Panel pLeftBorder;
        private System.Windows.Forms.Panel pRightBorder;
        private System.Windows.Forms.Panel pBottomBorder;
        private System.Windows.Forms.Panel pMainActions;
        private System.Windows.Forms.Panel pSpace03;
        private System.Windows.Forms.Panel pSpace02;
        private System.Windows.Forms.Panel pFooter;
        private System.Windows.Forms.CheckBox chkShowTx;
        private System.Windows.Forms.Panel pSpace04;
        private System.Windows.Forms.RichTextBox rtbLog;
        private System.Windows.Forms.Panel pResizeGrip;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Label lbF1;
        private System.Windows.Forms.Label lbF2;
        private System.Windows.Forms.Label lbF3;
        private System.Windows.Forms.Label lbF4;
        private System.Windows.Forms.Label lbF5;
        private System.Windows.Forms.Label lbF6;
        private System.Windows.Forms.Label lbF7;
        private System.Windows.Forms.Label lbF8;
    }
}
