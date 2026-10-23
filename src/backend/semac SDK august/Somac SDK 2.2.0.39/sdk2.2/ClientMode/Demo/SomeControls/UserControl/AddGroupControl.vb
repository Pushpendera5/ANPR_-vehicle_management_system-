Imports SemacV14

Public Class AddGroupControl
    Implements iCommand


    Sub New()

        InitializeComponent()

        For n As Integer = 2 To 254
            Me.cmbGroupIndex.Items.Add(n.ToString)
        Next

        For n As Integer = 0 To 1
            Me.cmb1.Items.Add(n.ToString)
            Me.cmb2.Items.Add(n.ToString)
            Me.cmb3.Items.Add(n.ToString)
            Me.cmb4.Items.Add(n.ToString)
            Me.cmb5.Items.Add(n.ToString)
            Me.cmb6.Items.Add(n.ToString)
            Me.cmb7.Items.Add(n.ToString)
            Me.cmb8.Items.Add(n.ToString)
        Next
        Me.cmb1.SelectedIndex = 0
        Me.cmb2.SelectedIndex = 0
        Me.cmb3.SelectedIndex = 0
        Me.cmb4.SelectedIndex = 0
        Me.cmb5.SelectedIndex = 0
        Me.cmb6.SelectedIndex = 0
        Me.cmb7.SelectedIndex = 0
        Me.cmb8.SelectedIndex = 0

        Me.cmbGroupIndex.SelectedIndex = 0
    End Sub

    Public Function GetExecuteArgz(ByVal TerminalID As Integer, ByVal IP As String, Port As Integer) As SemacV14.Service.ExecuteArgz Implements iCommand.GetExecuteArgz
        Try
            Dim En As New Entity.GroupEntity
            'Index
            En.Index = CShort(Me.cmbGroupIndex.SelectedItem.ToString)
            'door accessible
            If Me.chk1.Checked Then
                En.Door01Accessible = Define.EnabledDisabledType.Enabled
            End If
            If Me.chk2.Checked Then
                En.Door02Accessible = Define.EnabledDisabledType.Enabled
            End If
            If Me.chk3.Checked Then
                En.Door03Accessible = Define.EnabledDisabledType.Enabled
            End If
            If Me.chk4.Checked Then
                En.Door04Accessible = Define.EnabledDisabledType.Enabled
            End If
            If Me.chk5.Checked Then
                En.Door05Accessible = Define.EnabledDisabledType.Enabled
            End If
            If Me.chk6.Checked Then
                En.Door06Accessible = Define.EnabledDisabledType.Enabled
            End If
            If Me.chk7.Checked Then
                En.Door07Accessible = Define.EnabledDisabledType.Enabled
            End If
            If Me.chk8.Checked Then
                En.Door08Accessible = Define.EnabledDisabledType.Enabled
            End If
            'TimeZone
            En.TimeZoneID01 = CShort(Me.cmb1.Text)
            En.TimeZoneID02 = CShort(Me.cmb2.Text)
            En.TimeZoneID03 = CShort(Me.cmb3.Text)
            En.TimeZoneID04 = CShort(Me.cmb4.Text)
            En.TimeZoneID05 = CShort(Me.cmb5.Text)
            En.TimeZoneID06 = CShort(Me.cmb6.Text)
            En.TimeZoneID07 = CShort(Me.cmb7.Text)
            En.TimeZoneID08 = CShort(Me.cmb8.Text)

            Dim lst As New List(Of Entity.GroupEntity)
            lst.Add(En)

            Dim re As New Request.AddGroupRequest(TerminalID, lst)
            Dim Ea As New Service.ExecuteArgz(re, IP, Port)

            Return Ea
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            Return Nothing
        End Try

    End Function
End Class
