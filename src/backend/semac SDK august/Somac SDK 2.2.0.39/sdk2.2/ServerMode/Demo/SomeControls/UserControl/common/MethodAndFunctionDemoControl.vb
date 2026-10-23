
Imports SemacV14

Public Class MethodAndFunctionDemoControl
    Implements iCommand

    'This control contains demo of some extra functions or methods.Maybe you can use it.


    Public Function GetExecuteArgz(ByVal TerminalID As Integer, ByVal ChannelID As String) As SemacV14.Service.ExecuteArgz Implements iCommand.GetExecuteArgz
        Return Nothing 'no use on this control
    End Function

    'Get all users
    Private Sub btnGetAllUsers_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnGetAllUsers.Click
        Dim Tid As Integer = 0
        Dim ChannelID As String = String.Empty
        If Func.GetTerminalIDAndChannelID(Tid, ChannelID, Me) = False Then Exit Sub
        Dim Ea As Service.ExecuteArgz = Tools.GetAllUsers(Tid, ChannelID)
        If Ea.IsCompleted = True Then
            Dim s As String = "User Amount:" & Ea.EntityList.Count.ToString
            If Ea.EntityList.Count > 0 Then
                s &= vbCrLf & "Details:" & Ea.EntityList(0).ToMyString & ",..."
            End If
            MessageBox.Show(s, "Success")
            For Each En As Entity.GetUserDataEntity In Ea.EntityList
                Dim strEmp As String = En.EmployeeID
                Dim CardNo As String = En.CardNo
                Dim Username As String = En.UserName
                Dim Group01 As Integer = En.Group01
                '.....
                'save or do something else 
            Next
        Else
            MessageBox.Show(Ea.ErrorMessage)
        End If
    End Sub

    'Get all timesets
    Private Sub btnGetAllTimeSets_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnGetAllTimeSets.Click
        Dim Tid As Integer = 0
        Dim ChannelID As String = String.Empty
        If Func.GetTerminalIDAndChannelID(Tid, ChannelID, Me) = False Then Exit Sub
        Dim Ea As Service.ExecuteArgz = Tools.GetAllTimeSets(Tid, ChannelID)
        If Ea.IsCompleted = True Then
            Dim s As String = "TimeSet Amount:" & Ea.EntityList.Count.ToString
            If Ea.EntityList.Count > 0 Then
                s &= vbCrLf & "Details:" & Ea.EntityList(0).ToMyString & ",..."
            End If
            MessageBox.Show(s, "Success")
        Else
            MessageBox.Show(Ea.ErrorMessage)
        End If
    End Sub

    'All TimeZones
    Private Sub btnGetAllTimeZones_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnGetAllTimeZones.Click
        Dim Tid As Integer = 0
        Dim ChannelID As String = String.Empty
        If Func.GetTerminalIDAndChannelID(Tid, ChannelID, Me) = False Then Exit Sub
        Dim Ea As Service.ExecuteArgz = Tools.GetAllTimeZones(Tid, ChannelID)
        If Ea.IsCompleted = True Then
            Dim s As String = "TimeZone Amount:" & Ea.EntityList.Count.ToString
            If Ea.EntityList.Count > 0 Then
                s &= vbCrLf & "Details:" & Ea.EntityList(0).ToMyString & ",..."
            End If
            MessageBox.Show(s, "Success")
        Else
            MessageBox.Show(Ea.ErrorMessage)
        End If
    End Sub

    'All groups
    Private Sub btnGetAllGroups_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnGetAllGroups.Click
        Dim Tid As Integer = 0
        Dim ChannelID As String = String.Empty
        If Func.GetTerminalIDAndChannelID(Tid, ChannelID, Me) = False Then Exit Sub
        Dim Ea As Service.ExecuteArgz = Tools.GetAllGroups(Tid, ChannelID)
        If Ea.IsCompleted = True Then
            Dim s As String = "Group Amount:" & Ea.EntityList.Count.ToString
            If Ea.EntityList.Count > 0 Then
                s &= vbCrLf & "Details:" & Ea.EntityList(0).ToMyString & ",..."
            End If
            MessageBox.Show(s, "Success")
        Else
            MessageBox.Show(Ea.ErrorMessage)
        End If
    End Sub


    'stop listen
    Private Sub btnStopListen_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnStopListen.Click
        SemacV14.Service.CurrentService.StopListen()
    End Sub
End Class
