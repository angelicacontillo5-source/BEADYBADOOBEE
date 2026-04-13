using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BEADYBADOOBEE
{
    public class CartService : INotifyPropertyChanged
    {
        private static CartService _instance;
        public static CartService Instance => _instance ??= new CartService();

        private ObservableCollection<CartItem> _cartItems = new ObservableCollection<CartItem>();
        public ObservableCollection<CartItem> CartItems
        {
            get => _cartItems;
            set
            {
                _cartItems = value;
                OnPropertyChanged(nameof(CartItems));
                OnPropertyChanged(nameof(TotalAmount));
            }
        }

        public double TotalAmount => CartItems.Sum(item => item.TotalPrice);

        public void AddToCart(CartItem newItem)
        {

            var existingItem = CartItems.FirstOrDefault(i =>
                i.Name == newItem.Name &&
                i.Price == newItem.Price &&
                i.Image == newItem.Image);

            if (existingItem != null)
            {

                existingItem.Quantity++;
            }
            else
            {

                CartItems.Add(new CartItem
                {
                    Name = newItem.Name,
                    Price = newItem.Price,
                    Image = newItem.Image,
                    Quantity = 1
                });
            }


            RefreshCart();
        }

        public void ClearCart()
        {
            CartItems.Clear();
            RefreshCart();
        }

        private void RefreshCart()
        {

            CartItems = new ObservableCollection<CartItem>(CartItems);
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
