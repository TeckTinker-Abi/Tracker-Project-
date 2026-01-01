using HabitTracker.MAUI.Services;
using System.Net.Mail;
using HabitTracker.MAUI.Models.Auth;

namespace HabitTracker.MAUI.Pages.Auth;

public partial class RegisterPage : ContentPage
{
    private readonly AuthService _authService = new();
    private bool _isPasswordVisible;

    public RegisterPage()
    {
        InitializeComponent();

        CountryCodePicker.ItemsSource = new List<CountryCode>
        {
            new CountryCode("+91", "India"),
            new CountryCode("+1", "USA"),
            new CountryCode("+44", "UK"),
            new CountryCode("+61", "Australia"),
            new CountryCode("+971", "UAE")
        };

        CountryCodePicker.SelectedIndex = 0;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        MainContainer.Opacity = 0;
        await MainContainer.FadeTo(1, 600, Easing.CubicOut);
    }

    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        ErrorLabel.IsVisible = false;

        // Validation Logic
        if (string.IsNullOrWhiteSpace(NameEntry.Text)) { ShowError("Name is required"); return; }
        if (!int.TryParse(AgeEntry.Text, out int age) || age < 13 || age > 120) { ShowError("Invalid age (13–120)"); return; }
        if (!IsValidEmail(EmailEntry.Text)) { ShowError("Invalid email address"); return; }
        if (PasswordStrengthBar.Progress < 0.75) { ShowError("Password is too weak"); return; }
        if (PasswordEntry.Text != ConfirmPasswordEntry.Text) { ShowError("Passwords do not match"); return; }

        SetLoading(true);

        try
        {
            var country = (CountryCode)CountryCodePicker.SelectedItem;
            var phone = $"{country.Code}{PhoneEntry.Text}";

            //var result = await _authService.RegisterAsync(
            //    NameEntry.Text.Trim(),
            //    age,
            //    EmailEntry.Text.Trim().ToLower(),
            //    phone,
            //    PasswordEntry.Text
            //);

            var request = new RegisterRequest
            {
                Name = NameEntry.Text.Trim(),
                Age = age,
                Email = EmailEntry.Text.Trim().ToLower(),
                PhoneNumber = phone,
                Password = PasswordEntry.Text
            };

            var result = await _authService.RegisterAsync(request);


            if (!result.success)
            {
                ShowError(result.message);
                return;
            }

            await DisplayAlert("Success", "Account created successfully", "OK");
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            ShowError("An unexpected error occurred.");
        }
        finally
        {
            SetLoading(false);
        }
    }

    private bool IsValidEmail(string email)
    {
        try { return new MailAddress(email).Address == email; }
        catch { return false; }
    }

    private void OnPasswordChanged(object sender, TextChangedEventArgs e)
    {
        var pwd = PasswordEntry.Text ?? "";
        int score = 0;
        if (pwd.Length >= 6) score++;
        if (pwd.Any(char.IsUpper)) score++;
        if (pwd.Any(char.IsDigit)) score++;
        if (pwd.Any("!@#$%^&*".Contains)) score++;

        PasswordStrengthBar.Progress = score / 4.0;

        // Update to Lavender/Violet/Green theme
        PasswordStrengthLabel.Text = score <= 1 ? "Weak" : score == 2 ? "Medium" : "Strong";
        PasswordStrengthLabel.TextColor = score <= 1 ? Color.FromArgb("#FF4D4D") : score == 2 ? Color.FromArgb("#A78BFA") : Color.FromArgb("#3ddc68");
    }

    private void OnConfirmPasswordChanged(object sender, TextChangedEventArgs e)
    {
        bool match = PasswordEntry.Text == ConfirmPasswordEntry.Text;
        ConfirmPasswordStatus.Text = match ? "Passwords match" : "Passwords do not match";
        ConfirmPasswordStatus.TextColor = match ? Color.FromArgb("#3ddc68") : Color.FromArgb("#FF4D4D");
    }

    private void OnTogglePassword(object sender, EventArgs e)
    {
        _isPasswordVisible = !_isPasswordVisible;
        PasswordEntry.IsPassword = !_isPasswordVisible;
        ConfirmPasswordEntry.IsPassword = !_isPasswordVisible;
        PasswordEyeButton.Source = _isPasswordVisible ? "eye_off.png" : "eye.png";
    }

    private void ShowError(string msg)
    {
        ErrorLabel.Text = msg;
        ErrorLabel.IsVisible = true;
    }

    private void SetLoading(bool loading)
    {
        RegisterLoader.IsVisible = loading;
        RegisterLoader.IsRunning = loading;
        RegisterButton.IsEnabled = !loading;
        RegisterButton.Opacity = loading ? 0.7 : 1;
    }

    private async void OnLoginTapped(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}