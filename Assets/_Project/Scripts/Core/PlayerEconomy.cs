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
        private const string KeySweepTickets = "BoomBa_SweepTickets";
        public const int MaxStamina = 30;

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
            while (exp >= ExpUserUpLevel(lv))
            {
                exp -= ExpUserUpLevel(lv);
                lv++;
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
        public static int GetBombLevel(int bombId) { EnsureInitialized(); return Mathf.Max(1, PlayerPrefs.GetInt(KeyBombLvPrefix + bombId, 1)); }
        public static int GetPetLevel(int petId) { EnsureInitialized(); return Mathf.Max(1, PlayerPrefs.GetInt(KeyPetLvPrefix + petId, 1)); }
        public static void SetPetLevel(int petId, int level)
        {
            EnsureInitialized();
            PlayerPrefs.SetInt(KeyPetLvPrefix + petId, Mathf.Clamp(level, 1, 50));
            PlayerPrefs.Save();
        }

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
            Gold += amount;
        }

        public static void AddGem(int amount)
        {
            if (amount <= 0) return;
            Gem += amount;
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

        public static bool AddUserExp(int amount)
        {
            if (amount <= 0) return false;
            int exp = UserExp + amount;
            int lv = UserLevel;
            bool leveledUp = false;
            while (exp >= ExpUserUpLevel(lv))
            {
                exp -= ExpUserUpLevel(lv);
                lv++;
                leveledUp = true;
            }
            UserLevel = lv;
            UserExp = exp;
            return leveledUp;
        }

        public static bool TryUpgradeHero(int heroId, out int newLevel, out int cost)
        {
            int cur = GetHeroLevel(heroId);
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
            get { EnsureInitialized(); return Mathf.Clamp(PlayerPrefs.GetInt(KeyStamina, MaxStamina), 0, MaxStamina); }
            private set { PlayerPrefs.SetInt(KeyStamina, Mathf.Clamp(value, 0, MaxStamina)); PlayerPrefs.Save(); }
        }

        public static bool TrySpendStamina(int cost)
        {
            EnsureInitialized();
            if (cost <= 0) return true;
            if (Stamina < cost) return false;
            Stamina -= cost;
            return true;
        }

        public static void AddStamina(int amount)
        {
            if (amount <= 0) return;
            Stamina = Mathf.Min(MaxStamina, Stamina + amount);
        }

        public static int SweepTickets
        {
            get { EnsureInitialized(); return Mathf.Max(0, PlayerPrefs.GetInt(KeySweepTickets, 25)); }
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
            SweepTickets += count;
        }

        public static bool TryUpgradeBomb(int bombId, out int newLevel, out int cost)
        {
            int cur = GetBombLevel(bombId);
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
            if (entry.bonus != null && entry.bonus.Length >= 2 && entry.bonus[0] == 1)
                goldReward = entry.bonus[1];
            else
                goldReward = 50000;

            if (dayIndex >= 3) gemReward = 50;

            AddGold(goldReward);
            if (gemReward > 0) AddGem(gemReward);

            PlayerPrefs.SetInt(KeyDailyClaimed, DailyClaimedCount + 1);
            PlayerPrefs.SetString(KeyLastDailyDate, DateTime.Now.ToString("yyyy-MM-dd"));
            PlayerPrefs.Save();
            return true;
        }
    }
}
