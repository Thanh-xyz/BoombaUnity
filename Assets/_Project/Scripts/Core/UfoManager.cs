using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEngine;

namespace BoomBa.Core
{
    [Serializable]
    public class UfoDbEntry
    {
        public int id;
        public string name;
        public string des;
        public string effect;
        public int atk;
        public int hp;
        public string require;
        public int price;

        public int EffectiveHp(int lv) => (hp > 0 ? hp : 20) + Mathf.Max(0, lv - 1) * 25;
        public int EffectiveAtk(int lv) => (atk > 0 ? atk : 20) + Mathf.Max(0, lv - 1) * 25;
    }

    public static class UfoManager
    {
        private const string KeySelectedUfo = "BoomBa_SelectedUfoId";
        private const string KeyUfoOwnedPrefix = "BoomBa_UfoOwned_";
        private const string KeyUfoLvPrefix = "BoomBa_UfoLv_";
        private const string KeyUfoExpPrefix = "BoomBa_UfoExp_";
        public const int MaxUfoLevel = 30;
        public const int MaxUfoStatPoints = 200000;
        private const string KeyUfoHpPointsPrefix = "BoomBa_UfoHpPts_";
        private const string KeyUfoAtkPointsPrefix = "BoomBa_UfoAtkPts_";
        private const string KeyBattleSlotPrefix = "BoomBa_BattleItemSlot_";
        private const string KeyConsumeQtyPrefix = "BoomBa_ConsumeQty_";

        [Serializable] private class UfoWrapper { public UfoDbEntry[] items; }

        private static bool _loaded;
        private static readonly List<UfoDbEntry> _ufos = new List<UfoDbEntry>();

        public static void EnsureLoaded()
        {
            if (_loaded) return;
            _loaded = true;
            _ufos.Clear();

            string path = BoomBaAssetPaths.ResolveAssetPath("Database", "Ufo.txt");
            if (File.Exists(path))
            {
                try
                {
                    string raw = File.ReadAllText(path);
                    if (!string.IsNullOrEmpty(raw) && raw[0] == '\uFEFF') raw = raw.Substring(1);
                    raw = Regex.Replace(raw.Trim(), @"(:\s*)""(-?\d+)""", "$1$2");
                    var w = JsonUtility.FromJson<UfoWrapper>("{\"items\":" + raw + "}");
                    if (w?.items != null) _ufos.AddRange(w.items);
                }
                catch (Exception ex) { Debug.LogWarning($"[UfoManager] Ufo.txt parse error: {ex.Message}"); }
            }
        }

        public static IReadOnlyList<UfoDbEntry> GetAllUfos() { EnsureLoaded(); return _ufos; }

        public static UfoDbEntry GetUfoById(int id)
        {
            EnsureLoaded();
            for (int i = 0; i < _ufos.Count; i++) if (_ufos[i].id == id) return _ufos[i];
            return null;
        }

        public static int SelectedUfoId
        {
            get => PlayerPrefs.GetInt(KeySelectedUfo, 1);
            set { PlayerPrefs.SetInt(KeySelectedUfo, value); PlayerPrefs.Save(); }
        }

        public static int ResolveRoomPreviewUfoId()
        {
            int id = SelectedUfoId;
            if (id <= 0) return 0;
            return IsUfoOwned(id) ? id : 0;
        }

        public static bool IsUfoOwned(int id) => PlayerPrefs.GetInt(KeyUfoOwnedPrefix + id, id <= 2 ? 1 : 0) == 1;
        public static void SetUfoOwned(int id, bool owned) { PlayerPrefs.SetInt(KeyUfoOwnedPrefix + id, owned ? 1 : 0); PlayerPrefs.Save(); }

        public static int GetUfoBonusHpPoints(int ufoId) => Mathf.Clamp(PlayerPrefs.GetInt(KeyUfoHpPointsPrefix + ufoId, 0), 0, MaxUfoStatPoints);
        public static int GetUfoBonusAtkPoints(int ufoId) => Mathf.Clamp(PlayerPrefs.GetInt(KeyUfoAtkPointsPrefix + ufoId, 0), 0, MaxUfoStatPoints);

        public static bool TryAddUfoStatPoints(int ufoId, bool isHp, int points)
        {
            if (points <= 0) return false;
            string key = (isHp ? KeyUfoHpPointsPrefix : KeyUfoAtkPointsPrefix) + ufoId;
            int current = Mathf.Clamp(PlayerPrefs.GetInt(key, 0), 0, MaxUfoStatPoints);
            if (current >= MaxUfoStatPoints) return false;
            int next = (int)Math.Min(MaxUfoStatPoints, (long)current + points);
            PlayerPrefs.SetInt(key, next);
            PlayerPrefs.Save();
            return true;
        }

        public static int GetUfoLevel(int id) => Mathf.Max(1, PlayerPrefs.GetInt(KeyUfoLvPrefix + id, 1));
        public static int GetUfoExp(int id) => Mathf.Max(0, PlayerPrefs.GetInt(KeyUfoExpPrefix + id, 25));
        public static int GetUfoExpRequired(int lv) => lv * 100;

        public static void AddUfoExp(int id, int amount)
        {
            int lv = GetUfoLevel(id);
            if (lv >= MaxUfoLevel)
            {
                PlayerPrefs.SetInt(KeyUfoLvPrefix + id, MaxUfoLevel);
                PlayerPrefs.SetInt(KeyUfoExpPrefix + id, 0);
                PlayerPrefs.Save();
                return;
            }
            int exp = GetUfoExp(id) + Mathf.Max(0, amount);
            while (lv < MaxUfoLevel && exp >= GetUfoExpRequired(lv))
            {
                exp -= GetUfoExpRequired(lv);
                lv++;
            }
            if (lv >= MaxUfoLevel) { lv = MaxUfoLevel; exp = 0; }
            PlayerPrefs.SetInt(KeyUfoLvPrefix + id, lv);
            PlayerPrefs.SetInt(KeyUfoExpPrefix + id, exp);
            PlayerPrefs.Save();
        }

        public static int GetConsumeItemQty(int itemId)
        {
            int defaultQty = (itemId == 18 || (itemId >= 38 && itemId <= 47)) ? 5 : 0;
            return Mathf.Max(0, PlayerPrefs.GetInt(KeyConsumeQtyPrefix + itemId, defaultQty));
        }

        public static void SetConsumeItemQty(int itemId, int qty)
        {
            PlayerPrefs.SetInt(KeyConsumeQtyPrefix + itemId, Mathf.Max(0, qty));
            PlayerPrefs.Save();
        }

        public static void AddConsumeItemQty(int itemId, int delta)
        {
            long sum = (long)GetConsumeItemQty(itemId) + delta;
            int next = (int)Math.Max(0L, Math.Min(int.MaxValue, sum));
            PlayerPrefs.SetInt(KeyConsumeQtyPrefix + itemId, next);
            PlayerPrefs.Save();
        }

        public static int GetItemQty(int itemId) => GetConsumeItemQty(itemId);

        public static void AddItem(int itemId, int amount)
        {
            if (amount <= 0) return;
            int current = GetConsumeItemQty(itemId);
            PlayerPrefs.SetInt(KeyConsumeQtyPrefix + itemId, (int)Math.Min(int.MaxValue, (long)current + amount));
            PlayerPrefs.Save();
        }

        public static bool TryConsumeItem(int itemId, int amount)
        {
            if (amount <= 0) return false;
            int current = GetConsumeItemQty(itemId);
            if (current < amount) return false;
            PlayerPrefs.SetInt(KeyConsumeQtyPrefix + itemId, current - amount);
            PlayerPrefs.Save();
            return true;
        }

        public static bool TryConsumeItem(int itemId)
        {
            int cur = GetConsumeItemQty(itemId);
            if (cur <= 0) return false;
            PlayerPrefs.SetInt(KeyConsumeQtyPrefix + itemId, cur - 1);
            PlayerPrefs.Save();
            return true;
        }

        public static int GetTotalBonusHp()
        {
            int id = SelectedUfoId;
            if (id <= 0 || !IsUfoOwned(id)) return 0;
            var u = GetUfoById(id);
            return u != null ? u.EffectiveHp(GetUfoLevel(id)) + GetUfoBonusHpPoints(id) : 0;
        }

        public static int GetTotalBonusAtk()
        {
            int id = SelectedUfoId;
            if (id <= 0 || !IsUfoOwned(id)) return 0;
            var u = GetUfoById(id);
            return u != null ? u.EffectiveAtk(GetUfoLevel(id)) + GetUfoBonusAtkPoints(id) : 0;
        }

        // Battle 2-slot Consumable Equip (PopupChooseEquip) — ORIG_02 defaults: 18 (Bình cứu hỏa), 39 (Lá chắn)
        public static int GetBattleItemSlot(int slotIdx)
        {
            if (slotIdx < 0 || slotIdx > 1) return 0;
            return PlayerPrefs.GetInt(KeyBattleSlotPrefix + slotIdx, slotIdx == 0 ? 18 : 39);
        }

        public static void SetBattleItemSlot(int slotIdx, int itemId)
        {
            if (slotIdx < 0 || slotIdx > 1) return;
            PlayerPrefs.SetInt(KeyBattleSlotPrefix + slotIdx, Mathf.Max(0, itemId));
            PlayerPrefs.Save();
        }
    }
}
