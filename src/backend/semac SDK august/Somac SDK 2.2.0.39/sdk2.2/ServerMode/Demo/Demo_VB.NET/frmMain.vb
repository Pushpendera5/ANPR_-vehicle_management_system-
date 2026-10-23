Imports SemacV14
Imports SomeControls

Public Class frmMain

    Delegate Sub TerminalConnectHandler(ByVal En As Entity.TerminalEntity)
    Delegate Sub ExecuteHandler(ByVal Ea As Service.ExecuteArgz)
    Delegate Sub DoorStatushandler(ByVal En As SemacV14.Entity.DoorStatusEntity)



    Private TerminalTable As DataTable = Nothing


    Sub New()
        InitializeComponent()

        ini()
    End Sub

    Private Sub frmMain_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        BeginListen()
    End Sub


    Sub ini()

        SemacV14.Settings.TimeOutOfConnection = 1

        'Terminal List
        Me.TerminalTable = New DataTable
        Dim cols() As String = New String() {"ChannelID", "Status", "TerminalID", "IPAddress", "MacAddress", "SerialNo", "ModelName", "FirmwareVersion"}
        For Each str As String In cols
            Dim col As New DataColumn
            col.ColumnName = str

            Me.TerminalTable.Columns.Add(col)
        Next
        Me.dgv_Terminal.DataSource = Me.TerminalTable
    End Sub

    Sub BeginListen()
        Try
            'Terminal Connection
            AddHandler Service.CurrentService.OnConnected, AddressOf Me.OnConnected
            AddHandler Service.CurrentService.OnDisconnected, AddressOf Me.OnDisConnected
            'Realtime Transaction
            AddHandler Service.CurrentService.OnRealtimeTransaction, AddressOf Me.HandleRealtime
            'IP Camera Captured In Jpeg
            AddHandler Service.CurrentService.OnIPCameraCapturedInJpeg, AddressOf Me.HandleIPCameraCapturedInJPEG

            'DoorStatusChanged
            AddHandler Service.CurrentService.OnDoorStatusChanged, AddressOf Me.HandleDoorStatusChanged

            'OffLineLog Transaction
            AddHandler Service.CurrentService.OffLineLogTransaction, AddressOf Me.HandleRealtime 'same handle with RealtimeTransaction

            'terminal system log
            AddHandler Service.CurrentService.TerminalSystemLog, AddressOf Me.HandleTerminalSysLog

            Service.CurrentService.StartListen(Convert.ToUInt16(2000))


        Catch ex As Exception
            MessageBox.Show(ex.Message, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Sub OnConnected(ByVal En As Entity.TerminalEntity)
        If Me.InvokeRequired Then
            BeginInvoke(New TerminalConnectHandler(AddressOf Me.OnConnected), En)
        Else
            SyncLock Me.TerminalTable
                Dim row As DataRow = Me.TerminalTable.NewRow
                row.Item("ChannelID") = En.ChannelID
                row.Item("Status") = En.Status
                row.Item("TerminalID") = En.TerminalID.ToString
                row.Item("IPAddress") = En.IPAddress
                row.Item("MacAddress") = En.MacAddress
                row.Item("SerialNo") = En.SerialNo
                row.Item("ModelName") = En.ModelName
                row.Item("FirmwareVersion") = En.FirmwareVersion

                Me.TerminalTable.Rows.Add(row)
            End SyncLock

            Dim item As New ListViewItem(Now.ToString("T"))
            item.SubItems.Add("Connected")
            item.SubItems.Add(En.ToMyString)
            Me.AddMessage(item)
        End If
    End Sub

    Sub OnDisConnected(ByVal En As Entity.TerminalEntity)
        If Me.InvokeRequired Then
            BeginInvoke(New TerminalConnectHandler(AddressOf Me.OnDisConnected), En)
        Else
            SyncLock Me.TerminalTable
                For Each row As DataRow In Me.TerminalTable.Rows
                    If row.Item("ChannelID") = En.ChannelID Then
                        Me.TerminalTable.Rows.Remove(row)
                        Exit For
                    End If
                Next
            End SyncLock

            Dim item As New ListViewItem(Now.ToString("T"))
            item.SubItems.Add("Disconnected")
            item.SubItems.Add(En.ToMyString)
            Me.AddMessage(item)
        End If
    End Sub





    Private Function GetCommand() As Define.CommandType
        If Me.cmbCommandList.SelectedIndex < 0 Then
            MessageBox.Show("Please select one command !", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.cmbCommandList.Focus() : Return Define.CommandType.Unknown
        End If
        Dim strCMD As String = Me.cmbCommandList.SelectedItem.ToString
        strCMD = strCMD.Substring(2, 2)
        Dim intCMD As Integer = Convert.ToInt32(strCMD, 16)
        Return intCMD
    End Function


    'Send
    Private Sub btnSend_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSend.Click

        Dim cmd As Define.CommandType = Me.GetCommand
        If cmd <= 0 Then Exit Sub

        If Me.dgv_Terminal.SelectedRows.Count < 1 Then
            MessageBox.Show("Please select one Terminal!", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.dgv_Terminal.Focus()
            Exit Sub
        End If

        Try
            Dim strChannelID As String = Me.dgv_Terminal.SelectedRows(0).Cells("ChannelIDColumn").Value.ToString
            Dim intTerminalID As UShort = CUShort(Me.dgv_Terminal.SelectedRows(0).Cells("TerminalIDColumn").Value)

            Dim ctr As iCommand = Me.pnlControlHolder.Controls(0)
            Dim Ea As Service.ExecuteArgz = ctr.GetExecuteArgz(intTerminalID, strChannelID)
            If Ea Is Nothing Then
                Exit Sub
            End If
            Dim act As New Service.Actor(Ea)
            Select Case cmd
                'need more time
                Case Define.CommandType.RetrievingAllEntryExitLog, Define.CommandType.RetrievingAllLatestLogsOnTheSEMAC, Define.CommandType.RetrievingAllNoneRetrievedLogsOnTheSEMAC, Define.CommandType.RetrievingTheOldestNoneRetrievedLogsOnTheSEMAC
                    act.TimeoutMinisecond = 10 * 1000 * 60
                Case Else
                    'default 10 second

            End Select


            'add Message
            Dim item As New ListViewItem(Now.ToString("T"))
            item.SubItems.Add(Ea.CommandType.ToString)
            item.SubItems.Add("Send request.")
            Me.AddMessage(item)

            'Two ways to send command and get return data.
            'You may use one of them,not both of them
            'First one,sync
            Ea = act.SendAndReceive
            Me.HandleEntity(Ea)
            'Second one,async
            'AddHandler act.OnEntityDataArrival, AddressOf Me.HandleEntity
            'act.Send()

        Catch ex As Exception
            MessageBox.Show(ex.Message, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    'Callback Function
    Private Sub HandleEntity(ByVal Ea As Service.ExecuteArgz)
        Try
            If Me.InvokeRequired Then
                BeginInvoke(New ExecuteHandler(AddressOf Me.HandleEntity), Ea)
            Else
                Dim item As New ListViewItem(Now.ToString("T"))
                item.SubItems.Add(Ea.CommandType.ToString)
                If Ea.IsCompleted = True Then
                    If Not IsNothing(Ea.CallbackEntity) Then
                        item.SubItems.Add("Success." & Ea.CallbackEntity.ToMyString)
                    Else
                        If Not IsNothing(Ea.EntityList) Then
                            item.SubItems.Add("Success.Amount:" & Ea.EntityList.Count.ToString)
                        End If
                    End If
                Else
                    item.SubItems.Add(Ea.ErrorMessage)
                End If

                Me.AddMessage(item)
            End If
        Catch ex As Exception
            MessageBox.Show(ex.ToString)
        End Try
    End Sub

    'Realtime Transaction
    Private Sub HandleRealtime(ByVal Ea As Service.ExecuteArgz)
        Try
            If Me.InvokeRequired Then
                BeginInvoke(New ExecuteHandler(AddressOf Me.HandleRealtime), Ea)
            Else
                If Not IsNothing(Ea.EntityList) Then
                    For Each En As Entity.DoorLogEntity In Ea.EntityList
                        Dim item As New ListViewItem(Now.ToString("T"))
                        item.SubItems.Add(Ea.CommandType.ToString)
                        item.SubItems.Add("Success." & En.ToMyString)
                        Me.AddMessage(item)
                    Next
                End If

            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "HandleRealtime", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    'IP Camera Captured In Jpeg
    Private Sub HandleIPCameraCapturedInJPEG(ByVal Ea As Service.ExecuteArgz)
        Try
            If Me.InvokeRequired Then
                BeginInvoke(New ExecuteHandler(AddressOf Me.HandleIPCameraCapturedInJPEG), Ea)
            Else
                Dim item As New ListViewItem(Now.ToString("T"))
                item.SubItems.Add(Ea.CommandType.ToString)
                If Ea.IsCompleted = True Then
                    If Not IsNothing(Ea.CallbackEntity) Then
                        item.SubItems.Add("Success." & Ea.CallbackEntity.ToMyString)
                        Dim En As Entity.IPCameraCapturedInJPEGEntity = Ea.CallbackEntity
                        'JPEG
                        Me.picCapturedImage.Image = En.CapturedImage.Clone
                        If Not Me.spl_LeftRight_Top.Panel1Collapsed = False Then
                            Me.spl_LeftRight_Top.Panel1Collapsed = False
                        End If
                    End If
                Else
                    item.SubItems.Add(Ea.ErrorMessage)
                End If

                Me.AddMessage(item)
            End If
        Catch ex As Exception
            MessageBox.Show(ex.ToString)
        End Try
    End Sub

    Sub HandleDoorStatusChanged(ByVal En As SemacV14.Entity.DoorStatusEntity)
        If Me.InvokeRequired Then
            BeginInvoke(New DoorStatushandler(AddressOf Me.HandleDoorStatusChanged), En)
        Else
            Dim item As New ListViewItem(Now.ToString("T"))
            item.SubItems.Add("DoorStatusChanged")
            item.SubItems.Add(En.ToMyString)
            Me.AddMessage(item)

            'Select Case En.DoorSensorStatus
            'End Select
            'Select Case En.SecurityStatus
            'End Select

            'En.TerminalID()
            'En.Alive()
        End If
    End Sub

    'terminal system log
    Sub HandleTerminalSysLog(Ea As Service.ExecuteArgz)
        Try
            If Me.InvokeRequired Then
                BeginInvoke(New ExecuteHandler(AddressOf Me.HandleTerminalSysLog), Ea)
            Else
                If Not IsNothing(Ea.CallbackEntity) Then
                    Dim En As SemacV14.Entity.SysLogEntity = Ea.CallbackEntity
                    Dim item As New ListViewItem(Now.ToString("T"))
                    item.SubItems.Add(Ea.CommandType.ToString)
                    item.SubItems.Add("Success." & En.ToMyString)
                    Me.AddMessage(item)

                    'eg:
                    If En.LogFormat = 1 Then  'user related
                        Dim us As SemacV14.Entity.SysLogEntity.UserDetail = En.DetailEntity
                        Dim userid As UInteger = us.UserID
                        Select Case us.Action
                            Case Entity.SysLogEntity.UserDetail.ActionType.Delete

                            Case Entity.SysLogEntity.UserDetail.ActionType.Register

                        End Select
                        Select Case us.FromWhere
                            Case Entity.SysLogEntity.UserDetail.WhereType.Software

                            Case Entity.SysLogEntity.UserDetail.WhereType.Web, Entity.SysLogEntity.UserDetail.WhereType.Machine, Entity.SysLogEntity.UserDetail.WhereType.Menu

                        End Select
                    End If

                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "HandleRealtime", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    'Clear Message
    Private Sub btnClearMessage_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClearMessage.Click
        Me.lsvMessage.Items.Clear()
    End Sub

    'Add Message
    Private Sub AddMessage(ByVal item As ListViewItem)
        SyncLock Me.lsvMessage
            If Me.lsvMessage.Items.Count >= 200 Then
                Me.lsvMessage.Items.RemoveAt(Me.lsvMessage.Items.Count - 1)
            End If
            Me.lsvMessage.Items.Insert(0, item)
        End SyncLock
    End Sub

    'Selection Changed
    Private Sub cmbCommandList_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbCommandList.SelectedIndexChanged
        Me.pnlControlHolder.Controls.Clear()
        'Add Control

        If Me.cmbCommandList.SelectedIndex < 0 Then
            MessageBox.Show("Please select one command !", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.cmbCommandList.Focus() : Exit Sub
        End If
        Dim strCMD As String = Me.cmbCommandList.SelectedItem.ToString
        Dim ctr As iCommand = SomeControls.GetIControl.GetControl(strCMD)

        If Not IsNothing(ctr) Then
            If TypeOf (ctr) Is Control Then
                Dim c As Control = ctr
                c.Dock = DockStyle.Fill
            End If
            Me.pnlControlHolder.Controls.Add(ctr)
        Else

        End If
    End Sub

    Private Sub picCapturedImage_DoubleClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles picCapturedImage.DoubleClick
        Me.picCapturedImage.Image = Nothing
        Me.spl_LeftRight_Top.Panel1Collapsed = True
    End Sub

 
End Class
