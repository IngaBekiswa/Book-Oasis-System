<%@ Page Title="" Async="true" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="LoginPage.aspx.cs" Inherits="MiniProjectA_Website.LoginPage" EnableEventValidation="false" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
       
            <div class="container" style="margin-top: 100px; max-width: 500px;">
    <h2 class="text-center">Login</h2>
    <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label> <!-- Change rhis at some point -->
    
    <asp:Panel runat="server" >
    
        <div class="form-group">
            <label for="txtEmail">Email</label>
            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" Placeholder="Enter email" TextMode="Email" />
        </div>

               <div class="form-group">
           <label for="txtPassword">Email</label>
           <asp:TextBox ID="txtPassword" runat="server"  CssClass="form-control" Placeholder="Enter Password" TextMode="Password" />
           
       </div>
        <br />
        <asp:Button ID="btnLogin" Text="Login" CssClass="btn btn-primary btn-block" runat="server" OnClick="btnLogin_Click" />

        <div class="text-center">
            <span>Don't have an existing account?</span>
            <asp:HyperLink ID="regLink" runat="server" NavigateUrl="~/RegisterPage.aspx" CssClass="text-primary">Register</asp:HyperLink>
        </div>
    </asp:Panel>
</div>
</asp:Content>

