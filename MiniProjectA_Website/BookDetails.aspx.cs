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
    public partial class BookDetails : System.Web.UI.Page
    {
        int bookCopyId;
      //  int firstCopy;
       // int memberId;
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
                   
                    using(HttpClient client = new HttpClient())
                    {
                        string url = $"http://localhost:5015/api/Book/{BookId}";
                         avaUrl = $"http://localhost:5015/api/BookCopy/{BookId}"; //Getting available copies
                        var response = await client.GetAsync(url);
                        var avaResponse = await  client.GetAsync(avaUrl);
                        if(response.IsSuccessStatusCode)
                        {
                            var json = response.Content.ReadAsStringAsync().Result;
                            var theBook = JsonConvert.DeserializeObject<BookDto>(json);
                            DateTime theDate = (DateTime)theBook.PublicationDate;
                            string datePart = theDate.ToString("yyyy-MM-dd");
                            title.Value = theBook.Title;
                            Application["BookReserved"] = theBook.Title;
                            genre.Value = theBook.Genre;
                            isbn.Value = theBook.ISBN;
                            author.Value = theBook.Author;
                            PublicationDate.Value = datePart;
                            edition.Value = theBook.Edition;
                            publisher.Value = theBook.Publisher;
                            descripion.Value = theBook.Description;


                            if (avaResponse.IsSuccessStatusCode) //available copies
                            {
                                var njson = avaResponse.Content.ReadAsStringAsync().Result;
                                var theBookCopy = JsonConvert.DeserializeObject<List<BookCopyDto>>(njson);
                                bookCopyId = theBookCopy.First().BookCopyId;
                               
                                ViewState["copyId"] = bookCopyId;
                                number = theBookCopy.Count;
                                if (theBookCopy != null)
                                {
                                    availability.Value = "Available:" + number+ " copies";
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

        protected async void btnReserve_Click(object sender, EventArgs e)
        {
            /*   string avaUrl = $"http://localhost:5015/api/BookCopy/{bookCopyId}";
               using(HttpClient client1 = new HttpClient())
               {
                   var avaResponse = await client1.GetAsync(avaUrl);
                   if(avaResponse.IsSuccessStatusCode)
                   {
                       var njson = avaResponse.Content.ReadAsStringAsync().Result;
                       var theBookCopy = JsonConvert.DeserializeObject<List<BookCopyDto>>(njson);
                       firstCopy = theBookCopy.First().BookCopyId;
                   }
               }*/





            int ThememberId = Convert.ToInt32(Application["MemberId"]);
            DateTime theDate  = DateTime.Now.AddDays(3);
            if(theDate.DayOfWeek == DayOfWeek.Saturday)
            {
                theDate = theDate.AddDays(2);
            }
            else if(theDate.DayOfWeek == DayOfWeek.Sunday)
            {
                theDate = theDate.AddDays(1);
            }


                var reservation = new
                {
                    bookCopyId = ViewState["copyId"],
                    memberId = ThememberId,
                    reservationDate = theDate,
                    expiryDate =theDate.AddDays(2),
                    status = "Active",
                    MemberName = Application["MemberName"].ToString()
                };

            

            string url = "http://localhost:5015/api/Reservation";

            using (HttpClient client = new HttpClient())
            {
                string json = JsonConvert.SerializeObject(reservation);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await client.PostAsync(url, content);

                if(response.IsSuccessStatusCode)
                {
                    Response.Redirect("ViewReservations.aspx");
                }


            }



        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("HomeLogged");
        }
    }
}