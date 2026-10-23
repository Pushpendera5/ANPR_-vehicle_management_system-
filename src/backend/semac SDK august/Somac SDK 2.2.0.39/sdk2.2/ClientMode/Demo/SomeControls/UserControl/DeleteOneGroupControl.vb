Imports SemacV14

Public Class DeleteOneGroupControl
    Implements iCommand


    Sub New()

        InitializeComponent()

        For n As Integer = 2 To 254
            Me.cmbGroupIndex.Items.Add(n.ToString)
        Next
        Me.cmbGroupIndex.SelectedIndex = 0
    End Sub

    Public Function GetExecuteArgz(ByVal TerminalID As Integer, ByVal IP As String, Port As Integer) As SemacV14.Service.ExecuteArgz Implements iCommand.GetExecuteArgz
        Try
            Dim re As New Request.DeleteOneGroupRequest(TerminalID, CShort(Me.cmbGroupIndex.SelectedItem.ToString))
            Dim Ea As New Service.ExecuteArgz(re, IP, Port)

            Return Ea
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            Return Nothing
        End Try

    End Function
End Class
