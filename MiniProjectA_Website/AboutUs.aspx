<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AboutUs.aspx.cs" Inherits="MiniProjectA_Website.AboutUs" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
     <%-- Explore the book oasis, and read your favourites--%>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <section id="aboutUs">
    <div class="inner_wrapper">
        <div class="container">
            <h2>About Us</h2>
            <div class="inner_section">
                <div class="row">

                    <!-- Image Carousel with auto-slide -->
                    <div class="col-lg-4 col-md-4 col-sm-4 col-xs-12 pull-right">
                        <div id="goatCarousel" class="carousel slide" data-ride="carousel" data-interval="3000">
                            <div class="carousel-inner">
                                <div class="item active">
                                    <img src="img/fantasy.jpg" style="width:400px;" alt="Fantasy" />
                                </div>
                                <div class="item">
                                    <img src="img/horror.jpg"style="width:400px;" alt="Horror" />
                                </div>
                                <div class="item">
                                    <img src="img/travel.jpg" style="width:400px;" alt="Travel" />
                                </div>
                            </div>

                            <!-- Optional Controls -->
                           <%-- <a class="left carousel-control" href="#goatCarousel" data-slide="prev">
                                <span class="glyphicon glyphicon-chevron-left"></span>
                            </a>
                            <a class="right carousel-control" href="#goatCarousel" data-slide="next">
                                <span class="glyphicon glyphicon-chevron-right"></span>
                            </a>--%>
                        </div>
                    </div>

                    <!-- Text Content -->
                    <div class="col-lg-7 col-md-7 col-sm-7 col-xs-12 pull-left">
                        <div class="delay-01s animated fadeInDown wow">
                            <h3>Why <i>The Book OASIS?</i></h3><br />
                            <p>
                                We make borrowing your favourite books easy. It is that simple.
                            </p><br />
                            <P>From your fictional genres, such as, <b>Fantasy, Romance, Science Fiction, and horror</b></P>
                            <p>To your classical non-fiction, such as, <b>History, Biographies</b> and even <b>cooking books!</b></p>
                            <p>
                              we provide a platform to reserve books ahead of schedule, making life so much easier.
                            </p>
                        </div>
                        <div class="work_bottom">
                            <span>Want to know more?</span>
                            <a href="Services.aspx" class="contact_btn">Continue...</a>
                        </div>
                    </div>

                </div>
            </div>
        </div>
    </div>
</section>

</asp:Content>
