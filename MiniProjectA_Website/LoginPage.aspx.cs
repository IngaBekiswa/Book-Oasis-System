using Microsoft.Ajax.Utilities;
using MiniProjectA_Website.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MiniProjectA_Website
{
    public partial class LoginPage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected async void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text;
            string password = txtPassword.Text;

            var LoginDetails = new
            {
                email = email,
                password = password
            };

            string url = "http://localhost:5015/api/Member/login";
            string LibrarianUrl = "http://localhost:5015/api/Librarian/login";

            using (HttpClient client = new HttpClient())
            {

                var content = new StringContent(JsonConvert.SerializeObject(LoginDetails), Encoding.UTF8, "application/json");
                HttpResponseMessage response = await client.PostAsync(url, content);
                if (response.IsSuccessStatusCode)
                {
                    var memResponse = await response.Content.ReadAsStringAsync();
                    string newUrl = $"http://localhost:5015/api/Member/email?memberEmail={Uri.EscapeDataString(email)}";
                    HttpResponseMessage theResponse = await client.GetAsync(newUrl);
                    if (theResponse.IsSuccessStatusCode)
                    {
                        string Json = await theResponse.Content.ReadAsStringAsync();
                        var member = JsonConvert.DeserializeObject<MemberReadDto>(Json);

                        Application["MemberId"] = member.MemberId;
                        Application["MemberName"] = member.Name;
                        Application["MemberAddress"] = member.Address;
                        Application["number"] = member.PhoneNumber;
                        Application["Email"] = email;
                        Application["Password"] = member.Password;
                        Application["membership"] = member.MemberShipId;
                        Application["LibrarianRole"] = "";
                        Response.Redirect("HomeLogged.aspx");
                    }                 
      
                }

                else  //Librarian check
                {

                    var newcontent = new StringContent(JsonConvert.SerializeObject(LoginDetails), Encoding.UTF8, "application/json");
                    HttpResponseMessage librarianResponse = await client.PostAsync(LibrarianUrl, newcontent);

                    if (librarianResponse.IsSuccessStatusCode) //works
                    {

                        var libResponse = await librarianResponse.Content.ReadAsStringAsync();
                        string newUrl = $"http://localhost:5015/api/Librarian/email?librarianEmail={Uri.EscapeDataString(email)}";
                        HttpResponseMessage theResponse = await client.GetAsync(newUrl);

                        if(theResponse.IsSuccessStatusCode)
                        {
                            string Json = await theResponse.Content.ReadAsStringAsync();
                            var librarian = JsonConvert.DeserializeObject<LibrarianDto>(Json);

                            Application["LibrarianId"] = librarian.LibrarianId;
                            Application["LibrarianName"] = librarian.Name;
                            Application["LibrarianEmail"] = email;
                            Application["LibrarianPassword"] = password;
                            Application["LibrarianRole"] = librarian.Role;


                            Response.Redirect("HomeAdmin.aspx");
                        }

                     }  //end
                    else
                    {
                        string errorDetails = await librarianResponse.Content.ReadAsStringAsync();
                        lblMessage.Text = $"Login failed. Status: {librarianResponse.StatusCode}, Details: {errorDetails}"; 
                        lblMessage.Text = $"Login failed. Status: {librarianResponse.StatusCode}, Details: {errorDetails}";
                       // lblMessage.Text = "Invalid Email or Password";
                       // lblMessage.ForeColor = System.Drawing.Color.Red;
                    }
                
                }

                /******************************************else librarian end*/
            } //End of using...
         }  
      }
   }
