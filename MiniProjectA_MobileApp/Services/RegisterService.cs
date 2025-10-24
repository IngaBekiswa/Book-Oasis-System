using MiniProjectA_MobileApp.Models;
using MiniProjectA_MobileApp.Views;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniProjectA_MobileApp.Services
{
     class RegisterService
    {
        public async Task RegisterAsync(MemberDto member)
        {
        
          using(HttpClient client = new HttpClient())
            {
          
                string url = "http://10.0.2.2:5015/api/Member";
                var content = new StringContent(JsonConvert.SerializeObject(member), Encoding.UTF8, "application/json");

                HttpResponseMessage response = await client.PostAsync(url, content);
                if(response.IsSuccessStatusCode)
                {
                    await Shell.Current.DisplayAlert("Success", "Registration Successful", "Ok");
                    await Shell.Current.GoToAsync("///LoginPage");
                }
                else
                {
                    await Shell.Current.DisplayAlert("Registration Failed", "Invalid Details.", "OK");
                    return;
                }
            }

        }
    }
}
