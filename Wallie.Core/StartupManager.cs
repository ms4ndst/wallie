using Microsoft.Win32;
using Windows.ApplicationModel;

namespace Wallie.Core;

public static class StartupManager
{
    private const string StartupTaskId = "WallieStartup";
    private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string ValueName = "Wallie";

    public static bool IsEnabled()
    {
        if (IsPackaged())
        {
            var task = StartupTask.GetAsync(StartupTaskId).AsTask().GetAwaiter().GetResult();
            return task.State is StartupTaskState.Enabled or StartupTaskState.EnabledByPolicy;
        }

        using var key = Registry.CurrentUser.OpenSubKey(RunKey, writable: false);
        return key?.GetValue(ValueName) is string s && !string.IsNullOrEmpty(s);
    }

    public static void Set(bool enable)
    {
        if (IsPackaged())
        {
            var task = StartupTask.GetAsync(StartupTaskId).AsTask().GetAwaiter().GetResult();

            if (enable)
            {
                if (task.State == StartupTaskState.Disabled)
                {
                    _ = task.RequestEnableAsync().AsTask().GetAwaiter().GetResult();
                }
                // DisabledByUser / DisabledByPolicy: cannot re-enable in code;
                // user must toggle it in Settings → Apps → Startup.
            }
            else if (task.State is StartupTaskState.Enabled or StartupTaskState.EnabledByPolicy)
            {
                task.Disable();
            }
            return;
        }

        using var key = Registry.CurrentUser.OpenSubKey(RunKey, writable: true)
                        ?? Registry.CurrentUser.CreateSubKey(RunKey, writable: true)
                        ?? throw new InvalidOperationException($"Cannot open or create HKCU\\{RunKey}.");

        if (enable)
        {
            key.SetValue(ValueName, $"\"{GetExecutablePath()}\"");
        }
        else
        {
            key.DeleteValue(ValueName, throwOnMissingValue: false);
        }
    }

    private static bool IsPackaged()
    {
        try
        {
            _ = Package.Current.Id;
            return true;
        }
        catch (InvalidOperationException)
        {
            return false;
        }
    }

    private static string GetExecutablePath()
    {
        return Environment.ProcessPath
               ?? System.Reflection.Assembly.GetEntryAssembly()?.Location
               ?? "Wallie.exe";
    }
}
