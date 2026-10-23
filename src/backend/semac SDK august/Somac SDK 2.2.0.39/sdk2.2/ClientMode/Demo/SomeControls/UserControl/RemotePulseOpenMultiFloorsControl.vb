Imports SemacV14

Public Class RemotePulseOpenMultiFloorsControl
    Implements iCommand


    Sub New()

        InitializeComponent()

        Me.ComboBox1.Items.Clear()

        For n As Integer = 1 To 128

            Me.ComboBox1.Items.Add(n.ToString)
        Next
        Me.ComboBox1.SelectedIndex = 0
    End Sub


    Public Function GetExecuteArgz(ByVal TerminalID As Integer, ByVal IP As String, Port As Integer) As SemacV14.Service.ExecuteArgz Implements iCommand.GetExecuteArgz

        Try
            If lstData.Items.Count <= 0 Then
                MessageBox.Show("No floor selected.")
                Return Nothing
            End If
            Dim lst As New List(Of Integer)
            For Each item As String In lstData.Items
                lst.Add(CInt(item))
            Next
            Dim re As New Request.RemotePulseOpenMultiFloorsRequest(TerminalID, lst)
            Dim Ea As New Service.ExecuteArgz(re, IP, Port)
            Return Ea
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            Return Nothing
        End Try

    End Function

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Dim fNo As String = (Me.ComboBox1.SelectedIndex + 1).ToString
        For Each item As String In lstData.Items
            If item = fNo.ToString Then
                Exit Sub
            End If
        Next
        Me.lstData.Items.Insert(0, fNo)
    End Sub

    Private Sub btnRemove_Click(sender As Object, e As EventArgs) Handles btnRemove.Click
        With Me.lstData
            If .SelectedIndex < 0 Then Exit Sub
            .Items.RemoveAt(.SelectedIndex)
        End With
    End Sub

End Class
