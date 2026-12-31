using System;
using System.Collections.Generic;
using UnityEngine;

namespace BoomBa.Core
{
    [Serializable]
    public class ArenaStandingEntry
    {
        public string name;
        public int points;
        public int heroId;
        public int rankId;
        public int level;
        public bool isPlayer;
    }

    [Serializable]
    public class MatchedOpponentInfo
    {
        public string name;
        public int heroId;
        public int rankId;
        public int level;
    }

    public static class ArenaTournamentManager
    {
        public const int STATUS_ARENA_END = -1;
        public const int STATUS_ARENA_GROUP = 0;
        public const int STATUS_ARENA_GROUP_8 = 2;
        public const int STATUS_ARENA_GROUP_4 = 3;
        public const int STATUS_ARENA_GROUP_2 = 4;

        private const string KeyStatus = "BoomBa_Arena_Status";
        private const string KeyPlayerPoints = "BoomBa_Arena_PlayerPoints";
        private const string KeyEliminated = "BoomBa_Arena_Eliminated";
        private const string KeyEndTimestamp = "BoomBa_Arena_EndUtcSec";
        private const string KeyAiPointsPrefix = "BoomBa_Arena_AiPts_";
        private const string KeyKnockoutRewardsClaimed = "BoomBa_Arena_KnockoutRewardsClaimed";
        private const string KeyBracketHistory = "BoomBa_Arena_BracketHistory30";
        public const int BracketHistorySlotCount = 30;

        public static string[] GetBracketHistorySlots()
        {
            var slots = new string[BracketHistorySlotCount];
            string raw = PlayerPrefs.GetString(KeyBracketHistory, "");
            if (!string.IsNullOrEmpty(raw))
            {
                string[] parts = raw.Split('|');
                for (int i = 0; i < Mathf.Min(parts.Length, BracketHistorySlotCount); i++)
                    slots[i] = parts[i] ?? "";
            }
            for (int i = 0; i < BracketHistorySlotCount; i++)
                if (slots[i] == null) slots[i] = "";
            return slots;
        }

        public static void RecordBracketSlot(int slotIndex, string label)
        {
            if (slotIndex < 0 || slotIndex >= BracketHistorySlotCount) return;
            string[] slots = GetBracketHistorySlots();
            slots[slotIndex] = (label ?? "").Replace("|", "/");
            PlayerPrefs.SetString(KeyBracketHistory, string.Join("|", slots));
            PlayerPrefs.Save();
        }

        private struct AiSeed
        {
            public string name;
            public int heroId;
            public int rankId;
            public int level;
            public int basePoints;
        }

        private static readonly AiSeed[] FixedOpponents =
        {
            new AiSeed { name = "VuaBom_VN",   heroId = 5, rankId = 26, level = 48, basePoints = 240 },
            new AiSeed { name = "ThầnLửa99",   heroId = 3, rankId = 24, level = 44, basePoints = 215 },
            new AiSeed { name = "SúnNgơPro",   heroId = 1, rankId = 21, level = 40, basePoints = 195 },
            new AiSeed { name = "TíLùnMaster", heroId = 2, rankId = 19, level = 38, basePoints = 180 },
            new AiSeed { name = "TrẩuTreKing", heroId = 4, rankId = 17, level = 35, basePoints = 165 },
            new AiSeed { name = "PhệDôVIP",    heroId = 6, rankId = 15, level = 33, basePoints = 150 },
            new AiSeed { name = "BôngXinh",    heroId = 7, rankId = 14, level = 31, basePoints = 135 },
            new AiSeed { name = "HỏaLong",     heroId = 3, rankId = 12, level = 29, basePoints = 120 },
            new AiSeed { name = "BăngTâm",     heroId = 1, rankId = 11, level = 27, basePoints = 105 },
            new AiSeed { name = "LôiĐế",       heroId = 5, rankId = 10, level = 25, basePoints = 90 },
            new AiSeed { name = "BãoCát",      heroId = 4, rankId = 8,  level = 22, basePoints = 75 },
            new AiSeed { name = "ĐộcVương",    heroId = 6, rankId = 7,  level = 20, basePoints = 60 },
            new AiSeed { name = "KimCương99",  heroId = 2, rankId = 5,  level = 17, basePoints = 45 },
            new AiSeed { name = "BomberPro",   heroId = 7, rankId = 4,  level = 14, basePoints = 30 },
            new AiSeed { name = "GàConVN",     heroId = 1, rankId = 2,  level = 10, basePoints = 15 }
        };

        public static int CurrentStatus
        {
            get => PlayerPrefs.GetInt(KeyStatus, STATUS_ARENA_GROUP);
            private set { PlayerPrefs.SetInt(KeyStatus, value); PlayerPrefs.Save(); }
        }

        public static int PlayerArenaPoints
        {
            get => Mathf.Max(0, PlayerPrefs.GetInt(KeyPlayerPoints, 0));
            private set { PlayerPrefs.SetInt(KeyPlayerPoints, Mathf.Max(0, value)); PlayerPrefs.Save(); }
        }

        public static bool IsPlayerEliminated
        {
            get => PlayerPrefs.GetInt(KeyEliminated, 0) == 1;
            private set { PlayerPrefs.SetInt(KeyEliminated, value ? 1 : 0); PlayerPrefs.Save(); }
        }

        public static int RemainingSeconds
        {
            get
            {
                long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                string raw = PlayerPrefs.GetString(KeyEndTimestamp, "");
                if (!long.TryParse(raw, out long endSec) || endSec <= now)
                {
                    endSec = now + 24 * 3600;
                    PlayerPrefs.SetString(KeyEndTimestamp, endSec.ToString());
                    PlayerPrefs.Save();
                }
                return (int)Mathf.Clamp(endSec - now, 0, 24 * 3600);
            }
        }

        private static int GetAiPoints(int index)
        {
            return PlayerPrefs.GetInt(KeyAiPointsPrefix + index, FixedOpponents[index].basePoints);
        }

        private static void SetAiPoints(int index, int pts)
        {
            PlayerPrefs.SetInt(KeyAiPointsPrefix + index, Mathf.Max(0, pts));
        }

        public static List<ArenaStandingEntry> GetSortedStandings(out int playerRankIndex)
        {
            var list = new List<ArenaStandingEntry>(16);
            for (int i = 0; i < FixedOpponents.Length; i++)
            {
                var ai = FixedOpponents[i];
                list.Add(new ArenaStandingEntry
                {
                    name = ai.name,
                    points = GetAiPoints(i),
                    heroId = ai.heroId,
                    rankId = ai.rankId,
                    level = ai.level,
                    isPlayer = false
                });
            }

            string pName = string.IsNullOrEmpty(GameSessionConfig.PlayerName) ? "BoomerVN" : GameSessionConfig.PlayerName;
            list.Add(new ArenaStandingEntry
            {
                name = pName,
                points = PlayerArenaPoints,
                heroId = GameSessionConfig.SelectedHeroId,
                rankId = RankSystem.GetCurrentRank().id,
                level = PlayerEconomy.UserLevel,
                isPlayer = true
            });

            list.Sort((a, b) =>
            {
                int cmp = b.points.CompareTo(a.points);
                if (cmp != 0) return cmp;
                if (a.isPlayer != b.isPlayer) return a.isPlayer ? -1 : 1;
                return string.Compare(a.name, b.name, StringComparison.Ordinal);
            });

            playerRankIndex = 1;
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].isPlayer)
                {
                    playerRankIndex = i + 1;
                    break;
                }
            }
            return list;
        }

        public static void SetTournamentStage(int status)
        {
            if (status == STATUS_ARENA_GROUP || status == STATUS_ARENA_GROUP_8 ||
                status == STATUS_ARENA_GROUP_4 || status == STATUS_ARENA_GROUP_2 ||
                status == STATUS_ARENA_END)
            {
                if (GetStageOrder(status) < GetStageOrder(CurrentStatus)) return;
                CurrentStatus = status;
                if (status != STATUS_ARENA_END) IsPlayerEliminated = false;
            }
        }

        private static int GetStageOrder(int status)
        {
            switch (status)
            {
                case STATUS_ARENA_GROUP: return 0;
                case STATUS_ARENA_GROUP_8: return 1;
                case STATUS_ARENA_GROUP_4: return 2;
                case STATUS_ARENA_GROUP_2: return 3;
                case STATUS_ARENA_END: return 4;
                default: return 0;
            }
        }

        private static bool TryClaimKnockoutReward(int status)
        {
            int bit = status == STATUS_ARENA_GROUP_8 ? 1
                    : status == STATUS_ARENA_GROUP_4 ? 2
                    : status == STATUS_ARENA_GROUP_2 ? 4 : 0;
            if (bit == 0) return false;
            int claimed = PlayerPrefs.GetInt(KeyKnockoutRewardsClaimed, 0);
            if ((claimed & bit) != 0) return false;
            PlayerPrefs.SetInt(KeyKnockoutRewardsClaimed, claimed | bit);
            PlayerPrefs.Save();
            return true;
        }

        public static void ResetTournament()
        {
            CurrentStatus = STATUS_ARENA_GROUP;
            PlayerArenaPoints = 0;
            IsPlayerEliminated = false;
            PlayerPrefs.SetInt(KeyKnockoutRewardsClaimed, 0);
            for (int i = 0; i < FixedOpponents.Length; i++)
                SetAiPoints(i, FixedOpponents[i].basePoints);
            long endSec = DateTimeOffset.UtcNow.ToUnixTimeSeconds() + 24 * 3600;
            PlayerPrefs.SetString(KeyEndTimestamp, endSec.ToString());
            PlayerPrefs.Save();
        }

        public static void RecordArenaMatchResult(bool won)
        {
            int st = CurrentStatus;
            if (st == STATUS_ARENA_GROUP)
            {
                if (won)
                {
                    PlayerArenaPoints = PlayerArenaPoints + 30;
                    PlayerEconomy.AddGold(2000);
                    RankSystem.AddMedals(10);
                }
                else
                {
                    PlayerArenaPoints = PlayerArenaPoints + 10;
                    PlayerEconomy.AddGold(500);
                }

                // Simulate lively AI progression in group stage
                for (int i = 0; i < FixedOpponents.Length; i++)
                {
                    if (UnityEngine.Random.value < 0.35f)
                    {
                        int gain = UnityEngine.Random.Range(0, 16);
                        SetAiPoints(i, GetAiPoints(i) + gain);
                    }
                }
                PlayerPrefs.Save();
            }
            else if (st == STATUS_ARENA_GROUP_8 || st == STATUS_ARENA_GROUP_4 || st == STATUS_ARENA_GROUP_2)
            {
                if (won)
                {
                    if (!TryClaimKnockoutReward(st)) return;
                    if (st == STATUS_ARENA_GROUP_8)
                    {
                        PlayerEconomy.AddGold(3000);
                        RankSystem.AddMedals(20);
                        RecordBracketSlot(16, string.IsNullOrEmpty(GameSessionConfig.PlayerName) ? "BoomerVN" : GameSessionConfig.PlayerName);
                        CurrentStatus = STATUS_ARENA_GROUP_4;
                    }
                    else if (st == STATUS_ARENA_GROUP_4)
                    {
                        PlayerEconomy.AddGold(5000);
                        RankSystem.AddMedals(40);
                        RecordBracketSlot(24, string.IsNullOrEmpty(GameSessionConfig.PlayerName) ? "BoomerVN" : GameSessionConfig.PlayerName);
                        CurrentStatus = STATUS_ARENA_GROUP_2;
                    }
                    else
                    {
                        PlayerEconomy.AddGold(10000);
                        RankSystem.AddMedals(100);
                        RecordBracketSlot(29, string.IsNullOrEmpty(GameSessionConfig.PlayerName) ? "BoomerVN" : GameSessionConfig.PlayerName);
                        CurrentStatus = STATUS_ARENA_END;
                    }
                }
                else
                {
                    IsPlayerEliminated = true;
                    int elimSlot = st == STATUS_ARENA_GROUP_8 ? 0 : (st == STATUS_ARENA_GROUP_4 ? 16 : 24);
                    RecordBracketSlot(elimSlot, (string.IsNullOrEmpty(GameSessionConfig.PlayerName) ? "BoomerVN" : GameSessionConfig.PlayerName) + " (Loại)");
                    CurrentStatus = STATUS_ARENA_END;
                    PlayerEconomy.AddGold(1000);
                }
            }
        }

        public static MatchedOpponentInfo RollMatchOpponent(bool isArena)
        {
            int idx = isArena
                ? UnityEngine.Random.Range(0, Mathf.Min(8, FixedOpponents.Length))
                : UnityEngine.Random.Range(0, FixedOpponents.Length);
            var ai = FixedOpponents[idx];
            var info = new MatchedOpponentInfo
            {
                name = ai.name,
                heroId = ai.heroId,
                rankId = ai.rankId,
                level = ai.level
            };
            GameSessionConfig.MatchedOpponentName = info.name;
            GameSessionConfig.MatchedOpponentHeroId = info.heroId;
            return info;
        }
    }
}
