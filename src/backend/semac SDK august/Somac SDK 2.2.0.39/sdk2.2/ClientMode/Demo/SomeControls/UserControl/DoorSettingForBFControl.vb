Imports SemacV14

Public Class DoorSettingForBFControl
    Implements iCommand


    Sub New()

        InitializeComponent()

        For n As Integer = 1 To 8
            Me.cmbDoorIndex.Items.Add(n.ToString)
        Next
        Me.cmbDoorIndex.SelectedIndex = 0

        For Each s As String In [Enum].GetNames(GetType(Request.DoorSettingForBFRequest.ParameterType))
            Me.cmbParameterIndex.Items.Add(s)
        Next
        Me.cmbParameterIndex.SelectedIndex = 0

    End Sub

    Public Function GetExecuteArgz(ByVal TerminalID As Integer, ByVal IP As String, Port As Integer) As SemacV14.Service.ExecuteArgz Implements iCommand.GetExecuteArgz
        Try
            Dim Pa As Request.DoorSettingForBFRequest.ParameterType = Me.GetPara
            Dim value01 As Integer = CInt(Me.txtParameter01.Text)
            Dim value02, value03, value04 As Integer
            If Not String.IsNullOrEmpty(Me.txtParameter02.Text) Then
                value02 = CInt(Me.txtParameter02.Text)
            End If
            If Not String.IsNullOrEmpty(Me.txtParameter03.Text) Then
                value03 = CInt(Me.txtParameter03.Text)
            End If
            If Not String.IsNullOrEmpty(Me.txtParameter04.Text) Then
                value04 = CInt(Me.txtParameter04.Text)
            End If


            Dim lst As New List(Of Request.DoorSettingForBFRequest.DoorPara)
            Dim doorP As New Request.DoorSettingForBFRequest.DoorPara(Pa, value01, value02, value03, value04)
            lst.Add(doorP)

            Dim re As New Request.DoorSettingForBFRequest(TerminalID, CByte(Me.cmbDoorIndex.SelectedItem.ToString), lst)
            Dim Ea As New Service.ExecuteArgz(re, IP, Port)

            Return Ea
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            Return Nothing
        End Try

    End Function


    Private Function GetPara() As Request.DoorSettingForBFRequest.ParameterType
        Return [Enum].Parse(GetType(Request.DoorSettingForBFRequest.ParameterType), Me.cmbParameterIndex.SelectedItem.ToString, True)
    End Function

End Class
