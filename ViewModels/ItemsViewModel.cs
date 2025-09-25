using AvaloniaTest;
using AvaloniaTest.Data;
using AvaloniaTest.ViewModels;
using System.Collections.Generic;
using System.Linq;

namespace AvaloniaTest.ViewModels
{
    public class ItemsViewModel : ViewModelBase
    {
        public List<Item> items { get; set; } = new();

        public ItemsViewModel() => RefreshData();

        public void RefreshData()
        {
            items = App.DBContext.Items.ToList();
            OnPropertyChanged(nameof(items));
        }
    }
}