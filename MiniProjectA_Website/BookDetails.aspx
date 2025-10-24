<%@ Page Title="" Async="true"  Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="BookDetails.aspx.cs" Inherits="MiniProjectA_Website.BookDetails" %>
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
                <a href="HomeLogged.aspx" style="opacity:0.5;" class="title">Dashboard /</a>
                <a href="BookDetails.aspx" class="title">Book Details</a>
                    
            </li>
             
            
        </ul>

        

         <div class="navbar-collapse justify-content-end px-0">

            <div class="navbar-nav flex-row ms-auto align-items-center justify-content-end" style="padding:0px;">
                <a class="nav-link" href="Notifications.aspx" id="drop1">
                    <img src="/img/notificationBell.png" alt="Notice" style="width:28px;height:28px" class="rounded-circle btn-notice">
                </a>  
                <a class="nav-link" href="Profile.aspx" id="drop2">
                    <img src="/img/profile.png" alt="Profile" width="35" height="35" class="rounded-circle">
                </a>            
            </div>
        </div>
    </nav>
</header>



<div class="container-fluid">
    <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label> <!-- Change rhis at some point -->
    <div class="edit-profile-container">
        <h1>Book Details</h1>
        <form action="submit-profile" method="post">
           
                <label for="name">Title:</label>
                <input type="text" id="title" name="name" readonly  runat="server">
           
                <label for="Genre">Genre:</label>
                <input type="text" id="genre" runat="server" readonly name="genre">

                <label for="ISBN">ISBN:</label>
                <input type="email" id="isbn" name="email" readonly runat="server">
            
                <label for="name">Author:</label>
                <input type="text" id="author" name="Author" readonly  runat="server">

                <label for="address">PublicationDate:</label>
                 <input type="text" id="PublicationDate" name="pd" readonly  runat="server">
         
                <label for="phone">Edition:</label>
                <input type="text" id="edition" readonly  runat="server">

               <label for="publisher">Publisher:</label>
                <input type="text" id="publisher" readonly runat="server">
    
                <label for="description"> Description:</label>
                <input type="text" id="descripion" runat="server" readonly name="desc" >

                <label for="name">Availability:</label>
                <input type="text" id="availability" name="name" readonly  runat="server">
    
               
      
     
          
            <div class="form-actions">
 
                <asp:Button ID="btnReserve" type="submit" Text="Reserve" class="save-btn" runat="server" OnClick="btnReserve_Click" />
              
                 <asp:Button ID="btnCancel" type="submit" Text="Cancel" class="cancel-btn" runat="server" OnClick="btnCancel_Click" />
            </div>
        </form>
    </div>
    </div>
</asp:Content>
