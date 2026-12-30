using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEngine;

namespace BoomBa.Core
{
    [Serializable]
    public class RankDbEntry
    {
        public int id;
        public string name;
        public int trophy;
        public int win = 25;
        public int lose = 5;
        public int[] bonus;
    }

    public static class RankSystem
    {
        private const string KeyTrophy = "BoomBa_PlayerTrophy";
        private const string KeyPvpWins = "BoomBa_PvpWins";
        private const string KeyPvpLosses = "BoomBa_PvpLosses";
        private const string KeyWinStreak = "BoomBa_WinStreak";
        private const string KeyBestWinStreak = "BoomBa_BestWinStreak";
        private const string KeyMedals = "BoomBa_PlayerMedals";
        private const string KeyPendingRankUp = "BoomBa_PendingRankUpId";
        private const string KeyRankClaimedPrefix = "BoomBa_RankClaimed_";

        [Serializable] private class RankWrapper { public RankDbEntry[] items; }

        private static bool _loaded;
        private static readonly List<RankDbEntry> _ranks = new List<RankDbEntry>();

        public static void EnsureLoaded()
        {
            if (_loaded) return;
            _loaded = true;
            _ranks.Clear();

            string path = BoomBaAssetPaths.ResolveAssetPath("Database", "rank.txt");
            if (!File.Exists(path)) return;
            try
            {
                string raw = File.ReadAllText(path);
                if (raw.Length > 0 && raw[0] == '\uFEFF') raw = raw.Substring(1);
                raw = Regex.Replace(raw.Trim(), @"(:\s*)""(-?\d+)""", "$1$2");
                var w = JsonUtility.FromJson<RankWrapper>("{\"items\":" + raw + "}");
                if (w != null && w.items != null) _ranks.AddRange(w.items);
            }
            catch (Exception ex) { Debug.LogWarning($"[RankSystem] rank.txt error: {ex.Message}"); }
        }

        public static IReadOnlyList<RankDbEntry> GetAllRanks()
        {
            EnsureLoaded();
            return _ranks;
        }

        public static RankDbEntry GetRankById(int rankId)
        {
            EnsureLoaded();
            for (int i = 0; i < _ranks.Count; i++)
                if (_ranks[i].id == rankId) return _ranks[i];
            return null;
        }

        /// <summary>Maps rank id 1..34 to title banner index 1..7 (Rank_1.png .. Rank_7.png).</summary>
        public static int GetRankTierIndex(int rankId)
        {
            if (rankId <= 1) return 1;
            if (rankId <= 6) return 2;
            if (rankId <= 11) return 3;
            if (rankId <= 16) return 4;
            if (rankId <= 21) return 5;
            if (rankId <= 26) return 6;
            return 7;
        }

        public static int GetBonusMedals(RankDbEntry entry)
        {
            if (entry == null || entry.bonus == null) return 0;
            int total = 0;
            for (int i = 0; i + 1 < entry.bonus.Length; i += 2)
                if (entry.bonus[i] == 22) total += Mathf.Max(0, entry.bonus[i + 1]);
            return total;
        }

        public static int GetBonusGems(RankDbEntry entry)
        {
            if (entry == null || entry.bonus == null) return 0;
            int total = 0;
            for (int i = 0; i + 1 < entry.bonus.Length; i += 2)
                if (entry.bonus[i] == 2) total += Mathf.Max(0, entry.bonus[i + 1]);
            return total;
        }

        public static int Trophy
        {
            get => Mathf.Max(0, PlayerPrefs.GetInt(KeyTrophy, 0));
            set { PlayerPrefs.SetInt(KeyTrophy, Mathf.Max(0, value)); PlayerPrefs.Save(); }
        }

        public static int PvpWins
        {
            get => Mathf.Max(0, PlayerPrefs.GetInt(KeyPvpWins, 0));
            set { PlayerPrefs.SetInt(KeyPvpWins, Mathf.Max(0, value)); PlayerPrefs.Save(); }
        }

        public static int PvpLosses
        {
            get => Mathf.Max(0, PlayerPrefs.GetInt(KeyPvpLosses, 0));
            set { PlayerPrefs.SetInt(KeyPvpLosses, Mathf.Max(0, value)); PlayerPrefs.Save(); }
        }

        public static int WinStreak
        {
            get => Mathf.Max(0, PlayerPrefs.GetInt(KeyWinStreak, 0));
            set { PlayerPrefs.SetInt(KeyWinStreak, Mathf.Max(0, value)); PlayerPrefs.Save(); }
        }

        public static int BestWinStreak
        {
            get => Mathf.Max(0, PlayerPrefs.GetInt(KeyBestWinStreak, 0));
            set { PlayerPrefs.SetInt(KeyBestWinStreak, Mathf.Max(0, value)); PlayerPrefs.Save(); }
        }

        public static int Medals
        {
            get => Mathf.Max(0, PlayerPrefs.GetInt(KeyMedals, 0));
            set { PlayerPrefs.SetInt(KeyMedals, Mathf.Max(0, value)); PlayerPrefs.Save(); }
        }

        public static void AddMedals(int amount)
        {
            if (amount <= 0) return;
            Medals = Medals + amount;
        }

        public static int PendingRankUpId
        {
            get => Mathf.Max(0, PlayerPrefs.GetInt(KeyPendingRankUp, 0));
            set { PlayerPrefs.SetInt(KeyPendingRankUp, Mathf.Max(0, value)); PlayerPrefs.Save(); }
        }

        public static float WinRatePercent
        {
            get
            {
                int total = PvpWins + PvpLosses;
                if (total <= 0) return 0f;
                return (float)PvpWins / total * 100f;
            }
        }

        public static bool IsRankMilestoneClaimed(int rankId)
        {
            return PlayerPrefs.GetInt(KeyRankClaimedPrefix + rankId, 0) == 1;
        }

        public static bool CanClaimRankMilestone(int rankId)
        {
            var entry = GetRankById(rankId);
            if (entry == null) return false;
            if (Trophy < entry.trophy) return false;
            if (GetBonusMedals(entry) <= 0 && GetBonusGems(entry) <= 0) return false;
            return !IsRankMilestoneClaimed(rankId);
        }

        public static bool TryClaimRankMilestone(int rankId, out int medals, out int gems)
        {
            medals = 0;
            gems = 0;
            if (!CanClaimRankMilestone(rankId)) return false;
            var entry = GetRankById(rankId);
            medals = GetBonusMedals(entry);
            gems = GetBonusGems(entry);
            if (medals > 0) AddMedals(medals);
            if (gems > 0) PlayerEconomy.AddGem(gems);
            PlayerPrefs.SetInt(KeyRankClaimedPrefix + rankId, 1);
            PlayerPrefs.Save();
            return true;
        }

        public static RankDbEntry GetCurrentRank()
        {
            EnsureLoaded();
            int t = Trophy;
            RankDbEntry best = _ranks.Count > 0 ? _ranks[0] : new RankDbEntry { id = 1, name = "Chưa xếp hạng", trophy = 0, win = 25, lose = 0 };
            for (int i = 0; i < _ranks.Count; i++)
            {
                if (t >= _ranks[i].trophy) best = _ranks[i];
            }
            return best;
        }

        public static string CurrentRankName => GetCurrentRank().name;

        public static int CurrentRankBadgeIndex => Mathf.Clamp(GetRankTierIndex(GetCurrentRank().id) - 1, 0, 6);

        public static int RecordPvpDraw()
        {
            // PvP Draw: no trophy loss, no PvpLosses increment, streak preserved
            return 0;
        }

        public static int RecordPvpResult(bool won)
        {
            if (GameSessionConfig.IsPracticeMode) return 0;

            var cur = GetCurrentRank();
            int prevRankId = cur.id;
            int delta = won ? Mathf.Max(0, cur.win) : -Mathf.Max(0, cur.lose);
            Trophy = Mathf.Max(0, Trophy + delta);

            if (won)
            {
                PvpWins = PvpWins + 1;
                WinStreak = WinStreak + 1;
                if (WinStreak > BestWinStreak) BestWinStreak = WinStreak;
            }
            else
            {
                PvpLosses = PvpLosses + 1;
                WinStreak = 0;
            }

            var nextRank = GetCurrentRank();
            if (nextRank.id > prevRankId)
                PendingRankUpId = nextRank.id;

            return delta;
        }
    }
}
