using MiniProjectA_MobileApp.AppState;
using MiniProjectA_MobileApp.Models;
using MiniProjectA_MobileApp.ViewModels;
using Newtonsoft.Json;
using System.Text;

namespace MiniProjectA_MobileApp.Views;

public partial class ManageProfilePage : ContentPage
{

	private ManageProfilePageViewModel vm;

    public ManageProfilePage(/*ManageProfilePageViewModel vm*/)
	{
		InitializeComponent();
		vm = new ManageProfilePageViewModel();
		BindingContext = vm;
	}

	private void OnCancelClicked(object sender, EventArgs e)
	{
        Shell.Current.GoToAsync(nameof(HomePage));
    }

	private async void OnUpdateClicked(object sender, EventArgs e)
	{
		MemberState.Name = vm.Name;
		MemberState.Address = vm.Address;
		MemberState.Email = vm.Email;
		MemberState.Password = vm.Password;
		MemberState.PhoneNumber = vm.PhoneNumber;
		MemberState.MemberShipId = vm.MemberShipId;


        var members = new MemberReadDto
        {
            MemberId = MemberState.MemberId,
            Name = MemberState.Name,
            Address = MemberState.Address,
            PhoneNumber = MemberState.PhoneNumber,
            Email = MemberState.Email,
            Password = MemberState.Password,
            MemberShipId = MemberState.MemberShipId

        };

        string Json = JsonConvert.SerializeObject(members);
        HttpContent content = new StringContent(Json, Encoding.UTF8, "application/json");

        int memberId = MemberState.MemberId;
        string url = $"http://10.0.2.2:5015/api/Member/{memberId}";

        using (HttpClient client = new HttpClient())
        {

            HttpResponseMessage responseMessage = await client.PutAsync(url, content);

            if (responseMessage.IsSuccessStatusCode)
            {
                await Shell.Current.DisplayAlert("Success", "Profile updated successfully", "Ok");
            }
            else
            {
                await Shell.Current.DisplayAlert("Error", "Failed to update profile", "Ok");
            }
        }

       
    }
}