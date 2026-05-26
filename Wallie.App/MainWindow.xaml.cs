using System.Windows;
using System.Windows.Input;
using Wallie.Core;
using Wallie.App.Views;

namespace Wallie.App;

public partial class MainWindow : Window
{
    private WallieConfig _config;

    public MainWindow()
    {
        InitializeComponent();
        _config = ConfigManager.Load();
        Closing += (s, e) => OnClosing();
        
        // Ensure icon is visible
        if (TrayIcon != null)
        {
            TrayIcon.Visibility = Visibility.Visible;
        }
    }

    private void NextWallpaper_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var wallpaper = WallpaperManager.PickRandom(_config.Folders, _config.LastWallpaper);
            if (wallpaper == null)
            {
                System.Windows.MessageBox.Show(
                    "No wallpapers found. Please add folders in Settings.",
                    "Wallie",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information
                );
                return;
            }

            WallpaperManager.SetWallpaper(wallpaper, _config.FitMode);
            _config.LastWallpaper = wallpaper;
            ConfigManager.Save(_config);
        }
        catch (Exception ex)
        {
            System.Windows.MessageBox.Show($"Error setting wallpaper: {ex.Message}", "Wallie", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void Browse_Click(object sender, RoutedEventArgs e)
    {
        var browser = new BrowserWindow(_config);
        browser.Owner = this;
        if (browser.ShowDialog() == true)
        {
            // Config updated by browser
            _config = ConfigManager.Load();
        }
    }

    private void Settings_Click(object sender, RoutedEventArgs e)
    {
        var settings = new SettingsWindow(_config);
        settings.Owner = this;
        if (settings.ShowDialog() == true)
        {
            _config = ConfigManager.Load();
        }
    }

    private void Exit_Click(object sender, RoutedEventArgs e)
    {
        System.Windows.Application.Current.Shutdown();
    }

    private void TrayIcon_OnTrayMouseDoubleClick(object sender, RoutedEventArgs e)
    {
        NextWallpaper_Click(sender, e);
    }

    private void OnClosing()
    {
        TrayIcon?.Dispose();
    }
}
