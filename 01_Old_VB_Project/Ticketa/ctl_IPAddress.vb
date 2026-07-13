Imports System.ComponentModel
Imports System.ComponentModel.Design

Public Class ctl_IPAddress
    Dim fn As New clsUserDefinedFunctions
    Dim nBytes As Int32 = 4 ' IPv4 (change to =6 if IPv6) '
    Dim vTextbox(-1) As TextBox
    Dim vLabel(-1) As Label
   
    Private Sub IP_Textbox_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Height = 20
        'If System.ComponentModel.LicenseManager.UsageMode <> System.ComponentModel.LicenseUsageMode.Runtime Then
        AddControls()
        'End If
    End Sub

    Sub AddControls()
        Try
            Me.Controls.Clear()
            ReDim vTextbox(nBytes - 1), vLabel(nBytes - 2)
            Me.BackColor = Color.White
            Dim left As Int32 = 4
            For i As Int32 = 0 To nBytes - 1
                vTextbox(i) = New TextBox
                With vTextbox(i)
                    .Width = 30
                    .TextAlign = HorizontalAlignment.Center
                    .BorderStyle = BorderStyle.None
                    .BackColor = Color.White
                    .MaxLength = 3
                    .Location =
                        New Point(left, 3 + (Me.Height - vTextbox(i).Height) / 2)
                    AddHandler .Validating, AddressOf Validating
                    left += 30
                End With

                Me.Controls.Add(vTextbox(i))

                If i < nBytes - 1 Then
                    vLabel(i) = New Label
                    With vLabel(i)
                        .AutoSize = True
                        .Text = "."
                        .BorderStyle = BorderStyle.None
                        .BackColor = Color.White
                        .Location = New Point(left, 5)
                        left += 10
                    End With
                    Me.Controls.Add(vLabel(i))
                End If
            Next
            Me.Width = left + 6
            Me.Height = 27
            Me.Refresh()
        Catch ex As Exception

        End Try
    End Sub

    <Category("Appearance"),
        Description("Is IPv6 version. (IPv4 version if false"),
        DefaultValue(GetType(Boolean), "False")>
    Public Property IsIPv6 As Boolean
        Get
            Return (nBytes = 6)
        End Get
        Set(value As Boolean)
            Dim nb As Int32 = IIf(value, 6, 4)
            If nb <> nBytes Then
                nBytes = nb
                AddControls()
            End If
        End Set
    End Property

    Public ReadOnly Property IP As String()
        Get
            Dim vText(vTextbox.Length - 1) As String
            Try
                For i As Int32 = 0 To vText.Length - 1
                    vText(i) = vTextbox(i).Text
                Next
            Catch ex As Exception

            End Try
            Return vText
        End Get
    End Property

    Private Shadows Sub Validating(sender As Object, e As System.ComponentModel.CancelEventArgs)
        Try
            Dim tb As TextBox = CType(sender, TextBox)
            tb.Text = tb.Text.Trim
            If tb.Text.Length = 0 Then tb.Text = ""
            Dim ip As Int32


            If Int32.TryParse(tb.Text, ip) AndAlso 0 <= ip AndAlso ip <= 255 Then
                Exit Try
            Else
                If ForceClose Then
                    Exit Try
                Else
                    tb.Text = ""

                    'fn.Alert("Please entered a valid IP address.")
                End If
            End If
            e.Cancel = True
        Catch ex As Exception

        End Try
    End Sub

End Class
