using Avalonia.Controls;
using AvaloniaTest;
using AvaloniaTest.Data;
using System.Linq;


namespace AvaloniaTest.Windows
{
    public partial class CreateBusketWindow : Window
    {
        private Buscket? _busket;

        public CreateBusketWindow()
        {
            InitializeComponent();
            LoadData();
        }

        public CreateBusketWindow(Buscket busket) : this()
        {
            _busket = busket;
            UserCombo.SelectedItem = App.DBContext.Users.First(u => u.IdUser == busket.UserId);
            ItemCombo.SelectedItem = App.DBContext.Items.First(i => i.IdItem == busket.ItemId);
            quantity.Text = busket.Count.ToString();
        }

        private void LoadData()
        {
            UserCombo.ItemsSource = App.DBContext.Users.ToList();
            ItemCombo.ItemsSource = App.DBContext.Items.ToList();
        }

        private async void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (UserCombo.SelectedItem == null)
            {
                error.Text = "Пожалуйста, выберите пользователя.";
                return;
            }

            if (ItemCombo.SelectedItem == null)
            {
                error.Text = "Пожалуйста, выберите товар.";
                return;
            }

            if (string.IsNullOrWhiteSpace(quantity.Text))
            {        
                error.Text = "Пожалуйста, введите количество.";
                return;
            }

            if (!int.TryParse(quantity.Text, out int qty) || qty <= 0)
            {
                error.Text = "Количество должно быть целым положительным числом.";
                return;
            }

            var selectedUser = UserCombo.SelectedItem as User;
            var selectedItem = ItemCombo.SelectedItem as Item;

            if (_busket == null)
            {
                var newBusket = new Buscket
                {
                    User = selectedUser!,
                    Item = selectedItem!,
                    Count = qty
                };
                App.DBContext.Busckets.Add(newBusket);
            }
            else
            {
                var b = App.DBContext.Busckets.First(x => x.IdBusk == _busket.IdBusk);
                b.User = selectedUser!;
                b.Item = selectedItem!;
                b.Count = qty;
            }

            App.DBContext.SaveChanges();
            this.Close();
        }
    }
}