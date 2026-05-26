using System.Windows;
using Wallie.Core;

namespace Wallie.App;

public partial class App : System.Windows.Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // Ensure single instance (optional)
        var currentProcess = System.Diagnostics.Process.GetCurrentProcess();
        var processes = System.Diagnostics.Process.GetProcessesByName(currentProcess.ProcessName);
        if (processes.Length > 1)
        {
            System.Windows.MessageBox.Show("Wallie is already running.", "Wallie", MessageBoxButton.OK, MessageBoxImage.Information);
            Shutdown();
            return;
        }

        // Sync startup state with registry on launch
        var config = ConfigManager.Load();
        var actualState = StartupManager.IsEnabled();
        if (config.StartWithWindows != actualState)
        {
            config.StartWithWindows = actualState;
            ConfigManager.Save(config);
        }

        // Ensure main window is created and shown (even though hidden)
        MainWindow = new MainWindow();
        MainWindow.Show();
    }
}
