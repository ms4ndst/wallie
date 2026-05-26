using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;
using Wallie.Core;

namespace Wallie.App.Views;

public partial class BrowserWindow : Window
{
    private readonly WallieConfig _config;
    private readonly List<string> _images = new();
    private string? _selectedImage;

    private static readonly string[] ImageExtensions = { ".jpg", ".jpeg", ".png", ".bmp", ".webp", ".tiff" };

    public BrowserWindow(WallieConfig config)
    {
        InitializeComponent();
        _config = config;
        LoadFolders();
    }

    private void LoadFolders()
    {
        FolderComboBox.ItemsSource = _config.Folders;
        if (_config.Folders.Count > 0)
        {
            FolderComboBox.SelectedIndex = 0;
        }
    }

    private void FolderComboBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        var folder = FolderComboBox.SelectedItem?.ToString();
        if (string.IsNullOrEmpty(folder) || !Directory.Exists(folder))
            return;

        LoadImages(folder);
    }

    private void LoadImages(string folder)
    {
        ImageListBox.Items.Clear();
        _images.Clear();

        try
        {
            var folderPath = new DirectoryInfo(folder);
            var files = Directory.GetFiles(folder, "*.*", SearchOption.AllDirectories)
                .Where(f => ImageExtensions.Contains(Path.GetExtension(f).ToLowerInvariant()))
                .OrderBy(f => f)
                .ToList();

            foreach (var file in files)
            {
                _images.Add(file);
                var relativePath = Path.GetRelativePath(folder, file);
                ImageListBox.Items.Add(relativePath);
            }
        }
        catch
        {
            // Ignore errors
        }
    }

    private void ImageListBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        if (ImageListBox.SelectedIndex < 0 || ImageListBox.SelectedIndex >= _images.Count)
            return;

        _selectedImage = _images[ImageListBox.SelectedIndex];
        ShowPreview(_selectedImage);
    }

    private void ShowPreview(string imagePath)
    {
        try
        {
            var bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.UriSource = new Uri(imagePath);
            bitmap.DecodePixelWidth = 800; // Limit size for performance
            bitmap.EndInit();

            PreviewImage.Source = bitmap;
            PreviewText.Visibility = Visibility.Collapsed;
        }
        catch
        {
            PreviewImage.Source = null;
            PreviewText.Text = "Could not load image";
            PreviewText.Visibility = Visibility.Visible;
        }
    }

    private void ApplyWallpaper_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrEmpty(_selectedImage))
        {
            System.Windows.MessageBox.Show("Please select an image first.", "Wallie", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        try
        {
            WallpaperManager.SetWallpaper(_selectedImage, _config.FitMode);
            _config.LastWallpaper = _selectedImage;
            ConfigManager.Save(_config);

            DialogResult = true;
            Close();
        }
        catch (Exception ex)
        {
            System.Windows.MessageBox.Show($"Error applying wallpaper: {ex.Message}", "Wallie", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
