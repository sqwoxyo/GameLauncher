using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using GameLauncher.ViewModels;

namespace GameLauncher.Views;

public partial class AddEditGameWindow : Window
{
    private readonly AddEditGameWindowViewModel _vm;

    public AddEditGameWindow(Models.Game? game)
    {
        InitializeComponent();
        _vm = new AddEditGameWindowViewModel(game);
        DataContext = _vm;

        _vm.OnResult = success =>
        {
            if (success) Close(true);
            else Close(false);
        };
    }

    private async void OnBrowseExecutable(object? sender, RoutedEventArgs e)
    {
        var files = await PickFileAsync("Выберите исполняемый файл",
            new FilePickerFileType("Executable") { Patterns = new[] { "*.exe", "*.bat" } });
        if (files.Count > 0)
            _vm.ExecutablePath = files[0].Path.LocalPath;
    }

    private async void OnBrowseImage(object? sender, RoutedEventArgs e)
    {
        var files = await PickFileAsync("Выберите изображение",
            new FilePickerFileType("Images") { Patterns = new[] { "*.png", "*.jpg", "*.jpeg", "*.bmp" } });
        if (files.Count > 0)
            _vm.ImagePath = files[0].Path.LocalPath;
    }

    private async Task<IReadOnlyList<IStorageFile>> PickFileAsync(string title, FilePickerFileType filter)
    {
        var topLevel = TopLevel.GetTopLevel(this);
        if (topLevel == null) return Array.Empty<IStorageFile>();

        return await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = title,
            FileTypeFilter = new[] { filter },
            AllowMultiple = false
        });
    }
}