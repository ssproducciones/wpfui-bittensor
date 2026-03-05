// This Source Code Form is subject to the terms of the MIT License.
// If a copy of the MIT was not distributed with this file, You can obtain one at https://opensource.org/licenses/MIT.
// Copyright (C) Leszek Pomianowski and WPF UI Contributors.
// All Rights Reserved.

namespace Wpf.Ui.Gallery.ViewModels.Pages.StatusAndInfo;

public partial class LoadingScreenViewModel : ViewModel
{
    [ObservableProperty]
    private string _loadingTitle = "Loading...";

    [ObservableProperty]
    private string _loadingSubtitle = "Please wait while we process your request";

    [ObservableProperty]
    private bool _isLoadingScreenVisible;
}