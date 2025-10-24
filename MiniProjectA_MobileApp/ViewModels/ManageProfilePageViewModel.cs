using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MiniProjectA_MobileApp.AppState;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniProjectA_MobileApp.ViewModels
{
    public partial class ManageProfilePageViewModel : INotifyPropertyChanged
    {
        // private readonly MemberState _memberState;

        public ManageProfilePageViewModel()
        {
            Name = MemberState.Name;
            Address = MemberState.Address;
            PhoneNumber = MemberState.PhoneNumber;
            Email = MemberState.Email;
            Password = MemberState.Password;
            MemberShipId = MemberState.MemberShipId;
        }

        private string _name;
        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(nameof(Name)); }
        }

        private string _address;
        public string Address
        {
            get => _address;
            set { _address = value; OnPropertyChanged(nameof(Address)); }
        }

        private string _phoneNumber;
        public string PhoneNumber
        {
            get => _phoneNumber;
            set { _phoneNumber = value; OnPropertyChanged(nameof(PhoneNumber)); }
        }

        private string _email;
        public string Email
        {
            get => _email;
            set { _email = value; OnPropertyChanged(nameof(Email)); }
        }

        private string _password;
        public string Password
        {
            get => _password;
            set { _password = value; OnPropertyChanged(nameof(Password)); }
        }

        private string _memberShipId;
        public string MemberShipId
        {
            get => _memberShipId;
            set { _memberShipId = value; OnPropertyChanged(nameof(MemberShipId)); }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(propertyName));

        //private async Task updateProfile()
        //{
        //    //MemberState.Name = Name;
        //    //MemberState.PhoneNumber = PhoneNumber;
        //    //MemberState.Address = Address;
        //    //MemberState.Email = Email;
        //    //MemberState.Password = Password;

        //    var members = new
        //    {
        //        Id = MemberState.MemberId,
        //        Name = MemberState.Name,
        //        Address = MemberState.Address,
        //        PhoneNumber = MemberState.PhoneNumber,
        //        Email = MemberState.Email,
        //        Password = MemberState.Password,
        //        MemberShipId = MemberState.MemberShipId
        //    };

        //    string Json = JsonConvert.SerializeObject(members);
        //    var content = new StringContent(Json, Encoding.UTF8, "application/json");

        //    int memberId = MemberState.MemberId;
        //    string url = $"http://localhost:5015/api/Member/{memberId}";

        //    using (HttpClient client = new HttpClient())
        //    {

        //        HttpResponseMessage responseMessage = await client.PutAsync(url, content);

        //        if (responseMessage.IsSuccessStatusCode)
        //        {
        //           // await Application.Current.MainPage.DisplayAlert("Success", "Profile updated successfully", "Ok");
        //            await Shell.Current.DisplayAlert("Success", "Profile updated successfully", "Ok");
        //        }
        //        else
        //        {
        //            await Shell.Current.DisplayAlert("Error", "Failed to update profile", "Ok");
        //            //await Application.Current.MainPage.DisplayAlert("Error", "Failed to update profile", "Ok");
        //        }
        //    }
        //}
    }

}
