using Avalonia;
using Avalonia.Controls;
using AvaloniaTest;
using AvaloniaTest.Data;
using Avalonia.Dialogs; // ← для MessageBox
using System.Linq;

namespace AvaloniaTest.Windows
{
    public partial class CreateItemWindow : Window
    {
        private Item? _item;

        public CreateItemWindow()
        {
            InitializeComponent();
        }

        public CreateItemWindow(Item item) : this()
        {
            _item = item;
            name.Text = item.NameItem;
            price.Text = item.Price.ToString();
        }

        private async void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(name.Text))
            {
                error.Text = "Пожалуйста, введите название товара.";
                return;
            }

            if (string.IsNullOrWhiteSpace(price.Text))
            {
                error.Text = "Пожалуйста, введите цену.";
                return;
            }

            if (!decimal.TryParse(price.Text, out decimal parsedPrice) || parsedPrice <= 0)
            {
                error.Text = "Цена должна быть положительным числом.";
                return;
            }

            if (_item == null)
            {
                var newItem = new Item
                {
                    NameItem = name.Text.Trim(),
                    Price = parsedPrice
                };
                App.DBContext.Items.Add(newItem);
            }
            else
            {
                var item = App.DBContext.Items.First(i => i.IdItem == _item.IdItem);
                item.NameItem = name.Text.Trim();
                item.Price = parsedPrice;
            }

            App.DBContext.SaveChanges();
            this.Close();
        }
    }
}