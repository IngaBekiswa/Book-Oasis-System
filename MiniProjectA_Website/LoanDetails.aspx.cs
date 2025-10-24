using MiniProjectA_Website.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Routing;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MiniProjectA_Website
{
    public partial class LoanDetails : System.Web.UI.Page
    {
        int resId;
        int memId;
        protected async void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                 if (Request.QueryString["LoanId"] != null)
                {
                    int LoanId = Convert.ToInt32(Request.QueryString["LoanId"]);
                    Application["LoanId"] = LoanId;
                    using (HttpClient client = new HttpClient())
                    {
                        string url = $"http://localhost:5015/api/Loan/{LoanId}";
                        var response = await client.GetAsync(url);

                        if (response.IsSuccessStatusCode)
                        {
                            var Json = response.Content.ReadAsStringAsync().Result;
                            var myLoan = JsonConvert.DeserializeObject<LoanDto>(Json);
                            DateTime CheckOut = (DateTime)myLoan.CheckOutDate;
                            DateTime DueDate = (DateTime)myLoan.DueDate;
                       //     DateTime checkInDate;
                         /*   if (myLoan.CheckInDate != null)
                            {
                                 checkInDate = (DateTime)myLoan.CheckInDate;
                            }*/
                           // DateTime checkInDate = (DateTime)myLoan.CheckInDate;
                            string cDate = CheckOut.ToString("yyyy-MM-dd");
                            string dDate = DueDate.ToString("yyyy-MM-dd");
                            title.Value = myLoan.BookName;
                            checkDate.Value = cDate;
                            dueDate.Value = dDate;
                            MemberName.Value = myLoan.MemberName;
                         //   CheckInDate.Value = checkInDate.ToString("yyyy-MM-dd");
                            ///   checkDate.Value = cDate;
                            //  dueDate.Value = dDate;
                            //  status.Value = myReservation.Status;
                        //    MemberName.Value = myLoan.MemberName;
                        resId  = myLoan.ReservationId;
                            memId = myLoan.MemberId;
                        //    Application["ReservedCopy"] = myReservation.BookCopyId;
                           ViewState["MemberId"] = myLoan.MemberId;
                            
                            ViewState["ReservationId"] = myLoan.ReservationId;
                            //    ViewState["BookName"] = myReservation.BookName;
                            int a = 0;
                            
                        }
                        else
                        {
                            lblMessage.Text = "Failed to get the Loan details";
                        }
                    }
                }
                else
                    lblMessage.Text = "It's chaii for the Loan";
            }
        }

        protected async void btnUpdate_Click(object sender, EventArgs e)
        {
            //This is gonna have the checkin update...
            string TheLoanId = Application["LoanId"].ToString();
            int theresId = Convert.ToInt32(ViewState["ReservationId"]);
            int thememId = Convert.ToInt32(ViewState["MemberId"]);
            string url = $"http://localhost:5015/api/Loan/{TheLoanId}";
            DateTime checkInDate = DateTime.Now;
            var newLoan = new
            {
                LoanId = TheLoanId,
                ReservationId = ViewState["ReservationId"], //Reservation linked to loan
                memberId = thememId,
                CheckOutDate = checkDate.Value,
                DueDate = dueDate.Value,
                CheckInDate = checkInDate,
                BookName = title.Value,
               MemberName = MemberName.Value
            };

            using(HttpClient client = new HttpClient())
            {
                string Json = JsonConvert.SerializeObject(newLoan);
                HttpContent content = new StringContent(Json, Encoding.UTF8, "application/json");

                HttpResponseMessage message = await client.PutAsync(url, content);

                if(message.IsSuccessStatusCode)
                {
                    lblMessage.Text = "The Loan has been updated successfully";
                }
                else
                {
                    lblMessage.Text = "Error: " + message.StatusCode;
                }
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("HomeAdmin");
        }
    }
}