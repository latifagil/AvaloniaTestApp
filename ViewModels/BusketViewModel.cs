using AvaloniaTest;
using AvaloniaTest.Data;
using AvaloniaTest.ViewModels;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace AvaloniaTest.ViewModels
{
    public class BusketViewModel : ViewModelBase
    {
        public List<Buscket> buskets { get; set; } = new();
        public List<Item> items { get; set; } = new();
        public List<User> users { get; set; } = new();

        public BusketViewModel() => RefreshData();

        public void RefreshData()
        {
            buskets = App.DBContext.Busckets
                .Include(b => b.User)
                .Include(b => b.Item)
                .ToList();
            OnPropertyChanged(nameof(buskets));

            items = App.DBContext.Items.ToList();
            OnPropertyChanged(nameof(items));

            users = App.DBContext.Users.ToList();
            OnPropertyChanged(nameof(users));
        }
    }
}