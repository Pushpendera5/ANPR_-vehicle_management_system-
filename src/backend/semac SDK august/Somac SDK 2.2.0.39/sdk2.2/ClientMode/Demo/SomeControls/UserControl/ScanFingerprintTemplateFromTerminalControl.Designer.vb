<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ScanFingerprintTemplateFromTerminalControl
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
        Me.Label2 = New System.Windows.Forms.Label()
        Me.chk_DuplicateAllowed = New System.Windows.Forms.CheckBox()
        Me.rad_One = New System.Windows.Forms.RadioButton()
        Me.rad_Two = New System.Windows.Forms.RadioButton()
        Me.radFingerprint = New System.Windows.Forms.RadioButton()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.radFace = New System.Windows.Forms.RadioButton()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(15, 5)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(59, 12)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "FP Amount"
        '
        'chk_DuplicateAllowed
        '
        Me.chk_DuplicateAllowed.AutoSize = True
        Me.chk_DuplicateAllowed.Checked = True
        Me.chk_DuplicateAllowed.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chk_DuplicateAllowed.Location = New System.Drawing.Point(17, 70)
        Me.chk_DuplicateAllowed.Name = "chk_DuplicateAllowed"
        Me.chk_DuplicateAllowed.Size = New System.Drawing.Size(126, 16)
        Me.chk_DuplicateAllowed.TabIndex = 2
        Me.chk_DuplicateAllowed.Text = "Duplicate allowed"
        Me.chk_DuplicateAllowed.UseVisualStyleBackColor = True
        '
        'rad_One
        '
        Me.rad_One.AutoSize = True
        Me.rad_One.Checked = True
        Me.rad_One.Location = New System.Drawing.Point(33, 20)
        Me.rad_One.Name = "rad_One"
        Me.rad_One.Size = New System.Drawing.Size(41, 16)
        Me.rad_One.TabIndex = 3
        Me.rad_One.TabStop = True
        Me.rad_One.Text = "One"
        Me.rad_One.UseVisualStyleBackColor = True
        '
        'rad_Two
        '
        Me.rad_Two.AutoSize = True
        Me.rad_Two.Location = New System.Drawing.Point(33, 42)
        Me.rad_Two.Name = "rad_Two"
        Me.rad_Two.Size = New System.Drawing.Size(41, 16)
        Me.rad_Two.TabIndex = 4
        Me.rad_Two.Text = "Two"
        Me.rad_Two.UseVisualStyleBackColor = True
        '
        'radFingerprint
        '
        Me.radFingerprint.AutoSize = True
        Me.radFingerprint.Checked = True
        Me.radFingerprint.Location = New System.Drawing.Point(10, 0)
        Me.radFingerprint.Name = "radFingerprint"
        Me.radFingerprint.Size = New System.Drawing.Size(89, 16)
        Me.radFingerprint.TabIndex = 5
        Me.radFingerprint.TabStop = True
        Me.radFingerprint.Text = "Fingerprint"
        Me.radFingerprint.UseVisualStyleBackColor = True
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.chk_DuplicateAllowed)
        Me.Panel1.Controls.Add(Me.rad_Two)
        Me.Panel1.Controls.Add(Me.rad_One)
        Me.Panel1.Location = New System.Drawing.Point(41, 22)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(200, 100)
        Me.Panel1.TabIndex = 6
        '
        'radFace
        '
        Me.radFace.AutoSize = True
        Me.radFace.Location = New System.Drawing.Point(13, 142)
        Me.radFace.Name = "radFace"
        Me.radFace.Size = New System.Drawing.Size(47, 16)
        Me.radFace.TabIndex = 5
        Me.radFace.Text = "Face"
        Me.radFace.UseVisualStyleBackColor = True
        '
        'ScanFingerprintTemplateFromTerminalControl
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.radFace)
        Me.Controls.Add(Me.radFingerprint)
        Me.Name = "ScanFingerprintTemplateFromTerminalControl"
        Me.Size = New System.Drawing.Size(235, 294)
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents rad_Two As System.Windows.Forms.RadioButton
    Friend WithEvents rad_One As System.Windows.Forms.RadioButton
    Friend WithEvents chk_DuplicateAllowed As System.Windows.Forms.CheckBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents radFingerprint As System.Windows.Forms.RadioButton
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents radFace As System.Windows.Forms.RadioButton

End Class
