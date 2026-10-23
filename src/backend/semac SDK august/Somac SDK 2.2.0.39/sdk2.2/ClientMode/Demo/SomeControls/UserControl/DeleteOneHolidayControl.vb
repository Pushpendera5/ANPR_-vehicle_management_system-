Imports SemacV14

Public Class DeleteOneHolidayControl
    Implements iCommand

    Sub New()
        InitializeComponent()


        For n As Integer = 1 To 99
            Me.cmbIndex.Items.Add(n.ToString)
        Next
        Me.cmbIndex.SelectedIndex = 0

    End Sub

    Public Function GetExecuteArgz(ByVal TerminalID As Integer, ByVal IP As String, Port As Integer) As SemacV14.Service.ExecuteArgz Implements iCommand.GetExecuteArgz

        Try
            Dim re As New Request.DeleteOneHolidayRequest(TerminalID, CShort(Me.cmbIndex.SelectedItem.ToString))
            Dim Ea As New Service.ExecuteArgz(re, IP, Port)

            Return Ea
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            Return Nothing
        End Try

    End Function
End Class
