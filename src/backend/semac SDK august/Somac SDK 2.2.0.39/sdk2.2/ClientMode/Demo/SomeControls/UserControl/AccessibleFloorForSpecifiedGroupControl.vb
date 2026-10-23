Imports SemacV14

Public Class AccessibleFloorForSpecifiedGroupControl
    Implements iCommand

    Private Act As ActionType = ActionType.Read

    Sub New(ByVal Action As ActionType)

        InitializeComponent()

        Me.Act = Action

        For n As Integer = 2 To 254
            Me.cmbGroupIndex.Items.Add(n.ToString)
        Next
        Me.cmbGroupIndex.SelectedIndex = 0


        Me.CheckedListBox1.Items.Clear()
        For n As Integer = 1 To 128
            Me.CheckedListBox1.Items.Add(n.ToString, False)
        Next

    End Sub

    Enum ActionType
        Read
        Write
    End Enum

    Public Function GetExecuteArgz(ByVal TerminalID As Integer, ByVal IP As String, Port As Integer) As SemacV14.Service.ExecuteArgz Implements iCommand.GetExecuteArgz
        Try
            Dim GroupID As Integer = CInt(Me.cmbGroupIndex.Text)  'GroupID
            Select Case Act
                Case ActionType.Read
                    Dim re As New Request.GetAccessibleFloorForSpecifiedGroupRequest(TerminalID, GroupID)
                    Dim Ea As New Service.ExecuteArgz(re, IP, Port)
                    Dim wrk As New TCPClient.ExecuteMan(Ea)
                    Ea = wrk.SendAndReceive
                    If Ea.IsCompleted = True Then
                        'display
                        Dim En As Entity.AccessibleFloorForSpecifiedGroupEntity = Ea.CallbackEntity
                        Me.cmbGroupIndex.Text = En.GroupID
                        For n As Integer = 0 To 127
                            Dim IsCh As Boolean
                            If En.FloorData(n) = 1 Then
                                IsCh = True
                            Else
                                IsCh = False
                            End If
                            Me.CheckedListBox1.SetItemChecked(n, IsCh)
                        Next
                    Else
                        MessageBox.Show(Ea.ErrorMessage)
                    End If
                    Return Nothing
                Case ActionType.Write
                    Dim B(127) As Byte  'Length 128
                    For n As Integer = 0 To Me.CheckedListBox1.Items.Count - 1
                        If Me.CheckedListBox1.GetItemChecked(n) = True Then
                            B(n) = 1
                        Else
                            B(n) = 0
                        End If
                    Next
                    Dim re As New Request.SetAccessibleFloorForSpecifiedGroupRequest(TerminalID, B, GroupID)
                    Dim Ea As New Service.ExecuteArgz(re, IP, Port)
                    Return Ea
            End Select
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            Return Nothing
        End Try

    End Function
End Class
