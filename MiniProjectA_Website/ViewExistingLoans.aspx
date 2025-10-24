<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="ViewExistingLoans.aspx.cs" Inherits="MiniProjectA_Website.ViewExistingLoans" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
                                  <title>BookOasis - View Existing Loans</title>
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
                <a href="HomeAdmin.aspx" style="opacity:0.5;" class="title">Home </a>
                <a href="ViewExistingLoans.aspx" class="title">/Loans</a>
                    
            </li>
             
            
        </ul>

        

<%--          <div class="navbar-collapse justify-content-end px-0">

            <div class="navbar-nav flex-row ms-auto align-items-center justify-content-end" style="padding:0px;">
                <a class="nav-link" href="Notifications.aspx" id="drop1">
                    <img src="/img/notificationBell.png" alt="Notice" style="width:28px;height:28px" class="rounded-circle btn-notice">
                </a>  
                <a class="nav-link" href="Profile.aspx" id="drop2">
                    <img src="/img/profile.png" alt="Profile" width="35" height="35" class="rounded-circle">
                </a>            
            </div>
        </div>--%>
    </nav>
</header>
    

<div class="container-fluid">

    <h1 style="color:black; text-align:center">Loans  </h1>


    <asp:GridView ID="AllLoans" DataKeyNames="LoanId"  runat="server" AutoGenerateColumns="false" OnRowCommand="editLoan_RowCommand" CssClass="styled-grid">
        <Columns>
   <%--         <asp:TemplateField HeaderText="Book">
                <ItemTemplate>
                    <asp:TextBox ID="txtBook" ReadOnly="true" runat="server" Text='<%# Eval("BookID") %>'></asp:TextBox>
                </ItemTemplate>
            </asp:TemplateField>--%>

                          <asp:TemplateField HeaderText="Title">
                <ItemTemplate>
                    <asp:TextBox ID="txtTitle" ReadOnly="true" runat="server" Text='<%# Eval("BookName") %>'></asp:TextBox>
                </ItemTemplate>
            </asp:TemplateField>


                 <asp:TemplateField HeaderText="Check Out Date">
                <ItemTemplate>
                    <asp:TextBox ID="txtRDate" ReadOnly="true" runat="server" Text='<%# Eval("CheckOutDate", "{0:yyyy-MM-dd}") %>'></asp:TextBox>
                   
                </ItemTemplate>
           </asp:TemplateField>

                <asp:TemplateField HeaderText="Due Date">
                <ItemTemplate>
                    <asp:TextBox ID="txtEDate" ReadOnly="true" runat="server" Text='<%# Eval("DueDate", "{0:yyyy-MM-dd}") %>'></asp:TextBox>
                </ItemTemplate>
               </asp:TemplateField>

              <asp:TemplateField HeaderText="Member Name">
               <ItemTemplate>
                 <asp:TextBox ID="txtMemberName" ReadOnly="true" runat="server" Text='<%# Eval("MemberName") %>'></asp:TextBox>
               </ItemTemplate>
             </asp:TemplateField>

                <asp:TemplateField HeaderText="Check In Date">
                <ItemTemplate>
                    <asp:TextBox ID="txtStatus" ReadOnly="true" runat="server" Text='<%# Eval("CheckInDate", "{0:yyyy-MM-dd}") %>'></asp:TextBox>
                </ItemTemplate>
               </asp:TemplateField>

             <asp:ButtonField ButtonType="Button" runat="server" Text="Edit" CommandName="Edit" />
        </Columns>
    </asp:GridView>


    </div>
</asp:Content>
