using System;
using System.ComponentModel;

namespace POS_System.Models;

/// <summary>
/// Represents available application themes
/// </summary>
public enum AppTheme
{
    Light,
    Dark,
    HighContrast,
    System
}

/// <summary>
/// User interface preferences and settings
/// </summary>
public class UserPreferences : INotifyPropertyChanged
{
    private AppTheme _theme = AppTheme.System;
    private double _fontSize = 14;
    private bool _touchMode = false;
    private string _language = "en-US";
    private bool _highContrast = false;
    private bool _screenReaderMode = false;

    public AppTheme Theme
    {
        get => _theme;
        set
        {
            _theme = value;
            OnPropertyChanged(nameof(Theme));
        }
    }

    public double FontSize
    {
        get => _fontSize;
        set
        {
            _fontSize = Math.Max(10, Math.Min(24, value));
            OnPropertyChanged(nameof(FontSize));
        }
    }

    public bool TouchMode
    {
        get => _touchMode;
        set
        {
            _touchMode = value;
            OnPropertyChanged(nameof(TouchMode));
        }
    }

    public string Language
    {
        get => _language;
        set
        {
            _language = value;
            OnPropertyChanged(nameof(Language));
        }
    }

    public bool HighContrast
    {
        get => _highContrast;
        set
        {
            _highContrast = value;
            OnPropertyChanged(nameof(HighContrast));
        }
    }

    public bool ScreenReaderMode
    {
        get => _screenReaderMode;
        set
        {
            _screenReaderMode = value;
            OnPropertyChanged(nameof(ScreenReaderMode));
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}

/// <summary>
/// Keyboard shortcut configuration
/// </summary>
public class KeyboardShortcut
{
    public string Name { get; set; } = string.Empty;
    public string Key { get; set; } = string.Empty;
    public string Modifiers { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}