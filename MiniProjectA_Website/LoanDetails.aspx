<%@ Page Title="" Async="true" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="LoanDetails.aspx.cs" Inherits="MiniProjectA_Website.LoanDetails" %>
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
                <a href="BookDetails.aspx" class="title">Loan Details</a>
                    
            </li>
             
            
        </ul>

        
 
    </nav>
</header>



<div class="container-fluid">
    <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label> 
    <div class="edit-profile-container">
        <h1>Book Details</h1>
        <form action="submit-profile" method="post">
           
                <label for="name">Title:</label>
                <input type="text" id="title" name="name" readonly  runat="server">
           
                <label for="CheckOutDate">Check Out Date:</label>
                <input type="text" id="checkDate" runat="server" readonly name="cDate">

                <label for="DueDate">Due Date:</label>
                <input type="text" id="dueDate" name="DueDate" readonly runat="server">
            
                <label for="name">Member Name:</label>
                <input type="text" id="MemberName" name="MemberName" readonly runat="server">

                <label for="address">Check In Date:</label>
                 <input type="text" id="CheckInDate" name="CheckInDate" readonly  runat="server">
         
          
            <div class="form-actions">
 
                <asp:Button ID="btnUpdate" type="submit" Text="CheckIn Loan" class="save-btn" runat="server" OnClick="btnUpdate_Click"/>
              
                 <asp:Button ID="btnCancel" type="submit" Text="Cancel" class="cancel-btn" runat="server" OnClick="btnCancel_Click" />
            </div>
        </form>
    </div>
    </div>

</asp:Content>
