using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using GameLauncher.Models;

namespace GameLauncher.Services;

public class GameStorageService
{
    private readonly string _filePath;

    public GameStorageService()
    {
        var appDataPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "GameLauncher");
        Directory.CreateDirectory(appDataPath);
        _filePath = Path.Combine(appDataPath, "games.json");
    }

    public List<Game> LoadGames()
    {
        if (!File.Exists(_filePath))
            return new List<Game>();

        var json = File.ReadAllText(_filePath);
        return JsonSerializer.Deserialize<List<Game>>(json) ?? new List<Game>();
    }

    public void SaveGames(List<Game> games)
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        var json = JsonSerializer.Serialize(games, options);
        File.WriteAllText(_filePath, json);
    }
}