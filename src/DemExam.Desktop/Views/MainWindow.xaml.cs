using System.ComponentModel;
using System.Windows;
using DemExam.Desktop.Services;
using DemExam.Desktop.Store;
using DemExam.Desktop.ViewModels;

namespace DemExam.Desktop.Views;

/// <summary>
///     Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private readonly INavigationService _navigationService;

    public MainWindow(INavigationService navigationService)
    {
        InitializeComponent();
        _navigationService = navigationService;
        DataContext = navigationService;

        if (_navigationService is INotifyPropertyChanged navigator)
            navigator.PropertyChanged += OnNavigationPropertyChanged;

        Loaded += OnWindowLoaded;

        UpdateExitButtonVisibility();
    }

    private void OnNavigationPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(INavigationService.CurrentViewModel))
        {
            UpdateExitButtonVisibility();
        }
    }

    private void UpdateExitButtonVisibility()
    {
        ExitButton.Visibility = _navigationService.CurrentViewModel is AuthorizationViewModel
            ? Visibility.Collapsed
            : Visibility.Visible;
    }

    private async void OnWindowLoaded(object sender, RoutedEventArgs e)
    {
        await _navigationService.NavigateToAsync<AuthorizationViewModel>();
    }

    private async void ExitButton_OnClick(object sender, RoutedEventArgs e)
    {
        Session.CurrentUser = null;
        Session.FailedAttempts = 0;
        await _navigationService.NavigateToAsync<AuthorizationViewModel>();
    }
}