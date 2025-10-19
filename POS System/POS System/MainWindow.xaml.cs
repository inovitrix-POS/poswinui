using System;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using POS_System.Services;
using POS_System.Views;

namespace POS_System;

/// <summary>
/// Main application window for the POS System.
/// </summary>
public sealed partial class MainWindow : Window
{
    private readonly IAuthenticationService _authenticationService;
    private readonly IDatabaseService _databaseService;

    public MainWindow()
    {
        InitializeComponent();
        
        _authenticationService = App.Current.Services.GetRequiredService<IAuthenticationService>();
        _databaseService = App.Current.Services.GetRequiredService<IDatabaseService>();
        
        this.Activated += MainWindow_Activated;
    }

    private async void MainWindow_Activated(object sender, WindowActivatedEventArgs e)
    {
        await UpdateUserInfoAsync();
        await UpdateSystemStatusAsync();
    }

    private async Task UpdateUserInfoAsync()
    {
        var currentUser = await _authenticationService.GetCurrentUserAsync();
        if (currentUser != null)
        {
            UserInfoTextBlock.Text = $"Welcome, {currentUser.FirstName} {currentUser.LastName} ({currentUser.Role?.Name})";
        }
        else
        {
            // User not authenticated, show login
            var loginWindow = new LoginWindow();
            loginWindow.Activate();
            Close();
        }
    }

    private async Task UpdateSystemStatusAsync()
    {
        try
        {
            var dbConnected = await _databaseService.TestConnectionAsync();
            DatabaseStatusTextBlock.Text = $"Database: {(dbConnected ? "Connected" : "Disconnected")}";
            
            var dbPath = await _databaseService.GetDatabasePathAsync();
            DatabaseStatusTextBlock.Text += $" ({dbPath})";
        }
        catch (Exception ex)
        {
            DatabaseStatusTextBlock.Text = $"Database: Error - {ex.Message}";
        }
    }

    private async void LogoutButton_Click(object sender, RoutedEventArgs e)
    {
        await _authenticationService.LogoutAsync();
        
        var loginWindow = new LoginWindow();
        loginWindow.Activate();
        Close();
    }
}
