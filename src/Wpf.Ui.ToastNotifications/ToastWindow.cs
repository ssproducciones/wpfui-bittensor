// This Source Code Form is subject to the terms of the MIT License.
// If a copy of the MIT was not distributed with this file, You can obtain one at https://opensource.org/licenses/MIT.
// Copyright (C) Leszek Pomianowski and WPF UI Contributors.
// All Rights Reserved.

using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using Wpf.Ui.Controls;
using Wpf.Ui.Extensions;

namespace Wpf.Ui.ToastNotifications;

/// <summary>
/// Represents a toast notification window.
/// </summary>
internal class ToastWindow : Window
{
    private readonly string _title;
    private readonly string _message;
    private readonly SymbolRegular _icon;
    private readonly int _duration;

    public ToastWindow(string title, string message, SymbolRegular icon, int duration)
    {
        _title = title;
        _message = message;
        _icon = icon;
        _duration = duration;

        InitializeWindow();
    }

    private void InitializeWindow()
    {
        // Set window properties for toast appearance
        WindowStyle = WindowStyle.None;
        ResizeMode = ResizeMode.NoResize;
        ShowInTaskbar = false;
        Topmost = true;
        Background = Brushes.Transparent;
        AllowsTransparency = true;
        
        // Set window size and position (bottom-right corner of screen)
        Width = 350;
        Height = 100;
        
        var workingArea = SystemParameters.WorkArea;
        Left = workingArea.Right - Width - 20;
        Top = workingArea.Bottom - Height - 20;

        // Create the content
        var border = new Border
        {
            Background = new SolidColorBrush(Color.FromRgb(45, 45, 45)),
            CornerRadius = new CornerRadius(8),
            Padding = new Thickness(16),
            Margin = new Thickness(10)
        };

        var grid = new Grid();
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

        // Icon
        var iconText = new TextBlock
        {
            Text = _icon.GetString(),
            FontFamily = new FontFamily("Segoe Fluent Icons, Segoe MDL2 Assets"),
            FontSize = 32,
            Foreground = Brushes.White,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(0, 0, 12, 0)
        };
        Grid.SetColumn(iconText, 0);

        // Text content
        var stackPanel = new StackPanel();
        Grid.SetColumn(stackPanel, 1);

        if (!string.IsNullOrEmpty(_title))
        {
            var titleBlock = new TextBlock
            {
                Text = _title,
                FontWeight = FontWeights.SemiBold,
                FontSize = 14,
                Foreground = Brushes.White,
                TextWrapping = TextWrapping.Wrap
            };
            stackPanel.Children.Add(titleBlock);
        }

        if (!string.IsNullOrEmpty(_message))
        {
            var messageBlock = new TextBlock
            {
                Text = _message,
                FontSize = 12,
                Foreground = new SolidColorBrush(Color.FromRgb(200, 200, 200)),
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, _title != null ? 4 : 0, 0, 0)
            };
            stackPanel.Children.Add(messageBlock);
        }

        grid.Children.Add(iconText);
        grid.Children.Add(stackPanel);
        border.Child = grid;

        Content = border;

        // Add shadow effect
        border.Effect = new System.Windows.Media.Effects.DropShadowEffect
        {
            ShadowDepth = 4,
            BlurRadius = 8,
            Opacity = 0.3,
            Color = Colors.Black
        };
    }

    protected override void OnContentRendered(EventArgs e)
    {
        base.OnContentRendered(e);

        // Start fade out animation after duration
        _ = Task.Run(async () =>
        {
            await Task.Delay(_duration * 1000);
            _ = Dispatcher.InvokeAsync(() =>
            {
                var fadeOut = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(300));
                fadeOut.Completed += (_, _) => Close();
                BeginAnimation(OpacityProperty, fadeOut);
            });
        });
    }
}