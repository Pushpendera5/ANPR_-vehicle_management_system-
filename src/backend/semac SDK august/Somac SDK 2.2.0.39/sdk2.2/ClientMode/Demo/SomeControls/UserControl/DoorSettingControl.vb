Imports SemacV14

Public Class DoorSettingControl
    Implements iCommand


    Sub New()

        InitializeComponent()

        For n As Integer = 1 To 8
            Me.cmbDoorIndex.Items.Add(n.ToString)
        Next
        Me.cmbDoorIndex.SelectedIndex = 0

        For Each s As String In [Enum].GetNames(GetType(Request.DoorSettingRequest.ParameterType))
            Me.cmbParameterIndex.Items.Add(s)
        Next
        Me.cmbParameterIndex.SelectedIndex = 0

    End Sub

    Public Function GetExecuteArgz(ByVal TerminalID As Integer, ByVal IP As String, Port As Integer) As SemacV14.Service.ExecuteArgz Implements iCommand.GetExecuteArgz
        Try
            Dim Pa As Request.DoorSettingRequest.ParameterType = Me.GetPara
            Dim value01 As Integer = CInt(Me.txtParameter01.Text)
            Dim value02 As Integer = 0
            If Not String.IsNullOrEmpty(Me.txtParameter02.Text) Then
                value02 = CInt(Me.txtParameter02.Text)
            End If

            Dim lst As New List(Of Request.DoorSettingRequest.DoorPara)
            Dim doorP As New Request.DoorSettingRequest.DoorPara(Pa, value01, value02)
            lst.Add(doorP)

            Dim re As New Request.DoorSettingRequest(TerminalID, CByte(Me.cmbDoorIndex.SelectedItem.ToString), lst)
            Dim Ea As New Service.ExecuteArgz(re, IP, Port)

            Return Ea
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            Return Nothing
        End Try

    End Function


    Private Function GetPara() As Request.DoorSettingRequest.ParameterType
        Return [Enum].Parse(GetType(Request.DoorSettingRequest.ParameterType), Me.cmbParameterIndex.SelectedItem.ToString, True)
    End Function

End Class
