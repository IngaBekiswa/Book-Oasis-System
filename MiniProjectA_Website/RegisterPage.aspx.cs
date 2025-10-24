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
    public partial class RegisterPage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected async void btnRegister_Click(object sender, EventArgs e)
        {
            string name = txtName.Text;
            string address  = txtAddress.Text;
            string foneNumber = txtPhone.Text;
            string email = txtEmail.Text;
            string password = txtPassword.Text;

            var newMember = new
            {
                name = name,
                address = address,
                phoneNumber = foneNumber,
                email = email,
                password = password
            };


            string url = "http://localhost:5015/api/Member";

            using (HttpClient client = new HttpClient())
            {
                string json = JsonConvert.SerializeObject(newMember);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await client.PostAsync(url, content);

                if(response.IsSuccessStatusCode)
                {
                    Response.Redirect("LoginPage.aspx");
                }
                else
                {
                    lblMessage.Text = "Error: " + response.StatusCode;
                }
            }


               
        }

        /*  protected void btnRegister_Click(object sender, EventArgs e)
          {
              string email = txtEmail.Text.Trim();
              string name = txtName.Text.Trim();
              string surname = txtSurname.Text.Trim();
              string ageText = txtAge.Text.Trim();
              string password = txtPassword.Text;
              string confirmPassword = txtConfirmPassword.Text;
              bool agreed = chkTerms.Checked;

              // Simple validation
              if (!agreed)
              {
                  // Show a message (you can do this via Label or JavaScript)
                  Response.Write("<script>alert('You must agree to the Terms and Conditions');</script>");
                  return;
              }

              if (password != confirmPassword)
              {
                  Response.Write("<script>alert('Passwords do not match');</script>");
                  return;
              }

              if (!int.TryParse(ageText, out int age) || age < 18)
              {
                  Response.Write("<script>alert('Enter a valid age (18 or older)');</script>");
                  return;
              }

              // TODO: Save user data to database here
              // For now just simulate success:
              Response.Write("<script>alert('Account created successfully!');</script>");
          }*/
    }
}