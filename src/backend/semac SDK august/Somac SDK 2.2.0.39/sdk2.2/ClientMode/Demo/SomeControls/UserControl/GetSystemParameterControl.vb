Imports SemacV14

Public Class GetSystemParameterControl
    Implements iCommand

    Sub New()

        InitializeComponent()

        For n As Integer = 1 To 8
            Me.cmb_CameraIndex.Items.Add(n.ToString)
        Next
        Me.cmb_CameraIndex.SelectedIndex = 0

        Me.rad_SemacID.Checked = True

    End Sub

    Public Function GetExecuteArgz(ByVal TerminalID As Integer, ByVal IP As String, Port As Integer) As SemacV14.Service.ExecuteArgz Implements iCommand.GetExecuteArgz
        Try
            Dim ty As Request.ConfigureSystemParameterRequest.ParameterType = Me.GetParameterType
            Dim re As New Request.GetSystemParameterRequest(TerminalID, ty)
            Select Case ty
                Case Request.ConfigureSystemParameterRequest.ParameterType.IPCameraIP
                    re.IPCameraIndex = CInt(Me.cmb_CameraIndex.SelectedItem.ToString)
                Case Else

            End Select

            Dim Ea As New Service.ExecuteArgz(re, IP, Port)

            Return Ea
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            Return Nothing
        End Try

    End Function


    Private Function GetParameterType() As Request.ConfigureSystemParameterRequest.ParameterType
        Dim ty As Request.ConfigureSystemParameterRequest.ParameterType

        If Me.rad_SemacID.Checked Then
            ty = Request.ConfigureSystemParameterRequest.ParameterType.SEMACID
        ElseIf Me.rad_SemacIPAddress.Checked Then
            ty = Request.ConfigureSystemParameterRequest.ParameterType.SEMACIPAddress
        ElseIf Me.rad_SemacSubnetMask.Checked Then
            ty = Request.ConfigureSystemParameterRequest.ParameterType.SEMACSubnetMask
        ElseIf Me.rad_SoftwareIPAddress.Checked Then
            ty = Request.ConfigureSystemParameterRequest.ParameterType.SoftwareIPAddress
        ElseIf Me.rad_WebManagementPort.Checked Then
            ty = Request.ConfigureSystemParameterRequest.ParameterType.WebManagementPort
        ElseIf Me.rad_WGReaderFormat.Checked Then
            ty = Request.ConfigureSystemParameterRequest.ParameterType.WGReaderFormat
        ElseIf Me.rad_SemacGateWay.Checked Then
            ty = Request.ConfigureSystemParameterRequest.ParameterType.SEMACGateway
        ElseIf Me.rad_SemacDNSServer.Checked Then
            ty = Request.ConfigureSystemParameterRequest.ParameterType.SEMACDNSServer
        ElseIf Me.rad_NextSemacIP.Checked Then
            ty = Request.ConfigureSystemParameterRequest.ParameterType.NextSEMACIP
        ElseIf Me.rad_ListenPortNumber.Checked Then
            ty = Request.ConfigureSystemParameterRequest.ParameterType.ListenPortNumber
        ElseIf Me.rad_IPCameraIP.Checked Then
            ty = Request.ConfigureSystemParameterRequest.ParameterType.IPCameraIP
        ElseIf Me.rad_ControlMode.Checked Then
            ty = Request.ConfigureSystemParameterRequest.ParameterType.ControlMode
        ElseIf Me.rad_AntiPassback.Checked Then
            ty = Request.ConfigureSystemParameterRequest.ParameterType.AntiPassBack
        ElseIf Me.rad_AntiDuress.Checked Then
            ty = Request.ConfigureSystemParameterRequest.ParameterType.AntiDuress
        ElseIf Me.rad_AlarmTriggerLevel.Checked Then
            ty = Request.ConfigureSystemParameterRequest.ParameterType.AlarmTriggerLevel
        ElseIf Me.rad_WorkingMode.Checked Then
            ty = Request.ConfigureSystemParameterRequest.ParameterType.WorkingMode

        ElseIf Me.rad_TitleOnLCD.Checked Then
            ty = Request.ConfigureSystemParameterRequest.ParameterType.TitleOnLCD
        ElseIf Me.rad_DoubleClockInControl.Checked Then
            ty = Request.ConfigureSystemParameterRequest.ParameterType.DoubleClockInControl
        ElseIf Me.rad_DoubleClockInterval.Checked Then
            ty = Request.ConfigureSystemParameterRequest.ParameterType.DoubleClockInterval
        ElseIf Me.rad_CardNoDisplay.Checked Then
            ty = Request.ConfigureSystemParameterRequest.ParameterType.CardNoDisplay
        ElseIf Me.rad_CardNoDisplayFormat.Checked Then
            ty = Request.ConfigureSystemParameterRequest.ParameterType.CardIDDisplayFormat
        ElseIf Me.rad_FunctionKeyTriggerMode.Checked Then
            ty = Request.ConfigureSystemParameterRequest.ParameterType.FunctionKeyTriggerMode
        ElseIf Me.rad_SecurityLevelSetting.Checked Then
            ty = Request.ConfigureSystemParameterRequest.ParameterType.SecurityLevelSetting
        ElseIf Me.rad_VerifyMode.Checked Then
            ty = Request.ConfigureSystemParameterRequest.ParameterType.VerifyMode

        ElseIf Me.radSoundForKeyPad.Checked Then
            ty = Request.ConfigureSystemParameterRequest.ParameterType.SoundForKeyPad
        ElseIf Me.radSoundForVerifyCard.Checked Then
            ty = Request.ConfigureSystemParameterRequest.ParameterType.SoundForVerifyCard
        ElseIf Me.radExternalReader.Checked Then
            ty = Request.ConfigureSystemParameterRequest.ParameterType.ExternalReader
        ElseIf Me.radLCDSleepTime.Checked Then
            ty = Request.ConfigureSystemParameterRequest.ParameterType.LCDSleepTime
        ElseIf Me.radAnnouncementOnLCD.Checked Then
            ty = Request.ConfigureSystemParameterRequest.ParameterType.AnnouncementOnLCD

        Else
            Throw New Exception("No parameter type selected!")
        End If
        Return ty
    End Function

End Class
