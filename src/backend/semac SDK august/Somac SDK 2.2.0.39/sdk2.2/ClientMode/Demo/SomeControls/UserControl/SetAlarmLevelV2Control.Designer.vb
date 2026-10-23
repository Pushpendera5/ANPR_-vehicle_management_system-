<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class SetAlarmLevelV2Control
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
        Me.cmbAlarmLevelIndex = New System.Windows.Forms.ComboBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label4 = New System.Windows.Forms.Label
        Me.txtLatchedTime = New System.Windows.Forms.TextBox
        Me.UnregisteredUser = New System.Windows.Forms.CheckBox
        Me.DeactivatedUser = New System.Windows.Forms.CheckBox
        Me.NotAllowedDoor = New System.Windows.Forms.CheckBox
        Me.MultiBadgeViolation = New System.Windows.Forms.CheckBox
        Me.TimeZoneViolation = New System.Windows.Forms.CheckBox
        Me.ExpiredUser = New System.Windows.Forms.CheckBox
        Me.AntiPassbackViolation = New System.Windows.Forms.CheckBox
        Me.DoorOpenTooLong = New System.Windows.Forms.CheckBox
        Me.TamperSwitchBreakdown = New System.Windows.Forms.CheckBox
        Me.BackupPowerUsed = New System.Windows.Forms.CheckBox
        Me.BF50ConnectionDown = New System.Windows.Forms.CheckBox
        Me.DoorIntruded = New System.Windows.Forms.CheckBox
        Me.DuressAlarmOn = New System.Windows.Forms.CheckBox
        Me.FireAlarmOn = New System.Windows.Forms.CheckBox
        Me.btnRead = New System.Windows.Forms.Button
        Me.SuspendLayout()
        '
        'cmbAlarmLevelIndex
        '
        Me.cmbAlarmLevelIndex.DropDownHeight = 300
        Me.cmbAlarmLevelIndex.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbAlarmLevelIndex.FormattingEnabled = True
        Me.cmbAlarmLevelIndex.IntegralHeight = False
        Me.cmbAlarmLevelIndex.Location = New System.Drawing.Point(26, 22)
        Me.cmbAlarmLevelIndex.Name = "cmbAlarmLevelIndex"
        Me.cmbAlarmLevelIndex.Size = New System.Drawing.Size(162, 20)
        Me.cmbAlarmLevelIndex.TabIndex = 2
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(24, 7)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(65, 12)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "Alarm Type"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(24, 50)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(77, 12)
        Me.Label4.TabIndex = 0
        Me.Label4.Text = "Latched Time"
        '
        'txtLatchedTime
        '
        Me.txtLatchedTime.Location = New System.Drawing.Point(24, 65)
        Me.txtLatchedTime.MaxLength = 5
        Me.txtLatchedTime.Name = "txtLatchedTime"
        Me.txtLatchedTime.Size = New System.Drawing.Size(164, 21)
        Me.txtLatchedTime.TabIndex = 1
        Me.txtLatchedTime.Text = "10"
        '
        'UnregisteredUser
        '
        Me.UnregisteredUser.AutoSize = True
        Me.UnregisteredUser.Location = New System.Drawing.Point(26, 102)
        Me.UnregisteredUser.Name = "UnregisteredUser"
        Me.UnregisteredUser.Size = New System.Drawing.Size(120, 16)
        Me.UnregisteredUser.TabIndex = 3
        Me.UnregisteredUser.Text = "UnregisteredUser"
        Me.UnregisteredUser.UseVisualStyleBackColor = True
        '
        'DeactivatedUser
        '
        Me.DeactivatedUser.AutoSize = True
        Me.DeactivatedUser.Location = New System.Drawing.Point(26, 124)
        Me.DeactivatedUser.Name = "DeactivatedUser"
        Me.DeactivatedUser.Size = New System.Drawing.Size(114, 16)
        Me.DeactivatedUser.TabIndex = 3
        Me.DeactivatedUser.Text = "DeactivatedUser"
        Me.DeactivatedUser.UseVisualStyleBackColor = True
        '
        'NotAllowedDoor
        '
        Me.NotAllowedDoor.AutoSize = True
        Me.NotAllowedDoor.Location = New System.Drawing.Point(26, 146)
        Me.NotAllowedDoor.Name = "NotAllowedDoor"
        Me.NotAllowedDoor.Size = New System.Drawing.Size(108, 16)
        Me.NotAllowedDoor.TabIndex = 3
        Me.NotAllowedDoor.Text = "NotAllowedDoor"
        Me.NotAllowedDoor.UseVisualStyleBackColor = True
        '
        'MultiBadgeViolation
        '
        Me.MultiBadgeViolation.AutoSize = True
        Me.MultiBadgeViolation.Location = New System.Drawing.Point(26, 168)
        Me.MultiBadgeViolation.Name = "MultiBadgeViolation"
        Me.MultiBadgeViolation.Size = New System.Drawing.Size(138, 16)
        Me.MultiBadgeViolation.TabIndex = 3
        Me.MultiBadgeViolation.Text = "MultiBadgeViolation"
        Me.MultiBadgeViolation.UseVisualStyleBackColor = True
        '
        'TimeZoneViolation
        '
        Me.TimeZoneViolation.AutoSize = True
        Me.TimeZoneViolation.Location = New System.Drawing.Point(26, 190)
        Me.TimeZoneViolation.Name = "TimeZoneViolation"
        Me.TimeZoneViolation.Size = New System.Drawing.Size(126, 16)
        Me.TimeZoneViolation.TabIndex = 3
        Me.TimeZoneViolation.Text = "TimeZoneViolation"
        Me.TimeZoneViolation.UseVisualStyleBackColor = True
        '
        'ExpiredUser
        '
        Me.ExpiredUser.AutoSize = True
        Me.ExpiredUser.Location = New System.Drawing.Point(26, 212)
        Me.ExpiredUser.Name = "ExpiredUser"
        Me.ExpiredUser.Size = New System.Drawing.Size(90, 16)
        Me.ExpiredUser.TabIndex = 3
        Me.ExpiredUser.Text = "ExpiredUser"
        Me.ExpiredUser.UseVisualStyleBackColor = True
        '
        'AntiPassbackViolation
        '
        Me.AntiPassbackViolation.AutoSize = True
        Me.AntiPassbackViolation.Location = New System.Drawing.Point(26, 234)
        Me.AntiPassbackViolation.Name = "AntiPassbackViolation"
        Me.AntiPassbackViolation.Size = New System.Drawing.Size(150, 16)
        Me.AntiPassbackViolation.TabIndex = 3
        Me.AntiPassbackViolation.Text = "AntiPassbackViolation"
        Me.AntiPassbackViolation.UseVisualStyleBackColor = True
        '
        'DoorOpenTooLong
        '
        Me.DoorOpenTooLong.AutoSize = True
        Me.DoorOpenTooLong.Location = New System.Drawing.Point(26, 256)
        Me.DoorOpenTooLong.Name = "DoorOpenTooLong"
        Me.DoorOpenTooLong.Size = New System.Drawing.Size(114, 16)
        Me.DoorOpenTooLong.TabIndex = 3
        Me.DoorOpenTooLong.Text = "DoorOpenTooLong"
        Me.DoorOpenTooLong.UseVisualStyleBackColor = True
        '
        'TamperSwitchBreakdown
        '
        Me.TamperSwitchBreakdown.AutoSize = True
        Me.TamperSwitchBreakdown.Location = New System.Drawing.Point(26, 300)
        Me.TamperSwitchBreakdown.Name = "TamperSwitchBreakdown"
        Me.TamperSwitchBreakdown.Size = New System.Drawing.Size(150, 16)
        Me.TamperSwitchBreakdown.TabIndex = 3
        Me.TamperSwitchBreakdown.Text = "TamperSwitchBreakdown"
        Me.TamperSwitchBreakdown.UseVisualStyleBackColor = True
        '
        'BackupPowerUsed
        '
        Me.BackupPowerUsed.AutoSize = True
        Me.BackupPowerUsed.Location = New System.Drawing.Point(26, 278)
        Me.BackupPowerUsed.Name = "BackupPowerUsed"
        Me.BackupPowerUsed.Size = New System.Drawing.Size(114, 16)
        Me.BackupPowerUsed.TabIndex = 3
        Me.BackupPowerUsed.Text = "BackupPowerUsed"
        Me.BackupPowerUsed.UseVisualStyleBackColor = True
        '
        'BF50ConnectionDown
        '
        Me.BF50ConnectionDown.AutoSize = True
        Me.BF50ConnectionDown.Location = New System.Drawing.Point(26, 322)
        Me.BF50ConnectionDown.Name = "BF50ConnectionDown"
        Me.BF50ConnectionDown.Size = New System.Drawing.Size(132, 16)
        Me.BF50ConnectionDown.TabIndex = 3
        Me.BF50ConnectionDown.Text = "BF50ConnectionDown"
        Me.BF50ConnectionDown.UseVisualStyleBackColor = True
        '
        'DoorIntruded
        '
        Me.DoorIntruded.AutoSize = True
        Me.DoorIntruded.Location = New System.Drawing.Point(26, 344)
        Me.DoorIntruded.Name = "DoorIntruded"
        Me.DoorIntruded.Size = New System.Drawing.Size(96, 16)
        Me.DoorIntruded.TabIndex = 3
        Me.DoorIntruded.Text = "DoorIntruded"
        Me.DoorIntruded.UseVisualStyleBackColor = True
        '
        'DuressAlarmOn
        '
        Me.DuressAlarmOn.AutoSize = True
        Me.DuressAlarmOn.Location = New System.Drawing.Point(26, 366)
        Me.DuressAlarmOn.Name = "DuressAlarmOn"
        Me.DuressAlarmOn.Size = New System.Drawing.Size(102, 16)
        Me.DuressAlarmOn.TabIndex = 3
        Me.DuressAlarmOn.Text = "DuressAlarmOn"
        Me.DuressAlarmOn.UseVisualStyleBackColor = True
        '
        'FireAlarmOn
        '
        Me.FireAlarmOn.AutoSize = True
        Me.FireAlarmOn.Location = New System.Drawing.Point(26, 388)
        Me.FireAlarmOn.Name = "FireAlarmOn"
        Me.FireAlarmOn.Size = New System.Drawing.Size(90, 16)
        Me.FireAlarmOn.TabIndex = 3
        Me.FireAlarmOn.Text = "FireAlarmOn"
        Me.FireAlarmOn.UseVisualStyleBackColor = True
        '
        'btnRead
        '
        Me.btnRead.Location = New System.Drawing.Point(26, 410)
        Me.btnRead.Name = "btnRead"
        Me.btnRead.Size = New System.Drawing.Size(162, 23)
        Me.btnRead.TabIndex = 4
        Me.btnRead.Text = "Read(Only for test)"
        Me.btnRead.UseVisualStyleBackColor = True
        '
        'SetAlarmLevelV2Control
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.btnRead)
        Me.Controls.Add(Me.FireAlarmOn)
        Me.Controls.Add(Me.DuressAlarmOn)
        Me.Controls.Add(Me.DoorIntruded)
        Me.Controls.Add(Me.BF50ConnectionDown)
        Me.Controls.Add(Me.ExpiredUser)
        Me.Controls.Add(Me.BackupPowerUsed)
        Me.Controls.Add(Me.TimeZoneViolation)
        Me.Controls.Add(Me.TamperSwitchBreakdown)
        Me.Controls.Add(Me.NotAllowedDoor)
        Me.Controls.Add(Me.DoorOpenTooLong)
        Me.Controls.Add(Me.MultiBadgeViolation)
        Me.Controls.Add(Me.AntiPassbackViolation)
        Me.Controls.Add(Me.DeactivatedUser)
        Me.Controls.Add(Me.UnregisteredUser)
        Me.Controls.Add(Me.cmbAlarmLevelIndex)
        Me.Controls.Add(Me.txtLatchedTime)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label4)
        Me.Name = "SetAlarmLevelV2Control"
        Me.Size = New System.Drawing.Size(197, 441)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents cmbAlarmLevelIndex As System.Windows.Forms.ComboBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtLatchedTime As System.Windows.Forms.TextBox
    Friend WithEvents UnregisteredUser As System.Windows.Forms.CheckBox
    Friend WithEvents DeactivatedUser As System.Windows.Forms.CheckBox
    Friend WithEvents NotAllowedDoor As System.Windows.Forms.CheckBox
    Friend WithEvents MultiBadgeViolation As System.Windows.Forms.CheckBox
    Friend WithEvents TimeZoneViolation As System.Windows.Forms.CheckBox
    Friend WithEvents ExpiredUser As System.Windows.Forms.CheckBox
    Friend WithEvents AntiPassbackViolation As System.Windows.Forms.CheckBox
    Friend WithEvents DoorOpenTooLong As System.Windows.Forms.CheckBox
    Friend WithEvents TamperSwitchBreakdown As System.Windows.Forms.CheckBox
    Friend WithEvents BackupPowerUsed As System.Windows.Forms.CheckBox
    Friend WithEvents BF50ConnectionDown As System.Windows.Forms.CheckBox
    Friend WithEvents DoorIntruded As System.Windows.Forms.CheckBox
    Friend WithEvents DuressAlarmOn As System.Windows.Forms.CheckBox
    Friend WithEvents FireAlarmOn As System.Windows.Forms.CheckBox
    Friend WithEvents btnRead As System.Windows.Forms.Button

End Class
