using MiniProjectA_MobileApp.Models;
using MiniProjectA_MobileApp.ViewModels;
using System.Collections.ObjectModel;

namespace MiniProjectA_MobileApp.Views;

public partial class ViewBooksPage : ContentPage
{

	private readonly ViewBooksViewModel viewBooks;// = new ViewBooksViewModel();
	public ViewBooksPage(/*ViewBooksViewModel vm*/)
	{
		InitializeComponent();
		viewBooks = new ViewBooksViewModel();
		BindingContext = viewBooks;
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();
			await viewBooks.getBooks();

	}

	private async void OnDetailsClicked( object sender, EventArgs e )
	{
		if(sender is Button button && button.CommandParameter is int bookId)
		{
			var navParams = new Dictionary<string, object>
			{
				{"BookId", bookId}
			};

			await Shell.Current.GoToAsync(nameof(BookDetailsPage), navParams );
		}
	}



}