using System.Windows;
using BuildingManagement.WPF.ViewModel;

namespace BuildingManagement.WPF.View;

public partial class ResidentRegistrationWindow : Window
{
    public ResidentRegistrationWindow()
    {
        InitializeComponent();
        ResidentRegistrationViewModel viewModel = new ResidentRegistrationViewModel();
        viewModel.RegistrationSucceeded += () => DialogResult = true;
        DataContext = viewModel;
    }
}
