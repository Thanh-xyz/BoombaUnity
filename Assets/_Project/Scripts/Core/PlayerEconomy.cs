using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using BoomBa.Data;
using UnityEngine;

namespace BoomBa.Core
{
    [Serializable]
    public class UpgradeBombCostEntry
    {
        public int level;
        public int gold;
        public int requirePoint;
    }

    [Serializable]
    public class DailyRewardEntry
    {
        public int id;
        public string desc;
        public int[] bonus;
    }

    public static class PlayerEconomy
    {
        private const string KeyInitialized = "BoomBa_EconInit";
        private const string KeyGold = "BoomBa_Gold";
        private const string KeyGem = "BoomBa_Gem";
        private const string KeyTotalGemSpent = "BoomBa_TotalGemSpent";
        private const string KeyUserLevel = "BoomBa_UserLevel";
        private const string KeyUserExp = "BoomBa_UserExp";
        private const string KeyHeroLvPrefix = "BoomBa_HeroLv_";
        private const string KeyBombLvPrefix = "BoomBa_BombLv_";
        private const string KeyPetLvPrefix = "BoomBa_PetLv_";
        private const string KeyDailyClaimed = "BoomBa_DailyClaimed";
        private const string KeyLastDailyDate = "BoomBa_LastDailyDate";
        private const string KeyStamina = "BoomBa_Stamina";
        private const string KeyStaminaLastRegenUtc = "BoomBa_StaminaLastRegenUtc";
        private const string KeyLegacySweepTickets = "BoomBa_SweepTickets";
        private const string KeySweepTickets = "BoomBa_ConsumeQty_15";
        public const int MaxUserLevel = 70;
        public const int MaxBombLevel = 150;
        public const int MaxHeroLevel = 70;
        public const int MaxPetLevel = 50;
        public const int MaxStamina = 30;
        public const int StaminaRegenIntervalSeconds = 900;

        [Serializable] private class BombCostWrapper { public UpgradeBombCostEntry[] items; }
        [Serializable] private class DailyWrapper { public DailyRewardEntry[] items; }

        private static bool _dbLoaded;
        private static readonly Dictionary<int, int> _bombUpgradeGold = new Dictionary<int, int>();
        private static readonly List<DailyRewardEntry> _dailyRewards = new List<DailyRewardEntry>();

        public static void EnsureInitialized()
        {
            if (PlayerPrefs.GetInt(KeyInitialized, 0) == 0)
            {
                PlayerPrefs.SetInt(KeyInitialized, 1);
                PlayerPrefs.SetInt(KeyGold, 100000);
                PlayerPrefs.SetInt(KeyGem, 500);
                PlayerPrefs.SetInt(KeyUserLevel, 1);
                PlayerPrefs.SetInt(KeyUserExp, 0);
                PlayerPrefs.Save();
            }
            EnsureDbLoaded();
            NormalizeUserLevel();
        }

        private static void NormalizeUserLevel()
        {
            int lv = Mathf.Max(1, PlayerPrefs.GetInt(KeyUserLevel, 1));
            int exp = Mathf.Max(0, PlayerPrefs.GetInt(KeyUserExp, 0));
            bool changed = false;
            while (lv < MaxUserLevel && exp >= ExpUserUpLevel(lv))
            {
                exp -= ExpUserUpLevel(lv);
                lv++;
                changed = true;
            }
            if (lv > MaxUserLevel)
            {
                lv = MaxUserLevel;
                changed = true;
            }
            if (changed)
            {
                PlayerPrefs.SetInt(KeyUserLevel, lv);
                PlayerPrefs.SetInt(KeyUserExp, exp);
                PlayerPrefs.Save();
            }
        }

        private static void EnsureDbLoaded()
        {
            if (_dbLoaded) return;
            _dbLoaded = true;
            _bombUpgradeGold.Clear();
            _dailyRewards.Clear();

            string upPath = BoomBaAssetPaths.ResolveAssetPath("Database", "upgrade_bomb.json");
            if (File.Exists(upPath))
            {
                try
                {
                    string raw = StripBom(File.ReadAllText(upPath));
                    var w = JsonUtility.FromJson<BombCostWrapper>("{\"items\":" + raw + "}");
                    if (w != null && w.items != null)
                    {
                        foreach (var e in w.items)
                            _bombUpgradeGold[e.level] = e.gold;
                    }
                }
                catch (Exception ex) { Debug.LogWarning($"[PlayerEconomy] upgrade_bomb.json parse error: {ex.Message}"); }
            }

            string dailyPath = BoomBaAssetPaths.ResolveAssetPath("Database", "login_7_days.json");
            if (File.Exists(dailyPath))
            {
                try
                {
                    string raw = StripBom(File.ReadAllText(dailyPath));
                    var w = JsonUtility.FromJson<DailyWrapper>("{\"items\":" + raw + "}");
                    if (w != null && w.items != null)
                        _dailyRewards.AddRange(w.items);
                }
                catch (Exception ex) { Debug.LogWarning($"[PlayerEconomy] login_7_days.json parse error: {ex.Message}"); }
            }
        }

        private static string StripBom(string s)
        {
            if (string.IsNullOrEmpty(s)) return "[]";
            if (s[0] == '\uFEFF') s = s.Substring(1);
            return Regex.Replace(s.Trim(), @"(:\s*)""(-?\d+)""", "$1$2");
        }

        public static int Gold
        {
            get { EnsureInitialized(); return PlayerPrefs.GetInt(KeyGold, 100000); }
            private set { PlayerPrefs.SetInt(KeyGold, Mathf.Max(0, value)); PlayerPrefs.Save(); }
        }

        public static int Gem
        {
            get { EnsureInitialized(); return PlayerPrefs.GetInt(KeyGem, 500); }
            private set { PlayerPrefs.SetInt(KeyGem, Mathf.Max(0, value)); PlayerPrefs.Save(); }
        }

        public static int UserLevel
        {
            get { EnsureInitialized(); return Mathf.Max(1, PlayerPrefs.GetInt(KeyUserLevel, 1)); }
            private set { PlayerPrefs.SetInt(KeyUserLevel, Mathf.Max(1, value)); PlayerPrefs.Save(); }
        }

        public static int UserExp
        {
            get { EnsureInitialized(); return Mathf.Max(0, PlayerPrefs.GetInt(KeyUserExp, 0)); }
            private set { PlayerPrefs.SetInt(KeyUserExp, Mathf.Max(0, value)); PlayerPrefs.Save(); }
        }

        // Original BombConstant.cs formulas
        public static int ExpHeroUpLevel(int lvl) => Mathf.RoundToInt(120f * Mathf.Pow(1.23f, lvl));
        public static int ExpUserUpLevel(int lvl) => Mathf.RoundToInt(120f * Mathf.Pow(1.24f, lvl));
        public static int ExpPetUpLevel(int nextLvl) => Mathf.RoundToInt(500f * Mathf.Pow(1.4f, Mathf.Max(0, nextLvl - 1)));

        public static int GetHeroLevel(int heroId) { EnsureInitialized(); return Mathf.Max(1, PlayerPrefs.GetInt(KeyHeroLvPrefix + heroId, 1)); }
        public static int GetHeroExp(int heroId) { EnsureInitialized(); return Mathf.Max(0, PlayerPrefs.GetInt($"BoomBa_HeroExp_{heroId}", 0)); }

        public static bool AddHeroExp(int heroId, int amount)
        {
            if (heroId <= 0 || amount <= 0) return false;
            EnsureInitialized();
            int lv = GetHeroLevel(heroId);
            if (lv >= MaxHeroLevel)
            {
                PlayerPrefs.SetInt($"BoomBa_HeroExp_{heroId}", 0);
                PlayerPrefs.Save();
                return false;
            }
            long exp = (long)GetHeroExp(heroId) + amount;
            bool leveledUp = false;
            while (lv < MaxHeroLevel && exp >= ExpHeroUpLevel(lv))
            {
                exp -= ExpHeroUpLevel(lv);
                lv++;
                leveledUp = true;
            }
            if (lv >= MaxHeroLevel) exp = 0;
            PlayerPrefs.SetInt(KeyHeroLvPrefix + heroId, lv);
            PlayerPrefs.SetInt($"BoomBa_HeroExp_{heroId}", (int)Math.Min(int.MaxValue, Math.Max(0L, exp)));
            PlayerPrefs.Save();
            return leveledUp;
        }

        public static int GetBombLevel(int bombId) { EnsureInitialized(); return Mathf.Max(1, PlayerPrefs.GetInt(KeyBombLvPrefix + bombId, 1)); }
        public static int GetPetLevel(int petId) { EnsureInitialized(); return Mathf.Max(1, PlayerPrefs.GetInt(KeyPetLvPrefix + petId, 1)); }

        public static int GetHeroUpgradeCost(int nextLevel) => Mathf.Max(5000, ExpHeroUpLevel(nextLevel) * 25);
        public static int GetPetUpgradeCost(int nextLevel) => Mathf.Max(8000, ExpPetUpLevel(nextLevel) * 15);
        public static int GetBombUpgradeCost(int nextLevel)
        {
            EnsureDbLoaded();
            if (_bombUpgradeGold.TryGetValue(nextLevel, out int gold)) return gold;
            return 25000 + Mathf.Max(0, nextLevel - 2) * 12500;
        }

        public static void AddGold(int amount)
        {
            if (amount <= 0) return;
            Gold = (int)Math.Min(int.MaxValue, (long)Gold + amount);
        }

        public static void AddGem(int amount)
        {
            if (amount <= 0) return;
            Gem = (int)Math.Min(int.MaxValue, (long)Gem + amount);
        }

        public static int TotalGemSpent
        {
            get { EnsureInitialized(); return PlayerPrefs.GetInt(KeyTotalGemSpent, 0); }
            private set { PlayerPrefs.SetInt(KeyTotalGemSpent, Mathf.Max(0, value)); PlayerPrefs.Save(); }
        }

        public static bool TrySpendGold(int amount)
        {
            EnsureInitialized();
            if (amount < 0) return false;
            if (amount == 0) return true;
            if (Gold < amount) return false;
            Gold -= amount;
            return true;
        }

        public static bool TrySpendGem(int amount)
        {
            EnsureInitialized();
            if (amount < 0) return false;
            if (amount == 0) return true;
            if (Gem < amount) return false;
            Gem -= amount;
            TotalGemSpent += amount;
            return true;
        }

        public static event Action<int, int> OnUserLevelUp;
        public static int LastLevelUpOld { get; private set; }
        public static int LastLevelUpNew { get; private set; }

        public static bool AddUserExp(int amount)
        {
            if (amount <= 0) return false;
            int oldLv = UserLevel;
            long exp = (long)UserExp + amount;
            int lv = oldLv;
            bool leveledUp = false;
            while (lv < MaxUserLevel && exp >= ExpUserUpLevel(lv))
            {
                exp -= ExpUserUpLevel(lv);
                lv++;
                leveledUp = true;
            }
            UserLevel = lv;
            UserExp = (int)Math.Min(int.MaxValue, Math.Max(0L, exp));
            if (leveledUp && lv > oldLv)
            {
                LastLevelUpOld = oldLv;
                LastLevelUpNew = lv;
                OnUserLevelUp?.Invoke(oldLv, lv);
            }
            return leveledUp;
        }

        public static bool TryUpgradeHero(int heroId, out int newLevel, out int cost)
        {
            int cur = GetHeroLevel(heroId);
            if (cur >= MaxHeroLevel)
            {
                newLevel = cur;
                cost = 0;
                return false;
            }
            newLevel = cur + 1;
            cost = GetHeroUpgradeCost(newLevel);
            if (!TrySpendGold(cost)) { newLevel = cur; return false; }
            PlayerPrefs.SetInt(KeyHeroLvPrefix + heroId, newLevel);
            PlayerPrefs.Save();
            MissionManager.ReportEvent(MissionEventType.UpgradeAny, 1);
            return true;
        }

        public static int Stamina
        {
            get { EnsureInitialized(); RefreshStaminaRegen(); return Mathf.Clamp(PlayerPrefs.GetInt(KeyStamina, MaxStamina), 0, MaxStamina); }
            private set { PlayerPrefs.SetInt(KeyStamina, Mathf.Clamp(value, 0, MaxStamina)); PlayerPrefs.Save(); }
        }

        private static long GetUtcNowSeconds()
        {
            return (DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).Ticks / TimeSpan.TicksPerSecond;
        }

        private static long GetLastStaminaRegenUtc()
        {
            return long.TryParse(PlayerPrefs.GetString(KeyStaminaLastRegenUtc, "0"), out long value) ? value : 0;
        }

        private static void SetLastStaminaRegenUtc(long value)
        {
            PlayerPrefs.SetString(KeyStaminaLastRegenUtc, Math.Max(0L, value).ToString());
        }

        public static void RefreshStaminaRegen(long? nowUtcOverride = null)
        {
            EnsureInitialized();
            long nowUtc = nowUtcOverride ?? GetUtcNowSeconds();
            int curStamina = Mathf.Clamp(PlayerPrefs.GetInt(KeyStamina, MaxStamina), 0, MaxStamina);
            long lastUtc = GetLastStaminaRegenUtc();
            if (curStamina >= MaxStamina)
            {
                if (lastUtc != 0) SetLastStaminaRegenUtc(0);
                return;
            }
            if (lastUtc <= 0)
            {
                SetLastStaminaRegenUtc(nowUtc);
                PlayerPrefs.Save();
                return;
            }

            long elapsed = nowUtc - lastUtc;
            if (elapsed < StaminaRegenIntervalSeconds) return;
            int ticks = (int)Math.Min(MaxStamina - curStamina, elapsed / StaminaRegenIntervalSeconds);
            if (ticks <= 0) return;
            int newStamina = Mathf.Clamp(curStamina + ticks, 0, MaxStamina);
            PlayerPrefs.SetInt(KeyStamina, newStamina);
            if (newStamina >= MaxStamina)
                SetLastStaminaRegenUtc(0);
            else
                SetLastStaminaRegenUtc(lastUtc + (long)ticks * StaminaRegenIntervalSeconds);
            PlayerPrefs.Save();
        }

        public static int GetSecondsUntilNextStamina(long? nowUtcOverride = null)
        {
            RefreshStaminaRegen(nowUtcOverride);
            int curStamina = Mathf.Clamp(PlayerPrefs.GetInt(KeyStamina, MaxStamina), 0, MaxStamina);
            if (curStamina >= MaxStamina) return 0;
            long nowUtc = nowUtcOverride ?? GetUtcNowSeconds();
            long lastUtc = GetLastStaminaRegenUtc();
            if (lastUtc <= 0) return StaminaRegenIntervalSeconds;
            long remaining = StaminaRegenIntervalSeconds - (nowUtc - lastUtc);
            return (int)Math.Max(0, Math.Min(StaminaRegenIntervalSeconds, remaining));
        }

        public static bool TrySpendStamina(int cost)
        {
            EnsureInitialized();
            RefreshStaminaRegen();
            if (cost <= 0) return true;
            int current = Stamina;
            if (current < cost) return false;
            Stamina = current - cost;
            if (current >= MaxStamina && current - cost < MaxStamina && GetLastStaminaRegenUtc() <= 0)
                SetLastStaminaRegenUtc(GetUtcNowSeconds());
            PlayerPrefs.Save();
            return true;
        }

        public static bool TryUseStaminaPotion(int count = 1)
        {
            if (count <= 0 || Stamina >= MaxStamina || UfoManager.GetItemQty(8) < count) return false;
            if (!UfoManager.TryConsumeItem(8, count)) return false;
            AddStamina((int)Math.Min(int.MaxValue, (long)count * 20));
            if (Stamina >= MaxStamina) SetLastStaminaRegenUtc(0);
            PlayerPrefs.Save();
            return true;
        }

        public static void AddStamina(int amount)
        {
            if (amount <= 0) return;
            Stamina = (int)Math.Min(MaxStamina, (long)Stamina + amount);
        }

        public static int SweepTickets
        {
            get
            {
                EnsureInitialized();
                if (!PlayerPrefs.HasKey(KeySweepTickets))
                {
                    int initialCount = PlayerPrefs.HasKey(KeyLegacySweepTickets)
                        ? Mathf.Max(0, PlayerPrefs.GetInt(KeyLegacySweepTickets, 25))
                        : 25;
                    PlayerPrefs.SetInt(KeySweepTickets, initialCount);
                    PlayerPrefs.Save();
                }
                return Mathf.Max(0, PlayerPrefs.GetInt(KeySweepTickets, 25));
            }
            private set { PlayerPrefs.SetInt(KeySweepTickets, Mathf.Max(0, value)); PlayerPrefs.Save(); }
        }

        public static bool TrySpendSweepTickets(int count)
        {
            EnsureInitialized();
            if (count <= 0) return true;
            if (SweepTickets < count) return false;
            SweepTickets -= count;
            return true;
        }

        public static void AddSweepTickets(int count)
        {
            if (count <= 0) return;
            SweepTickets = (int)Math.Min(int.MaxValue, (long)SweepTickets + count);
        }

        public static bool TryUpgradeBomb(int bombId, out int newLevel, out int cost)
        {
            int cur = GetBombLevel(bombId);
            if (cur >= MaxBombLevel)
            {
                newLevel = cur;
                cost = 0;
                return false;
            }
            newLevel = cur + 1;
            cost = GetBombUpgradeCost(newLevel);
            if (!TrySpendGold(cost)) { newLevel = cur; return false; }
            PlayerPrefs.SetInt(KeyBombLvPrefix + bombId, newLevel);
            PlayerPrefs.Save();
            MissionManager.ReportEvent(MissionEventType.UpgradeAny, 1);
            return true;
        }

        public static bool TryUpgradeBombWithChance(int bombId, int chancePercent, out bool upgraded, out int newLevel, out int cost)
        {
            upgraded = false;
            int cur = GetBombLevel(bombId);
            newLevel = cur;
            if (cur >= MaxBombLevel)
            {
                cost = 0;
                return false;
            }
            cost = GetBombUpgradeCost(cur + 1);
            if (!TrySpendGold(cost)) return false;

            if (UnityEngine.Random.Range(0, 100) < Mathf.Clamp(chancePercent, 0, 100))
            {
                upgraded = true;
                newLevel = cur + 1;
                PlayerPrefs.SetInt(KeyBombLvPrefix + bombId, newLevel);
                PlayerPrefs.Save();
                MissionManager.ReportEvent(MissionEventType.UpgradeAny, 1);
            }
            return true;
        }

        public static bool TryUpgradePet(int petId, out int newLevel, out int cost)
        {
            int cur = GetPetLevel(petId);
            if (cur >= MaxPetLevel)
            {
                newLevel = cur;
                cost = 0;
                return false;
            }
            newLevel = cur + 1;
            cost = GetPetUpgradeCost(newLevel);
            if (!TrySpendGold(cost)) { newLevel = cur; return false; }
            PlayerPrefs.SetInt(KeyPetLvPrefix + petId, newLevel);
            PlayerPrefs.Save();
            MissionManager.ReportEvent(MissionEventType.UpgradeAny, 1);
            return true;
        }

        // Daily 7-Day Rewards
        public static IReadOnlyList<DailyRewardEntry> GetDailyRewards()
        {
            EnsureDbLoaded();
            return _dailyRewards;
        }

        public static int DailyClaimedCount
        {
            get { EnsureInitialized(); return Mathf.Clamp(PlayerPrefs.GetInt(KeyDailyClaimed, 0), 0, 7); }
        }

        public static bool CanClaimDailyReward()
        {
            EnsureInitialized();
            if (DailyClaimedCount >= 7) return false;
            string today = DateTime.Now.ToString("yyyy-MM-dd");
            return PlayerPrefs.GetString(KeyLastDailyDate, "") != today;
        }

        public static bool ClaimDailyReward(int dayIndex, out int goldReward, out int gemReward, out string desc)
        {
            goldReward = 0;
            gemReward = 0;
            desc = "";
            EnsureInitialized();
            if (dayIndex < 0 || dayIndex >= _dailyRewards.Count) return false;
            if (dayIndex != DailyClaimedCount || !CanClaimDailyReward()) return false;

            var entry = _dailyRewards[dayIndex];
            desc = entry.desc;
            int[] bonus = entry.bonus;
            if (bonus == null)
            {
                goldReward = 50000;
                AddGold(goldReward);
            }
            else
            {
                int i = 0;
                while (i < bonus.Length)
                {
                    int type = bonus[i++];
                    if (type == 1 || type == 2)
                    {
                        if (i >= bonus.Length) break;
                        int amount = Mathf.Max(0, bonus[i++]);
                        if (type == 1)
                        {
                            goldReward += amount;
                            AddGold(amount);
                        }
                        else
                        {
                            gemReward += amount;
                            AddGem(amount);
                        }
                        continue;
                    }

                    if (type != 3 && type != 4 && type != 7 && type != 8 && type != 9 && type != 10)
                        break;
                    if (i + 1 >= bonus.Length) break;
                    int id = bonus[i++];
                    int qty = Mathf.Max(0, bonus[i++]);
                    if (type == 4)
                    {
                        if (id > 0) PlayerPrefs.SetInt("BoomBa_SkinOwned_" + id, 1);
                    }
                    else if (type == 3 || type == 8)
                    {
                        string prefix = type == 3 ? "BoomBa_ConsumeQty_" : "BoomBa_MatQty_";
                        string key = prefix + id;
                        long total = (long)PlayerPrefs.GetInt(key, 0) + qty;
                        PlayerPrefs.SetInt(key, (int)Math.Min(int.MaxValue, total));
                    }
                }
            }

            PlayerPrefs.SetInt(KeyDailyClaimed, DailyClaimedCount + 1);
            PlayerPrefs.SetString(KeyLastDailyDate, DateTime.Now.ToString("yyyy-MM-dd"));
            PlayerPrefs.Save();
            return true;
        }
    }
}
