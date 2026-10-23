
Imports SemacV14

Public Class CommonEmptyControl
    Implements iCommand

    Private cmd As Define.CommandType

    Sub New(ByVal CommandType As Define.CommandType)

        InitializeComponent()

        Me.cmd = CommandType
    End Sub


    Public Function GetExecuteArgz(ByVal TerminalID As Integer, ByVal ChannelID As String) As SemacV14.Service.ExecuteArgz Implements iCommand.GetExecuteArgz
        Dim re As New Request.CommonRequest(TerminalID, cmd)
        Dim Ea As New Service.ExecuteArgz(ChannelID, re)
        Return Ea
    End Function
End Class
