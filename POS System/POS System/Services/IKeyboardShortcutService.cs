using System;
using System.Collections.Generic;
using Microsoft.UI.Xaml.Input;
using POS_System.Models;

namespace POS_System.Services;

/// <summary>
/// Service for managing keyboard shortcuts and hotkeys
/// </summary>
public interface IKeyboardShortcutService
{
    /// <summary>
    /// Registers a keyboard shortcut
    /// </summary>
    void RegisterShortcut(KeyboardShortcut shortcut, Action action);

    /// <summary>
    /// Unregisters a keyboard shortcut
    /// </summary>
    void UnregisterShortcut(string name);

    /// <summary>
    /// Handles key down events for shortcuts
    /// </summary>
    bool HandleKeyDown(KeyRoutedEventArgs e);

    /// <summary>
    /// Gets all registered shortcuts
    /// </summary>
    IEnumerable<KeyboardShortcut> GetRegisteredShortcuts();

    /// <summary>
    /// Enables or disables shortcuts
    /// </summary>
    void SetShortcutsEnabled(bool enabled);
}