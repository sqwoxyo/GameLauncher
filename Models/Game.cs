using System;

namespace GameLauncher.Models;

public class Game
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Genre { get; set; } = string.Empty;
    public string ExecutablePath { get; set; } = string.Empty;
    public string ImagePath { get; set; } = string.Empty;
    public DateTime? LastLaunchDate { get; set; }
    public int LaunchCount { get; set; }
    public string Note { get; set; } = string.Empty;
}