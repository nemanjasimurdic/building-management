using System.Windows;
using BuildingManagement.Domain.Models;

namespace BuildingManagement.WPF.View;

public partial class MainWindow : Window
{
    public MainWindow(User user)
    {
        InitializeComponent();
        Title = $"{user.FirstName} {user.LastName} - {user.Role}";
    }
}
