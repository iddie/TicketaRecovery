Public Class clsSystemUser
    'Declare Properties
    'Fullname,phone,role,Email,pwd,datecreated,accountstatus
    Private uRole As String
    Private uFullname As String
    Private uEmail As String
    Private uPWD As String
    Private uPhone As String
    Private uAccountstatus As Boolean

    'email,fullname,phone,role,pwd,datecreated,accountstatus,
    'AddItem,EditItem,DeleteItem,CaptureBiometric,CaptureStaff,CreateAccount,ClearLogFiles,SetParameters,ViewLogReports,ViewReports

    Private uDeleteItem As Boolean
    Private uEditItem As Boolean
    Private uAddItem As Boolean
    Private uCreateAccount As Boolean
    Private uViewReports As Boolean
    Private uClearLogFiles As Boolean
    Private uViewLogReports As Boolean
    Private uCaptureBiometric As Boolean
    Private uSetParameters As Boolean
    Private uCaptureStaff As Boolean
    Private uLogInDate As String
    Private uLogDate As String
    Private uLogOutDate As String
    Private uActionDate As String
    Private uMaster As Boolean
    Private uActivity As String
    Private uOperation As String
    Private uLogId As String

    ''''''''''''Set Properties''''''''''''''''''

    'Master
    Public Property Master() As Boolean
        Get
            Return uMaster
        End Get

        Set(ByVal value As Boolean)
            uMaster = value
        End Set
    End Property

    'Fullname
    Public Property Fullname() As String
        Get
            Return uFullname
        End Get

        Set(ByVal value As String)
            uFullname = value
        End Set
    End Property

    'Role
    Public Property Role() As String
        Get
            Return uRole
        End Get

        Set(ByVal value As String)
            uRole = value
        End Set
    End Property

    'Email
    Public Property Email() As String
        Get
            Return uEmail
        End Get

        Set(ByVal value As String)
            uEmail = value
        End Set
    End Property

    'PWD
    Public Property PWD() As String
        Get
            Return uPWD
        End Get

        Set(ByVal value As String)
            uPWD = value
        End Set
    End Property

    'Phone
    Public Property Phone() As String
        Get
            Return uPhone
        End Get

        Set(ByVal value As String)
            uPhone = value
        End Set
    End Property

    'Accountstatus
    Public Property Accountstatus() As Boolean
        Get
            Return uAccountstatus
        End Get

        Set(ByVal value As Boolean)
            uAccountstatus = value
        End Set
    End Property


    '****************** Permissions ******************

    'DeleteItem
    Public Property DeleteItem() As Boolean
        Get
            Return uDeleteItem
        End Get

        Set(ByVal value As Boolean)
            uDeleteItem = value
        End Set
    End Property

    'EditItem
    Public Property EditItem() As Boolean
        Get
            Return uEditItem
        End Get

        Set(ByVal value As Boolean)
            uEditItem = value
        End Set
    End Property

    'AddItem
    Public Property AddItem() As Boolean
        Get
            Return uAddItem
        End Get

        Set(ByVal value As Boolean)
            uAddItem = value
        End Set
    End Property

    'CreateAccount
    Public Property CreateAccount() As Boolean
        Get
            Return uCreateAccount
        End Get

        Set(ByVal value As Boolean)
            uCreateAccount = value
        End Set
    End Property

    'ViewReports
    Public Property ViewReports() As Boolean
        Get
            Return uViewReports
        End Get

        Set(ByVal value As Boolean)
            uViewReports = value
        End Set
    End Property

    'ClearLogFiles
    Public Property ClearLogFiles() As Boolean
        Get
            Return uClearLogFiles
        End Get

        Set(ByVal value As Boolean)
            uClearLogFiles = value
        End Set
    End Property

    'ViewLogReports
    Public Property ViewLogReports() As Boolean
        Get
            Return uViewLogReports
        End Get

        Set(ByVal value As Boolean)
            uViewLogReports = value
        End Set
    End Property

    'uSetParameters
    Public Property SetParameters() As Boolean
        Get
            Return uSetParameters
        End Get

        Set(ByVal value As Boolean)
            uSetParameters = value
        End Set
    End Property

    'CaptureStaff
    Public Property CaptureStaff() As Boolean
        Get
            Return uCaptureStaff
        End Get

        Set(ByVal value As Boolean)
            uCaptureStaff = value
        End Set
    End Property

    'CaptureBiometric
    Public Property CaptureBiometric() As Boolean
        Get
            Return uCaptureBiometric
        End Get

        Set(ByVal value As Boolean)
            uCaptureBiometric = value
        End Set
    End Property

    'LogInDate
    Public Property LogInDate() As String
        Get
            Return uLogInDate
        End Get

        Set(ByVal value As String)
            uLogInDate = value
        End Set
    End Property

    'LogOutDate
    Public Property LogOutDate() As String
        Get
            Return uLogOutDate
        End Get

        Set(ByVal value As String)
            uLogOutDate = value
        End Set
    End Property

    'ActionDate
    Public Property ActionDate() As String
        Get
            Return uActionDate
        End Get

        Set(ByVal value As String)
            uActionDate = value
        End Set
    End Property

    'LogDate
    Public Property LogDate() As String
        Get
            Return uLogDate
        End Get

        Set(ByVal value As String)
            uLogDate = value
        End Set
    End Property

    'uActivity
    Public Property Activity() As String
        Get
            Return uActivity
        End Get

        Set(ByVal value As String)
            uActivity = value
        End Set
    End Property

    'Operation
    Public Property Operation() As String
        Get
            Return uOperation
        End Get

        Set(ByVal value As String)
            uOperation = value
        End Set
    End Property

    'Log ID
    Public Property LogId() As String
        Get
            Return uLogId
        End Get

        Set(ByVal value As String)
            uLogId = value
        End Set
    End Property
End Class
