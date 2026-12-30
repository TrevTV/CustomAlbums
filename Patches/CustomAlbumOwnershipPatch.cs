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
    private static bool Unlocked(ref bool result)
    {
        result = true;
        return false;
    }

    [HarmonyPatch(typeof(IAPHelper), nameof(IAPHelper.FastCheckUnlock), typeof(MusicInfo))]
    internal class ByMusicInfo
    {
        private static bool Prefix(MusicInfo musicInfo, ref bool __result)
        {
            var uid = musicInfo == null ? null : (string)musicInfo.uid;
            return uid == null || !uid.StartsWith($"{AlbumManager.Uid}-") || Unlocked(ref __result);
        }
    }

    [HarmonyPatch(typeof(IAPHelper), nameof(IAPHelper.FastCheckUnlock), typeof(int))]
    internal class ByJsonIndex
    {
        private static bool Prefix(int albumJsonIndex, ref bool __result)
            => albumJsonIndex != AlbumManager.Uid + 1 || Unlocked(ref __result);
    }

    [HarmonyPatch(typeof(IAPHelper), nameof(IAPHelper.FastCheckUnlock), typeof(string))]
    internal class ByAlbumUid
    {
        private static bool Prefix(string albumUid, ref bool __result)
            => albumUid != AlbumManager.MusicPackage || Unlocked(ref __result);
    }

    [HarmonyPatch(typeof(IAPHelper), nameof(IAPHelper.FastCheckUnlock), typeof(DBConfigAlbums.AlbumsInfo))]
    internal class ByAlbum
    {
        private static bool Prefix(DBConfigAlbums.AlbumsInfo album, ref bool __result)
            => album == null || album.uid != AlbumManager.MusicPackage || Unlocked(ref __result);
    }
}