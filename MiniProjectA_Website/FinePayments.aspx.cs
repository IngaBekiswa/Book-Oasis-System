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
    public partial class FinePayments : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                getFines();
        }

        private void getFines()
        {
            int memberId = Convert.ToInt32(Application["MemberId"]);
            //string url = "http://localhost:5015/api/Reservation/member";
            string url = $"http://localhost:5015/api/Fine/member/{memberId}";
            using (HttpClient client = new HttpClient())
            {
                var response = client.GetAsync(url).Result;
                if (response.IsSuccessStatusCode)
                {
                    var json = response.Content.ReadAsStringAsync().Result;
                    var reservation = JsonConvert.DeserializeObject<List<FineDto>>(json);




                    Fines.DataSource = reservation;
                    Fines.DataBind();

                }
            }
        }
    }
}