using CustomAlbums.Data;
using CustomAlbums.Managers;
using HarmonyLib;
using Il2Cpp;
using Il2CppAssets.Scripts.Database;
using UnityEngine;
using Logger = CustomAlbums.Utilities.Logger;

namespace CustomAlbums.Patches;

internal class PackPatch
{
    private static readonly Logger Logger = new(nameof(PackPatch));

    [HarmonyPatch(typeof(LongSongNameController), nameof(LongSongNameController.Refresh), typeof(Il2CppSystem.String),
        typeof(Il2CppSystem.Boolean), typeof(Il2CppSystem.Single))]
    internal class RefreshPatch
    {
        private static void SetColor(string colorHex, LongSongNameController instance)
        {
            var fixedColor = ColorUtility.TryParseHtmlString(colorHex, out var color) ? color : Color.white;
            if (instance.m_MidSimpleName != null) instance.m_MidSimpleName.color = fixedColor;
            if (instance.m_TxtBackupName != null) instance.m_TxtBackupName.color = fixedColor;
            if (instance.m_TxtSimpleName != null) instance.m_TxtSimpleName.color = fixedColor;
        }

        private static void Prefix(ref Il2CppSystem.String text, ref Pack __state)
        {
            string currentUid = DataHelper.selectedMusicUid;
            if (currentUid == null || !currentUid.StartsWith($"{AlbumManager.Uid}-") ||
                (string)text != AlbumManager.GetCustomAlbumsTitle()) return;

            __state = PackManager.GetPackFromUid(currentUid);
            if (__state?.Title != null) text = __state.Title;
        }

        private static void Postfix(ref Pack __state, LongSongNameController __instance)
        {
            if (__instance == null) return;
            SetColor(__state?.TitleColorHex, __instance);
        }
    }
}