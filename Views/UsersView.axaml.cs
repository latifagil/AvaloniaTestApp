using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using AvaloniaTest.Data;
using AvaloniaTest.ViewModels;
using AvaloniaTest.Windows;

namespace AvaloniaTest.Views;

public partial class UsersView : UserControl
{
    public UsersView()
    {
        InitializeComponent();
        DataContext = new MainWindowViewModel();
    }

    private async void DataGrid_DoubleTapped(object? sender, Avalonia.Input.TappedEventArgs e)
    {
        if (MainDataGridUsers.SelectedItem is Data.User user)
        {
            var window = new CreateUserWindow(user);
            await window.ShowDialog(this.VisualRoot as Window);

            (DataContext as MainWindowViewModel).RefreshData();
        }
    }

    private async void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var window = new CreateUserWindow();
        await window.ShowDialog(this.VisualRoot as Window);

        (DataContext as MainWindowViewModel).RefreshData();
    }
}
