
using Microsoft.Maui.ApplicationModel.Communication;
using Microsoft.Maui.Controls;

namespace BEADYBADOOBEE;

public partial class HomePage : ContentPage
{

    private List<string> cartItems = new List<string>();
    private string userName; // para mastore ang name
    private static bool hasAcknowledgedFAQs = false;
  

    public HomePage(string userName)
    {
        InitializeComponent();
     
        this.userName = userName;
        WelcomeLabel.Text = $"Welcome,{userName}!";
        WelcomeLabel.IsVisible = true;


        FaqFrame.IsVisible = !hasAcknowledgedFAQs;
        FaqAcknowledgeCheckBox.IsChecked = hasAcknowledgedFAQs;

        Device.StartTimer(TimeSpan.FromSeconds(10), () =>
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                WelcomeLabel.IsVisible = false;
            });
            return false; // Return false so the timer runs only once
        });
    }

    private async void OnCartClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new CartPage(userName));
    }

    private void FaqAcknowledgeCheckBox_CheckedChanged(object sender, CheckedChangedEventArgs e)
    {
        hasAcknowledgedFAQs = e.Value;

        if (e.Value) // true when checked
        {
            FaqFrame.IsVisible = false;
        }
    }
    private async void OnShopNowClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ShopPage());

    }

    private async void OnHomeClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new HomePage(userName));
    }

    private async void OnShopClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ShopPage());
    }

    private async void OnFeedbackClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new FeedbackPage());
    }

    private async void OnContactClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ContactPage());
    }
    
}

