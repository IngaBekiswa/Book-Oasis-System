namespace MiniProjectA_MobileApp.Views;

public partial class HomePage : ContentPage
{
	public HomePage()
	{
		InitializeComponent();
	}

    private async void OnProfileTapped(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("RegisterPage");
    }

    private async void OnManageProfileTapped(Object sender, EventArgs e)
    {
        //await Shell.Current.GoToAsync("ManageProfilePage");
        await Navigation.PushAsync(new ManageProfilePage());
    }

    private async void OnReservationsTapped(Object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("ViewReservationsPage");
    }

  /*  private async void OnBooksTapped(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("RegisterPage");
    }*/

    private async void OnBooksTapped(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("ViewBooksPage");
    }
}