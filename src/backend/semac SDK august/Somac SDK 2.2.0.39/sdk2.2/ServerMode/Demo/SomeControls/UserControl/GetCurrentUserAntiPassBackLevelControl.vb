Imports SemacV14

Public Class GetCurrentUserAntiPassBackLevelControl
    Implements iCommand


    Public Function GetExecuteArgz(ByVal TerminalID As Integer, ByVal ChannelID As String) As SemacV14.Service.ExecuteArgz Implements iCommand.GetExecuteArgz
        If Func.IsNumericAndNotEmpty(Me.txtUserID) = False Then Return Nothing

        Try
            Dim re As New Request.GetCurrentUserAntiPassBackLevelRequest(CUInt(Me.txtUserID.Text))
            re.TerminalID = TerminalID
            Dim Ea As New Service.ExecuteArgz(ChannelID, re)

            Return Ea
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            Return Nothing
        End Try

    End Function
End Class
