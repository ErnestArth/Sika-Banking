Public Class CustomerList
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs)
        If Not IsPostBack Then
            LoadCustomers()
        End If
    End Sub

    Private Sub LoadCustomers()
        gvCustomers.DataSource = CustomerDAL.GetAllCustomers()
        gvCustomers.DataBind()
    End Sub

    Protected Sub btnAdd_Click(sender As Object, e As EventArgs)
        Response.Redirect("AddCustomer.aspx")
    End Sub

    Protected Sub gvCustomers_RowDeleting(sender As Object, e As GridViewDeleteEventArgs)
        Dim id = CInt(gvCustomers.DataKeys(e.RowIndex).Value)
        CustomerDAL.DeleteCustomer(id)
        LoadCustomers()
    End Sub

End Class