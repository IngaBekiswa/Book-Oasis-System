using MiniProjectA_MobileApp.Models;
using MiniProjectA_MobileApp.Views;

namespace MiniProjectA_MobileApp
{
    public partial class App : Application
    {
        public static MemberReadDto member;
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
             return new Window(new AppShell());
        }
    }
}