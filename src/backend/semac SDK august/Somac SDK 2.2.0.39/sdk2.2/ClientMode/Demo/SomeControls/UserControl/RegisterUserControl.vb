Imports SemacV14

Public Class RegisterUserControl
    Implements iCommand

    Private Fp01() As Byte = Nothing   'First Fingerprint
    Private Fp02() As Byte = Nothing   'Second Fingerprint

    Private faceBuffer() As Byte = Nothing  'face buffer

    Sub New()

        InitializeComponent()

        For n As Integer = 0 To 1
            Me.cbo_Group01.Items.Add(n.ToString)
            Me.cbo_Group02.Items.Add(n.ToString)
            Me.cbo_Group03.Items.Add(n.ToString)
            Me.cbo_Group04.Items.Add(n.ToString)
        Next

        Me.cbo_BypassTimeZoneLevel.Items.Add("None")
        For n As Integer = 1 To 10
            Me.cbo_BypassTimeZoneLevel.Items.Add("LV" & n.ToString)
        Next
        Me.cbo_Group01.SelectedIndex = 1
        Me.cbo_Group02.SelectedIndex = 0
        Me.cbo_Group03.SelectedIndex = 0
        Me.cbo_Group04.SelectedIndex = 0

        Me.cbo_UserType.SelectedIndex = 0
        Me.cbo_BypassTimeZoneLevel.SelectedIndex = 0

        Me.chk_UserEnabled.Checked = True
        Me.chk_OverWrite.Checked = True

        Me.cbo_FPSize.SelectedIndex = 0

        For n As Integer = 0 To 1
            Me.cbo_TimeZoneID.Items.Add(n.ToString)
        Next
        Me.cbo_TimeZoneID.SelectedIndex = 0

        For Each s As String In [Enum].GetNames(GetType(Define.VerifyMode))
            Me.cbo_VerifyMode.Items.Add(s)
        Next
        Me.cbo_VerifyMode.SelectedIndex = 0

    End Sub


    Public Function GetExecuteArgz(ByVal TerminalID As Integer, ByVal IP As String, Port As Integer) As SemacV14.Service.ExecuteArgz Implements iCommand.GetExecuteArgz
        If Func.IsNumericAndNotEmpty(Me.txt_UserID) = False Then Return Nothing
        If Func.IsNumericOrEmpty(Me.txt_CardNo) = False Then Return Nothing
        If Func.IsNumericOrEmpty(Me.txt_PersonalPassword) = False Then Return Nothing

        Try
            Dim re As New Request.RegisterModifyUserDataRequest(TerminalID)

            re.UserID = CUInt(Me.txt_UserID.Text)
            re.EmployeeID = Me.txt_EmployeeID.Text
            re.OverWrite = Me.chk_OverWrite.Checked
            re.CardNo = Me.txt_CardNo.Text.Trim
            re.UserName = Me.txt_Name.Text
            re.CheckExpire = Me.chk_CheckExpire.Checked
            re.ExpiredFrom = Me.dtp_ExpireFrom.Value
            re.ExpiredTo = Me.dtp_ExpireTo.Value
            re.EnabledStatus = Me.chk_UserEnabled.Checked
            re.UserType = Me.cbo_UserType.SelectedIndex
            re.Group01 = Me.cbo_Group01.SelectedIndex
            re.Group02 = Me.cbo_Group02.SelectedIndex
            re.Group03 = Me.cbo_Group03.SelectedIndex
            re.Group04 = Me.cbo_Group04.SelectedIndex
            re.BypassTimeZoneLevel = Me.cbo_BypassTimeZoneLevel.SelectedIndex
            re.PersonalPassword = Me.txt_PersonalPassword.Text


            'set TimeZone for user,Only for terminals of AC Series
            re.TimeZoneID = CInt(Me.cbo_TimeZoneID.Text)   'Access TimeZoneID

            'set verify mode for user,Only for terminals of both AC and TA Series
            re.VerifyMode = [Enum].Parse(GetType(Define.VerifyMode), Me.cbo_VerifyMode.SelectedItem.ToString) 'VerifyMode


            'Fingerprint
            'If fingerprints are needed,do it like this;if no fingerprint,just skip it.
            re.FingerSize = CUShort(Me.cbo_FPSize.Text)     'Size of each fingerprint 
            re.FPList(0) = Fp01   'First One
            re.FPList(1) = Fp02  'Second one

            'If face data needed
            re.FaceBuffer = Me.faceBuffer

            Dim Ea As New Service.ExecuteArgz(re, IP, Port)

            Return Ea
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            Return Nothing
        End Try
    End Function

    'This is an example.
    'It tells how to scan fingerprint from BF terminal and register it for one user.
    'you can ignore it if you don't use fingerprint
    'Scan fingerprint01 from BF temrinal
    Private Sub btnReadFP01_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnReadFP01.Click
        Fp01 = Me.GetOneFP
        If Not IsNothing(Fp01) Then
            MessageBox.Show("Success!")
        Else
            MessageBox.Show("Failed")
        End If
    End Sub

    'Scan fingerprint02 from BF terminal
    Private Sub btnReadFP02_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnReadFP02.Click
        Me.Fp02 = Me.GetOneFP
        If Not IsNothing(Fp02) Then
            MessageBox.Show("Success!")
        Else
            MessageBox.Show("Failed")
        End If
    End Sub

    Private Function GetOneFP() As Byte()
        Dim B() As Byte = Nothing
        Dim re As New Request.ScanFingerprintTemplateFromTerminalRequest(Func.currentTid)
        re.FPAmount = 1
        Dim Ea As New Service.ExecuteArgz(re, Func.currentIP, Func.currentPort)
        Dim act As New TCPClient.ExecuteMan(Ea)
        Ea = act.SendAndReceive
        If Ea.IsCompleted = True Then
            Dim En As Entity.ScanFingerprintTemplateFromTerminalEntity = Ea.CallbackEntity
            B = En.FPData1
        Else
            MessageBox.Show(Ea.ErrorMessage)
        End If
        Return B
    End Function

    Private Sub btnReadFace_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnReadFace.Click
        Dim re As New Request.ScanFingerprintTemplateFromTerminalRequest(Func.currentTid)
        re.DataType = Request.ScanFingerprintTemplateFromTerminalRequest.TypeOfData.Face
        Dim Ea As New Service.ExecuteArgz(re, Func.currentIP, Func.currentPort)
        Dim act As New TCPClient.ExecuteMan(Ea)
        Ea = act.SendAndReceive
        If Ea.IsCompleted = True Then
            Dim En As Entity.ScanFingerprintTemplateFromTerminalEntity = Ea.CallbackEntity
            Me.faceBuffer = En.FPData1
            MessageBox.Show("Success!")
        Else
            MessageBox.Show(Ea.ErrorMessage)
        End If
    End Sub



End Class
