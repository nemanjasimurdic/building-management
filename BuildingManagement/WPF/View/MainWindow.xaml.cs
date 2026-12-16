using System.Windows;
using BuildingManagement.Domain.Models;
using BuildingManagement.WPF.ViewModel;

namespace BuildingManagement.WPF.View;

public partial class MainWindow : Window
{
    public MainWindow(User user)
    {
        InitializeComponent();
        DataContext = new MainViewModel(user);
    }
}
