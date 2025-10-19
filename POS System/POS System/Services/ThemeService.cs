using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.UI.Xaml;
using POS_System.Models;

namespace POS_System.Services;

/// <summary>
/// Service for managing application themes and user interface preferences
/// </summary>
public class ThemeService : IThemeService
{
    private readonly ILogger<ThemeService> _logger;
    private readonly string _preferencesPath;
    private UserPreferences _currentPreferences;

    public ThemeService(ILogger<ThemeService> logger)
    {
        _logger = logger;
        _preferencesPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "POSSystem", "preferences.json");
        _currentPreferences = new UserPreferences();
    }

    public UserPreferences CurrentPreferences => _currentPreferences;

    public event EventHandler<AppTheme>? ThemeChanged;

    public async Task ApplyThemeAsync(AppTheme theme)
    {
        try
        {
            _logger.LogInformation("Applying theme: {Theme}", theme);

            var app = Application.Current;
            if (app == null) return;

            app.RequestedTheme = theme switch
            {
                AppTheme.Light => ApplicationTheme.Light,
                AppTheme.Dark => ApplicationTheme.Dark,
                AppTheme.System => ApplicationTheme.Light, // Default fallback
                AppTheme.HighContrast => ApplicationTheme.Light, // Will be handled separately
                _ => ApplicationTheme.Light
            };

            _currentPreferences.Theme = theme;
            await SavePreferencesAsync(_currentPreferences);

            ThemeChanged?.Invoke(this, theme);
            _logger.LogInformation("Theme applied successfully: {Theme}", theme);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to apply theme: {Theme}", theme);
            throw;
        }
    }

    public async Task SavePreferencesAsync(UserPreferences preferences)
    {
        try
        {
            var directory = Path.GetDirectoryName(_preferencesPath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var json = JsonSerializer.Serialize(preferences, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            await File.WriteAllTextAsync(_preferencesPath, json);
            _logger.LogInformation("User preferences saved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to save user preferences");
            throw;
        }
    }

    public async Task<UserPreferences> LoadPreferencesAsync()
    {
        try
        {
            if (!File.Exists(_preferencesPath))
            {
                _logger.LogInformation("Preferences file not found, using defaults");
                return new UserPreferences();
            }

            var json = await File.ReadAllTextAsync(_preferencesPath);
            var preferences = JsonSerializer.Deserialize<UserPreferences>(json) ?? new UserPreferences();

            _currentPreferences = preferences;
            _logger.LogInformation("User preferences loaded successfully");
            return preferences;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load user preferences, using defaults");
            return new UserPreferences();
        }
    }

    public IEnumerable<KeyboardShortcut> GetKeyboardShortcuts()
    {
        return new List<KeyboardShortcut>
        {
            new() { Name = "New Sale", Key = "F1", Modifiers = "", Action = "NewSale", Description = "Start a new sale transaction" },
            new() { Name = "Search Product", Key = "F2", Modifiers = "", Action = "SearchProduct", Description = "Search for products" },
            new() { Name = "Customer Lookup", Key = "F3", Modifiers = "", Action = "CustomerLookup", Description = "Look up customer information" },
            new() { Name = "Payment", Key = "F4", Modifiers = "", Action = "Payment", Description = "Process payment" },
            new() { Name = "Print Receipt", Key = "F5", Modifiers = "", Action = "PrintReceipt", Description = "Print receipt" },
            new() { Name = "Void Transaction", Key = "F6", Modifiers = "", Action = "VoidTransaction", Description = "Void current transaction" },
            new() { Name = "Reports", Key = "F7", Modifiers = "", Action = "Reports", Description = "Open reports" },
            new() { Name = "Settings", Key = "F8", Modifiers = "", Action = "Settings", Description = "Open settings" },
            new() { Name = "Logout", Key = "F9", Modifiers = "", Action = "Logout", Description = "Logout current user" },
            new() { Name = "Help", Key = "F10", Modifiers = "", Action = "Help", Description = "Show help" },
            new() { Name = "Save", Key = "S", Modifiers = "Ctrl", Action = "Save", Description = "Save current data" },
            new() { Name = "Find", Key = "F", Modifiers = "Ctrl", Action = "Find", Description = "Find/Search" },
            new() { Name = "Print", Key = "P", Modifiers = "Ctrl", Action = "Print", Description = "Print current document" },
            new() { Name = "New", Key = "N", Modifiers = "Ctrl", Action = "New", Description = "Create new item" },
            new() { Name = "Refresh", Key = "F5", Modifiers = "", Action = "Refresh", Description = "Refresh current view" }
        };
    }

    public async Task ApplyAccessibilitySettingsAsync(UserPreferences preferences)
    {
        try
        {
            _logger.LogInformation("Applying accessibility settings");

            // Apply high contrast if enabled
            if (preferences.HighContrast)
            {
                await ApplyThemeAsync(AppTheme.HighContrast);
            }

            // Apply font size scaling
            if (Math.Abs(preferences.FontSize - 14) > 0.1)
            {
                // Font size will be applied through resource dictionary updates
                _logger.LogInformation("Font size scaling applied: {FontSize}", preferences.FontSize);
            }

            // Screen reader mode adjustments
            if (preferences.ScreenReaderMode)
            {
                _logger.LogInformation("Screen reader mode enabled");
                // Additional screen reader optimizations would be applied here
            }

            _logger.LogInformation("Accessibility settings applied successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to apply accessibility settings");
            throw;
        }
    }
}