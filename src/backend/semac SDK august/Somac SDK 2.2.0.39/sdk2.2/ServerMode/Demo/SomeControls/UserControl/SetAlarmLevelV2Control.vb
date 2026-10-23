Imports SemacV14

Public Class SetAlarmLevelV2Control
    Implements iCommand


    Sub New()

        InitializeComponent()

        For Each s As String In [Enum].GetNames(GetType(Request.SetAlarmLevelRequestV2.AlarmType))
            Me.cmbAlarmLevelIndex.Items.Add(s)
        Next
        Me.cmbAlarmLevelIndex.SelectedIndex = 0
    End Sub



    Public Function GetExecuteArgz(ByVal TerminalID As Integer, ByVal ChannelID As String) As SemacV14.Service.ExecuteArgz Implements iCommand.GetExecuteArgz
        If Func.IsNumericAndNotEmpty(Me.txtLatchedTime) = False Then Return Nothing
        Try
            Dim ParaType As Request.SetAlarmLevelRequestV2.AlarmType = [Enum].Parse(GetType(Request.SetAlarmLevelRequestV2.AlarmType), Me.cmbAlarmLevelIndex.SelectedItem.ToString)
            Dim group As New Request.SetAlarmLevelRequestV2.AlarmGroup(ParaType)
            With group
                .LatchedTime = CUShort(Me.txtLatchedTime.Text)
                If Me.UnregisteredUser.Checked = True Then
                    .UnregisteredUser = Request.SetAlarmLevelRequestV2.IsActive.Active
                Else
                    .UnregisteredUser = Request.SetAlarmLevelRequestV2.IsActive.Deactivated
                End If
                .DeactivatedUser = CInt(IIf(Me.DeactivatedUser.Checked = True, 1, 0))
                .NotAllowedDoor = CInt(IIf(Me.NotAllowedDoor.Checked = True, 1, 0))
                .MultiBadgeViolation = CInt(IIf(Me.MultiBadgeViolation.Checked = True, 1, 0))
                .TimeZoneViolation = CInt(IIf(Me.TimeZoneViolation.Checked = True, 1, 0))
                .ExpiredUser = CInt(IIf(Me.ExpiredUser.Checked = True, 1, 0))
                .AntiPassbackViolation = CInt(IIf(Me.AntiPassbackViolation.Checked = True, 1, 0))
                .DoorOpenTooLong = CInt(IIf(Me.DoorOpenTooLong.Checked = True, 1, 0))
                .BackupPowerUsed = CInt(IIf(Me.BackupPowerUsed.Checked = True, 1, 0))
                .TamperSwitchBreakdown = CInt(IIf(Me.TamperSwitchBreakdown.Checked = True, 1, 0))
                .BF50ConnectionDown = CInt(IIf(Me.BF50ConnectionDown.Checked = True, 1, 0))
                .DoorIntruded = CInt(IIf(Me.DoorIntruded.Checked = True, 1, 0))
                .DuressAlarmOn = CInt(IIf(Me.DuressAlarmOn.Checked = True, 1, 0))
                .FireAlarmOn = CInt(IIf(Me.FireAlarmOn.Checked = True, 1, 0))
            End With
            Dim re As New Request.SetAlarmLevelRequestV2(TerminalID, group)
            Dim Ea As New Service.ExecuteArgz(ChannelID, re)
            Return Ea
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            Return Nothing
        End Try
    End Function

    'Read data from terminal
    Private Sub btnRead_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRead.Click
        Dim Tid As Integer = 0
        Dim ChannelID As String = String.Empty
        If Func.GetTerminalIDAndChannelID(Tid, ChannelID, Me) = False Then Exit Sub

        Dim re As New Request.CommonRequest(Tid, Define.CommandType.GetAllAlarmLevelV2)
        Dim Ea As New Service.ExecuteArgz(ChannelID, re)
        Dim act As New Service.Actor(Ea)
        Ea = act.SendAndReceive()

        If Ea.IsCompleted Then
            Dim En As Entity.GetAllAlarmLevelV2Entity = Ea.CallbackEntity
            Dim ParaType As Request.SetAlarmLevelRequestV2.AlarmType = [Enum].Parse(GetType(Request.SetAlarmLevelRequestV2.AlarmType), Me.cmbAlarmLevelIndex.SelectedItem.ToString)
            Select Case ParaType
                Case Request.SetAlarmLevelRequestV2.AlarmType.Relay1
                    SetValue(En.Relay1)
                Case Request.SetAlarmLevelRequestV2.AlarmType.Relay2
                    SetValue(En.Relay2)
                Case Request.SetAlarmLevelRequestV2.AlarmType.Relay3
                    SetValue(En.Relay3)
                Case Request.SetAlarmLevelRequestV2.AlarmType.EmailAlert
                    SetValue(En.EmailAlert)
                Case Request.SetAlarmLevelRequestV2.AlarmType.IPCameraAlert
                    SetValue(En.IPCameraAlert)
            End Select
        End If
    End Sub

    Private Sub SetValue(ByVal Group As Request.SetAlarmLevelRequestV2.AlarmGroup)
        With Group
            Me.txtLatchedTime.Text = .LatchedTime.ToString
            Me.UnregisteredUser.Checked = .UnregisteredUser
            Me.DeactivatedUser.Checked = .DeactivatedUser
            Me.NotAllowedDoor.Checked = .NotAllowedDoor
            Me.MultiBadgeViolation.Checked = .MultiBadgeViolation
            Me.TimeZoneViolation.Checked = .TimeZoneViolation
            Me.ExpiredUser.Checked = .ExpiredUser
            Me.AntiPassbackViolation.Checked = .AntiPassbackViolation
            Me.DoorOpenTooLong.Checked = .DoorOpenTooLong
            Me.BackupPowerUsed.Checked = .BackupPowerUsed
            Me.TamperSwitchBreakdown.Checked = .TamperSwitchBreakdown
            Me.BF50ConnectionDown.Checked = .BF50ConnectionDown
            Me.DoorIntruded.Checked = .DoorIntruded
            Me.DuressAlarmOn.Checked = .DuressAlarmOn
            Me.FireAlarmOn.Checked = .FireAlarmOn
        End With
    End Sub
End Class
