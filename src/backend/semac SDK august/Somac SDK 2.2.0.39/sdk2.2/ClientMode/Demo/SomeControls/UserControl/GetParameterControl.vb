Imports SemacV14

Public Class GetParameterControl
    Implements iCommand


    Sub New()
        InitializeComponent()


        cmb.SelectedIndex = 0

    End Sub


    Public Function GetExecuteArgz(ByVal TerminalID As Integer, ByVal IP As String, Port As Integer) As SemacV14.Service.ExecuteArgz Implements iCommand.GetExecuteArgz
        Try
            Dim p As Request.SetParameterRequest.ParaType
            Select Case cmb.SelectedIndex
                Case 0
                    p = Request.SetParameterRequest.ParaType.BroadcastStatus
                Case 1
                    p = Request.SetParameterRequest.ParaType.MifareFormat
                Case Else
                    p = Request.SetParameterRequest.ParaType.BroadcastStatus
            End Select
            Dim re As New Request.GetParameterRequest(TerminalID, p)
            Dim Ea As New Service.ExecuteArgz(re, IP, Port)
            Return Ea
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            Return Nothing
        End Try

    End Function
End Class
