
Imports SemacV14

Public Class ScanFingerprintTemplateFromTerminalControl
    Implements iCommand

    Private cmd As Define.CommandType = Define.CommandType.ScanFingerprintTemplateFromTerminal


    Sub New()
        InitializeComponent()
    End Sub

    Public Function GetExecuteArgz(ByVal TerminalID As Integer, ByVal IP As String, Port As Integer) As SemacV14.Service.ExecuteArgz Implements iCommand.GetExecuteArgz
        Dim re As New Request.ScanFingerprintTemplateFromTerminalRequest(TerminalID)

        If radFace.Checked Then
            re.DataType = Request.ScanFingerprintTemplateFromTerminalRequest.TypeOfData.Face
        Else
            'fingerprint
            re.DataType = Request.ScanFingerprintTemplateFromTerminalRequest.TypeOfData.FP
            If Me.rad_One.Checked Then
                re.FPAmount = 1
            Else
                re.FPAmount = 2
            End If
            re.DuplicateFingerAllowed = Me.chk_DuplicateAllowed.Checked
        End If
        Dim Ea As New Service.ExecuteArgz(re, IP, Port)
        Return Ea
    End Function


    Private Sub radFingerprint_CheckedChanged(sender As Object, e As EventArgs) Handles radFingerprint.CheckedChanged
        Panel1.Enabled = radFingerprint.Checked
    End Sub

    Private Sub radFace_CheckedChanged(sender As Object, e As EventArgs) Handles radFace.CheckedChanged
        Panel1.Enabled = radFingerprint.Checked
    End Sub
End Class
