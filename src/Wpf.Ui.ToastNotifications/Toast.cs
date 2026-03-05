// This Source Code Form is subject to the terms of the MIT License.
// If a copy of the MIT was not distributed with this file, You can obtain one at https://opensource.org/licenses/MIT.
// Copyright (C) Leszek Pomianowski and WPF UI Contributors.
// All Rights Reserved.

using System.Windows;

namespace Wpf.Ui.ToastNotifications;

/// <summary>
/// Represents a toast notification.
/// </summary>
public class Toast
{
    /// <summary>
    /// Gets or sets the title of the toast notification.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the message content of the toast notification.
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the duration in seconds for which the toast is displayed.
    /// </summary>
    public int Duration { get; set; } = 5;

    /// <summary>
    /// Gets or sets the icon to display in the toast notification.
    /// </summary>
    public SymbolRegular Icon { get; set; } = SymbolRegular.Info24;

    /// <summary>
    /// Displays the toast notification.
    /// </summary>
    public void Show()
    {
        // Create a simple toast window
        var toastWindow = new ToastWindow(Title, Message, Icon, Duration);
        toastWindow.Show();
    }
}
