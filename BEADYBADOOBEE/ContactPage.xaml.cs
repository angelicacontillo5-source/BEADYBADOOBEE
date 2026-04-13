namespace BEADYBADOOBEE;

public partial class ContactPage : ContentPage
{
    private List<string> cartItems = new List<string>();
    private string userName;
    public ContactPage()
    {
        InitializeComponent();
    }

    private void OnCartClicked(object sender, EventArgs e)
    {
        DisplayCart();
    }
    private async void OnLabelTapped(object sender, EventArgs e)
    {
        var uri = new Uri("https://docs.google.com/forms/d/e/1FAIpQLSfGvgjNokqXSqSED2_7khEgKp-VGMOt6MKkZBURii6ddIC5Qg/viewform?usp=sharing&ouid=102790589771991896936");
        await Launcher.Default.OpenAsync(uri);
    }
    private void AddToCart(string item)
    {
        cartItems.Add(item);
        DisplayAlert("Cart", $"{item} added to cart!", "OK");
    }

    private async void DisplayCart()
    {
        string cartContent = cartItems.Count > 0 ? string.Join("\n", cartItems) : "Your cart is empty.";
        await DisplayAlert("Cart Items", cartContent, "OK");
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

    private async void OnSendMessageClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Success", "Message Sent!", "OK");
    }

    private async void OnFacebookClicked(object sender, EventArgs e)
    {
        Uri uri = new Uri("https://www.facebook.com/share/15vhvRVhsX/");
        await Launcher.OpenAsync(uri);
    }


}