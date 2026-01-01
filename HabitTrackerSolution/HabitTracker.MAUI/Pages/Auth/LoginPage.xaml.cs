using HabitTracker.MAUI.Services;

namespace HabitTracker.MAUI.Pages.Auth

{
    public partial class LoginPage : ContentPage
    {
        private readonly AuthService _authService = new AuthService();
        private bool _isPasswordVisible = false;

        public LoginPage()
        {
            InitializeComponent();
        }

        private async void OnLoginClicked(object sender, EventArgs e)
        {
            ErrorLabel.IsVisible = false;

            if (string.IsNullOrWhiteSpace(EmailEntry.Text) ||
                string.IsNullOrWhiteSpace(PasswordEntry.Text))
            {
                ShowError("Please enter email and password");
                return;
            }

            try
            {
                SetLoading(true);

                var token = await _authService.LoginAsync(
                    EmailEntry.Text.Trim(),
                    PasswordEntry.Text);

                if (!string.IsNullOrEmpty(token))
                {
                    if (RememberMeCheckBox.IsChecked)
                        await SecureStorage.SetAsync("jwt_token", token);
                    else
                        Preferences.Set("session_token", token);

                    await Shell.Current.GoToAsync("dashboard");

                }
                else
                {
                    ShowError("Invalid email or password");
                }
            }
            catch
            {
                ShowError("Login failed. Please try again.");
            }
            finally
            {
                SetLoading(false);
            }
        }

        private void OnTogglePasswordVisibility(object sender, EventArgs e)
        {
            _isPasswordVisible = !_isPasswordVisible;
            PasswordEntry.IsPassword = !_isPasswordVisible;
            EyeButton.Source = _isPasswordVisible ? "eye_off.png" : "eye.png";
        }

        private async void OnForgotPasswordTapped(object sender, EventArgs e)
        {
            await DisplayAlert("Forgot Password", "This feature will be added later.", "OK");
        }
        private async void OnRegisterTapped(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("register");
        }


        private void ShowError(string message)
        {
            ErrorLabel.Text = message;
            ErrorLabel.IsVisible = true;
        }

        private void SetLoading(bool isLoading)
        {
            LoginButton.IsEnabled = !isLoading;
            LoginLoader.IsVisible = isLoading;
            LoginLoader.IsRunning = isLoading;
        }
    }
}
    