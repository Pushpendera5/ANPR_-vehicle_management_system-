

Public Class Func


    Public Shared currentIP As String = String.Empty
    Public Shared currentPort As Integer = 0
    Public Shared currentTid As Integer = 0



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

 
    ''' <summary>
    ''' transfer Hex string to byte array
    ''' </summary>
    ''' <param name="sHex">Hex string,eg "0011AAFF"</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Friend Shared Function GetBytesFromHexStr(sHex As String) As Byte()
        Dim s As String = sHex
        If (s.Length Mod 2 <> 0) Then s = "0" & s

        Dim len As Integer = sHex.Length / 2
        Dim b(len - 1) As Byte
        For n As Integer = 0 To b.Length - 1
            b(n) = Convert.ToByte(s.Substring(n * 2, 2), 16)
        Next
        Return b
    End Function


 

End Class
