<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class RelayRemoteControlForDoorLockControl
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
        Me.radForceOpen = New System.Windows.Forms.RadioButton
        Me.radForceClose = New System.Windows.Forms.RadioButton
        Me.radNormal = New System.Windows.Forms.RadioButton
        Me.Label2 = New System.Windows.Forms.Label
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(15, 16)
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
        Me.cmbDoorIndex.Location = New System.Drawing.Point(20, 31)
        Me.cmbDoorIndex.Name = "cmbDoorIndex"
        Me.cmbDoorIndex.Size = New System.Drawing.Size(121, 20)
        Me.cmbDoorIndex.TabIndex = 3
        '
        'radForceOpen
        '
        Me.radForceOpen.AutoSize = True
        Me.radForceOpen.Checked = True
        Me.radForceOpen.Location = New System.Drawing.Point(20, 97)
        Me.radForceOpen.Name = "radForceOpen"
        Me.radForceOpen.Size = New System.Drawing.Size(83, 16)
        Me.radForceOpen.TabIndex = 4
        Me.radForceOpen.TabStop = True
        Me.radForceOpen.Text = "Force Open"
        Me.radForceOpen.UseVisualStyleBackColor = True
        '
        'radForceClose
        '
        Me.radForceClose.AutoSize = True
        Me.radForceClose.Location = New System.Drawing.Point(20, 132)
        Me.radForceClose.Name = "radForceClose"
        Me.radForceClose.Size = New System.Drawing.Size(89, 16)
        Me.radForceClose.TabIndex = 4
        Me.radForceClose.Text = "Force Close"
        Me.radForceClose.UseVisualStyleBackColor = True
        '
        'radNormal
        '
        Me.radNormal.AutoSize = True
        Me.radNormal.Location = New System.Drawing.Point(20, 166)
        Me.radNormal.Name = "radNormal"
        Me.radNormal.Size = New System.Drawing.Size(59, 16)
        Me.radNormal.TabIndex = 4
        Me.radNormal.Text = "Normal"
        Me.radNormal.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(18, 79)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(89, 12)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "DoorLock State"
        '
        'RelayRemoteControlForDoorLockControl
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.radNormal)
        Me.Controls.Add(Me.radForceClose)
        Me.Controls.Add(Me.radForceOpen)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.cmbDoorIndex)
        Me.Name = "RelayRemoteControlForDoorLockControl"
        Me.Size = New System.Drawing.Size(160, 199)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents cmbDoorIndex As System.Windows.Forms.ComboBox
    Friend WithEvents radForceOpen As System.Windows.Forms.RadioButton
    Friend WithEvents radForceClose As System.Windows.Forms.RadioButton
    Friend WithEvents radNormal As System.Windows.Forms.RadioButton
    Friend WithEvents Label2 As System.Windows.Forms.Label

End Class
