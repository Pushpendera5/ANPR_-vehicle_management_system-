<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Me.dgv_Terminal = New System.Windows.Forms.DataGridView
        Me.Panel2 = New System.Windows.Forms.Panel
        Me.lsvMessage = New System.Windows.Forms.ListView
        Me.colTime = New System.Windows.Forms.ColumnHeader
        Me.colCommand = New System.Windows.Forms.ColumnHeader
        Me.colDetail = New System.Windows.Forms.ColumnHeader
        Me.btnClearMessage = New System.Windows.Forms.Button
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel
        Me.Label2 = New System.Windows.Forms.Label
        Me.spl_LeftRight_Bottom = New System.Windows.Forms.SplitContainer
        Me.btnReadIOState = New System.Windows.Forms.Button
        Me.Label7 = New System.Windows.Forms.Label
        Me.btnDeleteAllSysLog = New System.Windows.Forms.Button
        Me.Label6 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.btnSendOutput = New System.Windows.Forms.Button
        Me.Label3 = New System.Windows.Forms.Label
        Me.numRelayNo = New System.Windows.Forms.NumericUpDown
        Me.comboState = New System.Windows.Forms.ComboBox
        Me.Label4 = New System.Windows.Forms.Label
        Me.Label5 = New System.Windows.Forms.Label
        Me.numLatchTime = New System.Windows.Forms.NumericUpDown
        Me.picCapturedImage = New System.Windows.Forms.PictureBox
        Me.spl_LeftRight_Top = New System.Windows.Forms.SplitContainer
        Me.spl_UpDown = New System.Windows.Forms.SplitContainer
        Me.StatusColumn = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.TerminalID = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.IPColumn = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.MacAddress = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ModelNameColumn = New System.Windows.Forms.DataGridViewTextBoxColumn
        CType(Me.dgv_Terminal, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.spl_LeftRight_Bottom.Panel1.SuspendLayout()
        Me.spl_LeftRight_Bottom.Panel2.SuspendLayout()
        Me.spl_LeftRight_Bottom.SuspendLayout()
        CType(Me.numRelayNo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numLatchTime, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picCapturedImage, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.spl_LeftRight_Top.Panel1.SuspendLayout()
        Me.spl_LeftRight_Top.Panel2.SuspendLayout()
        Me.spl_LeftRight_Top.SuspendLayout()
        Me.spl_UpDown.Panel1.SuspendLayout()
        Me.spl_UpDown.Panel2.SuspendLayout()
        Me.spl_UpDown.SuspendLayout()
        Me.SuspendLayout()
        '
        'dgv_Terminal
        '
        Me.dgv_Terminal.AllowUserToAddRows = False
        Me.dgv_Terminal.AllowUserToDeleteRows = False
        Me.dgv_Terminal.AllowUserToResizeRows = False
        Me.dgv_Terminal.BackgroundColor = System.Drawing.Color.White
        Me.dgv_Terminal.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.dgv_Terminal.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgv_Terminal.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.StatusColumn, Me.TerminalID, Me.IPColumn, Me.MacAddress, Me.ModelNameColumn})
        Me.dgv_Terminal.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgv_Terminal.Location = New System.Drawing.Point(0, 0)
        Me.dgv_Terminal.MultiSelect = False
        Me.dgv_Terminal.Name = "dgv_Terminal"
        Me.dgv_Terminal.ReadOnly = True
        Me.dgv_Terminal.RowHeadersVisible = False
        Me.dgv_Terminal.RowHeadersWidth = 11
        Me.dgv_Terminal.RowTemplate.Height = 20
        Me.dgv_Terminal.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgv_Terminal.Size = New System.Drawing.Size(892, 133)
        Me.dgv_Terminal.TabIndex = 2
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.lsvMessage)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel2.Location = New System.Drawing.Point(0, 22)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(596, 350)
        Me.Panel2.TabIndex = 0
        '
        'lsvMessage
        '
        Me.lsvMessage.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.colTime, Me.colCommand, Me.colDetail})
        Me.lsvMessage.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lsvMessage.FullRowSelect = True
        Me.lsvMessage.Location = New System.Drawing.Point(0, 0)
        Me.lsvMessage.MultiSelect = False
        Me.lsvMessage.Name = "lsvMessage"
        Me.lsvMessage.ShowItemToolTips = True
        Me.lsvMessage.Size = New System.Drawing.Size(596, 350)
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
        'btnClearMessage
        '
        Me.btnClearMessage.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnClearMessage.Location = New System.Drawing.Point(476, 0)
        Me.btnClearMessage.Margin = New System.Windows.Forms.Padding(0)
        Me.btnClearMessage.Name = "btnClearMessage"
        Me.btnClearMessage.Size = New System.Drawing.Size(120, 22)
        Me.btnClearMessage.TabIndex = 1
        Me.btnClearMessage.Text = "Clear Message"
        Me.btnClearMessage.UseVisualStyleBackColor = True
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
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(596, 22)
        Me.TableLayoutPanel1.TabIndex = 1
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
        'spl_LeftRight_Bottom
        '
        Me.spl_LeftRight_Bottom.Dock = System.Windows.Forms.DockStyle.Fill
        Me.spl_LeftRight_Bottom.Location = New System.Drawing.Point(0, 0)
        Me.spl_LeftRight_Bottom.Name = "spl_LeftRight_Bottom"
        '
        'spl_LeftRight_Bottom.Panel1
        '
        Me.spl_LeftRight_Bottom.Panel1.Controls.Add(Me.btnReadIOState)
        Me.spl_LeftRight_Bottom.Panel1.Controls.Add(Me.Label7)
        Me.spl_LeftRight_Bottom.Panel1.Controls.Add(Me.btnDeleteAllSysLog)
        Me.spl_LeftRight_Bottom.Panel1.Controls.Add(Me.Label6)
        Me.spl_LeftRight_Bottom.Panel1.Controls.Add(Me.Label1)
        Me.spl_LeftRight_Bottom.Panel1.Controls.Add(Me.btnSendOutput)
        Me.spl_LeftRight_Bottom.Panel1.Controls.Add(Me.Label3)
        Me.spl_LeftRight_Bottom.Panel1.Controls.Add(Me.numRelayNo)
        Me.spl_LeftRight_Bottom.Panel1.Controls.Add(Me.comboState)
        Me.spl_LeftRight_Bottom.Panel1.Controls.Add(Me.Label4)
        Me.spl_LeftRight_Bottom.Panel1.Controls.Add(Me.Label5)
        Me.spl_LeftRight_Bottom.Panel1.Controls.Add(Me.numLatchTime)
        '
        'spl_LeftRight_Bottom.Panel2
        '
        Me.spl_LeftRight_Bottom.Panel2.Controls.Add(Me.Panel2)
        Me.spl_LeftRight_Bottom.Panel2.Controls.Add(Me.TableLayoutPanel1)
        Me.spl_LeftRight_Bottom.Size = New System.Drawing.Size(892, 372)
        Me.spl_LeftRight_Bottom.SplitterDistance = 292
        Me.spl_LeftRight_Bottom.TabIndex = 0
        '
        'btnReadIOState
        '
        Me.btnReadIOState.Location = New System.Drawing.Point(30, 260)
        Me.btnReadIOState.Name = "btnReadIOState"
        Me.btnReadIOState.Size = New System.Drawing.Size(91, 23)
        Me.btnReadIOState.TabIndex = 4
        Me.btnReadIOState.Text = "Send"
        Me.btnReadIOState.UseVisualStyleBackColor = True
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("宋体", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(134, Byte))
        Me.Label7.Location = New System.Drawing.Point(7, 244)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(103, 12)
        Me.Label7.TabIndex = 0
        Me.Label7.Text = "Read I/O State"
        '
        'btnDeleteAllSysLog
        '
        Me.btnDeleteAllSysLog.Location = New System.Drawing.Point(30, 174)
        Me.btnDeleteAllSysLog.Name = "btnDeleteAllSysLog"
        Me.btnDeleteAllSysLog.Size = New System.Drawing.Size(91, 23)
        Me.btnDeleteAllSysLog.TabIndex = 4
        Me.btnDeleteAllSysLog.Text = "Send"
        Me.btnDeleteAllSysLog.UseVisualStyleBackColor = True
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("宋体", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(134, Byte))
        Me.Label6.Location = New System.Drawing.Point(7, 158)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(152, 12)
        Me.Label6.TabIndex = 0
        Me.Label6.Text = "Delete All System Log"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("宋体", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(134, Byte))
        Me.Label1.Location = New System.Drawing.Point(7, 22)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(103, 12)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Trigger Output"
        '
        'btnSendOutput
        '
        Me.btnSendOutput.Location = New System.Drawing.Point(30, 89)
        Me.btnSendOutput.Name = "btnSendOutput"
        Me.btnSendOutput.Size = New System.Drawing.Size(91, 23)
        Me.btnSendOutput.TabIndex = 3
        Me.btnSendOutput.Text = "Send"
        Me.btnSendOutput.UseVisualStyleBackColor = True
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(28, 43)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(59, 12)
        Me.Label3.TabIndex = 0
        Me.Label3.Text = "Relay No."
        '
        'numRelayNo
        '
        Me.numRelayNo.Location = New System.Drawing.Point(30, 62)
        Me.numRelayNo.Maximum = New Decimal(New Integer() {30, 0, 0, 0})
        Me.numRelayNo.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.numRelayNo.Name = "numRelayNo"
        Me.numRelayNo.Size = New System.Drawing.Size(57, 21)
        Me.numRelayNo.TabIndex = 1
        Me.numRelayNo.Value = New Decimal(New Integer() {1, 0, 0, 0})
        '
        'comboState
        '
        Me.comboState.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.comboState.FormattingEnabled = True
        Me.comboState.Items.AddRange(New Object() {"Trigger(Short)", "Normal(Open)"})
        Me.comboState.Location = New System.Drawing.Point(98, 62)
        Me.comboState.Name = "comboState"
        Me.comboState.Size = New System.Drawing.Size(106, 20)
        Me.comboState.TabIndex = 2
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(96, 43)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(35, 12)
        Me.Label4.TabIndex = 0
        Me.Label4.Text = "State"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(216, 43)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(65, 12)
        Me.Label5.TabIndex = 0
        Me.Label5.Text = "Latch Time"
        '
        'numLatchTime
        '
        Me.numLatchTime.Location = New System.Drawing.Point(218, 62)
        Me.numLatchTime.Maximum = New Decimal(New Integer() {255, 0, 0, 0})
        Me.numLatchTime.Name = "numLatchTime"
        Me.numLatchTime.Size = New System.Drawing.Size(63, 21)
        Me.numLatchTime.TabIndex = 1
        Me.numLatchTime.Value = New Decimal(New Integer() {1, 0, 0, 0})
        '
        'picCapturedImage
        '
        Me.picCapturedImage.Dock = System.Windows.Forms.DockStyle.Fill
        Me.picCapturedImage.Location = New System.Drawing.Point(0, 0)
        Me.picCapturedImage.Name = "picCapturedImage"
        Me.picCapturedImage.Size = New System.Drawing.Size(170, 100)
        Me.picCapturedImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picCapturedImage.TabIndex = 3
        Me.picCapturedImage.TabStop = False
        '
        'spl_LeftRight_Top
        '
        Me.spl_LeftRight_Top.Dock = System.Windows.Forms.DockStyle.Fill
        Me.spl_LeftRight_Top.Location = New System.Drawing.Point(0, 0)
        Me.spl_LeftRight_Top.Name = "spl_LeftRight_Top"
        '
        'spl_LeftRight_Top.Panel1
        '
        Me.spl_LeftRight_Top.Panel1.Controls.Add(Me.picCapturedImage)
        Me.spl_LeftRight_Top.Panel1Collapsed = True
        '
        'spl_LeftRight_Top.Panel2
        '
        Me.spl_LeftRight_Top.Panel2.Controls.Add(Me.dgv_Terminal)
        Me.spl_LeftRight_Top.Size = New System.Drawing.Size(892, 133)
        Me.spl_LeftRight_Top.SplitterDistance = 170
        Me.spl_LeftRight_Top.TabIndex = 0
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
        Me.spl_UpDown.Panel1.Controls.Add(Me.spl_LeftRight_Top)
        '
        'spl_UpDown.Panel2
        '
        Me.spl_UpDown.Panel2.Controls.Add(Me.spl_LeftRight_Bottom)
        Me.spl_UpDown.Size = New System.Drawing.Size(892, 509)
        Me.spl_UpDown.SplitterDistance = 133
        Me.spl_UpDown.TabIndex = 1
        '
        'StatusColumn
        '
        Me.StatusColumn.DataPropertyName = "Status"
        Me.StatusColumn.HeaderText = "Status"
        Me.StatusColumn.Name = "StatusColumn"
        Me.StatusColumn.ReadOnly = True
        Me.StatusColumn.Width = 70
        '
        'TerminalID
        '
        Me.TerminalID.DataPropertyName = "TerminalID"
        Me.TerminalID.HeaderText = "TerminalID"
        Me.TerminalID.Name = "TerminalID"
        Me.TerminalID.ReadOnly = True
        '
        'IPColumn
        '
        Me.IPColumn.DataPropertyName = "IPAddress"
        Me.IPColumn.HeaderText = "IP Address"
        Me.IPColumn.Name = "IPColumn"
        Me.IPColumn.ReadOnly = True
        Me.IPColumn.Width = 120
        '
        'MacAddress
        '
        Me.MacAddress.DataPropertyName = "MacAddress"
        Me.MacAddress.HeaderText = "Mac Address"
        Me.MacAddress.Name = "MacAddress"
        Me.MacAddress.ReadOnly = True
        Me.MacAddress.Width = 150
        '
        'ModelNameColumn
        '
        Me.ModelNameColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.ModelNameColumn.DataPropertyName = "ModelName"
        Me.ModelNameColumn.HeaderText = "ModelName"
        Me.ModelNameColumn.Name = "ModelNameColumn"
        Me.ModelNameColumn.ReadOnly = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(892, 509)
        Me.Controls.Add(Me.spl_UpDown)
        Me.Name = "Form1"
        Me.Text = "DIO Demo - VB.net"
        CType(Me.dgv_Terminal, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.TableLayoutPanel1.PerformLayout()
        Me.spl_LeftRight_Bottom.Panel1.ResumeLayout(False)
        Me.spl_LeftRight_Bottom.Panel1.PerformLayout()
        Me.spl_LeftRight_Bottom.Panel2.ResumeLayout(False)
        Me.spl_LeftRight_Bottom.ResumeLayout(False)
        CType(Me.numRelayNo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numLatchTime, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picCapturedImage, System.ComponentModel.ISupportInitialize).EndInit()
        Me.spl_LeftRight_Top.Panel1.ResumeLayout(False)
        Me.spl_LeftRight_Top.Panel2.ResumeLayout(False)
        Me.spl_LeftRight_Top.ResumeLayout(False)
        Me.spl_UpDown.Panel1.ResumeLayout(False)
        Me.spl_UpDown.Panel2.ResumeLayout(False)
        Me.spl_UpDown.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents dgv_Terminal As System.Windows.Forms.DataGridView
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents lsvMessage As System.Windows.Forms.ListView
    Friend WithEvents colTime As System.Windows.Forms.ColumnHeader
    Friend WithEvents colCommand As System.Windows.Forms.ColumnHeader
    Friend WithEvents colDetail As System.Windows.Forms.ColumnHeader
    Friend WithEvents btnClearMessage As System.Windows.Forms.Button
    Friend WithEvents TableLayoutPanel1 As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents spl_LeftRight_Bottom As System.Windows.Forms.SplitContainer
    Friend WithEvents picCapturedImage As System.Windows.Forms.PictureBox
    Friend WithEvents spl_LeftRight_Top As System.Windows.Forms.SplitContainer
    Friend WithEvents spl_UpDown As System.Windows.Forms.SplitContainer
    Friend WithEvents comboState As System.Windows.Forms.ComboBox
    Friend WithEvents numRelayNo As System.Windows.Forms.NumericUpDown
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents btnSendOutput As System.Windows.Forms.Button
    Friend WithEvents numLatchTime As System.Windows.Forms.NumericUpDown
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents btnReadIOState As System.Windows.Forms.Button
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents btnDeleteAllSysLog As System.Windows.Forms.Button
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents StatusColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents TerminalID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents IPColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents MacAddress As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ModelNameColumn As System.Windows.Forms.DataGridViewTextBoxColumn

End Class
