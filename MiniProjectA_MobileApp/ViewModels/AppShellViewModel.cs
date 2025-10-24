using MiniProjectA_MobileApp.AppState;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Xml.Linq;

namespace MiniProjectA_MobileApp.ViewModels
{
    public class AppShellViewModel
    {
        public ICommand LogoutCommand { get; }

        public AppShellViewModel()
        {
            LogoutCommand = new Command(async () => await LogoutAsync());
        }

        private async Task LogoutAsync()
        {
            /* MemberState.Name = null;
            MemberState.Address = null;
             MemberState.PhoneNumber = null;
             MemberState.Email = null;
             MemberState.Password = null;
             MemberState.MemberShipId = null;*/
            MemberState.logout();
            await Shell.Current.GoToAsync("//LoginPage");
        }
    }
}
