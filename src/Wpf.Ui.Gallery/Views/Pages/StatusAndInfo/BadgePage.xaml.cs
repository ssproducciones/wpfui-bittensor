// This Source Code Form is subject to the terms of the MIT License.
// If a copy of the MIT was not distributed with this file, You can obtain one at https://opensource.org/licenses/MIT.
// Copyright (C) Leszek Pomianowski and WPF UI Contributors.
// All Rights Reserved.

using Wpf.Ui.Controls;
using Wpf.Ui.Gallery.ControlsLookup;

namespace Wpf.Ui.Gallery.Views.Pages.StatusAndInfo;

/// <summary>
/// Interaction logic for BadgePage.xaml
/// </summary>
[GalleryPage(
    "Used to highlight an item, attract attention or flag status",
    SymbolRegular.Ribbon24
)]
public partial class BadgePage : INavigableView<BadgeViewModel>
{
    public BadgeViewModel ViewModel { get; }

    public BadgePage(BadgeViewModel viewModel)
    {
        ViewModel = viewModel;
        DataContext = this;

        InitializeComponent();
    }
}