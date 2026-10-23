Imports SemacV14

Public Class SetAlarmLevelControl
    Implements iCommand


    Sub New()

        InitializeComponent()

        For Each s As String In [Enum].GetNames(GetType(Request.SetAlarmLevelRequest.AlarmIndexType))
            Me.cmbAlarmLevelIndex.Items.Add(s)
        Next
        Me.cmbAlarmLevelIndex.SelectedIndex = 0

        For n As Integer = 0 To 5
            Me.cmbNewLevel.Items.Add(n.ToString)
        Next
        Me.cmbNewLevel.SelectedIndex = 0

        For Each s As String In [Enum].GetNames(GetType(Request.SetAlarmLevelRequest.IsActive))
            Me.cmbIPCamera.Items.Add(s)
            Me.cmbRelayAlarm.Items.Add(s)
        Next
        Me.cmbIPCamera.SelectedIndex = 0
        Me.cmbRelayAlarm.SelectedIndex = 0

    End Sub



    Public Function GetExecuteArgz(ByVal TerminalID As Integer, ByVal IP As String, Port As Integer) As SemacV14.Service.ExecuteArgz Implements iCommand.GetExecuteArgz
        If Func.IsNumericAndNotEmpty(Me.txtLatchedTime) = False Then Return Nothing
        Try

            Dim lst As New List(Of Request.SetAlarmLevelRequest.AlarmLevel)
            Dim En As New Request.SetAlarmLevelRequest.AlarmLevel
            En.Index = [Enum].Parse(GetType(Request.SetAlarmLevelRequest.AlarmIndexType), Me.cmbAlarmLevelIndex.SelectedItem.ToString)
            En.AlarmLevel = CShort(Me.cmbNewLevel.SelectedItem.ToString)
            En.LatchedTime = CUShort(Me.txtLatchedTime.Text)
            En.Alarm = [Enum].Parse(GetType(Request.SetAlarmLevelRequest.IsActive), Me.cmbRelayAlarm.SelectedItem.ToString)
            En.IPCamera = [Enum].Parse(GetType(Request.SetAlarmLevelRequest.IsActive), Me.cmbIPCamera.SelectedItem.ToString)

            lst.Add(En)

            Dim re As New Request.SetAlarmLevelRequest(TerminalID, lst)
            Dim Ea As New Service.ExecuteArgz(re, IP, Port)

            Return Ea
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            Return Nothing
        End Try

    End Function

End Class
