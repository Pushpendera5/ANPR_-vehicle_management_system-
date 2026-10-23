Imports SemacV14

Public Class SetNewDatetimeControl
    Implements iCommand


    Public Function GetExecuteArgz(ByVal TerminalID As Integer, ByVal ChannelID As String) As SemacV14.Service.ExecuteArgz Implements iCommand.GetExecuteArgz

        Try
            Dim re As New Request.SetNewTimeAndDateRequest(TerminalID, Me.DateTimePicker1.Value)
            Dim Ea As New Service.ExecuteArgz(ChannelID, re)

            Return Ea
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            Return Nothing
        End Try

    End Function
End Class
