using AvaloniaTest;
using AvaloniaTest.Data;
using AvaloniaTest.ViewModels;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace AvaloniaTest.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        public List<User> users { get; set; } = new();
        public List<Role> role { get; set; } = new();

        public MainWindowViewModel() => RefreshData();

        public void RefreshData()
        {
            users = App.DBContext.Users.Include(u => u.Role).ToList();
            role = App.DBContext.Roles.ToList();
            OnPropertyChanged(nameof(users));
            OnPropertyChanged(nameof(role));
        }
    }
}