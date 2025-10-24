using MiniProjectA_MobileApp.ViewModels;

namespace MiniProjectA_MobileApp.Views;

public partial class LoginPage : ContentPage
{
	public LoginPage(LoginPageViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}

	private  void signUpClicked(object sender, EventArgs e)
	{
        Shell.Current.GoToAsync(nameof(RegisterPage));
    }
}
