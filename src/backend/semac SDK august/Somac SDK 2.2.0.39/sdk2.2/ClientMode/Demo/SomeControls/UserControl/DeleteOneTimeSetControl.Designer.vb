<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class DeleteOneTimeSetControl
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
        Me.cmbTimeSetIndex = New System.Windows.Forms.ComboBox
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(13, 14)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(83, 12)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "TimeSet Index"
        '
        'cmbTimeSetIndex
        '
        Me.cmbTimeSetIndex.DropDownHeight = 300
        Me.cmbTimeSetIndex.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbTimeSetIndex.FormattingEnabled = True
        Me.cmbTimeSetIndex.IntegralHeight = False
        Me.cmbTimeSetIndex.Location = New System.Drawing.Point(15, 29)
        Me.cmbTimeSetIndex.Name = "cmbTimeSetIndex"
        Me.cmbTimeSetIndex.Size = New System.Drawing.Size(121, 20)
        Me.cmbTimeSetIndex.TabIndex = 3
        '
        'DeleteOneTimeSetControl
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.cmbTimeSetIndex)
        Me.Controls.Add(Me.Label1)
        Me.Name = "DeleteOneTimeSetControl"
        Me.Size = New System.Drawing.Size(150, 108)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents cmbTimeSetIndex As System.Windows.Forms.ComboBox

End Class
