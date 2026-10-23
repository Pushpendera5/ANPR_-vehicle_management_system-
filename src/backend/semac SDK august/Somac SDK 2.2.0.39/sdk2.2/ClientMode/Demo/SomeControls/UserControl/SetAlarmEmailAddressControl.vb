Imports SemacV14

Public Class SetAlarmEmailAddressControl
    Implements iCommand



    Public Function GetExecuteArgz(ByVal TerminalID As Integer, ByVal IP As String, Port As Integer) As SemacV14.Service.ExecuteArgz Implements iCommand.GetExecuteArgz

        Try

            Dim re As New Request.SetAlarmEmailAddressRequest(TerminalID)
            re.SEMACLocation = Me.txtSEMACLocation.Text
            re.MailServer = Me.txtMailServer.Text
            re.MailFrom = Me.txtMailFrom.Text
            re.AlarmEmailAddress01 = Me.txtReceiver01.Text
            re.AlarmEmailAddress02 = Me.txtReceiver02.Text
            If Me.chkSMTPAuth.Checked Then
                re.SMTPServerRequireAuth = Request.SetAlarmEmailAddressRequest.AuthType.Yes
            Else
                re.SMTPServerRequireAuth = Request.SetAlarmEmailAddressRequest.AuthType.No
            End If
            re.SMTPUserName = Me.txtAccount.Text
            re.SMTPPassword = Me.txtPassword.Text

            Dim Ea As New Service.ExecuteArgz(re, IP, Port)

            Return Ea
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            Return Nothing
        End Try

    End Function

    Private Sub chkSMTPAuth_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkSMTPAuth.CheckedChanged
        Me.pnlAuth.Enabled = Me.chkSMTPAuth.Checked

    End Sub
End Class
