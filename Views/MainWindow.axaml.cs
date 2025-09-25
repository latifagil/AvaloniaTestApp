using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using AvaloniaTest.Views;
using System;

namespace AvaloniaTest;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void OnUsersClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (MainContentControl == null)
            return;

        MainContentControl.Content = new UsersView();
    }

    private void OnItemsClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (MainContentControl == null)
            return;

        MainContentControl.Content = new ItemsView();
    }

    private void OnBusketClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (MainContentControl == null)
            return;

        MainContentControl.Content = new BusketView();
    }
}