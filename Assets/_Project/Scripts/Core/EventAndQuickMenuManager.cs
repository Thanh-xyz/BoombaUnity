using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace BoomBa.Core
{
    public class EventMilestone
    {
        public int target;
        public int gold;
        public int gem;
        public int stamina;
        public int sweepTickets;
        public string desc;
    }

    public class EventDefinition
    {
        public int id;
        public string title;
        public string timeRange;
        public string desc;
        public Func<int> getProgress;
        public EventMilestone[] milestones;
    }

    [Serializable]
    public class QuickMenuCategory
    {
        public int id;
        public string name;
        public int[] functions;
    }

    [Serializable]
    public class QuickMenuFunc
    {
        public int id;
        public string name;
        public string desc;
    }

    public static class EventAndQuickMenuManager
    {
        private const string KeyEvtClaimPrefix = "BoomBa_EvtClaim_";
        private const string KeyFirstRecharged = "BoomBa_FirstRecharged";
        private const string KeyFirstRechargeClaimed = "BoomBa_FirstRechargeClaimed";
        private const string KeyHideFirstRechDate = "BoomBa_HideFirstRechDate";

        [Serializable]
        private class QuickMenuRoot
        {
            public QuickMenuCategory[] QuickMenu;
            public QuickMenuFunc[] Functions;
        }

        private static EventDefinition[] _events;
        private static bool _qmLoaded;
        private static readonly List<QuickMenuCategory> _categories = new List<QuickMenuCategory>();
        private static readonly Dictionary<int, QuickMenuFunc> _funcMap = new Dictionary<int, QuickMenuFunc>();

        // ==================== 1. EVENTS ====================
        public static IReadOnlyList<EventDefinition> GetEvents()
        {
            if (_events == null)
            {
                _events = new[]
                {
                    new EventDefinition
                    {
                        id = 0,
                        title = "Tiêu Kim Cương Tích Lũy",
                        timeRange = "Sự kiện tuần • Đang diễn ra",
                        desc = "Tiêu Kim Cương trong Cửa hàng, Vòng quay hoặc Rương báu để nhận quà hoàn trả cực lớn!",
                        getProgress = () => PlayerEconomy.TotalGemSpent,
                        milestones = new[]
                        {
                            new EventMilestone { target = 100,  gold = 10000, gem = 20,  stamina = 10, sweepTickets = 5,  desc = "Tiêu tích lũy 100 Gem" },
                            new EventMilestone { target = 300,  gold = 25000, gem = 60,  stamina = 15, sweepTickets = 10, desc = "Tiêu tích lũy 300 Gem" },
                            new EventMilestone { target = 1000, gold = 80000, gem = 250, stamina = 30, sweepTickets = 20, desc = "Tiêu tích lũy 1,000 Gem" }
                        }
                    },
                    new EventDefinition
                    {
                        id = 1,
                        title = "Đua Cấp Tân Thủ",
                        timeRange = "Mở máy chủ • Vĩnh viễn",
                        desc = "Chơi trận và hoàn thành chiến dịch để tăng cấp nhân vật, nhận ngay Vàng và Kim Cương!",
                        getProgress = () => PlayerEconomy.UserLevel,
                        milestones = new[]
                        {
                            new EventMilestone { target = 2,  gold = 15000, gem = 30,  stamina = 10, sweepTickets = 5,  desc = "Đạt nhân vật cấp 2" },
                            new EventMilestone { target = 5,  gold = 35000, gem = 80,  stamina = 20, sweepTickets = 10, desc = "Đạt nhân vật cấp 5" },
                            new EventMilestone { target = 10, gold = 90000, gem = 200, stamina = 30, sweepTickets = 20, desc = "Đạt nhân vật cấp 10" }
                        }
                    },
                    new EventDefinition
                    {
                        id = 2,
                        title = "Đua Cúp Đấu Trường",
                        timeRange = "Mùa giải PvP • Đang diễn ra",
                        desc = "Tham gia Đấu Xếp Hạng để tích lũy Cúp, chinh phục bảng vàng và rinh quà!",
                        getProgress = () => RankSystem.Trophy,
                        milestones = new[]
                        {
                            new EventMilestone { target = 100,  gold = 12000, gem = 25,  stamina = 10, sweepTickets = 5,  desc = "Đạt 100 Cúp Xếp Hạng" },
                            new EventMilestone { target = 500,  gold = 30000, gem = 75,  stamina = 15, sweepTickets = 10, desc = "Đạt 500 Cúp Xếp Hạng" },
                            new EventMilestone { target = 1500, gold = 75000, gem = 200, stamina = 30, sweepTickets = 15, desc = "Đạt 1,500 Cúp Xếp Hạng" }
                        }
                    },
                    new EventDefinition
                    {
                        id = 3,
                        title = "Điểm Danh 7 Ngày",
                        timeRange = "Phúc lợi hàng tuần",
                        desc = "Đăng nhập và điểm danh đều đặn mỗi ngày để nhận thêm Vé Càn Quét, Thể Lực và Gem!",
                        getProgress = () => PlayerEconomy.DailyClaimedCount,
                        milestones = new[]
                        {
                            new EventMilestone { target = 1, gold = 10000, gem = 20,  stamina = 10, sweepTickets = 5,  desc = "Điểm danh 1 ngày" },
                            new EventMilestone { target = 3, gold = 30000, gem = 50,  stamina = 20, sweepTickets = 10, desc = "Điểm danh 3 ngày" },
                            new EventMilestone { target = 7, gold = 100000, gem = 150, stamina = 30, sweepTickets = 25, desc = "Điểm danh đủ 7 ngày" }
                        }
                    }
                };
            }
            return _events;
        }

        public static bool IsMilestoneClaimed(int eventId, int milestoneIdx)
        {
            return PlayerPrefs.GetInt($"{KeyEvtClaimPrefix}{eventId}_{milestoneIdx}", 0) == 1;
        }

        public static bool CanClaimMilestone(int eventId, int milestoneIdx)
        {
            var evs = GetEvents();
            if (eventId < 0 || eventId >= evs.Count) return false;
            var ev = evs[eventId];
            if (milestoneIdx < 0 || milestoneIdx >= ev.milestones.Length) return false;
            if (IsMilestoneClaimed(eventId, milestoneIdx)) return false;
            int prog = ev.getProgress != null ? ev.getProgress() : 0;
            return prog >= ev.milestones[milestoneIdx].target;
        }

        public static bool TryClaimMilestone(int eventId, int milestoneIdx, out string rewardSummary)
        {
            rewardSummary = "";
            if (!CanClaimMilestone(eventId, milestoneIdx)) return false;

            var m = GetEvents()[eventId].milestones[milestoneIdx];
            PlayerPrefs.SetInt($"{KeyEvtClaimPrefix}{eventId}_{milestoneIdx}", 1);
            PlayerPrefs.Save();

            if (m.gold > 0) PlayerEconomy.AddGold(m.gold);
            if (m.gem > 0) PlayerEconomy.AddGem(m.gem);
            if (m.stamina > 0) PlayerEconomy.AddStamina(m.stamina);
            if (m.sweepTickets > 0) PlayerEconomy.AddSweepTickets(m.sweepTickets);

            rewardSummary = $"+{m.gold:N0} Gold, +{m.gem} Gem, +{m.stamina} Thể lực, +{m.sweepTickets} Vé quét";
            return true;
        }

        public static bool HasAnyClaimableEvent
        {
            get
            {
                var evs = GetEvents();
                for (int i = 0; i < evs.Count; i++)
                    for (int j = 0; j < evs[i].milestones.Length; j++)
                        if (CanClaimMilestone(i, j)) return true;
                return false;
            }
        }

        // ==================== 2. FIRST RECHARGE ====================
        public static bool HasFirstRecharged
        {
            get => PlayerPrefs.GetInt(KeyFirstRecharged, 0) == 1;
            private set { PlayerPrefs.SetInt(KeyFirstRecharged, value ? 1 : 0); PlayerPrefs.Save(); }
        }

        public static bool HasClaimedFirstRecharge
        {
            get => PlayerPrefs.GetInt(KeyFirstRechargeClaimed, 0) == 1;
            private set { PlayerPrefs.SetInt(KeyFirstRechargeClaimed, value ? 1 : 0); PlayerPrefs.Save(); }
        }

        public static bool HideFirstRechargeToday
        {
            get => PlayerPrefs.GetString(KeyHideFirstRechDate, "") == DateTime.Now.ToString("yyyy-MM-dd");
            set
            {
                PlayerPrefs.SetString(KeyHideFirstRechDate, value ? DateTime.Now.ToString("yyyy-MM-dd") : "");
                PlayerPrefs.Save();
            }
        }

        public static void SimulateRechargePack(int gemAmount)
        {
            if (gemAmount > 0) PlayerEconomy.AddGem(gemAmount);
            HasFirstRecharged = true;
        }

        public static bool TryClaimFirstRechargeReward(out string msg)
        {
            msg = "";
            if (!HasFirstRecharged) { msg = "Bạn cần nạp lần đầu trước khi nhận quà!"; return false; }
            if (HasClaimedFirstRecharge) { msg = "Bạn đã nhận Quà Nạp Lần Đầu rồi!"; return false; }

            HasClaimedFirstRecharge = true;
            PlayerEconomy.AddGold(50000);
            PlayerEconomy.AddGem(200);
            msg = "Nhận Quà Nạp Đầu thành công! +50,000 Gold & +200 Gem!";
            return true;
        }

        // ==================== 3. QUICK MENU (quick_menu.json) ====================
        public static void EnsureQuickMenuLoaded()
        {
            if (_qmLoaded) return;
            _qmLoaded = true;
            _categories.Clear();
            _funcMap.Clear();

            string path = Path.Combine(Application.dataPath, "BoomBaAssets", "Database", "quick_menu.json");
            if (!File.Exists(path)) return;
            try
            {
                string raw = File.ReadAllText(path);
                if (raw.Length > 0 && raw[0] == '\uFEFF') raw = raw.Substring(1);
                var root = JsonUtility.FromJson<QuickMenuRoot>(raw.Trim());
                if (root != null)
                {
                    if (root.QuickMenu != null) _categories.AddRange(root.QuickMenu);
                    if (root.Functions != null)
                        foreach (var f in root.Functions) _funcMap[f.id] = f;
                }
            }
            catch (Exception ex) { Debug.LogWarning($"[EventAndQuickMenuManager] quick_menu.json error: {ex.Message}"); }
        }

        public static IReadOnlyList<QuickMenuCategory> GetCategories()
        {
            EnsureQuickMenuLoaded();
            return _categories;
        }

        public static QuickMenuFunc GetFunctionById(int funcId)
        {
            EnsureQuickMenuLoaded();
            return _funcMap.TryGetValue(funcId, out var f) ? f : null;
        }

        public static int TotalFunctionCount
        {
            get { EnsureQuickMenuLoaded(); return _funcMap.Count; }
        }
    }
}
