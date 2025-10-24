<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Services.aspx.cs" Inherits="MiniProjectA_Website.Services" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <section id="service">
  <div class="container">
    <h2>  Genres</h2>
    <div class="service_wrapper">
      <div class="row">

        <!-- View Fantasy -->
        <div class="col-lg-3">
          <div class="service_block">
            <div class="service_icon delay-03s animated wow zoomIn">
              <span><i class="fa-solid fa-hat-wizard"style="color: black" ></i> </span>
            </div>
            <h3 class="animated fadeInUp wow">Fantasy books</h3>
            <p class="animated fadeInDown wow">
              Browse profiles of all nominated soccer players, including stats, photos, and brief bios.
            </p>
          <%--  <a runat="server" href="ViewPlayers.aspx" class="read_more2" style="color: black;">Explore</a>--%>
          </div>
        </div>

        <!-- View Horror -->
        <div class="col-lg-3 borderLeft">
          <div class="service_block">
            <div class="service_icon icon2 delay-03s animated wow zoomIn">
              <span><i class="fa-solid fa-skull-crossbones" style="color: black"></i></span>
            </div>
            <h3 class="animated fadeInUp wow">Horror books</h3>
            <p class="animated fadeInDown wow">
              Cast your vote for your favorite player. Each user is allowed only one vote.
            </p>
            <%--<a runat="server" href="Vote.aspx" class="read_more2" style="color: black;">Vote Now</a>--%>
          </div>
        </div>

        <!-- View History -->
        <div class="col-lg-3 borderLeft">
          <div class="service_block">
            <div class="service_icon icon3 delay-03s animated wow zoomIn">
              <span> <i class="fa-solid fa-book-open" style="color: black" ></i>   </span>
            </div>
            <h3 class="animated fadeInUp wow">History books</h3>
            <p class="animated fadeInDown wow">
              Analyze voting trends with visual charts and statistics updated in real-time.
            </p>
            <%--<a runat="server" href="~/Stats.aspx" class="read_more2" style="color: black;">View Stats</a>--%>
          </div>
        </div>

        <!-- View Travelling -->
        <div class="col-lg-3 borderLeft">
          <div class="service_block">
            <div class="service_icon icon4 delay-03s animated wow zoomIn">
              <span><i class="fa-solid fa-plane" style="color: black" ></i></span>
            </div>
            <h3 class="animated fadeInUp wow">Travelling books</h3>
            <p class="animated fadeInDown wow">
              Stay updated with the current status of the voting period and remaining time.
            </p>

<%--            <a runat="server" href="TrackVoting.aspx" class="read_more2" style="color: black;">Track Now</a>--%>

          </div>
        </div>

      </div>
    </div>
  </div>
</section>


</asp:Content>
