Imports SemacV14

Public Class PulseOpenDoorControl
    Implements iCommand


    Sub New()
        InitializeComponent()

        For Each s As String In [Enum].GetNames(GetType(Define.DoorNo))
            Me.lstDoorNo.Items.Add(s)
        Next
        Me.lstDoorNo.SelectedIndex = 0

    End Sub

    Public Function GetExecuteArgz(ByVal TerminalID As Integer, ByVal IP As String, Port As Integer) As SemacV14.Service.ExecuteArgz Implements iCommand.GetExecuteArgz

        Try
            Dim lst As New List(Of Define.DoorNo)
            For Each s As String In Me.lstDoorNo.SelectedItems
                lst.Add([Enum].Parse(GetType(Define.DoorNo), s))
            Next
            Dim re As New Request.PulseOpenDoorRequest(TerminalID, lst)
            Dim Ea As New Service.ExecuteArgz(re, IP, Port)

            Return Ea
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            Return Nothing
        End Try

    End Function
End Class
