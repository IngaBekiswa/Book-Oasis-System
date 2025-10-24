using MiniProjectA_MobileApp.AppState;
using MiniProjectA_MobileApp.Models;
using Newtonsoft.Json;
using System.Net;
using System.Net.Http.Json;
using System.Text;

namespace MiniProjectA_MobileApp.Views;

[QueryProperty(nameof(BookId), "BookId")]

public partial class BookDetailsPage : ContentPage
{
	static int ThebookCopyId;
    static int availableCopies;
    public BookDetailsPage()
	{
		InitializeComponent();
	}

	private int _bookId;
	public int BookId
	{
		get => _bookId;
		set
		{
			_bookId = value;
			LoadBookDetails(_bookId);
		}
	}

	private async void LoadBookDetails(int bookId)
	{
		string Otc = $"http://10.0.2.2:5015/api/Book/{BookId}";
        try
		{
			using var client = new HttpClient();
			var book = await client.GetFromJsonAsync<BookDto>(Otc);

		//	LoadingIndicator.IsVisible = false;

			if (book != null)
			{
                var avaUrl = $"http://10.0.2.2:5015/api/BookCopy/{BookId}"; //Getting available copies
                var avaResponse = await client.GetAsync(avaUrl);
                var njson = avaResponse.Content.ReadAsStringAsync().Result;
                var theBookCopy = JsonConvert.DeserializeObject<List<BookCopyDto>>(njson);
                int bookCopyId = theBookCopy.First().BookCopyId;

                ThebookCopyId = bookCopyId;
                availableCopies = theBookCopy.Count;
                if (theBookCopy != null)
                {
                    CopiesAvalable.Text = availableCopies.ToString() ;
                }
                BindingContext = book;
		
			}
			else
			{
			await	Shell.Current.DisplayAlert("Error", "Book not found", "Ok");
			}
		}
		catch (Exception ex)
		{
          await  Shell.Current.DisplayAlert("Error", "There's an error bafo: " + ex.Message, "Ok");
        }
	}

	private async void OnSetReservationClicked(object sender, EventArgs e)
	{
		int ThememberId = MemberState.MemberId;
		string memberName = MemberState.Name;
        DateTime theDate = DateTime.Now.AddDays(3);
        if (theDate.DayOfWeek == DayOfWeek.Saturday)
        {
            theDate = theDate.AddDays(2);
        }
        else if (theDate.DayOfWeek == DayOfWeek.Sunday)
        {
            theDate = theDate.AddDays(1);
        }
        var reservation = new ReservationDto
        {
            BookCopyId = ThebookCopyId,
            MemberId = ThememberId,
            ReservationDate = theDate,
            ExpiryDate = theDate.AddDays(2),
            Status = "Active",
            MemberName = memberName
        };

        string url = "http://10.0.2.2:5015/api/Reservation";

        using (HttpClient client = new HttpClient())
        {
            string json = JsonConvert.SerializeObject(reservation);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await client.PostAsync(url, content);

            if (response.IsSuccessStatusCode)
            {
                await Shell.Current.DisplayAlert("Success", "Reservation Successful", "Ok");
                await Shell.Current.GoToAsync(nameof(ViewReservationsPage));
            }
            else
            {
                await Shell.Current.DisplayAlert("Reservation Failed", "Invalid details.", "OK");
                return;
            }


        }

        //await DisplayAlert("Reservation", $"You have reserved a book", "Ok");
    }

	private void OnCancelClicked(object sender, EventArgs e)
	{
        Shell.Current.GoToAsync(nameof(HomePage));
    }
}