Imports SemacV14


Public Class SetAllRingDefinitionControl
    Implements iCommand


    Private lblTime(29) As Label   '时间1
    Private lblDot(29) As Label    ':
    Private txtHour(29) As TextBox   '时
    Private txtMinute(29) As TextBox    '分

    Private RingEn As SemacV14.Entity.RingDefinitionEntity = Nothing

    Private LastSelectedIndex As Integer = 0

    Private Act As ActionType

    Sub New(ByVal Action As ActionType)
        InitializeComponent()
        Act = Action
        ini()

        RingEn = New SemacV14.Entity.RingDefinitionEntity

    End Sub

    Enum ActionType
        Read
        Write
    End Enum

    Private Sub ini()
        'Week list
        Me.cbo_WeekDay.Items.Add("Monday")
        Me.cbo_WeekDay.Items.Add("Tuesday")
        Me.cbo_WeekDay.Items.Add("Wednesday")
        Me.cbo_WeekDay.Items.Add("Thursday")
        Me.cbo_WeekDay.Items.Add("Friday")
        Me.cbo_WeekDay.Items.Add("Saturday")
        Me.cbo_WeekDay.Items.Add("Sunday")
        Me.cbo_WeekDay.Items.Add("Holiday")
        Me.cbo_WeekDay.SelectedIndex = 0
        Me.LastSelectedIndex = 0

        'Time controls
        For n As Integer = 0 To 29
            Me.lblTime(n) = New Label
            With lblTime(n)
                .AutoSize = False
                .TextAlign = ContentAlignment.MiddleRight
                .Size = New Size(60, 12)
                .Text = "Time" & (n + 1)
            End With

            Me.lblDot(n) = New Label
            With lblDot(n)
                .AutoSize = False
                .Size = New Size(10, 12)
                .Text = ":"
            End With

            Me.txtHour(n) = New TextBox
            With txtHour(n)
                .Size = New Size(28, 21)
                .MaxLength = 2
            End With

            Me.txtMinute(n) = New TextBox
            With txtMinute(n)
                .Size = New Size(28, 21)
                .MaxLength = 2
            End With

            If n = 0 Then
                Me.lblTime(n).Location = New Point(13, 40)
            Else
                Me.lblTime(n).Location = New Point(13, lblTime(n - 1).Top + lblTime(n).Height + 10)
            End If

            Me.txtHour(n).Location = New Point(Me.lblTime(n).Left + lblTime(n).Width, lblTime(n).Top)
            Me.lblDot(n).Location = New Point(txtHour(n).Left + txtHour(n).Width, lblTime(n).Top)
            Me.txtMinute(n).Location = New Point(lblDot(n).Left + lblDot(n).Width, lblTime(n).Top)

            Me.Panel2.Controls.Add(lblTime(n))
            Me.Panel2.Controls.Add(txtHour(n))
            Me.Panel2.Controls.Add(lblDot(n))
            Me.Panel2.Controls.Add(txtMinute(n))
        Next
    End Sub

    Public Function GetExecuteArgz(ByVal TerminalID As Integer, ByVal IP As String, Port As Integer) As SemacV14.Service.ExecuteArgz Implements iCommand.GetExecuteArgz
        Try
            Select Case Me.Act
                Case ActionType.Read
                    Dim re As New Request.CommonRequest(TerminalID, Define.CommandType.GetAllRingDefinition)
                    Dim Ea As New Service.ExecuteArgz(re, IP, Port)
                    Dim wrk As New TCPClient.ExecuteMan(Ea)
                    Ea = wrk.SendAndReceive
                    If Ea.IsCompleted = True Then
                        Me.RingEn = Ea.CallbackEntity
                        Me.ReadEn()  'display
                    Else
                        MessageBox.Show(Ea.ErrorMessage)
                    End If
                    Return Nothing
                Case ActionType.Write
                    Me.WriteEn()
                    Dim re As New Request.SetAllRingDefinitionRequest(TerminalID, Me.RingEn)
                    Dim Ea As New Service.ExecuteArgz(re, IP, Port)
                    Return Ea
            End Select
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            Return Nothing
        End Try
        Return Nothing
    End Function

    Private Sub GetRingEn(ByRef En As SemacV14.Entity.RingDefinitionEntity.TimeGroup)
        Me.txtHour(0).Text = IIf(En.Time1.Hour = &HFF, "", En.Time1.Hour) : Me.txtMinute(0).Text = IIf(En.Time1.Minute = &HFF, "", En.Time1.Minute)
        Me.txtHour(1).Text = IIf(En.Time2.Hour = &HFF, "", En.Time2.Hour) : Me.txtMinute(1).Text = IIf(En.Time2.Minute = &HFF, "", En.Time2.Minute)
        Me.txtHour(2).Text = IIf(En.Time3.Hour = &HFF, "", En.Time3.Hour) : Me.txtMinute(2).Text = IIf(En.Time3.Minute = &HFF, "", En.Time3.Minute)
        Me.txtHour(3).Text = IIf(En.Time4.Hour = &HFF, "", En.Time4.Hour) : Me.txtMinute(3).Text = IIf(En.Time4.Minute = &HFF, "", En.Time4.Minute)
        Me.txtHour(4).Text = IIf(En.Time5.Hour = &HFF, "", En.Time5.Hour) : Me.txtMinute(4).Text = IIf(En.Time5.Minute = &HFF, "", En.Time5.Minute)
        Me.txtHour(5).Text = IIf(En.Time6.Hour = &HFF, "", En.Time6.Hour) : Me.txtMinute(5).Text = IIf(En.Time6.Minute = &HFF, "", En.Time6.Minute)
        Me.txtHour(6).Text = IIf(En.Time7.Hour = &HFF, "", En.Time7.Hour) : Me.txtMinute(6).Text = IIf(En.Time7.Minute = &HFF, "", En.Time7.Minute)
        Me.txtHour(7).Text = IIf(En.Time8.Hour = &HFF, "", En.Time8.Hour) : Me.txtMinute(7).Text = IIf(En.Time8.Minute = &HFF, "", En.Time8.Minute)
        Me.txtHour(8).Text = IIf(En.Time9.Hour = &HFF, "", En.Time9.Hour) : Me.txtMinute(8).Text = IIf(En.Time9.Minute = &HFF, "", En.Time9.Minute)
        Me.txtHour(9).Text = IIf(En.Time10.Hour = &HFF, "", En.Time10.Hour) : Me.txtMinute(9).Text = IIf(En.Time10.Minute = &HFF, "", En.Time10.Minute)
        Me.txtHour(10).Text = IIf(En.Time11.Hour = &HFF, "", En.Time11.Hour) : Me.txtMinute(10).Text = IIf(En.Time11.Minute = &HFF, "", En.Time11.Minute)
        Me.txtHour(11).Text = IIf(En.Time12.Hour = &HFF, "", En.Time12.Hour) : Me.txtMinute(11).Text = IIf(En.Time12.Minute = &HFF, "", En.Time12.Minute)
        Me.txtHour(12).Text = IIf(En.Time13.Hour = &HFF, "", En.Time13.Hour) : Me.txtMinute(12).Text = IIf(En.Time13.Minute = &HFF, "", En.Time13.Minute)
        Me.txtHour(13).Text = IIf(En.Time14.Hour = &HFF, "", En.Time14.Hour) : Me.txtMinute(13).Text = IIf(En.Time14.Minute = &HFF, "", En.Time14.Minute)
        Me.txtHour(14).Text = IIf(En.Time15.Hour = &HFF, "", En.Time15.Hour) : Me.txtMinute(14).Text = IIf(En.Time15.Minute = &HFF, "", En.Time15.Minute)
        Me.txtHour(15).Text = IIf(En.Time16.Hour = &HFF, "", En.Time16.Hour) : Me.txtMinute(15).Text = IIf(En.Time16.Minute = &HFF, "", En.Time16.Minute)
        Me.txtHour(16).Text = IIf(En.Time17.Hour = &HFF, "", En.Time17.Hour) : Me.txtMinute(16).Text = IIf(En.Time17.Minute = &HFF, "", En.Time17.Minute)
        Me.txtHour(17).Text = IIf(En.Time18.Hour = &HFF, "", En.Time18.Hour) : Me.txtMinute(17).Text = IIf(En.Time18.Minute = &HFF, "", En.Time18.Minute)
        Me.txtHour(18).Text = IIf(En.Time19.Hour = &HFF, "", En.Time19.Hour) : Me.txtMinute(18).Text = IIf(En.Time19.Minute = &HFF, "", En.Time19.Minute)
        Me.txtHour(19).Text = IIf(En.Time20.Hour = &HFF, "", En.Time20.Hour) : Me.txtMinute(19).Text = IIf(En.Time20.Minute = &HFF, "", En.Time20.Minute)
        Me.txtHour(20).Text = IIf(En.Time21.Hour = &HFF, "", En.Time21.Hour) : Me.txtMinute(20).Text = IIf(En.Time21.Minute = &HFF, "", En.Time21.Minute)
        Me.txtHour(21).Text = IIf(En.Time22.Hour = &HFF, "", En.Time22.Hour) : Me.txtMinute(21).Text = IIf(En.Time22.Minute = &HFF, "", En.Time22.Minute)
        Me.txtHour(22).Text = IIf(En.Time23.Hour = &HFF, "", En.Time23.Hour) : Me.txtMinute(22).Text = IIf(En.Time23.Minute = &HFF, "", En.Time23.Minute)
        Me.txtHour(23).Text = IIf(En.Time24.Hour = &HFF, "", En.Time24.Hour) : Me.txtMinute(23).Text = IIf(En.Time24.Minute = &HFF, "", En.Time24.Minute)
        Me.txtHour(24).Text = IIf(En.Time25.Hour = &HFF, "", En.Time25.Hour) : Me.txtMinute(24).Text = IIf(En.Time25.Minute = &HFF, "", En.Time25.Minute)
        Me.txtHour(25).Text = IIf(En.Time26.Hour = &HFF, "", En.Time26.Hour) : Me.txtMinute(25).Text = IIf(En.Time26.Minute = &HFF, "", En.Time26.Minute)
        Me.txtHour(26).Text = IIf(En.Time27.Hour = &HFF, "", En.Time27.Hour) : Me.txtMinute(26).Text = IIf(En.Time27.Minute = &HFF, "", En.Time27.Minute)
        Me.txtHour(27).Text = IIf(En.Time28.Hour = &HFF, "", En.Time28.Hour) : Me.txtMinute(27).Text = IIf(En.Time28.Minute = &HFF, "", En.Time28.Minute)
        Me.txtHour(28).Text = IIf(En.Time29.Hour = &HFF, "", En.Time29.Hour) : Me.txtMinute(28).Text = IIf(En.Time29.Minute = &HFF, "", En.Time29.Minute)
        Me.txtHour(29).Text = IIf(En.Time30.Hour = &HFF, "", En.Time30.Hour) : Me.txtMinute(29).Text = IIf(En.Time30.Minute = &HFF, "", En.Time30.Minute)
        Me.txtRingTime.Text = En.RingTime
    End Sub

    Private Sub cbo_WeekDay_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbo_WeekDay.SelectedIndexChanged
        If IsNothing(Me.RingEn) Then Exit Sub
        'write
        Me.WriteEn()

        Me.LastSelectedIndex = Me.cbo_WeekDay.SelectedIndex
        'read
        Me.ReadEn()
    End Sub

    Private Sub ReadEn()
        If IsNothing(Me.RingEn) Then Exit Sub
        Select Case Me.cbo_WeekDay.SelectedIndex
            Case 0
                Me.GetRingEn(Me.RingEn.Monday)
            Case 1
                Me.GetRingEn(Me.RingEn.Tuesday)
            Case 2
                Me.GetRingEn(Me.RingEn.Wednesday)
            Case 3
                Me.GetRingEn(Me.RingEn.Thursday)
            Case 4
                Me.GetRingEn(Me.RingEn.Friday)
            Case 5
                Me.GetRingEn(Me.RingEn.Saturday)
            Case 6
                Me.GetRingEn(Me.RingEn.Sunday)
            Case 7
                Me.GetRingEn(Me.RingEn.Holiday)
        End Select
    End Sub


    Private Sub WriteEn()
        If Not IsNothing(Me.RingEn) Then
            Select Case Me.LastSelectedIndex
                Case 0
                    Me.SetRingEn(Me.RingEn.Monday)
                Case 1
                    Me.SetRingEn(Me.RingEn.Tuesday)
                Case 2
                    Me.SetRingEn(Me.RingEn.Wednesday)
                Case 3
                    Me.SetRingEn(Me.RingEn.Thursday)
                Case 4
                    Me.SetRingEn(Me.RingEn.Friday)
                Case 5
                    Me.SetRingEn(Me.RingEn.Saturday)
                Case 6
                    Me.SetRingEn(Me.RingEn.Sunday)
                Case 7
                    Me.SetRingEn(Me.RingEn.Holiday)
            End Select
        End If

    End Sub

    Private Sub SetRingEn(ByRef En As SemacV14.Entity.RingDefinitionEntity.TimeGroup)
        En.Time1.Hour = IIf(String.IsNullOrEmpty(Me.txtHour(0).Text), &HFF, txtHour(0).Text) : En.Time1.Minute = IIf(String.IsNullOrEmpty(Me.txtMinute(0).Text), &HFF, txtMinute(0).Text)
        En.Time2.Hour = IIf(String.IsNullOrEmpty(Me.txtHour(1).Text), &HFF, txtHour(1).Text) : En.Time2.Minute = IIf(String.IsNullOrEmpty(Me.txtMinute(1).Text), &HFF, txtMinute(1).Text)
        En.Time3.Hour = IIf(String.IsNullOrEmpty(Me.txtHour(2).Text), &HFF, txtHour(2).Text) : En.Time3.Minute = IIf(String.IsNullOrEmpty(Me.txtMinute(2).Text), &HFF, txtMinute(2).Text)
        En.Time4.Hour = IIf(String.IsNullOrEmpty(Me.txtHour(3).Text), &HFF, txtHour(3).Text) : En.Time4.Minute = IIf(String.IsNullOrEmpty(Me.txtMinute(3).Text), &HFF, txtMinute(3).Text)
        En.Time5.Hour = IIf(String.IsNullOrEmpty(Me.txtHour(4).Text), &HFF, txtHour(4).Text) : En.Time5.Minute = IIf(String.IsNullOrEmpty(Me.txtMinute(4).Text), &HFF, txtMinute(4).Text)
        En.Time6.Hour = IIf(String.IsNullOrEmpty(Me.txtHour(5).Text), &HFF, txtHour(5).Text) : En.Time6.Minute = IIf(String.IsNullOrEmpty(Me.txtMinute(5).Text), &HFF, txtMinute(5).Text)
        En.Time7.Hour = IIf(String.IsNullOrEmpty(Me.txtHour(6).Text), &HFF, txtHour(6).Text) : En.Time7.Minute = IIf(String.IsNullOrEmpty(Me.txtMinute(6).Text), &HFF, txtMinute(6).Text)
        En.Time8.Hour = IIf(String.IsNullOrEmpty(Me.txtHour(7).Text), &HFF, txtHour(7).Text) : En.Time8.Minute = IIf(String.IsNullOrEmpty(Me.txtMinute(7).Text), &HFF, txtMinute(7).Text)
        En.Time9.Hour = IIf(String.IsNullOrEmpty(Me.txtHour(8).Text), &HFF, txtHour(8).Text) : En.Time9.Minute = IIf(String.IsNullOrEmpty(Me.txtMinute(8).Text), &HFF, txtMinute(8).Text)
        En.Time10.Hour = IIf(String.IsNullOrEmpty(Me.txtHour(9).Text), &HFF, txtHour(9).Text) : En.Time10.Minute = IIf(String.IsNullOrEmpty(Me.txtMinute(9).Text), &HFF, txtMinute(9).Text)
        En.Time11.Hour = IIf(String.IsNullOrEmpty(Me.txtHour(10).Text), &HFF, txtHour(10).Text) : En.Time11.Minute = IIf(String.IsNullOrEmpty(Me.txtMinute(10).Text), &HFF, txtMinute(10).Text)
        En.Time12.Hour = IIf(String.IsNullOrEmpty(Me.txtHour(11).Text), &HFF, txtHour(11).Text) : En.Time12.Minute = IIf(String.IsNullOrEmpty(Me.txtMinute(11).Text), &HFF, txtMinute(11).Text)
        En.Time13.Hour = IIf(String.IsNullOrEmpty(Me.txtHour(12).Text), &HFF, txtHour(12).Text) : En.Time13.Minute = IIf(String.IsNullOrEmpty(Me.txtMinute(12).Text), &HFF, txtMinute(12).Text)
        En.Time14.Hour = IIf(String.IsNullOrEmpty(Me.txtHour(13).Text), &HFF, txtHour(13).Text) : En.Time14.Minute = IIf(String.IsNullOrEmpty(Me.txtMinute(13).Text), &HFF, txtMinute(13).Text)
        En.Time15.Hour = IIf(String.IsNullOrEmpty(Me.txtHour(14).Text), &HFF, txtHour(14).Text) : En.Time15.Minute = IIf(String.IsNullOrEmpty(Me.txtMinute(14).Text), &HFF, txtMinute(14).Text)
        En.Time16.Hour = IIf(String.IsNullOrEmpty(Me.txtHour(15).Text), &HFF, txtHour(15).Text) : En.Time16.Minute = IIf(String.IsNullOrEmpty(Me.txtMinute(15).Text), &HFF, txtMinute(15).Text)
        En.Time17.Hour = IIf(String.IsNullOrEmpty(Me.txtHour(16).Text), &HFF, txtHour(16).Text) : En.Time17.Minute = IIf(String.IsNullOrEmpty(Me.txtMinute(16).Text), &HFF, txtMinute(16).Text)
        En.Time18.Hour = IIf(String.IsNullOrEmpty(Me.txtHour(17).Text), &HFF, txtHour(17).Text) : En.Time18.Minute = IIf(String.IsNullOrEmpty(Me.txtMinute(17).Text), &HFF, txtMinute(17).Text)
        En.Time19.Hour = IIf(String.IsNullOrEmpty(Me.txtHour(18).Text), &HFF, txtHour(18).Text) : En.Time19.Minute = IIf(String.IsNullOrEmpty(Me.txtMinute(18).Text), &HFF, txtMinute(18).Text)
        En.Time20.Hour = IIf(String.IsNullOrEmpty(Me.txtHour(19).Text), &HFF, txtHour(19).Text) : En.Time20.Minute = IIf(String.IsNullOrEmpty(Me.txtMinute(19).Text), &HFF, txtMinute(19).Text)
        En.Time21.Hour = IIf(String.IsNullOrEmpty(Me.txtHour(20).Text), &HFF, txtHour(20).Text) : En.Time21.Minute = IIf(String.IsNullOrEmpty(Me.txtMinute(20).Text), &HFF, txtMinute(20).Text)
        En.Time22.Hour = IIf(String.IsNullOrEmpty(Me.txtHour(21).Text), &HFF, txtHour(21).Text) : En.Time22.Minute = IIf(String.IsNullOrEmpty(Me.txtMinute(21).Text), &HFF, txtMinute(21).Text)
        En.Time23.Hour = IIf(String.IsNullOrEmpty(Me.txtHour(22).Text), &HFF, txtHour(22).Text) : En.Time23.Minute = IIf(String.IsNullOrEmpty(Me.txtMinute(22).Text), &HFF, txtMinute(22).Text)
        En.Time24.Hour = IIf(String.IsNullOrEmpty(Me.txtHour(23).Text), &HFF, txtHour(23).Text) : En.Time24.Minute = IIf(String.IsNullOrEmpty(Me.txtMinute(23).Text), &HFF, txtMinute(23).Text)
        En.Time25.Hour = IIf(String.IsNullOrEmpty(Me.txtHour(24).Text), &HFF, txtHour(24).Text) : En.Time25.Minute = IIf(String.IsNullOrEmpty(Me.txtMinute(24).Text), &HFF, txtMinute(24).Text)
        En.Time26.Hour = IIf(String.IsNullOrEmpty(Me.txtHour(25).Text), &HFF, txtHour(25).Text) : En.Time26.Minute = IIf(String.IsNullOrEmpty(Me.txtMinute(25).Text), &HFF, txtMinute(25).Text)
        En.Time27.Hour = IIf(String.IsNullOrEmpty(Me.txtHour(26).Text), &HFF, txtHour(26).Text) : En.Time27.Minute = IIf(String.IsNullOrEmpty(Me.txtMinute(26).Text), &HFF, txtMinute(26).Text)
        En.Time28.Hour = IIf(String.IsNullOrEmpty(Me.txtHour(27).Text), &HFF, txtHour(27).Text) : En.Time28.Minute = IIf(String.IsNullOrEmpty(Me.txtMinute(27).Text), &HFF, txtMinute(27).Text)
        En.Time29.Hour = IIf(String.IsNullOrEmpty(Me.txtHour(28).Text), &HFF, txtHour(28).Text) : En.Time29.Minute = IIf(String.IsNullOrEmpty(Me.txtMinute(28).Text), &HFF, txtMinute(28).Text)
        En.Time30.Hour = IIf(String.IsNullOrEmpty(Me.txtHour(29).Text), &HFF, txtHour(29).Text) : En.Time30.Minute = IIf(String.IsNullOrEmpty(Me.txtMinute(29).Text), &HFF, txtMinute(29).Text)

        En.RingTime = IIf(String.IsNullOrEmpty(Me.txtRingTime.Text), 10, txtRingTime.Text)
    End Sub

    Private Sub btnClear_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClear.Click
        For n As Integer = 0 To txtHour.Length - 1
            txtHour(n).Text = String.Empty
            txtMinute(n).Text = String.Empty
        Next
        Me.txtRingTime.Text = "10"
    End Sub

 
 
End Class
