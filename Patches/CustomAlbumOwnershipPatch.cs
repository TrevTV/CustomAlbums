using CustomAlbums.Managers;
using HarmonyLib;
using Il2CppAssets.Scripts.Database;
using Il2CppAssets.Scripts.Helpers;

namespace CustomAlbums.Patches;

/// <summary>
///     On mobile the game checks store ownership instead of the album's free flag. Each overload of
///     <c>IAPHelper.FastCheckUnlock</c> reports only the Custom Albums album as unlocked; every other album goes to the real check.
/// </summary>
internal class CustomAlbumOwnershipPatch
{
    private static bool Unlocked(ref Il2CppSystem.Boolean result)
    {
        result = true;
        return false;
    }

    [HarmonyPatch(typeof(IAPHelper), nameof(IAPHelper.FastCheckUnlock), typeof(MusicInfo))]
    internal class ByMusicInfo
    {
        private static bool Prefix(MusicInfo musicInfo, ref Il2CppSystem.Boolean __result)
        {
            var uid = musicInfo == null ? null : (string)musicInfo.uid;
            return uid == null || !uid.StartsWith($"{AlbumManager.Uid}-") || Unlocked(ref __result);
        }
    }

    [HarmonyPatch(typeof(IAPHelper), nameof(IAPHelper.FastCheckUnlock), typeof(Il2CppSystem.Int32))]
    internal class ByJsonIndex
    {
        private static bool Prefix(Il2CppSystem.Int32 albumJsonIndex, ref Il2CppSystem.Boolean __result)
            => (int)albumJsonIndex != AlbumManager.Uid + 1 || Unlocked(ref __result);
    }

    [HarmonyPatch(typeof(IAPHelper), nameof(IAPHelper.FastCheckUnlock), typeof(Il2CppSystem.String))]
    internal class ByAlbumUid
    {
        private static bool Prefix(Il2CppSystem.String albumUid, ref Il2CppSystem.Boolean __result)
            => (string)albumUid != AlbumManager.MusicPackage || Unlocked(ref __result);
    }

    [HarmonyPatch(typeof(IAPHelper), nameof(IAPHelper.FastCheckUnlock), typeof(DBConfigAlbums.AlbumsInfo))]
    internal class ByAlbum
    {
        private static bool Prefix(DBConfigAlbums.AlbumsInfo album, ref Il2CppSystem.Boolean __result)
            => album == null || (string)album.uid != AlbumManager.MusicPackage || Unlocked(ref __result);
    }
}