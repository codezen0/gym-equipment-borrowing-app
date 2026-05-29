using GymEquipmentBorrowingApp; // Import the namespace

namespace GymEquipmentBorrowingApp;

public partial class LoginPage : ContentPage
{
    public LoginPage()
    {
        InitializeComponent();
        DatabaseHelper.Init();  // Initialize the database
    }

    public void ClearFields()
    {
        UsernameEntry.Text = string.Empty;
        PasswordEntry.Text = string.Empty;
    }


    private async void OnLoginClicked(object sender, EventArgs e)
    {
        var username = UsernameEntry?.Text?.Trim();  // Reference the Entry from XAML
        var password = PasswordEntry?.Text?.Trim();  // Reference the Entry from XAML

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            await DisplayAlert("Error", "Username and password are required.", "OK");
            return;
        }

        var success = DatabaseHelper.LoginUser(username, password); // Check login credentials

        if (success)
        {
            await DisplayAlert("Success", "Login successful!", "OK");
            await Navigation.PushAsync(new DashboardPage()); // Navigate to Dashboard


        }
        else
        {
            await DisplayAlert("Error", "Invalid credentials. Please try again.", "OK");
        }
    }

    private async void OnGoToSignupClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new SignupPage()); // Navigate to Signup page
    }
}
