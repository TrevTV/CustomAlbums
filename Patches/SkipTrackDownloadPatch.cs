using System.Reflection;
using CustomAlbums.Managers;
using HarmonyLib;
using Il2CppAssets.Scripts.Database;

namespace CustomAlbums.Patches;

/// <summary>
///     On mobile the game checks Addressables for a song's download before starting it. Custom charts aren't in
///     Addressables, so the check throws and the song never starts. Skip it and run the start callback directly.
/// </summary>
[HarmonyPatch]
internal class SkipTrackDownloadPatch
{
    // Looked up by name because this type doesn't exist in every build of the game
    private static readonly Type BridgeType =
        Type.GetType("Il2CppHotfixSystem.Bridge.HotfixBridgeManager, Assembly-CSharp");

    private static bool Prepare() => BridgeType != null;

    private static MethodBase TargetMethod() => AccessTools.Method(BridgeType, "StartSingleTrackDownloadAsync");

    private static bool Prefix(MusicInfo musicInfo, Il2CppSystem.Action onComplete)
    {
        var uid = musicInfo?.uid;
        if (uid == null || !uid.StartsWith($"{AlbumManager.Uid}-")) return true;

        onComplete?.Invoke();
        return false;
    }
}