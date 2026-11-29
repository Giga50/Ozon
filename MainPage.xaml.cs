using System;
using System.Collections.ObjectModel;
using System.Linq;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;

namespace Ozon
{
    public sealed partial class MainPage : Page
    {
        private ObservableCollection<Product> products;

        public MainPage()
        {
            this.InitializeComponent();

            products = new ObservableCollection<Product>
            {
                new Product("Смартфон", "12 990 ₽"),
                new Product("Наушники", "1 490 ₽"),
                new Product("Клавиатура", "2 390 ₽"),
                new Product("Мышь", "890 ₽"),
                new Product("Чехол", "450 ₽"),
                new Product("Зарядка", "790 ₽")
            };

            ProductsGrid.ItemsSource = products;
        }

        private void SearchBox_TextChanged(
            object sender,
            TextChangedEventArgs e)
        {
            string query = SearchBox.Text.ToLower();

            ProductsGrid.ItemsSource = products
                .Where(p => p.Name.ToLower().Contains(query))
                .ToList();
        }

        private async void ProductsGrid_ItemClick(
            object sender,
            ItemClickEventArgs e)
        {
            Product product = e.ClickedItem as Product;

            if (product == null)
                return;

            ContentDialog dialog = new ContentDialog
            {
                Title = product.Name,
                Content = "Цена: " + product.Price,
                CloseButtonText = "Закрыть"
            };

            await dialog.ShowAsync();
        }
    }

    public class Product
    {
        public string Name { get; set; }
        public string Price { get; set; }

        public Product(string name, string price)
        {
            Name = name;
            Price = price;
        }
    }
}
