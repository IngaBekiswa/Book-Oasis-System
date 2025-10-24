using Microsoft.Ajax.Utilities;
using MiniProjectA_Website.Models;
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
    public partial class ManageDetails : System.Web.UI.Page
    {
        int bookCopyId;
        string avaUrl;
        int number;
        protected async void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["BookId"] != null)
                {
                    int BookId = Convert.ToInt32(Request.QueryString["BookId"]);
                    bookCopyId = Convert.ToInt32(Request.QueryString["BookId"]);
                    ViewState["theBookId"] = Convert.ToInt32(Request.QueryString["BookId"]);

                    using (HttpClient client = new HttpClient())
                    {
                        string url = $"http://localhost:5015/api/Book/{BookId}";
                        avaUrl = $"http://localhost:5015/api/BookCopy/{BookId}"; //Getting available copies
                        var response = await client.GetAsync(url);
                        var avaResponse = await client.GetAsync(avaUrl);
                        if (response.IsSuccessStatusCode)
                        {
                            var json = response.Content.ReadAsStringAsync().Result;
                            var theBook = JsonConvert.DeserializeObject<BookDto>(json);
                            DateTime theDate = (DateTime)theBook.PublicationDate;
                            string datePart = theDate.ToString("yyyy-MM-dd");
                            title.Value = theBook.Title;
                   //         Application["BookReserved"] = theBook.Title;
                            genres.Text = theBook.Genre;
                          //  genre.Value = theBook.Genre;
                            isbn.Value = theBook.ISBN;
                            author.Value = theBook.Author;
                            PublicationDate.Value = datePart;
                            edition.Value = theBook.Edition;
                            publisher.Value = theBook.Publisher;
                            description.Value = theBook.Description;


                            if (avaResponse.IsSuccessStatusCode) //available copies
                            {
                                var njson = avaResponse.Content.ReadAsStringAsync().Result;
                                var theBookCopy = JsonConvert.DeserializeObject<List<BookCopyDto>>(njson);
                                bookCopyId = theBookCopy.First().BookCopyId;

                              //  ViewState["theBookId"] = bookCopyId;
                                number = theBookCopy.Count;
                                if (theBookCopy != null)
                                {
                                    availability.Value = "Available:" + number + " copies";
                                }

                            }


                        }
                        else
                        {
                            lblMessage.Text = "Failed getting book details";
                        }
                    }

                }
                else
                {
                    lblMessage.Text = "Query string null";
                }
            }
        }

        protected async void btnUpdate_Click(object sender, EventArgs e)
        {
            //Update the book here...
            int bookId = Convert.ToInt32(ViewState["theBookId"]);
            string url = $"http://localhost:5015/api/Book/{bookId}";

            var newBook = new
            {
                BookId = bookId,
                title = title.Value,
                genre = genres.Text,
             //   genre = genre.Value,
                isbn = isbn.Value,
                author = author.Value,
                PublicationDate = PublicationDate.Value,
                edition = edition.Value,
                publisher = publisher.Value,
                description = description.Value,
            };
            using(HttpClient client = new HttpClient())
            {
                string json = JsonConvert.SerializeObject(newBook);
                HttpContent content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage responseMessage = await client.PutAsync(url, content);

                if(responseMessage.IsSuccessStatusCode)
                {
                    lblMessage.Text = "The book has been updated successfully";
                }
                else
                {
                    string error = await responseMessage.Content.ReadAsStringAsync();
                    lblMessage.Text = $"Error: {responseMessage.StatusCode} - {error}";
                }
            }
           // Response.Redirect("ManageBooks.aspx");
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("ManageBooks.aspx");
        }

        protected async void btnDelete_Click(object sender, EventArgs e)
        {
            //Delete book here...
            int bookId = Convert.ToInt32(ViewState["theBookId"]); ;

            string url = $"http://localhost:5015/api/Book/{bookId}";
            using(HttpClient client = new HttpClient())
            {
                HttpResponseMessage responseMessage = await client.DeleteAsync(url);

                if(responseMessage.IsSuccessStatusCode)
                {
                    lblMessage.Text = "The book has been deleted successfully";
                }
                else
                {
                    string error = await responseMessage.Content.ReadAsStringAsync();
                    lblMessage.Text = $"Error: {responseMessage.StatusCode} - {error}";
                }
            }
         }
    }
}