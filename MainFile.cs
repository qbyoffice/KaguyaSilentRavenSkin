using Godot.Bridge;
using HarmonyLib;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Modding;
using Sts2Logger = MegaCrit.Sts2.Core.Logging.Logger;

namespace KaguyaSilentRavenSkin;

// A Node here would register res://MainFile.cs globally and collide with other mods.
[ModInitializer(nameof(Initialize))]
public static class MainFile
{
    public const string ModId = "KaguyaSilentRavenSkin";
    public static Sts2Logger Logger { get; } = new(ModId, LogType.Generic);

    public static void Initialize()
    {
        Core.Startup.StartupReminderSettings.MigrateLegacySettings();
        ScriptManagerBridge.LookupScriptsInAssembly(typeof(MainFile).Assembly);
        Harmony harmony = new(ModId);
        harmony.PatchAll();
    }
}
