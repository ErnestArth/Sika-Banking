Imports MySql.Data.MySqlClient

Public Class CustomerDAL

    ' Get all customers
    Public Shared Function GetAllCustomers() As DataTable
        Dim dt As New DataTable()
        Using conn = DBConnection.GetConnection()
            conn.Open()
            Dim cmd As New MySqlCommand("SELECT * FROM Customers", conn)
            Dim adapter As New MySqlDataAdapter(cmd)
            adapter.Fill(dt)
        End Using
        Return dt
    End Function

    ' Add new customer
    Public Shared Sub AddCustomer(firstName As String, lastName As String,
                                   dob As Date, gender As String, phone As String,
                                   email As String, address As String, nationalID As String)
        Using conn = DBConnection.GetConnection()
            conn.Open()
            Dim sql = "INSERT INTO Customers (FirstName, LastName, DateOfBirth, Gender,
                       PhoneNumber, Email, Address, NationalID, DateRegistered)
                       VALUES (@fn, @ln, @dob, @gen, @ph, @em, @addr, @nid, @reg)"
            Dim cmd As New MySqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@fn", firstName)
            cmd.Parameters.AddWithValue("@ln", lastName)
            cmd.Parameters.AddWithValue("@dob", dob)
            cmd.Parameters.AddWithValue("@gen", gender)
            cmd.Parameters.AddWithValue("@ph", phone)
            cmd.Parameters.AddWithValue("@em", email)
            cmd.Parameters.AddWithValue("@addr", address)
            cmd.Parameters.AddWithValue("@nid", nationalID)
            cmd.Parameters.AddWithValue("@reg", Date.Today)
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    ' Delete customer
    Public Shared Sub DeleteCustomer(customerID As Integer)
        Using conn = DBConnection.GetConnection()
            conn.Open()
            Dim cmd As New MySqlCommand("DELETE FROM Customers WHERE CustomerID=@id", conn)
            cmd.Parameters.AddWithValue("@id", customerID)
            cmd.ExecuteNonQuery()
        End Using
    End Sub

End Class