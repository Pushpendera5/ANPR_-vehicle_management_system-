Imports SemacV14

Public Class SetWebLogonPasswordControl
    Implements iCommand

    Sub New()

        InitializeComponent()

        Me.cmbUserType.Items.Add("Common Operator")
        Me.cmbUserType.Items.Add("Administrator")
        Me.cmbUserType.Items.Add("Limited Operator")
        Me.cmbUserType.SelectedIndex = 0

    End Sub

    Public Function GetExecuteArgz(ByVal TerminalID As Integer, ByVal IP As String, Port As Integer) As SemacV14.Service.ExecuteArgz Implements iCommand.GetExecuteArgz
        If Func.IsNotEmpty(Me.txtAccount) = False Then Return Nothing
        Try
            Dim ty As Request.GetWebLogonPasswordRequest.UserLevel
            Select Case Me.cmbUserType.SelectedIndex
                Case 0
                    ty = Request.GetWebLogonPasswordRequest.UserLevel.CommonOperator
                Case 1
                    ty = Request.GetWebLogonPasswordRequest.UserLevel.Administrator
                Case 2
                    ty = Request.GetWebLogonPasswordRequest.UserLevel.LimitedOperator
            End Select

            Dim re As New Request.SetWebLogonPasswordRequest(TerminalID, ty)
            re.Account = Me.txtAccount.Text
            re.Password = Me.txtPassword.Text
            Dim Ea As New Service.ExecuteArgz(re, IP, Port)

            Return Ea
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            Return Nothing
        End Try

    End Function
End Class
