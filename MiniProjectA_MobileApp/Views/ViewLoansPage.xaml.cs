using MiniProjectA_MobileApp.ViewModels;

namespace MiniProjectA_MobileApp.Views;

public partial class ViewLoansPage : ContentPage
{
    private readonly ViewLoansPageViewModel viewLoans;
    public ViewLoansPage()
	{
		InitializeComponent();
        viewLoans = new ViewLoansPageViewModel();
        BindingContext = viewLoans;
    }



    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await viewLoans.getLoans();
    }
}