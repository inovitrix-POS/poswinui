using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using POS_System.Models;

namespace POS_System.Services;

/// <summary>
/// Service for managing application themes and user interface preferences
/// </summary>
public interface IThemeService
{
    /// <summary>
    /// Gets the current user preferences
    /// </summary>
    UserPreferences CurrentPreferences { get; }

    /// <summary>
    /// Applies the specified theme to the application
    /// </summary>
    Task ApplyThemeAsync(AppTheme theme);

    /// <summary>
    /// Saves user preferences to storage
    /// </summary>
    Task SavePreferencesAsync(UserPreferences preferences);

    /// <summary>
    /// Loads user preferences from storage
    /// </summary>
    Task<UserPreferences> LoadPreferencesAsync();

    /// <summary>
    /// Gets available keyboard shortcuts
    /// </summary>
    IEnumerable<KeyboardShortcut> GetKeyboardShortcuts();

    /// <summary>
    /// Applies accessibility settings
    /// </summary>
    Task ApplyAccessibilitySettingsAsync(UserPreferences preferences);

    /// <summary>
    /// Event raised when theme changes
    /// </summary>
    event EventHandler<AppTheme>? ThemeChanged;
}