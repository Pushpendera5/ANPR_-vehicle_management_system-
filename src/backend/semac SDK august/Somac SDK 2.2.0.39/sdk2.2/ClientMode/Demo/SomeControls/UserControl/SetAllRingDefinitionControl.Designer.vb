<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class SetAllRingDefinitionControl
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
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.cbo_WeekDay = New System.Windows.Forms.ComboBox
        Me.lblWeek = New System.Windows.Forms.Label
        Me.txtRingTime = New System.Windows.Forms.TextBox
        Me.Label1 = New System.Windows.Forms.Label
        Me.lbl_LastedTime = New System.Windows.Forms.Label
        Me.btnClear = New System.Windows.Forms.Button
        Me.Panel2 = New System.Windows.Forms.Panel
        Me.Label4 = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.cbo_WeekDay)
        Me.Panel1.Controls.Add(Me.lblWeek)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(291, 37)
        Me.Panel1.TabIndex = 0
        '
        'cbo_WeekDay
        '
        Me.cbo_WeekDay.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbo_WeekDay.FormattingEnabled = True
        Me.cbo_WeekDay.Location = New System.Drawing.Point(82, 12)
        Me.cbo_WeekDay.Name = "cbo_WeekDay"
        Me.cbo_WeekDay.Size = New System.Drawing.Size(87, 20)
        Me.cbo_WeekDay.TabIndex = 5
        '
        'lblWeek
        '
        Me.lblWeek.BackColor = System.Drawing.Color.Transparent
        Me.lblWeek.Location = New System.Drawing.Point(38, 15)
        Me.lblWeek.Name = "lblWeek"
        Me.lblWeek.Size = New System.Drawing.Size(40, 12)
        Me.lblWeek.TabIndex = 4
        Me.lblWeek.Text = "Week"
        Me.lblWeek.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'txtRingTime
        '
        Me.txtRingTime.Location = New System.Drawing.Point(82, 1)
        Me.txtRingTime.Name = "txtRingTime"
        Me.txtRingTime.Size = New System.Drawing.Size(87, 21)
        Me.txtRingTime.TabIndex = 13
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Location = New System.Drawing.Point(175, 6)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(60, 12)
        Me.Label1.TabIndex = 11
        Me.Label1.Text = "(1 - 255)"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lbl_LastedTime
        '
        Me.lbl_LastedTime.BackColor = System.Drawing.Color.Transparent
        Me.lbl_LastedTime.Location = New System.Drawing.Point(18, 6)
        Me.lbl_LastedTime.Name = "lbl_LastedTime"
        Me.lbl_LastedTime.Size = New System.Drawing.Size(60, 12)
        Me.lbl_LastedTime.TabIndex = 10
        Me.lbl_LastedTime.Text = "Last time"
        Me.lbl_LastedTime.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'btnClear
        '
        Me.btnClear.Location = New System.Drawing.Point(148, 43)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(87, 23)
        Me.btnClear.TabIndex = 12
        Me.btnClear.Text = "Clear All"
        Me.btnClear.UseVisualStyleBackColor = True
        '
        'Panel2
        '
        Me.Panel2.AutoScroll = True
        Me.Panel2.Controls.Add(Me.txtRingTime)
        Me.Panel2.Controls.Add(Me.Label4)
        Me.Panel2.Controls.Add(Me.Label3)
        Me.Panel2.Controls.Add(Me.Label2)
        Me.Panel2.Controls.Add(Me.btnClear)
        Me.Panel2.Controls.Add(Me.Label1)
        Me.Panel2.Controls.Add(Me.lbl_LastedTime)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel2.Location = New System.Drawing.Point(0, 37)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(291, 366)
        Me.Panel2.TabIndex = 1
        '
        'Label4
        '
        Me.Label4.BackColor = System.Drawing.Color.Transparent
        Me.Label4.Location = New System.Drawing.Point(129, 28)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(100, 12)
        Me.Label4.TabIndex = 4
        Me.Label4.Text = "(00:00 - 23:59)"
        Me.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label3
        '
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.Location = New System.Drawing.Point(108, 28)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(20, 12)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "mm"
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label2
        '
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Location = New System.Drawing.Point(48, 28)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(40, 12)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "HH"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'SetAllRingDefinitionControl
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "SetAllRingDefinitionControl"
        Me.Size = New System.Drawing.Size(291, 403)
        Me.Panel1.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents cbo_WeekDay As System.Windows.Forms.ComboBox
    Friend WithEvents lblWeek As System.Windows.Forms.Label
    Friend WithEvents txtRingTime As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents lbl_LastedTime As System.Windows.Forms.Label
    Friend WithEvents btnClear As System.Windows.Forms.Button
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label

End Class
