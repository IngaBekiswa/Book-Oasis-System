<%@ Page Title="" Async="true" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="ManageDetails.aspx.cs" Inherits="MiniProjectA_Website.ManageDetails" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
            <style>
    .edit-profile-container {
        width: 90%;
        max-width: 1200px; /* Limit the maximum width for larger screens */
        margin: 0 auto; /* Center the container */
        background-color: aliceblue;
        padding: 20px;
       /* box-shadow: 0 0 10px rgba(0, 0, 0, 0.1);*/
        border-radius: 8px;
        box-sizing: border-box; /* Ensure padding is included in the width */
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

/*    .save-btn:hover {
        background-color: aliceblue;
    }*/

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
                <a href="ManageDetails.aspx" class="title">Manage Book Details</a>
                    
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
                <input type="text" id="title" name="name"   runat="server">
           
                <label for="Genre">Genre:</label>
             <asp:DropDownList  ID="genres" runat="server" CssClass="form-select" style="color:black; background-color:white; font-weight:bold" >
              
                  <asp:ListItem Text="Fantasy" Value="Fantasy" />
                  <asp:ListItem Text="Horror" Value="Horror" />
                  <asp:ListItem Text="History" Value="History" />
                  <asp:ListItem Text="Travelling" Value="Travelling" />
                  <asp:ListItem Text="Science Fiction" Value="Science Fiction" />
                  <asp:ListItem Text="Romance" Value="Romance" />
             </asp:DropDownList>

                <label for="ISBN">ISBN:</label>
                <input type="email" id="isbn" name="email" readonly runat="server">
            
                <label for="name">Author:</label>
                <input type="text" id="author" name="Author"   runat="server">

                <label for="address">PublicationDate:</label>
                 <input type="text" id="PublicationDate" name="pd" readonly  runat="server">
         
                <label for="phone">Edition:</label>
                <input type="text" id="edition"   runat="server">

                <label for="publisher">Publisher:</label>
                <input type="text" id="publisher"  runat="server">
    
                <label for="description"> Description:</label>
                <input type="text" id="description" name="description" runat="server"  >
             

                <label for="name">Availability:</label>
                <input type="text" id="availability" name="name" readonly  runat="server">
    
               
      
     
          
            <div class="form-actions">
 
                <asp:Button ID="btnUpdate" type="submit" Text="Update" class="save-btn" runat="server" OnClick="btnUpdate_Click" />
              
                <asp:Button ID="btnCancel" type="submit" Text="Cancel" class="save-btn" runat="server" OnClick="btnCancel_Click" />
            </div>
            <br />
            <asp:Button ID="btnDelete" type="submit" class="cancel-btn" width="100%"  Text="Delete Book" runat="server" OnClick="btnDelete_Click" OnClientClick="return confirm('Are you sure you want to delete the book?');" />
        </form>
    </div>
    </div>
</asp:Content>
