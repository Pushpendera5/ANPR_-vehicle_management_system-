

Public Class Func


    Public Shared Function IsNumericAndNotEmpty(ByVal txt As TextBox) As Boolean
        If String.IsNullOrEmpty(txt.Text) Then
            MessageBox.Show("Please input some data!")
            txt.Focus()
            Return False
        ElseIf IsNumeric(txt.Text) = False Then
            MessageBox.Show("Please input digital chars!")
            txt.Focus()
            txt.SelectAll()
            Return False
        End If
        Return True
    End Function

    Public Shared Function IsNumericOrEmpty(ByVal txt As TextBox) As Boolean
        If Not String.IsNullOrEmpty(txt.Text) Then
            If IsNumeric(txt.Text) = False Then
                MessageBox.Show("Please input digital chars!")
                txt.Focus()
                txt.SelectAll()
                Return False
            End If
        End If
        Return True
    End Function

    Public Shared Function IsNotEmpty(ByVal txt As TextBox) As Boolean
        If String.IsNullOrEmpty(txt.Text) Then
            MessageBox.Show("Please input some data!")
            txt.Focus()
            Return False
        End If
        Return True
    End Function



End Class
