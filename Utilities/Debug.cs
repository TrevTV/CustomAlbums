using HarmonyLib;

namespace CustomAlbums.Utilities;

internal class Debug
{
    // Il2CppDetourMethodPatcher became Il2CppInteropDetour in Il2CppInterop v2
    [HarmonyPatch("Il2CppInterop.HarmonySupport.Il2CppInteropDetour", "ReportException")]
    internal static class Il2CppDetourMethodPatcherPatch
    {
        private static readonly Logger Logger = new(nameof(Il2CppDetourMethodPatcherPatch));

        private static bool Prepare() =>
            AccessTools.Method("Il2CppInterop.HarmonySupport.Il2CppInteropDetour:ReportException") != null;

        private static bool Prefix(Exception ex)
        {
            Logger.Msg("During invoking native->managed trampoline: " + ex);
            return false;
        }
    }
}