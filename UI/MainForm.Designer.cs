namespace IPScan.UI;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null!;
    private Panel pnlTop = null!;
    private Label lblInputHeader = null!;
    private Panel pnlInputWrapper = null!;
    private TextBox txtInput = null!;
    private Button btnStart = null!;
    private Button btnCancel = null!;
    private Button btnLoadFile = null!;
    private Button btnSettings = null!;
    private Button btnExport = null!;
    private Button btnAbout = null!;
    private Button btnShortcut = null!;
    private Label lblTargetInfo = null!;
    private Label lblFilter = null!;
    private Button btnFilterAll = null!;
    private Button btnFilterOnline = null!;
    private Button btnFilterOffline = null!;
    private Panel pnlGridContainer = null!;
    private DataGridView gridResults = null!;
    private StatusStrip statusStrip = null!;
    private ToolStripStatusLabel lblStatus = null!;
    private ToolStripProgressBar progressBar = null!;
    private ToolStripStatusLabel lblElapsed = null!;
    private ContextMenuStrip contextMenu = null!;
    private ToolStripMenuItem menuHttp = null!;
    private ToolStripMenuItem menuHttps = null!;
    private ToolStripMenuItem menuVnc = null!;
    private ToolStripMenuItem menuExplorer = null!;
    private ToolStripSeparator sep1 = null!;
    private ToolStripMenuItem menuCopyIp = null!;
    private ToolStripMenuItem menuCopyMac = null!;
    private ToolStripMenuItem menuCopyRow = null!;
    private ToolTip toolTip = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        toolTip = new ToolTip(components);
        btnShortcut = new Button();
        pnlTop = new Panel();
        lblInputHeader = new Label();
        pnlInputWrapper = new Panel();
        txtInput = new TextBox();
        btnLoadFile = new Button();
        lblTargetInfo = new Label();
        btnStart = new Button();
        btnCancel = new Button();
        btnSettings = new Button();
        btnExport = new Button();
        btnAbout = new Button();
        lblFilter = new Label();
        btnFilterAll = new Button();
        btnFilterOnline = new Button();
        btnFilterOffline = new Button();
        gridResults = new DataGridView();
        pnlGridContainer = new Panel();
        statusStrip = new StatusStrip();
        lblStatus = new ToolStripStatusLabel();
        progressBar = new ToolStripProgressBar();
        lblElapsed = new ToolStripStatusLabel();
        contextMenu = new ContextMenuStrip(components);
        menuHttp = new ToolStripMenuItem();
        menuHttps = new ToolStripMenuItem();
        menuVnc = new ToolStripMenuItem();
        menuExplorer = new ToolStripMenuItem();
        sep1 = new ToolStripSeparator();
        menuCopyIp = new ToolStripMenuItem();
        menuCopyMac = new ToolStripMenuItem();
        menuCopyRow = new ToolStripMenuItem();
        pnlTop.SuspendLayout();
        pnlInputWrapper.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridResults).BeginInit();
        pnlGridContainer.SuspendLayout();
        statusStrip.SuspendLayout();
        contextMenu.SuspendLayout();
        SuspendLayout();
        // 
        // btnShortcut
        // 
        btnShortcut.Location = new Point(512, 64);
        btnShortcut.Margin = new Padding(3, 4, 3, 4);
        btnShortcut.Name = "btnShortcut";
        btnShortcut.Size = new Size(86, 40);
        btnShortcut.TabIndex = 7;
        btnShortcut.Text = "Shortcut";
        toolTip.SetToolTip(btnShortcut, "Create a Desktop shortcut");
        btnShortcut.UseVisualStyleBackColor = true;
        btnShortcut.Click += btnShortcut_Click;
        // 
        // pnlTop
        // 
        pnlTop.BackColor = SystemColors.Control;
        pnlTop.Controls.Add(lblInputHeader);
        pnlTop.Controls.Add(pnlInputWrapper);
        pnlTop.Controls.Add(btnLoadFile);
        pnlTop.Controls.Add(lblTargetInfo);
        pnlTop.Controls.Add(btnStart);
        pnlTop.Controls.Add(btnCancel);
        pnlTop.Controls.Add(btnSettings);
        pnlTop.Controls.Add(btnExport);
        pnlTop.Controls.Add(btnAbout);
        pnlTop.Controls.Add(btnShortcut);
        pnlTop.Controls.Add(lblFilter);
        pnlTop.Controls.Add(btnFilterAll);
        pnlTop.Controls.Add(btnFilterOnline);
        pnlTop.Controls.Add(btnFilterOffline);
        pnlTop.Dock = DockStyle.Top;
        pnlTop.Location = new Point(0, 0);
        pnlTop.Margin = new Padding(3, 4, 3, 4);
        pnlTop.Name = "pnlTop";
        pnlTop.Size = new Size(1097, 117);
        pnlTop.TabIndex = 0;
        // 
        // lblInputHeader
        // 
        lblInputHeader.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblInputHeader.Location = new Point(29, 20);
        lblInputHeader.Name = "lblInputHeader";
        lblInputHeader.Size = new Size(91, 27);
        lblInputHeader.TabIndex = 11;
        lblInputHeader.Text = "IP Range:";
        lblInputHeader.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // pnlInputWrapper
        // 
        pnlInputWrapper.BackColor = Color.White;
        pnlInputWrapper.Controls.Add(txtInput);
        pnlInputWrapper.Location = new Point(126, 13);
        pnlInputWrapper.Margin = new Padding(3, 4, 3, 4);
        pnlInputWrapper.Name = "pnlInputWrapper";
        pnlInputWrapper.Size = new Size(411, 40);
        pnlInputWrapper.TabIndex = 0;
        // 
        // txtInput
        // 
        txtInput.BorderStyle = BorderStyle.None;
        txtInput.Font = new Font("Segoe UI", 10F);
        txtInput.Location = new Point(11, 7);
        txtInput.Margin = new Padding(3, 4, 3, 4);
        txtInput.Name = "txtInput";
        txtInput.PlaceholderText = "e.g. 192.168.1.1-254 or 192.168.1.1";
        txtInput.Size = new Size(389, 23);
        txtInput.TabIndex = 0;
        // 
        // btnLoadFile
        // 
        btnLoadFile.Location = new Point(549, 13);
        btnLoadFile.Margin = new Padding(3, 4, 3, 4);
        btnLoadFile.Name = "btnLoadFile";
        btnLoadFile.Size = new Size(97, 40);
        btnLoadFile.TabIndex = 1;
        btnLoadFile.Text = "Upload";
        btnLoadFile.UseVisualStyleBackColor = true;
        btnLoadFile.Click += btnLoadFile_Click;
        // 
        // lblTargetInfo
        // 
        lblTargetInfo.Font = new Font("Segoe UI", 8.5F);
        lblTargetInfo.Location = new Point(657, 20);
        lblTargetInfo.Name = "lblTargetInfo";
        lblTargetInfo.Size = new Size(286, 27);
        lblTargetInfo.TabIndex = 12;
        lblTargetInfo.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // btnStart
        // 
        btnStart.BackColor = Color.FromArgb(0, 120, 215);
        btnStart.FlatStyle = FlatStyle.Flat;
        btnStart.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnStart.ForeColor = Color.White;
        btnStart.Location = new Point(29, 64);
        btnStart.Margin = new Padding(3, 4, 3, 4);
        btnStart.Name = "btnStart";
        btnStart.Size = new Size(103, 40);
        btnStart.TabIndex = 2;
        btnStart.Text = "Start Scan";
        btnStart.UseVisualStyleBackColor = false;
        btnStart.Click += btnStart_Click;
        // 
        // btnCancel
        // 
        btnCancel.Location = new Point(138, 64);
        btnCancel.Margin = new Padding(3, 4, 3, 4);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(94, 40);
        btnCancel.TabIndex = 3;
        btnCancel.Text = "Stop (Esc)";
        btnCancel.UseVisualStyleBackColor = true;
        btnCancel.Click += btnCancel_Click;
        // 
        // btnSettings
        // 
        btnSettings.Location = new Point(239, 64);
        btnSettings.Margin = new Padding(3, 4, 3, 4);
        btnSettings.Name = "btnSettings";
        btnSettings.Size = new Size(86, 40);
        btnSettings.TabIndex = 4;
        btnSettings.Text = "Settings";
        btnSettings.UseVisualStyleBackColor = true;
        btnSettings.Click += btnSettings_Click;
        // 
        // btnExport
        // 
        btnExport.Location = new Point(331, 64);
        btnExport.Margin = new Padding(3, 4, 3, 4);
        btnExport.Name = "btnExport";
        btnExport.Size = new Size(89, 40);
        btnExport.TabIndex = 5;
        btnExport.Text = "Export...";
        btnExport.UseVisualStyleBackColor = true;
        btnExport.Click += btnExport_Click;
        // 
        // btnAbout
        // 
        btnAbout.Location = new Point(427, 64);
        btnAbout.Margin = new Padding(3, 4, 3, 4);
        btnAbout.Name = "btnAbout";
        btnAbout.Size = new Size(78, 40);
        btnAbout.TabIndex = 6;
        btnAbout.Text = "About";
        btnAbout.UseVisualStyleBackColor = true;
        btnAbout.Click += btnAbout_Click;
        // 
        // lblFilter
        // 
        lblFilter.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblFilter.Location = new Point(615, 71);
        lblFilter.Name = "lblFilter";
        lblFilter.Size = new Size(53, 27);
        lblFilter.TabIndex = 13;
        lblFilter.Text = "Filter:";
        // 
        // btnFilterAll
        // 
        btnFilterAll.FlatStyle = FlatStyle.Flat;
        btnFilterAll.Location = new Point(670, 64);
        btnFilterAll.Margin = new Padding(3, 4, 3, 4);
        btnFilterAll.Name = "btnFilterAll";
        btnFilterAll.Size = new Size(66, 40);
        btnFilterAll.TabIndex = 8;
        btnFilterAll.Text = "All";
        btnFilterAll.UseVisualStyleBackColor = true;
        btnFilterAll.Click += btnFilterAll_Click;
        // 
        // btnFilterOnline
        // 
        btnFilterOnline.FlatStyle = FlatStyle.Flat;
        btnFilterOnline.Location = new Point(743, 64);
        btnFilterOnline.Margin = new Padding(3, 4, 3, 4);
        btnFilterOnline.Name = "btnFilterOnline";
        btnFilterOnline.Size = new Size(78, 40);
        btnFilterOnline.TabIndex = 9;
        btnFilterOnline.Text = "Online";
        btnFilterOnline.UseVisualStyleBackColor = true;
        btnFilterOnline.Click += btnFilterOnline_Click;
        // 
        // btnFilterOffline
        // 
        btnFilterOffline.FlatStyle = FlatStyle.Flat;
        btnFilterOffline.Location = new Point(827, 64);
        btnFilterOffline.Margin = new Padding(3, 4, 3, 4);
        btnFilterOffline.Name = "btnFilterOffline";
        btnFilterOffline.Size = new Size(78, 40);
        btnFilterOffline.TabIndex = 10;
        btnFilterOffline.Text = "Offline";
        btnFilterOffline.UseVisualStyleBackColor = true;
        btnFilterOffline.Click += btnFilterOffline_Click;
        // 
        // gridResults
        // 
        gridResults.BackgroundColor = Color.White;
        gridResults.ColumnHeadersHeight = 29;
        gridResults.Dock = DockStyle.Fill;
        gridResults.GridColor = Color.FromArgb(230, 230, 230);
        gridResults.Location = new Point(29, 3);
        gridResults.Margin = new Padding(3, 4, 3, 4);
        gridResults.Name = "gridResults";
        gridResults.RowHeadersWidth = 51;
        gridResults.Size = new Size(1039, 589);
        gridResults.TabIndex = 0;
        // 
        // pnlGridContainer
        // 
        pnlGridContainer.BackColor = SystemColors.Control;
        pnlGridContainer.Controls.Add(gridResults);
        pnlGridContainer.Dock = DockStyle.Fill;
        pnlGridContainer.Location = new Point(0, 117);
        pnlGridContainer.Margin = new Padding(3, 4, 3, 4);
        pnlGridContainer.Name = "pnlGridContainer";
        pnlGridContainer.Padding = new Padding(29, 3, 29, 11);
        pnlGridContainer.Size = new Size(1097, 603);
        pnlGridContainer.TabIndex = 1;
        // 
        // statusStrip
        // 
        statusStrip.ImageScalingSize = new Size(20, 20);
        statusStrip.Items.AddRange(new ToolStripItem[] { lblStatus, progressBar, lblElapsed });
        statusStrip.Location = new Point(0, 720);
        statusStrip.Name = "statusStrip";
        statusStrip.Padding = new Padding(1, 0, 16, 0);
        statusStrip.Size = new Size(1097, 27);
        statusStrip.TabIndex = 2;
        // 
        // lblStatus
        // 
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(753, 21);
        lblStatus.Spring = true;
        lblStatus.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // progressBar
        // 
        progressBar.Name = "progressBar";
        progressBar.Size = new Size(183, 19);
        progressBar.Style = ProgressBarStyle.Continuous;
        // 
        // lblElapsed
        // 
        lblElapsed.Name = "lblElapsed";
        lblElapsed.Size = new Size(103, 21);
        lblElapsed.Text = "Elapsed: 00:00";
        lblElapsed.TextAlign = ContentAlignment.MiddleRight;
        // 
        // contextMenu
        // 
        contextMenu.ImageScalingSize = new Size(20, 20);
        contextMenu.Items.AddRange(new ToolStripItem[] { menuHttp, menuHttps, menuVnc, menuExplorer, sep1, menuCopyIp, menuCopyMac, menuCopyRow });
        contextMenu.Name = "contextMenu";
        contextMenu.Size = new Size(281, 178);
        contextMenu.Opening += ContextMenu_Opening;
        // 
        // menuHttp
        // 
        menuHttp.Name = "menuHttp";
        menuHttp.Size = new Size(280, 24);
        menuHttp.Text = "Open HTTP (http://<IP>)";
        menuHttp.Click += menuHttp_Click;
        // 
        // menuHttps
        // 
        menuHttps.Name = "menuHttps";
        menuHttps.Size = new Size(280, 24);
        menuHttps.Text = "Open HTTPS (https://<IP>)";
        menuHttps.Click += menuHttps_Click;
        // 
        // menuVnc
        // 
        menuVnc.Name = "menuVnc";
        menuVnc.Size = new Size(280, 24);
        menuVnc.Text = "Launch VNC Viewer";
        menuVnc.Click += menuVnc_Click;
        // 
        // menuExplorer
        // 
        menuExplorer.Name = "menuExplorer";
        menuExplorer.Size = new Size(280, 24);
        menuExplorer.Text = "Open Shared Folders (\\\\<IP>\\)";
        menuExplorer.Click += menuExplorer_Click;
        // 
        // sep1
        // 
        sep1.Name = "sep1";
        sep1.Size = new Size(277, 6);
        // 
        // menuCopyIp
        // 
        menuCopyIp.Name = "menuCopyIp";
        menuCopyIp.Size = new Size(280, 24);
        menuCopyIp.Text = "Copy IP Address";
        menuCopyIp.Click += menuCopyIp_Click;
        // 
        // menuCopyMac
        // 
        menuCopyMac.Name = "menuCopyMac";
        menuCopyMac.Size = new Size(280, 24);
        menuCopyMac.Text = "Copy MAC Address";
        menuCopyMac.Click += menuCopyMac_Click;
        // 
        // menuCopyRow
        // 
        menuCopyRow.Name = "menuCopyRow";
        menuCopyRow.Size = new Size(280, 24);
        menuCopyRow.Text = "Copy Row Details";
        menuCopyRow.Click += menuCopyRow_Click;
        // 
        // MainForm
        // 
        AcceptButton = btnStart;
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnCancel;
        ClientSize = new Size(1097, 747);
        Controls.Add(pnlGridContainer);
        Controls.Add(pnlTop);
        Controls.Add(statusStrip);
        KeyPreview = true;
        Margin = new Padding(3, 4, 3, 4);
        MinimumSize = new Size(935, 544);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "IPScan - Standalone Network IP Scanner";
        pnlTop.ResumeLayout(false);
        pnlInputWrapper.ResumeLayout(false);
        pnlInputWrapper.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)gridResults).EndInit();
        pnlGridContainer.ResumeLayout(false);
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        contextMenu.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }
}
