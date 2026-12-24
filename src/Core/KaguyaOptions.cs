using Godot;
using KaguyaSilentRavenSkin.Core.Startup;

// Optional KaguyaLib entry point. The skin also runs without the library.
public static class KaguyaOptions
{
    public static int ReadMode()
    {
        HeadVisibilityBus.EnsureInitialized();
        return (int)HeadVisibilityBus.CurrentMode;
    }

    public static void WriteMode(int index)
    {
        if (index is < 0 or > 3) throw new ArgumentOutOfRangeException(nameof(index));
        var mode = (CharacterMode)index;
        StartupReminderSettings.SaveMode(
            ProjectSettings.GlobalizePath(StartupReminderSettings.SaveDirectory), mode);
        HeadVisibilityBus.EnsureInitialized();
        HeadVisibilityBus.SetMode(mode);
        ((SceneTree)Engine.GetMainLoop()).CallGroup("kaguya_mode_selectors", "reload_saved_mode");
    }
}
