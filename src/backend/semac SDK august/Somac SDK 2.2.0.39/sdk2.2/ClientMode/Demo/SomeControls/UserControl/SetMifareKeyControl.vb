Imports SemacV14


Public Class SetMifareKeyControl
    Implements iCommand

    Sub New()
        InitializeComponent()

        Me.cmbKeyType.SelectedIndex = 0
        Me.cmbIDMode.SelectedIndex = 0

        For n As Integer = 0 To 63
            Me.cmbIDBlock.Items.Add(n.ToString)
        Next
        Me.cmbIDBlock.SelectedIndex = 0

        For n As Integer = 0 To 15
            Me.cmbIDStartPosition.Items.Add(n.ToString)
        Next
        Me.cmbIDStartPosition.SelectedIndex = 0

    End Sub

    Public Function GetExecuteArgz(ByVal TerminalID As Integer, ByVal IP As String, Port As Integer) As SemacV14.Service.ExecuteArgz Implements iCommand.GetExecuteArgz

        Try
            Dim en As New SemacV14.Entity.MifareKeyEntity
            With en
                .KeyA = txtKeyA.Text.Trim
                .KeyB = txtKeyB.Text.Trim
                .KeyType = cmbKeyType.SelectedIndex
                .IDBlock = cmbIDBlock.SelectedIndex
                .IDStartPosition = cmbIDStartPosition.SelectedIndex
                .IDMode = cmbIDMode.SelectedIndex
                .IDLength = cmbIDLength.Text   'length
            End With

            Dim re As New Request.SetMifareKeyRequest(TerminalID, en)
            Dim Ea As New Service.ExecuteArgz(re, IP, Port)

            Return Ea
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            Return Nothing
        End Try

    End Function

    Private Sub cmbIDMode_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbIDMode.SelectedIndexChanged
        cmbIDLength.Items.Clear()
        Select Case cmbIDMode.SelectedIndex
            Case 0
                For n As Integer = 1 To 4
                    Me.cmbIDLength.Items.Add(n.ToString)
                Next
            Case Else  '1
                For n As Integer = 1 To 10
                    Me.cmbIDLength.Items.Add(n.ToString)
                Next
        End Select
        Me.cmbIDLength.SelectedIndex = 0
    End Sub
End Class
