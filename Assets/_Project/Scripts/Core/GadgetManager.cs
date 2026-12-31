using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEngine;

namespace BoomBa.Core
{
    [Serializable]
    public class GadgetDbEntry
    {
        public int id;
        public string name;
        public int rank = 1;
        public int hp;
        public int shp;
        public int atk;
        public int sAtk;

        public int GetHp(int lv) => hp + Mathf.Max(0, (lv - 1) * shp);
        public int GetAtk(int lv) => atk + Mathf.Max(0, (lv - 1) * sAtk);
    }

    [Serializable]
    public class UnlockGadgetEntry
    {
        public int slot;
        public int unlock;
    }

    public static class GadgetManager
    {
        private const string KeySlotPrefix = "BoomBa_GadgetSlot_";
        private const string KeyLvPrefix = "BoomBa_GadgetLv_";
        public const int MaxGadgetLevel = 500;

        [Serializable] private class GadgetWrapper { public GadgetDbEntry[] items; }
        [Serializable] private class UnlockWrapper { public UnlockGadgetEntry[] items; }

        private static bool _loaded;
        private static readonly List<GadgetDbEntry> _gadgets = new List<GadgetDbEntry>();
        private static readonly int[] _unlockLevels = { 1, 5, 10, 20, 30, 40 };

        public static GadgetDbEntry GetGadgetDb(int id)
        {
            EnsureLoaded();
            for (int i = 0; i < _gadgets.Count; i++)
                if (_gadgets[i].id == id) return _gadgets[i];
            return null;
        }

        public static void EnsureLoaded()
        {
            if (_loaded) return;
            _loaded = true;
            _gadgets.Clear();

            string gPath = BoomBaAssetPaths.ResolveAssetPath("Database", "item_gadget.txt");
            if (File.Exists(gPath))
            {
                try
                {
                    string raw = Sanitize(File.ReadAllText(gPath));
                    var w = JsonUtility.FromJson<GadgetWrapper>("{\"items\":" + raw + "}");
                    if (w != null && w.items != null) _gadgets.AddRange(w.items);
                }
                catch (Exception ex) { Debug.LogWarning($"[GadgetManager] item_gadget.txt error: {ex.Message}"); }
            }

            string uPath = BoomBaAssetPaths.ResolveAssetPath("Database", "unlock_gadget.json");
            if (File.Exists(uPath))
            {
                try
                {
                    string raw = Sanitize(File.ReadAllText(uPath));
                    var w = JsonUtility.FromJson<UnlockWrapper>("{\"items\":" + raw + "}");
                    if (w != null && w.items != null)
                    {
                        foreach (var e in w.items)
                        {
                            if (e.slot >= 1 && e.slot <= 6) _unlockLevels[e.slot - 1] = e.unlock;
                        }
                    }
                }
                catch (Exception ex) { Debug.LogWarning($"[GadgetManager] unlock_gadget.json error: {ex.Message}"); }
            }
        }

        private static string Sanitize(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return "[]";
            if (raw[0] == '\uFEFF') raw = raw.Substring(1);
            // Fix original APK typos in item_gadget.txt lines 23 & 24 (missing closing quote before ,"rank")
            raw = Regex.Replace(raw, @"([^""]),""rank""", "$1\",\"rank\"");
            return Regex.Replace(raw.Trim(), @"(:\s*)""(-?\d+)""", "$1$2");
        }

        public static IReadOnlyList<GadgetDbEntry> GetAllGadgets() { EnsureLoaded(); return _gadgets; }

        public static GadgetDbEntry GetGadgetById(int id)
        {
            EnsureLoaded();
            for (int i = 0; i < _gadgets.Count; i++)
                if (_gadgets[i].id == id) return _gadgets[i];
            return null;
        }

        public static int GetSlotUnlockLevel(int slotIndex)
        {
            EnsureLoaded();
            return (slotIndex >= 0 && slotIndex < 6) ? _unlockLevels[slotIndex] : 40;
        }

        public static bool IsSlotUnlocked(int slotIndex)
        {
            return PlayerEconomy.UserLevel >= GetSlotUnlockLevel(slotIndex);
        }

        public static int GetEquippedGadgetId(int slotIndex)
        {
            if (slotIndex < 0 || slotIndex >= 6) return 0;
            return PlayerPrefs.GetInt(KeySlotPrefix + slotIndex, 0);
        }

        public static bool EquipGadget(int slotIndex, int gadgetId)
        {
            if (slotIndex < 0 || slotIndex >= 6 || !IsSlotUnlocked(slotIndex)) return false;
            if (gadgetId > 0)
            {
                for (int s = 0; s < 6; s++)
                {
                    if (s != slotIndex && GetEquippedGadgetId(s) == gadgetId)
                        PlayerPrefs.SetInt(KeySlotPrefix + s, 0);
                }
            }
            PlayerPrefs.SetInt(KeySlotPrefix + slotIndex, gadgetId);
            PlayerPrefs.Save();
            return true;
        }

        public static void UnequipSlot(int slotIndex)
        {
            if (slotIndex < 0 || slotIndex >= 6) return;
            PlayerPrefs.SetInt(KeySlotPrefix + slotIndex, 0);
            PlayerPrefs.Save();
        }

        public static int GetGadgetLevel(int gadgetId)
        {
            return Mathf.Max(1, PlayerPrefs.GetInt(KeyLvPrefix + gadgetId, 1));
        }

        /// <summary>Original formula: upgradeGold = nextLvl * rank * 2500</summary>
        public static int GetUpgradeCost(int gadgetId)
        {
            var g = GetGadgetById(gadgetId);
            int rank = g != null ? Mathf.Max(1, g.rank) : 1;
            int nextLv = GetGadgetLevel(gadgetId) + 1;
            return nextLv * rank * 2500;
        }

        public static bool TryUpgradeGadget(int gadgetId, out int newLevel, out int cost)
        {
            int cur = GetGadgetLevel(gadgetId);
            if (cur >= MaxGadgetLevel)
            {
                newLevel = cur;
                cost = 0;
                return false;
            }
            newLevel = cur + 1;
            cost = GetUpgradeCost(gadgetId);
            if (!PlayerEconomy.TrySpendGold(cost)) { newLevel = cur; return false; }
            PlayerPrefs.SetInt(KeyLvPrefix + gadgetId, newLevel);
            PlayerPrefs.Save();
            return true;
        }

        public static int GetTotalBonusHp()
        {
            EnsureLoaded();
            int total = 0;
            for (int i = 0; i < 6; i++)
            {
                if (!IsSlotUnlocked(i)) continue;
                int id = GetEquippedGadgetId(i);
                var g = GetGadgetById(id);
                if (g != null) total += g.GetHp(GetGadgetLevel(id));
            }
            return total;
        }

        public static int GetTotalBonusAtk()
        {
            EnsureLoaded();
            int total = 0;
            for (int i = 0; i < 6; i++)
            {
                if (!IsSlotUnlocked(i)) continue;
                int id = GetEquippedGadgetId(i);
                var g = GetGadgetById(id);
                if (g != null) total += g.GetAtk(GetGadgetLevel(id));
            }
            return total;
        }
    }
}
