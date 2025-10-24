using Microsoft.Ajax.Utilities;
using MiniProjectA_Website.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MiniProjectA_Website
{
    public partial class ViewReservations : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            getReservations();
        }

        //protected async void editReservation_RowCommand(object sender, GridViewCommandEventArgs e)
        //{
        //    if (e.CommandName == "Edit")
        //    {
        //        //Delete the reservation if it expires...
        //        int resId = Convert.ToInt32(Application["ReservationId"]); ;

        //        string Exurl = $"http://localhost:5015/api/Reservation/{resId}";
        //        using (HttpClient clients = new HttpClient())
        //        {
        //            HttpResponseMessage responseMessages = await clients.DeleteAsync(Exurl);

        //            if (responseMessages.IsSuccessStatusCode)
        //            {
        //                lblMessage.Text = "The Reservation has been deleted successfully";
        //            }
        //            else
        //            {
        //                string error = await responseMessages.Content.ReadAsStringAsync();
        //                lblMessage.Text = $"Error: {responseMessages.StatusCode} - {error}";
        //            }
        //        }
        //    }
        //}


        private void getReservations()
        {
            int memberId = Convert.ToInt32(Application["MemberId"]);
            //string url = "http://localhost:5015/api/Reservation/member";
            string url = $"http://localhost:5015/api/Reservation/member/{memberId}";
            using (HttpClient client = new HttpClient())
            {
                var response = client.GetAsync(url).Result;
                if (response.IsSuccessStatusCode)
                {
                    var json = response.Content.ReadAsStringAsync().Result;
                    var reservation = JsonConvert.DeserializeObject<List<ReservationDto>>(json);

                    


                    Reservations.DataSource = reservation;
                    Reservations.DataBind();

                }
            }
        }
    }
}