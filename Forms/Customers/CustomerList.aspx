<%@ Page Language="VB" CodeBehind="CustomerList.aspx.vb"
Inherits="BankingSystem.CustomerList" %>
<html>
  <body>
    <h2>Customer Management</h2>
    <asp:Button
      ID="btnAdd"
      runat="server"
      Text="+ Add Customer"
      OnClick="btnAdd_Click"
    />
    <asp:GridView
      ID="gvCustomers"
      runat="server"
      AutoGenerateColumns="False"
      OnRowDeleting="gvCustomers_RowDeleting"
      DataKeyNames="CustomerID"
    >
      <Columns>
        <asp:BoundField DataField="CustomerID" HeaderText="ID" />
        <asp:BoundField DataField="FirstName" HeaderText="First Name" />
        <asp:BoundField DataField="LastName" HeaderText="Last Name" />
        <asp:BoundField DataField="PhoneNumber" HeaderText="Phone" />
        <asp:BoundField DataField="Email" HeaderText="Email" />
        <asp:BoundField DataField="DateRegistered" HeaderText="Registered" />
        <asp:CommandField ShowDeleteButton="True" />
      </Columns>
    </asp:GridView>
  </body>
</html>
