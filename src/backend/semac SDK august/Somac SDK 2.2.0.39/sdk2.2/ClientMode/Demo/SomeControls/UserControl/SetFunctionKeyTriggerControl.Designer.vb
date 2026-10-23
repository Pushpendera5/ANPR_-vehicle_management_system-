<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class SetFunctionKeyTriggerControl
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
        Me.cmbN1 = New System.Windows.Forms.ComboBox
        Me.cmbF = New System.Windows.Forms.ComboBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.lblFunctionKey = New System.Windows.Forms.Label
        Me.dtpEndTime = New System.Windows.Forms.DateTimePicker
        Me.dtpStartTime = New System.Windows.Forms.DateTimePicker
        Me.Label3 = New System.Windows.Forms.Label
        Me.lblEndTime = New System.Windows.Forms.Label
        Me.lblStartTime = New System.Windows.Forms.Label
        Me.SuspendLayout()
        '
        'cmbN1
        '
        Me.cmbN1.DropDownHeight = 300
        Me.cmbN1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbN1.FormattingEnabled = True
        Me.cmbN1.IntegralHeight = False
        Me.cmbN1.Location = New System.Drawing.Point(119, 46)
        Me.cmbN1.Name = "cmbN1"
        Me.cmbN1.Size = New System.Drawing.Size(63, 20)
        Me.cmbN1.TabIndex = 7
        '
        'cmbF
        '
        Me.cmbF.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbF.FormattingEnabled = True
        Me.cmbF.Location = New System.Drawing.Point(28, 46)
        Me.cmbF.Name = "cmbF"
        Me.cmbF.Size = New System.Drawing.Size(58, 20)
        Me.cmbF.TabIndex = 3
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(97, 49)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(11, 12)
        Me.Label2.TabIndex = 8
        Me.Label2.Text = "+"
        '
        'lblFunctionKey
        '
        Me.lblFunctionKey.AutoSize = True
        Me.lblFunctionKey.BackColor = System.Drawing.Color.Transparent
        Me.lblFunctionKey.Location = New System.Drawing.Point(26, 31)
        Me.lblFunctionKey.Name = "lblFunctionKey"
        Me.lblFunctionKey.Size = New System.Drawing.Size(65, 12)
        Me.lblFunctionKey.TabIndex = 6
        Me.lblFunctionKey.Text = "FuncionKey"
        '
        'dtpEndTime
        '
        Me.dtpEndTime.CustomFormat = "HH:mm"
        Me.dtpEndTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpEndTime.Location = New System.Drawing.Point(119, 105)
        Me.dtpEndTime.Name = "dtpEndTime"
        Me.dtpEndTime.ShowUpDown = True
        Me.dtpEndTime.Size = New System.Drawing.Size(63, 21)
        Me.dtpEndTime.TabIndex = 13
        '
        'dtpStartTime
        '
        Me.dtpStartTime.CustomFormat = "HH:mm"
        Me.dtpStartTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpStartTime.Location = New System.Drawing.Point(28, 105)
        Me.dtpStartTime.Name = "dtpStartTime"
        Me.dtpStartTime.ShowUpDown = True
        Me.dtpStartTime.Size = New System.Drawing.Size(58, 21)
        Me.dtpStartTime.TabIndex = 12
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.Location = New System.Drawing.Point(97, 114)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(11, 12)
        Me.Label3.TabIndex = 11
        Me.Label3.Text = "~"
        '
        'lblEndTime
        '
        Me.lblEndTime.AutoSize = True
        Me.lblEndTime.BackColor = System.Drawing.Color.Transparent
        Me.lblEndTime.Location = New System.Drawing.Point(116, 88)
        Me.lblEndTime.Name = "lblEndTime"
        Me.lblEndTime.Size = New System.Drawing.Size(47, 12)
        Me.lblEndTime.TabIndex = 10
        Me.lblEndTime.Text = "EntTime"
        '
        'lblStartTime
        '
        Me.lblStartTime.AutoSize = True
        Me.lblStartTime.BackColor = System.Drawing.Color.Transparent
        Me.lblStartTime.Location = New System.Drawing.Point(26, 88)
        Me.lblStartTime.Name = "lblStartTime"
        Me.lblStartTime.Size = New System.Drawing.Size(59, 12)
        Me.lblStartTime.TabIndex = 9
        Me.lblStartTime.Text = "StartTime"
        '
        'SetFunctionKeyTriggerControl
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.dtpEndTime)
        Me.Controls.Add(Me.dtpStartTime)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.lblEndTime)
        Me.Controls.Add(Me.lblStartTime)
        Me.Controls.Add(Me.cmbN1)
        Me.Controls.Add(Me.cmbF)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.lblFunctionKey)
        Me.Name = "SetFunctionKeyTriggerControl"
        Me.Size = New System.Drawing.Size(211, 190)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents cmbN1 As System.Windows.Forms.ComboBox
    Friend WithEvents cmbF As System.Windows.Forms.ComboBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents lblFunctionKey As System.Windows.Forms.Label
    Friend WithEvents dtpEndTime As System.Windows.Forms.DateTimePicker
    Friend WithEvents dtpStartTime As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents lblEndTime As System.Windows.Forms.Label
    Friend WithEvents lblStartTime As System.Windows.Forms.Label

End Class
