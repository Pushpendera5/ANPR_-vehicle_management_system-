<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class MethodAndFunctionDemoControl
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
        Me.btnGetAllUsers = New System.Windows.Forms.Button()
        Me.btnGetAllTimeSets = New System.Windows.Forms.Button()
        Me.btnGetAllTimeZones = New System.Windows.Forms.Button()
        Me.btnGetAllGroups = New System.Windows.Forms.Button()
        Me.btnStopListen = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'btnGetAllUsers
        '
        Me.btnGetAllUsers.Location = New System.Drawing.Point(20, 12)
        Me.btnGetAllUsers.Name = "btnGetAllUsers"
        Me.btnGetAllUsers.Size = New System.Drawing.Size(155, 23)
        Me.btnGetAllUsers.TabIndex = 0
        Me.btnGetAllUsers.Text = "Get all users"
        Me.btnGetAllUsers.UseVisualStyleBackColor = True
        '
        'btnGetAllTimeSets
        '
        Me.btnGetAllTimeSets.Location = New System.Drawing.Point(20, 41)
        Me.btnGetAllTimeSets.Name = "btnGetAllTimeSets"
        Me.btnGetAllTimeSets.Size = New System.Drawing.Size(155, 23)
        Me.btnGetAllTimeSets.TabIndex = 1
        Me.btnGetAllTimeSets.Text = "Get all timesets"
        Me.btnGetAllTimeSets.UseVisualStyleBackColor = True
        '
        'btnGetAllTimeZones
        '
        Me.btnGetAllTimeZones.Location = New System.Drawing.Point(20, 70)
        Me.btnGetAllTimeZones.Name = "btnGetAllTimeZones"
        Me.btnGetAllTimeZones.Size = New System.Drawing.Size(155, 23)
        Me.btnGetAllTimeZones.TabIndex = 2
        Me.btnGetAllTimeZones.Text = "Get all timezones"
        Me.btnGetAllTimeZones.UseVisualStyleBackColor = True
        '
        'btnGetAllGroups
        '
        Me.btnGetAllGroups.Location = New System.Drawing.Point(20, 99)
        Me.btnGetAllGroups.Name = "btnGetAllGroups"
        Me.btnGetAllGroups.Size = New System.Drawing.Size(155, 23)
        Me.btnGetAllGroups.TabIndex = 3
        Me.btnGetAllGroups.Text = "Get all groups"
        Me.btnGetAllGroups.UseVisualStyleBackColor = True
        '
        'btnStopListen
        '
        Me.btnStopListen.Location = New System.Drawing.Point(20, 128)
        Me.btnStopListen.Name = "btnStopListen"
        Me.btnStopListen.Size = New System.Drawing.Size(155, 23)
        Me.btnStopListen.TabIndex = 5
        Me.btnStopListen.Text = "Stop Listen"
        Me.btnStopListen.UseVisualStyleBackColor = True
        '
        'MethodAndFunctionDemoControl
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.btnStopListen)
        Me.Controls.Add(Me.btnGetAllGroups)
        Me.Controls.Add(Me.btnGetAllTimeZones)
        Me.Controls.Add(Me.btnGetAllTimeSets)
        Me.Controls.Add(Me.btnGetAllUsers)
        Me.Name = "MethodAndFunctionDemoControl"
        Me.Size = New System.Drawing.Size(200, 448)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents btnGetAllUsers As System.Windows.Forms.Button
    Friend WithEvents btnGetAllTimeSets As System.Windows.Forms.Button
    Friend WithEvents btnGetAllTimeZones As System.Windows.Forms.Button
    Friend WithEvents btnGetAllGroups As System.Windows.Forms.Button
    Friend WithEvents btnStopListen As System.Windows.Forms.Button

End Class
