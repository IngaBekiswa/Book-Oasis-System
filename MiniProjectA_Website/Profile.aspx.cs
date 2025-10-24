using Microsoft.Ajax.Utilities;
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
    public partial class Profile : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            
            if (!IsPostBack)
            {
               // Application.Clear();
                if (Application["MemberName"] != null)
                    name.Value = Application["MemberName"].ToString();
                if (Application["MemberAddress"] != null)
                    address.Value = Application["MemberAddress"].ToString();
                if (Application["number"] != null)
                    phone.Value = Application["number"].ToString();
                if (Application["Email"] != null)
                    email.Value = Application["Email"].ToString();
                if (Application["Password"] != null)
                    password.Value = Application["Password"].ToString();
                //if (Application["memId"] != null)
                //    memId.Value = Application["memId"].ToString();
            }


        }

        protected async void btnUpdateMember_Click(object sender, EventArgs e)
        {
            int memberId = Convert.ToInt32(Application["MemberId"]);

            string membershipId = Application["membership"].ToString();
            string url = $"http://localhost:5015/api/Member/{memberId}";

            string newName = name.Value;

            var newMember = new
            {
                MemberId = memberId,
                name = name.Value,
                address = address.Value,
                phoneNumber = phone.Value,
                email = email.Value,
                password = password.Value,
                membershipId = membershipId
            };


            using(HttpClient client = new HttpClient())
            {
                string Json = JsonConvert.SerializeObject(newMember);
                HttpContent content = new StringContent(Json, Encoding.UTF8, "application/json");

                HttpResponseMessage responseMessage = await client.PutAsync(url, content);

                if(responseMessage.IsSuccessStatusCode)
                {
                    lblMessage.Text = "The member has been updated successfully";

                    Application["MemberName"] = newMember.name;
                    Application["MemberAddress"] = newMember.address;
                    Application["number"] = newMember.phoneNumber;
                    Application["Email"] = newMember.email;
                    Application["Password"] = newMember.password;
                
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
            Response.Redirect("HomeLogged");
        }
    }
}