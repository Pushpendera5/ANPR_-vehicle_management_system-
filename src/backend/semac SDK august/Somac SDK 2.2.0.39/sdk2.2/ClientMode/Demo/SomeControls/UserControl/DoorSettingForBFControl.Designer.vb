<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class DoorSettingForBFControl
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
        Me.cmbDoorIndex = New System.Windows.Forms.ComboBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.cmbParameterIndex = New System.Windows.Forms.ComboBox
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label4 = New System.Windows.Forms.Label
        Me.txtParameter02 = New System.Windows.Forms.TextBox
        Me.txtParameter01 = New System.Windows.Forms.TextBox
        Me.Label5 = New System.Windows.Forms.Label
        Me.Label6 = New System.Windows.Forms.Label
        Me.txtParameter04 = New System.Windows.Forms.TextBox
        Me.txtParameter03 = New System.Windows.Forms.TextBox
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(8, 12)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(65, 12)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Door Index"
        '
        'cmbDoorIndex
        '
        Me.cmbDoorIndex.DropDownHeight = 300
        Me.cmbDoorIndex.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbDoorIndex.FormattingEnabled = True
        Me.cmbDoorIndex.IntegralHeight = False
        Me.cmbDoorIndex.Location = New System.Drawing.Point(13, 27)
        Me.cmbDoorIndex.Name = "cmbDoorIndex"
        Me.cmbDoorIndex.Size = New System.Drawing.Size(121, 20)
        Me.cmbDoorIndex.TabIndex = 3
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(8, 65)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(89, 12)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "Parameter Type"
        '
        'cmbParameterIndex
        '
        Me.cmbParameterIndex.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.cmbParameterIndex.DropDownHeight = 300
        Me.cmbParameterIndex.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbParameterIndex.FormattingEnabled = True
        Me.cmbParameterIndex.IntegralHeight = False
        Me.cmbParameterIndex.Location = New System.Drawing.Point(10, 80)
        Me.cmbParameterIndex.Name = "cmbParameterIndex"
        Me.cmbParameterIndex.Size = New System.Drawing.Size(175, 20)
        Me.cmbParameterIndex.TabIndex = 3
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.cmbParameterIndex)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.cmbDoorIndex)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Padding = New System.Windows.Forms.Padding(10, 0, 10, 0)
        Me.Panel1.Size = New System.Drawing.Size(195, 100)
        Me.Panel1.TabIndex = 4
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(8, 174)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(71, 12)
        Me.Label3.TabIndex = 6
        Me.Label3.Text = "Parameter02"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(8, 128)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(71, 12)
        Me.Label4.TabIndex = 7
        Me.Label4.Text = "Parameter01"
        '
        'txtParameter02
        '
        Me.txtParameter02.Location = New System.Drawing.Point(8, 189)
        Me.txtParameter02.Name = "txtParameter02"
        Me.txtParameter02.Size = New System.Drawing.Size(100, 21)
        Me.txtParameter02.TabIndex = 8
        '
        'txtParameter01
        '
        Me.txtParameter01.Location = New System.Drawing.Point(10, 143)
        Me.txtParameter01.Name = "txtParameter01"
        Me.txtParameter01.Size = New System.Drawing.Size(100, 21)
        Me.txtParameter01.TabIndex = 9
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(6, 269)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(71, 12)
        Me.Label5.TabIndex = 6
        Me.Label5.Text = "Parameter04"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(6, 223)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(71, 12)
        Me.Label6.TabIndex = 7
        Me.Label6.Text = "Parameter03"
        '
        'txtParameter04
        '
        Me.txtParameter04.Location = New System.Drawing.Point(6, 284)
        Me.txtParameter04.Name = "txtParameter04"
        Me.txtParameter04.Size = New System.Drawing.Size(100, 21)
        Me.txtParameter04.TabIndex = 8
        '
        'txtParameter03
        '
        Me.txtParameter03.Location = New System.Drawing.Point(8, 238)
        Me.txtParameter03.Name = "txtParameter03"
        Me.txtParameter03.Size = New System.Drawing.Size(100, 21)
        Me.txtParameter03.TabIndex = 9
        '
        'DoorSettingForBFControl
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.txtParameter03)
        Me.Controls.Add(Me.txtParameter04)
        Me.Controls.Add(Me.txtParameter01)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.txtParameter02)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "DoorSettingForBFControl"
        Me.Size = New System.Drawing.Size(195, 320)
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents cmbDoorIndex As System.Windows.Forms.ComboBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents cmbParameterIndex As System.Windows.Forms.ComboBox
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtParameter02 As System.Windows.Forms.TextBox
    Friend WithEvents txtParameter01 As System.Windows.Forms.TextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents txtParameter04 As System.Windows.Forms.TextBox
    Friend WithEvents txtParameter03 As System.Windows.Forms.TextBox

End Class
