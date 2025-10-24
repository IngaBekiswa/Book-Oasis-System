<%@ Page Title="" Async="true" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="ManageBooks.aspx.cs" Inherits="MiniProjectA_Website.ManageBooks" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

                       <title>BookOasis - Manage Books</title>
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
                <a href="ManageBooks.aspx" class="title">/Manage Books</a>
                    
            </li>
             
            
        </ul>

            <div class="navbar-collapse justify-content-end px-0">

         <div class="navbar-nav flex-row ms-auto align-items-center justify-content-end" style="padding:0px;">

               <!-- Search Bar -->
  <asp:TextBox 
     ID="txtSearch" 
     runat="server" 
     CssClass="form-control text-white bg-dark pe-5" 
     Placeholder="Search books..." />

        
             <asp:Button ID="btnSearch" runat="server"  Text="🔍"  style="width:30px;height:30px" OnClick="btnSearch_Click1"  />
              
         </div>
     </div>   

     
    </nav>
</header>
     
    

<div class="container-fluid">

    <h1 style="color:black; text-align:center">  Manage Books  </h1>



  <asp:GridView ID="newTable" DataKeyNames="BookId" runat="server" AutoGenerateColumns="false" OnRowCommand="newTable_RowCommand" CssClass="styled-grid">
      <Columns>
          <asp:TemplateField HeaderText="Title">
              <ItemTemplate>
                  <asp:TextBox ID="txtTitle" ReadOnly="true" runat="server" Text='<%# Eval("Title") %>'></asp:TextBox>
              </ItemTemplate>
          </asp:TemplateField>

               <asp:TemplateField HeaderText="Genre">
              <ItemTemplate>
                  <asp:TextBox ID="txtGenre" ReadOnly="true" runat="server" Text='<%# Eval("Genre") %>'></asp:TextBox>
                 
              </ItemTemplate>
         </asp:TemplateField>

              <asp:TemplateField HeaderText="ISBN">
              <ItemTemplate>
                  <asp:TextBox ID="txtISBN" ReadOnly="true" runat="server" Text='<%# Eval("ISBN") %>'></asp:TextBox>
              </ItemTemplate>
             </asp:TemplateField>


          <asp:ButtonField ButtonType="Button" runat="server" Text="Edit" CommandName="Edit" />
      </Columns>
  </asp:GridView>
<asp:Button ID="addBook" runat="server" class="save-btn" Width="25%" BackColor="LightBlue" Text="Add Book(+)" OnClick="addBook_Click"/>
    </div>
</asp:Content>
