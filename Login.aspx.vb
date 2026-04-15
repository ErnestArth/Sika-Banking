Imports MySql.Data.MySqlClient

Public Class Login
    Inherits System.Web.UI.Page

    Protected Sub btnLogin_Click(sender As Object, e As EventArgs)
        Dim username = txtUsername.Text.Trim()
        Dim password = txtPassword.Text.Trim()

        Using conn = DBConnection.GetConnection()
            conn.Open()
            Dim sql = "SELECT u.UserID, u.RoleID, e.FirstName FROM Users u
                       INNER JOIN Employees e ON u.EmployeeID = e.EmployeeID
                       WHERE u.Username=@user AND u.Password=@pass"
            Dim cmd As New MySqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@user", username)
            cmd.Parameters.AddWithValue("@pass", password) ' Use hashed passwords in production!
            Dim reader = cmd.ExecuteReader()

            If reader.Read() Then
                Session("UserID") = reader("UserID")
                Session("RoleID") = reader("RoleID")
                Session("UserName") = reader("FirstName")
                Response.Redirect("Dashboard.aspx")
            Else
                lblMessage.Text = "Invalid username or password."
            End If
        End Using
    End Sub

End Class

Protected Sub Page_Load(sender As Object, e As EventArgs)
    If Session("UserID") Is Nothing Then
        Response.Redirect("~/Login.aspx")
    End If
    ' Optional role check
    If CInt(Session("RoleID")) <> 1 Then  ' 1 = Admin
        Response.Redirect("~/Unauthorized.aspx")
    End If
End Sub