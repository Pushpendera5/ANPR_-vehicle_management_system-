
Imports SemacV14

Public Class SetFunctionKeyDefinitionControl
    Implements iCommand

    Sub New()
        InitializeComponent()


        Me.cmbN1.Items.Clear()
        Me.cmbN1.Items.Add(" ")
        For n As Integer = 1 To 99
            Me.cmbN1.Items.Add(n)
        Next
        For n As Integer = 1 To 4
            Me.cmbF.Items.Add("F" & n.ToString)
        Next
        Me.cmbF.SelectedIndex = 0
        Me.cmbN1.SelectedIndex = 0
    End Sub

    Public Function GetExecuteArgz(ByVal TerminalID As Integer, ByVal IP As String, Port As Integer) As SemacV14.Service.ExecuteArgz Implements iCommand.GetExecuteArgz
        If Func.IsNotEmpty(Me.txtDefine) = False Then Return Nothing
        Dim FKeyString As String = Me.cmbF.Text
        If Me.cmbN1.SelectedIndex >= 1 Then
            FKeyString &= "+" & Me.cmbN1.Text
        End If
        Dim FID As Integer = SemacV14.Tools.GetFunctionIDByString(FKeyString)
        Dim re As New Request.SetFunctionKeyRequest(TerminalID, FID, Me.txtDefine.Text.Trim)
        Dim Ea As New Service.ExecuteArgz(re, IP, Port)
        Return Ea
    End Function
End Class
