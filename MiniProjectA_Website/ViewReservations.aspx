<%@ Page Title="" Async="true" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="ViewReservations.aspx.cs" Inherits="MiniProjectA_Website.ViewReservations" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
                          <title>BookOasis - View Reservations</title>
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
       table input {
  width: 100%;
  border: none;
  padding: 4px;
  box-sizing: border-box;
}
               .search-bar {
            margin-bottom: 20px;
        }
        .search-bar label {
            font-weight: bold;
        }



        .styled-grid {
    width: 100%;               
    border-collapse: collapse; 
    font-size: 16px;           
}

.styled-grid th, .styled-grid td {
    border: 1px solid #ddd;   
    padding: 12px;              
    text-align: left;         
}

.styled-grid th {
    background-color: #f2f2f2;  
    font-weight: bold;
}

.styled-grid tr:nth-child(even) {
    background-color: #fafafa;  
}

.styled-grid tr:hover {
    background-color: #e6f7ff;  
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
                <a href="HomeLogged.aspx" style="opacity:0.5;" class="title">Home </a>
                <a href="ViewBooks.aspx" class="title">/Reservations</a>
                    
            </li>
             
            
        </ul>

        

        <div class="navbar-collapse justify-content-end px-0">

            <div class="navbar-nav flex-row ms-auto align-items-center justify-content-end" style="padding:0px;">
                <%--<a class="nav-link" href="Notifications.aspx" id="drop1">
                    <img src="/img/notificationBell.png" alt="Notice" style="width:28px;height:28px" class="rounded-circle btn-notice">
                </a>--%>  
                <a class="nav-link" href="Profile.aspx" id="drop2">
                    <img src="/img/profile.png" alt="Profile" width="35" height="35" class="rounded-circle">
                </a>            
            </div>
        </div>
    </nav>
</header>

<div class="container-fluid">
     <h1 style="color:black; text-align:center">Reservations  </h1>


    <asp:GridView ID="Reservations"  runat="server" AutoGenerateColumns="false" CssClass="styled-grid">
        <Columns>
  
            <asp:TemplateField HeaderText="Title">
                <ItemTemplate>
                    <asp:TextBox ID="txtTitle" ReadOnly="true" runat="server" Text='<%# Eval("BookName") %>'></asp:TextBox>
                </ItemTemplate>
            </asp:TemplateField>


                 <asp:TemplateField HeaderText="Reservation Date">
                <ItemTemplate>
                    <asp:TextBox ID="txtRDate" ReadOnly="true" runat="server" Text='<%# Eval("ReservationDate", "{0:yyyy-MM-dd}") %>'></asp:TextBox>
                   
                </ItemTemplate>
           </asp:TemplateField>

                <asp:TemplateField HeaderText="Expiry Date">
                <ItemTemplate>
                    <asp:TextBox ID="txtEDate" ReadOnly="true" runat="server" Text='<%# Eval("ExpiryDate", "{0:yyyy-MM-dd}") %>'></asp:TextBox>
                </ItemTemplate>
               </asp:TemplateField>

                <asp:TemplateField HeaderText="Status">
                <ItemTemplate>
                    <asp:TextBox ID="txtStatus" ReadOnly="true" runat="server" Text='<%# Eval("Status") %>'></asp:TextBox>
                </ItemTemplate>
               </asp:TemplateField>

        </Columns>
    </asp:GridView>


    </div>

</asp:Content>
