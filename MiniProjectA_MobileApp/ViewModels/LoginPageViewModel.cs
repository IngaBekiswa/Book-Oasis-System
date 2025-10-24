using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MiniProjectA_MobileApp.Models;
using MiniProjectA_MobileApp.Services;

//using MiniProjectA_MobileApp.Services;
//using LoginMobile.UserControls;
using MiniProjectA_MobileApp.Views;
using Newtonsoft.Json;
//
//using Newtonsoft.Json;

namespace MiniProjectA_MobileApp.ViewModels
{
    public partial class LoginPageViewModel : ObservableObject
    {
        [ObservableProperty]
        private String _email;

        [ObservableProperty]
        private String _password;
        
        readonly LoginService loginService = new LoginService();

        [RelayCommand]
        public async void SignIn()
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(Email) && !string.IsNullOrWhiteSpace(Password))
                {
                  await loginService.LoginAsync(Email, Password);

                 
                    



                
                }
                else
                {
                    return;
                }
            }catch(Exception ex)
            {
                await Shell.Current.DisplayAlert("Error Can't Login", ex.Message, "Ok");
                return;
            }
        }
    }
}
