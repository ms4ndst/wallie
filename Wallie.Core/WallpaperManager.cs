using Microsoft.Win32;
using System.Runtime.InteropServices;

namespace Wallie.Core;

/// <summary>
/// Windows wallpaper management.
/// </summary>
public static class WallpaperManager
{
    private const int SPI_SETDESKWALLPAPER = 0x0014;
    private const int SPIF_UPDATEINIFILE = 0x01;
    private const int SPIF_SENDCHANGE = 0x02;

    private static readonly string[] ImageExtensions = { ".jpg", ".jpeg", ".png", ".bmp", ".webp", ".tiff" };

    private static readonly Dictionary<string, (string Style, string Tile)> RegistryValues = new()
    {
        { "fill", ("10", "0") },
        { "fit", ("6", "0") },
        { "stretch", ("2", "0") },
        { "center", ("1", "0") },
        { "tile", ("1", "1") },
        { "span", ("22", "0") }
    };

    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern bool SystemParametersInfoW(
        int uAction,
        int uParam,
        string lpvParam,
        int fuWinIni
    );

    /// <summary>
    /// Set the Windows desktop wallpaper.
    /// </summary>
    /// <param name="imagePath">Absolute path to the image file</param>
    /// <param name="fitMode">Fit mode (fill, fit, stretch, center, tile, span)</param>
    public static void SetWallpaper(string imagePath, string fitMode = "fill")
    {
        if (!File.Exists(imagePath))
        {
            throw new FileNotFoundException("Wallpaper image not found", imagePath);
        }

        var (style, tile) = RegistryValues.GetValueOrDefault(fitMode, ("10", "0"));

        using var key = Registry.CurrentUser.OpenSubKey(@"Control Panel\Desktop", writable: true);
        if (key != null)
        {
            key.SetValue("WallpaperStyle", style, RegistryValueKind.String);
            key.SetValue("TileWallpaper", tile, RegistryValueKind.String);
        }

        SystemParametersInfoW(
            SPI_SETDESKWALLPAPER,
            0,
            imagePath,
            SPIF_UPDATEINIFILE | SPIF_SENDCHANGE
        );
    }

    /// <summary>
    /// Collect all image files from configured folders (recursive).
    /// </summary>
    public static List<string> CollectImages(List<string> folders)
    {
        var images = new List<string>();

        foreach (var folder in folders)
        {
            if (!Directory.Exists(folder))
                continue;

            try
            {
                var files = Directory.GetFiles(folder, "*.*", SearchOption.AllDirectories)
                    .Where(f => ImageExtensions.Contains(Path.GetExtension(f).ToLowerInvariant()))
                    .ToList();

                images.AddRange(files);
            }
            catch
            {
                // Skip folders with access issues
            }
        }

        return images;
    }

    /// <summary>
    /// Pick a random wallpaper from folders, excluding the last one.
    /// </summary>
    public static string? PickRandom(List<string> folders, string exclude = "")
    {
        var images = CollectImages(folders);
        if (images.Count == 0)
            return null;

        if (images.Count > 1 && !string.IsNullOrEmpty(exclude) && images.Contains(exclude))
        {
            images.Remove(exclude);
        }

        return images[Random.Shared.Next(images.Count)];
    }
}
