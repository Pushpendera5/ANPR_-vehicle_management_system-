<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class SetOSDPControl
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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.cmbRS485Device = New System.Windows.Forms.ComboBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.cmbConnectMode = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.cmbKeySwitch = New System.Windows.Forms.ComboBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtDefaultKey = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txtUserKey = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.cmbConfigurationMode = New System.Windows.Forms.ComboBox()
        Me.lblBaudSet = New System.Windows.Forms.Label()
        Me.cmbBaudSet = New System.Windows.Forms.ComboBox()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(17, 30)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(77, 12)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "RS485 Device"
        '
        'cmbRS485Device
        '
        Me.cmbRS485Device.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbRS485Device.FormattingEnabled = True
        Me.cmbRS485Device.Location = New System.Drawing.Point(133, 27)
        Me.cmbRS485Device.Name = "cmbRS485Device"
        Me.cmbRS485Device.Size = New System.Drawing.Size(128, 20)
        Me.cmbRS485Device.TabIndex = 1
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(17, 66)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(77, 12)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "Connect Mode"
        '
        'cmbConnectMode
        '
        Me.cmbConnectMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbConnectMode.FormattingEnabled = True
        Me.cmbConnectMode.Location = New System.Drawing.Point(133, 63)
        Me.cmbConnectMode.Name = "cmbConnectMode"
        Me.cmbConnectMode.Size = New System.Drawing.Size(128, 20)
        Me.cmbConnectMode.TabIndex = 1
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(17, 103)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(65, 12)
        Me.Label3.TabIndex = 0
        Me.Label3.Text = "Key Switch"
        '
        'cmbKeySwitch
        '
        Me.cmbKeySwitch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbKeySwitch.FormattingEnabled = True
        Me.cmbKeySwitch.Location = New System.Drawing.Point(133, 100)
        Me.cmbKeySwitch.Name = "cmbKeySwitch"
        Me.cmbKeySwitch.Size = New System.Drawing.Size(128, 20)
        Me.cmbKeySwitch.TabIndex = 1
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(17, 144)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(71, 12)
        Me.Label4.TabIndex = 0
        Me.Label4.Text = "Default Key"
        '
        'txtDefaultKey
        '
        Me.txtDefaultKey.Location = New System.Drawing.Point(133, 138)
        Me.txtDefaultKey.MaxLength = 32
        Me.txtDefaultKey.Name = "txtDefaultKey"
        Me.txtDefaultKey.Size = New System.Drawing.Size(239, 21)
        Me.txtDefaultKey.TabIndex = 2
        Me.txtDefaultKey.Text = "00000000000000000000000000000000"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(131, 162)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(89, 12)
        Me.Label5.TabIndex = 0
        Me.Label5.Text = "(hex,16 bytes)"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(17, 194)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(53, 12)
        Me.Label6.TabIndex = 0
        Me.Label6.Text = "User Key"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(131, 212)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(89, 12)
        Me.Label7.TabIndex = 0
        Me.Label7.Text = "(hex,16 bytes)"
        '
        'txtUserKey
        '
        Me.txtUserKey.Location = New System.Drawing.Point(133, 188)
        Me.txtUserKey.MaxLength = 32
        Me.txtUserKey.Name = "txtUserKey"
        Me.txtUserKey.Size = New System.Drawing.Size(239, 21)
        Me.txtUserKey.TabIndex = 2
        Me.txtUserKey.Text = "00000000000000000000000000000000"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(17, 242)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(113, 12)
        Me.Label8.TabIndex = 0
        Me.Label8.Text = "Configuration Mode"
        '
        'cmbConfigurationMode
        '
        Me.cmbConfigurationMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbConfigurationMode.FormattingEnabled = True
        Me.cmbConfigurationMode.Location = New System.Drawing.Point(133, 239)
        Me.cmbConfigurationMode.Name = "cmbConfigurationMode"
        Me.cmbConfigurationMode.Size = New System.Drawing.Size(128, 20)
        Me.cmbConfigurationMode.TabIndex = 1
        '
        'lblBaudSet
        '
        Me.lblBaudSet.AutoSize = True
        Me.lblBaudSet.Location = New System.Drawing.Point(17, 279)
        Me.lblBaudSet.Name = "lblBaudSet"
        Me.lblBaudSet.Size = New System.Drawing.Size(53, 12)
        Me.lblBaudSet.TabIndex = 0
        Me.lblBaudSet.Text = "Baud Set"
        '
        'cmbBaudSet
        '
        Me.cmbBaudSet.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbBaudSet.FormattingEnabled = True
        Me.cmbBaudSet.Location = New System.Drawing.Point(133, 276)
        Me.cmbBaudSet.Name = "cmbBaudSet"
        Me.cmbBaudSet.Size = New System.Drawing.Size(128, 20)
        Me.cmbBaudSet.TabIndex = 1
        '
        'SetOSDPControl
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.txtUserKey)
        Me.Controls.Add(Me.txtDefaultKey)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.cmbBaudSet)
        Me.Controls.Add(Me.cmbKeySwitch)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.lblBaudSet)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.cmbConfigurationMode)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.cmbConnectMode)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.cmbRS485Device)
        Me.Controls.Add(Me.Label1)
        Me.Name = "SetOSDPControl"
        Me.Size = New System.Drawing.Size(433, 352)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents cmbRS485Device As System.Windows.Forms.ComboBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents cmbConnectMode As System.Windows.Forms.ComboBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents cmbKeySwitch As System.Windows.Forms.ComboBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtDefaultKey As System.Windows.Forms.TextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents txtUserKey As System.Windows.Forms.TextBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents cmbConfigurationMode As System.Windows.Forms.ComboBox
    Friend WithEvents lblBaudSet As System.Windows.Forms.Label
    Friend WithEvents cmbBaudSet As System.Windows.Forms.ComboBox

End Class
