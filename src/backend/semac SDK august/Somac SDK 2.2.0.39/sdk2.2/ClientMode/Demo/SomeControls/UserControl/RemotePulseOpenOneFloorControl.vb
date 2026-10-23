Imports SemacV14

Public Class RemotePulseOpenOneFloorControl
    Implements iCommand


    Sub New()

        InitializeComponent()

        Me.ComboBox1.Items.Clear()
        Me.ComboBox1.Items.Add("All Floors")
        For n As Integer = 1 To 128
            If n = 0 Then Continue For
            Me.ComboBox1.Items.Add(n.ToString)
        Next
        Me.ComboBox1.Text = "1"
    End Sub

    Public Function GetExecuteArgz(ByVal TerminalID As Integer, ByVal IP As String, Port As Integer) As SemacV14.Service.ExecuteArgz Implements iCommand.GetExecuteArgz
        Try
            Dim Floor As Integer = 0
            Select Case Me.ComboBox1.SelectedIndex
                Case 0
                    Floor = 0    'all floors
                Case Else
                    Floor = CInt(Me.ComboBox1.Text)
            End Select

            Dim re As New Request.RemotePulseOpenOneFloorRequest(TerminalID, Floor)
            Dim Ea As New Service.ExecuteArgz(re, IP, Port)

            Return Ea
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            Return Nothing
        End Try

    End Function
End Class
