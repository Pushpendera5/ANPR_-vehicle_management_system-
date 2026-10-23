Imports SemacV14

Public Class SetWebPassIPControl
    Implements iCommand


    Public Function GetExecuteArgz(ByVal TerminalID As Integer, ByVal IP As String, Port As Integer) As SemacV14.Service.ExecuteArgz Implements iCommand.GetExecuteArgz
        Try
            Dim re As New Request.SetWebpassIPRequest(TerminalID)
            re.WebpassIP01 = Me.txtIP1.Text
            re.WebpassIP02 = Me.txtIP2.Text
            re.WebpassIP03 = Me.txtIP3.Text
            re.WebpassIP04 = Me.txtIP4.Text
            re.WebpassIP05 = Me.txtIP5.Text
            re.WebpassIP06 = Me.txtIP6.Text
            re.WebpassIP07 = Me.txtIP7.Text
            re.WebpassIP08 = Me.txtIP8.Text

            Dim Ea As New Service.ExecuteArgz(re, IP, Port)

            Return Ea
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            Return Nothing
        End Try

    End Function

 
End Class
