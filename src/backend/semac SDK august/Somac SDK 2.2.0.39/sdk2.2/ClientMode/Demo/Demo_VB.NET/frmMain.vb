Imports SemacV14
Imports SomeControls

Public Class frmMain

    Sub New()
        InitializeComponent()
    End Sub

    Private Sub frmMain_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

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

        Try
            Dim sIP As String = txtTerminalIPAddress.Text.Trim
            Dim iPort As Integer = txtTerminalPort.Text
            Dim intTerminalID As UShort = txtTerminalID.Text

            Dim ctr As iCommand = Me.pnlControlHolder.Controls(0)
            Dim Ea As Service.ExecuteArgz = ctr.GetExecuteArgz(intTerminalID, sIP, iPort)
            If Ea Is Nothing Then
                Exit Sub
            End If
            SomeControls.Func.currentIP = sIP
            SomeControls.Func.currentPort = iPort
            SomeControls.Func.currentTid = intTerminalID


            Dim act As New SemacV14.TCPClient.ExecuteMan(Ea)
            Select Case cmd
                'need more time
                Case Define.CommandType.RetrievingAllEntryExitLog, Define.CommandType.RetrievingAllLatestLogsOnTheSEMAC, Define.CommandType.RetrievingAllNoneRetrievedLogsOnTheSEMAC, Define.CommandType.RetrievingTheOldestNoneRetrievedLogsOnTheSEMAC
                    act.TimeoutMinisecond = 10 * 1000 * 60
                Case Else

            End Select


            'add Message
            Dim item As New ListViewItem(Now.ToString("T"))
            item.SubItems.Add(Ea.CommandType.ToString)
            item.SubItems.Add("Send request.")
            Me.AddMessage(item)

            'execute
            Ea = act.SendAndReceive
            Me.HandleEntity(Ea)
        Catch ex As Exception
            MessageBox.Show(ex.Message, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    'Callback Function
    Private Sub HandleEntity(ByVal Ea As Service.ExecuteArgz)
        Try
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
        Catch ex As Exception
            MessageBox.Show(ex.ToString)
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



 
End Class
