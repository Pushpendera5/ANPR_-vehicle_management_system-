
Imports SemacV14

Public Class SetFunctionKeyTriggerControl
    Implements iCommand

    Sub New()
        InitializeComponent()


        Me.cmbN1.Items.Clear()
        Me.cmbN1.Items.Add(" ")
        For n As Integer = 1 To 99
            Me.cmbN1.Items.Add(n)
        Next
        For n As Integer = 1 To 4
            Me.cmbF.Items.Add("F" & n.ToString)
        Next
        Me.cmbF.SelectedIndex = 0
        Me.cmbN1.SelectedIndex = 0

        Me.dtpEndTime.Value = Me.dtpEndTime.Value.AddHours(1)
    End Sub

    Public Function GetExecuteArgz(ByVal TerminalID As Integer, ByVal IP As String, Port As Integer) As SemacV14.Service.ExecuteArgz Implements iCommand.GetExecuteArgz
        If Me.dtpStartTime.Value.Hour = Me.dtpEndTime.Value.Hour AndAlso Me.dtpStartTime.Value.Minute = Me.dtpEndTime.Value.Minute Then
            MessageBox.Show("Time should not be the same")
            Me.dtpEndTime.Focus()
            Return Nothing
        End If

        Dim FKeyString As String = Me.cmbF.Text
        If Me.cmbN1.SelectedIndex >= 1 Then
            FKeyString &= "+" & Me.cmbN1.Text
        End If
        Dim FID As Integer = SemacV14.Tools.GetFunctionIDByString(FKeyString)
        Dim re As New Request.SetFunctionKeyTriggerRequest(TerminalID, FID, Me.dtpStartTime.Value.Hour, dtpStartTime.Value.Minute, dtpEndTime.Value.Hour, dtpEndTime.Value.Minute)
        Dim Ea As New Service.ExecuteArgz(re, IP, Port)
        Return Ea
    End Function
End Class
