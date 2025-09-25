using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using AvaloniaTest.ViewModels;
using AvaloniaTest.Windows;
using AvaloniaTest.Data;

namespace AvaloniaTest.Views;
public partial class BusketView : UserControl
{
    public BusketView()
    {
        InitializeComponent();
        DataContext = new BusketViewModel();
        
    }

    private async void DataGrid_DoubleTapped(object? sender, Avalonia.Input.TappedEventArgs e)
    {
        if (MainDataGridBusket.SelectedItem is Data.Buscket busket)
        {
            var window = new CreateBusketWindow(busket);
            await window.ShowDialog(this.VisualRoot as Window);

            (DataContext as BusketViewModel).RefreshData();
        }
    }

    private async void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var window = new CreateBusketWindow();
        await window.ShowDialog(this.VisualRoot as Window);

        (DataContext as BusketViewModel).RefreshData();
    }
}