using System.Windows;
using Wallie.Core;
using WinForms = System.Windows.Forms;

namespace Wallie.App.Views;

public partial class SettingsWindow : Window
{
    private readonly WallieConfig _config;

    public SettingsWindow(WallieConfig config)
    {
        InitializeComponent();
        _config = config;
        LoadConfig();
    }

    private void LoadConfig()
    {
        FolderListBox.Items.Clear();
        foreach (var folder in _config.Folders)
        {
            FolderListBox.Items.Add(folder);
        }

        FitModeComboBox.ItemsSource = ConfigManager.FitModeLabels.Values;
        var currentLabel = ConfigManager.FitModeLabels.GetValueOrDefault(_config.FitMode, "Fill");
        FitModeComboBox.SelectedItem = currentLabel;

        StartWithWindowsCheckBox.IsChecked = _config.StartWithWindows;
    }

    private void AddFolder_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new WinForms.FolderBrowserDialog
        {
            Description = "Select Wallpaper Folder",
            ShowNewFolderButton = true
        };

        if (dialog.ShowDialog() == WinForms.DialogResult.OK)
        {
            var path = dialog.SelectedPath;
            if (!FolderListBox.Items.Contains(path))
            {
                FolderListBox.Items.Add(path);
            }
        }
    }

    private void RemoveFolder_Click(object sender, RoutedEventArgs e)
    {
        if (FolderListBox.SelectedItem != null)
        {
            FolderListBox.Items.Remove(FolderListBox.SelectedItem);
        }
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        _config.Folders.Clear();
        foreach (var item in FolderListBox.Items)
        {
            _config.Folders.Add(item.ToString()!);
        }

        var selectedLabel = FitModeComboBox.SelectedItem?.ToString() ?? "Fill";
        var fitMode = ConfigManager.FitModeLabels.FirstOrDefault(x => x.Value == selectedLabel).Key ?? "fill";
        _config.FitMode = fitMode;

        _config.StartWithWindows = StartWithWindowsCheckBox.IsChecked ?? false;
        StartupManager.Set(_config.StartWithWindows);

        ConfigManager.Save(_config);
        DialogResult = true;
        Close();
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
