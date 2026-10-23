Imports SemacV14

Public Class GetIControl

    Public Shared Function GetControl(ByVal strCMD As String) As iCommand
        Dim cmd As Define.CommandType = GetCommand(strCMD)
        If cmd = 0 Then Return New MethodAndFunctionDemoControl
        Dim ctr As iCommand = Nothing
        Select Case cmd
            Case Define.CommandType.UserDeletion
                ctr = New UserDeletionControl
            Case Define.CommandType.QueryThatAUserIDIsAlreadyAssigned
                ctr = New QueryUserIDIsAssignedControl
            Case Define.CommandType.QueryThatACardNoIsAlreadyAssigned
                ctr = New QueryThatACardNoIsAlreadyAssignedControl
            Case Define.CommandType.RegisterModifyUserData
                ctr = New RegisterUserControl
            Case Define.CommandType.GetUserData
                ctr = New GetUserDataControl
            Case Define.CommandType.SetBF50CardNo                       '0x09
                ctr = New SetBF50CardNoControl

                '3	System Setting Configuration
            Case Define.CommandType.SetNewTimeAndDate    '  0x11
                ctr = New SetNewDatetimeControl
            Case Define.CommandType.ChangeAdminCommonPassword  '0x14
                ctr = New ChangeAdminCommonPasswordControl
            Case Define.CommandType.GetAdminCommonPassword '0x15
                ctr = New GetAdminCommonPasswordControl
            Case Define.CommandType.ConfigureSystemParameter  '0x16
                ctr = New ConfigureSystemParameterControl
            Case Define.CommandType.GetSystemParameter        '0x17
                ctr = New GetSystemParameterControl
            Case Define.CommandType.SetWebLogonPassword    '0x18
                ctr = New SetWebLogonPasswordControl
            Case Define.CommandType.GetWebLogonPassword   '0x19
                ctr = New GetWebLogonPasswordControl
            Case Define.CommandType.SetMultiBadgeID '0x1A
                ctr = New SetMultiBadgeIDControl
            Case Define.CommandType.ScanFingerprintTemplateFromTerminal   '0x1F
                ctr = New ScanFingerprintTemplateFromTerminalControl
            Case Define.CommandType.SetOSDPStatus           '0x72
                ctr = New SetOSDPControl
            Case Define.CommandType.SetMifareKey  '0x98
                ctr = New SetMifareKeyControl

                'TimeSet
            Case Define.CommandType.AddTimeSet
                ctr = New AddTimeSetControl
            Case Define.CommandType.DeleteOneTimeSet
                ctr = New DeleteOneTimeSetControl
            Case Define.CommandType.GetOneTimeSet
                ctr = New GetOneTimeSetControl

                'TimeZone
            Case Define.CommandType.AddTimeZone
                ctr = New AddTimeZoneControl
            Case Define.CommandType.DeleteOneTimeZone
                ctr = New DeleteOneTimeZoneControl
            Case Define.CommandType.GetOneTimeZone
                ctr = New GetOneTimeZoneControl

                'Group
            Case Define.CommandType.AddGroup
                ctr = New AddGroupControl
            Case Define.CommandType.DeleteOneGroup
                ctr = New DeleteOneGroupControl
            Case Define.CommandType.GetOneGroup
                ctr = New GetOneGroupControl

                'Holiday
            Case Define.CommandType.AddHoliday
                ctr = New AddHolidayControl
            Case Define.CommandType.DeleteOneHoliday
                ctr = New DeleteOneHolidayControl

                'Door
            Case Define.CommandType.DoorSetting
                ctr = New DoorSettingControl
            Case Define.CommandType.GetDoorSetting
                ctr = New GetDoorSettingControl
                'Door Setting For BF
            Case Define.CommandType.DoorSettingForBF
                ctr = New DoorSettingForBFControl
            Case Define.CommandType.GetDoorSettingForBF
                ctr = New GetDoorSettingForBFControl

                'Relay for doorlock
            Case Define.CommandType.RelayRemoteControlForDoorLock
                ctr = New RelayRemoteControlForDoorLockControl

                'AlarmLevel
            Case Define.CommandType.SetAlarmLevel
                ctr = New SetAlarmLevelControl
            Case Define.CommandType.SetAlarmLevelV2
                ctr = New SetAlarmLevelV2Control

                'BF50 Relay No2 No3
            Case Define.CommandType.BF50RelayControlNo2No3
                ctr = New BF50RelayNo2No3Control

                'User Anti-Passback
            Case Define.CommandType.ChangeUserAntiPassBackLevel
                ctr = New ChangeUserAntiPassBackLevelControl
            Case Define.CommandType.GetCurrentUserAntiPassBackLevel
                ctr = New GetCurrentUserAntiPassBackLevelControl
                'Alarm Defense 
            Case Define.CommandType.ChangeAlarmDefenseState
                ctr = New ChangeAlarmDefenseStateControl
                'Alarm Email
            Case Define.CommandType.SetAlarmEmailAddress
                ctr = New SetAlarmEmailAddressControl

                'Pulse Open Door
            Case Define.CommandType.PulseOpenDoor
                ctr = New PulseOpenDoorControl

                'Log
            Case Define.CommandType.RetrievingAllLatestLogsOnTheSEMAC
                ctr = New RetrievingAllLatestLogsOnTheSEMACControl
            Case Define.CommandType.DeleteSpecifiedNoneRetrievedLogsOnTheSEMAC
                ctr = New DeleteSpecifiedNonRetrievedLogsOnTheSEMACControl
            Case Define.CommandType.RetrievingEntryExitLogByDate
                ctr = New RetrievingEntryExitLogByDateControl
                'WebPass IP
            Case Define.CommandType.SetWebpassIP
                ctr = New SetWebPassIPControl

                'Lift
            Case Define.CommandType.SetStartFloor
                ctr = New SetStartFloorControl
            Case Define.CommandType.SetAccessibleFloorForSpecifiedGroup
                ctr = New AccessibleFloorForSpecifiedGroupControl(AccessibleFloorForSpecifiedGroupControl.ActionType.Write)
            Case Define.CommandType.GetAccessibleFloorForSpecifiedGroup
                ctr = New AccessibleFloorForSpecifiedGroupControl(AccessibleFloorForSpecifiedGroupControl.ActionType.Read)
            Case Define.CommandType.RemotePulseOpenOneFloor
                ctr = New RemotePulseOpenOneFloorControl
            Case Define.CommandType.RemotePulseOpenMultiFloors
                ctr = New RemotePulseOpenMultiFloorsControl

                'other parameter
            Case Define.CommandType.SetParameter
                ctr = New SetParameterControl
            Case Define.CommandType.GetParameter
                ctr = New GetParameterControl

                'Function Key
            Case Define.CommandType.SetFunctionKeyDefinition
                ctr = New SetFunctionKeyDefinitionControl
            Case Define.CommandType.DeleteFunctionKeyDefinition
                ctr = New DeleteFunctionKeyDefinitionControl
            Case Define.CommandType.SetFunctionKeyTrigger
                ctr = New SetFunctionKeyTriggerControl
            Case Define.CommandType.DeleteFunctionKeyTrigger
                ctr = New DeleteFunctionKeyTriggerControl

                'Ring
            Case Define.CommandType.SetAllRingDefinition
                ctr = New SetAllRingDefinitionControl(SetAllRingDefinitionControl.ActionType.Write)
            Case Define.CommandType.GetAllRingDefinition
                ctr = New SetAllRingDefinitionControl(SetAllRingDefinitionControl.ActionType.Read)





            Case Else
                ctr = New CommonEmptyControl(cmd)
        End Select
        Return ctr
    End Function


    Private Shared Function GetCommand(ByVal strCMD As String) As Define.CommandType
        strCMD = strCMD.Substring(2, 2)
        Dim intCMD As Integer = Convert.ToInt32(strCMD, 16)
        Return intCMD
    End Function




End Class
