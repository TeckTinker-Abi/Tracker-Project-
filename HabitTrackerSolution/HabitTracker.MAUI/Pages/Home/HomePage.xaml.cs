using HabitTracker.MAUI.Pages.Home;


namespace HabitTracker.MAUI.Pages.Home
{
    public partial class HomePage : ContentPage
    {
        public HomePage()
        {
            InitializeComponent();
            BindingContext = new HomeViewModel();
        }
    }
}
