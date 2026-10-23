Imports SemacV14

Public Class AddTimeZoneControl
    Implements iCommand

    Private En As New Entity.TimeZoneEntity

    Private PreviousWeek As DayOfWeek = -1

    Sub New()

        InitializeComponent()

        ini()

        For n As Integer = 2 To 119
            Me.cmbTimeZoneID.Items.Add(n)
        Next
        Me.cmbTimeZoneID.SelectedIndex = 0

        Me.cmbDateType.Items.Add("Monday")
        Me.cmbDateType.Items.Add("Tuesday")
        Me.cmbDateType.Items.Add("Wednesday")
        Me.cmbDateType.Items.Add("Thursday")
        Me.cmbDateType.Items.Add("Friday")
        Me.cmbDateType.Items.Add("Saturday")
        Me.cmbDateType.Items.Add("Sunday")
        Me.cmbDateType.Items.Add("Holiday")
        Me.cmbDateType.SelectedIndex = 0


    End Sub

    Sub ini()
        Dim myTable As New DataTable
        Dim col As New DataColumn
        col.ColumnName = "TimeSetNo"
        myTable.Columns.Add(col)

        col = New DataColumn
        col.ColumnName = "TimeSetID"
        myTable.Columns.Add(col)

        For n As Integer = 1 To 16
            Dim row As DataRow = myTable.NewRow
            row.Item("TimeSetNo") = "TimeSet" & n.ToString
            row.Item("TimeSetID") = "0"
            myTable.Rows.Add(row)
        Next
        Me.DataGridView1.DataSource = myTable
    End Sub


    Public Function GetExecuteArgz(ByVal TerminalID As Integer, ByVal IP As String, Port As Integer) As SemacV14.Service.ExecuteArgz Implements iCommand.GetExecuteArgz

        Try
            Me.SaveTimeSetID(Me.PreviousWeek)

            En.Index = CShort(Me.cmbTimeZoneID.SelectedItem.ToString)
            Dim lst As New List(Of Entity.TimeZoneEntity)
            lst.Add(Me.En)
            'Add more

            Dim re As New Request.AddTimeZoneRequest(TerminalID, lst)
            Dim Ea As New Service.ExecuteArgz(re, IP, Port)

            Return Ea
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            Return Nothing
        End Try

    End Function

    Private Sub SetTimeSetID(ByVal WeekDay As DayOfWeek)
        For n As Integer = 1 To 16
            Dim row As DataGridViewRow = Me.DataGridView1.Rows(n - 1)
            Select Case WeekDay
                Case DayOfWeek.Monday
                    row.Cells("TimeSetID").Value = En.Monday.Items(n)
                Case DayOfWeek.Tuesday
                    row.Cells("TimeSetID").Value = En.Tuesday.Items(n)
                Case DayOfWeek.Wednesday
                    row.Cells("TimeSetID").Value = En.Wednesday.Items(n)
                Case DayOfWeek.Thursday
                    row.Cells("TimeSetID").Value = En.Thursday.Items(n)
                Case DayOfWeek.Friday
                    row.Cells("TimeSetID").Value = En.Friday.Items(n)
                Case DayOfWeek.Saturday
                    row.Cells("TimeSetID").Value = En.Saturday.Items(n)
                Case DayOfWeek.Sunday
                    row.Cells("TimeSetID").Value = En.Sunday.Items(n)
                Case 7
                    row.Cells("TimeSetID").Value = En.Holiday.Items(n)
            End Select
        Next
    End Sub

    Private Sub SaveTimeSetID(ByVal WeekDay As DayOfWeek)
        For n As Integer = 1 To 16
            Dim row As DataGridViewRow = Me.DataGridView1.Rows(n - 1)
            Select Case WeekDay
                Case DayOfWeek.Monday
                    En.Monday.Items(n) = row.Cells("TimeSetID").Value
                Case DayOfWeek.Tuesday
                    En.Tuesday.Items(n) = row.Cells("TimeSetID").Value
                Case DayOfWeek.Wednesday
                    En.Wednesday.Items(n) = row.Cells("TimeSetID").Value
                Case DayOfWeek.Thursday
                    En.Thursday.Items(n) = row.Cells("TimeSetID").Value
                Case DayOfWeek.Friday
                    En.Friday.Items(n) = row.Cells("TimeSetID").Value
                Case DayOfWeek.Saturday
                    En.Saturday.Items(n) = row.Cells("TimeSetID").Value
                Case DayOfWeek.Sunday
                    En.Sunday.Items(n) = row.Cells("TimeSetID").Value
                Case 7
                    En.Holiday.Items(n) = row.Cells("TimeSetID").Value
            End Select
        Next
    End Sub

    Private Function GetSelectedWeek() As DayOfWeek
        Select Case Me.cmbDateType.SelectedIndex
            Case -1
                Return -1
            Case 0
                Return DayOfWeek.Monday
            Case 1
                Return DayOfWeek.Tuesday
            Case 2
                Return DayOfWeek.Wednesday
            Case 3
                Return DayOfWeek.Thursday
            Case 4
                Return DayOfWeek.Friday
            Case 5
                Return DayOfWeek.Saturday
            Case 6
                Return DayOfWeek.Sunday
            Case 7
                Return 7
        End Select
    End Function


    Private Sub cmbDateType_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbDateType.SelectedIndexChanged
        'Save
        If Not Me.PreviousWeek = -1 Then
            Me.SaveTimeSetID(Me.PreviousWeek)
        End If
        'Show
        Dim wk As DayOfWeek = Me.GetSelectedWeek
        Select Case wk
            Case -1

            Case Else
                Me.SetTimeSetID(wk)
        End Select

        Me.PreviousWeek = wk
    End Sub
End Class
