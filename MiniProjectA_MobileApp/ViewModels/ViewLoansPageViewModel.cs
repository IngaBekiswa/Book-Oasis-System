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
    public partial class ViewLoansPageViewModel : ObservableObject
    {
        public ObservableCollection<LoanDto> Loans { get; set; } = new();

        public ViewLoansPageViewModel()
        {
            Loans = new ObservableCollection<LoanDto>();
        }


        public async Task getLoans()
        {
            int memberId = MemberState.MemberId;
            // string url = "http://10.0.2.2:5015/api/Book";
            string url = $"http://10.0.2.2:5015/api/Loan/member/{memberId}";
            using (HttpClient client = new HttpClient())
            {
                //    var thebooks = client.GetAsync(url).Result;
           //     string dateOnly = now
                var theloans = await client.GetFromJsonAsync<List<LoanDto>>(url);
                if (theloans != null)
                {
                    Loans.Clear();
                    foreach (var loan in theloans)
                    {
                        DateTime CheckOut = (DateTime)loan.CheckOutDate;
                        DateTime cDate = CheckOut.Date;
                        Loans.Add(new LoanDto
                        {
                            BookName = loan.BookName,
                            CheckOutDate = loan.CheckOutDate ,
                            DueDate = loan.DueDate,
                            CheckInDate = loan.CheckOutDate
                        });

                    }

                }




            }
        }
    }
}
