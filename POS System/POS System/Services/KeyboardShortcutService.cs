using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Logging;
using Microsoft.UI.Xaml.Input;
using POS_System.Models;
using Windows.System;

namespace POS_System.Services;

/// <summary>
/// Service for managing keyboard shortcuts and hotkeys
/// </summary>
public class KeyboardShortcutService : IKeyboardShortcutService
{
    private readonly ILogger<KeyboardShortcutService> _logger;
    private readonly Dictionary<string, (KeyboardShortcut Shortcut, Action Action)> _shortcuts;
    private bool _shortcutsEnabled = true;

    public KeyboardShortcutService(ILogger<KeyboardShortcutService> logger)
    {
        _logger = logger;
        _shortcuts = new Dictionary<string, (KeyboardShortcut, Action)>();
    }

    public void RegisterShortcut(KeyboardShortcut shortcut, Action action)
    {
        try
        {
            if (shortcut == null || action == null) return;

            var key = $"{shortcut.Modifiers}+{shortcut.Key}";
            _shortcuts[key] = (shortcut, action);

            _logger.LogDebug("Registered keyboard shortcut: {Name} ({Key})", shortcut.Name, key);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to register keyboard shortcut: {Name}", shortcut.Name);
        }
    }

    public void UnregisterShortcut(string name)
    {
        try
        {
            var shortcutToRemove = _shortcuts.FirstOrDefault(s => s.Value.Shortcut.Name == name);
            if (shortcutToRemove.Key != null)
            {
                _shortcuts.Remove(shortcutToRemove.Key);
                _logger.LogDebug("Unregistered keyboard shortcut: {Name}", name);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to unregister keyboard shortcut: {Name}", name);
        }
    }

    public bool HandleKeyDown(KeyRoutedEventArgs e)
    {
        try
        {
            if (!_shortcutsEnabled) return false;

            var modifiers = GetCurrentModifiers();
            var key = GetKeyString(e.Key);
            var shortcutKey = $"{modifiers}+{key}";

            // Try without modifiers if no modifiers pressed
            if (string.IsNullOrEmpty(modifiers))
            {
                shortcutKey = key;
            }

            if (_shortcuts.TryGetValue(shortcutKey, out var shortcut))
            {
                _logger.LogDebug("Executing keyboard shortcut: {Name}", shortcut.Shortcut.Name);
                shortcut.Action.Invoke();
                return true;
            }

            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error handling keyboard shortcut");
            return false;
        }
    }

    public IEnumerable<KeyboardShortcut> GetRegisteredShortcuts()
    {
        return _shortcuts.Values.Select(s => s.Shortcut);
    }

    public void SetShortcutsEnabled(bool enabled)
    {
        _shortcutsEnabled = enabled;
        _logger.LogDebug("Keyboard shortcuts {Status}", enabled ? "enabled" : "disabled");
    }

    private string GetCurrentModifiers()
    {
        var modifiers = new List<string>();

        // Simplified modifier detection - will be enhanced with proper key state checking
        // For now, return empty string and rely on key event args
        return string.Empty;
    }

    private string GetKeyString(VirtualKey key)
    {
        return key switch
        {
            VirtualKey.F1 => "F1",
            VirtualKey.F2 => "F2",
            VirtualKey.F3 => "F3",
            VirtualKey.F4 => "F4",
            VirtualKey.F5 => "F5",
            VirtualKey.F6 => "F6",
            VirtualKey.F7 => "F7",
            VirtualKey.F8 => "F8",
            VirtualKey.F9 => "F9",
            VirtualKey.F10 => "F10",
            VirtualKey.F11 => "F11",
            VirtualKey.F12 => "F12",
            _ => key.ToString()
        };
    }
}