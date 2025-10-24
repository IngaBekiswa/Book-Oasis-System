<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="UsageReports.aspx.cs" Inherits="MiniProjectA_Website.UsageReports" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
                 <title>BookOasis - Usage Reports</title>

    <script  src="https://cdn.jsdelivr.net/npm/chart.js"></script>  <%-- script for graph--%>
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

  .table { border-collapse: collapse; width: 60%; }
  .table th, .table td { border: 1px solid #ccc; padding: 10px; text-align: left; }
  .table th { background-color: #f5f5f5; }

        #chartContainer, #map {
          width: 100%;
          max-width: 600px;
          height: 400px;
          margin: 20px auto;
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
                <a href="UsageReports.aspx" class="title">/Usage Statistics</a>
                    
            </li>
             
            
        </ul>

                 
    </nav>
</header>
     
    

<div class="container-fluid">

    <h1 style="color:black; text-align:center">  Usage Statistics  </h1>

    <%--start--%>
    <div id="chartContainer">
        <canvas id="chartCanvas"></canvas>
    </div>
    <asp:Literal ID="BookLabels" runat="server" Visible="false" />
    <asp:Literal ID="BookInfo" runat="server" Visible="false" />

    <script>
        const labels = <%= BookLabels.Text %>;
        const data = <%= BookInfo.Text %>;

        const ctx = document.getElementById('chartCanvas').getContext('2d');
        new Chart(ctx, {
            type: 'bar',
            data: {
                labels: labels,
                datasets: [{
                    label: 'Most Loaned-Out Books',
                    data: data,
                    backgroundColor: differentColours(data.length)
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                scales: {
                    y: { beginAtZero: true, title: { display: true, text: 'Loan Count' } },
                    x: { title: { display: true, text: 'Book Title'}}
                }
            }

        });

        function differentColours(n) {
            const c = ['#FF6384', '#36A2EB', '#FFCE56', '#4BC0C0', '#9966FF', '#FF9F40', '#00C49F', '#C71585'];
            return Array.from({ length: n }, (_, i) => c[i % c.length]);       }

    </script>




    <%--end--%>

<%--    <asp:GridView ID="newTable" DataKeyNames="BookName" runat="server" AutoGenerateColumns="false" CssClass="styled-grid">
        <Columns>
            <asp:TemplateField HeaderText="Title">
                <ItemTemplate>
                    <asp:TextBox ID="txtTitle" ReadOnly="true" runat="server" Text='<%# Eval("BookName") %>'></asp:TextBox>
                </ItemTemplate>
            </asp:TemplateField>

                 <asp:TemplateField HeaderText="Number Of Times Loaned">
                <ItemTemplate>
                    <asp:TextBox ID="txtGenre" ReadOnly="true" runat="server" Text='<%# Eval("NumberOfTimesLoaned") %>'></asp:TextBox>
                   
                </ItemTemplate>
           </asp:TemplateField>

              
        </Columns>
    </asp:GridView>--%>


    </div>                     
      
</asp:Content>
