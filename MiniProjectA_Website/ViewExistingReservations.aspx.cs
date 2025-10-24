using MiniProjectA_Website.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MiniProjectA_Website
{
    public partial class ViewExistingReservationd : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                getReservations();
        }

        protected void editReservation_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Edit")
            {
                int index = Convert.ToInt32(e.CommandArgument);

                int ReservationId = Convert.ToInt32(AllReservations.DataKeys[index].Value);

                Response.Redirect("ReservationDetails.aspx?ReservationId=" + ReservationId);
            }
        }

        private void getReservations()
        {
            string url = "http://localhost:5015/api/Reservation";

            using(HttpClient client = new HttpClient())
            {
                var response = client.GetAsync(url).Result;
                if(response.IsSuccessStatusCode)
                {
                    var json = response.Content.ReadAsStringAsync().Result;
                    var allReservations = JsonConvert.DeserializeObject<List<ReservationDto>>(json);

                    AllReservations.DataSource = allReservations;
                    AllReservations.DataBind();
                }
            }
        }
    }
}