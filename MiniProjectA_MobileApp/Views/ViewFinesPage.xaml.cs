using MiniProjectA_MobileApp.ViewModels;

namespace MiniProjectA_MobileApp.Views;

public partial class ViewFinesPage : ContentPage
{

    private readonly ViewFinesPageViewModel viewFines;
    public ViewFinesPage()
	{
		InitializeComponent();
        viewFines = new ViewFinesPageViewModel();
        BindingContext = viewFines;
    }





    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await viewFines.getFines();

    }
}