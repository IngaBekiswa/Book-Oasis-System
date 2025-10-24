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
    public partial class AddBook : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
           
        }

        protected async void btnAdd_Click(object sender, EventArgs e)
        {
            string url = "http://localhost:5015/api/Book";
            DateTime today = DateTime.Now;
            string pDate = today.ToString("yyyy-MM-dd");
            var newBook = new
            {
                title = title.Value,
                genre = genres.Text,
                isbn = isbn.Value,
                author = author.Value,
                PublicationDate = pDate,
                edition = edition.Value,
                publisher = publisher.Value,
                description = description.Value
            };

            using(HttpClient client = new HttpClient())
            {
                string json = JsonConvert.SerializeObject(newBook);
                HttpContent content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage responseMessage = await client.PostAsync(url, content);

                if(responseMessage.IsSuccessStatusCode)
                {
                    lblMessage.Text = "The book has been created successfully";
                }
                else
                {
                    lblMessage.Text = "Error!!!";
                }
            }
        }
    }
}