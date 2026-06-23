using System;
using System.IO;
using System.Linq;
using System.Windows.Input;
using GameLauncher.Models;
using GameLauncher.Services;

namespace GameLauncher.ViewModels;

public class AddEditGameWindowViewModel : ViewModelBase
{
    private readonly GameStorageService _storage = new();
    private readonly Game? _original;
    private string _name = string.Empty;
    private string _genre = "Action";
    private string _executablePath = string.Empty;
    private string _imagePath = string.Empty;
    private string _note = string.Empty;
    private string _title = "Добавление игры";

    public static readonly string[] Genres = new[]
    {
        "Action", "RPG", "Strategy", "Adventure", "Shooter",
        "Simulation", "Sports", "Racing", "Horror", "Indie", "Other"
    };

    public AddEditGameWindowViewModel(Game? game)
    {
        _original = game;
        if (game != null)
        {
            _name = game.Name;
            _genre = game.Genre;
            _executablePath = game.ExecutablePath;
            _imagePath = game.ImagePath;
            _note = game.Note;
            _title = "Редактирование игры";
        }

        SaveCommand = new RelayCommand(OnSave, CanSave);
        CancelCommand = new RelayCommand(OnCancel);
    }

    public string Title => _title;
    
    public string Name 
    { 
        get => _name; 
        set 
        { 
            if (SetProperty(ref _name, value))
            {
                ((RelayCommand)SaveCommand).RaiseCanExecuteChanged();
            }
        } 
    }
    
    public string Genre 
    { 
        get => _genre; 
        set => SetProperty(ref _genre, value); 
    }
    
    public string ExecutablePath 
    { 
        get => _executablePath; 
        set 
        { 
            if (SetProperty(ref _executablePath, value))
            {
                ((RelayCommand)SaveCommand).RaiseCanExecuteChanged();
            }
        } 
    }
    
    public string ImagePath 
    { 
        get => _imagePath; 
        set => SetProperty(ref _imagePath, value); 
    }
    
    public string Note 
    { 
        get => _note; 
        set => SetProperty(ref _note, value); 
    }

    public ICommand SaveCommand { get; }
    public ICommand CancelCommand { get; }

    public Action<bool>? OnResult { get; set; }

    private bool CanSave() =>
        !string.IsNullOrWhiteSpace(_name) && !string.IsNullOrWhiteSpace(_executablePath);

    private void OnSave()
    {
        if (!CanSave()) return;
        
        var games = _storage.LoadGames();

        if (_original != null)
        {
            var existing = games.FirstOrDefault(g => g.Id == _original.Id);
            if (existing != null)
            {
                existing.Name = Name;
                existing.Genre = Genre;
                existing.ExecutablePath = ExecutablePath;
                existing.ImagePath = ImagePath;
                existing.Note = Note;
            }
        }
        else
        {
            games.Add(new Game
            {
                Name = Name,
                Genre = Genre,
                ExecutablePath = ExecutablePath,
                ImagePath = ImagePath,
                Note = Note
            });
        }

        _storage.SaveGames(games);
        OnResult?.Invoke(true);
    }

    private void OnCancel()
    {
        OnResult?.Invoke(false);
    }
}