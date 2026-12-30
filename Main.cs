using CustomAlbums.Managers;
using CustomAlbums.Patches;
using CustomAlbums.Utilities;
using HarmonyLib;
using Il2CppAssets.Scripts.Helpers;
using Il2CppAssets.Scripts.PeroTools.Platforms.Steam;
using Il2CppNewtonsoft.Json.Linq;
using MelonLoader;
using MelonLoader.Utils;
using System.Reflection;

namespace CustomAlbums;

public class Main : MelonMod
{
    public const string MelonName = "CustomAlbums";
    public const string MelonAuthor = "Two Fellas";
    public const string MelonVersion = "4.2.2";
    private static readonly Logger Logger = new("CustomAlbums");

    public override void OnInitializeMelon()
    {
        base.OnInitializeMelon();

        if (!Directory.Exists(AlbumManager.SearchPath)) Directory.CreateDirectory(AlbumManager.SearchPath);

        var cacheDir = Path.Combine(MelonEnvironment.UserDataDirectory, "CustomAlbums", "Cache");
        if (Directory.Exists(cacheDir)) Directory.Delete(cacheDir, true);

        // if not Android (presumably PC), hook into Steam's ISync module
        if (MelonUtils.CurrentPlatform != MelonPlatformAttribute.CompatiblePlatforms.ANDROID)
        {
            // separate method to avoid loading SteamSync on Android, which would cause an exception
            PatchSteamSync();
        }

        ModSettings.Register();
        AssetPatch.AttachHook();
        SavePatch.AttachHook();
        AlbumManager.LoadAlbums();
        SaveManager.LoadSaveFile();
        Logger.Msg("Initialized CustomAlbums!", false);
    }

    public override void OnLateInitializeMelon()
    {
        base.OnLateInitializeMelon();
        HotReloadManager.OnLateInitializeMelon();
    }

    public override void OnFixedUpdate()
    {
        base.OnFixedUpdate();
        HotReloadManager.FixedUpdate();
    }

    public override void OnDeinitializeMelon()
    {
        base.OnDeinitializeMelon();
        var cacheDir = Path.Combine(MelonEnvironment.UserDataDirectory, "CustomAlbums", "Cache");
        if (Directory.Exists(cacheDir)) Directory.Delete(cacheDir, true);
    }

    private void PatchSteamSync()
    {
        HarmonyInstance.Patch(
            typeof(SteamSync).GetMethod(nameof(SteamSync.SaveLocal)),
            AccessTools.Method(typeof(SavePatch.SaveLocalPatch), "Prefix").ToNewHarmonyMethod(),
            AccessTools.Method(typeof(SavePatch.SaveLocalPatch), "Postfix").ToNewHarmonyMethod());


        HarmonyInstance.Patch(
            typeof(SteamSync).GetMethod(nameof(SteamSync.LoadLocal)),
            null,
            AccessTools.Method(typeof(SavePatch.LoadLocalPatch), "Postfix").ToNewHarmonyMethod());
    }
}