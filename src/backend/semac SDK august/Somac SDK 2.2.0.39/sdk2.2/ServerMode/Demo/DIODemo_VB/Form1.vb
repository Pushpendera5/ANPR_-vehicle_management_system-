Imports SemacV14


Public Class Form1

    Delegate Sub TerminalConnectHandler(ByVal En As Entity.DIOTerminal)
    Delegate Sub ExecuteHandler(ByVal Ea As Service.ExecuteArgz)
    Delegate Sub DIOStatehandler(ByVal En As SemacV14.Entity.DIOPointState)

    Private TerminalTable As DataTable = Nothing

    Sub New()

        ' 此调用是 Windows 窗体设计器所必需的。
        InitializeComponent()

        ini()

        comboState.SelectedIndex = 0
  
    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        BeginListen()
    End Sub



    Sub ini()
        'Terminal List
        Me.TerminalTable = New DataTable
        Dim cols() As String = New String() {"Status", "TerminalID", "IPAddress", "MacAddress", "ModelName"}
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
            AddHandler Service.CurrentService.OnDIOConnected, AddressOf Me.OnConnected
            AddHandler Service.CurrentService.OnDIODisconnected, AddressOf Me.OnDisConnected
            'Realtime Transaction
            AddHandler Service.CurrentService.OnDIORealtimeTransaction, AddressOf Me.HandleRealtime

            'DoorStatusChanged
            AddHandler Service.CurrentService.OnDIOPointStateChanged, AddressOf Me.HandlePointStateChanged

            'OffLineLog Transaction
            AddHandler Service.CurrentService.DIOOffLineLogTransaction, AddressOf Me.HandleRealtime 'same handle with RealtimeTransaction


            Service.CurrentService.StartListen()

        Catch ex As Exception
            MessageBox.Show(ex.Message, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    Sub OnConnected(ByVal En As Entity.DIOTerminal)
        If Me.InvokeRequired Then
            BeginInvoke(New TerminalConnectHandler(AddressOf Me.OnConnected), En)
        Else
            SyncLock Me.TerminalTable
                Dim row As DataRow = Me.TerminalTable.NewRow
                row.Item("Status") = En.Status
                row.Item("TerminalID") = En.TerminalID.ToString
                row.Item("IPAddress") = En.IPAddress
                row.Item("MacAddress") = En.MacAddress
                row.Item("ModelName") = En.ModelName
                Me.TerminalTable.Rows.Add(row)
            End SyncLock

            Dim item As New ListViewItem(Now.ToString("T"))
            item.SubItems.Add("Connected")
            item.SubItems.Add(En.ToMyString)
            Me.AddMessage(item)
        End If
    End Sub

    Sub OnDisConnected(ByVal En As Entity.DIOTerminal)
        If Me.InvokeRequired Then
            BeginInvoke(New TerminalConnectHandler(AddressOf Me.OnDisConnected), En)
        Else
            SyncLock Me.TerminalTable
                For Each row As DataRow In Me.TerminalTable.Rows
                    If row.Item("MacAddress") = En.MacAddress Then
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

    'Realtime Transaction
    Private Sub HandleRealtime(ByVal Ea As Service.ExecuteArgz)
        Try
            If Me.InvokeRequired Then
                BeginInvoke(New ExecuteHandler(AddressOf Me.HandleRealtime), Ea)
            Else
                Dim En As SemacV14.Entity.DIOLogEntity = Ea.CallbackEntity
                Dim item As New ListViewItem(Now.ToString("T"))
                item.SubItems.Add(Ea.CommandType.ToString)
                item.SubItems.Add("Success." & En.LogDate.ToString & "," & En.RelayNo.ToString & "," & En.RelayState.ToString & "," & En.Description)
                Me.AddMessage(item)
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "HandleRealtime", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Sub HandlePointStateChanged(ByVal En As SemacV14.Entity.DIOPointState)
        If Me.InvokeRequired Then
            BeginInvoke(New DIOStatehandler(AddressOf Me.HandlePointStateChanged), En)
        Else
            Dim item As New ListViewItem(Now.ToString("T"))
            item.SubItems.Add("DIOStateChanged")
            item.SubItems.Add(En.ToMyString)
            Me.AddMessage(item)
        End If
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

    Private Function IsRowSelected() As Boolean
        If Me.dgv_Terminal.SelectedRows.Count = 0 Then
            MessageBox.Show("No terminal selected")
            Return False
        End If
        Return True
    End Function

    'Output relay
    Private Sub btnSendOutput_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSendOutput.Click
        If IsRowSelected() = False Then Exit Sub
        Dim Re As New SemacV14.Request.DIOTriggerOutputRequest(Me.numRelayNo.Value, Me.comboState.SelectedIndex, Me.numLatchTime.Value)
        Dim Mac As String = Me.dgv_Terminal.SelectedRows(0).Cells("MacAddress").Value.ToString  'MacAddress
        Dim Ea As New SemacV14.Service.ExecuteArgz(String.Empty, Re)
        Ea.MacAddress = Mac 'important
        Dim Act As New SemacV14.Service.DIOActor(Ea)
        Ea = Act.SendAndReceive
        If Ea.IsCompleted = True Then
            MessageBox.Show("Success")
        Else
            MessageBox.Show(Ea.ErrorMessage)
        End If
    End Sub

    'Delete All System Log
    Private Sub btnDeleteAllSysLog_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDeleteAllSysLog.Click
        If IsRowSelected() = False Then Exit Sub
        Dim Tid As Integer = Me.dgv_Terminal.SelectedRows(0).Cells("TerminalID").Value.ToString  '
        Dim Mac As String = Me.dgv_Terminal.SelectedRows(0).Cells("MacAddress").Value.ToString  'MacAddress
        Dim Re As New SemacV14.Request.CommonRequest(Tid, Define.CommandType.DIODeleteAllSystemLogs)
        Dim Ea As New SemacV14.Service.ExecuteArgz(String.Empty, Re)
        Ea.MacAddress = Mac 'important
        Dim Act As New SemacV14.Service.DIOActor(Ea)
        Ea = Act.SendAndReceive
        If Ea.IsCompleted = True Then
            MessageBox.Show("Success")
        Else
            MessageBox.Show(Ea.ErrorMessage)
        End If
    End Sub

    'Read IO State
    Private Sub btnReadIOState_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnReadIOState.Click
        If IsRowSelected() = False Then Exit Sub
        Dim Tid As Integer = Me.dgv_Terminal.SelectedRows(0).Cells("TerminalID").Value.ToString  '
        Dim Mac As String = Me.dgv_Terminal.SelectedRows(0).Cells("MacAddress").Value.ToString  'MacAddress
        Dim Re As New SemacV14.Request.CommonRequest(Tid, Define.CommandType.DIOReadIOState)
        Dim Ea As New SemacV14.Service.ExecuteArgz(String.Empty, Re)
        Ea.MacAddress = Mac 'important
        Dim Act As New SemacV14.Service.DIOActor(Ea)
        Ea = Act.SendAndReceive
        If Ea.IsCompleted = True Then
            Dim En As SemacV14.Entity.DIOStateEntity = Ea.CallbackEntity
            'Input
            For n As Integer = 0 To En.InputList.Count - 1
                Select Case En.InputList(n)
                    Case Define.DIORelayState.Trigger 'Short

                    Case Define.DIORelayState.Normal 'Open

                    Case Define.DIORelayState.None  'not used

                End Select
            Next

            'Output
            For n As Integer = 0 To En.OutputList.Count - 1
                Select Case En.OutputList(n)
                    Case Define.DIORelayState.Trigger 'Short

                    Case Define.DIORelayState.Normal 'Open

                    Case Define.DIORelayState.None  'not used

                End Select
            Next

            MessageBox.Show("Success")
        Else
            MessageBox.Show(Ea.ErrorMessage)
        End If
    End Sub

    Private Sub btnClearMessage_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClearMessage.Click
        Me.lsvMessage.Items.Clear()
    End Sub
End Class
