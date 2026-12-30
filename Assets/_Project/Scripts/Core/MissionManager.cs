using System;
using UnityEngine;

namespace BoomBa.Core
{
    public enum MissionEventType
    {
        PlayMatch = 0,
        WinMatch = 1,
        PlaceBombs = 2,
        KillMonsters = 3,
        UpgradeAny = 4
    }

    public static class MissionManager
    {
        public const int StateNotComplete = 0;
        public const int StateComplete = 1;
        public const int StateReceived = 3;

        private const string KeyDate = "BoomBa_MissionDate";
        private const string KeyProgPrefix = "BoomBa_MissionProg_";
        private const string KeyStatePrefix = "BoomBa_MissionState_";

        public struct MissionDef
        {
            public int id;
            public MissionEventType type;
            public string title;
            public int required;
            public int rewardGold;
            public int rewardGem;
        }

        public static readonly MissionDef[] Missions =
        {
            new MissionDef { id = 0, type = MissionEventType.PlayMatch,    title = "Chơi 1 trận đấu",     required = 1,  rewardGold = 5000,  rewardGem = 10 },
            new MissionDef { id = 1, type = MissionEventType.WinMatch,     title = "Thắng 1 trận đấu",    required = 1,  rewardGold = 10000, rewardGem = 15 },
            new MissionDef { id = 2, type = MissionEventType.PlaceBombs,   title = "Đặt 10 quả bom",      required = 10, rewardGold = 8000,  rewardGem = 10 },
            new MissionDef { id = 3, type = MissionEventType.KillMonsters, title = "Diệt 3 quái vật",     required = 3,  rewardGold = 12000, rewardGem = 20 },
            new MissionDef { id = 4, type = MissionEventType.UpgradeAny,   title = "Nâng cấp 1 lần",      required = 1,  rewardGold = 15000, rewardGem = 25 },
        };

        private static void EnsureDailyReset()
        {
            string today = DateTime.Now.ToString("yyyy-MM-dd");
            if (PlayerPrefs.GetString(KeyDate, "") != today)
            {
                PlayerPrefs.SetString(KeyDate, today);
                for (int i = 0; i < Missions.Length; i++)
                {
                    PlayerPrefs.SetInt(KeyProgPrefix + i, 0);
                    PlayerPrefs.SetInt(KeyStatePrefix + i, StateNotComplete);
                }
                PlayerPrefs.Save();
            }
        }

        public static int GetProgress(int id) { EnsureDailyReset(); return PlayerPrefs.GetInt(KeyProgPrefix + id, 0); }
        public static int GetState(int id) { EnsureDailyReset(); return PlayerPrefs.GetInt(KeyStatePrefix + id, StateNotComplete); }

        public static void ReportEvent(MissionEventType type, int amount = 1)
        {
            if (amount <= 0) return;
            EnsureDailyReset();
            for (int i = 0; i < Missions.Length; i++)
            {
                if (Missions[i].type != type) continue;
                int state = GetState(i);
                if (state == StateReceived) continue;
                int prog = Mathf.Min(Missions[i].required, GetProgress(i) + amount);
                PlayerPrefs.SetInt(KeyProgPrefix + i, prog);
                if (prog >= Missions[i].required)
                    PlayerPrefs.SetInt(KeyStatePrefix + i, StateComplete);
            }
            PlayerPrefs.Save();
        }

        public static bool ClaimReward(int id, out int gold, out int gem)
        {
            gold = 0; gem = 0;
            EnsureDailyReset();
            if (id < 0 || id >= Missions.Length) return false;
            if (GetState(id) != StateComplete) return false;

            gold = Missions[id].rewardGold;
            gem = Missions[id].rewardGem;
            PlayerEconomy.AddGold(gold);
            PlayerEconomy.AddGem(gem);
            PlayerPrefs.SetInt(KeyStatePrefix + id, StateReceived);
            PlayerPrefs.Save();
            return true;
        }

        public static bool HasClaimableMission
        {
            get
            {
                EnsureDailyReset();
                for (int i = 0; i < Missions.Length; i++)
                    if (GetState(i) == StateComplete) return true;
                return false;
            }
        }
    }
}
