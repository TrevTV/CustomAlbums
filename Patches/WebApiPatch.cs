using CustomAlbums.Managers;
using CustomAlbums.Utilities;
using HarmonyLib;
using Il2CppAccount;
using Il2CppAssets.Scripts.Database;
using System.Reflection;

namespace CustomAlbums.Patches;

internal class WebApiPatch
{
    /// <summary>
    ///     Patches the SendToUrl method to not attempt to send stats or high scores of custom charts to the official server.
    /// </summary>
    [HarmonyPatch]
    internal class SendToUrlPatch
    {
        private static readonly Logger Logger = new("WebApiPatch");

        private static MethodBase TargetMethod() =>
            Il2CppExtensions.GetGeneratedMethod(typeof(GameAccountSystem), nameof(GameAccountSystem.SendToUrl));

        private static bool Prefix(Il2CppSystem.String url, Il2CppSystem.String method,
            Il2CppSystem.Collections.Generic.Dictionary<Il2CppSystem.String, Il2CppSystem.IObject> datas)
        {
            switch ((string)url)
            {
                case "statistics/pc-play-statistics-feedback":
                    if (datas.get_Item("music_uid").ToString().StartsWith($"{AlbumManager.Uid}"))
                    {
                        Logger.Msg("Blocked play feedback upload: " + datas.get_Item("music_uid").ToString());
                        return false;
                    }

                    break;
                case "musedash/v2/pcleaderboard/high-score":
                    if (GlobalDataBase.dbBattleStage.musicUid.StartsWith($"{AlbumManager.Uid}"))
                    {
                        Logger.Msg("Blocked high score upload v2: " + GlobalDataBase.dbBattleStage.musicUid);
                        return false;
                    }

                    break;
                case "musedash/v3/pcleaderboard/high-score":
                    if (GlobalDataBase.dbBattleStage.musicUid.StartsWith($"{AlbumManager.Uid}"))
                    {
                        Logger.Msg("Blocked high score upload v3: " + GlobalDataBase.dbBattleStage.musicUid);
                        return false;
                    }

                    break;
            }

            return true;
        }
    }
}