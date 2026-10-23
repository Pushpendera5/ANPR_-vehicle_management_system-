<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class SetAlarmEmailAddressControl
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
        Me.Label1 = New System.Windows.Forms.Label
        Me.txtSEMACLocation = New System.Windows.Forms.TextBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.txtMailServer = New System.Windows.Forms.TextBox
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label4 = New System.Windows.Forms.Label
        Me.txtReceiver01 = New System.Windows.Forms.TextBox
        Me.txtReceiver02 = New System.Windows.Forms.TextBox
        Me.Label5 = New System.Windows.Forms.Label
        Me.Label6 = New System.Windows.Forms.Label
        Me.txtMailFrom = New System.Windows.Forms.TextBox
        Me.txtPassword = New System.Windows.Forms.TextBox
        Me.chkSMTPAuth = New System.Windows.Forms.CheckBox
        Me.Label7 = New System.Windows.Forms.Label
        Me.txtAccount = New System.Windows.Forms.TextBox
        Me.pnlAuth = New System.Windows.Forms.Panel
        Me.pnlAuth.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(3, 13)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(89, 12)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "SEMAC Location"
        '
        'txtSEMACLocation
        '
        Me.txtSEMACLocation.Location = New System.Drawing.Point(3, 28)
        Me.txtSEMACLocation.Name = "txtSEMACLocation"
        Me.txtSEMACLocation.Size = New System.Drawing.Size(159, 21)
        Me.txtSEMACLocation.TabIndex = 1
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(3, 63)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(71, 12)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "Mail Server"
        '
        'txtMailServer
        '
        Me.txtMailServer.Location = New System.Drawing.Point(3, 78)
        Me.txtMailServer.Name = "txtMailServer"
        Me.txtMailServer.Size = New System.Drawing.Size(159, 21)
        Me.txtMailServer.TabIndex = 1
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(3, 174)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(65, 12)
        Me.Label3.TabIndex = 0
        Me.Label3.Text = "Receiver01"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(3, 224)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(65, 12)
        Me.Label4.TabIndex = 0
        Me.Label4.Text = "Receiver02"
        '
        'txtReceiver01
        '
        Me.txtReceiver01.Location = New System.Drawing.Point(3, 189)
        Me.txtReceiver01.Name = "txtReceiver01"
        Me.txtReceiver01.Size = New System.Drawing.Size(159, 21)
        Me.txtReceiver01.TabIndex = 1
        '
        'txtReceiver02
        '
        Me.txtReceiver02.Location = New System.Drawing.Point(3, 239)
        Me.txtReceiver02.Name = "txtReceiver02"
        Me.txtReceiver02.Size = New System.Drawing.Size(159, 21)
        Me.txtReceiver02.TabIndex = 1
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(3, 116)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(59, 12)
        Me.Label5.TabIndex = 0
        Me.Label5.Text = "Mail From"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(10, 39)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(53, 12)
        Me.Label6.TabIndex = 0
        Me.Label6.Text = "Password"
        '
        'txtMailFrom
        '
        Me.txtMailFrom.Location = New System.Drawing.Point(3, 131)
        Me.txtMailFrom.Name = "txtMailFrom"
        Me.txtMailFrom.Size = New System.Drawing.Size(159, 21)
        Me.txtMailFrom.TabIndex = 1
        '
        'txtPassword
        '
        Me.txtPassword.Location = New System.Drawing.Point(10, 54)
        Me.txtPassword.Name = "txtPassword"
        Me.txtPassword.Size = New System.Drawing.Size(159, 21)
        Me.txtPassword.TabIndex = 1
        '
        'chkSMTPAuth
        '
        Me.chkSMTPAuth.AutoSize = True
        Me.chkSMTPAuth.Location = New System.Drawing.Point(5, 281)
        Me.chkSMTPAuth.Name = "chkSMTPAuth"
        Me.chkSMTPAuth.Size = New System.Drawing.Size(234, 16)
        Me.chkSMTPAuth.TabIndex = 2
        Me.chkSMTPAuth.Text = "SMTP server requires authentication"
        Me.chkSMTPAuth.UseVisualStyleBackColor = True
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(10, 0)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(47, 12)
        Me.Label7.TabIndex = 0
        Me.Label7.Text = "Account"
        '
        'txtAccount
        '
        Me.txtAccount.Location = New System.Drawing.Point(10, 15)
        Me.txtAccount.Name = "txtAccount"
        Me.txtAccount.Size = New System.Drawing.Size(159, 21)
        Me.txtAccount.TabIndex = 1
        '
        'pnlAuth
        '
        Me.pnlAuth.Controls.Add(Me.Label7)
        Me.pnlAuth.Controls.Add(Me.Label6)
        Me.pnlAuth.Controls.Add(Me.txtAccount)
        Me.pnlAuth.Controls.Add(Me.txtPassword)
        Me.pnlAuth.Enabled = False
        Me.pnlAuth.Location = New System.Drawing.Point(6, 303)
        Me.pnlAuth.Name = "pnlAuth"
        Me.pnlAuth.Size = New System.Drawing.Size(182, 87)
        Me.pnlAuth.TabIndex = 3
        '
        'SetAlarmEmailAddressControl
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.pnlAuth)
        Me.Controls.Add(Me.chkSMTPAuth)
        Me.Controls.Add(Me.txtReceiver02)
        Me.Controls.Add(Me.txtMailServer)
        Me.Controls.Add(Me.txtMailFrom)
        Me.Controls.Add(Me.txtReceiver01)
        Me.Controls.Add(Me.txtSEMACLocation)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label1)
        Me.Name = "SetAlarmEmailAddressControl"
        Me.Size = New System.Drawing.Size(247, 406)
        Me.pnlAuth.ResumeLayout(False)
        Me.pnlAuth.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtSEMACLocation As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtMailServer As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtReceiver01 As System.Windows.Forms.TextBox
    Friend WithEvents txtReceiver02 As System.Windows.Forms.TextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents txtMailFrom As System.Windows.Forms.TextBox
    Friend WithEvents txtPassword As System.Windows.Forms.TextBox
    Friend WithEvents chkSMTPAuth As System.Windows.Forms.CheckBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents txtAccount As System.Windows.Forms.TextBox
    Friend WithEvents pnlAuth As System.Windows.Forms.Panel

End Class
