using System.Windows;
using BuildingManagement.Domain.Models;
using BuildingManagement.WPF.ViewModel;

namespace BuildingManagement.WPF.View;

public partial class LoginWindow : Window
{
    public LoginWindow()
    {
        InitializeComponent();
        LoginViewModel viewModel = new LoginViewModel();
        viewModel.LoginSucceeded += OpenMainWindow;
        DataContext = viewModel;
    }

    private void OpenMainWindow(User user)
    {
        new MainWindow(user).Show();
        Close();
    }
}
