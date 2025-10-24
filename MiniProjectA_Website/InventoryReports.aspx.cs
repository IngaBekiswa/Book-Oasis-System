using MiniProjectA_Website.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MiniProjectA_Website
{
    public partial class InventoryReports : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            getInventory();
        }

        private void getInventory()
        {
            string url = "http://localhost:5015/api/Report/Inventory";

            using (HttpClient client = new HttpClient())
            {
                var response = client.GetAsync(url).Result;
                if (response.IsSuccessStatusCode)
                {
                    var json = response.Content.ReadAsStringAsync().Result;
                    var inventory = JsonConvert.DeserializeObject<List<InventoryDto>>(json);
                    newTable.DataSource = inventory;
                    newTable.DataBind();

                }
            }
        }
    }
}