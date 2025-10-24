using Microsoft.Ajax.Utilities;
using MiniProjectA_Website.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MiniProjectA_Website
{
    public partial class ReservationDetails : System.Web.UI.Page
    {
        int reservationId;
        int memberId;
        int bookCopyId;
        protected async void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                if (Request.QueryString["ReservationId"] != null)
                {
                    int ReservationId = Convert.ToInt32(Request.QueryString["ReservationId"]);
                    Application["ReservationId"] = ReservationId;
                    using(HttpClient client = new HttpClient())
                    {
                        string url = $"http://localhost:5015/api/Reservation/{ReservationId}";
                        var response = await client.GetAsync(url);

                        if(response.IsSuccessStatusCode)
                        {
                            var Json = response.Content.ReadAsStringAsync().Result;
                            var myReservation = JsonConvert.DeserializeObject<ReservationDto>(Json);
                            DateTime reservationDate = (DateTime)myReservation.ReservationDate;
                            DateTime expiryDate = (DateTime)myReservation.ExpiryDate;
                            string resDate = reservationDate.ToString("yyyy-MM-dd"); 
                            string expDate = expiryDate.ToString("yyyy-MM-dd");
                            title.Value = myReservation.BookName;
                            rDate.Value = resDate;
                            eDate.Value = expDate;
                            statuss.Text = myReservation.Status;
                            memberName.Value = myReservation.MemberName;
                            Application["ReservedCopy"] = myReservation.BookCopyId;
                            /*Application["MemberId"]*/
                            ViewState["MemId"] = myReservation.MemberId;
                        //    ViewState["BookName"] = myReservation.BookName;
                            int a = 0;
                            int b;
                            int c;
                        }
                        else
                        {
                            lblMessage.Text = "Failed to get the reservation details";
                        }
                    }
                }
                else
                     lblMessage.Text = "It's chaii";
            }
        }

        protected async void btnUpdate_Click(object sender, EventArgs e)
        {
          int reservationId = Convert.ToInt32(Application["ReservationId"]);
            int thememberId = Convert.ToInt32(ViewState["MemId"]);
          string url = $"http://localhost:5015/api/Reservation/{reservationId}";

            string newStatus = statuss.Text;
            var newReservation = new
            {
                ReservationId = reservationId,
                bookCopyId = Convert.ToInt32(Application["ReservedCopy"]),
                memberId = thememberId,
                BookName = title.Value,
                ReservationDate = rDate.Value,
                ExpiryDate = eDate.Value,
                Status = statuss.Text,
                MemberName = memberName.Value
            };
            ViewState["BookName"] = newReservation.BookName;
            ViewState["MemberName"] = newReservation.MemberName;
         
             ViewState["ResId"] = newReservation.ReservationId;
            using (HttpClient client = new HttpClient())
            {
                string Json = JsonConvert.SerializeObject(newReservation);
                HttpContent content = new StringContent(Json, Encoding.UTF8, "application/json");

                HttpResponseMessage responseMessage = await client.PutAsync(url, content);
                if(responseMessage.IsSuccessStatusCode)
                {
                    if (statuss.Text.Equals("Active"))
                        return;
                    lblMessage.Text = "The reservation has been updated successfully";

                    //New reservation status is either Expired or Collected (maybe cancelled

                    //Create the Loan here...CHECK
                    string LoanUrl = "http://localhost:5015/api/Loan";
                    DateTime today = DateTime.Now;
                    DateTime fakeDate = new DateTime(2025, 10, 01);
                    DateTime fakeDue = new DateTime(2025, 10, 10);
                    DateTime due = DateTime.Now.AddDays(14);
                    DateTime checkin = DateTime.Now.AddDays(14);
                    if (due.DayOfWeek == DayOfWeek.Saturday)
                    {
                        due = due.AddDays(2);
                    }

                    var newLoan = new
                    {
                        ReservationId = reservationId, //Reservation linked to loan
                        BookName = ViewState["BookName"],
                        MemberName = ViewState["MemberName"],
                        MemberId = thememberId,
                        CheckOutDate = today,
                        DueDate = due

                    };


                    if (statuss.Text.Equals("Collected"))
                    {
                        using (HttpClient newclient = new HttpClient())
                        {
                            string newJson = JsonConvert.SerializeObject(newLoan);
                            var newContent = new StringContent(newJson, Encoding.UTF8, "application/json");
                            HttpResponseMessage Rmessage = await newclient.PostAsync(LoanUrl, newContent);
                            if (Rmessage.IsSuccessStatusCode)
                            {
                                Response.Redirect("ViewExistingLoans.aspx");

                            }
                            else
                            {
                                lblMessage.Text = "Error: Ziyakhala " + Rmessage.StatusCode;
                            }
                        }
                    }
                    else if(statuss.Text.Equals("Expired"))
                    {
                        //Delete the reservation if it expires...
                        int resId = Convert.ToInt32(Application["ReservationId"]); ;

                        string Exurl = $"http://localhost:5015/api/Reservation/{resId}";
                        using (HttpClient clients = new HttpClient())
                        {
                            HttpResponseMessage responseMessages = await clients.DeleteAsync(Exurl);

                            if (responseMessages.IsSuccessStatusCode)
                            {
                                lblMessage.Text = "The Reservation has been deleted successfully";
                            }
                            else
                            {
                                string error = await responseMessages.Content.ReadAsStringAsync();
                                lblMessage.Text = $"Error: {responseMessages.StatusCode} - {error}";
                            }
                        }

                        Response.Redirect("ViewExistingReservations.aspx");
                    }

                    //   Create the Loan here...CHECK
                    //   string LoanUrl = "http://localhost:5015/api/Loan";
                    //DateTime today = DateTime.Now;
                    //DateTime due = DateTime.Now.AddDays(14);
                    //DateTime checkin = DateTime.Now.AddDays(14);
                    //if (due.DayOfWeek == DayOfWeek.Saturday)
                    //{
                    //    due = due.AddDays(2);
                    //}
                  
                    //var newLoan = new
                    //{
                    //    ReservationId = reservationId, //Reservation linked to loan
                    //    BookName = ViewState["BookName"],
                    //    MemberName = ViewState["MemberName"],
                    //    MemberId = thememberId,
                    //    CheckOutDate = today,
                    //    DueDate = due

                    //};

                    //using (HttpClient newclient = new HttpClient())
                    //{
                    //    string newJson = JsonConvert.SerializeObject(newLoan);
                    //    var newContent = new StringContent(newJson, Encoding.UTF8, "application/json");
                    //    HttpResponseMessage Rmessage = await newclient.PostAsync(LoanUrl, newContent);
                    //    if (Rmessage.IsSuccessStatusCode)
                    //    {
                    //        Response.Redirect("ViewExistingLoans.aspx");

                    //    }
                    //    else
                    //    {
                    //        lblMessage.Text = "Error: Ziyakhala " + Rmessage.StatusCode;
                    //    }
                    //}
                }

                else
                {
                    string err = await responseMessage.Content.ReadAsStringAsync();
                    lblMessage.Text = $"Error: {responseMessage.StatusCode} - {err}";
                }
            }

        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("HomeAdmin");
        }
    }
}