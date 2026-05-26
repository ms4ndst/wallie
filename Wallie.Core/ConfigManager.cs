using System.Text.Json;
using System.Text.Json.Serialization;

namespace Wallie.Core;

/// <summary>
/// Wallpaper configuration model.
/// </summary>
public class WallieConfig
{
    [JsonPropertyName("folders")]
    public List<string> Folders { get; set; } = new();

    [JsonPropertyName("fit_mode")]
    public string FitMode { get; set; } = "fill";

    [JsonPropertyName("last_wallpaper")]
    public string LastWallpaper { get; set; } = string.Empty;

    [JsonPropertyName("start_with_windows")]
    public bool StartWithWindows { get; set; } = false;
}

/// <summary>
/// Manages configuration persistence.
/// </summary>
public static class ConfigManager
{
    private static readonly string ConfigPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "Wallie",
        "config.json"
    );

    public static readonly string[] FitModes = { "fill", "fit", "stretch", "center", "tile", "span" };

    public static readonly Dictionary<string, string> FitModeLabels = new()
    {
        { "fill", "Fill" },
        { "fit", "Fit" },
        { "stretch", "Stretch" },
        { "center", "Center" },
        { "tile", "Tile" },
        { "span", "Span" }
    };

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    /// <summary>
    /// Load configuration from disk, or return default.
    /// </summary>
    public static WallieConfig Load()
    {
        if (!File.Exists(ConfigPath))
        {
            return new WallieConfig();
        }

        try
        {
            var json = File.ReadAllText(ConfigPath);
            return JsonSerializer.Deserialize<WallieConfig>(json, JsonOptions) ?? new WallieConfig();
        }
        catch
        {
            return new WallieConfig();
        }
    }

    /// <summary>
    /// Save configuration to disk.
    /// </summary>
    public static void Save(WallieConfig config)
    {
        try
        {
            // Ensure directory exists
            var directory = Path.GetDirectoryName(ConfigPath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var json = JsonSerializer.Serialize(config, JsonOptions);
            File.WriteAllText(ConfigPath, json);
        }
        catch
        {
            // Silent fail for now
        }
    }
}
