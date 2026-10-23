Imports SemacV14

Public Class ChangeAlarmDefenseStateControl
    Implements iCommand


    Sub New()
        InitializeComponent()

        For Each s As String In [Enum].GetNames(GetType(Request.ChangeAlarmDefenseStateRequest.AlarmType))
            Me.cmbType.Items.Add(s)
        Next
        Me.cmbType.SelectedIndex = 0

        For Each s As String In [Enum].GetNames(GetType(Request.ChangeAlarmDefenseStateRequest.EnabledOrNot))
            Me.cmbState.Items.Add(s)
        Next
        Me.cmbState.SelectedIndex = 0

    End Sub

    Public Function GetExecuteArgz(ByVal TerminalID As Integer, ByVal IP As String, Port As Integer) As SemacV14.Service.ExecuteArgz Implements iCommand.GetExecuteArgz

        Try
            Dim t As Request.ChangeAlarmDefenseStateRequest.AlarmType = [Enum].Parse(GetType(Request.ChangeAlarmDefenseStateRequest.AlarmType), Me.cmbType.SelectedItem.ToString)
            Dim en As Request.ChangeAlarmDefenseStateRequest.EnabledOrNot = [Enum].Parse(GetType(Request.ChangeAlarmDefenseStateRequest.EnabledOrNot), Me.cmbState.SelectedItem.ToString)

            Dim re As New Request.ChangeAlarmDefenseStateRequest(TerminalID, t, en)
            Dim Ea As New Service.ExecuteArgz(re, IP, Port)

            Return Ea
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            Return Nothing
        End Try

    End Function
End Class
