using MiniProjectA_MobileApp.ViewModels;

namespace MiniProjectA_MobileApp.Views;

public partial class ViewReservationsPage : ContentPage
{
    private readonly ViewReservationsPageViewModel viewReservations;
    public ViewReservationsPage(/*ViewReservationsPageViewModel vm*/)
	{
		InitializeComponent();
        viewReservations = new ViewReservationsPageViewModel();
        BindingContext = viewReservations;
	}

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await viewReservations.getReservations();
    }
}