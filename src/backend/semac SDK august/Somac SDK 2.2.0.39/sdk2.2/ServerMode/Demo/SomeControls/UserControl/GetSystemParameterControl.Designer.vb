<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class GetSystemParameterControl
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
        Me.lblCameraIndex = New System.Windows.Forms.Label
        Me.cmb_CameraIndex = New System.Windows.Forms.ComboBox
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
        Me.rad_VerifyMode = New System.Windows.Forms.RadioButton
        Me.rad_SecurityLevelSetting = New System.Windows.Forms.RadioButton
        Me.rad_FunctionKeyTriggerMode = New System.Windows.Forms.RadioButton
        Me.rad_CardNoDisplayFormat = New System.Windows.Forms.RadioButton
        Me.rad_CardNoDisplay = New System.Windows.Forms.RadioButton
        Me.rad_DoubleClockInControl = New System.Windows.Forms.RadioButton
        Me.rad_DoubleClockInterval = New System.Windows.Forms.RadioButton
        Me.rad_TitleOnLCD = New System.Windows.Forms.RadioButton
        Me.Label1 = New System.Windows.Forms.Label
        Me.radAnnouncementOnLCD = New System.Windows.Forms.RadioButton
        Me.radLCDSleepTime = New System.Windows.Forms.RadioButton
        Me.radExternalReader = New System.Windows.Forms.RadioButton
        Me.radSoundForVerifyCard = New System.Windows.Forms.RadioButton
        Me.radSoundForKeyPad = New System.Windows.Forms.RadioButton
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'rad_SemacID
        '
        Me.rad_SemacID.AutoSize = True
        Me.rad_SemacID.Location = New System.Drawing.Point(18, 27)
        Me.rad_SemacID.Name = "rad_SemacID"
        Me.rad_SemacID.Size = New System.Drawing.Size(71, 16)
        Me.rad_SemacID.TabIndex = 1
        Me.rad_SemacID.TabStop = True
        Me.rad_SemacID.Text = "SEMAC ID"
        Me.rad_SemacID.UseVisualStyleBackColor = True
        '
        'lblCameraIndex
        '
        Me.lblCameraIndex.AutoSize = True
        Me.lblCameraIndex.Location = New System.Drawing.Point(30, 379)
        Me.lblCameraIndex.Name = "lblCameraIndex"
        Me.lblCameraIndex.Size = New System.Drawing.Size(77, 12)
        Me.lblCameraIndex.TabIndex = 5
        Me.lblCameraIndex.Text = "Camera Index"
        '
        'cmb_CameraIndex
        '
        Me.cmb_CameraIndex.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmb_CameraIndex.FormattingEnabled = True
        Me.cmb_CameraIndex.Location = New System.Drawing.Point(113, 376)
        Me.cmb_CameraIndex.Name = "cmb_CameraIndex"
        Me.cmb_CameraIndex.Size = New System.Drawing.Size(50, 20)
        Me.cmb_CameraIndex.TabIndex = 4
        '
        'rad_IPCameraIP
        '
        Me.rad_IPCameraIP.AutoSize = True
        Me.rad_IPCameraIP.Location = New System.Drawing.Point(18, 357)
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
        Me.rad_WorkingMode.Location = New System.Drawing.Point(18, 335)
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
        Me.rad_NextSemacIP.Location = New System.Drawing.Point(18, 313)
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
        Me.rad_WebManagementPort.Location = New System.Drawing.Point(18, 247)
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
        Me.rad_SemacGateWay.Location = New System.Drawing.Point(18, 115)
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
        Me.rad_ControlMode.Location = New System.Drawing.Point(18, 159)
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
        Me.rad_AlarmTriggerLevel.Location = New System.Drawing.Point(18, 269)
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
        Me.rad_AntiPassback.Location = New System.Drawing.Point(18, 203)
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
        Me.rad_ListenPortNumber.Location = New System.Drawing.Point(18, 181)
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
        Me.rad_SemacIPAddress.Location = New System.Drawing.Point(18, 71)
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
        Me.rad_WGReaderFormat.Location = New System.Drawing.Point(18, 49)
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
        Me.rad_SoftwareIPAddress.Location = New System.Drawing.Point(18, 291)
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
        Me.rad_SemacSubnetMask.Location = New System.Drawing.Point(18, 93)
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
        Me.rad_AntiDuress.Location = New System.Drawing.Point(18, 225)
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
        Me.rad_SemacDNSServer.Location = New System.Drawing.Point(18, 137)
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
        Me.Panel1.Controls.Add(Me.radAnnouncementOnLCD)
        Me.Panel1.Controls.Add(Me.radLCDSleepTime)
        Me.Panel1.Controls.Add(Me.radExternalReader)
        Me.Panel1.Controls.Add(Me.radSoundForVerifyCard)
        Me.Panel1.Controls.Add(Me.radSoundForKeyPad)
        Me.Panel1.Controls.Add(Me.rad_VerifyMode)
        Me.Panel1.Controls.Add(Me.rad_SecurityLevelSetting)
        Me.Panel1.Controls.Add(Me.rad_FunctionKeyTriggerMode)
        Me.Panel1.Controls.Add(Me.rad_CardNoDisplayFormat)
        Me.Panel1.Controls.Add(Me.rad_CardNoDisplay)
        Me.Panel1.Controls.Add(Me.rad_DoubleClockInControl)
        Me.Panel1.Controls.Add(Me.rad_DoubleClockInterval)
        Me.Panel1.Controls.Add(Me.rad_TitleOnLCD)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.lblCameraIndex)
        Me.Panel1.Controls.Add(Me.rad_SemacID)
        Me.Panel1.Controls.Add(Me.cmb_CameraIndex)
        Me.Panel1.Controls.Add(Me.rad_SemacDNSServer)
        Me.Panel1.Controls.Add(Me.rad_AntiDuress)
        Me.Panel1.Controls.Add(Me.rad_IPCameraIP)
        Me.Panel1.Controls.Add(Me.rad_SemacSubnetMask)
        Me.Panel1.Controls.Add(Me.rad_WorkingMode)
        Me.Panel1.Controls.Add(Me.rad_SoftwareIPAddress)
        Me.Panel1.Controls.Add(Me.rad_NextSemacIP)
        Me.Panel1.Controls.Add(Me.rad_WGReaderFormat)
        Me.Panel1.Controls.Add(Me.rad_WebManagementPort)
        Me.Panel1.Controls.Add(Me.rad_SemacIPAddress)
        Me.Panel1.Controls.Add(Me.rad_SemacGateWay)
        Me.Panel1.Controls.Add(Me.rad_ListenPortNumber)
        Me.Panel1.Controls.Add(Me.rad_ControlMode)
        Me.Panel1.Controls.Add(Me.rad_AntiPassback)
        Me.Panel1.Controls.Add(Me.rad_AlarmTriggerLevel)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(219, 729)
        Me.Panel1.TabIndex = 5
        '
        'rad_VerifyMode
        '
        Me.rad_VerifyMode.AutoSize = True
        Me.rad_VerifyMode.Location = New System.Drawing.Point(18, 556)
        Me.rad_VerifyMode.Name = "rad_VerifyMode"
        Me.rad_VerifyMode.Size = New System.Drawing.Size(89, 16)
        Me.rad_VerifyMode.TabIndex = 7
        Me.rad_VerifyMode.TabStop = True
        Me.rad_VerifyMode.Text = "Verify Mode"
        Me.rad_VerifyMode.UseVisualStyleBackColor = True
        '
        'rad_SecurityLevelSetting
        '
        Me.rad_SecurityLevelSetting.AutoSize = True
        Me.rad_SecurityLevelSetting.Location = New System.Drawing.Point(18, 534)
        Me.rad_SecurityLevelSetting.Name = "rad_SecurityLevelSetting"
        Me.rad_SecurityLevelSetting.Size = New System.Drawing.Size(155, 16)
        Me.rad_SecurityLevelSetting.TabIndex = 7
        Me.rad_SecurityLevelSetting.TabStop = True
        Me.rad_SecurityLevelSetting.Text = "Security Level Setting"
        Me.rad_SecurityLevelSetting.UseVisualStyleBackColor = True
        '
        'rad_FunctionKeyTriggerMode
        '
        Me.rad_FunctionKeyTriggerMode.AutoSize = True
        Me.rad_FunctionKeyTriggerMode.Location = New System.Drawing.Point(18, 512)
        Me.rad_FunctionKeyTriggerMode.Name = "rad_FunctionKeyTriggerMode"
        Me.rad_FunctionKeyTriggerMode.Size = New System.Drawing.Size(167, 16)
        Me.rad_FunctionKeyTriggerMode.TabIndex = 7
        Me.rad_FunctionKeyTriggerMode.TabStop = True
        Me.rad_FunctionKeyTriggerMode.Text = "FunctionKey Trigger Mode"
        Me.rad_FunctionKeyTriggerMode.UseVisualStyleBackColor = True
        '
        'rad_CardNoDisplayFormat
        '
        Me.rad_CardNoDisplayFormat.AutoSize = True
        Me.rad_CardNoDisplayFormat.Location = New System.Drawing.Point(18, 490)
        Me.rad_CardNoDisplayFormat.Name = "rad_CardNoDisplayFormat"
        Me.rad_CardNoDisplayFormat.Size = New System.Drawing.Size(149, 16)
        Me.rad_CardNoDisplayFormat.TabIndex = 7
        Me.rad_CardNoDisplayFormat.TabStop = True
        Me.rad_CardNoDisplayFormat.Text = "CardNo Display Format"
        Me.rad_CardNoDisplayFormat.UseVisualStyleBackColor = True
        '
        'rad_CardNoDisplay
        '
        Me.rad_CardNoDisplay.AutoSize = True
        Me.rad_CardNoDisplay.Location = New System.Drawing.Point(18, 468)
        Me.rad_CardNoDisplay.Name = "rad_CardNoDisplay"
        Me.rad_CardNoDisplay.Size = New System.Drawing.Size(107, 16)
        Me.rad_CardNoDisplay.TabIndex = 7
        Me.rad_CardNoDisplay.TabStop = True
        Me.rad_CardNoDisplay.Text = "CardNo Dipslay"
        Me.rad_CardNoDisplay.UseVisualStyleBackColor = True
        '
        'rad_DoubleClockInControl
        '
        Me.rad_DoubleClockInControl.AutoSize = True
        Me.rad_DoubleClockInControl.Location = New System.Drawing.Point(18, 424)
        Me.rad_DoubleClockInControl.Name = "rad_DoubleClockInControl"
        Me.rad_DoubleClockInControl.Size = New System.Drawing.Size(161, 16)
        Me.rad_DoubleClockInControl.TabIndex = 7
        Me.rad_DoubleClockInControl.TabStop = True
        Me.rad_DoubleClockInControl.Text = "Double Clock In Control"
        Me.rad_DoubleClockInControl.UseVisualStyleBackColor = True
        '
        'rad_DoubleClockInterval
        '
        Me.rad_DoubleClockInterval.AutoSize = True
        Me.rad_DoubleClockInterval.Location = New System.Drawing.Point(18, 446)
        Me.rad_DoubleClockInterval.Name = "rad_DoubleClockInterval"
        Me.rad_DoubleClockInterval.Size = New System.Drawing.Size(149, 16)
        Me.rad_DoubleClockInterval.TabIndex = 7
        Me.rad_DoubleClockInterval.TabStop = True
        Me.rad_DoubleClockInterval.Text = "Double Clock Interval"
        Me.rad_DoubleClockInterval.UseVisualStyleBackColor = True
        '
        'rad_TitleOnLCD
        '
        Me.rad_TitleOnLCD.AutoSize = True
        Me.rad_TitleOnLCD.Location = New System.Drawing.Point(18, 402)
        Me.rad_TitleOnLCD.Name = "rad_TitleOnLCD"
        Me.rad_TitleOnLCD.Size = New System.Drawing.Size(95, 16)
        Me.rad_TitleOnLCD.TabIndex = 7
        Me.rad_TitleOnLCD.TabStop = True
        Me.rad_TitleOnLCD.Text = "Title On LCD"
        Me.rad_TitleOnLCD.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(16, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(89, 12)
        Me.Label1.TabIndex = 6
        Me.Label1.Text = "Parameter Type"
        '
        'radAnnouncementOnLCD
        '
        Me.radAnnouncementOnLCD.AutoSize = True
        Me.radAnnouncementOnLCD.Location = New System.Drawing.Point(18, 656)
        Me.radAnnouncementOnLCD.Name = "radAnnouncementOnLCD"
        Me.radAnnouncementOnLCD.Size = New System.Drawing.Size(137, 16)
        Me.radAnnouncementOnLCD.TabIndex = 14
        Me.radAnnouncementOnLCD.TabStop = True
        Me.radAnnouncementOnLCD.Text = "Announcement On LCD"
        Me.radAnnouncementOnLCD.UseVisualStyleBackColor = True
        '
        'radLCDSleepTime
        '
        Me.radLCDSleepTime.AutoSize = True
        Me.radLCDSleepTime.Location = New System.Drawing.Point(18, 638)
        Me.radLCDSleepTime.Name = "radLCDSleepTime"
        Me.radLCDSleepTime.Size = New System.Drawing.Size(107, 16)
        Me.radLCDSleepTime.TabIndex = 15
        Me.radLCDSleepTime.TabStop = True
        Me.radLCDSleepTime.Text = "LCD Sleep Time"
        Me.radLCDSleepTime.UseVisualStyleBackColor = True
        '
        'radExternalReader
        '
        Me.radExternalReader.AutoSize = True
        Me.radExternalReader.Location = New System.Drawing.Point(18, 617)
        Me.radExternalReader.Name = "radExternalReader"
        Me.radExternalReader.Size = New System.Drawing.Size(113, 16)
        Me.radExternalReader.TabIndex = 13
        Me.radExternalReader.TabStop = True
        Me.radExternalReader.Text = "External Reader"
        Me.radExternalReader.UseVisualStyleBackColor = True
        '
        'radSoundForVerifyCard
        '
        Me.radSoundForVerifyCard.AutoSize = True
        Me.radSoundForVerifyCard.Location = New System.Drawing.Point(18, 596)
        Me.radSoundForVerifyCard.Name = "radSoundForVerifyCard"
        Me.radSoundForVerifyCard.Size = New System.Drawing.Size(143, 16)
        Me.radSoundForVerifyCard.TabIndex = 11
        Me.radSoundForVerifyCard.TabStop = True
        Me.radSoundForVerifyCard.Text = "Sound for VerifyCard"
        Me.radSoundForVerifyCard.UseVisualStyleBackColor = True
        '
        'radSoundForKeyPad
        '
        Me.radSoundForKeyPad.AutoSize = True
        Me.radSoundForKeyPad.Location = New System.Drawing.Point(18, 576)
        Me.radSoundForKeyPad.Name = "radSoundForKeyPad"
        Me.radSoundForKeyPad.Size = New System.Drawing.Size(119, 16)
        Me.radSoundForKeyPad.TabIndex = 12
        Me.radSoundForKeyPad.TabStop = True
        Me.radSoundForKeyPad.Text = "Sound for KeyPad"
        Me.radSoundForKeyPad.UseVisualStyleBackColor = True
        '
        'GetSystemParameterControl
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.Panel1)
        Me.Name = "GetSystemParameterControl"
        Me.Size = New System.Drawing.Size(219, 729)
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
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents rad_CardNoDisplayFormat As System.Windows.Forms.RadioButton
    Friend WithEvents rad_CardNoDisplay As System.Windows.Forms.RadioButton
    Friend WithEvents rad_DoubleClockInControl As System.Windows.Forms.RadioButton
    Friend WithEvents rad_DoubleClockInterval As System.Windows.Forms.RadioButton
    Friend WithEvents rad_TitleOnLCD As System.Windows.Forms.RadioButton
    Friend WithEvents rad_SecurityLevelSetting As System.Windows.Forms.RadioButton
    Friend WithEvents rad_FunctionKeyTriggerMode As System.Windows.Forms.RadioButton
    Friend WithEvents rad_VerifyMode As System.Windows.Forms.RadioButton
    Friend WithEvents radAnnouncementOnLCD As System.Windows.Forms.RadioButton
    Friend WithEvents radLCDSleepTime As System.Windows.Forms.RadioButton
    Friend WithEvents radExternalReader As System.Windows.Forms.RadioButton
    Friend WithEvents radSoundForVerifyCard As System.Windows.Forms.RadioButton
    Friend WithEvents radSoundForKeyPad As System.Windows.Forms.RadioButton

End Class
