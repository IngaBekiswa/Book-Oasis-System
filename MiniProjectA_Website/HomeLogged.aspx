<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="HomeLogged.aspx.cs" Inherits="MiniProjectA_Website.HomeLogged" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

       <title>BookOasis - Home</title>
   <style>
       .main-content {
           display: flex;
           background-color: white;
           justify-content: center;
           align-items: center;
           height: 100vh;
           padding-top: 10px;
           margin: 0 auto;
           display: flex;
           flex-wrap: wrap;

       }

       .centered-content {
           text-align: center;
           width: 100%;
           max-width: 1200px;
       }

       .dashboard {
           display: grid;
           grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
           gap: 20px;
           padding: 20px;
           display: flex;
           flex-wrap: wrap;
       }

       .card {
           background-color: #fff;
           padding: 30px;
           border-radius: 10px;
           box-shadow: 0 10px 30px rgba(0, 0, 0, 0.1);
           transition: transform 0.3s ease, box-shadow 0.3s ease;
           text-align: center;
           cursor: pointer;
       }

       .card:hover {
           transform: translateY(-5px);
           box-shadow: 0 20px 40px rgba(0, 0, 0, 0.2);
       }

       .card i {
           font-size: 3rem;
           color: royalblue;
           margin-bottom: 15px;
       }

       .card h5 {
           font-size: 1.2rem;
           font-weight: bold;
           color: royalblue;
       }

       .card a {
           text-decoration: none;
           color: inherit;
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
                <a href="HomeLogged.aspx" style="opacity:0.5;" class="title">Dashboard </a>
               <%-- <a href="AddIncident.aspx" class="title">/AddIncident</a>--%>
                    
            </li>
             
            
        </ul>

        

          <div class="navbar-collapse justify-content-end px-0">

            <div class="navbar-nav flex-row ms-auto align-items-center justify-content-end" style="padding:0px;">
                <%--<a class="nav-link" href="Notifications.aspx" id="drop1">
                    <img src="/img/notificationBell.png" alt="Notice" style="width:28px;height:28px" class="rounded-circle btn-notice">
                </a> --%> 
                <a class="nav-link" href="Profile.aspx" id="drop2">
                    <img src="/img/profile.png" alt="Profile" width="35" height="35" class="rounded-circle">
                </a>            
            </div>
        </div>
    </nav>
</header>


<div class="container-fluid">


    <div class="main-content">
        <div class="dashboard">
            <div>
             <a href="Profile.aspx">
                    <div class="card">
                        <i class="fas fa-address-card"style="color: black"></i>
                        <h5>Manage Profile</h5>
                    </div>
                </a>

             <a href="ViewBooks.aspx">
                    <div class="card">
                        <i class="fa-solid fa-book-open"style="color: black"></i>
                        <h5>View Books</h5>
                    </div>
                </a>

            <a href="ViewLoans.aspx">
                <div class="card">
                    <i class="fa-solid fa-clock"style="color: black"></i>
                     <h5>Track Loans</h5>
                </div>
            </a>
            </div>
            <div>
             <a href="ViewReservations.aspx">
                    <div class="card">
                        <i class="fas fa-book-bookmark"style="color: black"></i>
                        <h5>Reservations</h5>
                    </div>
                </a> 

                      <a href="FinePayments.aspx">
                 <div class="card">
                     <i class="fas fa-credit-card"style="color: black"></i>
                     <h5>Fines & Payments</h5>
                 </div>
             </a> 
                      <a href="ViewNotifications.aspx">
                 <div class="card">
                     <i class="fa-solid fa-bell"style="color: black"></i>
                     <h5>Notifications</h5>
                 </div>
             </a> 
            </div>
            </div>
    </div>
    </div>

</asp:Content>
