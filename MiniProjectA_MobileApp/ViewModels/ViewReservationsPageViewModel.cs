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
using static System.Reflection.Metadata.BlobBuilder;

namespace MiniProjectA_MobileApp.ViewModels
{
    public partial class ViewReservationsPageViewModel : ObservableObject
    {
        public ObservableCollection<ReservationDto> Reservations { get; set; } = new();

        public ViewReservationsPageViewModel()
        {
            Reservations = new ObservableCollection<ReservationDto>();
        }


        public async Task getReservations()
        {
            int memberId = MemberState.MemberId;
            // string url = "http://10.0.2.2:5015/api/Book";
            string url = $"http://10.0.2.2:5015/api/Reservation/member/{memberId}";
            using (HttpClient client = new HttpClient())
            {
                //    var thebooks = client.GetAsync(url).Result;
                var thereservations = await client.GetFromJsonAsync<List<ReservationDto>>(url);
                if (thereservations != null)
                {
                    Reservations.Clear();
                    foreach (var reservation in thereservations)
                    {
                        Reservations.Add(new ReservationDto
                        {
                            BookName = reservation. BookName,
                            ReservationDate = reservation.ReservationDate,
                            ExpiryDate = reservation.ExpiryDate,
                            Status = reservation.Status
                        });

                    }

                }




            }
        }
    }
}
