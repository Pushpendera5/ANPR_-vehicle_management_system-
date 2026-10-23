Imports SemacV14

Public Class GetAdminCommonPasswordControl
    Implements iCommand


    Sub New()

        InitializeComponent()

        Me.radAdmin.Checked = True
    End Sub

    Public Function GetExecuteArgz(ByVal TerminalID As Integer, ByVal IP As String, Port As Integer) As SemacV14.Service.ExecuteArgz Implements iCommand.GetExecuteArgz
        Try
            Dim ty As Define.PasswordType
            If Me.radAdmin.Checked Then
                ty = Define.PasswordType.Administrator
            Else
                ty = Define.PasswordType.Common
            End If

            Dim re As New Request.GetAdminCommonPasswordRequest(TerminalID, ty)
            Dim Ea As New Service.ExecuteArgz(re, IP, Port)

            Return Ea
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            Return Nothing
        End Try

    End Function
End Class
