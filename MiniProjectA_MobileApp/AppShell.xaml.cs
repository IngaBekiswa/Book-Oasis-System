using MiniProjectA_MobileApp.ViewModels;
using MiniProjectA_MobileApp.Views;

namespace MiniProjectA_MobileApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(LoginPage), typeof(LoginPage));
            Routing.RegisterRoute(nameof(RegisterPage), typeof(RegisterPage));
            Routing.RegisterRoute(nameof(HomePage), typeof(HomePage));
            Routing.RegisterRoute(nameof(ManageProfilePage), typeof(ManageProfilePage));
            Routing.RegisterRoute(nameof(ViewBooksPage), typeof(ViewBooksPage));
            Routing.RegisterRoute(nameof(BookDetailsPage), typeof(BookDetailsPage));
            Routing.RegisterRoute(nameof(ViewReservationsPage), typeof(ViewReservationsPage));
            Routing.RegisterRoute(nameof(ViewLoansPage), typeof(ViewLoansPage));
            Routing.RegisterRoute(nameof(ViewFinesPage), typeof(ViewFinesPage));
            BindingContext = new AppShellViewModel();
             Routing.RegisterRoute(("//ManageProfilePage"), typeof(ManageProfilePage));
        }
    }
}
