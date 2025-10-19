using System;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using POS_System.Services;

namespace POS_System.Views;

public sealed partial class LoginWindow : Window
{
    private readonly IAuthenticationService _authenticationService;
    private readonly IAccessibilityService _accessibilityService;
    private readonly IKeyboardShortcutService _keyboardShortcutService;

    public LoginWindow()
    {
        InitializeComponent();
        _authenticationService = App.Current.Services.GetRequiredService<IAuthenticationService>();
        _accessibilityService = App.Current.Services.GetRequiredService<IAccessibilityService>();
        _keyboardShortcutService = App.Current.Services.GetRequiredService<IKeyboardShortcutService>();
        
        // Set default values for testing
        UsernameTextBox.Text = "admin";
        PasswordBox.Password = "admin123";
        
        SetupAccessibility();
        SetupKeyboardHandling();
    }
    
    private void SetupAccessibility()
    {
        // Set accessibility properties
        _accessibilityService.SetAccessibilityProperties(this.Content as FrameworkElement, 
            "Login Window", "Enter credentials to access the POS system");
        
        // Enable keyboard navigation
        _accessibilityService.EnableKeyboardNavigation(UsernameTextBox);
        _accessibilityService.EnableKeyboardNavigation(PasswordBox);
        _accessibilityService.EnableKeyboardNavigation(LoginButton);
        _accessibilityService.EnableKeyboardNavigation(SettingsButton);
        
        // Set initial focus
        this.Activated += (s, e) => _accessibilityService.SetFocusWithAnnouncement(UsernameTextBox, "Login window loaded. Enter your username.");
    }
    
    private void SetupKeyboardHandling()
    {
        // Handle Enter key for login
        UsernameTextBox.KeyDown += OnKeyDown;
        PasswordBox.KeyDown += OnKeyDown;
        
        // Handle global keyboard shortcuts - removed as Window doesn't have KeyDown event
    }
    
    private void OnKeyDown(object sender, KeyRoutedEventArgs e)
    {
        if (e.Key == Windows.System.VirtualKey.Enter)
        {
            LoginButton_Click(sender, new RoutedEventArgs());
            e.Handled = true;
        }
    }
    


    private async void LoginButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            ErrorTextBlock.Visibility = Visibility.Collapsed;
            LoginButton.IsEnabled = false;
            LoginButton.Content = "Logging in...";

            var username = UsernameTextBox.Text.Trim();
            var password = PasswordBox.Password;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ShowError("Please enter both username and password.");
                return;
            }

            var user = await _authenticationService.AuthenticateAsync(username, password);
            
            if (user != null)
            {
                // Authentication successful - open POS window
                var posWindow = new POSWindow(user);
                posWindow.Activate();
                Close();
            }
            else
            {
                ShowError("Invalid username or password.");
            }
        }
        catch (Exception ex)
        {
            ShowError($"Login failed: {ex.Message}");
        }
        finally
        {
            LoginButton.IsEnabled = true;
            LoginButton.Content = "Login";
        }
    }

    private void ShowError(string message)
    {
        ErrorTextBlock.Text = message;
        ErrorTextBlock.Visibility = Visibility.Visible;
        _accessibilityService.Announce($"Error: {message}");
    }
    
    private void SettingsButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            _accessibilityService.Announce("Settings feature coming soon");
            ShowError("Settings feature will be available in the next update.");
        }
        catch (Exception ex)
        {
            ShowError($"Failed to open settings: {ex.Message}");
        }
    }
}