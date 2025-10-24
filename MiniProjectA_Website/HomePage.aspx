<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="HomePage.aspx.cs" Inherits="MiniProjectA_Website.HomePage" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">s

     <section id="hero_section" class="top_cont_outer">
     <div class="hero_wrapper">
         <div class="container">
             <div class="hero_section">
                 <div class="row">
                     <div class="col-lg-5 col-sm-7">
                         <div class="top_left_cont zoomIn wow animated">
                             <h2>Welcome to  <strong>The Book Oasis </strong></h2>
                             <p>This is a platform the aims to add value to all book readers by enabling them to borrow books much more efficiently</p>
                             <p>  <b>Explore the book oasis, and read your favourites </b> </p>
                            <%-- <a href="#service" class="read_more2">Read more</a>--%>
                             <asp:HyperLink ID="lnkReadMore" runat="server" NavigateUrl="~/AboutUs.aspx" 
                                 CssClass="read_more2">Read more
                             </asp:HyperLink>
                             <br />
                             <asp:HyperLink ID="HyperLink2" runat="server" NavigateUrl="LoginPage.aspx" 
                             CssClass="read_more2">Login/Register
                          </asp:HyperLink>
                         </div>
                     </div>
                     <div>
                         <img src="img/bookShelves1.jpg" width="500" height="400" class="bannerImg zoomIn wow animated" alt="It's not make sure..." />
                     </div>
                 </div>
             </div>
         </div>
     </div>
 </section>


</asp:Content>
