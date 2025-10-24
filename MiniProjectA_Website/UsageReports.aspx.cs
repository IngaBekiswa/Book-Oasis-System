using MiniProjectA_Website.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MiniProjectA_Website
{
    public partial class UsageReports : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
              LoadChart();
        }

        private void LoadChart()
        {
            string url = "http://localhost:5015/api/Report/MostLoaned";

            using (HttpClient client = new HttpClient())
            {
                var response = client.GetAsync(url).Result;
                if (response.IsSuccessStatusCode)
                {
                    var json = response.Content.ReadAsStringAsync().Result;
                    var serializer = new JavaScriptSerializer();
                    var books = JsonConvert.DeserializeObject<List<MostLoanedDto>>(json);

                    var labels = new List<string>();
                    var info = new List<int>();

                    foreach (var item in books)
                    {
                        labels.Add(item.BookName);
                        info.Add(item.NumberOfTimesLoaned);
                    }

                    BookLabels.Text = serializer.Serialize(labels);
                    BookInfo.Text = serializer.Serialize(info);



                  

                }
            }
        }

        //private void getMostLoaned()
        //{
        //    string url = "http://localhost:5015/api/Report/MostLoaned";

        //    using (HttpClient client = new HttpClient())
        //    {
        //        var response = client.GetAsync(url).Result;
        //        if (response.IsSuccessStatusCode)
        //        {
        //            var json = response.Content.ReadAsStringAsync().Result;
        //            var books = JsonConvert.DeserializeObject<List<MostLoanedDto>>(json);
        //            newTable.DataSource = books;
        //            newTable.DataBind();

        //        }
        //    }
        //}
    }
}