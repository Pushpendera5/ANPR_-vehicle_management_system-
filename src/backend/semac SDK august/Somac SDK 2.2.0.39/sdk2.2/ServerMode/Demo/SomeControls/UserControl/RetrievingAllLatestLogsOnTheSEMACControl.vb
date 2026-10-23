Imports SemacV14

Public Class RetrievingAllLatestLogsOnTheSEMACControl
    Implements iCommand


    Public Function GetExecuteArgz(ByVal TerminalID As Integer, ByVal ChannelID As String) As SemacV14.Service.ExecuteArgz Implements iCommand.GetExecuteArgz
        If Func.IsNumericAndNotEmpty(Me.txtStartIndex) = False Then Return Nothing
        If Func.IsNumericAndNotEmpty(Me.txtLogAmount) = False Then Return Nothing

        Try
            Dim re As New Request.RetrievingAllLatestLogsOnTheSEMACRequest(TerminalID, CInt(Me.txtStartIndex.Text), CInt(Me.txtLogAmount.Text))
            Dim Ea As New Service.ExecuteArgz(ChannelID, re)

            Return Ea
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            Return Nothing
        End Try

    End Function
End Class
