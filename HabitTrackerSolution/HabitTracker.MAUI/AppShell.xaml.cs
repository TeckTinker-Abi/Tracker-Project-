namespace HabitTracker.MAUI
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute("register", typeof(Pages.Auth.RegisterPage));
           // Routing.RegisterRoute("dashboard", typeof(Pages.Auth.DashboardPage));
        }
    }
}
