<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class SetAlarmLevelControl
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
        Me.Label3 = New System.Windows.Forms.Label
        Me.cmbNewLevel = New System.Windows.Forms.ComboBox
        Me.Label4 = New System.Windows.Forms.Label
        Me.txtLatchedTime = New System.Windows.Forms.TextBox
        Me.Label5 = New System.Windows.Forms.Label
        Me.Label6 = New System.Windows.Forms.Label
        Me.cmbRelayAlarm = New System.Windows.Forms.ComboBox
        Me.cmbIPCamera = New System.Windows.Forms.ComboBox
        Me.SuspendLayout()
        '
        'cmbAlarmLevelIndex
        '
        Me.cmbAlarmLevelIndex.DropDownHeight = 300
        Me.cmbAlarmLevelIndex.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbAlarmLevelIndex.FormattingEnabled = True
        Me.cmbAlarmLevelIndex.IntegralHeight = False
        Me.cmbAlarmLevelIndex.Location = New System.Drawing.Point(26, 31)
        Me.cmbAlarmLevelIndex.Name = "cmbAlarmLevelIndex"
        Me.cmbAlarmLevelIndex.Size = New System.Drawing.Size(162, 20)
        Me.cmbAlarmLevelIndex.TabIndex = 2
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(24, 16)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(65, 12)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "Alarm Type"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(24, 74)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(59, 12)
        Me.Label3.TabIndex = 0
        Me.Label3.Text = "New Level"
        '
        'cmbNewLevel
        '
        Me.cmbNewLevel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbNewLevel.FormattingEnabled = True
        Me.cmbNewLevel.Location = New System.Drawing.Point(26, 89)
        Me.cmbNewLevel.Name = "cmbNewLevel"
        Me.cmbNewLevel.Size = New System.Drawing.Size(162, 20)
        Me.cmbNewLevel.TabIndex = 2
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(24, 132)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(77, 12)
        Me.Label4.TabIndex = 0
        Me.Label4.Text = "Latched Time"
        '
        'txtLatchedTime
        '
        Me.txtLatchedTime.Location = New System.Drawing.Point(24, 147)
        Me.txtLatchedTime.MaxLength = 5
        Me.txtLatchedTime.Name = "txtLatchedTime"
        Me.txtLatchedTime.Size = New System.Drawing.Size(164, 21)
        Me.txtLatchedTime.TabIndex = 1
        Me.txtLatchedTime.Text = "10"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(24, 189)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(71, 12)
        Me.Label5.TabIndex = 0
        Me.Label5.Text = "Relay Alarm"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(24, 247)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(107, 12)
        Me.Label6.TabIndex = 0
        Me.Label6.Text = "IP Camera Capture"
        '
        'cmbRelayAlarm
        '
        Me.cmbRelayAlarm.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbRelayAlarm.FormattingEnabled = True
        Me.cmbRelayAlarm.Location = New System.Drawing.Point(26, 204)
        Me.cmbRelayAlarm.Name = "cmbRelayAlarm"
        Me.cmbRelayAlarm.Size = New System.Drawing.Size(162, 20)
        Me.cmbRelayAlarm.TabIndex = 2
        '
        'cmbIPCamera
        '
        Me.cmbIPCamera.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbIPCamera.FormattingEnabled = True
        Me.cmbIPCamera.Location = New System.Drawing.Point(26, 262)
        Me.cmbIPCamera.Name = "cmbIPCamera"
        Me.cmbIPCamera.Size = New System.Drawing.Size(162, 20)
        Me.cmbIPCamera.TabIndex = 2
        '
        'SetAlarmLevelControl
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.cmbIPCamera)
        Me.Controls.Add(Me.cmbNewLevel)
        Me.Controls.Add(Me.cmbRelayAlarm)
        Me.Controls.Add(Me.cmbAlarmLevelIndex)
        Me.Controls.Add(Me.txtLatchedTime)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label4)
        Me.Name = "SetAlarmLevelControl"
        Me.Size = New System.Drawing.Size(197, 296)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents cmbAlarmLevelIndex As System.Windows.Forms.ComboBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents cmbNewLevel As System.Windows.Forms.ComboBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtLatchedTime As System.Windows.Forms.TextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents cmbRelayAlarm As System.Windows.Forms.ComboBox
    Friend WithEvents cmbIPCamera As System.Windows.Forms.ComboBox

End Class
