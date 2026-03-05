// This Source Code Form is subject to the terms of the MIT License.
// If a copy of was not distributed with this file, You can obtain one at https://opensource.org/licenses/MIT.
// Copyright (C) Leszek Pomianowski and WPF UI Contributors.
// All Rights Reserved.

namespace Wpf.Ui.Gallery.ViewModels.Pages.StatusAndInfo;

public partial class ColorPickerViewModel : ViewModel
{
    [ObservableProperty]
    private Color _selectedColor = Colors.Black;
    [ObservableProperty]
    private int _colorPickerSelectedIndex;
    private Color _selectedColorValue = Colors.Black;
    public Color SelectedColor
    {
        get => _selectedColor;
        set
        {
            _ = SetProperty(ref _selectedColor, value);
            SelectedColorValue = value;
        }
    }
    public Color SelectedColorValue
    {
        get => _selectedColorValue;
        set
        {
            _ = SetProperty(ref _selectedColorValue, value);
        }
    }
    public int ColorPickerSelectedIndex
    {
        get => _colorPickerSelectedIndex;
        set
        {
            _ = SetProperty(ref _colorPickerSelectedIndex, value);
        }
    }
    public ColorPickerViewModel()
    {
        SelectedColor = Colors.Black;
        SelectedColorValue = Colors.Black;
        ColorPickerSelectedIndex = 0;
    }
}