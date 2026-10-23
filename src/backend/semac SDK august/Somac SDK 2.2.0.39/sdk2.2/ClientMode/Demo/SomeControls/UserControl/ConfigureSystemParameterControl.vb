Imports SemacV14

Public Class ConfigureSystemParameterControl
    Implements iCommand

    Private Value As String = String.Empty

    Sub New()

        InitializeComponent()

        'Camera
        For n As Integer = 1 To 8
            Me.cmb_CameraIndex.Items.Add(n.ToString)
        Next
        Me.cmb_CameraIndex.SelectedIndex = 0
        Me.cmb_CameraType.Items.Add("VIVOTEK IP7131")
        Me.cmb_CameraType.Items.Add("VIVOTEK IP7133/7330")
        Me.cmb_CameraType.SelectedIndex = 0

        'WG Reader Format
        Me.cmb_WGReaderFormat.Items.Add("WG 26")
        Me.cmb_WGReaderFormat.Items.Add("WG 34")
        Me.cmb_WGReaderFormat.SelectedIndex = 0
        'Control Mode
        Me.cmb_ControlMode.Items.Add("Two Door(One Way)")
        Me.cmb_ControlMode.Items.Add("One Door(Two Way)")
        Me.cmb_ControlMode.SelectedIndex = 0
        'Anti Duress
        Me.cmb_AntiDuress.Items.Add("Disabled")
        Me.cmb_AntiDuress.Items.Add("Enabled")
        Me.cmb_AntiDuress.SelectedIndex = 0
        'Anti Passback
        Me.cmb_AntiPassback.Items.Add("Disabled")
        Me.cmb_AntiPassback.Items.Add("Enabled")
        Me.cmb_AntiPassback.SelectedIndex = 0
        'Alarm Trigger Level
        For n As Integer = 1 To 5
            Me.cmb_AlarmTriggerLevel.Items.Add(n.ToString)
        Next
        Me.cmb_AlarmTriggerLevel.SelectedIndex = 0
        'Working Mode
        Me.cmb_WorkingMode.Items.Add("Controller")
        Me.cmb_WorkingMode.Items.Add("Sub-Controlller")
        Me.cmb_WorkingMode.Items.Add("Dummy Reader")
        Me.cmb_WorkingMode.SelectedIndex = 0

        Me.rad_SemacID.Checked = True

        Me.cmb_DoubleClockInControl.Items.Add("Disalbed")
        Me.cmb_DoubleClockInControl.Items.Add("Enabled")

        Me.cmb_CardDisplay.Items.Add("Dec")
        Me.cmb_CardDisplay.Items.Add("Hex")
        Me.cmb_CardDisplayFormat.Items.Add("RawData")
        Me.cmb_CardDisplayFormat.Items.Add("Facility Code+ID")

        Me.cmb_FunctionKeyTriggerMode.Items.Add("Auto Fkey Mode")
        Me.cmb_FunctionKeyTriggerMode.Items.Add("Manual Mode")


        Me.cmb_SecurityLevelSetting.Items.Add("1/10,000")
        Me.cmb_SecurityLevelSetting.Items.Add("1/100,000")
        Me.cmb_SecurityLevelSetting.Items.Add("1/1,000,000")
        Me.cmb_SecurityLevelSetting.Items.Add("1/10,000,000")
        Me.cmb_SecurityLevelSetting.Items.Add("1/100,000,000")
        Me.cmb_SecurityLevelSetting.Items.Add("3/10,000")
        Me.cmb_SecurityLevelSetting.Items.Add("3/100,000")
        Me.cmb_SecurityLevelSetting.Items.Add("3/1,000,000")
        Me.cmb_SecurityLevelSetting.Items.Add("3/10,000,000")
        Me.cmb_SecurityLevelSetting.Items.Add("3/100,000,000")
        Me.cmb_SecurityLevelSetting.Items.Add("Auto Normal")
        Me.cmb_SecurityLevelSetting.Items.Add("Auto Secure")

        Me.cmb_VerifyMode.Items.Add("Door")
        Me.cmb_VerifyMode.Items.Add("User")
    End Sub

    Public Function GetExecuteArgz(ByVal TerminalID As Integer, ByVal IP As String, Port As Integer) As SemacV14.Service.ExecuteArgz Implements iCommand.GetExecuteArgz
        Try
            Dim ty As Request.ConfigureSystemParameterRequest.ParameterType = Me.GetParameterType
            If String.IsNullOrEmpty(Value) Then
                MessageBox.Show("Please input data")
                Return Nothing
            End If

            Dim re As New Request.ConfigureSystemParameterRequest(TerminalID, ty)
            re.Value = Me.Value

            Dim Ea As New Service.ExecuteArgz(re, IP, Port)

            Return Ea
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            Return Nothing
        End Try

    End Function


    Private Function GetParameterType() As Request.ConfigureSystemParameterRequest.ParameterType
        Dim ty As Request.ConfigureSystemParameterRequest.ParameterType
        Value = String.Empty

        If Me.rad_SemacID.Checked Then
            ty = Request.ConfigureSystemParameterRequest.ParameterType.SEMACID
            Value = Me.txt_SemacID.Text
        ElseIf Me.rad_SaveConfiguration.Checked Then
            ty = Request.ConfigureSystemParameterRequest.ParameterType.SaveConfiguration
            Value = "save"
        ElseIf Me.rad_SemacIPAddress.Checked Then
            ty = Request.ConfigureSystemParameterRequest.ParameterType.SEMACIPAddress
            Value = Me.txt_SEMACIPAddress.Text
        ElseIf Me.rad_SemacSubnetMask.Checked Then
            ty = Request.ConfigureSystemParameterRequest.ParameterType.SEMACSubnetMask
            Value = Me.txt_SemacSubnetMask.Text
        ElseIf Me.rad_SoftwareIPAddress.Checked Then
            ty = Request.ConfigureSystemParameterRequest.ParameterType.SoftwareIPAddress
            Value = Me.txt_SoftwareIPAddress.Text
        ElseIf Me.rad_WebManagementPort.Checked Then
            ty = Request.ConfigureSystemParameterRequest.ParameterType.WebManagementPort
            Value = Me.txt_WebManagementPort.Text
        ElseIf Me.rad_WGReaderFormat.Checked Then
            ty = Request.ConfigureSystemParameterRequest.ParameterType.WGReaderFormat
            Select Case Me.cmb_WGReaderFormat.SelectedIndex
                Case 0
                    Value = CInt(Define.WGReaderType.WG26) ' 0   'WG 26
                Case 1
                    Value = CInt(Define.WGReaderType.WG34)   '1   'WG 34
            End Select
        ElseIf Me.rad_SemacGateWay.Checked Then
            ty = Request.ConfigureSystemParameterRequest.ParameterType.SEMACGateway
            Value = Me.txt_SemacGateWay.Text
        ElseIf Me.rad_SemacDNSServer.Checked Then
            ty = Request.ConfigureSystemParameterRequest.ParameterType.SEMACDNSServer
            Value = Me.txt_SemacDNSServer.Text
        ElseIf Me.rad_NextSemacIP.Checked Then
            ty = Request.ConfigureSystemParameterRequest.ParameterType.NextSEMACIP
            Value = Me.txt_NextSemacIP.Text
        ElseIf Me.rad_ListenPortNumber.Checked Then
            ty = Request.ConfigureSystemParameterRequest.ParameterType.ListenPortNumber
            Value = Me.txt_ListenPortNumber.Text
        ElseIf Me.rad_IPCameraIP.Checked Then
            ty = Request.ConfigureSystemParameterRequest.ParameterType.IPCameraIP
            '  index|IP|Port|Type
            Value = Me.cmb_CameraIndex.SelectedItem.ToString & "|" & Me.txt_CameraIPAddress.Text & "|" & Me.txt_CameraPort.Text & "|"
            Select Case Me.cmb_CameraType.SelectedIndex
                Case 0
                    Value &= CInt(Request.ConfigureSystemParameterRequest.IPCameraType.VivotekIP7131).ToString
                Case 1
                    Value &= CInt(Request.ConfigureSystemParameterRequest.IPCameraType.VivotekIP7133or7330).ToString
            End Select
        ElseIf Me.rad_ControlMode.Checked Then
            ty = Request.ConfigureSystemParameterRequest.ParameterType.ControlMode
            Select Case cmb_ControlMode.SelectedIndex
                Case 0
                    Value = CInt(Request.ConfigureSystemParameterRequest.ControlMode.TwoDoorOneWay)
                Case 1
                    Value = CInt(Request.ConfigureSystemParameterRequest.ControlMode.OneDoorTwoWay)
            End Select
        ElseIf Me.rad_AntiPassback.Checked Then
            ty = Request.ConfigureSystemParameterRequest.ParameterType.AntiPassBack
            Select Case cmb_AntiPassback.SelectedIndex
                Case 0
                    Value = CInt(Define.EnabledDisabledType.Disabled)
                Case 1
                    Value = CInt(Define.EnabledDisabledType.Enabled)
            End Select
            Value &= "|" & Me.txt_AntiPassBackTime.Text
        ElseIf Me.rad_AntiDuress.Checked Then
            ty = Request.ConfigureSystemParameterRequest.ParameterType.AntiDuress
            Select Case cmb_AntiDuress.SelectedIndex
                Case 0
                    Value = CInt(Define.EnabledDisabledType.Disabled)
                Case 1
                    Value = CInt(Define.EnabledDisabledType.Enabled)
            End Select
            Value &= "|" & Me.txt_AntiDuressPassword.Text
        ElseIf Me.rad_AlarmTriggerLevel.Checked Then
            ty = Request.ConfigureSystemParameterRequest.ParameterType.AlarmTriggerLevel
            Value = Me.cmb_AlarmTriggerLevel.SelectedItem.ToString
        ElseIf Me.rad_WorkingMode.Checked Then
            ty = Request.ConfigureSystemParameterRequest.ParameterType.WorkingMode
            Select Case Me.cmb_WorkingMode.SelectedIndex
                Case 0
                    Value = CInt(Request.ConfigureSystemParameterRequest.WorkingMode.Controlleer)
                Case 1
                    Value = CInt(Request.ConfigureSystemParameterRequest.WorkingMode.SubControlller)
                Case 2
                    Value = CInt(Request.ConfigureSystemParameterRequest.WorkingMode.DummyReader)
            End Select

        ElseIf Me.rad_TitleOnLCD.Checked Then
            ty = Request.ConfigureSystemParameterRequest.ParameterType.TitleOnLCD
            Value = Me.txt_TitleOnLCD.Text.Trim
        ElseIf Me.rad_DoubleClockInControl.Checked Then
            ty = Request.ConfigureSystemParameterRequest.ParameterType.DoubleClockInControl
            Value = Me.cmb_DoubleClockInControl.SelectedIndex
        ElseIf Me.rad_DoubleClockInterval.Checked Then
            ty = Request.ConfigureSystemParameterRequest.ParameterType.DoubleClockInterval
            Value = Me.txt_DoubleClockInterval.Text.Trim
        ElseIf Me.rad_CardNoDisplay.Checked Then
            ty = Request.ConfigureSystemParameterRequest.ParameterType.CardNoDisplay
            Value = Me.cmb_CardDisplay.SelectedIndex
        ElseIf Me.rad_CardNoDisplayFormat.Checked Then
            ty = Request.ConfigureSystemParameterRequest.ParameterType.CardIDDisplayFormat
            Value = Me.cmb_CardDisplayFormat.SelectedIndex
        ElseIf Me.rad_FunctionKeyTriggerMode.Checked Then
            ty = Request.ConfigureSystemParameterRequest.ParameterType.FunctionKeyTriggerMode
            Value = Me.cmb_FunctionKeyTriggerMode.SelectedIndex
        ElseIf Me.rad_SecurityLevelSetting.Checked Then
            ty = Request.ConfigureSystemParameterRequest.ParameterType.SecurityLevelSetting
            Select Case Me.cmb_SecurityLevelSetting.SelectedIndex
                Case 0
                    Value = "51"
                Case 1
                    Value = "52"
                Case 2
                    Value = "53"
                Case 3
                    Value = "54"
                Case 4
                    Value = "55"
                Case 5
                    Value = "66"
                Case 6
                    Value = "67"
                Case 7
                    Value = "68"
                Case 8
                    Value = "69"
                Case 9
                    Value = "70"
                Case 10
                    Value = "80"
                Case 11
                    Value = "81"

            End Select
        ElseIf Me.rad_VerifyMode.Checked Then
            ty = Request.ConfigureSystemParameterRequest.ParameterType.VerifyMode
            Select Case Me.cmb_VerifyMode.SelectedIndex
                Case 0
                    Value = "0"
                Case 1
                    Value = "1"
            End Select


        ElseIf Me.radSoundForKeyPad.Checked Then
            ty = Request.ConfigureSystemParameterRequest.ParameterType.SoundForKeyPad
            Value = Me.cmbSoundForKeyPad.SelectedIndex.ToString
        ElseIf Me.radSoundForVerifyCard.Checked Then
            ty = Request.ConfigureSystemParameterRequest.ParameterType.SoundForVerifyCard
            Value = Me.cmbSoundForVerifyCard.SelectedIndex.ToString
        ElseIf Me.radExternalReader.Checked Then
            ty = Request.ConfigureSystemParameterRequest.ParameterType.ExternalReader
            Value = Me.cmbExternalReader.SelectedIndex.ToString
        ElseIf Me.radLCDSleepTime.Checked Then
            ty = Request.ConfigureSystemParameterRequest.ParameterType.LCDSleepTime
            Value = Me.txtLCDSleepTime.Text
        ElseIf Me.radAnnouncementOnLCD.Checked Then
            ty = Request.ConfigureSystemParameterRequest.ParameterType.AnnouncementOnLCD
            Value = Me.txtAnnouncement1.Text & "|" & Me.txtAnnouncement2.Text


        Else
            Throw New Exception("No parameter type selected!")
        End If
        Return ty
    End Function




 
End Class
