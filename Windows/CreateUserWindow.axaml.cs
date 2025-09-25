using Avalonia;
using Avalonia.Controls;
using AvaloniaTest;
using AvaloniaTest.Data;
using Avalonia.Dialogs; // ← для MessageBox
using System.Linq;
using System.Text.RegularExpressions;

namespace AvaloniaTest.Windows
{
    public partial class CreateUserWindow : Window
    {
        private User? _selectedUser;

        public CreateUserWindow(User user) : this()
        {
            _selectedUser = user;
            name.Text = user.Name;
            phonenumber.Text = user.PhoneNumber;
            description.Text = user.Description;
            RolesCombox.SelectedItem = user.Role;
        }

        public CreateUserWindow()
        {
            InitializeComponent();
            LoadRoles();
        }

        private void LoadRoles()
        {
            RolesCombox.ItemsSource = App.DBContext.Roles.ToList();
        }

        private async void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(name.Text))
            {
                error.Text = "Пожалуйста, введите ФИО.";
                return;
            }

            if (string.IsNullOrWhiteSpace(phonenumber.Text))
            {
                error.Text = "Пожалуйста, введите номер телефона.";
                return;
            }

            string digitsOnly = Regex.Replace(phonenumber.Text, @"[^\d]", "");

            if (digitsOnly.Length != 11 || digitsOnly.Any(c => !char.IsDigit(c)))
            {
                error.Text = "Номер телефона должен содержать ровно 11 цифр (например: 79123456789).";
                return;
            }

            if (RolesCombox.SelectedItem == null)
            {
                error.Text = "Пожалуйста, выберите роль.";
                return;
            }

            var selectedRole = RolesCombox.SelectedItem as Role;

            if (_selectedUser == null)
            {
                var newUser = new User
                {
                    Name = name.Text.Trim(),
                    PhoneNumber = digitsOnly, // сохраняем только цифры
                    Description = description.Text?.Trim() ?? string.Empty,
                    Role = selectedRole!
                };
                App.DBContext.Users.Add(newUser);
            }
            else
            {
                var user = App.DBContext.Users.First(u => u.IdUser == _selectedUser.IdUser);
                user.Name = name.Text.Trim();
                user.PhoneNumber = digitsOnly;
                user.Description = description.Text?.Trim() ?? string.Empty;
                user.Role = selectedRole!;
            }

            App.DBContext.SaveChanges();
            this.Close();
        }
    }
}