Imports MySql.Data.MySqlClient
Imports System.Configuration

Public Class DBConnection
    Public Shared Function GetConnection() As MySqlConnection
        Dim connStr As String = ConfigurationManager.ConnectionStrings("BankingDB").ConnectionString
        Dim conn As New MySqlConnection(connStr)
        Return conn
    End Function
End Class

Imports System.Security.Cryptography
Imports System.Text

Public Class SecurityHelper
    Public Shared Function HashPassword(password As String) As String
        Using sha256 = SHA256.Create()
            Dim bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password))
            Return Convert.ToBase64String(bytes)
        End Using
    End Function
End Class