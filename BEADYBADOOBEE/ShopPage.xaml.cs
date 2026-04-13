using Microsoft.Maui.Controls;

namespace BEADYBADOOBEE;

public partial class ShopPage : ContentPage
{
    private List<string> cartItems = new List<string>();
    private string userName;
    public ShopPage()
    {
        InitializeComponent();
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
    private async void OnBraceletClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new BraceletPage());
    }

    private async void OnNecklaceClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new NecklacePage());
    }

    private async void OnPhoneCharmClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new PhoneCharmPage());
    }

    private async void OnCartClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new CartPage(userName));
    }



}