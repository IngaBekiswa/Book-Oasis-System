using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MiniProjectA_MobileApp.Models;
using MiniProjectA_MobileApp.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniProjectA_MobileApp.ViewModels
{
    public partial class RegisterPageViewModel: ObservableObject
    {
        [ObservableProperty]
        private string _email;

        [ObservableProperty]    
        private string _name;

        [ObservableProperty]
        private string _address;

        [ObservableProperty]
        private string _phonenumber;

        [ObservableProperty]
        private string _password;

        [ObservableProperty]
        private string _confirmpassword;
        
        readonly RegisterService registerService = new RegisterService();

  

        [RelayCommand]
        public async void SignUp()
        {

                if (!string.IsNullOrWhiteSpace(Name) && !string.IsNullOrWhiteSpace(Email)
                    && !string.IsNullOrWhiteSpace(Password) && !string.IsNullOrWhiteSpace(Address)
                    && !string.IsNullOrWhiteSpace(Phonenumber) && !string.IsNullOrWhiteSpace(Confirmpassword))
                {
                    var mem = new MemberDto
                    {
                        Name = _name,
                        Address = _address,
                        Email = _email,
                        PhoneNumber = _phonenumber,
                        Password = _password

                    };
                    if(Confirmpassword == Password)
                    {
                        await registerService.RegisterAsync(mem);
                    }
                    else
                    {
                        await Shell.Current.DisplayAlert("Registration Failed", " Passwords don't match", "OK");
                    }
                   
                }
                else
                {
                    await Shell.Current.DisplayAlert("Registration Failed", " Details missing", "OK");
                    return;
                }
       
           
        }
    }
}

