using Avalonia.Controls;
using Avalonia.Interactivity;
using GameLauncher.Models;
using GameLauncher.ViewModels;

namespace GameLauncher.Views;

public partial class GameDetailsWindow : Window
{
    public GameDetailsWindow(Game game)
    {
        InitializeComponent();
        DataContext = new GameDetailsWindowViewModel(game);
    }

    private void OnClose(object? sender, RoutedEventArgs e)
        => Close();
}