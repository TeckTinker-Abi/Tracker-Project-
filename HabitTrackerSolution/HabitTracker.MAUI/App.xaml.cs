using HabitTracker.MAUI.Pages;

namespace HabitTracker.MAUI
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // 🔥 Set Dashboard as start page
            //MainPage = new NavigationPage(new DashboardPage());

           // MainPage = new LoginPage();

            MainPage = new AppShell();


        }
    }
}
