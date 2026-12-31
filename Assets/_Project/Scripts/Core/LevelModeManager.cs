using System;
using UnityEngine;

namespace BoomBa.Core
{
    /// <summary>
    /// PACK_45..48 (M2-04): Offline 100-Level branch with independent stamina (15 max, +1/900s, 1 Gem refill),
    /// 7 pages (15x6 + 10), authentic battle rules (500 HP, 1 bomb, range 1, maps 61..69, monsters 26/27),
    /// and star thresholds (120s/60s) with win-only stamina deduction.
    /// </summary>
    public static class LevelModeManager
    {
        public const int TotalLevels = 100;
        public const int LevelsPerPage = 15;
        public const int TotalPages = 7;

        public const int MaxLevelStamina = 15;
        public const int LevelStaminaRegenSeconds = 900;
        public const int BuyLevelStaminaGemCost = 1;

        public const int LevelPlayerBaseHp = 500;
        public const int LevelPlayerBaseBombs = 1;
        public const int LevelPlayerBaseRange = 1;

        private const string KeyLevelStamina = "BoomBa_LevelMode_Stamina";
        private const string KeyLevelStaminaUtc = "BoomBa_LevelMode_StaminaUtc";
        private const string KeyHighestUnlocked = "BoomBa_LevelMode_HighestUnlocked";
        private const string KeyLevelStarsPrefix = "BoomBa_LevelMode_Stars_";
        private const string KeyLevelScorePrefix = "BoomBa_LevelMode_Score_";

        public static int GetPageLevelCount(int pageIndex1Based)
        {
            int p = Mathf.Clamp(pageIndex1Based, 1, TotalPages);
            if (p < TotalPages) return LevelsPerPage;
            return TotalLevels - (TotalPages - 1) * LevelsPerPage; // 10 on page 7
        }

        public static void GetPageLevelRange(int pageIndex1Based, out int startLevel, out int endLevel)
        {
            int p = Mathf.Clamp(pageIndex1Based, 1, TotalPages);
            startLevel = (p - 1) * LevelsPerPage + 1;
            endLevel = Mathf.Min(TotalLevels, startLevel + GetPageLevelCount(p) - 1);
        }

        public static int HighestUnlockedLevel
        {
            get => Mathf.Clamp(PlayerPrefs.GetInt(KeyHighestUnlocked, 1), 1, TotalLevels);
            private set { PlayerPrefs.SetInt(KeyHighestUnlocked, Mathf.Clamp(value, 1, TotalLevels)); PlayerPrefs.Save(); }
        }

        public static bool IsLevelUnlocked(int level)
        {
            return level >= 1 && level <= HighestUnlockedLevel;
        }

        public static int GetLevelBestStars(int level)
        {
            if (level < 1 || level > TotalLevels) return 0;
            return Mathf.Clamp(PlayerPrefs.GetInt(KeyLevelStarsPrefix + level, 0), 0, 3);
        }

        public static int GetLevelBestScore(int level)
        {
            if (level < 1 || level > TotalLevels) return 0;
            return Mathf.Max(0, PlayerPrefs.GetInt(KeyLevelScorePrefix + level, 0));
        }

        private static long GetUtcNowSeconds()
        {
            return (DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).Ticks / TimeSpan.TicksPerSecond;
        }

        private static long GetLastRegenUtc()
        {
            return long.TryParse(PlayerPrefs.GetString(KeyLevelStaminaUtc, "0"), out long val) ? val : 0L;
        }

        private static void SetLastRegenUtc(long val)
        {
            PlayerPrefs.SetString(KeyLevelStaminaUtc, Math.Max(0L, val).ToString());
        }

        public static void RefreshLevelStaminaRegen(long? nowUtcOverride = null)
        {
            long nowUtc = nowUtcOverride ?? GetUtcNowSeconds();
            int cur = Mathf.Clamp(PlayerPrefs.GetInt(KeyLevelStamina, MaxLevelStamina), 0, MaxLevelStamina);
            long lastUtc = GetLastRegenUtc();
            if (cur >= MaxLevelStamina)
            {
                if (lastUtc != 0) { SetLastRegenUtc(0); PlayerPrefs.Save(); }
                return;
            }
            if (lastUtc <= 0)
            {
                SetLastRegenUtc(nowUtc);
                PlayerPrefs.Save();
                return;
            }

            long elapsed = nowUtc - lastUtc;
            if (elapsed < LevelStaminaRegenSeconds) return;
            int ticks = (int)Math.Min(MaxLevelStamina - cur, elapsed / LevelStaminaRegenSeconds);
            if (ticks <= 0) return;

            int next = Mathf.Clamp(cur + ticks, 0, MaxLevelStamina);
            PlayerPrefs.SetInt(KeyLevelStamina, next);
            SetLastRegenUtc(next >= MaxLevelStamina ? 0 : lastUtc + (long)ticks * LevelStaminaRegenSeconds);
            PlayerPrefs.Save();
        }

        public static int LevelStamina
        {
            get
            {
                RefreshLevelStaminaRegen();
                return Mathf.Clamp(PlayerPrefs.GetInt(KeyLevelStamina, MaxLevelStamina), 0, MaxLevelStamina);
            }
        }

        public static bool TryBuyLevelStaminaWithGem()
        {
            RefreshLevelStaminaRegen();
            int cur = Mathf.Clamp(PlayerPrefs.GetInt(KeyLevelStamina, MaxLevelStamina), 0, MaxLevelStamina);
            if (cur >= MaxLevelStamina) return false;
            if (!PlayerEconomy.TrySpendGem(BuyLevelStaminaGemCost)) return false;

            int next = Mathf.Min(MaxLevelStamina, cur + 1);
            PlayerPrefs.SetInt(KeyLevelStamina, next);
            if (next >= MaxLevelStamina) SetLastRegenUtc(0);
            PlayerPrefs.Save();
            return true;
        }

        public static int ResolveLevelMapId(int level)
        {
            int clamped = Mathf.Clamp(level, 1, TotalLevels);
            return 61 + ((clamped - 1) % 9); // 61..69
        }

        public static int[] GetStarterMonsterIds(int level)
        {
            return new[] { 26, 27 };
        }

        public static int ComputeLevelStars(bool won, float timeRemainingSeconds)
        {
            if (!won) return 0;
            if (timeRemainingSeconds >= 120f) return 3;
            if (timeRemainingSeconds >= 60f) return 2;
            return 1;
        }

        public static void RecordLevelResult(int level, bool won, float timeRemainingSeconds, int score, out int stars, out int nextLevel)
        {
            int clamped = Mathf.Clamp(level, 1, TotalLevels);
            stars = ComputeLevelStars(won, timeRemainingSeconds);
            nextLevel = clamped;

            if (!won) return; // Win-only stamina deduction!

            RefreshLevelStaminaRegen();
            int curStamina = Mathf.Clamp(PlayerPrefs.GetInt(KeyLevelStamina, MaxLevelStamina), 0, MaxLevelStamina);
            if (curStamina > 0)
            {
                int after = curStamina - 1;
                PlayerPrefs.SetInt(KeyLevelStamina, after);
                if (curStamina >= MaxLevelStamina && after < MaxLevelStamina && GetLastRegenUtc() <= 0)
                    SetLastRegenUtc(GetUtcNowSeconds());
            }

            if (stars > GetLevelBestStars(clamped))
                PlayerPrefs.SetInt(KeyLevelStarsPrefix + clamped, stars);
            if (score > GetLevelBestScore(clamped))
                PlayerPrefs.SetInt(KeyLevelScorePrefix + clamped, score);

            nextLevel = Mathf.Min(TotalLevels, clamped + 1);
            if (nextLevel > HighestUnlockedLevel)
                HighestUnlockedLevel = nextLevel;

            PlayerPrefs.Save();
        }
    }
}
