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
    public partial class OverDueLoans : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                getLoans();
               
            }
               

           
        }

        protected void editLoan_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Fine")
            {
                int index = Convert.ToInt32(e.CommandArgument);

                int LoanId = Convert.ToInt32(AllLoans.DataKeys[index].Value);

                Response.Redirect("FineDetails.aspx?LoanId=" + LoanId);
            }
        }
        private void getLoans()
        {
            string url = "http://localhost:5015/api/Loan/lateloans";

            using (HttpClient client = new HttpClient())
            {
                var response = client.GetAsync(url).Result;
                if (response.IsSuccessStatusCode)
                {
                    var json = response.Content.ReadAsStringAsync().Result;
                    var allReservations = JsonConvert.DeserializeObject<List<LoanDto>>(json);
                  
                   // DateTime checkIn;
                    
                    AllLoans.DataSource = allReservations;
                    AllLoans.DataBind();
                }
            }
        }
    }
}