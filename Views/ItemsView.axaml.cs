using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using AvaloniaTest.ViewModels;
using AvaloniaTest.Windows;
using AvaloniaTest.Data;


namespace AvaloniaTest.Views;

public partial class ItemsView : UserControl
{
    public ItemsView()
    {
        InitializeComponent();
        DataContext = new ItemsViewModel();
    }

    private async void DataGrid_DoubleTapped(object? sender, Avalonia.Input.TappedEventArgs e)
    {
        if (MainDataGridItems.SelectedItem is Data.Item item)
        {
            var window = new CreateItemWindow(item);
            await window.ShowDialog(this.VisualRoot as Window);

            (DataContext as ItemsViewModel).RefreshData();
        }
    }

    private async void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var window = new CreateItemWindow();
        await window.ShowDialog(this.VisualRoot as Window);

        (DataContext as ItemsViewModel).RefreshData();
    }

}