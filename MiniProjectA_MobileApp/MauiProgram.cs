using Microsoft.Extensions.Logging;
using MiniProjectA_MobileApp.AppState;
using MiniProjectA_MobileApp.ViewModels;
using MiniProjectA_MobileApp.Views;
using UraniumUI;

namespace MiniProjectA_MobileApp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseUraniumUI()
                .UseUraniumUIMaterial()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                    fonts.AddMaterialIconFonts();
                    fonts.AddMaterialSymbolsFonts();
                });

            //Register Created Pages here so you can use them...
            builder.Services.AddSingleton<LoginPage>();
            builder.Services.AddSingleton<LoginPageViewModel>();
            builder.Services.AddSingleton<RegisterPage>();
            builder.Services.AddSingleton<RegisterPageViewModel>();
            builder.Services.AddSingleton<ViewBooksPage>();
            builder.Services.AddSingleton<ViewBooksViewModel>();
            builder.Services.AddSingleton<BookDetailsPage>();
            builder.Services.AddSingleton<HomePage>();
            builder.Services.AddSingleton<ManageProfilePage>();
            builder.Services.AddSingleton<ManageProfilePageViewModel>();
            builder.Services.AddSingleton<ViewReservationsPage>();
            builder.Services.AddSingleton<ViewReservationsPageViewModel>();
            builder.Services.AddSingleton<ViewLoansPage>();
            builder.Services.AddSingleton<ViewLoansPageViewModel>();
            builder.Services.AddSingleton<ViewFinesPage>();
            builder.Services.AddSingleton<ViewFinesPageViewModel>();
            //  builder.Services.AddSingleton<MemberState>();
#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
