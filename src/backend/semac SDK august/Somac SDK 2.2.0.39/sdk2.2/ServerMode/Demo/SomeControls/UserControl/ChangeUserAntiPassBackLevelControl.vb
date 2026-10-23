Imports SemacV14

Public Class ChangeUserAntiPassBackLevelControl
    Implements iCommand


    Public Function GetExecuteArgz(ByVal TerminalID As Integer, ByVal ChannelID As String) As SemacV14.Service.ExecuteArgz Implements iCommand.GetExecuteArgz
        If Func.IsNumericAndNotEmpty(Me.txtUserID) = False Then Return Nothing
        If Func.IsNumericAndNotEmpty(Me.txtNewAPBLevel) = False Then Return Nothing

        Try
            Dim re As New Request.ChangeUserAntiPassBackLevelRequest(CUInt(Me.txtUserID.Text), CInt(Me.txtNewAPBLevel.Text))
            re.TerminalID = TerminalID
            Dim Ea As New Service.ExecuteArgz(ChannelID, re)

            Return Ea
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            Return Nothing
        End Try

    End Function
End Class
