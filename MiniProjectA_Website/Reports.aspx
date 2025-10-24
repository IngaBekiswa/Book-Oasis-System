<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="Reports.aspx.cs" Inherits="MiniProjectA_Website.Reports" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

       <title>BookOasis - Reports</title>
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
                <a href="HomeAdmin.aspx" style="opacity:0.5;" class="title">Dashboard </a>
                     
            </li>
             
            
        </ul>

        

         
    </nav>
</header>


<div class="container-fluid">


    <div class="main-content">
        <div class="dashboard">
            
             <a href="InventoryReports.aspx">
                    <div class="card">
                        <i class="fas fa-box-open"style="color: black"></i>
                        <h5>Inventory Reports</h5>
                    </div>
                </a>

             <a href="MemberActivityReports.aspx">
                    <div class="card">
                        <i class="fa-solid fa-chart-line"style="color: black"></i>
                        <h5>Member Activity</h5>
                    </div>
                </a>

            <a href="StatsHome.aspx">
                <div class="card">
                    <i class="fa-solid fa-chart-simple"style="color: black"></i>
                     <h5>Usage Statistics</h5>
                </div>
            </a>
            </div>
      
          
    </div>
    </div>

</asp:Content>

