Imports SemacV14


Public Class RetrievingEntryExitLogByDateControl
    Implements iCommand

    Sub New()
        InitializeComponent()

         
        Me.cmbLogType.SelectedIndex = 0
        dtStart.Value = Now.AddDays(-1)
        dtEnd.Value = Now
    End Sub

    Public Function GetExecuteArgz(ByVal TerminalID As Integer, ByVal IP As String, Port As Integer) As SemacV14.Service.ExecuteArgz Implements iCommand.GetExecuteArgz
        Try
            Dim re As New Request.RetrievingEntryExitLogByDateRequest(TerminalID, dtStart.Value, dtEnd.Value)
            re.LogType = cmbLogType.SelectedIndex

            Dim Ea As New Service.ExecuteArgz(re, IP, Port)
            Return Ea
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            Return Nothing
        End Try
    End Function
End Class
