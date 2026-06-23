using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows.Input;
using GameLauncher.Models;
using GameLauncher.Services;
using GameLauncher.Views;

namespace GameLauncher.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    private readonly GameStorageService _storage = new();
    private ObservableCollection<Game> _games = new();
    private ObservableCollection<Game> _filteredGames = new();
    private string _searchText = string.Empty;
    private string _selectedGenre = "Все";
    private string _sortBy = "Название";

    public static readonly string[] Genres = new[]
    {
        "Все", "Action", "RPG", "Strategy", "Adventure", "Shooter",
        "Simulation", "Sports", "Racing", "Horror", "Indie", "Other"
    };

    public static readonly string[] SortOptions = new[]
    {
        "Название", "Жанр", "Дата запуска", "Количество запусков"
    };

    public MainWindowViewModel()
    {
        LoadGames();

        AddGameCommand = new RelayCommand(_ => OnAddGame());
        DeleteGameCommand = new RelayCommand(OnDeleteGame);
        EditGameCommand = new RelayCommand(OnEditGame);
        LaunchGameCommand = new RelayCommand(OnLaunchGame);
        OpenDetailsCommand = new RelayCommand(OnOpenDetails);
    }

    public ObservableCollection<Game> Games
    {
        get => _games;
        set => SetProperty(ref _games, value);
    }

    public ObservableCollection<Game> FilteredGames
    {
        get => _filteredGames;
        set => SetProperty(ref _filteredGames, value);
    }

    public string SearchText
    {
        get => _searchText;
        set { SetProperty(ref _searchText, value); ApplyFilters(); }
    }

    public string SelectedGenre
    {
        get => _selectedGenre;
        set { SetProperty(ref _selectedGenre, value); ApplyFilters(); }
    }

    public string SortBy
    {
        get => _sortBy;
        set { SetProperty(ref _sortBy, value); ApplyFilters(); }
    }

    public ICommand AddGameCommand { get; }
    public ICommand DeleteGameCommand { get; }
    public ICommand EditGameCommand { get; }
    public ICommand LaunchGameCommand { get; }
    public ICommand OpenDetailsCommand { get; }

    private void LoadGames()
    {
        Games = new ObservableCollection<Game>(_storage.LoadGames());
        ApplyFilters();
    }

    public void SaveGames() => _storage.SaveGames(Games.ToList());

    private void ApplyFilters()
    {
        IEnumerable<Game> query = Games;

        if (!string.IsNullOrWhiteSpace(SearchText))
            query = query.Where(g =>
                g.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase));

        if (SelectedGenre != "Все")
            query = query.Where(g => g.Genre == SelectedGenre);

        query = SortBy switch
        {
            "Дата запуска" => query.OrderByDescending(g => g.LastLaunchDate ?? DateTime.MinValue),
            "Количество запусков" => query.OrderByDescending(g => g.LaunchCount),
            "Жанр" => query.OrderBy(g => g.Genre).ThenBy(g => g.Name),
            _ => query.OrderBy(g => g.Name)
        };

        FilteredGames = new ObservableCollection<Game>(query);
    }

    private void OnAddGame()
    {
        var window = new AddEditGameWindow(null);
        window.Closed += (_, _) => LoadGames();
        window.Show();
    }

    private void OnEditGame(object? parameter)
    {
        var game = parameter as Game;
        if (game == null) return;
        
        var window = new AddEditGameWindow(game);
        window.Closed += (_, _) => LoadGames();
        window.Show();
    }

    private void OnDeleteGame(object? parameter)
    {
        var game = parameter as Game;
        if (game == null) return;
        
        Games.Remove(game);
        SaveGames();
        ApplyFilters();
    }

    private void OnLaunchGame(object? parameter)
    {
        var game = parameter as Game;
        if (game == null || string.IsNullOrEmpty(game.ExecutablePath)) return;
        if (!File.Exists(game.ExecutablePath)) return;

        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = game.ExecutablePath,
                UseShellExecute = true,
                WorkingDirectory = Path.GetDirectoryName(game.ExecutablePath)
            });

            game.LastLaunchDate = DateTime.Now;
            game.LaunchCount++;
            SaveGames();
            ApplyFilters();
        }
        catch { }
    }

    private void OnOpenDetails(object? parameter)
    {
        var game = parameter as Game;
        if (game == null) return;
        new GameDetailsWindow(game).Show();
    }
}