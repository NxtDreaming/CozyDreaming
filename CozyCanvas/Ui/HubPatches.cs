using UI;
using HarmonyLib;

namespace CozyCanvas.Ui
{
    [HarmonyPatch(typeof(PlayerHubUIController), nameof(PlayerHubUIController.ShowDefault), new System.Type[0])]
    internal static class HubShowPatch
    {
        private static void Postfix(PlayerHubUIController __instance) => UIElements.EnsureBuilt(__instance);
    }

    [HarmonyPatch(typeof(PlayerHubUIController), nameof(PlayerHubUIController.SelectMainTab), typeof(PlayerHubTabType))]
    internal static class HubSelectPatch
    {
        private static void Prefix() => UIElements.Close();
    }

    [HarmonyPatch(typeof(PlayerHubUIController), "UpdatePageTitle", typeof(PlayerHubTabType))]
    internal static class HubTitlePatch
    {
        private static void Postfix() => UIElements.ApplyTitle();
    }

    [HarmonyPatch(typeof(PlayerHubMainTabRoot), nameof(PlayerHubMainTabRoot.SetSelected), typeof(PlayerHubTabType))]
    internal static class HubTabVisualPatch
    {
        private static void Postfix(PlayerHubMainTabRoot __instance) => UIElements.RefreshTabs(__instance);
    }

    [HarmonyPatch(typeof(PlayerHubUIController), "FinishHide")]
    internal static class HubHidePatch
    {
        private static void Postfix() => UIElements.Close();
    }
}
