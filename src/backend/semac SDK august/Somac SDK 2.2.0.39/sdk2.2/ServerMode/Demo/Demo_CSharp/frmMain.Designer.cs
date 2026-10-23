namespace Demo_CSharp
{
    partial class frmMain
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.spl_UpDown = new System.Windows.Forms.SplitContainer();
            this.spl_LeftRight_Top = new System.Windows.Forms.SplitContainer();
            this.picCapturedImage = new System.Windows.Forms.PictureBox();
            this.dgv_Terminal = new System.Windows.Forms.DataGridView();
            this.ChannelIDColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.StatusColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TerminalIDColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IPColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MacColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SerialNoColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ModelNameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FirmvareVersionColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.spl_LeftRight_Bottom = new System.Windows.Forms.SplitContainer();
            this.pnlControlHolder = new System.Windows.Forms.Panel();
            this.pnlCommandList = new System.Windows.Forms.Panel();
            this.btnSend = new System.Windows.Forms.Button();
            this.cmbCommandList = new System.Windows.Forms.ComboBox();
            this.Label1 = new System.Windows.Forms.Label();
            this.Panel2 = new System.Windows.Forms.Panel();
            this.lsvMessage = new System.Windows.Forms.ListView();
            this.colTime = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colCommand = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colDetail = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.TableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.btnClearMessage = new System.Windows.Forms.Button();
            this.Label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.spl_UpDown)).BeginInit();
            this.spl_UpDown.Panel1.SuspendLayout();
            this.spl_UpDown.Panel2.SuspendLayout();
            this.spl_UpDown.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spl_LeftRight_Top)).BeginInit();
            this.spl_LeftRight_Top.Panel1.SuspendLayout();
            this.spl_LeftRight_Top.Panel2.SuspendLayout();
            this.spl_LeftRight_Top.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCapturedImage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Terminal)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spl_LeftRight_Bottom)).BeginInit();
            this.spl_LeftRight_Bottom.Panel1.SuspendLayout();
            this.spl_LeftRight_Bottom.Panel2.SuspendLayout();
            this.spl_LeftRight_Bottom.SuspendLayout();
            this.pnlCommandList.SuspendLayout();
            this.Panel2.SuspendLayout();
            this.TableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // spl_UpDown
            // 
            this.spl_UpDown.BackColor = System.Drawing.SystemColors.Control;
            this.spl_UpDown.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spl_UpDown.Location = new System.Drawing.Point(0, 0);
            this.spl_UpDown.Name = "spl_UpDown";
            this.spl_UpDown.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // spl_UpDown.Panel1
            // 
            this.spl_UpDown.Panel1.Controls.Add(this.spl_LeftRight_Top);
            // 
            // spl_UpDown.Panel2
            // 
            this.spl_UpDown.Panel2.Controls.Add(this.spl_LeftRight_Bottom);
            this.spl_UpDown.Size = new System.Drawing.Size(607, 494);
            this.spl_UpDown.SplitterDistance = 129;
            this.spl_UpDown.TabIndex = 1;
            // 
            // spl_LeftRight_Top
            // 
            this.spl_LeftRight_Top.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spl_LeftRight_Top.Location = new System.Drawing.Point(0, 0);
            this.spl_LeftRight_Top.Name = "spl_LeftRight_Top";
            // 
            // spl_LeftRight_Top.Panel1
            // 
            this.spl_LeftRight_Top.Panel1.Controls.Add(this.picCapturedImage);
            this.spl_LeftRight_Top.Panel1Collapsed = true;
            // 
            // spl_LeftRight_Top.Panel2
            // 
            this.spl_LeftRight_Top.Panel2.Controls.Add(this.dgv_Terminal);
            this.spl_LeftRight_Top.Size = new System.Drawing.Size(607, 129);
            this.spl_LeftRight_Top.SplitterDistance = 160;
            this.spl_LeftRight_Top.TabIndex = 0;
            // 
            // picCapturedImage
            // 
            this.picCapturedImage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picCapturedImage.Location = new System.Drawing.Point(0, 0);
            this.picCapturedImage.Name = "picCapturedImage";
            this.picCapturedImage.Size = new System.Drawing.Size(160, 100);
            this.picCapturedImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picCapturedImage.TabIndex = 3;
            this.picCapturedImage.TabStop = false;
            this.picCapturedImage.DoubleClick += new System.EventHandler(this.picCapturedImage_DoubleClick);
            // 
            // dgv_Terminal
            // 
            this.dgv_Terminal.AllowUserToAddRows = false;
            this.dgv_Terminal.AllowUserToDeleteRows = false;
            this.dgv_Terminal.AllowUserToResizeRows = false;
            this.dgv_Terminal.BackgroundColor = System.Drawing.Color.White;
            this.dgv_Terminal.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgv_Terminal.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Terminal.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ChannelIDColumn,
            this.StatusColumn,
            this.TerminalIDColumn,
            this.IPColumn,
            this.MacColumn,
            this.SerialNoColumn,
            this.ModelNameColumn,
            this.FirmvareVersionColumn});
            this.dgv_Terminal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_Terminal.Location = new System.Drawing.Point(0, 0);
            this.dgv_Terminal.MultiSelect = false;
            this.dgv_Terminal.Name = "dgv_Terminal";
            this.dgv_Terminal.ReadOnly = true;
            this.dgv_Terminal.RowHeadersVisible = false;
            this.dgv_Terminal.RowHeadersWidth = 11;
            this.dgv_Terminal.RowTemplate.Height = 20;
            this.dgv_Terminal.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_Terminal.Size = new System.Drawing.Size(607, 129);
            this.dgv_Terminal.TabIndex = 2;
            // 
            // ChannelIDColumn
            // 
            this.ChannelIDColumn.DataPropertyName = "ChannelID";
            this.ChannelIDColumn.HeaderText = "ChannelID";
            this.ChannelIDColumn.Name = "ChannelIDColumn";
            this.ChannelIDColumn.ReadOnly = true;
            this.ChannelIDColumn.Visible = false;
            // 
            // StatusColumn
            // 
            this.StatusColumn.DataPropertyName = "Status";
            this.StatusColumn.HeaderText = "Status";
            this.StatusColumn.Name = "StatusColumn";
            this.StatusColumn.ReadOnly = true;
            this.StatusColumn.Width = 70;
            // 
            // TerminalIDColumn
            // 
            this.TerminalIDColumn.DataPropertyName = "TerminalID";
            this.TerminalIDColumn.HeaderText = "TerminalID";
            this.TerminalIDColumn.Name = "TerminalIDColumn";
            this.TerminalIDColumn.ReadOnly = true;
            // 
            // IPColumn
            // 
            this.IPColumn.DataPropertyName = "IPAddress";
            this.IPColumn.HeaderText = "IP Address";
            this.IPColumn.Name = "IPColumn";
            this.IPColumn.ReadOnly = true;
            // 
            // MacColumn
            // 
            this.MacColumn.DataPropertyName = "MacAddress";
            this.MacColumn.HeaderText = "Mac Address";
            this.MacColumn.Name = "MacColumn";
            this.MacColumn.ReadOnly = true;
            this.MacColumn.Width = 120;
            // 
            // SerialNoColumn
            // 
            this.SerialNoColumn.DataPropertyName = "SerialNo";
            this.SerialNoColumn.HeaderText = "Serial No";
            this.SerialNoColumn.Name = "SerialNoColumn";
            this.SerialNoColumn.ReadOnly = true;
            // 
            // ModelNameColumn
            // 
            this.ModelNameColumn.DataPropertyName = "ModelName";
            this.ModelNameColumn.HeaderText = "ModelName";
            this.ModelNameColumn.Name = "ModelNameColumn";
            this.ModelNameColumn.ReadOnly = true;
            this.ModelNameColumn.Width = 120;
            // 
            // FirmvareVersionColumn
            // 
            this.FirmvareVersionColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.FirmvareVersionColumn.DataPropertyName = "FirmwareVersion";
            this.FirmvareVersionColumn.HeaderText = "FirmwareVersion";
            this.FirmvareVersionColumn.Name = "FirmvareVersionColumn";
            this.FirmvareVersionColumn.ReadOnly = true;
            // 
            // spl_LeftRight_Bottom
            // 
            this.spl_LeftRight_Bottom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spl_LeftRight_Bottom.Location = new System.Drawing.Point(0, 0);
            this.spl_LeftRight_Bottom.Name = "spl_LeftRight_Bottom";
            // 
            // spl_LeftRight_Bottom.Panel1
            // 
            this.spl_LeftRight_Bottom.Panel1.Controls.Add(this.pnlControlHolder);
            this.spl_LeftRight_Bottom.Panel1.Controls.Add(this.pnlCommandList);
            // 
            // spl_LeftRight_Bottom.Panel2
            // 
            this.spl_LeftRight_Bottom.Panel2.Controls.Add(this.Panel2);
            this.spl_LeftRight_Bottom.Panel2.Controls.Add(this.TableLayoutPanel1);
            this.spl_LeftRight_Bottom.Size = new System.Drawing.Size(607, 361);
            this.spl_LeftRight_Bottom.SplitterDistance = 160;
            this.spl_LeftRight_Bottom.TabIndex = 0;
            // 
            // pnlControlHolder
            // 
            this.pnlControlHolder.AutoScroll = true;
            this.pnlControlHolder.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlControlHolder.Location = new System.Drawing.Point(0, 68);
            this.pnlControlHolder.Name = "pnlControlHolder";
            this.pnlControlHolder.Size = new System.Drawing.Size(160, 293);
            this.pnlControlHolder.TabIndex = 0;
            // 
            // pnlCommandList
            // 
            this.pnlCommandList.Controls.Add(this.btnSend);
            this.pnlCommandList.Controls.Add(this.cmbCommandList);
            this.pnlCommandList.Controls.Add(this.Label1);
            this.pnlCommandList.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCommandList.Location = new System.Drawing.Point(0, 0);
            this.pnlCommandList.Name = "pnlCommandList";
            this.pnlCommandList.Size = new System.Drawing.Size(160, 68);
            this.pnlCommandList.TabIndex = 0;
            // 
            // btnSend
            // 
            this.btnSend.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnSend.Location = new System.Drawing.Point(0, 45);
            this.btnSend.Name = "btnSend";
            this.btnSend.Size = new System.Drawing.Size(160, 23);
            this.btnSend.TabIndex = 0;
            this.btnSend.Text = "Send";
            this.btnSend.UseVisualStyleBackColor = true;
            this.btnSend.Click += new System.EventHandler(this.btnSend_Click);
            // 
            // cmbCommandList
            // 
            this.cmbCommandList.Dock = System.Windows.Forms.DockStyle.Top;
            this.cmbCommandList.DropDownHeight = 300;
            this.cmbCommandList.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCommandList.FormattingEnabled = true;
            this.cmbCommandList.IntegralHeight = false;
            this.cmbCommandList.Items.AddRange(new object[] {
            "0x00 Demo(Method or function)",
            "0x01 User deletion",
            "0x02 All users deletion",
            "0x03 Query that a user I.D. is already assigned",
            "0x04 Query the number of already registered users",
            "0x05 Query that a Card No. is already assigned",
            "0x06 Retrieving user I.D. list",
            "0x07 Register/Modify User Data",
            "0x08 Get User Data",
            "0x09 Set BF50 Card No",
            "0x0A Get BF50 Card No",
            "0x10 Asking current Time & Date",
            "0x11 Set New Time & Date",
            "0x12 Reboot System",
            "0x13 Get Serial Number",
            "0x14 Change Admin/Common Password",
            "0x15 Get Admin/Common Password",
            "0x16 Configure system parameter",
            "0x17 Get System Parameter",
            "0x18 Set WEB Log-on Password",
            "0x19 Get WEB Log-on Password",
            "0x1A Set Multi-Badge ID",
            "0x1B Get Multi-Badge ID",
            "0x1C Get System Information",
            "0x1F Scan Fingerprint/Face Template From Terminal",
            "0x20 Add Time Set",
            "0x21 Delete One Time Set",
            "0x22 Delete All Time Set",
            "0x23 Get One Time Set",
            "0x24 Add Time Zone",
            "0x25 Delete One Time Zone",
            "0x26 Delete All Time Zone",
            "0x27 Get One Time Zone",
            "0x28 Add Group",
            "0x29 Delete One Group",
            "0x2A Delete All Group",
            "0x2B Get One Group",
            "0x2C Add Holiday",
            "0x2D Delete One Holiday",
            "0x2E Delete All Holiday",
            "0x2F Get All Holiday",
            "0x30 Door Setting",
            "0x31 Get Door Setting",
            "0x32 Relay (for Door lock) Remote Control",
            "0x33 Get Relay (for Door lock) Status",
            "0x34 Set Alarm Level ",
            "0x35 Get All Alarm Level",
            "0x36 Get Door Sensor status",
            "0x37 BF50 Relay (No.2,No.3) Control",
            "0x38 Change User Anti-Pass back Level",
            "0x39 Get Current User Anti-Pass back Level",
            "0x3A Auto Search BF50/BF20",
            "0x3B Get BF50/BF20 Status",
            "0x3C Change Alarm/Defense State",
            "0x3D Set Alarm E-mail Address",
            "0x3E Get Alarm E-mail Address",
            "0x3F Pulse Open Door",
            "0x40 Querying the number of log",
            "0x41 Retrieving all entry/exit Log ",
            "0x42 Deleting all entry/exit log",
            "0x43 Retrieving all latest logs on the SEMAC",
            "0x44 Retrieving all Non-Retrieved logs on the SEMAC",
            "0x45 Delete all Non-Retrieved logs on the SEMAC",
            "0x46 Retrieving the oldest Non-Retrieved logs on the SEMAC",
            "0x47 Delete specified Non-Retrieved logs on the SEMAC",
            "0x48 Retrieving TimeSet I.D. list",
            "0x49 Retrieving TimeZone I.D. list",
            "0x4A Retrieving Group I.D. list",
            "0x4B Get BF333 Status",
            "0x4C Get All Alarm Level V2",
            "0x4D Set All Alarm Level V2",
            "0x4E Set FunctionKey Definition",
            "0x4F Delete FunctionKey Definition",
            "0x53 Set FunctionKey Trigger",
            "0x54 Delete FunctionKey Trigger",
            "0x5D Get AllRing Definition",
            "0x5E Set All Ring Definition",
            "0x5F Delete All Ring Definition",
            "0x60 Set Start Floor",
            "0x61 Get Start Floor",
            "0x62 Clear All FloorInfo",
            "0x63 Set Accessible Floor For Specified Group",
            "0x64 Get Accessible Floor For Specified Group",
            "0x65 Remote Pulse Open One Floor",
            "0x67 Remote Pulse Open Multi Floors",
            "0x70 Set Webpass IP",
            "0x71 Get Webpass IP",
            "0x72 Set OSDP Status",
            "0x73 Get OSDP Status",
            "0x76 Set Parameter",
            "0x77 Get Parameter",
            "0x78 Retrieving EntryExit Logs By Date",
            "0x90 Door Setting For BF",
            "0x91 Get Door Setting For BF",
            "0x98 Set Mifare Key",
            "0x99 Get Mifare Key"});
            this.cmbCommandList.Location = new System.Drawing.Point(0, 22);
            this.cmbCommandList.Name = "cmbCommandList";
            this.cmbCommandList.Size = new System.Drawing.Size(160, 20);
            this.cmbCommandList.TabIndex = 0;
            this.cmbCommandList.SelectedIndexChanged += new System.EventHandler(this.cmbCommandList_SelectedIndexChanged);
            // 
            // Label1
            // 
            this.Label1.Dock = System.Windows.Forms.DockStyle.Top;
            this.Label1.Location = new System.Drawing.Point(0, 0);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(160, 22);
            this.Label1.TabIndex = 0;
            this.Label1.Text = "Command List";
            this.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Panel2
            // 
            this.Panel2.Controls.Add(this.lsvMessage);
            this.Panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Panel2.Location = new System.Drawing.Point(0, 22);
            this.Panel2.Name = "Panel2";
            this.Panel2.Size = new System.Drawing.Size(443, 339);
            this.Panel2.TabIndex = 0;
            // 
            // lsvMessage
            // 
            this.lsvMessage.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colTime,
            this.colCommand,
            this.colDetail});
            this.lsvMessage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lsvMessage.FullRowSelect = true;
            this.lsvMessage.HideSelection = false;
            this.lsvMessage.Location = new System.Drawing.Point(0, 0);
            this.lsvMessage.MultiSelect = false;
            this.lsvMessage.Name = "lsvMessage";
            this.lsvMessage.ShowItemToolTips = true;
            this.lsvMessage.Size = new System.Drawing.Size(443, 339);
            this.lsvMessage.TabIndex = 0;
            this.lsvMessage.UseCompatibleStateImageBehavior = false;
            this.lsvMessage.View = System.Windows.Forms.View.Details;
            // 
            // colTime
            // 
            this.colTime.Text = "Time";
            // 
            // colCommand
            // 
            this.colCommand.Text = "Command";
            this.colCommand.Width = 180;
            // 
            // colDetail
            // 
            this.colDetail.Text = "Detail";
            this.colDetail.Width = 500;
            // 
            // TableLayoutPanel1
            // 
            this.TableLayoutPanel1.ColumnCount = 2;
            this.TableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.TableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.TableLayoutPanel1.Controls.Add(this.btnClearMessage, 1, 0);
            this.TableLayoutPanel1.Controls.Add(this.Label2, 0, 0);
            this.TableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.TableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.TableLayoutPanel1.Name = "TableLayoutPanel1";
            this.TableLayoutPanel1.RowCount = 1;
            this.TableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.TableLayoutPanel1.Size = new System.Drawing.Size(443, 22);
            this.TableLayoutPanel1.TabIndex = 1;
            // 
            // btnClearMessage
            // 
            this.btnClearMessage.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnClearMessage.Location = new System.Drawing.Point(323, 0);
            this.btnClearMessage.Margin = new System.Windows.Forms.Padding(0);
            this.btnClearMessage.Name = "btnClearMessage";
            this.btnClearMessage.Size = new System.Drawing.Size(120, 22);
            this.btnClearMessage.TabIndex = 1;
            this.btnClearMessage.Text = "Clear Message";
            this.btnClearMessage.UseVisualStyleBackColor = true;
            this.btnClearMessage.Click += new System.EventHandler(this.btnClearMessage_Click);
            // 
            // Label2
            // 
            this.Label2.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.Label2.AutoSize = true;
            this.Label2.Location = new System.Drawing.Point(3, 5);
            this.Label2.Name = "Label2";
            this.Label2.Size = new System.Drawing.Size(47, 12);
            this.Label2.TabIndex = 0;
            this.Label2.Text = "Message";
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(607, 494);
            this.Controls.Add(this.spl_UpDown);
            this.Name = "frmMain";
            this.Text = "SemacV14 - Demo2.2(C#)";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.spl_UpDown.Panel1.ResumeLayout(false);
            this.spl_UpDown.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spl_UpDown)).EndInit();
            this.spl_UpDown.ResumeLayout(false);
            this.spl_LeftRight_Top.Panel1.ResumeLayout(false);
            this.spl_LeftRight_Top.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spl_LeftRight_Top)).EndInit();
            this.spl_LeftRight_Top.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picCapturedImage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Terminal)).EndInit();
            this.spl_LeftRight_Bottom.Panel1.ResumeLayout(false);
            this.spl_LeftRight_Bottom.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spl_LeftRight_Bottom)).EndInit();
            this.spl_LeftRight_Bottom.ResumeLayout(false);
            this.pnlCommandList.ResumeLayout(false);
            this.Panel2.ResumeLayout(false);
            this.TableLayoutPanel1.ResumeLayout(false);
            this.TableLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        internal System.Windows.Forms.SplitContainer spl_UpDown;
        internal System.Windows.Forms.SplitContainer spl_LeftRight_Top;
        internal System.Windows.Forms.PictureBox picCapturedImage;
        internal System.Windows.Forms.DataGridView dgv_Terminal;
        internal System.Windows.Forms.DataGridViewTextBoxColumn ChannelIDColumn;
        internal System.Windows.Forms.DataGridViewTextBoxColumn StatusColumn;
        internal System.Windows.Forms.DataGridViewTextBoxColumn TerminalIDColumn;
        internal System.Windows.Forms.DataGridViewTextBoxColumn IPColumn;
        internal System.Windows.Forms.DataGridViewTextBoxColumn MacColumn;
        internal System.Windows.Forms.DataGridViewTextBoxColumn SerialNoColumn;
        internal System.Windows.Forms.DataGridViewTextBoxColumn ModelNameColumn;
        internal System.Windows.Forms.DataGridViewTextBoxColumn FirmvareVersionColumn;
        internal System.Windows.Forms.SplitContainer spl_LeftRight_Bottom;
        internal System.Windows.Forms.Panel pnlControlHolder;
        internal System.Windows.Forms.Panel pnlCommandList;
        internal System.Windows.Forms.Button btnSend;
        internal System.Windows.Forms.ComboBox cmbCommandList;
        internal System.Windows.Forms.Label Label1;
        internal System.Windows.Forms.Panel Panel2;
        internal System.Windows.Forms.ListView lsvMessage;
        internal System.Windows.Forms.ColumnHeader colTime;
        internal System.Windows.Forms.ColumnHeader colCommand;
        internal System.Windows.Forms.ColumnHeader colDetail;
        internal System.Windows.Forms.TableLayoutPanel TableLayoutPanel1;
        internal System.Windows.Forms.Button btnClearMessage;
        internal System.Windows.Forms.Label Label2;
    }
}

