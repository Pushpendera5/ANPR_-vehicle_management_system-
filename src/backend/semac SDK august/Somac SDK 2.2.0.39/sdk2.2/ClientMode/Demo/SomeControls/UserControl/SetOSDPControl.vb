Imports SemacV14

Public Class SetOSDPControl
    Implements iCommand


    Sub New()

        InitializeComponent()

        'RS485 Device
        With Me.cmbRS485Device
            .Items.Add("BF50")
            .Items.Add("OSDP Reader")
            .SelectedIndex = 0
        End With

        'Connect Mode
        With Me.cmbConnectMode
            .Items.Add("Encrypted")
            .Items.Add("Not Encrypted")
            .SelectedIndex = 0
        End With

        'Key Switch 
        With Me.cmbKeySwitch
            .Items.Add("HID Default Key")
            .Items.Add("Other Key")
            .Items.Add("CHIYU Key")
            .Items.Add("User Key")
            .SelectedIndex = 0
        End With

        'Configuration Mode
        With Me.cmbConfigurationMode
            .Items.Add("Disabled")
            .Items.Add("Enabled")
            .SelectedIndex = 0
        End With

        'Baud Set 
        With Me.cmbBaudSet
            .Items.Add("9600")      '3
            .Items.Add("19200")     '4
            .Items.Add("38400")     '5
            .Items.Add("57600")     '6
            .Items.Add("115200")     '7
            .SelectedIndex = 0
        End With
    End Sub

    Public Function GetExecuteArgz(ByVal TerminalID As Integer, ByVal IP As String, Port As Integer) As SemacV14.Service.ExecuteArgz Implements iCommand.GetExecuteArgz
        Try

            Dim En As New Entity.OSDPEntity
            En.RS485Device = cmbRS485Device.SelectedIndex
            En.ConnectMode = cmbConnectMode.SelectedIndex
            En.KeySwitch = cmbKeySwitch.SelectedIndex
            En.DefaultKey = Func.GetBytesFromHexStr(txtDefaultKey.Text.Trim)
            En.UserKey = Func.GetBytesFromHexStr(txtUserKey.Text.Trim)
            En.ConfigurationMode = cmbConfigurationMode.SelectedIndex
            En.BaudSet = cmbBaudSet.SelectedIndex + 3

            Dim re As New Request.SetOSDPRequest(TerminalID, En)
            Dim Ea As New Service.ExecuteArgz(re, IP, Port)

            Return Ea
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            Return Nothing
        End Try

    End Function
End Class
