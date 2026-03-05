// This Source Code Form is subject to the terms of the MIT License.
// If a copy of the MIT was not distributed with this file, You can obtain one at https://opensource.org/licenses/MIT.
// Copyright (C) Leszek Pomianowski and WPF UI Contributors.
// All Rights Reserved.

using Wpf.Ui.Controls;
using Wpf.Ui.Gallery.ControlsLookup;
using Wpf.Ui.Gallery.ViewModels.Pages.StatusAndInfo;

namespace Wpf.Ui.Gallery.Views.Pages.StatusAndInfo;

/// <summary>
/// Interaction logic for LoadingScreenPage.xaml
/// </summary>
[GalleryPage(
    "Used to display a loading state with title and subtitle",
    SymbolRegular.Loader24
)]
public partial class LoadingScreenPage : INavigableView<LoadingScreenViewModel>
{
    public LoadingScreenViewModel ViewModel { get; }

    public LoadingScreenPage(LoadingScreenViewModel viewModel)
    {
        ViewModel = viewModel;
        DataContext = this;

        InitializeComponent();
    }

    private void ShowLoadingScreenButton_Click(object sender, RoutedEventArgs e)
    {
        LoadingScreenControl.Visibility = Visibility.Visible;
        
        // Simulate loading for 3 seconds then hide
        _ = Task.Run(async () =>
        {
            await Task.Delay(3000);
            _ = Dispatcher.InvokeAsync(() =>
            {
                LoadingScreenControl.Visibility = Visibility.Collapsed;
            });
        });
    }
}