using CommunityToolkit.Mvvm.ComponentModel;
using MiniProjectA_MobileApp.AppState;
using MiniProjectA_MobileApp.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace MiniProjectA_MobileApp.ViewModels
{
    public partial class ViewFinesPageViewModel : ObservableObject
    {
        public ObservableCollection<FineDto> Fines { get; set; } = new();

        public ViewFinesPageViewModel()
        {
            Fines = new ObservableCollection<FineDto>();
        }

        public async Task getFines()
        {
            int memberId = MemberState.MemberId;
            // string url = "http://10.0.2.2:5015/api/Book";
            string url = $"http://10.0.2.2:5015/api/Fine/member/{memberId}";
            using (HttpClient client = new HttpClient())
            {
                //    var thebooks = client.GetAsync(url).Result;
                //     string dateOnly = now
                var thefines = await client.GetFromJsonAsync<List<FineDto>>(url);
                if (thefines != null)
                {
                    Fines.Clear();
                    foreach (var fine in thefines)
                    {
                        Fines.Add(new FineDto
                        {
                            BookName = fine.BookName,
                            Status = fine.Status,
                            Amount = fine.Amount
                          //  CheckInDate = fine.CheckOutDate
                        });

                    }

                }




            }
        }
    }
}
