using System.Collections.ObjectModel;
using System.ComponentModel;

namespace BEADYBADOOBEE;

public partial class CartPage : ContentPage, INotifyPropertyChanged
{
    public ObservableCollection<CartItem> CartItems => CartService.Instance.CartItems;
    public double TotalAmount => CartService.Instance.TotalAmount;

    private string userName; // para mastore ang name

    public CartPage(string userName)
    {
        InitializeComponent();

        BindingContext = this;


        CartService.Instance.PropertyChanged += (s, e) =>
        {
            if (e.PropertyName == nameof(CartService.Instance.TotalAmount))
            {
                OnPropertyChanged(nameof(TotalAmount));
            }
            if (e.PropertyName == nameof(CartService.Instance.CartItems))
            {
                OnPropertyChanged(nameof(CartItems));
            }
        };
    }

 
    private async void OnHomeClicked(object sender, EventArgs e)
    {
       
        await Navigation.PushAsync(new HomePage(userName));
    }
 

    private async void OnCheckoutClicked(object sender, EventArgs e)
    {
        CartService.Instance.ClearCart();
        await DisplayAlert("Success", "Checkout Complete!", "OK");
        await Navigation.PopAsync();
    }

    public event PropertyChangedEventHandler PropertyChanged;
    protected void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}