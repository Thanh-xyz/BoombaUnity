using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEngine;

namespace BoomBa.Core
{
    [Serializable]
    public class SetAvatarEntry
    {
        public int id;
        public string name;
        public int characterId;
        public int imageId;
        public int hp;
        public int sHp;
        public int atk;
        public int sAtk;
        public int price;
        public int rank = 1;
        public int GetTotalHp(int lv = 1) => hp + Mathf.Max(0, (lv - 1) * sHp);
        public int GetTotalAtk(int lv = 1) => atk + Mathf.Max(0, (lv - 1) * sAtk);
    }

    [Serializable]
    public class SymbolEntry
    {
        public int id;
        public string name;
        public string des;
        public string effect;
        public int atk;
        public int hp;
    }

    [Serializable]
    public class StoneEntry
    {
        public int id;
        public int rank;
        public string name;
        public int hp;
        public int atk;
        public int GetPoint() => hp + atk;
    }

    public static class CosmeticBonusManager
    {
        private const string KeySkinId = "BoomBa_CosmeticSkinId";
        private const string KeySymbolId = "BoomBa_CosmeticSymbolId";
        private const string KeyStonePrefix = "BoomBa_CosmeticStone_";

        [Serializable] private class AvatarWrapper { public SetAvatarEntry[] items; }
        [Serializable] private class SymbolWrapper { public SymbolEntry[] symbol; }
        [Serializable] private class StoneWrapper { public StoneEntry[] items; }

        private static bool _loaded;
        private static readonly List<SetAvatarEntry> _skins = new List<SetAvatarEntry>();
        private static readonly List<SymbolEntry> _symbols = new List<SymbolEntry>();
        private static readonly List<StoneEntry> _stones = new List<StoneEntry>();

        public static void EnsureLoaded()
        {
            if (_loaded) return;
            _loaded = true;
            _skins.Clear(); _symbols.Clear(); _stones.Clear();

            string db = BoomBaAssetPaths.ResolveAssetDir("Database");

            string p1 = Path.Combine(db, "set_avatar.txt");
            if (File.Exists(p1))
            {
                try
                {
                    var w = JsonUtility.FromJson<AvatarWrapper>("{\"items\":" + Sanitize(File.ReadAllText(p1)) + "}");
                    if (w?.items != null) _skins.AddRange(w.items);
                }
                catch (Exception ex) { Debug.LogWarning($"[Cosmetic] set_avatar.txt: {ex.Message}"); }
            }

            string p2 = Path.Combine(db, "Symbol.txt");
            if (File.Exists(p2))
            {
                try
                {
                    var w = JsonUtility.FromJson<SymbolWrapper>(Sanitize(File.ReadAllText(p2)));
                    if (w?.symbol != null) _symbols.AddRange(w.symbol);
                }
                catch (Exception ex) { Debug.LogWarning($"[Cosmetic] Symbol.txt: {ex.Message}"); }
            }

            string p3 = Path.Combine(db, "stone.txt");
            if (File.Exists(p3))
            {
                try
                {
                    var w = JsonUtility.FromJson<StoneWrapper>("{\"items\":" + Sanitize(File.ReadAllText(p3)) + "}");
                    if (w?.items != null) _stones.AddRange(w.items);
                }
                catch (Exception ex) { Debug.LogWarning($"[Cosmetic] stone.txt: {ex.Message}"); }
            }
        }

        private static string Sanitize(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return "[]";
            if (raw[0] == '\uFEFF') raw = raw.Substring(1);
            return Regex.Replace(raw.Trim(), @"(:\s*)""(-?\d+)""", "$1$2");
        }

        public static IReadOnlyList<SetAvatarEntry> GetAllSkins() { EnsureLoaded(); return _skins; }
        public static IReadOnlyList<SymbolEntry> GetAllSymbols() { EnsureLoaded(); return _symbols; }
        public static IReadOnlyList<StoneEntry> GetAllStones() { EnsureLoaded(); return _stones; }

        public static int SelectedSkinId
        {
            get => PlayerPrefs.GetInt(KeySkinId, 0);
            set { PlayerPrefs.SetInt(KeySkinId, value); PlayerPrefs.Save(); }
        }

        public const int MaxCosmeticLevel = 50;

        public static int GetCosmeticLevel(int skinId)
        {
            if (skinId <= 0) return 1;
            return Mathf.Clamp(PlayerPrefs.GetInt($"BoomBa_CosmeticLv_{skinId}", 1), 1, MaxCosmeticLevel);
        }

        public static int GetCosmeticFragments(int skinId)
        {
            if (skinId <= 0) return 0;
            return Mathf.Max(0, PlayerPrefs.GetInt($"BoomBa_CosmeticFrag_{skinId}", 0));
        }

        public static int GetCosmeticUpgradeFragmentCost(int rank, int currentLevel)
        {
            int r = Mathf.Clamp(rank, 1, 5);
            int lv = Mathf.Clamp(currentLevel, 1, MaxCosmeticLevel);
            int baseCost = r * 10 + (lv - 1) * (r * 2);
            if (lv == 19) baseCost += r * 20; // milestone 19 -> 20 breakthrough
            return baseCost;
        }

        public static bool TryUpgradeCosmeticWithFragments(int skinId, int rank, out int newLevel, out string message)
        {
            int curLv = GetCosmeticLevel(skinId);
            newLevel = curLv;
            if (skinId <= 0)
            {
                message = "Trang phục không hợp lệ!";
                return false;
            }
            if (curLv >= MaxCosmeticLevel)
            {
                message = "Trang phục đã đạt cấp tối đa!";
                return false;
            }
            int req = GetCosmeticUpgradeFragmentCost(rank, curLv);
            int have = GetCosmeticFragments(skinId);
            if (have < req)
            {
                message = $"Cần {req} mảnh để nâng cấp (hiện có {have})!";
                return false;
            }
            newLevel = curLv + 1;
            PlayerPrefs.SetInt($"BoomBa_CosmeticFrag_{skinId}", have - req);
            PlayerPrefs.SetInt($"BoomBa_CosmeticLv_{skinId}", newLevel);
            PlayerPrefs.Save();
            message = $"Nâng cấp trang phục #{skinId} lên Lv.{newLevel} thành công!";
            return true;
        }

        public static int SelectedSymbolId
        {
            get => PlayerPrefs.GetInt(KeySymbolId, 0);
            set { PlayerPrefs.SetInt(KeySymbolId, value); PlayerPrefs.Save(); }
        }

        public static int GetEquippedStoneId(int slot) => PlayerPrefs.GetInt(KeyStonePrefix + slot, 0);
        public static void SetEquippedStoneId(int slot, int stoneId)
        {
            if (slot < 0 || slot >= 3) return;
            PlayerPrefs.SetInt(KeyStonePrefix + slot, stoneId);
            PlayerPrefs.Save();
        }

        public static SetAvatarEntry GetActiveSkin()
        {
            EnsureLoaded();
            int id = SelectedSkinId;
            int activeHero = GameSessionConfig.SelectedHeroId;
            for (int i = 0; i < _skins.Count; i++)
            {
                if (_skins[i].id == id)
                    return _skins[i].characterId == activeHero ? _skins[i] : null;
            }
            return null;
        }

        public static SymbolEntry GetActiveSymbol()
        {
            EnsureLoaded();
            int id = SelectedSymbolId;
            for (int i = 0; i < _symbols.Count; i++) if (_symbols[i].id == id) return _symbols[i];
            return null;
        }

        public static StoneEntry GetStoneById(int id)
        {
            EnsureLoaded();
            for (int i = 0; i < _stones.Count; i++) if (_stones[i].id == id) return _stones[i];
            return null;
        }

        public static string ActiveSymbolName => GetActiveSymbol() != null ? GetActiveSymbol().name : "";

        public static int GetTotalCosmeticHp()
        {
            EnsureLoaded();
            int total = 0;
            var skin = GetActiveSkin();
            if (skin != null)
            {
                int skinLv = Mathf.Max(1, PlayerPrefs.GetInt($"BoomBa_SkinLv_{skin.id}", 1));
                total += skin.GetTotalHp(skinLv);
            }
            var sym = GetActiveSymbol();
            if (sym != null) total += sym.hp;
            for (int i = 0; i < 3; i++)
            {
                var st = GetStoneById(GetEquippedStoneId(i));
                if (st != null) total += st.hp;
            }
            return total;
        }

        public static int GetTotalCosmeticAtk()
        {
            EnsureLoaded();
            int total = 0;
            var skin = GetActiveSkin();
            if (skin != null)
            {
                int skinLv = Mathf.Max(1, PlayerPrefs.GetInt($"BoomBa_SkinLv_{skin.id}", 1));
                total += skin.GetTotalAtk(skinLv);
            }
            var sym = GetActiveSymbol();
            if (sym != null) total += sym.atk;
            for (int i = 0; i < 3; i++)
            {
                var st = GetStoneById(GetEquippedStoneId(i));
                if (st != null) total += st.atk;
            }
            return total;
        }
    }
}
