Imports SemacV14

Public Class ChangeAdminCommonPasswordControl
    Implements iCommand


    Sub New()

        InitializeComponent()

        Me.radAdmin.Checked = True
    End Sub

    Public Function GetExecuteArgz(ByVal TerminalID As Integer, ByVal IP As String, Port As Integer) As SemacV14.Service.ExecuteArgz Implements iCommand.GetExecuteArgz
        If Func.IsNumericOrEmpty(Me.txtPassword) = False Then Return Nothing

        Try
            Dim ty As Define.PasswordType
            If Me.radAdmin.Checked Then
                ty = Define.PasswordType.Administrator
            Else
                ty = Define.PasswordType.Common
            End If

            If String.IsNullOrEmpty(Me.txtPassword.Text) = False AndAlso Me.txtPassword.Text.Length < 4 Then
                Throw New Exception("Length:4 - 8!")
            End If

            Dim re As New Request.ChangeAdminCommonPasswordRequest(TerminalID, Me.txtPassword.Text.Trim, ty)
            Dim Ea As New Service.ExecuteArgz(re, IP, Port)

            Return Ea
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            Return Nothing
        End Try

    End Function
End Class
