using System.IO;
using GameLauncher.Models;

namespace GameLauncher.ViewModels;

public class GameDetailsWindowViewModel : ViewModelBase
{
    private readonly Game _game;

    public GameDetailsWindowViewModel(Game game) => _game = game;

    public string Name => _game.Name;
    public string Genre => _game.Genre;
    public string ExecutablePath => _game.ExecutablePath;
    public string ImagePath => _game.ImagePath;
    public string LastLaunchDate =>
        _game.LastLaunchDate?.ToString("dd.MM.yyyy HH:mm") ?? "Не запускалась";
    public int LaunchCount => _game.LaunchCount;
    public string Note => string.IsNullOrEmpty(_game.Note) ? "—" : _game.Note;
    public bool HasImage =>
        !string.IsNullOrEmpty(_game.ImagePath) && File.Exists(_game.ImagePath);
}