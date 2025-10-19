using Microsoft.UI.Xaml;

namespace POS_System.Services;

/// <summary>
/// Service for managing accessibility features and screen reader support
/// </summary>
public interface IAccessibilityService
{
    /// <summary>
    /// Announces text to screen readers
    /// </summary>
    void Announce(string text);

    /// <summary>
    /// Sets accessibility properties for an element
    /// </summary>
    void SetAccessibilityProperties(FrameworkElement element, string name, string description, string role = "");

    /// <summary>
    /// Enables keyboard navigation for an element
    /// </summary>
    void EnableKeyboardNavigation(FrameworkElement element);

    /// <summary>
    /// Checks if high contrast mode is enabled
    /// </summary>
    bool IsHighContrastEnabled();

    /// <summary>
    /// Checks if screen reader is active
    /// </summary>
    bool IsScreenReaderActive();

    /// <summary>
    /// Sets focus to an element with announcement
    /// </summary>
    void SetFocusWithAnnouncement(FrameworkElement element, string announcement = "");
}