using Microsoft.Maui.Controls;

namespace BEADYBADOOBEE
{
    public partial class MainPage : ContentPage
    {
        private List<string> cartItems = new List<string>();
        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnLoginClicked(object sender, EventArgs e)
        {
            string? userName = NameEntry.Text?.Trim(); 
            string? password = PasswordEntry.Text?.Trim(); 

            if (string.IsNullOrWhiteSpace(userName))
            {
                await DisplayAlert("Login Error", "Please enter your username.", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                await DisplayAlert("Login Error", "Please enter your password.", "OK");
                return;
            }

            // Successful login, navigate to HomePage with username
            await Navigation.PushAsync(new HomePage(userName));

            
        }

        private void OnForgotPasswordClicked(object sender, EventArgs e)
        {
            DisplayAlert("Forgot Password", "Redirecting to password reset...", "OK");
        }

        private async void OnSignUpClicked(object sender, EventArgs e)
        {
            // Placeholder for future implementation
        }
    }
}


