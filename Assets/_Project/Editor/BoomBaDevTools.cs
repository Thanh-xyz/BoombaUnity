using UnityEditor;
using UnityEngine;
using BoomBa.UI;

namespace BoomBa.Editor
{
    /// <summary>
    /// Dev-only menu toggles kept separate from default player/APK parity behavior.
    /// </summary>
    public static class BoomBaDevTools
    {
        private const string MenuPath = "Tools/BoomBa Dev/Unlock All Items (Dev Mode)";

        [MenuItem(MenuPath)]
        private static void ToggleUnlockAll()
        {
            bool next = !EquipPanelController.UnlockAllForTesting;
            EquipPanelController.UnlockAllForTesting = next;
            Debug.Log($"[BoomBaDevTools] UnlockAllForTesting = {next}");
        }

        [MenuItem(MenuPath, true)]
        private static bool ToggleUnlockAllValidate()
        {
            Menu.SetChecked(MenuPath, EquipPanelController.UnlockAllForTesting);
            return true;
        }
    }
}
