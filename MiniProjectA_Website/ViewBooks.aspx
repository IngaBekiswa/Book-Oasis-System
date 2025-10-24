<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="ViewBooks.aspx.cs" Inherits="MiniProjectA_Website.ViewBooks" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

           <title>BookOasis - View Books</title>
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
                <a href="ViewBooks.aspx" class="title">/Catalogue</a>
                    
            </li>
             
            
        </ul>

        

          <div class="navbar-collapse justify-content-end px-0">

            <div class="navbar-nav flex-row ms-auto align-items-center justify-content-end" style="padding:0px;">

                  <!-- Search Bar -->
     <asp:TextBox 
        ID="txtSearch" 
        runat="server" 
        CssClass="form-control text-white bg-dark pe-5" 
        Placeholder="Search cars..." />

                <%--<a>
                        <asp:TextBox ID="txtSearch" CssClass="form-control" TextColor="White"  runat="server" PalceHolder="Search Books"  />
                </a>--%>
                <asp:Button ID="btnSearch" runat="server"  Text="🔍"  style="width:30px;height:30px" OnClick="btnSearch_Click1"  />
               <%-- <a class="nav-link" href="Notifications.aspx" id="drop1">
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

    <h1 style="color:black; text-align:center">          Books  </h1>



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

                <asp:TemplateField HeaderText="Author">
                <ItemTemplate>
                    <asp:TextBox ID="txtAuthor" ReadOnly="true" runat="server" Text='<%# Eval("Author") %>'></asp:TextBox>
                </ItemTemplate>
               </asp:TemplateField>

       
            <asp:TemplateField HeaderText="PublicationDate">
                <ItemTemplate>
                    <asp:TextBox ID="txtPublicationDate" ReadOnly="true" runat="server" TextMode="Date" Text='<%# Eval("PublicationDate", "{0:yyyy-MM-dd}") %>' ></asp:TextBox>
                </ItemTemplate>
            </asp:TemplateField>
            
            <asp:TemplateField HeaderText="Edition">
                <ItemTemplate>
                    <asp:TextBox ID="txtEdition" runat="server" ReadOnly="true" Text='<%# Eval("Edition") %>'></asp:TextBox>
                </ItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="Publisher">
                <ItemTemplate>
                    <asp:TextBox ID="TextBox4" runat="server" ReadOnly="true" Text='<%# Eval("Publisher") %>'></asp:TextBox>
                </ItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="Description">
                <ItemTemplate>
                    <asp:TextBox ID="TextBox5" runat="server" ReadOnly="true"  Text='<%# Eval("Description") %>'></asp:TextBox>
                    <%-- <asp:Button id="more" runat="server"/>--%>
                </ItemTemplate>
                
            </asp:TemplateField>
            <asp:ButtonField ButtonType="Button" runat="server" Text="View More" CommandName="ViewMore" />
        </Columns>
    </asp:GridView>



   <%-- <asp:GridView ID="BooksGrid" runat="server" AutoGenerateColumns="False" CssClass="table" DataKeyNames="BookId">
    <Columns>
        <asp:BoundField DataField="Number" HeaderText="Number" ReadOnly="true" />
        <asp:TemplateField HeaderText="Title">
            <ItemTemplate>
                <asp:TextBox ID="txtTitle" runat="server" Text='<%# Eval("Title") %>' />
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Genre">
            <ItemTemplate>
                <asp:TextBox ID="txtGenre" runat="server" Text='<%# Eval("Genre") %>' />
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="ISBN">
            <ItemTemplate>
                <asp:TextBox ID="txtIsbn" runat="server" Text='<%# Eval("ISBN") %>' />
            </ItemTemplate>
        </asp:TemplateField>
    </Columns>
</asp:GridView>--%>

<%--<table border="1" cellpadding="8" cellspacing="0" style="width:100%; border-collapse:collapse; text-align:left;">
  <thead>
    <tr>
      <th>Number</th>
      <th>Title</th>
      <th>Genre</th>
      <th>Availability</th>
      <th>Edition</th>
      <th>Publisher</th>
      <th>Description</th>
      <th>Available Copies</th>
    </tr>
  </thead>
  <tbody>
    <tr>
      <td><input type="text" value="1" readonly></td>
      <td><input type="text" value="The Great Gatsby"></td>
      <td><input type="text" value="Fiction"></td>
      <td><input type="text" value="Available"></td>
        <td><input type="date" value=""></td>
    </tr>
    <tr>
      <td><input type="text" value="2" readonly></td>
      <td><input type="text" value="Introduction to Algorithms"></td>
      <td><input type="text" value="Education"></td>
      <td><input type="text" value="Checked Out"></td>
    </tr>
    <tr>
      <td><input type="text" value="3" readonly></td>
      <td><input type="text" value="Harry Potter and the Sorcerer's Stone"></td>
      <td><input type="text" value="Fantasy"></td>
      <td><input type="text" value="Available"></td>
    </tr>
  </tbody>
</table>--%>

    </div>

</asp:Content>
