Imports SemacV14

Public Class SetBF50CardNoControl
    Implements iCommand

    Public Function GetExecuteArgz(ByVal TerminalID As Integer, ByVal IP As String, Port As Integer) As SemacV14.Service.ExecuteArgz Implements iCommand.GetExecuteArgz


        Try
            Dim lst As New List(Of String)
            For n As Integer = 0 To Me.lstCareNo.Items.Count - 1
                lst.Add(Me.lstCareNo.Items(n))
            Next
            Dim re As New Request.SetBF50CardNoRequest(TerminalID, lst)
            Dim Ea As New Service.ExecuteArgz(re, IP, Port)

            Return Ea
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            Return Nothing
        End Try

    End Function

    Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdd.Click
        If String.IsNullOrEmpty(Me.txtCardNo.Text) Then
            Me.txtCardNo.Focus()
            Exit Sub
        End If
        If Func.IsNumericAndNotEmpty(Me.txtCardNo) = False Then Exit Sub
        Dim CardNo As String = Me.txtCardNo.Text

        For n As Integer = 0 To Me.lstCareNo.Items.Count - 1
            If Me.lstCareNo.Items(n) = CardNo Then
                Me.lstCareNo.SelectedIndex = n
                Me.txtCardNo.Focus()
                Me.txtCardNo.SelectAll()
                Exit Sub
            End If
        Next

        Me.lstCareNo.Items.Add(Me.txtCardNo.Text)
        If Me.lstCareNo.Items.Count > 50 Then
            Me.lstCareNo.Items.RemoveAt(0)
        End If
        Me.txtCardNo.Text = String.Empty
        Me.txtCardNo.Focus()
    End Sub
End Class
