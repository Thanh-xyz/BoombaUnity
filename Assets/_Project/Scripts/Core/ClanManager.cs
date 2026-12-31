using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace BoomBa.Core
{
    [Serializable]
    public class ClanConfigEntry
    {
        public int level;
        public int member;
        public int exp;
    }

    [Serializable]
    public class ClanSummaryEntry
    {
        public int id;
        public string name;
        public string slogan;
        public int level;
        public int memberCount;
        public int maxMembers;
        public int flagId;
        public int score;
        public bool isPlayerClan;
    }

    [Serializable]
    public class ClanMemberEntry
    {
        public string name;
        public bool isLeader;
        public int level;
        public int checkInCount;
        public bool isMe;
    }

    [Serializable]
    public class ClanWarGateRankEntry
    {
        public int clanId;
        public string clanName;
        public int flagId;
        public int points;
        public bool isPlayerClan;
    }

    public static class ClanManager
    {
        public const int CreateClanCostGem = 2000;
        public const int CreateClanMinLevel = 10;
        public const int MaxClanLevel = 40;
        public const int TotalWarGates = 11;

        private const string KeyHasClan = "BoomBa_Clan_Has";
        private const string KeyClanId = "BoomBa_Clan_Id";
        private const string KeyClanName = "BoomBa_Clan_Name";
        private const string KeyClanSlogan = "BoomBa_Clan_Slogan";
        private const string KeyClanFlag = "BoomBa_Clan_Flag";
        private const string KeyClanLevel = "BoomBa_Clan_Level";
        private const string KeyClanExp = "BoomBa_Clan_Exp";
        private const string KeyClanMedals = "BoomBa_Clan_Medals";
        private const string KeyIsLeader = "BoomBa_Clan_IsLeader";
        private const string KeyLastCheckIn = "BoomBa_Clan_LastCheckIn";
        private const string KeyCheckInCount = "BoomBa_Clan_CheckInCount";
        private const string KeyWarGatePrefix = "BoomBa_Clan_WarGatePts_";

        [Serializable] private class ClanConfigWrapper { public ClanConfigEntry[] items; }

        private static bool _configLoaded;
        private static readonly List<ClanConfigEntry> _configs = new List<ClanConfigEntry>();

        private static readonly ClanSummaryEntry[] FixedAiClans =
        {
            new ClanSummaryEntry { id = 1001, name = "Hỏa Long Bang",  slogan = "Bùng cháy mọi chiến trường!", level = 12, memberCount = 24, maxMembers = 26, flagId = 1,  score = 4820 },
            new ClanSummaryEntry { id = 1002, name = "BoomBáVN",       slogan = "Đoàn kết là sức mạnh!",       level = 10, memberCount = 21, maxMembers = 24, flagId = 2,  score = 4150 },
            new ClanSummaryEntry { id = 1003, name = "Thiên Địa Hội",  slogan = "Chinh phục 11 lãnh thổ!",     level = 9,  memberCount = 19, maxMembers = 23, flagId = 3,  score = 3690 },
            new ClanSummaryEntry { id = 1004, name = "Sún Ngơ Team",   slogan = "Vui là chính, thắng là mười!",level = 8,  memberCount = 18, maxMembers = 22, flagId = 4,  score = 3200 },
            new ClanSummaryEntry { id = 1005, name = "Tí Lùn Club",    slogan = "Nhỏ nhưng có võ!",            level = 7,  memberCount = 17, maxMembers = 21, flagId = 5,  score = 2780 },
            new ClanSummaryEntry { id = 1006, name = "Bá Vương Hội",   slogan = "Thống trị Đấu Trường!",       level = 6,  memberCount = 16, maxMembers = 20, flagId = 7,  score = 2310 },
            new ClanSummaryEntry { id = 1007, name = "Ngũ Hành Môn",   slogan = "Tương sinh tương khắc!",      level = 4,  memberCount = 14, maxMembers = 18, flagId = 9,  score = 1650 },
            new ClanSummaryEntry { id = 1008, name = "Vô Song Bang",   slogan = "Chiến hữu bốn phương!",       level = 3,  memberCount = 12, maxMembers = 17, flagId = 11, score = 1120 }
        };

        public static void EnsureConfigLoaded()
        {
            if (_configLoaded) return;
            _configLoaded = true;
            _configs.Clear();

            string path = BoomBaAssetPaths.ResolveAssetPath("Database", "clan_config.json");
            if (!File.Exists(path)) return;
            try
            {
                string raw = File.ReadAllText(path);
                if (raw.Length > 0 && raw[0] == '\uFEFF') raw = raw.Substring(1);
                var w = JsonUtility.FromJson<ClanConfigWrapper>("{\"items\":" + raw.Trim() + "}");
                if (w != null && w.items != null) _configs.AddRange(w.items);
            }
            catch (Exception ex) { Debug.LogWarning($"[ClanManager] clan_config.json error: {ex.Message}"); }
        }

        public static int GetMaxMembersForLevel(int level)
        {
            EnsureConfigLoaded();
            int lv = Mathf.Clamp(level, 1, MaxClanLevel);
            for (int i = 0; i < _configs.Count; i++)
                if (_configs[i].level == lv) return _configs[i].member;
            return Mathf.Min(50, 14 + lv);
        }

        public static int GetExpRequiredForNextLevel(int level)
        {
            EnsureConfigLoaded();
            int nextLv = level + 1;
            if (nextLv > MaxClanLevel) return 0;
            for (int i = 0; i < _configs.Count; i++)
                if (_configs[i].level == nextLv) return _configs[i].exp;
            return 400;
        }

        public static bool HasClan
        {
            get => PlayerPrefs.GetInt(KeyHasClan, 0) == 1;
            private set { PlayerPrefs.SetInt(KeyHasClan, value ? 1 : 0); PlayerPrefs.Save(); }
        }

        public static int ClanId
        {
            get => PlayerPrefs.GetInt(KeyClanId, 0);
            private set { PlayerPrefs.SetInt(KeyClanId, value); PlayerPrefs.Save(); }
        }

        public static string ClanName
        {
            get => PlayerPrefs.GetString(KeyClanName, "");
            private set { PlayerPrefs.SetString(KeyClanName, value ?? ""); PlayerPrefs.Save(); }
        }

        public static string ClanSlogan
        {
            get => PlayerPrefs.GetString(KeyClanSlogan, "");
            private set { PlayerPrefs.SetString(KeyClanSlogan, value ?? ""); PlayerPrefs.Save(); }
        }

        public static int ClanFlagId
        {
            get => Mathf.Clamp(PlayerPrefs.GetInt(KeyClanFlag, 1), 1, 13);
            private set { PlayerPrefs.SetInt(KeyClanFlag, Mathf.Clamp(value, 1, 13)); PlayerPrefs.Save(); }
        }

        public static int ClanLevel
        {
            get => Mathf.Clamp(PlayerPrefs.GetInt(KeyClanLevel, 1), 1, MaxClanLevel);
            private set { PlayerPrefs.SetInt(KeyClanLevel, Mathf.Clamp(value, 1, MaxClanLevel)); PlayerPrefs.Save(); }
        }

        public static int ClanExp
        {
            get => Mathf.Max(0, PlayerPrefs.GetInt(KeyClanExp, 0));
            private set { PlayerPrefs.SetInt(KeyClanExp, Mathf.Max(0, value)); PlayerPrefs.Save(); }
        }

        public static int ClanMedals
        {
            get => Mathf.Max(0, PlayerPrefs.GetInt(KeyClanMedals, 0));
            private set { PlayerPrefs.SetInt(KeyClanMedals, Mathf.Max(0, value)); PlayerPrefs.Save(); }
        }

        public static bool IsLeader
        {
            get => PlayerPrefs.GetInt(KeyIsLeader, 0) == 1;
            private set { PlayerPrefs.SetInt(KeyIsLeader, value ? 1 : 0); PlayerPrefs.Save(); }
        }

        public static string LastCheckInDate
        {
            get => PlayerPrefs.GetString(KeyLastCheckIn, "");
            private set { PlayerPrefs.SetString(KeyLastCheckIn, value ?? ""); PlayerPrefs.Save(); }
        }

        public static int CheckInCount
        {
            get => Mathf.Max(0, PlayerPrefs.GetInt(KeyCheckInCount, 0));
            private set { PlayerPrefs.SetInt(KeyCheckInCount, Mathf.Max(0, value)); PlayerPrefs.Save(); }
        }

        public static void AddClanExp(int amount)
        {
            if (amount <= 0 || !HasClan) return;
            int exp = ClanExp + amount;
            int lv = ClanLevel;
            while (lv < MaxClanLevel)
            {
                int req = GetExpRequiredForNextLevel(lv);
                if (req > 0 && exp >= req)
                {
                    exp -= req;
                    lv++;
                }
                else break;
            }
            ClanLevel = lv;
            ClanExp = exp;
        }

        public static bool TryCreateClan(string name, string slogan, int flagId, out string error)
        {
            error = "";
            if (HasClan) { error = "Bạn đã ở trong một Bang hội!"; return false; }
            if (PlayerEconomy.UserLevel < CreateClanMinLevel)
            {
                error = "Cần đạt cấp 10 để thành lập Bang hội!";
                return false;
            }
            string cleanName = (name ?? "").Trim();
            string cleanSlogan = (slogan ?? "").Trim();
            if (cleanName.Length < 2) { error = "Tên Bang phải có ít nhất 2 ký tự!"; return false; }
            if (string.IsNullOrEmpty(cleanSlogan)) { error = "Vui lòng nhập khẩu hiệu Bang!"; return false; }
            if (!PlayerEconomy.TrySpendGem(CreateClanCostGem))
            {
                error = $"Cần {CreateClanCostGem:N0} Kim cương để thành lập Bang!";
                return false;
            }

            HasClan = true;
            ClanId = 2000 + UnityEngine.Random.Range(1, 899);
            ClanName = cleanName;
            ClanSlogan = cleanSlogan;
            ClanFlagId = Mathf.Clamp(flagId, 1, 13);
            ClanLevel = 1;
            ClanExp = 0;
            IsLeader = true;
            LastCheckInDate = "";
            CheckInCount = 0;
            return true;
        }

        public static List<ClanSummaryEntry> GetSuggestedClans()
        {
            EnsureConfigLoaded();
            var list = new List<ClanSummaryEntry>(FixedAiClans.Length);
            for (int i = 0; i < FixedAiClans.Length; i++)
            {
                var c = FixedAiClans[i];
                list.Add(new ClanSummaryEntry
                {
                    id = c.id,
                    name = c.name,
                    slogan = c.slogan,
                    level = c.level,
                    memberCount = c.memberCount,
                    maxMembers = GetMaxMembersForLevel(c.level),
                    flagId = c.flagId,
                    score = c.score,
                    isPlayerClan = false
                });
            }
            return list;
        }

        public static List<ClanSummaryEntry> SearchClans(string query, bool byId)
        {
            var all = GetSuggestedClans();
            string q = (query ?? "").Trim();
            if (string.IsNullOrEmpty(q)) return all;

            var result = new List<ClanSummaryEntry>();
            for (int i = 0; i < all.Count; i++)
            {
                if (byId)
                {
                    if (all[i].id.ToString().Contains(q)) result.Add(all[i]);
                }
                else
                {
                    if (all[i].name.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0) result.Add(all[i]);
                }
            }
            return result;
        }

        public static bool JoinClan(int clanId)
        {
            if (HasClan) return false;
            for (int i = 0; i < FixedAiClans.Length; i++)
            {
                if (FixedAiClans[i].id == clanId)
                {
                    var c = FixedAiClans[i];
                    HasClan = true;
                    ClanId = c.id;
                    ClanName = c.name;
                    ClanSlogan = c.slogan;
                    ClanFlagId = c.flagId;
                    ClanLevel = c.level;
                    ClanExp = 0;
                    IsLeader = false;
                    return true;
                }
            }
            return false;
        }

        public static void LeaveClan()
        {
            HasClan = false;
            ClanId = 0;
            ClanName = "";
            ClanSlogan = "";
            IsLeader = false;
        }

        public static void UpdateClanSettings(string slogan, int flagId)
        {
            if (!HasClan) return;
            if (!string.IsNullOrWhiteSpace(slogan)) ClanSlogan = slogan.Trim();
            ClanFlagId = Mathf.Clamp(flagId, 1, 13);
        }

        public static bool CanCheckInToday()
        {
            if (!HasClan) return false;
            string today = DateTime.Now.ToString("yyyy-MM-dd");
            return LastCheckInDate != today;
        }

        public static bool TryCheckIn(out int expGain, out int goldGain, out int clanMedalGain)
        {
            expGain = 0; goldGain = 0; clanMedalGain = 0;
            if (!CanCheckInToday()) return false;

            expGain = 100;
            goldGain = 2000;
            clanMedalGain = 10;

            LastCheckInDate = DateTime.Now.ToString("yyyy-MM-dd");
            CheckInCount = CheckInCount + 1;
            AddClanExp(expGain);
            PlayerEconomy.AddGold(goldGain);
            ClanMedals = ClanMedals + clanMedalGain;
            return true;
        }

        public static int GetGatePoints(int gateId)
        {
            return Mathf.Max(0, PlayerPrefs.GetInt(KeyWarGatePrefix + Mathf.Clamp(gateId, 1, TotalWarGates), 0));
        }

        public static int GetTotalWarClanPoints()
        {
            int sum = 0;
            for (int i = 1; i <= TotalWarGates; i++) sum += GetGatePoints(i);
            return sum;
        }

        [Serializable]
        public class WarClanHistoryEntry
        {
            public int gateId;
            public bool won;
            public int points;
            public string dateUtc;
        }

        [Serializable]
        private class WarClanHistoryWrapper
        {
            public List<WarClanHistoryEntry> entries = new List<WarClanHistoryEntry>();
        }

        private const string KeyWarClanHistoryJson = "BoomBa_WarClanHistoryJson";

        public static List<WarClanHistoryEntry> GetWarClanHistory()
        {
            string json = PlayerPrefs.GetString(KeyWarClanHistoryJson, "");
            if (string.IsNullOrEmpty(json)) return new List<WarClanHistoryEntry>();
            try
            {
                var w = JsonUtility.FromJson<WarClanHistoryWrapper>(json);
                return w != null && w.entries != null ? w.entries : new List<WarClanHistoryEntry>();
            }
            catch
            {
                return new List<WarClanHistoryEntry>();
            }
        }

        public static void GetWarClanPersonalStats(out int totalBattles, out int totalWins, out int totalPoints)
        {
            var hist = GetWarClanHistory();
            totalBattles = hist.Count;
            totalWins = 0;
            totalPoints = 0;
            for (int i = 0; i < hist.Count; i++)
            {
                if (hist[i].won) totalWins++;
                totalPoints += Mathf.Max(0, hist[i].points);
            }
        }

        public static void RecordWarClanBattle(int gateId, bool won)
        {
            if (!HasClan) return;

            int g = Mathf.Clamp(gateId, 1, TotalWarGates);
            int ptsGain = won ? 50 : 15;
            int expGain = won ? 150 : 50;
            int goldGain = won ? 3000 : 800;
            int medalGain = won ? 20 : 0;

            PlayerPrefs.SetInt(KeyWarGatePrefix + g, GetGatePoints(g) + ptsGain);

            var hist = GetWarClanHistory();
            hist.Add(new WarClanHistoryEntry
            {
                gateId = g,
                won = won,
                points = ptsGain,
                dateUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm")
            });
            if (hist.Count > 50) hist.RemoveRange(0, hist.Count - 50);
            PlayerPrefs.SetString(KeyWarClanHistoryJson, JsonUtility.ToJson(new WarClanHistoryWrapper { entries = hist }));
            PlayerPrefs.Save();

            AddClanExp(expGain);
            PlayerEconomy.AddGold(goldGain);
            if (medalGain > 0) ClanMedals = ClanMedals + medalGain;
        }

        public static List<ClanWarGateRankEntry> GetGateStandings(int gateId, out int myClanRank)
        {
            int g = Mathf.Clamp(gateId, 1, TotalWarGates);
            var list = new List<ClanWarGateRankEntry>();
            for (int i = 0; i < 6 && i < FixedAiClans.Length; i++)
            {
                var c = FixedAiClans[i];
                int basePts = Mathf.Max(20, (6 - i) * 45 + (g * 7 % 25));
                if (HasClan && ClanId == c.id) continue;
                list.Add(new ClanWarGateRankEntry
                {
                    clanId = c.id,
                    clanName = c.name,
                    flagId = c.flagId,
                    points = basePts,
                    isPlayerClan = false
                });
            }

            if (HasClan)
            {
                list.Add(new ClanWarGateRankEntry
                {
                    clanId = ClanId,
                    clanName = ClanName,
                    flagId = ClanFlagId,
                    points = GetGatePoints(g),
                    isPlayerClan = true
                });
            }

            list.Sort((a, b) =>
            {
                int cmp = b.points.CompareTo(a.points);
                if (cmp != 0) return cmp;
                return a.isPlayerClan ? -1 : (b.isPlayerClan ? 1 : string.Compare(a.clanName, b.clanName, StringComparison.Ordinal));
            });

            myClanRank = 0;
            for (int i = 0; i < list.Count; i++)
                if (list[i].isPlayerClan) { myClanRank = i + 1; break; }
            return list;
        }

        public static List<ClanSummaryEntry> GetTopClans(out int myClanRank)
        {
            var list = GetSuggestedClans();
            if (HasClan)
            {
                list.RemoveAll(c => c.id == ClanId);
                list.Add(new ClanSummaryEntry
                {
                    id = ClanId,
                    name = ClanName,
                    slogan = ClanSlogan,
                    level = ClanLevel,
                    memberCount = GetClanMembers().Count,
                    maxMembers = GetMaxMembersForLevel(ClanLevel),
                    flagId = ClanFlagId,
                    score = ClanExp + GetTotalWarClanPoints(),
                    isPlayerClan = true
                });
            }

            list.Sort((a, b) =>
            {
                int cmpLv = b.level.CompareTo(a.level);
                if (cmpLv != 0) return cmpLv;
                int cmpScore = b.score.CompareTo(a.score);
                if (cmpScore != 0) return cmpScore;
                return a.isPlayerClan ? -1 : (b.isPlayerClan ? 1 : string.Compare(a.name, b.name, StringComparison.Ordinal));
            });

            myClanRank = 0;
            for (int i = 0; i < list.Count; i++)
                if (list[i].isPlayerClan) { myClanRank = i + 1; break; }
            return list;
        }

        public static List<ClanMemberEntry> GetClanMembers()
        {
            string pName = string.IsNullOrEmpty(GameSessionConfig.PlayerName) ? "BoomerVN" : GameSessionConfig.PlayerName;
            var list = new List<ClanMemberEntry>
            {
                new ClanMemberEntry { name = pName, isLeader = IsLeader, level = PlayerEconomy.UserLevel, checkInCount = CheckInCount, isMe = true },
                new ClanMemberEntry { name = "HỏaLong", isLeader = !IsLeader, level = 28, checkInCount = 12, isMe = false },
                new ClanMemberEntry { name = "BôngXinh", isLeader = false, level = 25, checkInCount = 9, isMe = false },
                new ClanMemberEntry { name = "LôiĐế", isLeader = false, level = 22, checkInCount = 7, isMe = false },
                new ClanMemberEntry { name = "BăngTâm", isLeader = false, level = 19, checkInCount = 5, isMe = false }
            };
            return list;
        }
    }
}
