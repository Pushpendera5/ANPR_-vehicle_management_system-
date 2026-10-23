<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class PulseOpenDoorControl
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
        Me.lstDoorNo = New System.Windows.Forms.ListBox
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(19, 18)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(71, 12)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Select Door"
        '
        'lstDoorNo
        '
        Me.lstDoorNo.FormattingEnabled = True
        Me.lstDoorNo.ItemHeight = 12
        Me.lstDoorNo.Location = New System.Drawing.Point(21, 33)
        Me.lstDoorNo.Name = "lstDoorNo"
        Me.lstDoorNo.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended
        Me.lstDoorNo.Size = New System.Drawing.Size(142, 112)
        Me.lstDoorNo.TabIndex = 2
        '
        'PulseOpenDoorControl
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.lstDoorNo)
        Me.Controls.Add(Me.Label1)
        Me.Name = "PulseOpenDoorControl"
        Me.Size = New System.Drawing.Size(183, 172)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents lstDoorNo As System.Windows.Forms.ListBox

End Class
