<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ConfigureSystemParameterControl
    Inherits System.Windows.Forms.UserControl

    'UserControl 重写 Dispose，以清理组件列表。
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
        Me.rad_SemacID = New System.Windows.Forms.RadioButton
        Me.rad_SaveConfiguration = New System.Windows.Forms.RadioButton
        Me.pnl_Camera = New System.Windows.Forms.Panel
        Me.Label3 = New System.Windows.Forms.Label
        Me.lblCameraIndex = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.cmb_CameraIndex = New System.Windows.Forms.ComboBox
        Me.Label1 = New System.Windows.Forms.Label
        Me.txt_CameraIPAddress = New System.Windows.Forms.TextBox
        Me.txt_CameraPort = New System.Windows.Forms.TextBox
        Me.cmb_CameraType = New System.Windows.Forms.ComboBox
        Me.Label5 = New System.Windows.Forms.Label
        Me.Label4 = New System.Windows.Forms.Label
        Me.cmb_WGReaderFormat = New System.Windows.Forms.ComboBox
        Me.cmb_ControlMode = New System.Windows.Forms.ComboBox
        Me.cmb_WorkingMode = New System.Windows.Forms.ComboBox
        Me.cmb_AlarmTriggerLevel = New System.Windows.Forms.ComboBox
        Me.cmb_AntiDuress = New System.Windows.Forms.ComboBox
        Me.cmb_AntiPassback = New System.Windows.Forms.ComboBox
        Me.txt_NextSemacIP = New System.Windows.Forms.TextBox
        Me.txt_SoftwareIPAddress = New System.Windows.Forms.TextBox
        Me.txt_WebManagementPort = New System.Windows.Forms.TextBox
        Me.txt_AntiDuressPassword = New System.Windows.Forms.TextBox
        Me.txt_AntiPassBackTime = New System.Windows.Forms.TextBox
        Me.txt_ListenPortNumber = New System.Windows.Forms.TextBox
        Me.txt_SemacDNSServer = New System.Windows.Forms.TextBox
        Me.txt_SemacGateWay = New System.Windows.Forms.TextBox
        Me.txt_SemacSubnetMask = New System.Windows.Forms.TextBox
        Me.txt_SEMACIPAddress = New System.Windows.Forms.TextBox
        Me.txt_SemacID = New System.Windows.Forms.TextBox
        Me.rad_IPCameraIP = New System.Windows.Forms.RadioButton
        Me.rad_WorkingMode = New System.Windows.Forms.RadioButton
        Me.rad_NextSemacIP = New System.Windows.Forms.RadioButton
        Me.rad_WebManagementPort = New System.Windows.Forms.RadioButton
        Me.rad_SemacGateWay = New System.Windows.Forms.RadioButton
        Me.rad_ControlMode = New System.Windows.Forms.RadioButton
        Me.rad_AlarmTriggerLevel = New System.Windows.Forms.RadioButton
        Me.rad_AntiPassback = New System.Windows.Forms.RadioButton
        Me.rad_ListenPortNumber = New System.Windows.Forms.RadioButton
        Me.rad_SemacIPAddress = New System.Windows.Forms.RadioButton
        Me.rad_WGReaderFormat = New System.Windows.Forms.RadioButton
        Me.rad_SoftwareIPAddress = New System.Windows.Forms.RadioButton
        Me.rad_SemacSubnetMask = New System.Windows.Forms.RadioButton
        Me.rad_AntiDuress = New System.Windows.Forms.RadioButton
        Me.rad_SemacDNSServer = New System.Windows.Forms.RadioButton
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.rad_SecurityLevelSetting = New System.Windows.Forms.RadioButton
        Me.rad_FunctionKeyTriggerMode = New System.Windows.Forms.RadioButton
        Me.rad_CardNoDisplayFormat = New System.Windows.Forms.RadioButton
        Me.rad_CardNoDisplay = New System.Windows.Forms.RadioButton
        Me.rad_VerifyMode = New System.Windows.Forms.RadioButton
        Me.rad_DoubleClockInControl = New System.Windows.Forms.RadioButton
        Me.rad_DoubleClockInterval = New System.Windows.Forms.RadioButton
        Me.rad_TitleOnLCD = New System.Windows.Forms.RadioButton
        Me.Label6 = New System.Windows.Forms.Label
        Me.cmb_SecurityLevelSetting = New System.Windows.Forms.ComboBox
        Me.cmb_FunctionKeyTriggerMode = New System.Windows.Forms.ComboBox
        Me.cmb_CardDisplayFormat = New System.Windows.Forms.ComboBox
        Me.cmb_VerifyMode = New System.Windows.Forms.ComboBox
        Me.cmb_CardDisplay = New System.Windows.Forms.ComboBox
        Me.cmb_DoubleClockInControl = New System.Windows.Forms.ComboBox
        Me.txt_DoubleClockInterval = New System.Windows.Forms.TextBox
        Me.txt_TitleOnLCD = New System.Windows.Forms.TextBox
        Me.radSoundForKeyPad = New System.Windows.Forms.RadioButton
        Me.radSoundForVerifyCard = New System.Windows.Forms.RadioButton
        Me.radExternalReader = New System.Windows.Forms.RadioButton
        Me.radLCDSleepTime = New System.Windows.Forms.RadioButton
        Me.radAnnouncementOnLCD = New System.Windows.Forms.RadioButton
        Me.cmbSoundForKeyPad = New System.Windows.Forms.ComboBox
        Me.cmbSoundForVerifyCard = New System.Windows.Forms.ComboBox
        Me.cmbExternalReader = New System.Windows.Forms.ComboBox
        Me.txtLCDSleepTime = New System.Windows.Forms.TextBox
        Me.Label7 = New System.Windows.Forms.Label
        Me.txtAnnouncement1 = New System.Windows.Forms.TextBox
        Me.txtAnnouncement2 = New System.Windows.Forms.TextBox
        Me.Label8 = New System.Windows.Forms.Label
        Me.Label9 = New System.Windows.Forms.Label
        Me.pnl_Camera.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'rad_SemacID
        '
        Me.rad_SemacID.AutoSize = True
        Me.rad_SemacID.Location = New System.Drawing.Point(14, 49)
        Me.rad_SemacID.Name = "rad_SemacID"
        Me.rad_SemacID.Size = New System.Drawing.Size(71, 16)
        Me.rad_SemacID.TabIndex = 1
        Me.rad_SemacID.TabStop = True
        Me.rad_SemacID.Text = "SEMAC ID"
        Me.rad_SemacID.UseVisualStyleBackColor = True
        '
        'rad_SaveConfiguration
        '
        Me.rad_SaveConfiguration.AutoSize = True
        Me.rad_SaveConfiguration.Location = New System.Drawing.Point(14, 27)
        Me.rad_SaveConfiguration.Name = "rad_SaveConfiguration"
        Me.rad_SaveConfiguration.Size = New System.Drawing.Size(131, 16)
        Me.rad_SaveConfiguration.TabIndex = 8
        Me.rad_SaveConfiguration.TabStop = True
        Me.rad_SaveConfiguration.Text = "Save Configuration"
        Me.rad_SaveConfiguration.UseVisualStyleBackColor = True
        '
        'pnl_Camera
        '
        Me.pnl_Camera.Controls.Add(Me.Label3)
        Me.pnl_Camera.Controls.Add(Me.lblCameraIndex)
        Me.pnl_Camera.Controls.Add(Me.Label2)
        Me.pnl_Camera.Controls.Add(Me.cmb_CameraIndex)
        Me.pnl_Camera.Controls.Add(Me.Label1)
        Me.pnl_Camera.Controls.Add(Me.txt_CameraIPAddress)
        Me.pnl_Camera.Controls.Add(Me.txt_CameraPort)
        Me.pnl_Camera.Controls.Add(Me.cmb_CameraType)
        Me.pnl_Camera.Location = New System.Drawing.Point(17, 391)
        Me.pnl_Camera.Name = "pnl_Camera"
        Me.pnl_Camera.Size = New System.Drawing.Size(338, 43)
        Me.pnl_Camera.TabIndex = 5
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(222, 4)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(71, 12)
        Me.Label3.TabIndex = 8
        Me.Label3.Text = "Camera Type"
        '
        'lblCameraIndex
        '
        Me.lblCameraIndex.AutoSize = True
        Me.lblCameraIndex.Location = New System.Drawing.Point(14, 4)
        Me.lblCameraIndex.Name = "lblCameraIndex"
        Me.lblCameraIndex.Size = New System.Drawing.Size(35, 12)
        Me.lblCameraIndex.TabIndex = 5
        Me.lblCameraIndex.Text = "Index"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(173, 4)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(29, 12)
        Me.Label2.TabIndex = 8
        Me.Label2.Text = "Port"
        '
        'cmb_CameraIndex
        '
        Me.cmb_CameraIndex.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmb_CameraIndex.FormattingEnabled = True
        Me.cmb_CameraIndex.Location = New System.Drawing.Point(16, 19)
        Me.cmb_CameraIndex.Name = "cmb_CameraIndex"
        Me.cmb_CameraIndex.Size = New System.Drawing.Size(45, 20)
        Me.cmb_CameraIndex.TabIndex = 4
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(69, 4)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(65, 12)
        Me.Label1.TabIndex = 8
        Me.Label1.Text = "IP Address"
        '
        'txt_CameraIPAddress
        '
        Me.txt_CameraIPAddress.Location = New System.Drawing.Point(67, 19)
        Me.txt_CameraIPAddress.Multiline = True
        Me.txt_CameraIPAddress.Name = "txt_CameraIPAddress"
        Me.txt_CameraIPAddress.Size = New System.Drawing.Size(100, 18)
        Me.txt_CameraIPAddress.TabIndex = 6
        '
        'txt_CameraPort
        '
        Me.txt_CameraPort.Location = New System.Drawing.Point(173, 19)
        Me.txt_CameraPort.Multiline = True
        Me.txt_CameraPort.Name = "txt_CameraPort"
        Me.txt_CameraPort.Size = New System.Drawing.Size(43, 18)
        Me.txt_CameraPort.TabIndex = 6
        Me.txt_CameraPort.Text = "80"
        '
        'cmb_CameraType
        '
        Me.cmb_CameraType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmb_CameraType.FormattingEnabled = True
        Me.cmb_CameraType.Location = New System.Drawing.Point(222, 19)
        Me.cmb_CameraType.Name = "cmb_CameraType"
        Me.cmb_CameraType.Size = New System.Drawing.Size(116, 20)
        Me.cmb_CameraType.TabIndex = 7
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(275, 249)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(53, 12)
        Me.Label5.TabIndex = 8
        Me.Label5.Text = "Password"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(276, 227)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(29, 12)
        Me.Label4.TabIndex = 8
        Me.Label4.Text = "Time"
        '
        'cmb_WGReaderFormat
        '
        Me.cmb_WGReaderFormat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmb_WGReaderFormat.FormattingEnabled = True
        Me.cmb_WGReaderFormat.Location = New System.Drawing.Point(142, 67)
        Me.cmb_WGReaderFormat.Name = "cmb_WGReaderFormat"
        Me.cmb_WGReaderFormat.Size = New System.Drawing.Size(100, 20)
        Me.cmb_WGReaderFormat.TabIndex = 7
        '
        'cmb_ControlMode
        '
        Me.cmb_ControlMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmb_ControlMode.FormattingEnabled = True
        Me.cmb_ControlMode.Location = New System.Drawing.Point(178, 177)
        Me.cmb_ControlMode.Name = "cmb_ControlMode"
        Me.cmb_ControlMode.Size = New System.Drawing.Size(100, 20)
        Me.cmb_ControlMode.TabIndex = 7
        '
        'cmb_WorkingMode
        '
        Me.cmb_WorkingMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmb_WorkingMode.FormattingEnabled = True
        Me.cmb_WorkingMode.Location = New System.Drawing.Point(189, 356)
        Me.cmb_WorkingMode.Name = "cmb_WorkingMode"
        Me.cmb_WorkingMode.Size = New System.Drawing.Size(97, 20)
        Me.cmb_WorkingMode.TabIndex = 7
        '
        'cmb_AlarmTriggerLevel
        '
        Me.cmb_AlarmTriggerLevel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmb_AlarmTriggerLevel.FormattingEnabled = True
        Me.cmb_AlarmTriggerLevel.Location = New System.Drawing.Point(148, 290)
        Me.cmb_AlarmTriggerLevel.Name = "cmb_AlarmTriggerLevel"
        Me.cmb_AlarmTriggerLevel.Size = New System.Drawing.Size(57, 20)
        Me.cmb_AlarmTriggerLevel.TabIndex = 7
        '
        'cmb_AntiDuress
        '
        Me.cmb_AntiDuress.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmb_AntiDuress.FormattingEnabled = True
        Me.cmb_AntiDuress.Location = New System.Drawing.Point(142, 244)
        Me.cmb_AntiDuress.Name = "cmb_AntiDuress"
        Me.cmb_AntiDuress.Size = New System.Drawing.Size(77, 20)
        Me.cmb_AntiDuress.TabIndex = 7
        '
        'cmb_AntiPassback
        '
        Me.cmb_AntiPassback.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmb_AntiPassback.FormattingEnabled = True
        Me.cmb_AntiPassback.Location = New System.Drawing.Point(142, 222)
        Me.cmb_AntiPassback.Name = "cmb_AntiPassback"
        Me.cmb_AntiPassback.Size = New System.Drawing.Size(77, 20)
        Me.cmb_AntiPassback.TabIndex = 7
        '
        'txt_NextSemacIP
        '
        Me.txt_NextSemacIP.Location = New System.Drawing.Point(148, 334)
        Me.txt_NextSemacIP.Multiline = True
        Me.txt_NextSemacIP.Name = "txt_NextSemacIP"
        Me.txt_NextSemacIP.Size = New System.Drawing.Size(100, 18)
        Me.txt_NextSemacIP.TabIndex = 6
        '
        'txt_SoftwareIPAddress
        '
        Me.txt_SoftwareIPAddress.Location = New System.Drawing.Point(148, 313)
        Me.txt_SoftwareIPAddress.Multiline = True
        Me.txt_SoftwareIPAddress.Name = "txt_SoftwareIPAddress"
        Me.txt_SoftwareIPAddress.Size = New System.Drawing.Size(100, 18)
        Me.txt_SoftwareIPAddress.TabIndex = 6
        '
        'txt_WebManagementPort
        '
        Me.txt_WebManagementPort.Location = New System.Drawing.Point(148, 267)
        Me.txt_WebManagementPort.Multiline = True
        Me.txt_WebManagementPort.Name = "txt_WebManagementPort"
        Me.txt_WebManagementPort.Size = New System.Drawing.Size(100, 18)
        Me.txt_WebManagementPort.TabIndex = 6
        '
        'txt_AntiDuressPassword
        '
        Me.txt_AntiDuressPassword.Location = New System.Drawing.Point(233, 244)
        Me.txt_AntiDuressPassword.MaxLength = 3
        Me.txt_AntiDuressPassword.Multiline = True
        Me.txt_AntiDuressPassword.Name = "txt_AntiDuressPassword"
        Me.txt_AntiDuressPassword.Size = New System.Drawing.Size(42, 18)
        Me.txt_AntiDuressPassword.TabIndex = 6
        '
        'txt_AntiPassBackTime
        '
        Me.txt_AntiPassBackTime.Location = New System.Drawing.Point(233, 224)
        Me.txt_AntiPassBackTime.Multiline = True
        Me.txt_AntiPassBackTime.Name = "txt_AntiPassBackTime"
        Me.txt_AntiPassBackTime.Size = New System.Drawing.Size(42, 18)
        Me.txt_AntiPassBackTime.TabIndex = 6
        '
        'txt_ListenPortNumber
        '
        Me.txt_ListenPortNumber.Location = New System.Drawing.Point(142, 201)
        Me.txt_ListenPortNumber.Multiline = True
        Me.txt_ListenPortNumber.Name = "txt_ListenPortNumber"
        Me.txt_ListenPortNumber.Size = New System.Drawing.Size(100, 18)
        Me.txt_ListenPortNumber.TabIndex = 6
        '
        'txt_SemacDNSServer
        '
        Me.txt_SemacDNSServer.Location = New System.Drawing.Point(142, 157)
        Me.txt_SemacDNSServer.Multiline = True
        Me.txt_SemacDNSServer.Name = "txt_SemacDNSServer"
        Me.txt_SemacDNSServer.Size = New System.Drawing.Size(100, 18)
        Me.txt_SemacDNSServer.TabIndex = 6
        '
        'txt_SemacGateWay
        '
        Me.txt_SemacGateWay.Location = New System.Drawing.Point(142, 136)
        Me.txt_SemacGateWay.Multiline = True
        Me.txt_SemacGateWay.Name = "txt_SemacGateWay"
        Me.txt_SemacGateWay.Size = New System.Drawing.Size(100, 18)
        Me.txt_SemacGateWay.TabIndex = 6
        '
        'txt_SemacSubnetMask
        '
        Me.txt_SemacSubnetMask.Location = New System.Drawing.Point(142, 114)
        Me.txt_SemacSubnetMask.Multiline = True
        Me.txt_SemacSubnetMask.Name = "txt_SemacSubnetMask"
        Me.txt_SemacSubnetMask.Size = New System.Drawing.Size(100, 18)
        Me.txt_SemacSubnetMask.TabIndex = 6
        '
        'txt_SEMACIPAddress
        '
        Me.txt_SEMACIPAddress.Location = New System.Drawing.Point(142, 91)
        Me.txt_SEMACIPAddress.Multiline = True
        Me.txt_SEMACIPAddress.Name = "txt_SEMACIPAddress"
        Me.txt_SEMACIPAddress.Size = New System.Drawing.Size(100, 18)
        Me.txt_SEMACIPAddress.TabIndex = 6
        '
        'txt_SemacID
        '
        Me.txt_SemacID.Location = New System.Drawing.Point(142, 45)
        Me.txt_SemacID.Multiline = True
        Me.txt_SemacID.Name = "txt_SemacID"
        Me.txt_SemacID.Size = New System.Drawing.Size(100, 18)
        Me.txt_SemacID.TabIndex = 6
        '
        'rad_IPCameraIP
        '
        Me.rad_IPCameraIP.AutoSize = True
        Me.rad_IPCameraIP.Location = New System.Drawing.Point(14, 376)
        Me.rad_IPCameraIP.Name = "rad_IPCameraIP"
        Me.rad_IPCameraIP.Size = New System.Drawing.Size(95, 16)
        Me.rad_IPCameraIP.TabIndex = 3
        Me.rad_IPCameraIP.TabStop = True
        Me.rad_IPCameraIP.Text = "IP Camera IP"
        Me.rad_IPCameraIP.UseVisualStyleBackColor = True
        '
        'rad_WorkingMode
        '
        Me.rad_WorkingMode.AutoSize = True
        Me.rad_WorkingMode.Location = New System.Drawing.Point(14, 357)
        Me.rad_WorkingMode.Name = "rad_WorkingMode"
        Me.rad_WorkingMode.Size = New System.Drawing.Size(179, 16)
        Me.rad_WorkingMode.TabIndex = 3
        Me.rad_WorkingMode.TabStop = True
        Me.rad_WorkingMode.Text = "Working Mode(WebPass Only)"
        Me.rad_WorkingMode.UseVisualStyleBackColor = True
        '
        'rad_NextSemacIP
        '
        Me.rad_NextSemacIP.AutoSize = True
        Me.rad_NextSemacIP.Location = New System.Drawing.Point(14, 335)
        Me.rad_NextSemacIP.Name = "rad_NextSemacIP"
        Me.rad_NextSemacIP.Size = New System.Drawing.Size(101, 16)
        Me.rad_NextSemacIP.TabIndex = 3
        Me.rad_NextSemacIP.TabStop = True
        Me.rad_NextSemacIP.Text = "Next SEMAC IP"
        Me.rad_NextSemacIP.UseVisualStyleBackColor = True
        '
        'rad_WebManagementPort
        '
        Me.rad_WebManagementPort.AutoSize = True
        Me.rad_WebManagementPort.Location = New System.Drawing.Point(14, 269)
        Me.rad_WebManagementPort.Name = "rad_WebManagementPort"
        Me.rad_WebManagementPort.Size = New System.Drawing.Size(137, 16)
        Me.rad_WebManagementPort.TabIndex = 3
        Me.rad_WebManagementPort.TabStop = True
        Me.rad_WebManagementPort.Text = "Web Management Port"
        Me.rad_WebManagementPort.UseVisualStyleBackColor = True
        '
        'rad_SemacGateWay
        '
        Me.rad_SemacGateWay.AutoSize = True
        Me.rad_SemacGateWay.Location = New System.Drawing.Point(14, 137)
        Me.rad_SemacGateWay.Name = "rad_SemacGateWay"
        Me.rad_SemacGateWay.Size = New System.Drawing.Size(101, 16)
        Me.rad_SemacGateWay.TabIndex = 1
        Me.rad_SemacGateWay.TabStop = True
        Me.rad_SemacGateWay.Text = "SEMAC GateWay"
        Me.rad_SemacGateWay.UseVisualStyleBackColor = True
        '
        'rad_ControlMode
        '
        Me.rad_ControlMode.AutoSize = True
        Me.rad_ControlMode.Location = New System.Drawing.Point(14, 181)
        Me.rad_ControlMode.Name = "rad_ControlMode"
        Me.rad_ControlMode.Size = New System.Drawing.Size(167, 16)
        Me.rad_ControlMode.TabIndex = 3
        Me.rad_ControlMode.TabStop = True
        Me.rad_ControlMode.Text = "Control Mode(SEMAC Only)"
        Me.rad_ControlMode.UseVisualStyleBackColor = True
        '
        'rad_AlarmTriggerLevel
        '
        Me.rad_AlarmTriggerLevel.AutoSize = True
        Me.rad_AlarmTriggerLevel.Location = New System.Drawing.Point(14, 291)
        Me.rad_AlarmTriggerLevel.Name = "rad_AlarmTriggerLevel"
        Me.rad_AlarmTriggerLevel.Size = New System.Drawing.Size(137, 16)
        Me.rad_AlarmTriggerLevel.TabIndex = 1
        Me.rad_AlarmTriggerLevel.TabStop = True
        Me.rad_AlarmTriggerLevel.Text = "Alarm Trigger Level"
        Me.rad_AlarmTriggerLevel.UseVisualStyleBackColor = True
        '
        'rad_AntiPassback
        '
        Me.rad_AntiPassback.AutoSize = True
        Me.rad_AntiPassback.Location = New System.Drawing.Point(14, 225)
        Me.rad_AntiPassback.Name = "rad_AntiPassback"
        Me.rad_AntiPassback.Size = New System.Drawing.Size(107, 16)
        Me.rad_AntiPassback.TabIndex = 1
        Me.rad_AntiPassback.TabStop = True
        Me.rad_AntiPassback.Text = "Anti Pass Back"
        Me.rad_AntiPassback.UseVisualStyleBackColor = True
        '
        'rad_ListenPortNumber
        '
        Me.rad_ListenPortNumber.AutoSize = True
        Me.rad_ListenPortNumber.Location = New System.Drawing.Point(14, 203)
        Me.rad_ListenPortNumber.Name = "rad_ListenPortNumber"
        Me.rad_ListenPortNumber.Size = New System.Drawing.Size(131, 16)
        Me.rad_ListenPortNumber.TabIndex = 0
        Me.rad_ListenPortNumber.TabStop = True
        Me.rad_ListenPortNumber.Text = "Listen Port Number"
        Me.rad_ListenPortNumber.UseVisualStyleBackColor = True
        '
        'rad_SemacIPAddress
        '
        Me.rad_SemacIPAddress.AutoSize = True
        Me.rad_SemacIPAddress.Location = New System.Drawing.Point(14, 93)
        Me.rad_SemacIPAddress.Name = "rad_SemacIPAddress"
        Me.rad_SemacIPAddress.Size = New System.Drawing.Size(119, 16)
        Me.rad_SemacIPAddress.TabIndex = 3
        Me.rad_SemacIPAddress.TabStop = True
        Me.rad_SemacIPAddress.Text = "SEMAC IP Address"
        Me.rad_SemacIPAddress.UseVisualStyleBackColor = True
        '
        'rad_WGReaderFormat
        '
        Me.rad_WGReaderFormat.AutoSize = True
        Me.rad_WGReaderFormat.Location = New System.Drawing.Point(14, 71)
        Me.rad_WGReaderFormat.Name = "rad_WGReaderFormat"
        Me.rad_WGReaderFormat.Size = New System.Drawing.Size(119, 16)
        Me.rad_WGReaderFormat.TabIndex = 2
        Me.rad_WGReaderFormat.TabStop = True
        Me.rad_WGReaderFormat.Text = "WG Reader Format"
        Me.rad_WGReaderFormat.UseVisualStyleBackColor = True
        '
        'rad_SoftwareIPAddress
        '
        Me.rad_SoftwareIPAddress.AutoSize = True
        Me.rad_SoftwareIPAddress.Location = New System.Drawing.Point(14, 313)
        Me.rad_SoftwareIPAddress.Name = "rad_SoftwareIPAddress"
        Me.rad_SoftwareIPAddress.Size = New System.Drawing.Size(137, 16)
        Me.rad_SoftwareIPAddress.TabIndex = 2
        Me.rad_SoftwareIPAddress.TabStop = True
        Me.rad_SoftwareIPAddress.Text = "Software IP Address"
        Me.rad_SoftwareIPAddress.UseVisualStyleBackColor = True
        '
        'rad_SemacSubnetMask
        '
        Me.rad_SemacSubnetMask.AutoSize = True
        Me.rad_SemacSubnetMask.Location = New System.Drawing.Point(14, 115)
        Me.rad_SemacSubnetMask.Name = "rad_SemacSubnetMask"
        Me.rad_SemacSubnetMask.Size = New System.Drawing.Size(125, 16)
        Me.rad_SemacSubnetMask.TabIndex = 0
        Me.rad_SemacSubnetMask.TabStop = True
        Me.rad_SemacSubnetMask.Text = "SEMAC Subnet Mask"
        Me.rad_SemacSubnetMask.UseVisualStyleBackColor = True
        '
        'rad_AntiDuress
        '
        Me.rad_AntiDuress.AutoSize = True
        Me.rad_AntiDuress.Location = New System.Drawing.Point(14, 247)
        Me.rad_AntiDuress.Name = "rad_AntiDuress"
        Me.rad_AntiDuress.Size = New System.Drawing.Size(89, 16)
        Me.rad_AntiDuress.TabIndex = 2
        Me.rad_AntiDuress.TabStop = True
        Me.rad_AntiDuress.Text = "Anti Duress"
        Me.rad_AntiDuress.UseVisualStyleBackColor = True
        '
        'rad_SemacDNSServer
        '
        Me.rad_SemacDNSServer.AutoSize = True
        Me.rad_SemacDNSServer.Location = New System.Drawing.Point(14, 159)
        Me.rad_SemacDNSServer.Name = "rad_SemacDNSServer"
        Me.rad_SemacDNSServer.Size = New System.Drawing.Size(119, 16)
        Me.rad_SemacDNSServer.TabIndex = 2
        Me.rad_SemacDNSServer.TabStop = True
        Me.rad_SemacDNSServer.Text = "SEMAC DNS Server"
        Me.rad_SemacDNSServer.UseVisualStyleBackColor = True
        '
        'Panel1
        '
        Me.Panel1.AutoScroll = True
        Me.Panel1.Controls.Add(Me.rad_SecurityLevelSetting)
        Me.Panel1.Controls.Add(Me.rad_FunctionKeyTriggerMode)
        Me.Panel1.Controls.Add(Me.rad_CardNoDisplayFormat)
        Me.Panel1.Controls.Add(Me.rad_CardNoDisplay)
        Me.Panel1.Controls.Add(Me.radAnnouncementOnLCD)
        Me.Panel1.Controls.Add(Me.radLCDSleepTime)
        Me.Panel1.Controls.Add(Me.radExternalReader)
        Me.Panel1.Controls.Add(Me.radSoundForVerifyCard)
        Me.Panel1.Controls.Add(Me.radSoundForKeyPad)
        Me.Panel1.Controls.Add(Me.rad_VerifyMode)
        Me.Panel1.Controls.Add(Me.rad_DoubleClockInControl)
        Me.Panel1.Controls.Add(Me.rad_DoubleClockInterval)
        Me.Panel1.Controls.Add(Me.rad_TitleOnLCD)
        Me.Panel1.Controls.Add(Me.Label6)
        Me.Panel1.Controls.Add(Me.rad_SaveConfiguration)
        Me.Panel1.Controls.Add(Me.pnl_Camera)
        Me.Panel1.Controls.Add(Me.rad_SemacDNSServer)
        Me.Panel1.Controls.Add(Me.Label5)
        Me.Panel1.Controls.Add(Me.rad_AntiDuress)
        Me.Panel1.Controls.Add(Me.Label9)
        Me.Panel1.Controls.Add(Me.Label8)
        Me.Panel1.Controls.Add(Me.Label7)
        Me.Panel1.Controls.Add(Me.Label4)
        Me.Panel1.Controls.Add(Me.rad_SemacSubnetMask)
        Me.Panel1.Controls.Add(Me.cmb_SecurityLevelSetting)
        Me.Panel1.Controls.Add(Me.cmb_FunctionKeyTriggerMode)
        Me.Panel1.Controls.Add(Me.cmb_CardDisplayFormat)
        Me.Panel1.Controls.Add(Me.cmbExternalReader)
        Me.Panel1.Controls.Add(Me.cmbSoundForVerifyCard)
        Me.Panel1.Controls.Add(Me.cmbSoundForKeyPad)
        Me.Panel1.Controls.Add(Me.cmb_VerifyMode)
        Me.Panel1.Controls.Add(Me.cmb_CardDisplay)
        Me.Panel1.Controls.Add(Me.cmb_DoubleClockInControl)
        Me.Panel1.Controls.Add(Me.cmb_WGReaderFormat)
        Me.Panel1.Controls.Add(Me.rad_SoftwareIPAddress)
        Me.Panel1.Controls.Add(Me.cmb_ControlMode)
        Me.Panel1.Controls.Add(Me.rad_WGReaderFormat)
        Me.Panel1.Controls.Add(Me.cmb_WorkingMode)
        Me.Panel1.Controls.Add(Me.rad_SemacIPAddress)
        Me.Panel1.Controls.Add(Me.cmb_AlarmTriggerLevel)
        Me.Panel1.Controls.Add(Me.rad_ListenPortNumber)
        Me.Panel1.Controls.Add(Me.cmb_AntiDuress)
        Me.Panel1.Controls.Add(Me.rad_AntiPassback)
        Me.Panel1.Controls.Add(Me.cmb_AntiPassback)
        Me.Panel1.Controls.Add(Me.rad_AlarmTriggerLevel)
        Me.Panel1.Controls.Add(Me.txt_NextSemacIP)
        Me.Panel1.Controls.Add(Me.rad_ControlMode)
        Me.Panel1.Controls.Add(Me.txtAnnouncement2)
        Me.Panel1.Controls.Add(Me.txtAnnouncement1)
        Me.Panel1.Controls.Add(Me.txtLCDSleepTime)
        Me.Panel1.Controls.Add(Me.txt_SoftwareIPAddress)
        Me.Panel1.Controls.Add(Me.rad_SemacGateWay)
        Me.Panel1.Controls.Add(Me.txt_WebManagementPort)
        Me.Panel1.Controls.Add(Me.rad_WebManagementPort)
        Me.Panel1.Controls.Add(Me.txt_AntiDuressPassword)
        Me.Panel1.Controls.Add(Me.rad_NextSemacIP)
        Me.Panel1.Controls.Add(Me.txt_AntiPassBackTime)
        Me.Panel1.Controls.Add(Me.rad_WorkingMode)
        Me.Panel1.Controls.Add(Me.txt_ListenPortNumber)
        Me.Panel1.Controls.Add(Me.rad_IPCameraIP)
        Me.Panel1.Controls.Add(Me.txt_SemacDNSServer)
        Me.Panel1.Controls.Add(Me.rad_SemacID)
        Me.Panel1.Controls.Add(Me.txt_SemacGateWay)
        Me.Panel1.Controls.Add(Me.txt_DoubleClockInterval)
        Me.Panel1.Controls.Add(Me.txt_TitleOnLCD)
        Me.Panel1.Controls.Add(Me.txt_SemacID)
        Me.Panel1.Controls.Add(Me.txt_SemacSubnetMask)
        Me.Panel1.Controls.Add(Me.txt_SEMACIPAddress)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(372, 859)
        Me.Panel1.TabIndex = 5
        '
        'rad_SecurityLevelSetting
        '
        Me.rad_SecurityLevelSetting.AutoSize = True
        Me.rad_SecurityLevelSetting.Location = New System.Drawing.Point(14, 572)
        Me.rad_SecurityLevelSetting.Name = "rad_SecurityLevelSetting"
        Me.rad_SecurityLevelSetting.Size = New System.Drawing.Size(155, 16)
        Me.rad_SecurityLevelSetting.TabIndex = 14
        Me.rad_SecurityLevelSetting.TabStop = True
        Me.rad_SecurityLevelSetting.Text = "Security Level Setting"
        Me.rad_SecurityLevelSetting.UseVisualStyleBackColor = True
        '
        'rad_FunctionKeyTriggerMode
        '
        Me.rad_FunctionKeyTriggerMode.AutoSize = True
        Me.rad_FunctionKeyTriggerMode.Location = New System.Drawing.Point(14, 550)
        Me.rad_FunctionKeyTriggerMode.Name = "rad_FunctionKeyTriggerMode"
        Me.rad_FunctionKeyTriggerMode.Size = New System.Drawing.Size(167, 16)
        Me.rad_FunctionKeyTriggerMode.TabIndex = 15
        Me.rad_FunctionKeyTriggerMode.TabStop = True
        Me.rad_FunctionKeyTriggerMode.Text = "FunctionKey Trigger Mode"
        Me.rad_FunctionKeyTriggerMode.UseVisualStyleBackColor = True
        '
        'rad_CardNoDisplayFormat
        '
        Me.rad_CardNoDisplayFormat.AutoSize = True
        Me.rad_CardNoDisplayFormat.Location = New System.Drawing.Point(14, 528)
        Me.rad_CardNoDisplayFormat.Name = "rad_CardNoDisplayFormat"
        Me.rad_CardNoDisplayFormat.Size = New System.Drawing.Size(149, 16)
        Me.rad_CardNoDisplayFormat.TabIndex = 16
        Me.rad_CardNoDisplayFormat.TabStop = True
        Me.rad_CardNoDisplayFormat.Text = "CardNo Display Format"
        Me.rad_CardNoDisplayFormat.UseVisualStyleBackColor = True
        '
        'rad_CardNoDisplay
        '
        Me.rad_CardNoDisplay.AutoSize = True
        Me.rad_CardNoDisplay.Location = New System.Drawing.Point(14, 506)
        Me.rad_CardNoDisplay.Name = "rad_CardNoDisplay"
        Me.rad_CardNoDisplay.Size = New System.Drawing.Size(107, 16)
        Me.rad_CardNoDisplay.TabIndex = 13
        Me.rad_CardNoDisplay.TabStop = True
        Me.rad_CardNoDisplay.Text = "CardNo Dipslay"
        Me.rad_CardNoDisplay.UseVisualStyleBackColor = True
        '
        'rad_VerifyMode
        '
        Me.rad_VerifyMode.AutoSize = True
        Me.rad_VerifyMode.Location = New System.Drawing.Point(14, 598)
        Me.rad_VerifyMode.Name = "rad_VerifyMode"
        Me.rad_VerifyMode.Size = New System.Drawing.Size(89, 16)
        Me.rad_VerifyMode.TabIndex = 10
        Me.rad_VerifyMode.TabStop = True
        Me.rad_VerifyMode.Text = "Verify Mode"
        Me.rad_VerifyMode.UseVisualStyleBackColor = True
        '
        'rad_DoubleClockInControl
        '
        Me.rad_DoubleClockInControl.AutoSize = True
        Me.rad_DoubleClockInControl.Location = New System.Drawing.Point(14, 462)
        Me.rad_DoubleClockInControl.Name = "rad_DoubleClockInControl"
        Me.rad_DoubleClockInControl.Size = New System.Drawing.Size(161, 16)
        Me.rad_DoubleClockInControl.TabIndex = 10
        Me.rad_DoubleClockInControl.TabStop = True
        Me.rad_DoubleClockInControl.Text = "Double Clock In Control"
        Me.rad_DoubleClockInControl.UseVisualStyleBackColor = True
        '
        'rad_DoubleClockInterval
        '
        Me.rad_DoubleClockInterval.AutoSize = True
        Me.rad_DoubleClockInterval.Location = New System.Drawing.Point(14, 484)
        Me.rad_DoubleClockInterval.Name = "rad_DoubleClockInterval"
        Me.rad_DoubleClockInterval.Size = New System.Drawing.Size(149, 16)
        Me.rad_DoubleClockInterval.TabIndex = 11
        Me.rad_DoubleClockInterval.TabStop = True
        Me.rad_DoubleClockInterval.Text = "Double Clock Interval"
        Me.rad_DoubleClockInterval.UseVisualStyleBackColor = True
        '
        'rad_TitleOnLCD
        '
        Me.rad_TitleOnLCD.AutoSize = True
        Me.rad_TitleOnLCD.Location = New System.Drawing.Point(14, 440)
        Me.rad_TitleOnLCD.Name = "rad_TitleOnLCD"
        Me.rad_TitleOnLCD.Size = New System.Drawing.Size(95, 16)
        Me.rad_TitleOnLCD.TabIndex = 12
        Me.rad_TitleOnLCD.TabStop = True
        Me.rad_TitleOnLCD.Text = "Title On LCD"
        Me.rad_TitleOnLCD.UseVisualStyleBackColor = True
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(12, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(89, 12)
        Me.Label6.TabIndex = 9
        Me.Label6.Text = "Parameter Type"
        '
        'cmb_SecurityLevelSetting
        '
        Me.cmb_SecurityLevelSetting.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmb_SecurityLevelSetting.FormattingEnabled = True
        Me.cmb_SecurityLevelSetting.Location = New System.Drawing.Point(186, 570)
        Me.cmb_SecurityLevelSetting.Name = "cmb_SecurityLevelSetting"
        Me.cmb_SecurityLevelSetting.Size = New System.Drawing.Size(100, 20)
        Me.cmb_SecurityLevelSetting.TabIndex = 7
        '
        'cmb_FunctionKeyTriggerMode
        '
        Me.cmb_FunctionKeyTriggerMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmb_FunctionKeyTriggerMode.FormattingEnabled = True
        Me.cmb_FunctionKeyTriggerMode.Location = New System.Drawing.Point(186, 547)
        Me.cmb_FunctionKeyTriggerMode.Name = "cmb_FunctionKeyTriggerMode"
        Me.cmb_FunctionKeyTriggerMode.Size = New System.Drawing.Size(100, 20)
        Me.cmb_FunctionKeyTriggerMode.TabIndex = 7
        '
        'cmb_CardDisplayFormat
        '
        Me.cmb_CardDisplayFormat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmb_CardDisplayFormat.FormattingEnabled = True
        Me.cmb_CardDisplayFormat.Location = New System.Drawing.Point(187, 524)
        Me.cmb_CardDisplayFormat.Name = "cmb_CardDisplayFormat"
        Me.cmb_CardDisplayFormat.Size = New System.Drawing.Size(100, 20)
        Me.cmb_CardDisplayFormat.TabIndex = 7
        '
        'cmb_VerifyMode
        '
        Me.cmb_VerifyMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmb_VerifyMode.FormattingEnabled = True
        Me.cmb_VerifyMode.Location = New System.Drawing.Point(186, 596)
        Me.cmb_VerifyMode.Name = "cmb_VerifyMode"
        Me.cmb_VerifyMode.Size = New System.Drawing.Size(100, 20)
        Me.cmb_VerifyMode.TabIndex = 7
        '
        'cmb_CardDisplay
        '
        Me.cmb_CardDisplay.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmb_CardDisplay.FormattingEnabled = True
        Me.cmb_CardDisplay.Location = New System.Drawing.Point(186, 502)
        Me.cmb_CardDisplay.Name = "cmb_CardDisplay"
        Me.cmb_CardDisplay.Size = New System.Drawing.Size(100, 20)
        Me.cmb_CardDisplay.TabIndex = 7
        '
        'cmb_DoubleClockInControl
        '
        Me.cmb_DoubleClockInControl.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmb_DoubleClockInControl.FormattingEnabled = True
        Me.cmb_DoubleClockInControl.Location = New System.Drawing.Point(186, 457)
        Me.cmb_DoubleClockInControl.Name = "cmb_DoubleClockInControl"
        Me.cmb_DoubleClockInControl.Size = New System.Drawing.Size(100, 20)
        Me.cmb_DoubleClockInControl.TabIndex = 7
        '
        'txt_DoubleClockInterval
        '
        Me.txt_DoubleClockInterval.Location = New System.Drawing.Point(186, 480)
        Me.txt_DoubleClockInterval.Multiline = True
        Me.txt_DoubleClockInterval.Name = "txt_DoubleClockInterval"
        Me.txt_DoubleClockInterval.Size = New System.Drawing.Size(100, 18)
        Me.txt_DoubleClockInterval.TabIndex = 6
        '
        'txt_TitleOnLCD
        '
        Me.txt_TitleOnLCD.Location = New System.Drawing.Point(142, 436)
        Me.txt_TitleOnLCD.MaxLength = 15
        Me.txt_TitleOnLCD.Multiline = True
        Me.txt_TitleOnLCD.Name = "txt_TitleOnLCD"
        Me.txt_TitleOnLCD.Size = New System.Drawing.Size(100, 18)
        Me.txt_TitleOnLCD.TabIndex = 6
        '
        'radSoundForKeyPad
        '
        Me.radSoundForKeyPad.AutoSize = True
        Me.radSoundForKeyPad.Location = New System.Drawing.Point(14, 624)
        Me.radSoundForKeyPad.Name = "radSoundForKeyPad"
        Me.radSoundForKeyPad.Size = New System.Drawing.Size(119, 16)
        Me.radSoundForKeyPad.TabIndex = 10
        Me.radSoundForKeyPad.TabStop = True
        Me.radSoundForKeyPad.Text = "Sound for KeyPad"
        Me.radSoundForKeyPad.UseVisualStyleBackColor = True
        '
        'radSoundForVerifyCard
        '
        Me.radSoundForVerifyCard.AutoSize = True
        Me.radSoundForVerifyCard.Location = New System.Drawing.Point(14, 649)
        Me.radSoundForVerifyCard.Name = "radSoundForVerifyCard"
        Me.radSoundForVerifyCard.Size = New System.Drawing.Size(143, 16)
        Me.radSoundForVerifyCard.TabIndex = 10
        Me.radSoundForVerifyCard.TabStop = True
        Me.radSoundForVerifyCard.Text = "Sound for VerifyCard"
        Me.radSoundForVerifyCard.UseVisualStyleBackColor = True
        '
        'radExternalReader
        '
        Me.radExternalReader.AutoSize = True
        Me.radExternalReader.Location = New System.Drawing.Point(14, 675)
        Me.radExternalReader.Name = "radExternalReader"
        Me.radExternalReader.Size = New System.Drawing.Size(113, 16)
        Me.radExternalReader.TabIndex = 10
        Me.radExternalReader.TabStop = True
        Me.radExternalReader.Text = "External Reader"
        Me.radExternalReader.UseVisualStyleBackColor = True
        '
        'radLCDSleepTime
        '
        Me.radLCDSleepTime.AutoSize = True
        Me.radLCDSleepTime.Location = New System.Drawing.Point(14, 701)
        Me.radLCDSleepTime.Name = "radLCDSleepTime"
        Me.radLCDSleepTime.Size = New System.Drawing.Size(107, 16)
        Me.radLCDSleepTime.TabIndex = 10
        Me.radLCDSleepTime.TabStop = True
        Me.radLCDSleepTime.Text = "LCD Sleep Time"
        Me.radLCDSleepTime.UseVisualStyleBackColor = True
        '
        'radAnnouncementOnLCD
        '
        Me.radAnnouncementOnLCD.AutoSize = True
        Me.radAnnouncementOnLCD.Location = New System.Drawing.Point(14, 724)
        Me.radAnnouncementOnLCD.Name = "radAnnouncementOnLCD"
        Me.radAnnouncementOnLCD.Size = New System.Drawing.Size(137, 16)
        Me.radAnnouncementOnLCD.TabIndex = 10
        Me.radAnnouncementOnLCD.TabStop = True
        Me.radAnnouncementOnLCD.Text = "Announcement On LCD"
        Me.radAnnouncementOnLCD.UseVisualStyleBackColor = True
        '
        'cmbSoundForKeyPad
        '
        Me.cmbSoundForKeyPad.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbSoundForKeyPad.FormattingEnabled = True
        Me.cmbSoundForKeyPad.Items.AddRange(New Object() {"Disable", "Enable"})
        Me.cmbSoundForKeyPad.Location = New System.Drawing.Point(186, 620)
        Me.cmbSoundForKeyPad.Name = "cmbSoundForKeyPad"
        Me.cmbSoundForKeyPad.Size = New System.Drawing.Size(100, 20)
        Me.cmbSoundForKeyPad.TabIndex = 7
        '
        'cmbSoundForVerifyCard
        '
        Me.cmbSoundForVerifyCard.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbSoundForVerifyCard.FormattingEnabled = True
        Me.cmbSoundForVerifyCard.Items.AddRange(New Object() {"Disable", "Enable"})
        Me.cmbSoundForVerifyCard.Location = New System.Drawing.Point(186, 646)
        Me.cmbSoundForVerifyCard.Name = "cmbSoundForVerifyCard"
        Me.cmbSoundForVerifyCard.Size = New System.Drawing.Size(100, 20)
        Me.cmbSoundForVerifyCard.TabIndex = 7
        '
        'cmbExternalReader
        '
        Me.cmbExternalReader.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbExternalReader.FormattingEnabled = True
        Me.cmbExternalReader.Items.AddRange(New Object() {"Out", "In"})
        Me.cmbExternalReader.Location = New System.Drawing.Point(186, 672)
        Me.cmbExternalReader.Name = "cmbExternalReader"
        Me.cmbExternalReader.Size = New System.Drawing.Size(100, 20)
        Me.cmbExternalReader.TabIndex = 7
        '
        'txtLCDSleepTime
        '
        Me.txtLCDSleepTime.Location = New System.Drawing.Point(186, 698)
        Me.txtLCDSleepTime.Multiline = True
        Me.txtLCDSleepTime.Name = "txtLCDSleepTime"
        Me.txtLCDSleepTime.Size = New System.Drawing.Size(77, 18)
        Me.txtLCDSleepTime.TabIndex = 6
        Me.txtLCDSleepTime.Text = "10"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(269, 704)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(83, 12)
        Me.Label7.TabIndex = 8
        Me.Label7.Text = "(0 - 255 sec)"
        '
        'txtAnnouncement1
        '
        Me.txtAnnouncement1.Location = New System.Drawing.Point(178, 745)
        Me.txtAnnouncement1.Multiline = True
        Me.txtAnnouncement1.Name = "txtAnnouncement1"
        Me.txtAnnouncement1.Size = New System.Drawing.Size(166, 18)
        Me.txtAnnouncement1.TabIndex = 6
        '
        'txtAnnouncement2
        '
        Me.txtAnnouncement2.Location = New System.Drawing.Point(178, 769)
        Me.txtAnnouncement2.Multiline = True
        Me.txtAnnouncement2.Name = "txtAnnouncement2"
        Me.txtAnnouncement2.Size = New System.Drawing.Size(166, 18)
        Me.txtAnnouncement2.TabIndex = 6
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(122, 751)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(35, 12)
        Me.Label8.TabIndex = 8
        Me.Label8.Text = "Row 1"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(122, 775)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(35, 12)
        Me.Label9.TabIndex = 8
        Me.Label9.Text = "Row 2"
        '
        'ConfigureSystemParameterControl
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.Panel1)
        Me.Name = "ConfigureSystemParameterControl"
        Me.Size = New System.Drawing.Size(372, 859)
        Me.pnl_Camera.ResumeLayout(False)
        Me.pnl_Camera.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents rad_SemacID As System.Windows.Forms.RadioButton
    Friend WithEvents rad_IPCameraIP As System.Windows.Forms.RadioButton
    Friend WithEvents rad_NextSemacIP As System.Windows.Forms.RadioButton
    Friend WithEvents rad_WebManagementPort As System.Windows.Forms.RadioButton
    Friend WithEvents rad_SemacGateWay As System.Windows.Forms.RadioButton
    Friend WithEvents rad_ControlMode As System.Windows.Forms.RadioButton
    Friend WithEvents rad_AlarmTriggerLevel As System.Windows.Forms.RadioButton
    Friend WithEvents rad_AntiPassback As System.Windows.Forms.RadioButton
    Friend WithEvents rad_ListenPortNumber As System.Windows.Forms.RadioButton
    Friend WithEvents rad_SemacIPAddress As System.Windows.Forms.RadioButton
    Friend WithEvents rad_WGReaderFormat As System.Windows.Forms.RadioButton
    Friend WithEvents rad_SoftwareIPAddress As System.Windows.Forms.RadioButton
    Friend WithEvents rad_SemacSubnetMask As System.Windows.Forms.RadioButton
    Friend WithEvents rad_AntiDuress As System.Windows.Forms.RadioButton
    Friend WithEvents rad_SemacDNSServer As System.Windows.Forms.RadioButton
    Friend WithEvents cmb_CameraIndex As System.Windows.Forms.ComboBox
    Friend WithEvents lblCameraIndex As System.Windows.Forms.Label
    Friend WithEvents rad_WorkingMode As System.Windows.Forms.RadioButton
    Friend WithEvents txt_SemacDNSServer As System.Windows.Forms.TextBox
    Friend WithEvents txt_SemacGateWay As System.Windows.Forms.TextBox
    Friend WithEvents txt_SemacSubnetMask As System.Windows.Forms.TextBox
    Friend WithEvents txt_SEMACIPAddress As System.Windows.Forms.TextBox
    Friend WithEvents txt_SemacID As System.Windows.Forms.TextBox
    Friend WithEvents txt_CameraIPAddress As System.Windows.Forms.TextBox
    Friend WithEvents txt_SoftwareIPAddress As System.Windows.Forms.TextBox
    Friend WithEvents txt_WebManagementPort As System.Windows.Forms.TextBox
    Friend WithEvents txt_ListenPortNumber As System.Windows.Forms.TextBox
    Friend WithEvents cmb_ControlMode As System.Windows.Forms.ComboBox
    Friend WithEvents cmb_WorkingMode As System.Windows.Forms.ComboBox
    Friend WithEvents cmb_AlarmTriggerLevel As System.Windows.Forms.ComboBox
    Friend WithEvents cmb_AntiDuress As System.Windows.Forms.ComboBox
    Friend WithEvents cmb_AntiPassback As System.Windows.Forms.ComboBox
    Friend WithEvents txt_NextSemacIP As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents cmb_CameraType As System.Windows.Forms.ComboBox
    Friend WithEvents txt_CameraPort As System.Windows.Forms.TextBox
    Friend WithEvents pnl_Camera As System.Windows.Forms.Panel
    Friend WithEvents cmb_WGReaderFormat As System.Windows.Forms.ComboBox
    Friend WithEvents rad_SaveConfiguration As System.Windows.Forms.RadioButton
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txt_AntiDuressPassword As System.Windows.Forms.TextBox
    Friend WithEvents txt_AntiPassBackTime As System.Windows.Forms.TextBox
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents rad_SecurityLevelSetting As System.Windows.Forms.RadioButton
    Friend WithEvents rad_FunctionKeyTriggerMode As System.Windows.Forms.RadioButton
    Friend WithEvents rad_CardNoDisplayFormat As System.Windows.Forms.RadioButton
    Friend WithEvents rad_CardNoDisplay As System.Windows.Forms.RadioButton
    Friend WithEvents rad_DoubleClockInControl As System.Windows.Forms.RadioButton
    Friend WithEvents rad_DoubleClockInterval As System.Windows.Forms.RadioButton
    Friend WithEvents rad_TitleOnLCD As System.Windows.Forms.RadioButton
    Friend WithEvents cmb_SecurityLevelSetting As System.Windows.Forms.ComboBox
    Friend WithEvents cmb_FunctionKeyTriggerMode As System.Windows.Forms.ComboBox
    Friend WithEvents cmb_CardDisplayFormat As System.Windows.Forms.ComboBox
    Friend WithEvents cmb_CardDisplay As System.Windows.Forms.ComboBox
    Friend WithEvents cmb_DoubleClockInControl As System.Windows.Forms.ComboBox
    Friend WithEvents txt_TitleOnLCD As System.Windows.Forms.TextBox
    Friend WithEvents txt_DoubleClockInterval As System.Windows.Forms.TextBox
    Friend WithEvents rad_VerifyMode As System.Windows.Forms.RadioButton
    Friend WithEvents cmb_VerifyMode As System.Windows.Forms.ComboBox
    Friend WithEvents radSoundForVerifyCard As System.Windows.Forms.RadioButton
    Friend WithEvents radSoundForKeyPad As System.Windows.Forms.RadioButton
    Friend WithEvents radExternalReader As System.Windows.Forms.RadioButton
    Friend WithEvents radAnnouncementOnLCD As System.Windows.Forms.RadioButton
    Friend WithEvents radLCDSleepTime As System.Windows.Forms.RadioButton
    Friend WithEvents cmbSoundForKeyPad As System.Windows.Forms.ComboBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents cmbExternalReader As System.Windows.Forms.ComboBox
    Friend WithEvents cmbSoundForVerifyCard As System.Windows.Forms.ComboBox
    Friend WithEvents txtAnnouncement2 As System.Windows.Forms.TextBox
    Friend WithEvents txtAnnouncement1 As System.Windows.Forms.TextBox
    Friend WithEvents txtLCDSleepTime As System.Windows.Forms.TextBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label

End Class
