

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

    'Only for test,do not pay much attention to this function
    'Get TerminalID and ChannelID from base demo form
    Friend Shared Function GetTerminalIDAndChannelID(ByRef Tid As Integer, ByRef ChannelID As String, ByVal BaseUserControl As Control) As Boolean
        Dim frm As Form = BaseUserControl.Parent.Parent.Parent.Parent.Parent.Parent
        Dim spl As SplitContainer = frm.Controls(0)
        Dim C As SplitContainer = spl.Panel1.Controls(0)
        Dim dgv As DataGridView = C.Panel2.Controls(0)
        If dgv.SelectedRows.Count = 0 Then
            MessageBox.Show("No terminal selected")
            Return False
        End If
        Dim Row As DataGridViewRow = dgv.SelectedRows(0)
        Tid = CInt(Row.Cells("TerminalIDColumn").Value)
        ChannelID = Row.Cells("ChannelIDColumn").Value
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
