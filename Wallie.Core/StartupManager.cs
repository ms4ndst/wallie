using Microsoft.Win32;

namespace Wallie.Core;

/// <summary>
/// Manage the HKCU Run entry so Wallie launches with Windows.
/// </summary>
public static class StartupManager
{
    private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string ValueName = "Wallie";

    public static bool IsEnabled()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(RunKey, writable: false);
            var value = key?.GetValue(ValueName) as string;
            return !string.IsNullOrEmpty(value);
        }
        catch
        {
            return false;
        }
    }

    public static void Set(bool enable)
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(RunKey, writable: true)
                            ?? Registry.CurrentUser.CreateSubKey(RunKey, writable: true);

            if (enable)
            {
                var exe = GetExecutablePath();
                key.SetValue(ValueName, $"\"{exe}\"");
            }
            else
            {
                try { key.DeleteValue(ValueName, throwOnMissingValue: false); }
                catch { }
            }
        }
        catch
        {
            // Fail silently
        }
    }

    private static string GetExecutablePath()
    {
        var exe = Environment.ProcessPath;
        if (!string.IsNullOrEmpty(exe))
            return exe!;

        var loc = System.Reflection.Assembly.GetEntryAssembly()?.Location;
        return loc ?? "Wallie.exe";
    }
}
