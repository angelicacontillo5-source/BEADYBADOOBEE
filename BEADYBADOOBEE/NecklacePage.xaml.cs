using Microsoft.Maui.Controls;

namespace BEADYBADOOBEE;

public partial class NecklacePage : ContentPage
{
    private List<string> cartItems = new List<string>();
    private string userName;
    public NecklacePage()
    {
        InitializeComponent();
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

    private async void OnCartClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new CartPage(userName));
    }

    private void AddToCart_Clicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        var parent = (StackLayout)button.Parent;
        var image = (Image)parent.Children[0];
        string imageSource = image.Source.ToString().Replace("File: ", "");

        string productName = "Necklace";
        double productPrice = 55;


        if (imageSource.Contains("necklace1.jpg") | imageSource.Contains("necklace2.jpg") ||
            imageSource.Contains("inspired_1.1.jpg"))
        {
            {
                productPrice = 55;
            }

            CartService.Instance.AddToCart(new CartItem
            {
                Image = imageSource,
                Name = productName,
                Price = productPrice
            });

            Navigation.PushAsync(new CartPage(userName));
        }
    }
}