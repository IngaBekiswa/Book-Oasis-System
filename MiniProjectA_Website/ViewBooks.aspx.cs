using MiniProjectA_Website.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.EnterpriseServices;
using System.Linq;
using System.Net.Http;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MiniProjectA_Website
{
    public partial class ViewBooks : System.Web.UI.Page
    {
        private static List<BookDto> allbooks = new List<BookDto>();

        protected void Page_Load(object sender,EventArgs e)
        {
            if (!IsPostBack)
            {
                getBooks();
               
            }


           
        }

        protected void newTable_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "ViewMore")
            {
                int index = Convert.ToInt32(e.CommandArgument);

                int BookId = Convert.ToInt32(newTable.DataKeys[index].Value);

                Response.Redirect("BookDetails.aspx?BookId=" + BookId);
            }
        }


        private void getBooks()
        {
            string url = "http://localhost:5015/api/Book";

            using (HttpClient client = new HttpClient())
            {
                var response = client.GetAsync(url).Result;
                if (response.IsSuccessStatusCode)
                {
                    var json = response.Content.ReadAsStringAsync().Result;
                    var books = JsonConvert.DeserializeObject<List<BookDto>>(json);
                    allbooks = JsonConvert.DeserializeObject<List<BookDto>>(json);  //added
                    newTable.DataSource = books;
                    newTable.DataBind();

                }
            }
        }



        protected void btnSearch_Click1(object sender, EventArgs e)
        {
         
            string keyword = txtSearch.Text.Trim().ToLower();
          
            if (string.IsNullOrWhiteSpace(keyword))
            {
                newTable.DataSource = allbooks;
            }
            else
            {
                var filtered = allbooks.Where(c =>
                (!string.IsNullOrEmpty(c.Title) && c.Title.ToLower().Contains(keyword)) ||
                (!string.IsNullOrEmpty(c.Genre) && c.Genre.ToLower().Contains(keyword)) ||
                !string.IsNullOrEmpty(c.ISBN) && c.ISBN.ToLower().Contains(keyword) ||
                !string.IsNullOrEmpty(c.Author) && c.Author.ToLower().Contains(keyword)
                ).ToList();

                newTable.DataSource = filtered;
            }

            newTable.DataBind();
        }
    }
}