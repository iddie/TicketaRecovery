Imports MySql.Data.MySqlClient

Public Class frmLogin
    Dim fn As New clsUserDefinedFunctions

    Private Sub btnOK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnOK.Click
        Try
            If ValidateInfo() Then
                If login(txtEmail.Text, txtPwd.Text) Then
                    frmEnroll.Show()
                    frmMain.Hide()
                    Me.Close()
                End If
            End If
        Catch ex As Exception
            MessageBox.Show("Login OK Button Click Error:" + vbCrLf + ex.Message, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function login(ByVal Email As String, ByVal Password As String) As Boolean
        Dim rdr As MySqlDataReader, SQL As String = "", M As String = "", fn As New clsUserDefinedFunctions

        'Get User Info
        SQL = "SELECT * FROM userinfo WHERE TRIM(email) = '" + Email.Trim + "'"
        rdr = fn.ExecReader(SQL)

        If rdr.Read Then 'Record Exists
            Dim Pwd_Table As String = Decrypt(rdr("pwd"))

            If (Pwd_Table = Password) Then
                If Not IsDBNull(rdr("role")) Then CurrentUser.Role = StrConv(rdr("role").ToString.Trim, VbStrConv.ProperCase)
                If Not IsDBNull(rdr("fullname")) Then CurrentUser.Fullname = rdr("fullname").ToString.Trim.ToUpper
                If Not IsDBNull(rdr("email")) Then CurrentUser.Email = rdr("email").ToString.Trim
                If Not IsDBNull(rdr("pwd")) Then CurrentUser.PWD = rdr("pwd").ToString
                If Not IsDBNull(rdr("phone")) Then CurrentUser.Phone = rdr("phone").ToString.Trim

                If Not IsDBNull(rdr("DeleteItem")) Then
                    If rdr("DeleteItem") = 1 Then CurrentUser.DeleteItem = True Else CurrentUser.DeleteItem = False
                End If

                If Not IsDBNull(rdr("EditItem")) Then
                    If rdr("EditItem") = 1 Then CurrentUser.EditItem = True Else CurrentUser.EditItem = False
                End If

                If Not IsDBNull(rdr("AddItem")) Then
                    If rdr("AddItem") = 1 Then CurrentUser.AddItem = True Else CurrentUser.AddItem = False
                End If

                If Not IsDBNull(rdr("CreateAccount")) Then
                    If rdr("CreateAccount") = 1 Then CurrentUser.CreateAccount = True Else CurrentUser.CreateAccount = False
                End If

                If Not IsDBNull(rdr("ViewReports")) Then
                    If rdr("ViewReports") = 1 Then CurrentUser.ViewReports = True Else CurrentUser.ViewReports = False
                End If

                If Not IsDBNull(rdr("ClearLogFiles")) Then
                    If rdr("ClearLogFiles") = 1 Then CurrentUser.ClearLogFiles = True Else CurrentUser.ClearLogFiles = False
                End If

                If Not IsDBNull(rdr("CaptureBiometric")) Then
                    If rdr("CaptureBiometric") = 1 Then CurrentUser.CaptureBiometric = True Else CurrentUser.CaptureBiometric = False
                End If

                If Not IsDBNull(rdr("CaptureStaff")) Then
                    If rdr("CaptureStaff") = 1 Then CurrentUser.CaptureStaff = True Else CurrentUser.CaptureStaff = False
                End If

                If Not IsDBNull(rdr("SetParameters")) Then
                    If rdr("SetParameters") = 1 Then CurrentUser.SetParameters = True Else CurrentUser.SetParameters = False
                End If

                If Not IsDBNull(rdr("ViewLogReports")) Then
                    If rdr("ViewLogReports") = 1 Then CurrentUser.ViewLogReports = True Else CurrentUser.ViewLogReports = False
                End If

                CurrentUser.LogInDate = Format(DateTime.Now, "yyyy-MM-dd h:mm:tt")
                CurrentUser.LogOutDate = ""
                CurrentUser.ActionDate = Format(DateTime.Now, "yyyy-MM-dd h:mm:tt")
                CurrentUser.LogDate = Format(DateTime.Now, "yyyy-MM-dd")
                CurrentUser.LogId = fn.GetUniqueId
                CurrentUser.Operation = "LOGIN"
                CurrentUser.Master = False

                rdr.Close()

                'Log the entry
                fn.LogDetails("Logged In Successfully.", "LOGIN")

                Return True
            Else
                M = "Wrong Password Entered."
                MessageBox.Show(M, "Invalid Password!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Return False
            End If
        Else
            M = "Email " + Chr(34) + Email.ToUpper + Chr(34) + " does not exist in the database."
            MessageBox.Show(M, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

            fn.LogDetails("Login Attempt Was Failed.", "LOGIN")

            Return False
        End If

        rdr.Close()
    End Function

    Private Function ValidateInfo() As Boolean
        Dim M As String

        'Username
        txtEmail.Text = txtEmail.Text.Trim

        If txtEmail.Text = "" Then
            M = "Email field must not be blank."
            MessageBox.Show(M, "Ticketa Help!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            txtEmail.Focus()
            Return False
        End If

        Dim Ret As Boolean = fn.ValidateEmail(txtEmail.Text)

        If Not Ret Then
            M = "Email entered is not a valid email address. Please check your entry."
            MessageBox.Show(M, "Ticketa Help!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            txtEmail.Focus()
            Return False
        End If

        'Password
        txtPwd.Text = txtPwd.Text

        If txtPwd.Text = "" Then
            M = "Password field must not be blank."
            MessageBox.Show(M, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            txtPwd.Focus()
            Return False
        End If

        Return True
    End Function

    Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        Try
            Me.Close()
        Catch ex As Exception
            MessageBox.Show("Login CLOSE Button Click Error:" + vbCrLf + ex.Message, "Ticketa Help", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

 
End Class
