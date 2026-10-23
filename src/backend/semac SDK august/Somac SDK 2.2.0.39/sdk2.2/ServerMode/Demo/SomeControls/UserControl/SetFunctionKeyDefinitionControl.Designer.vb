<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class SetFunctionKeyDefinitionControl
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
        Me.txtDefine = New System.Windows.Forms.TextBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.lblDefine = New System.Windows.Forms.Label
        Me.lblFunctionKey = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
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
        'txtDefine
        '
        Me.txtDefine.Location = New System.Drawing.Point(28, 104)
        Me.txtDefine.MaxLength = 15
        Me.txtDefine.Name = "txtDefine"
        Me.txtDefine.Size = New System.Drawing.Size(154, 21)
        Me.txtDefine.TabIndex = 9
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
        'lblDefine
        '
        Me.lblDefine.AutoSize = True
        Me.lblDefine.BackColor = System.Drawing.Color.Transparent
        Me.lblDefine.Location = New System.Drawing.Point(26, 89)
        Me.lblDefine.Name = "lblDefine"
        Me.lblDefine.Size = New System.Drawing.Size(41, 12)
        Me.lblDefine.TabIndex = 5
        Me.lblDefine.Text = "Define"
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
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(188, 107)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(11, 12)
        Me.Label1.TabIndex = 10
        Me.Label1.Text = "*"
        '
        'SetFunctionKeyDefinitionControl
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.cmbN1)
        Me.Controls.Add(Me.cmbF)
        Me.Controls.Add(Me.txtDefine)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.lblDefine)
        Me.Controls.Add(Me.lblFunctionKey)
        Me.Name = "SetFunctionKeyDefinitionControl"
        Me.Size = New System.Drawing.Size(211, 190)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents cmbN1 As System.Windows.Forms.ComboBox
    Friend WithEvents cmbF As System.Windows.Forms.ComboBox
    Friend WithEvents txtDefine As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents lblDefine As System.Windows.Forms.Label
    Friend WithEvents lblFunctionKey As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label

End Class
