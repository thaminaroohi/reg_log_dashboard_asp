<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="MyWebApp.Login" %>
<!DOCTYPE html>
<html>
<body>
    <form id="form1" runat="server">
        <div style="width:350px">
            <h2>Login</h2>
            <asp:Label ID="lblLoginMsg" runat="server" ForeColor="Red"></asp:Label><br />
            <asp:Label Text="Email" runat="server"></asp:Label><br />
            <asp:TextBox ID="txtEmailLogin" runat="server"></asp:TextBox><br />
            <asp:Label Text="Password" runat="server"></asp:Label><br />
            <asp:TextBox ID="txtPasswordLogin" runat="server" TextMode="Password"></asp:TextBox><br /><br />
            <asp:Button ID="btnLogin" runat="server" Text="Login" OnClick="btnLogin_Click" />
        </div>
    </form>
</body>
</html>