Imports SemacV14

Public Class SetMultiBadgeIDControl
    Implements iCommand

    Private myTable As New DataTable

    Sub New()

        InitializeComponent()

        ini()
    End Sub

    Public Function GetExecuteArgz(ByVal TerminalID As Integer, ByVal IP As String, Port As Integer) As SemacV14.Service.ExecuteArgz Implements iCommand.GetExecuteArgz
        Try

            Dim lst As New List(Of Request.SetMultiBadgeIDRequest.MultiBadgeUserID)
            For Each Row As DataRow In myTable.Rows
                Dim C As New SemacV14.Request.SetMultiBadgeIDRequest.MultiBadgeUserID
                C.Index = CInt(Row.Item("No"))

                If Row.Item("UserID01") Is DBNull.Value OrElse String.IsNullOrEmpty(Row.Item("UserID01")) = True Then
                    C.UserID01 = 0
                Else
                    C.UserID01 = CUInt(Row.Item("UserID01"))
                End If
                If Row.Item("UserID02") Is DBNull.Value OrElse String.IsNullOrEmpty(Row.Item("UserID02")) = True Then
                    C.UserID02 = 0
                Else
                    C.UserID02 = CUInt(Row.Item("UserID02"))
                End If
                If Row.Item("UserID03") Is DBNull.Value OrElse String.IsNullOrEmpty(Row.Item("UserID03")) = True Then
                    C.UserID03 = 0
                Else
                    C.UserID03 = CUInt(Row.Item("UserID03"))
                End If

                lst.Add(C)
            Next

            Dim Re As New SemacV14.Request.SetMultiBadgeIDRequest(TerminalID, lst)
            Dim Ea As New SemacV14.Service.ExecuteArgz(re, IP, Port)
            Return Ea
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            Return Nothing
        End Try

    End Function

    Sub ini()

        Dim col As New DataColumn
        col.ColumnName = "No"
        col.DataType = GetType(String)
        myTable.Columns.Add(col)

        col = New DataColumn
        col.ColumnName = "UserID01"
        col.DataType = GetType(String)
        myTable.Columns.Add(col)

        col = New DataColumn
        col.ColumnName = "UserID02"
        col.DataType = GetType(String)
        myTable.Columns.Add(col)

        col = New DataColumn
        col.ColumnName = "UserID03"
        col.DataType = GetType(String)
        myTable.Columns.Add(col)

        For n As Integer = 1 To 10
            Dim Row As DataRow = myTable.NewRow
            Row.Item("No") = n
            Row.Item("UserID01") = String.Empty
            Row.Item("UserID02") = String.Empty
            Row.Item("UserID03") = String.Empty
            myTable.Rows.Add(Row)
        Next
        Me.DataGridView1.DataSource = myTable
    End Sub
End Class
