Imports SemacV14

Public Class SetStartFloorControl
    Implements iCommand


    Sub New()
 
        InitializeComponent()
 
        For n As Integer = -127 To 127
            If n = 0 Then Continue For
            Me.ComboBox1.Items.Add(n.ToString)
        Next
        Me.ComboBox1.Text = "1"
    End Sub

    Public Function GetExecuteArgz(ByVal TerminalID As Integer, ByVal IP As String, Port As Integer) As SemacV14.Service.ExecuteArgz Implements iCommand.GetExecuteArgz
        Try
            Dim re As New Request.SetStartFloorRequest(TerminalID, CInt(Me.ComboBox1.Text))
            Dim Ea As New Service.ExecuteArgz(re, IP, Port)

            Return Ea
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            Return Nothing
        End Try

    End Function
End Class
