using MiniProjectA_Website.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MiniProjectA_Website
{
    public partial class MostPopular : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            LoadChart();
        }

        private  void LoadChart()
        {
            string url = "http://localhost:5015/api/Report/Popular";

            using (HttpClient client = new HttpClient())
            {
                var response = client.GetAsync(url).Result;
                if (response.IsSuccessStatusCode)
                {
                    var json = response.Content.ReadAsStringAsync().Result;
                    var s = new JavaScriptSerializer();
                    var books = JsonConvert.DeserializeObject<List<MostPopularDto>>(json);

                    var labels = new List<string>();
                    var info = new List<int>();

                    foreach (var book in books)
                    {
                        labels.Add(book.Genre);
                        info.Add(book.LoantCounter);
                    }

                    BookLabels.Text = s.Serialize(labels);
                    BookInfo.Text = s.Serialize(info);





                }
            }
        }

        //private void getMostPopular()
        //{
        //    string url = "http://localhost:5015/api/Report/Popular";

        //    using (HttpClient client = new HttpClient())
        //    {
        //        var response = client.GetAsync(url).Result;
        //        if (response.IsSuccessStatusCode)
        //        {
        //            var json = response.Content.ReadAsStringAsync().Result;
        //            var books = JsonConvert.DeserializeObject<List<MostPopularDto>>(json);
        //            newTable.DataSource = books;
        //            newTable.DataBind();

        //        }
        //    }
        //}
    }
}