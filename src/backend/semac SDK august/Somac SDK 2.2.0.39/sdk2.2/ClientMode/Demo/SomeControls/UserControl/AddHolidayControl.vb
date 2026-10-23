Imports SemacV14


Public Class AddHolidayControl
    Implements iCommand

    Sub New()
        InitializeComponent()


        For n As Integer = 1 To 99
            Me.cmbIndex.Items.Add(n.ToString)
        Next
        Me.cmbIndex.SelectedIndex = 0

        For n As Integer = 1 To 12
            Me.cmbMonth.Items.Add(n.ToString)
        Next
        Me.cmbMonth.SelectedIndex = 0

        For n As Integer = 1 To 31
            Me.cmbDay.Items.Add(n.ToString)
        Next
        Me.cmbDay.SelectedIndex = 0

    End Sub

    Public Function GetExecuteArgz(ByVal TerminalID As Integer, ByVal IP As String, Port As Integer) As SemacV14.Service.ExecuteArgz Implements iCommand.GetExecuteArgz

        Try
            Dim lst As New List(Of Entity.HolidayEntity)
            Dim En As New Entity.HolidayEntity
            En.Index = CShort(Me.cmbIndex.SelectedItem.ToString)
            En.Month = CByte(Me.cmbMonth.SelectedItem.ToString)
            En.Day = CByte(Me.cmbDay.SelectedItem.ToString)
            lst.Add(En)

            Dim re As New Request.AddHolidayRequest(TerminalID, lst)
            Dim Ea As New Service.ExecuteArgz(re, IP, Port)

            Return Ea
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            Return Nothing
        End Try

    End Function
End Class
