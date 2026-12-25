using Microsoft.Win32;

namespace TaskbarUtil.Core;

/// <summary>
/// Clears the cached taskbar pin order so explorer rebuilds it.
/// </summary>
public static class TaskbarWriter
{
    const string TaskbandKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Explorer\Taskband";

    public static bool ClearTaskband(bool verbose = false)
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(TaskbandKeyPath, writable: true);
            if (key != null)
            {
                key.DeleteValue("Favorites", throwOnMissingValue: false);
                key.DeleteValue("FavoritesResolve", throwOnMissingValue: false);
                if (verbose)
                    Console.Error.WriteLine("  [taskbar] Cleared Favorites registry (will rebuild)");
            }
            return true;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"  Warning: Could not clear Taskband registry: {ex.Message}");
            Log.Error($"taskbar: could not clear Taskband registry: {ex.Message}");
            return false;
        }
    }
}
