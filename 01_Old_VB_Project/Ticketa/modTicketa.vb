Imports MySql.Data.MySqlClient


Module modTicketa
    Dim fn As New clsUserDefinedFunctions
    Public CurrentUser As New clsSystemUser
    Public aes As New AesEverywhere.AES256
    Public DBName As String = "", DBUsername As String = "", DBPwd As String = "", ServerIP As String = "", FolderPath As String, TicketsPerDay As String
    Public DBName_Local As String = "ticketadb", DBUsername_Local As String = "root", DBPwd_Local As String = "18bYhubzEWs5832CcQw", connStr_Local As String = ""
    Public NumberOfCapture As Integer = 0, AllowMultiplePrinting As Integer = 0, ServerAddress As String = "", NumberOfDesktops As Integer = 0
    Public ACCESS_STAMP As String = "WJ3zMYi1wvSLOLOiEaqAbvA3maSmmCuEC7eW5Oo9GxZPZWVGyMdvFM6lnGut9t0lOnCmguRUU3UNZMKifodVe0NY61RDYsrawrLoT6MOjnH7tfoTEIXtXnWVXVS9y3frgAnoK71NBuqGu6JoRODyrWrSZUNugHsFBEksqaYXe4r0km7d9fNXOqJ4x8EPZcoFnxVf2b6E7rQjMMsqSdAK04GGgQNYck9IXhU9OdmJc1FxFfWwWx8mK8NEJvV1g7Fn"
    Public DesktopId As String = "", ComputerName As String = "", ComputerIPAddress As String = "", EmployeeStatusStored As String = ""
    Public ConnectedToLocalDB As Boolean = False
    Public ConnectedToRemoteDB As Boolean = False

    Public PixPath As String = "", connStr As String = "", PaperSize As String = "", PrinterName As String = "XP-80C"
    Public ForceClose As Boolean = False, DataFolder As String = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\Ticketa"

    

    Public Sub SetUserProperties(ByVal ds As DataSet)
        CurrentUser.Role = "Admin"
        CurrentUser.Fullname = "ADMIN USER"
        CurrentUser.Email = "master"
        CurrentUser.PWD = Encrypt("jewel")
        CurrentUser.DeleteItem = True
        CurrentUser.EditItem = True
        CurrentUser.AddItem = True
        CurrentUser.CreateAccount = True
        CurrentUser.ViewReports = True
        CurrentUser.ClearLogFiles = True
        CurrentUser.ViewLogReports = True
        CurrentUser.CaptureBiometric = True
        CurrentUser.CaptureStaff = True
        CurrentUser.SetParameters = True
        'CurrentUser.LogInDateTime = Format(DateTime.Now, "yyyy-MM-dd h:mm:ss")
        'CurrentUser.LogOutDateTime = Format(DateTime.Now, "yyyy-MM-dd h:mm:ss")
        'CurrentUser.ActionDateTime = Format(DateTime.Now, "yyyy-MM-dd h:mm:ss")
        CurrentUser.Master = True
    End Sub

    Public Function Encrypt(ByVal StringInput As String) As String
        Return aes.Encrypt(StringInput, ACCESS_STAMP)
    End Function

    Public Function Decrypt(ByVal StringInput As String) As String
        Return aes.Decrypt(StringInput, ACCESS_STAMP)
    End Function
End Module
