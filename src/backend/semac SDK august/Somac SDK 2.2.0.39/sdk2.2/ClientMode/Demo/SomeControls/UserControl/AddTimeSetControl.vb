Imports SemacV14

Public Class AddTimeSetControl
    Implements iCommand


    Sub New()

        InitializeComponent()

        For n As Integer = 2 To 254
            Me.cmbTimeSetIndex.Items.Add(n.ToString)
        Next
        Me.cmbTimeSetIndex.SelectedIndex = 0

        Me.dtpStartTime.Value = Now
        Me.dtpEndTime.Value = Now
    End Sub

    Public Function GetExecuteArgz(ByVal TerminalID As Integer, ByVal IP As String, Port As Integer) As SemacV14.Service.ExecuteArgz Implements iCommand.GetExecuteArgz
        Try
            If Me.dtpEndTime.Value <= Me.dtpStartTime.Value Then
                Throw New Exception("End time should bigger than start time!")
            End If

            Dim lst As New List(Of Entity.TimeSetEntity)

            Dim cls As New Entity.TimeSetEntity
            cls.Index = CShort(Me.cmbTimeSetIndex.SelectedItem.ToString)
            cls.StartHour = Me.dtpStartTime.Value.Hour
            cls.StartMinute = Me.dtpStartTime.Value.Minute
            cls.EndHour = Me.dtpEndTime.Value.Hour
            cls.EndMinute = Me.dtpEndTime.Value.Minute
            lst.Add(cls)

            'you can add more than one TimeSetItem

            Dim re As New Request.AddTimeSetRequest(TerminalID, lst)
            Dim Ea As New Service.ExecuteArgz(re, IP, Port)

            Return Ea
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            Return Nothing
        End Try

    End Function
End Class
