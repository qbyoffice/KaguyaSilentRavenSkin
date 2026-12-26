using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace KaguyaSilentRavenSkin.Core.Startup;

internal static class StartupReminderSettings
{
    internal const string SaveDirectory = "user://kaguya.config/kaguya.lib/KaguyaSilentRavenSkin";
    internal const string ModePath = SaveDirectory + "/kaguyaMode.json";

    internal static void MigrateLegacySettings()
    {
        // Only read these old locations. All new files go under SaveDirectory.
        MigrateFrom("user://kaguya.config/Kaguya.lib/KaguyaSilentRavenSkin");
        MigrateFrom("user://kaguya.config/Kaguya.skin/KaguyaSilentRavenSkin");
        MigrateFrom("user://kaguya.config/kaguya.skin/KaguyaSilentRavenSkin");
        MigrateFrom("user://Kugaya.skin/KaguyaSilentRavenSkin");
    }

    private static void MigrateFrom(string sourceDirectory)
    {
        var old = Godot.ProjectSettings.GlobalizePath(sourceDirectory);
        if (!Directory.Exists(old)) return;
        var directory = Godot.ProjectSettings.GlobalizePath(SaveDirectory);
        foreach (var name in new[] { "kaguyaMode.json", "layout.json", "startupReminder.json" })
        {
            var source = Path.Combine(old, name);
            var target = Path.Combine(directory, name);
            if (!File.Exists(source) || File.Exists(target)) continue;
            try
            {
                Directory.CreateDirectory(directory);
                File.Copy(source, target, overwrite: false);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                Godot.GD.PushWarning($"[KaguyaSilentRavenSkin] {name}: {ex.Message}");
            }
        }
    }

    internal static bool IsDisabled(string directory)
    {
        var data = ReadObject(Path.Combine(directory, "startupReminder.json"));
        return data["do_not_remind"]?.GetValue<bool>() == true;
    }

    internal static void Disable(string directory)
    {
        string path = Path.Combine(directory, "startupReminder.json");
        var data = ReadObject(path);
        data["version"] = 1;
        data["do_not_remind"] = true;
        WriteObject(path, data);
    }

    internal static void SwitchToLive(string directory) => SaveMode(directory, CharacterMode.Live);

    internal static void SaveMode(string directory, CharacterMode mode)
    {
        string path = Path.Combine(directory, "kaguyaMode.json");
        var data = ReadObject(path);
        data["version"] = 2;
        data["mode"] = (int)mode;
        data["hide_mask"] = mode is CharacterMode.LiveCat or CharacterMode.NsfwCat;
        data["hide_anquanku"] = mode is CharacterMode.Nsfw or CharacterMode.NsfwCat;
        WriteObject(path, data);
    }

    private static JsonObject ReadObject(string path)
    {
        if (!File.Exists(path)) return new JsonObject();
        return JsonNode.Parse(File.ReadAllText(path)) as JsonObject
            ?? throw new JsonException($"[KaguyaSilentRavenSkin]配置根节点必须是 JSON 对象：{path}");
    }

    private static void WriteObject(string path, JsonObject data)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        string temporary = path + ".startup.tmp";
        try
        {
            File.WriteAllText(temporary, data.ToJsonString(new JsonSerializerOptions { WriteIndented = true }));
            if (File.Exists(path)) File.Replace(temporary, path, null);
            else File.Move(temporary, path);
        }
        finally
        {
            if (File.Exists(temporary)) File.Delete(temporary);
        }
    }
}
