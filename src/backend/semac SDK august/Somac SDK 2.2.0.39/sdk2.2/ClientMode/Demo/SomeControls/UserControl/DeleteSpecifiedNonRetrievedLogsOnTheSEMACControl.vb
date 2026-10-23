Imports SemacV14

Public Class DeleteSpecifiedNonRetrievedLogsOnTheSEMACControl
    Implements iCommand


    Public Function GetExecuteArgz(ByVal TerminalID As Integer, ByVal IP As String, Port As Integer) As SemacV14.Service.ExecuteArgz Implements iCommand.GetExecuteArgz
        If Me.ListBox1.Items.Count = 0 Then
            MessageBox.Show("Please add at least one log index!")
            Me.txtIndex.Focus()
            Return Nothing
        End If
        Try
            Dim lst As New List(Of Integer)
            For Each s As String In Me.ListBox1.Items
                lst.Add(CInt(s))
            Next

            Dim re As New Request.DeleteSpecifiedNonRetrievedLogsOnTheSEMACRequest(TerminalID, lst)
            Dim Ea As New Service.ExecuteArgz(re, IP, Port)

            Return Ea
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            Return Nothing
        End Try

    End Function

    Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdd.Click
        If String.IsNullOrEmpty(Me.txtIndex.Text) Then
            Me.txtIndex.Focus()
            Exit Sub
        End If
        If Func.IsNumericAndNotEmpty(Me.txtIndex) = False Then Exit Sub
        Dim s As String = Me.txtIndex.Text.Trim
        For Each i As String In Me.ListBox1.Items
            If s = i Then
                Me.ListBox1.SelectedItem = i
                Me.txtIndex.Focus()
                Me.txtIndex.SelectAll()
                Exit Sub
            End If
        Next
        Me.ListBox1.Items.Add(s)
        Me.txtIndex.Text = String.Empty
        Me.txtIndex.Focus()
    End Sub

    Private Sub btnRemove_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRemove.Click
        If Me.ListBox1.SelectedIndex = -1 Then Exit Sub
        Me.ListBox1.Items.RemoveAt(Me.ListBox1.SelectedIndex)
    End Sub
End Class
