using MiniProjectA_MobileApp.ViewModels;
using System.Threading.Tasks;

namespace MiniProjectA_MobileApp.Views;

public partial class RegisterPage : ContentPage
{
	public RegisterPage(RegisterPageViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;

	}

     private async void onloginclicked(object sender, EventArgs e)
	{
       await  Shell.Current.GoToAsync("..");
    }
}