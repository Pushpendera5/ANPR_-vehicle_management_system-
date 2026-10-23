<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class GetAdminCommonPasswordControl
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
        Me.radAdmin = New System.Windows.Forms.RadioButton
        Me.radCommon = New System.Windows.Forms.RadioButton
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(6, 12)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(83, 12)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Password Type"
        '
        'radAdmin
        '
        Me.radAdmin.AutoSize = True
        Me.radAdmin.Location = New System.Drawing.Point(24, 36)
        Me.radAdmin.Name = "radAdmin"
        Me.radAdmin.Size = New System.Drawing.Size(101, 16)
        Me.radAdmin.TabIndex = 2
        Me.radAdmin.TabStop = True
        Me.radAdmin.Text = "Administrator"
        Me.radAdmin.UseVisualStyleBackColor = True
        '
        'radCommon
        '
        Me.radCommon.AutoSize = True
        Me.radCommon.Location = New System.Drawing.Point(24, 58)
        Me.radCommon.Name = "radCommon"
        Me.radCommon.Size = New System.Drawing.Size(59, 16)
        Me.radCommon.TabIndex = 3
        Me.radCommon.TabStop = True
        Me.radCommon.Text = "Common"
        Me.radCommon.UseVisualStyleBackColor = True
        '
        'GetAdminCommonPasswordControl
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.radCommon)
        Me.Controls.Add(Me.radAdmin)
        Me.Controls.Add(Me.Label1)
        Me.Name = "GetAdminCommonPasswordControl"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents radAdmin As System.Windows.Forms.RadioButton
    Friend WithEvents radCommon As System.Windows.Forms.RadioButton

End Class
