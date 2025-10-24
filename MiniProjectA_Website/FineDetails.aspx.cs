using Microsoft.Ajax.Utilities;
using MiniProjectA_Website.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Routing;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;

namespace MiniProjectA_Website
{
    public partial class FineDetails : System.Web.UI.Page
    {
        protected async void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["LoanId"] != null)
                {
                    int LoanId = Convert.ToInt32(Request.QueryString["LoanId"]);
                    ViewState["LoanId"] = LoanId;
                    using (HttpClient client = new HttpClient())
                    {
                        string url = $"http://localhost:5015/api/Fine/loan/{LoanId}";
                    //    string url = $"http://localhost:5015/api/Fine/member/{memberId}";
                        var response = await client.GetAsync(url);

                        if (response.IsSuccessStatusCode)
                        {
                            var Json = response.Content.ReadAsStringAsync().Result;
                            var myFine = JsonConvert.DeserializeObject<FineDto>(Json);
                            int fineId = myFine.FineId;
                            int memberId = myFine.MemberId;
                            ViewState["MemberId"] = memberId;
                            ViewState["FineId"] = fineId;
                            title.Value = myFine.BookName;
                            MemberName.Value = myFine.MemberName;
                           
                            Status.Value = myFine.Status;
                            MemberName.Value = myFine.MemberName;
                            ViewState["Amount"] = myFine.Amount;
                            ViewState["BookName"] = myFine.BookName;
                            amount.Value = myFine.Amount.ToString();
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
            int fineId = (int)ViewState["LoanId"];
            int loanId = (int)ViewState["FineId"];
            int memberId = (int)ViewState["MemberId"];
            Decimal price = (decimal)ViewState["Amount"];
            string bookName = (string)ViewState["BookName"];
            

             string url = $"http://localhost:5015/api/Fine/{fineId}";

            var newFine = new FineDto
            {
                FineId = fineId,
                LoanId = loanId,
                MemberId = memberId,
                Amount = price,
                Status = "Paid",
               MemberName = MemberName.Value,
                BookName = bookName
            };


            using (HttpClient client = new HttpClient())
            {
             


                string Json = JsonConvert.SerializeObject(newFine);
                HttpContent content = new StringContent(Json, Encoding.UTF8, "application/json");

                HttpResponseMessage responseMessage = await client.PutAsync(url, content);

                if (responseMessage.IsSuccessStatusCode)
                {
                    lblMessage.Text = "The fine has been paid successfully";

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