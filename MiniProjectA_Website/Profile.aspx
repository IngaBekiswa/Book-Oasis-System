<%@ Page Title="" Async="true" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="Profile.aspx.cs" Inherits="MiniProjectA_Website.Profile" EnableEventValidation="false" %>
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

        /*.save-btn:hover {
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
                <a href="HomeLogged.aspx" style="opacity:0.5;" class="title">Dashboard /</a>
                <a href="Profile.aspx" class="title">Profile</a>
                    
            </li>
             
            
        </ul>

        

         <div class="navbar-collapse justify-content-end px-0">

            <div class="navbar-nav flex-row ms-auto align-items-center justify-content-end" style="padding:0px;">
              <%--  <a class="nav-link" href="Notifications.aspx" id="drop1">
                    <img src="/img/notificationBell.png" alt="Notice" style="width:28px;height:28px" class="rounded-circle btn-notice">
                </a>  --%>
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
        <h1>Edit Profile</h1>
        <form action="submit-profile" method="post">
           
                <label for="name">Name:</label>
                <input type="text" id="name" name="name"  runat="server">
           
          <%--      <label for="surname">Surname:</label>
                <input type="text" id="surname" name="surname" value="Andazi, comment out">--%>

                <label for="email">Email:</label>
                <input type="email" id="email" name="email" runat="server">

                <label for="address">Address:</label>
                 <input type="text" id="address" name="address"  runat="server">
         
                <label for="phone">Phone:</label>
                <input type="text" id="phone" name="phone"  runat="server">

               <label for="password">Password:</label>
                <input type="password" id="password" name="password" runat="server">
    
          
    
               
      
     
          
            <div class="form-actions">
                <asp:Button ID="btnUpdateMember" type="submit" Text="Update" class="save-btn" runat="server" OnClick="btnUpdateMember_Click" />
                 <asp:Button ID="btnCancel" type="submit" Text="Cancel" class="cancel-btn" runat="server" OnClick="btnCancel_Click" />
            </div>
        </form>
    </div>
    </div>

</asp:Content>
