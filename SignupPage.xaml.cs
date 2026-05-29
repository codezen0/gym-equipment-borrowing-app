namespace GymEquipmentBorrowingApp;

public partial class SignupPage : ContentPage
{
    public SignupPage()
    {
        InitializeComponent();
        App.DatabaseHelper.Init();
    }

    private async void OnSignupClicked(object sender, EventArgs e)
    {
        // signup logic
        var username = UsernameEntry?.Text?.Trim();
        var password = PasswordEntry?.Text;

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            await DisplayAlert("Error", "Username and password are required.", "OK");
            return;
        }

        var success = App.DatabaseHelper.RegisterUser(username, password);

        if (success)
        {
            await DisplayAlert("Success", "Account created successfully!", "OK");
            await Navigation.PopAsync(); // go back to login
        }
        else
        {
            await DisplayAlert("Error", "Username already exists.", "OK");
        }
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
