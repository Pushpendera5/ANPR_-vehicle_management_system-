Imports SemacV14


Public Class SetParameterControl
    Implements iCommand

    Sub New()
        InitializeComponent()

        Dim sn As String = "none"

        '7 bytes Hex
        For n As Integer = -1 To 7
            If (n = -1) Then
                cmb7h1.Items.Add(sn)
                cmb7h2.Items.Add(sn)
                cmb7h3.Items.Add(sn)
                cmb7h4.Items.Add(sn)
                cmb7h5.Items.Add(sn)
                cmb7h6.Items.Add(sn)
                cmb7h7.Items.Add(sn)
            Else
                cmb7h1.Items.Add(n)
                cmb7h2.Items.Add(n)
                cmb7h3.Items.Add(n)
                cmb7h4.Items.Add(n)
                cmb7h5.Items.Add(n)
                cmb7h6.Items.Add(n)
                cmb7h7.Items.Add(n)
            End If
        Next
        cmb7h1.SelectedIndex = 2
        cmb7h2.SelectedIndex = 3
        cmb7h3.SelectedIndex = 4
        cmb7h4.SelectedIndex = 5
        cmb7h5.SelectedIndex = 6
        cmb7h6.SelectedIndex = 7
        cmb7h7.SelectedIndex = 8

        '7 bytes Dec
        For n As Integer = -1 To 7
            If n = -1 Then
                cmb7d1.Items.Add(sn)
                cmb7d2.Items.Add(sn)
                cmb7d3.Items.Add(sn)
                cmb7d4.Items.Add(sn)
            Else
                cmb7d1.Items.Add(n)
                cmb7d2.Items.Add(n)
                cmb7d3.Items.Add(n)
                cmb7d4.Items.Add(n)
            End If

        Next
        cmb7d1.SelectedIndex = 5
        cmb7d2.SelectedIndex = 6
        cmb7d3.SelectedIndex = 7
        cmb7d4.SelectedIndex = 8

        'mifare 
        For n As Integer = 0 To 4
            If n = 0 Then
                cmbm1.Items.Add(sn)
                cmbm2.Items.Add(sn)
                cmbm3.Items.Add(sn)
                cmbm4.Items.Add(sn)
            Else
                cmbm1.Items.Add(n)
                cmbm2.Items.Add(n)
                cmbm3.Items.Add(n)
                cmbm4.Items.Add(n)
            End If

        Next
        cmbm1.SelectedIndex = 1
        cmbm2.SelectedIndex = 2
        cmbm3.SelectedIndex = 3
        cmbm4.SelectedIndex = 4




    End Sub

    Public Function GetExecuteArgz(ByVal TerminalID As Integer, ByVal ChannelID As String) As SemacV14.Service.ExecuteArgz Implements iCommand.GetExecuteArgz
        Try
            Dim value As String = String.Empty
            Dim p As Request.SetParameterRequest.ParaType
            If rad0.Checked Then  'Broadcast
                p = Request.SetParameterRequest.ParaType.BroadcastStatus
                value = IIf(chkBroadcast.Checked, "1", "0")
            ElseIf rad1.Checked Then  'Mifare format
                p = Request.SetParameterRequest.ParaType.MifareFormat
                value = GetText(cmb7h1) & GetText(cmb7h2) & GetText(cmb7h3) & GetText(cmb7h4) & GetText(cmb7h5) & GetText(cmb7h6) & GetText(cmb7h7)  '7 bytes Hex
                value &= GetText(cmb7d1) & GetText(cmb7d2) & GetText(cmb7d3) & GetText(cmb7d4)  '7 bytes Dec
                value &= GetText(cmbm1) & GetText(cmbm2) & GetText(cmbm3) & GetText(cmbm4)   'EM Mifare
            End If
            Dim re As New Request.SetParameterRequest(TerminalID, p, value)
            Dim Ea As New Service.ExecuteArgz(ChannelID, re)
            Return Ea
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            Return Nothing
        End Try

    End Function

    Private Function GetText(ctr As ComboBox)
        If ctr.Text = "none" Then
            Return "9"
        Else
            Return ctr.Text
        End If
    End Function


End Class
