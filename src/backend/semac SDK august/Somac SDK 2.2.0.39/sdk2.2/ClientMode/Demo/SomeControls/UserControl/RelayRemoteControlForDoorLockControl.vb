Imports SemacV14

Public Class RelayRemoteControlForDoorLockControl
    Implements iCommand


    Sub New()
        InitializeComponent()

        For n As Integer = 1 To 8
            Me.cmbDoorIndex.Items.Add(n.ToString)
        Next
        Me.cmbDoorIndex.SelectedIndex = 0
    End Sub

    Public Function GetExecuteArgz(ByVal TerminalID As Integer, ByVal IP As String, Port As Integer) As SemacV14.Service.ExecuteArgz Implements iCommand.GetExecuteArgz
        Try
            Dim st As Request.RelayRemoteControlForDoorLockRequest.LockState
            If Me.radForceClose.Checked Then
                st = Request.RelayRemoteControlForDoorLockRequest.LockState.ForceClose
            ElseIf Me.radForceOpen.Checked Then
                st = Request.RelayRemoteControlForDoorLockRequest.LockState.ForceOpen
            ElseIf Me.radNormal.Checked Then
                st = Request.RelayRemoteControlForDoorLockRequest.LockState.Normal
            Else
                Throw New Exception("No doorlock state selected!")
            End If

            Dim re As New Request.RelayRemoteControlForDoorLockRequest(TerminalID, CByte(Me.cmbDoorIndex.SelectedItem.ToString), st)
            Dim Ea As New Service.ExecuteArgz(re, IP, Port)

            Return Ea
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            Return Nothing
        End Try

    End Function



End Class
