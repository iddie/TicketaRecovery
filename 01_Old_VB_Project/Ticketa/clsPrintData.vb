Imports System.Collections.Generic

Public Class clsPrintDatas : Inherits List(Of clsPrintData)

End Class

Public Class clsPrintData
    Private mStaffID As String
    Private mStaffName As String
    Private mDept As String
    Private mTicketNo As String
    Private mTicketDate As String
    Private mTicketValue As String
    Private mQRCode As Image

    Public Property Dept() As String
        Get
            Return mDept
        End Get
        Set(ByVal value As String)
            mDept = value
        End Set
    End Property

    Public Property TicketNo() As String
        Get
            Return mTicketNo
        End Get
        Set(ByVal value As String)
            mTicketNo = value
        End Set
    End Property

    Public Property QRCode() As Image
        Get
            Return mQRCode
        End Get
        Set(ByVal value As Image)
            mQRCode = value
        End Set
    End Property

    Public Property TicketValue() As String
        Get
            Return mTicketValue
        End Get
        Set(ByVal value As String)
            mTicketValue = value
        End Set
    End Property

    Public Property TicketDate() As String
        Get
            Return mTicketDate
        End Get
        Set(ByVal value As String)
            mTicketDate = value
        End Set
    End Property

    Public Property StaffID() As String
        Get
            Return mStaffID
        End Get
        Set(ByVal value As String)
            mStaffID = value
        End Set
    End Property

    Public Property StaffName() As String
        Get
            Return mStaffName
        End Get
        Set(ByVal value As String)
            mStaffName = value
        End Set
    End Property
End Class
