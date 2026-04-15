<%@ Page Language="VB" CodeBehind="Login.aspx.vb" Inherits="BankingSystem.Login"
%>
<html>
  <body>
    <h2>Banking System Login</h2>
    <asp:TextBox ID="txtUsername" runat="server" Placeholder="Username" />
    <asp:TextBox
      ID="txtPassword"
      runat="server"
      TextMode="Password"
      Placeholder="Password"
    />
    <asp:Button
      ID="btnLogin"
      runat="server"
      Text="Login"
      OnClick="btnLogin_Click"
    />
    <asp:Label ID="lblMessage" runat="server" ForeColor="Red" />
  </body>
</html>
