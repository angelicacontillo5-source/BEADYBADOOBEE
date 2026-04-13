using Microsoft.Maui.Controls;
using System.Collections.ObjectModel;

namespace BEADYBADOOBEE;

public partial class FeedbackPage : ContentPage
{
    private List<string> cartItems = new List<string>();
     private string userName;
    public ObservableCollection<string> FeedbackImages { get; set; }
    public FeedbackPage()
    {
        InitializeComponent();

        FeedbackImages = new ObservableCollection<string>
        {
            "feedback1.jpg",
            "feedback2.jpg",
            "feedback3.jpg",
            "feedback4.jpg",
            "feedback5.jpg",
            "feedback6.jpg"
        };

        BindingContext = this;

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
}

    