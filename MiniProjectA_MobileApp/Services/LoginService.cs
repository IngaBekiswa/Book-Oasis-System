
using MiniProjectA_MobileApp.AppState;
using MiniProjectA_MobileApp.Models;
using MiniProjectA_MobileApp.Views;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace MiniProjectA_MobileApp.Services
{
     class LoginService
    {

        public async Task LoginAsync(string email, string password)
        {
            var handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback = (msg, cert, chain, errors) => true;
 
            using (var client = new HttpClient(handler))
            {
                var loginDetails = new  
                {
                  Email = email, 
                  Password = password };

                string url = "http://10.0.2.2:5015/api/Member/login";
 
                int a = 0;
                var content = new StringContent(JsonConvert.SerializeObject(loginDetails), Encoding.UTF8, "application/json");

                 HttpResponseMessage response = await client.PostAsync(url, content);
                int b = 5;
                if (response.IsSuccessStatusCode)
                {
                     var memResponse = await response.Content.ReadAsStringAsync();
                    string newUrl = $"http://10.0.2.2:5015/api/Member/email?memberEmail={Uri.EscapeDataString(email)}";
                    HttpResponseMessage theResponse = await client.GetAsync(newUrl);
                    if (theResponse.IsSuccessStatusCode)
                    {
                        string Json = await theResponse.Content.ReadAsStringAsync();
                        var member = JsonConvert.DeserializeObject<MemberReadDto>(Json);

                        MemberState.MemberId = member.MemberId;
                        MemberState.Name = member.Name;
                        MemberState.Address = member.Address;
                        MemberState.PhoneNumber = member.PhoneNumber;
                        MemberState.Email = email;
                        MemberState.Password = password;
                        MemberState.MemberShipId = member.MemberShipId;
                      
                    }

                    await Shell.Current.GoToAsync(nameof(HomePage));

                }
                else
                {
                    await Shell.Current.DisplayAlert("Login Failed", "Invalid email or password.", "OK");
                    return;
                }
            }
        }

   

    }
}
