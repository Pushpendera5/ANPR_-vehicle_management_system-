<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmMain
    Inherits System.Windows.Forms.Form

    'Form 重写 Dispose，以清理组件列表。
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Windows 窗体设计器所必需的
    Private components As System.ComponentModel.IContainer

    '注意: 以下过程是 Windows 窗体设计器所必需的
    '可以使用 Windows 窗体设计器修改它。
    '不要使用代码编辑器修改它。
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.spl_UpDown = New System.Windows.Forms.SplitContainer()
        Me.txtTerminalID = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtTerminalIPAddress = New System.Windows.Forms.TextBox()
        Me.txtTerminalPort = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.spl_LeftRight_Bottom = New System.Windows.Forms.SplitContainer()
        Me.pnlControlHolder = New System.Windows.Forms.Panel()
        Me.pnlCommandList = New System.Windows.Forms.Panel()
        Me.btnSend = New System.Windows.Forms.Button()
        Me.cmbCommandList = New System.Windows.Forms.ComboBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.lsvMessage = New System.Windows.Forms.ListView()
        Me.colTime = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.colCommand = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.colDetail = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.btnClearMessage = New System.Windows.Forms.Button()
        Me.Label2 = New System.Windows.Forms.Label()
        CType(Me.spl_UpDown, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.spl_UpDown.Panel1.SuspendLayout()
        Me.spl_UpDown.Panel2.SuspendLayout()
        Me.spl_UpDown.SuspendLayout()
        CType(Me.spl_LeftRight_Bottom, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.spl_LeftRight_Bottom.Panel1.SuspendLayout()
        Me.spl_LeftRight_Bottom.Panel2.SuspendLayout()
        Me.spl_LeftRight_Bottom.SuspendLayout()
        Me.pnlCommandList.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'spl_UpDown
        '
        Me.spl_UpDown.BackColor = System.Drawing.SystemColors.Control
        Me.spl_UpDown.Dock = System.Windows.Forms.DockStyle.Fill
        Me.spl_UpDown.Location = New System.Drawing.Point(0, 0)
        Me.spl_UpDown.Name = "spl_UpDown"
        Me.spl_UpDown.Orientation = System.Windows.Forms.Orientation.Horizontal
        '
        'spl_UpDown.Panel1
        '
        Me.spl_UpDown.Panel1.Controls.Add(Me.txtTerminalID)
        Me.spl_UpDown.Panel1.Controls.Add(Me.Label5)
        Me.spl_UpDown.Panel1.Controls.Add(Me.txtTerminalIPAddress)
        Me.spl_UpDown.Panel1.Controls.Add(Me.txtTerminalPort)
        Me.spl_UpDown.Panel1.Controls.Add(Me.Label3)
        Me.spl_UpDown.Panel1.Controls.Add(Me.Label4)
        '
        'spl_UpDown.Panel2
        '
        Me.spl_UpDown.Panel2.Controls.Add(Me.spl_LeftRight_Bottom)
        Me.spl_UpDown.Size = New System.Drawing.Size(946, 549)
        Me.spl_UpDown.SplitterDistance = 100
        Me.spl_UpDown.TabIndex = 0
        '
        'txtTerminalID
        '
        Me.txtTerminalID.Location = New System.Drawing.Point(639, 37)
        Me.txtTerminalID.Name = "txtTerminalID"
        Me.txtTerminalID.Size = New System.Drawing.Size(72, 21)
        Me.txtTerminalID.TabIndex = 1
        Me.txtTerminalID.Text = "1"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(562, 41)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(71, 12)
        Me.Label5.TabIndex = 0
        Me.Label5.Text = "Terminal ID"
        '
        'txtTerminalIPAddress
        '
        Me.txtTerminalIPAddress.Location = New System.Drawing.Point(164, 36)
        Me.txtTerminalIPAddress.Name = "txtTerminalIPAddress"
        Me.txtTerminalIPAddress.Size = New System.Drawing.Size(120, 21)
        Me.txtTerminalIPAddress.TabIndex = 1
        Me.txtTerminalIPAddress.Text = "192.168.0.66"
        '
        'txtTerminalPort
        '
        Me.txtTerminalPort.Location = New System.Drawing.Point(421, 36)
        Me.txtTerminalPort.Name = "txtTerminalPort"
        Me.txtTerminalPort.Size = New System.Drawing.Size(71, 21)
        Me.txtTerminalPort.TabIndex = 1
        Me.txtTerminalPort.Text = "2000"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(87, 40)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(71, 12)
        Me.Label3.TabIndex = 0
        Me.Label3.Text = "Terminal IP"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(332, 40)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(83, 12)
        Me.Label4.TabIndex = 0
        Me.Label4.Text = "Terminal Port"
        '
        'spl_LeftRight_Bottom
        '
        Me.spl_LeftRight_Bottom.Dock = System.Windows.Forms.DockStyle.Fill
        Me.spl_LeftRight_Bottom.Location = New System.Drawing.Point(0, 0)
        Me.spl_LeftRight_Bottom.Name = "spl_LeftRight_Bottom"
        '
        'spl_LeftRight_Bottom.Panel1
        '
        Me.spl_LeftRight_Bottom.Panel1.Controls.Add(Me.pnlControlHolder)
        Me.spl_LeftRight_Bottom.Panel1.Controls.Add(Me.pnlCommandList)
        '
        'spl_LeftRight_Bottom.Panel2
        '
        Me.spl_LeftRight_Bottom.Panel2.Controls.Add(Me.Panel2)
        Me.spl_LeftRight_Bottom.Panel2.Controls.Add(Me.TableLayoutPanel1)
        Me.spl_LeftRight_Bottom.Size = New System.Drawing.Size(946, 445)
        Me.spl_LeftRight_Bottom.SplitterDistance = 303
        Me.spl_LeftRight_Bottom.TabIndex = 0
        '
        'pnlControlHolder
        '
        Me.pnlControlHolder.AutoScroll = True
        Me.pnlControlHolder.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlControlHolder.Location = New System.Drawing.Point(0, 68)
        Me.pnlControlHolder.Name = "pnlControlHolder"
        Me.pnlControlHolder.Size = New System.Drawing.Size(303, 377)
        Me.pnlControlHolder.TabIndex = 0
        '
        'pnlCommandList
        '
        Me.pnlCommandList.Controls.Add(Me.btnSend)
        Me.pnlCommandList.Controls.Add(Me.cmbCommandList)
        Me.pnlCommandList.Controls.Add(Me.Label1)
        Me.pnlCommandList.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlCommandList.Location = New System.Drawing.Point(0, 0)
        Me.pnlCommandList.Name = "pnlCommandList"
        Me.pnlCommandList.Size = New System.Drawing.Size(303, 68)
        Me.pnlCommandList.TabIndex = 0
        '
        'btnSend
        '
        Me.btnSend.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.btnSend.Location = New System.Drawing.Point(0, 45)
        Me.btnSend.Name = "btnSend"
        Me.btnSend.Size = New System.Drawing.Size(303, 23)
        Me.btnSend.TabIndex = 0
        Me.btnSend.Text = "Send"
        Me.btnSend.UseVisualStyleBackColor = True
        '
        'cmbCommandList
        '
        Me.cmbCommandList.Dock = System.Windows.Forms.DockStyle.Top
        Me.cmbCommandList.DropDownHeight = 300
        Me.cmbCommandList.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbCommandList.FormattingEnabled = True
        Me.cmbCommandList.IntegralHeight = False
        Me.cmbCommandList.Items.AddRange(New Object() {"0x00 Demo(Method or function)", "0x01 User deletion", "0x02 All users deletion", "0x03 Query that a user I.D. is already assigned", "0x04 Query the number of already registered users", "0x05 Query that a Card No. is already assigned", "0x06 Retrieving user I.D. list", "0x07 Register/Modify User Data", "0x08 Get User Data", "0x09 Set BF50 Card No", "0x0A Get BF50 Card No", "0x10 Asking current Time & Date", "0x11 Set New Time & Date", "0x12 Reboot System", "0x13 Get Serial Number", "0x14 Change Admin/Common Password", "0x15 Get Admin/Common Password", "0x16 Configure system parameter", "0x17 Get System Parameter", "0x18 Set WEB Log-on Password", "0x19 Get WEB Log-on Password", "0x1A Set Multi-Badge ID", "0x1B Get Multi-Badge ID", "0x1C Get System Information", "0x1F Scan Fingerprint/Face Template From Terminal", "0x20 Add Time Set", "0x21 Delete One Time Set", "0x22 Delete All Time Set", "0x23 Get One Time Set", "0x24 Add Time Zone", "0x25 Delete One Time Zone", "0x26 Delete All Time Zone", "0x27 Get One Time Zone", "0x28 Add Group", "0x29 Delete One Group", "0x2A Delete All Group", "0x2B Get One Group", "0x2C Add Holiday", "0x2D Delete One Holiday", "0x2E Delete All Holiday", "0x2F Get All Holiday", "0x30 Door Setting", "0x31 Get Door Setting", "0x32 Relay (for Door lock) Remote Control", "0x33 Get Relay (for Door lock) Status", "0x34 Set Alarm Level ", "0x35 Get All Alarm Level", "0x36 Get Door Sensor status", "0x37 BF50 Relay (No.2,No.3) Control", "0x38 Change User Anti-Pass back Level", "0x39 Get Current User Anti-Pass back Level", "0x3A Auto Search BF50/BF20", "0x3B Get BF50/BF20 Status", "0x3C Change Alarm/Defense State", "0x3D Set Alarm E-mail Address", "0x3E Get Alarm E-mail Address", "0x3F Pulse Open Door", "0x40 Querying the number of log", "0x41 Retrieving all entry/exit Log ", "0x42 Deleting all entry/exit log", "0x43 Retrieving all latest logs on the SEMAC", "0x44 Retrieving all Non-Retrieved logs on the SEMAC", "0x45 Delete all Non-Retrieved logs on the SEMAC", "0x46 Retrieving the oldest Non-Retrieved logs on the SEMAC", "0x47 Delete specified Non-Retrieved logs on the SEMAC", "0x48 Retrieving TimeSet I.D. list", "0x49 Retrieving TimeZone I.D. list", "0x4A Retrieving Group I.D. list", "0x4B Get BF333 Status", "0x4C Get All Alarm Level V2", "0x4D Set All Alarm Level V2", "0x4E Set FunctionKey Definition", "0x4F Delete FunctionKey Definition", "0x53 Set FunctionKey Trigger", "0x54 Delete FunctionKey Trigger", "0x5D Get AllRing Definition", "0x5E Set All Ring Definition", "0x5F Delete All Ring Definition", "0x60 Set Start Floor", "0x61 Get Start Floor", "0x62 Clear All FloorInfo", "0x63 Set Accessible Floor For Specified Group", "0x64 Get Accessible Floor For Specified Group", "0x65 Remote Pulse Open One Floor", "0x67 Remote Pulse Open Multi Floors", "0x70 Set Webpass IP", "0x71 Get Webpass IP", "0x72 Set OSDP Status", "0x73 Get OSDP Status", "0x76 Set Parameter", "0x77 Get Parameter", "0x78 Retrieving EntryExit Logs By Date", "0x90 Door Setting For BF", "0x91 Get Door Setting For BF", "0x98 Set Mifare Key", "0x99 Get Mifare Key"})
        Me.cmbCommandList.Location = New System.Drawing.Point(0, 22)
        Me.cmbCommandList.Name = "cmbCommandList"
        Me.cmbCommandList.Size = New System.Drawing.Size(303, 20)
        Me.cmbCommandList.TabIndex = 0
        '
        'Label1
        '
        Me.Label1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Label1.Location = New System.Drawing.Point(0, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(303, 22)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Command List"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.lsvMessage)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel2.Location = New System.Drawing.Point(0, 22)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(639, 423)
        Me.Panel2.TabIndex = 0
        '
        'lsvMessage
        '
        Me.lsvMessage.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.colTime, Me.colCommand, Me.colDetail})
        Me.lsvMessage.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lsvMessage.FullRowSelect = True
        Me.lsvMessage.HideSelection = False
        Me.lsvMessage.Location = New System.Drawing.Point(0, 0)
        Me.lsvMessage.MultiSelect = False
        Me.lsvMessage.Name = "lsvMessage"
        Me.lsvMessage.ShowItemToolTips = True
        Me.lsvMessage.Size = New System.Drawing.Size(639, 423)
        Me.lsvMessage.TabIndex = 0
        Me.lsvMessage.UseCompatibleStateImageBehavior = False
        Me.lsvMessage.View = System.Windows.Forms.View.Details
        '
        'colTime
        '
        Me.colTime.Text = "Time"
        '
        'colCommand
        '
        Me.colCommand.Text = "Command"
        Me.colCommand.Width = 180
        '
        'colDetail
        '
        Me.colDetail.Text = "Detail"
        Me.colDetail.Width = 500
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.ColumnCount = 2
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120.0!))
        Me.TableLayoutPanel1.Controls.Add(Me.btnClearMessage, 1, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.Label2, 0, 0)
        Me.TableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(0, 0)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 1
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(639, 22)
        Me.TableLayoutPanel1.TabIndex = 1
        '
        'btnClearMessage
        '
        Me.btnClearMessage.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnClearMessage.Location = New System.Drawing.Point(519, 0)
        Me.btnClearMessage.Margin = New System.Windows.Forms.Padding(0)
        Me.btnClearMessage.Name = "btnClearMessage"
        Me.btnClearMessage.Size = New System.Drawing.Size(120, 22)
        Me.btnClearMessage.TabIndex = 1
        Me.btnClearMessage.Text = "Clear Message"
        Me.btnClearMessage.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(3, 5)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(47, 12)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "Message"
        '
        'frmMain
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Control
        Me.ClientSize = New System.Drawing.Size(946, 549)
        Me.Controls.Add(Me.spl_UpDown)
        Me.Name = "frmMain"
        Me.Text = "SemacV14 - Demo2.2(VB.Net)"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.spl_UpDown.Panel1.ResumeLayout(False)
        Me.spl_UpDown.Panel1.PerformLayout()
        Me.spl_UpDown.Panel2.ResumeLayout(False)
        CType(Me.spl_UpDown, System.ComponentModel.ISupportInitialize).EndInit()
        Me.spl_UpDown.ResumeLayout(False)
        Me.spl_LeftRight_Bottom.Panel1.ResumeLayout(False)
        Me.spl_LeftRight_Bottom.Panel2.ResumeLayout(False)
        CType(Me.spl_LeftRight_Bottom, System.ComponentModel.ISupportInitialize).EndInit()
        Me.spl_LeftRight_Bottom.ResumeLayout(False)
        Me.pnlCommandList.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.TableLayoutPanel1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents spl_UpDown As System.Windows.Forms.SplitContainer
    Friend WithEvents spl_LeftRight_Bottom As System.Windows.Forms.SplitContainer
    Friend WithEvents pnlControlHolder As System.Windows.Forms.Panel
    Friend WithEvents pnlCommandList As System.Windows.Forms.Panel
    Friend WithEvents cmbCommandList As System.Windows.Forms.ComboBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents btnSend As System.Windows.Forms.Button
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents TableLayoutPanel1 As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents btnClearMessage As System.Windows.Forms.Button
    Friend WithEvents lsvMessage As System.Windows.Forms.ListView
    Friend WithEvents colTime As System.Windows.Forms.ColumnHeader
    Friend WithEvents colCommand As System.Windows.Forms.ColumnHeader
    Friend WithEvents colDetail As System.Windows.Forms.ColumnHeader
    Friend WithEvents txtTerminalID As System.Windows.Forms.TextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents txtTerminalPort As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtTerminalIPAddress As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Panel2 As System.Windows.Forms.Panel

End Class
