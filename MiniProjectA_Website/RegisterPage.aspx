<%@ Page Title="" Async="true" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="RegisterPage.aspx.cs" Inherits="MiniProjectA_Website.RegisterPage" EnableEventValidation="false" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
        <div class="container" style="margin-top: 100px; max-width: 500px;">
    <h2 class="text-center">Register</h2>
    <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label>
    
    <asp:Panel runat="server" DefaultButton="btnRegister">

        <div class="form-group">
            <label for="txtEmail">Email</label>
            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" Placeholder="Enter email" TextMode="Email" />
        </div>


        <div class="form-group">
            <label for="txtName">Name</label>
            <asp:TextBox ID="txtName" runat="server" CssClass="form-control" Placeholder="Enter name" />
        </div>


        <div class="form-group">
            <label for="txtSurname">Surname</label>
            <asp:TextBox ID="txtSurname" runat="server" CssClass="form-control" Placeholder="Enter surname" />
        </div>


        <div class  ="form-group">
            <label for ="txtAddress">Address</label>
            <asp:TextBox ID="txtAddress" runat="server"  CssClass="form-control" Placeholder="Enter address" />
        </div>
          

     <div class="form-group">
         <label for="txtPhone">PhoneNymber</label>
         <asp:TextBox ID="txtPhone" runat="server" TextMode="Phone" CssClass="form-control" Placeholder="Enter phone number" MaxLength="10" />
     </div>


        <div class="form-group">
            <label for="txtPassword">Password</label>
            <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="form-control" Placeholder="Enter password" />
        </div>




        <div class="form-group">
            <label for="txtConfirmPassword">Confirm Password</label>
            <asp:TextBox ID="txtConfirmPassword" runat="server" TextMode="Password" CssClass="form-control" Placeholder="Confirm password" />
        </div>


        <div class="form-group form-check">
            <asp:CheckBox ID="chkTerms" runat="server" CssClass="form-check-input" />
            <label class="form-check-label" for="chkTerms">I agree to the Terms and Conditions</label>
        </div>

        <br />
        <asp:Button ID="btnRegister" runat="server" Text="Create Account" CssClass="btn btn-primary btn-block" OnClick="btnRegister_Click"  />
   
         <br />

        <div class="text-center">
            <span>Already have an account? </span>
            <asp:HyperLink ID="lnkLogin" runat="server" NavigateUrl="LoginPage.aspx" CssClass="text-primary">Log In</asp:HyperLink>
        </div>
    </asp:Panel>
</div>
</asp:Content>
