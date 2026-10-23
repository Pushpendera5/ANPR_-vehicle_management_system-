Imports SemacV14

Public Class BF50RelayNo2No3Control
    Implements iCommand


    Sub New()

        InitializeComponent()

        For Each s As String In [Enum].GetNames(GetType(Define.DoorNo))
            Me.lstDoorNo.Items.Add(s)
        Next
        Me.lstDoorNo.SelectedIndex = 0

        For Each s As String In [Enum].GetNames(GetType(Define.EnabledDisabledType))
            Me.cmbAction.Items.Add(s)
        Next
        Me.cmbAction.SelectedIndex = 0

        For Each s As String In [Enum].GetNames(GetType(Request.BF50RelayControlNo2No3Request.RelayNumber))
            Me.cmbNoOfRelay.Items.Add(s)
        Next
        Me.cmbNoOfRelay.SelectedIndex = 0


    End Sub

    Public Function GetExecuteArgz(ByVal TerminalID As Integer, ByVal IP As String, Port As Integer) As SemacV14.Service.ExecuteArgz Implements iCommand.GetExecuteArgz
        Try
            Dim re As New Request.BF50RelayControlNo2No3Request
            re.TerminalID = TerminalID
            re.Action = [Enum].Parse(GetType(Define.EnabledDisabledType), Me.cmbAction.SelectedItem.ToString)
            re.NumberOfRelay = [Enum].Parse(GetType(Request.BF50RelayControlNo2No3Request.RelayNumber), Me.cmbNoOfRelay.SelectedItem.ToString)
            For Each s As String In Me.lstDoorNo.SelectedItems
                re.DoorList.Add([Enum].Parse(GetType(Define.DoorNo), s))
            Next

            Dim Ea As New Service.ExecuteArgz(re, IP, Port)
            Return Ea
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            Return Nothing
        End Try

    End Function

End Class
