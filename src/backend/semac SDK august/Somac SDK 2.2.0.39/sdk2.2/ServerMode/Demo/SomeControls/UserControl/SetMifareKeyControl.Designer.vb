<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class SetMifareKeyControl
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
        Me.cmbKeyType = New System.Windows.Forms.ComboBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.cmbIDBlock = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.cmbIDStartPosition = New System.Windows.Forms.ComboBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtKeyA = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtKeyB = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.cmbIDMode = New System.Windows.Forms.ComboBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.cmbIDLength = New System.Windows.Forms.ComboBox()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(19, 136)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(53, 12)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Key Type"
        '
        'cmbKeyType
        '
        Me.cmbKeyType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbKeyType.FormattingEnabled = True
        Me.cmbKeyType.Items.AddRange(New Object() {"Key A", "Key B"})
        Me.cmbKeyType.Location = New System.Drawing.Point(21, 151)
        Me.cmbKeyType.Name = "cmbKeyType"
        Me.cmbKeyType.Size = New System.Drawing.Size(88, 20)
        Me.cmbKeyType.TabIndex = 1
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(19, 193)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(53, 12)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "ID Block"
        '
        'cmbIDBlock
        '
        Me.cmbIDBlock.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbIDBlock.FormattingEnabled = True
        Me.cmbIDBlock.Location = New System.Drawing.Point(21, 208)
        Me.cmbIDBlock.Name = "cmbIDBlock"
        Me.cmbIDBlock.Size = New System.Drawing.Size(88, 20)
        Me.cmbIDBlock.TabIndex = 1
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(19, 244)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(107, 12)
        Me.Label3.TabIndex = 0
        Me.Label3.Text = "ID Start Position"
        '
        'cmbIDStartPosition
        '
        Me.cmbIDStartPosition.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbIDStartPosition.FormattingEnabled = True
        Me.cmbIDStartPosition.Location = New System.Drawing.Point(21, 259)
        Me.cmbIDStartPosition.Name = "cmbIDStartPosition"
        Me.cmbIDStartPosition.Size = New System.Drawing.Size(88, 20)
        Me.cmbIDStartPosition.TabIndex = 1
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(19, 19)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(125, 12)
        Me.Label4.TabIndex = 0
        Me.Label4.Text = "Key A(length=12,hex)"
        '
        'txtKeyA
        '
        Me.txtKeyA.Location = New System.Drawing.Point(21, 34)
        Me.txtKeyA.MaxLength = 12
        Me.txtKeyA.Name = "txtKeyA"
        Me.txtKeyA.Size = New System.Drawing.Size(161, 21)
        Me.txtKeyA.TabIndex = 2
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(19, 71)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(125, 12)
        Me.Label5.TabIndex = 0
        Me.Label5.Text = "Key B(length=12,hex)"
        '
        'txtKeyB
        '
        Me.txtKeyB.Location = New System.Drawing.Point(21, 86)
        Me.txtKeyB.MaxLength = 12
        Me.txtKeyB.Name = "txtKeyB"
        Me.txtKeyB.Size = New System.Drawing.Size(161, 21)
        Me.txtKeyB.TabIndex = 2
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(19, 295)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(47, 12)
        Me.Label6.TabIndex = 0
        Me.Label6.Text = "ID Mode"
        '
        'cmbIDMode
        '
        Me.cmbIDMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbIDMode.FormattingEnabled = True
        Me.cmbIDMode.Items.AddRange(New Object() {"Hex", "Text"})
        Me.cmbIDMode.Location = New System.Drawing.Point(21, 310)
        Me.cmbIDMode.Name = "cmbIDMode"
        Me.cmbIDMode.Size = New System.Drawing.Size(88, 20)
        Me.cmbIDMode.TabIndex = 1
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(19, 345)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(59, 12)
        Me.Label7.TabIndex = 0
        Me.Label7.Text = "ID Length"
        '
        'cmbIDLength
        '
        Me.cmbIDLength.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbIDLength.FormattingEnabled = True
        Me.cmbIDLength.Location = New System.Drawing.Point(21, 360)
        Me.cmbIDLength.Name = "cmbIDLength"
        Me.cmbIDLength.Size = New System.Drawing.Size(88, 20)
        Me.cmbIDLength.TabIndex = 1
        '
        'SetMifareKeyControl
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.txtKeyB)
        Me.Controls.Add(Me.txtKeyA)
        Me.Controls.Add(Me.cmbIDLength)
        Me.Controls.Add(Me.cmbIDMode)
        Me.Controls.Add(Me.cmbIDStartPosition)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.cmbIDBlock)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.cmbKeyType)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label1)
        Me.Name = "SetMifareKeyControl"
        Me.Size = New System.Drawing.Size(217, 439)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents cmbKeyType As System.Windows.Forms.ComboBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents cmbIDBlock As System.Windows.Forms.ComboBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents cmbIDStartPosition As System.Windows.Forms.ComboBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtKeyA As System.Windows.Forms.TextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents txtKeyB As System.Windows.Forms.TextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents cmbIDMode As System.Windows.Forms.ComboBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents cmbIDLength As System.Windows.Forms.ComboBox

End Class
