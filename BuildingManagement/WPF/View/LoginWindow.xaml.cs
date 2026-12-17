using System.Windows;
using BuildingManagement.Domain.Models;
using BuildingManagement.WPF.ViewModel;

namespace BuildingManagement.WPF.View;

public partial class LoginWindow : Window
{
    private readonly LoginViewModel _viewModel = new();

    public LoginWindow()
    {
        InitializeComponent();
        _viewModel.LoginSucceeded += OpenMainWindow;
        DataContext = _viewModel;
    }

    private void OpenMainWindow(User user)
    {
        new MainWindow(user).Show();
        Close();
    }

    private void OpenRegisterWindow(object sender, RoutedEventArgs e)
    {
        if (new ResidentRegistrationWindow().ShowDialog() == true)
        {
            _viewModel.ShowRegistrationSuccess();
        }
    }
}
