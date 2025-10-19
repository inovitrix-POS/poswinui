using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.UI.Xaml;
using POS_System.Core;
using POS_System.Views;
using System;

namespace POS_System;

/// <summary>
/// Provides application-specific behavior to supplement the default Application class.
/// </summary>
public partial class App : Application
{
    private Window? _window;
    private IHost? _host;

    /// <summary>
    /// Initializes the singleton application object.
    /// </summary>
    public App()
    {
        InitializeComponent();
        InitializeServices();
    }

    /// <summary>
    /// Gets the current App instance in use
    /// </summary>
    public new static App Current => (App)Application.Current;

    /// <summary>
    /// Gets the IServiceProvider instance to resolve application services.
    /// </summary>
    public IServiceProvider Services => _host?.Services ?? throw new InvalidOperationException("Services not initialized");

    /// <summary>
    /// Invoked when the application is launched.
    /// </summary>
    /// <param name="args">Details about the launch request and process.</param>
    protected override async void OnLaunched(LaunchActivatedEventArgs args)
    {
        try
        {
            // Initialize services
            await Services.InitializeServicesAsync();

            // Create login window first
            _window = new LoginWindow();
            _window.Activate();
        }
        catch (Exception ex)
        {
            // Log error and show error dialog
            System.Diagnostics.Debug.WriteLine($"Application startup error: {ex.Message}");
            // TODO: Show error dialog to user
        }
    }

    private void InitializeServices()
    {
        _host = Host.CreateDefaultBuilder()
            .ConfigureServices((context, services) =>
            {
                services.AddPOSServices();
            })
            .Build();
    }


}
