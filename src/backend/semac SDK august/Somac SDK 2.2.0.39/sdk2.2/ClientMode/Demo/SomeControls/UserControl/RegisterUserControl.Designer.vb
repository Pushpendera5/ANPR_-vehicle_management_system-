<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class RegisterUserControl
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
        Me.lbl_PersonalPassword = New System.Windows.Forms.Label()
        Me.txt_PersonalPassword = New System.Windows.Forms.TextBox()
        Me.cbo_BypassTimeZoneLevel = New System.Windows.Forms.ComboBox()
        Me.lbl_BypassTimeZoneLevel = New System.Windows.Forms.Label()
        Me.lbl_Name = New System.Windows.Forms.Label()
        Me.dtp_ExpireTo = New System.Windows.Forms.DateTimePicker()
        Me.dtp_ExpireFrom = New System.Windows.Forms.DateTimePicker()
        Me.cbo_UserType = New System.Windows.Forms.ComboBox()
        Me.cbo_Group04 = New System.Windows.Forms.ComboBox()
        Me.txt_Name = New System.Windows.Forms.TextBox()
        Me.cbo_Group03 = New System.Windows.Forms.ComboBox()
        Me.lbl_CardNo = New System.Windows.Forms.Label()
        Me.cbo_Group02 = New System.Windows.Forms.ComboBox()
        Me.cbo_Group01 = New System.Windows.Forms.ComboBox()
        Me.lbl_UserID = New System.Windows.Forms.Label()
        Me.txt_UserID = New System.Windows.Forms.TextBox()
        Me.chk_CheckExpire = New System.Windows.Forms.CheckBox()
        Me.txt_CardNo = New System.Windows.Forms.TextBox()
        Me.chk_UserEnabled = New System.Windows.Forms.CheckBox()
        Me.lbl_UserType = New System.Windows.Forms.Label()
        Me.lbl_Group03 = New System.Windows.Forms.Label()
        Me.lbl_ExpireTo = New System.Windows.Forms.Label()
        Me.lbl_Group02 = New System.Windows.Forms.Label()
        Me.lbl_Group04 = New System.Windows.Forms.Label()
        Me.lbl_Group01 = New System.Windows.Forms.Label()
        Me.lbl_ExpireFrom = New System.Windows.Forms.Label()
        Me.lbl_CheckExpire = New System.Windows.Forms.Label()
        Me.lbl_IsEnabled = New System.Windows.Forms.Label()
        Me.chk_OverWrite = New System.Windows.Forms.CheckBox()
        Me.txt_EmployeeID = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btnReadFP01 = New System.Windows.Forms.Button()
        Me.btnReadFP02 = New System.Windows.Forms.Button()
        Me.cbo_FPSize = New System.Windows.Forms.ComboBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.cbo_TimeZoneID = New System.Windows.Forms.ComboBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.cbo_VerifyMode = New System.Windows.Forms.ComboBox()
        Me.btnReadFace = New System.Windows.Forms.Button()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'lbl_PersonalPassword
        '
        Me.lbl_PersonalPassword.Location = New System.Drawing.Point(4, 261)
        Me.lbl_PersonalPassword.Name = "lbl_PersonalPassword"
        Me.lbl_PersonalPassword.Size = New System.Drawing.Size(125, 12)
        Me.lbl_PersonalPassword.TabIndex = 32
        Me.lbl_PersonalPassword.Text = "Personal Password"
        Me.lbl_PersonalPassword.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'txt_PersonalPassword
        '
        Me.txt_PersonalPassword.Location = New System.Drawing.Point(132, 257)
        Me.txt_PersonalPassword.MaxLength = 8
        Me.txt_PersonalPassword.Name = "txt_PersonalPassword"
        Me.txt_PersonalPassword.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txt_PersonalPassword.Size = New System.Drawing.Size(123, 21)
        Me.txt_PersonalPassword.TabIndex = 50
        '
        'cbo_BypassTimeZoneLevel
        '
        Me.cbo_BypassTimeZoneLevel.DropDownHeight = 300
        Me.cbo_BypassTimeZoneLevel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbo_BypassTimeZoneLevel.FormattingEnabled = True
        Me.cbo_BypassTimeZoneLevel.IntegralHeight = False
        Me.cbo_BypassTimeZoneLevel.Location = New System.Drawing.Point(132, 137)
        Me.cbo_BypassTimeZoneLevel.Name = "cbo_BypassTimeZoneLevel"
        Me.cbo_BypassTimeZoneLevel.Size = New System.Drawing.Size(123, 20)
        Me.cbo_BypassTimeZoneLevel.TabIndex = 42
        '
        'lbl_BypassTimeZoneLevel
        '
        Me.lbl_BypassTimeZoneLevel.Location = New System.Drawing.Point(4, 141)
        Me.lbl_BypassTimeZoneLevel.Name = "lbl_BypassTimeZoneLevel"
        Me.lbl_BypassTimeZoneLevel.Size = New System.Drawing.Size(125, 12)
        Me.lbl_BypassTimeZoneLevel.TabIndex = 31
        Me.lbl_BypassTimeZoneLevel.Text = "BypassTimeZoneLevel"
        Me.lbl_BypassTimeZoneLevel.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lbl_Name
        '
        Me.lbl_Name.Location = New System.Drawing.Point(4, 88)
        Me.lbl_Name.Name = "lbl_Name"
        Me.lbl_Name.Size = New System.Drawing.Size(125, 12)
        Me.lbl_Name.TabIndex = 20
        Me.lbl_Name.Text = "Name"
        Me.lbl_Name.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'dtp_ExpireTo
        '
        Me.dtp_ExpireTo.CustomFormat = "yyyy-MM-dd HH:mm"
        Me.dtp_ExpireTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtp_ExpireTo.Location = New System.Drawing.Point(132, 230)
        Me.dtp_ExpireTo.Name = "dtp_ExpireTo"
        Me.dtp_ExpireTo.ShowUpDown = True
        Me.dtp_ExpireTo.Size = New System.Drawing.Size(123, 21)
        Me.dtp_ExpireTo.TabIndex = 49
        '
        'dtp_ExpireFrom
        '
        Me.dtp_ExpireFrom.CustomFormat = "yyyy-MM-dd HH:mm"
        Me.dtp_ExpireFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtp_ExpireFrom.Location = New System.Drawing.Point(132, 203)
        Me.dtp_ExpireFrom.Name = "dtp_ExpireFrom"
        Me.dtp_ExpireFrom.ShowUpDown = True
        Me.dtp_ExpireFrom.Size = New System.Drawing.Size(123, 21)
        Me.dtp_ExpireFrom.TabIndex = 48
        '
        'cbo_UserType
        '
        Me.cbo_UserType.DropDownHeight = 300
        Me.cbo_UserType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbo_UserType.FormattingEnabled = True
        Me.cbo_UserType.IntegralHeight = False
        Me.cbo_UserType.Items.AddRange(New Object() {"Normal User", "Administrator", "Visitor", "Guard Touring", "Defense Card"})
        Me.cbo_UserType.Location = New System.Drawing.Point(132, 111)
        Me.cbo_UserType.Name = "cbo_UserType"
        Me.cbo_UserType.Size = New System.Drawing.Size(123, 20)
        Me.cbo_UserType.TabIndex = 41
        '
        'cbo_Group04
        '
        Me.cbo_Group04.DropDownHeight = 300
        Me.cbo_Group04.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbo_Group04.FormattingEnabled = True
        Me.cbo_Group04.IntegralHeight = False
        Me.cbo_Group04.Location = New System.Drawing.Point(132, 362)
        Me.cbo_Group04.Name = "cbo_Group04"
        Me.cbo_Group04.Size = New System.Drawing.Size(123, 20)
        Me.cbo_Group04.TabIndex = 55
        '
        'txt_Name
        '
        Me.txt_Name.Location = New System.Drawing.Point(132, 84)
        Me.txt_Name.MaxLength = 15
        Me.txt_Name.Name = "txt_Name"
        Me.txt_Name.Size = New System.Drawing.Size(123, 21)
        Me.txt_Name.TabIndex = 38
        '
        'cbo_Group03
        '
        Me.cbo_Group03.DropDownHeight = 300
        Me.cbo_Group03.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbo_Group03.FormattingEnabled = True
        Me.cbo_Group03.IntegralHeight = False
        Me.cbo_Group03.Location = New System.Drawing.Point(132, 336)
        Me.cbo_Group03.Name = "cbo_Group03"
        Me.cbo_Group03.Size = New System.Drawing.Size(123, 20)
        Me.cbo_Group03.TabIndex = 54
        '
        'lbl_CardNo
        '
        Me.lbl_CardNo.Location = New System.Drawing.Point(4, 62)
        Me.lbl_CardNo.Name = "lbl_CardNo"
        Me.lbl_CardNo.Size = New System.Drawing.Size(125, 12)
        Me.lbl_CardNo.TabIndex = 22
        Me.lbl_CardNo.Text = "CardNo"
        Me.lbl_CardNo.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'cbo_Group02
        '
        Me.cbo_Group02.DropDownHeight = 300
        Me.cbo_Group02.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbo_Group02.FormattingEnabled = True
        Me.cbo_Group02.IntegralHeight = False
        Me.cbo_Group02.Location = New System.Drawing.Point(132, 310)
        Me.cbo_Group02.Name = "cbo_Group02"
        Me.cbo_Group02.Size = New System.Drawing.Size(123, 20)
        Me.cbo_Group02.TabIndex = 53
        '
        'cbo_Group01
        '
        Me.cbo_Group01.DropDownHeight = 300
        Me.cbo_Group01.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbo_Group01.FormattingEnabled = True
        Me.cbo_Group01.IntegralHeight = False
        Me.cbo_Group01.Location = New System.Drawing.Point(132, 284)
        Me.cbo_Group01.Name = "cbo_Group01"
        Me.cbo_Group01.Size = New System.Drawing.Size(123, 20)
        Me.cbo_Group01.TabIndex = 52
        '
        'lbl_UserID
        '
        Me.lbl_UserID.Location = New System.Drawing.Point(4, 7)
        Me.lbl_UserID.Name = "lbl_UserID"
        Me.lbl_UserID.Size = New System.Drawing.Size(125, 12)
        Me.lbl_UserID.TabIndex = 21
        Me.lbl_UserID.Text = "UserID"
        Me.lbl_UserID.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'txt_UserID
        '
        Me.txt_UserID.Location = New System.Drawing.Point(132, 3)
        Me.txt_UserID.Name = "txt_UserID"
        Me.txt_UserID.Size = New System.Drawing.Size(123, 21)
        Me.txt_UserID.TabIndex = 23
        '
        'chk_CheckExpire
        '
        Me.chk_CheckExpire.AutoSize = True
        Me.chk_CheckExpire.Location = New System.Drawing.Point(132, 183)
        Me.chk_CheckExpire.Name = "chk_CheckExpire"
        Me.chk_CheckExpire.Size = New System.Drawing.Size(15, 14)
        Me.chk_CheckExpire.TabIndex = 47
        Me.chk_CheckExpire.UseVisualStyleBackColor = True
        '
        'txt_CardNo
        '
        Me.txt_CardNo.Location = New System.Drawing.Point(132, 57)
        Me.txt_CardNo.Name = "txt_CardNo"
        Me.txt_CardNo.Size = New System.Drawing.Size(123, 21)
        Me.txt_CardNo.TabIndex = 26
        '
        'chk_UserEnabled
        '
        Me.chk_UserEnabled.AutoSize = True
        Me.chk_UserEnabled.Location = New System.Drawing.Point(132, 163)
        Me.chk_UserEnabled.Name = "chk_UserEnabled"
        Me.chk_UserEnabled.Size = New System.Drawing.Size(15, 14)
        Me.chk_UserEnabled.TabIndex = 44
        Me.chk_UserEnabled.UseVisualStyleBackColor = True
        '
        'lbl_UserType
        '
        Me.lbl_UserType.Location = New System.Drawing.Point(4, 115)
        Me.lbl_UserType.Name = "lbl_UserType"
        Me.lbl_UserType.Size = New System.Drawing.Size(125, 12)
        Me.lbl_UserType.TabIndex = 34
        Me.lbl_UserType.Text = "UserType"
        Me.lbl_UserType.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lbl_Group03
        '
        Me.lbl_Group03.Location = New System.Drawing.Point(4, 341)
        Me.lbl_Group03.Name = "lbl_Group03"
        Me.lbl_Group03.Size = New System.Drawing.Size(125, 12)
        Me.lbl_Group03.TabIndex = 28
        Me.lbl_Group03.Text = "Group03"
        Me.lbl_Group03.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lbl_ExpireTo
        '
        Me.lbl_ExpireTo.Location = New System.Drawing.Point(9, 235)
        Me.lbl_ExpireTo.Name = "lbl_ExpireTo"
        Me.lbl_ExpireTo.Size = New System.Drawing.Size(120, 12)
        Me.lbl_ExpireTo.TabIndex = 29
        Me.lbl_ExpireTo.Text = "ExpireTo"
        Me.lbl_ExpireTo.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lbl_Group02
        '
        Me.lbl_Group02.Location = New System.Drawing.Point(10, 315)
        Me.lbl_Group02.Name = "lbl_Group02"
        Me.lbl_Group02.Size = New System.Drawing.Size(120, 12)
        Me.lbl_Group02.TabIndex = 27
        Me.lbl_Group02.Text = "Group02"
        Me.lbl_Group02.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lbl_Group04
        '
        Me.lbl_Group04.Location = New System.Drawing.Point(10, 367)
        Me.lbl_Group04.Name = "lbl_Group04"
        Me.lbl_Group04.Size = New System.Drawing.Size(120, 12)
        Me.lbl_Group04.TabIndex = 25
        Me.lbl_Group04.Text = "Group04"
        Me.lbl_Group04.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lbl_Group01
        '
        Me.lbl_Group01.Location = New System.Drawing.Point(4, 290)
        Me.lbl_Group01.Name = "lbl_Group01"
        Me.lbl_Group01.Size = New System.Drawing.Size(125, 12)
        Me.lbl_Group01.TabIndex = 36
        Me.lbl_Group01.Text = "Group01"
        Me.lbl_Group01.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lbl_ExpireFrom
        '
        Me.lbl_ExpireFrom.Location = New System.Drawing.Point(4, 208)
        Me.lbl_ExpireFrom.Name = "lbl_ExpireFrom"
        Me.lbl_ExpireFrom.Size = New System.Drawing.Size(125, 12)
        Me.lbl_ExpireFrom.TabIndex = 35
        Me.lbl_ExpireFrom.Text = "ExpireFrom"
        Me.lbl_ExpireFrom.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lbl_CheckExpire
        '
        Me.lbl_CheckExpire.Location = New System.Drawing.Point(4, 185)
        Me.lbl_CheckExpire.Name = "lbl_CheckExpire"
        Me.lbl_CheckExpire.Size = New System.Drawing.Size(125, 12)
        Me.lbl_CheckExpire.TabIndex = 24
        Me.lbl_CheckExpire.Text = "CheckExpire"
        Me.lbl_CheckExpire.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lbl_IsEnabled
        '
        Me.lbl_IsEnabled.Location = New System.Drawing.Point(4, 164)
        Me.lbl_IsEnabled.Name = "lbl_IsEnabled"
        Me.lbl_IsEnabled.Size = New System.Drawing.Size(125, 12)
        Me.lbl_IsEnabled.TabIndex = 30
        Me.lbl_IsEnabled.Text = "IsEnabled"
        Me.lbl_IsEnabled.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'chk_OverWrite
        '
        Me.chk_OverWrite.AutoSize = True
        Me.chk_OverWrite.Location = New System.Drawing.Point(12, 414)
        Me.chk_OverWrite.Name = "chk_OverWrite"
        Me.chk_OverWrite.Size = New System.Drawing.Size(210, 16)
        Me.chk_OverWrite.TabIndex = 56
        Me.chk_OverWrite.Text = "If UserID existed,overwrite it."
        Me.chk_OverWrite.UseVisualStyleBackColor = True
        '
        'txt_EmployeeID
        '
        Me.txt_EmployeeID.Location = New System.Drawing.Point(132, 30)
        Me.txt_EmployeeID.MaxLength = 10
        Me.txt_EmployeeID.Name = "txt_EmployeeID"
        Me.txt_EmployeeID.Size = New System.Drawing.Size(123, 21)
        Me.txt_EmployeeID.TabIndex = 26
        '
        'Label1
        '
        Me.Label1.Location = New System.Drawing.Point(4, 35)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(125, 12)
        Me.Label1.TabIndex = 22
        Me.Label1.Text = "EmployeeID"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'btnReadFP01
        '
        Me.btnReadFP01.Location = New System.Drawing.Point(12, 20)
        Me.btnReadFP01.Name = "btnReadFP01"
        Me.btnReadFP01.Size = New System.Drawing.Size(184, 23)
        Me.btnReadFP01.TabIndex = 57
        Me.btnReadFP01.Text = "Read FP01 From BF Teminal"
        Me.btnReadFP01.UseVisualStyleBackColor = True
        '
        'btnReadFP02
        '
        Me.btnReadFP02.Location = New System.Drawing.Point(12, 49)
        Me.btnReadFP02.Name = "btnReadFP02"
        Me.btnReadFP02.Size = New System.Drawing.Size(184, 23)
        Me.btnReadFP02.TabIndex = 57
        Me.btnReadFP02.Text = "Read FP02 From BF Teminal"
        Me.btnReadFP02.UseVisualStyleBackColor = True
        '
        'cbo_FPSize
        '
        Me.cbo_FPSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbo_FPSize.FormattingEnabled = True
        Me.cbo_FPSize.Items.AddRange(New Object() {"384", "352", "1536", "536", "498"})
        Me.cbo_FPSize.Location = New System.Drawing.Point(132, 388)
        Me.cbo_FPSize.Name = "cbo_FPSize"
        Me.cbo_FPSize.Size = New System.Drawing.Size(123, 20)
        Me.cbo_FPSize.TabIndex = 58
        '
        'Label2
        '
        Me.Label2.Location = New System.Drawing.Point(9, 394)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(120, 12)
        Me.Label2.TabIndex = 25
        Me.Label2.Text = "Fingerprint Size"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.btnReadFP01)
        Me.GroupBox1.Controls.Add(Me.btnReadFace)
        Me.GroupBox1.Controls.Add(Me.btnReadFP02)
        Me.GroupBox1.Location = New System.Drawing.Point(59, 436)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(207, 101)
        Me.GroupBox1.TabIndex = 59
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Not neccessary"
        '
        'Label3
        '
        Me.Label3.Location = New System.Drawing.Point(4, 548)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(125, 12)
        Me.Label3.TabIndex = 36
        Me.Label3.Text = "TimeZoneID"
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'cbo_TimeZoneID
        '
        Me.cbo_TimeZoneID.DropDownHeight = 300
        Me.cbo_TimeZoneID.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbo_TimeZoneID.FormattingEnabled = True
        Me.cbo_TimeZoneID.IntegralHeight = False
        Me.cbo_TimeZoneID.Location = New System.Drawing.Point(132, 543)
        Me.cbo_TimeZoneID.Name = "cbo_TimeZoneID"
        Me.cbo_TimeZoneID.Size = New System.Drawing.Size(123, 20)
        Me.cbo_TimeZoneID.TabIndex = 52
        '
        'Label4
        '
        Me.Label4.Location = New System.Drawing.Point(4, 574)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(125, 12)
        Me.Label4.TabIndex = 36
        Me.Label4.Text = "VerifyMode"
        Me.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'cbo_VerifyMode
        '
        Me.cbo_VerifyMode.DropDownHeight = 300
        Me.cbo_VerifyMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbo_VerifyMode.FormattingEnabled = True
        Me.cbo_VerifyMode.IntegralHeight = False
        Me.cbo_VerifyMode.Location = New System.Drawing.Point(132, 569)
        Me.cbo_VerifyMode.Name = "cbo_VerifyMode"
        Me.cbo_VerifyMode.Size = New System.Drawing.Size(123, 20)
        Me.cbo_VerifyMode.TabIndex = 52
        '
        'btnReadFace
        '
        Me.btnReadFace.Location = New System.Drawing.Point(12, 78)
        Me.btnReadFace.Name = "btnReadFace"
        Me.btnReadFace.Size = New System.Drawing.Size(184, 23)
        Me.btnReadFace.TabIndex = 57
        Me.btnReadFace.Text = "Read Face From Face Teminal"
        Me.btnReadFace.UseVisualStyleBackColor = True
        '
        'RegisterUserControl
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.cbo_FPSize)
        Me.Controls.Add(Me.chk_OverWrite)
        Me.Controls.Add(Me.lbl_PersonalPassword)
        Me.Controls.Add(Me.txt_PersonalPassword)
        Me.Controls.Add(Me.cbo_BypassTimeZoneLevel)
        Me.Controls.Add(Me.lbl_BypassTimeZoneLevel)
        Me.Controls.Add(Me.lbl_Name)
        Me.Controls.Add(Me.dtp_ExpireTo)
        Me.Controls.Add(Me.dtp_ExpireFrom)
        Me.Controls.Add(Me.cbo_UserType)
        Me.Controls.Add(Me.cbo_Group04)
        Me.Controls.Add(Me.txt_Name)
        Me.Controls.Add(Me.cbo_Group03)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.lbl_CardNo)
        Me.Controls.Add(Me.cbo_Group02)
        Me.Controls.Add(Me.cbo_VerifyMode)
        Me.Controls.Add(Me.cbo_TimeZoneID)
        Me.Controls.Add(Me.cbo_Group01)
        Me.Controls.Add(Me.lbl_UserID)
        Me.Controls.Add(Me.txt_UserID)
        Me.Controls.Add(Me.chk_CheckExpire)
        Me.Controls.Add(Me.txt_EmployeeID)
        Me.Controls.Add(Me.txt_CardNo)
        Me.Controls.Add(Me.chk_UserEnabled)
        Me.Controls.Add(Me.lbl_UserType)
        Me.Controls.Add(Me.lbl_Group03)
        Me.Controls.Add(Me.lbl_ExpireTo)
        Me.Controls.Add(Me.lbl_Group02)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.lbl_Group04)
        Me.Controls.Add(Me.lbl_Group01)
        Me.Controls.Add(Me.lbl_ExpireFrom)
        Me.Controls.Add(Me.lbl_CheckExpire)
        Me.Controls.Add(Me.lbl_IsEnabled)
        Me.Name = "RegisterUserControl"
        Me.Size = New System.Drawing.Size(269, 613)
        Me.GroupBox1.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lbl_PersonalPassword As System.Windows.Forms.Label
    Friend WithEvents txt_PersonalPassword As System.Windows.Forms.TextBox
    Friend WithEvents cbo_BypassTimeZoneLevel As System.Windows.Forms.ComboBox
    Friend WithEvents lbl_BypassTimeZoneLevel As System.Windows.Forms.Label
    Friend WithEvents lbl_Name As System.Windows.Forms.Label
    Friend WithEvents dtp_ExpireTo As System.Windows.Forms.DateTimePicker
    Friend WithEvents dtp_ExpireFrom As System.Windows.Forms.DateTimePicker
    Friend WithEvents cbo_UserType As System.Windows.Forms.ComboBox
    Friend WithEvents cbo_Group04 As System.Windows.Forms.ComboBox
    Friend WithEvents txt_Name As System.Windows.Forms.TextBox
    Friend WithEvents cbo_Group03 As System.Windows.Forms.ComboBox
    Friend WithEvents lbl_CardNo As System.Windows.Forms.Label
    Friend WithEvents cbo_Group02 As System.Windows.Forms.ComboBox
    Friend WithEvents cbo_Group01 As System.Windows.Forms.ComboBox
    Friend WithEvents lbl_UserID As System.Windows.Forms.Label
    Friend WithEvents txt_UserID As System.Windows.Forms.TextBox
    Friend WithEvents chk_CheckExpire As System.Windows.Forms.CheckBox
    Friend WithEvents txt_CardNo As System.Windows.Forms.TextBox
    Friend WithEvents chk_UserEnabled As System.Windows.Forms.CheckBox
    Friend WithEvents lbl_UserType As System.Windows.Forms.Label
    Friend WithEvents lbl_Group03 As System.Windows.Forms.Label
    Friend WithEvents lbl_ExpireTo As System.Windows.Forms.Label
    Friend WithEvents lbl_Group02 As System.Windows.Forms.Label
    Friend WithEvents lbl_Group04 As System.Windows.Forms.Label
    Friend WithEvents lbl_Group01 As System.Windows.Forms.Label
    Friend WithEvents lbl_ExpireFrom As System.Windows.Forms.Label
    Friend WithEvents lbl_CheckExpire As System.Windows.Forms.Label
    Friend WithEvents lbl_IsEnabled As System.Windows.Forms.Label
    Friend WithEvents chk_OverWrite As System.Windows.Forms.CheckBox
    Friend WithEvents txt_EmployeeID As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents btnReadFP01 As System.Windows.Forms.Button
    Friend WithEvents btnReadFP02 As System.Windows.Forms.Button
    Friend WithEvents cbo_FPSize As System.Windows.Forms.ComboBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents cbo_TimeZoneID As System.Windows.Forms.ComboBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents cbo_VerifyMode As System.Windows.Forms.ComboBox
    Friend WithEvents btnReadFace As System.Windows.Forms.Button

End Class
