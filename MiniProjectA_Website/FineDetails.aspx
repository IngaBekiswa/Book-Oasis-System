<%@ Page Title="" Async="true" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="FineDetails.aspx.cs" Inherits="MiniProjectA_Website.FineDetails" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
                <style>
    .edit-profile-container {
        width: 90%;
        max-width: 1200px;
        margin: 0 auto; 
        background-color: aliceblue;
        padding: 20px;
      
        border-radius: 8px;
        box-sizing: border-box;
    }

    h1 {
        margin-bottom: 20px;
        font-size: 24px;
        text-align: center;
    }

    form {
        display: flex;
        flex-direction: column;
    }

    .form-group {
        margin-bottom: 15px;
    }

    label {
        margin-bottom: 5px;
        font-weight: bold;
        color: #333;
    }

    input[type="text"], input[type="email"], input[type="password"] {
        width: 100%;
        padding: 10px;
        border: 1px solid #ddd;
        border-radius: 4px;
        box-sizing: border-box;
    }

    

    input[readonly] {
        background-color: #f4f4f4;
    }

    .form-actions {
        display: flex;
        justify-content: space-between;
        margin-top: 20px;
    }

    .forms{
        display:flex;
        justify-content:space-evenly;
    }

    .save-btn, .cancel-btn {
        background-color: royalblue;
        color: #fff;
        border: none;
        padding: 10px 20px;
        border-radius: 4px;
        cursor: pointer;
        font-size: 16px;
        width: 48%;
    }

    .cancel-btn {
        background-color: red;
    }

 

    .cancel-btn:hover {
        background-color: red;
    }
</style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
                        <header class="app-header theme-header">
    <nav class="navbar navbar-expand-lg navbar-light">
        <ul class="navbar-nav">
            <li class="nav-item d-block d-xl-none">
                <a class="nav-link sidebartoggler nav-icon-hover" id="headerCollapse" href="javascript:void(0)">
                    <i class="ti ti-menu-2"></i>
                </a>
            </li>
            <li class="nav-item">
                <a href="HomeAdmin.aspx" style="opacity:0.5;" class="title">Dashboard /</a>
                <a href="FineDetails.aspx" class="title">Fine Details</a>
                    
            </li>
             
            
        </ul>

        
    </nav>
</header>



<div class="container-fluid">
    <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label> <!-- Change rhis at some point -->
    <div class="edit-profile-container">
        <h1>Book Details</h1>
        <form action="submit-profile" method="post">
           
    <label for="name">Title:</label>
    <input type="text" id="title" name="name" readonly  runat="server">
           
 

    <label for="name">Member Name:</label>
    <input type="text" id="MemberName" name="MemberName" readonly runat="server">

    <label for="address">Fine Status:</label>
     <input type="text" id="Status" name="Status" readonly  runat="server">

    <label for="address">Amount owed:</label>
    <input type="text" id="amount" name="amount" readonly  runat="server">
     
          
            <div class="form-actions">
 
                <asp:Button ID="btnUpdate" type="submit" Text="Pay" class="save-btn" runat="server" OnClick="btnUpdate_Click" />
              
                <asp:Button ID="btnCancel" type="submit" Text="Cancel" class="save-btn" runat="server" OnClick="btnCancel_Click" />
            </div>
            <br />
        </form>
    </div>
    </div>
</asp:Content>
