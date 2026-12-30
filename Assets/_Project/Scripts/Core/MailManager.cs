using System;
using System.Collections.Generic;
using UnityEngine;

namespace BoomBa.Core
{
    [Serializable]
    public class MailItem
    {
        public string id;
        public string title;
        public string body;
        public int gold;
        public int gem;
        public bool isRead;
        public bool isClaimed;
        public long createdTicks;
    }

    public static class MailManager
    {
        private const string KeyMailJson = "BoomBa_InboxJson";

        [Serializable] private class MailWrapper { public List<MailItem> mails = new List<MailItem>(); }

        private static List<MailItem> _cache;

        private static void EnsureLoaded()
        {
            if (_cache != null) return;
            string json = PlayerPrefs.GetString(KeyMailJson, "");
            if (!string.IsNullOrEmpty(json))
            {
                try
                {
                    var w = JsonUtility.FromJson<MailWrapper>(json);
                    if (w != null && w.mails != null) _cache = w.mails;
                }
                catch { }
            }

            if (_cache == null)
            {
                _cache = new List<MailItem>
                {
                    new MailItem
                    {
                        id = "welcome_01",
                        title = "Chào mừng tới BoomBa!",
                        body = "Cảm ơn bạn đã tham gia BoomBa! Tặng bạn quà khởi đầu để nâng cấp Bom & Phụ kiện.",
                        gold = 20000,
                        gem = 50,
                        isRead = false,
                        isClaimed = false,
                        createdTicks = DateTime.UtcNow.Ticks
                    },
                    new MailItem
                    {
                        id = "rank_guide_02",
                        title = "Quà Hạng Mùa Giải",
                        body = "Chiến thắng các trận PvP / 2v2 để tích Cúp thăng hạng Đồng, Bạc, Vàng và nhận thưởng!",
                        gold = 10000,
                        gem = 15,
                        isRead = false,
                        isClaimed = false,
                        createdTicks = DateTime.UtcNow.Ticks - 10000
                    }
                };
                Save();
            }
            SortMails();
        }

        private static void SortMails()
        {
            // Fix original bug: sort cleanly newest-first using List.Sort
            _cache.Sort((a, b) => b.createdTicks.CompareTo(a.createdTicks));
        }

        private static void Save()
        {
            var w = new MailWrapper { mails = _cache };
            PlayerPrefs.SetString(KeyMailJson, JsonUtility.ToJson(w));
            PlayerPrefs.Save();
        }

        public static IReadOnlyList<MailItem> GetMails()
        {
            EnsureLoaded();
            return _cache;
        }

        public static int UnreadCount
        {
            get
            {
                EnsureLoaded();
                int c = 0;
                for (int i = 0; i < _cache.Count; i++)
                    if (!_cache[i].isRead || (!_cache[i].isClaimed && (_cache[i].gold > 0 || _cache[i].gem > 0))) c++;
                return c;
            }
        }

        public static string TruncateTitle(string title)
        {
            if (string.IsNullOrEmpty(title)) return "";
            return title.Length > 11 ? title.Substring(0, 8) + "..." : title;
        }

        public static void AddMail(string title, string body, int gold, int gem)
        {
            EnsureLoaded();
            _cache.Add(new MailItem
            {
                id = Guid.NewGuid().ToString("N").Substring(0, 8),
                title = title,
                body = body,
                gold = gold,
                gem = gem,
                isRead = false,
                isClaimed = false,
                createdTicks = DateTime.UtcNow.Ticks
            });
            SortMails();
            Save();
        }

        public static bool ReadAndClaimMail(string id, out int gold, out int gem)
        {
            gold = 0; gem = 0;
            EnsureLoaded();
            for (int i = 0; i < _cache.Count; i++)
            {
                var m = _cache[i];
                if (m.id != id) continue;
                m.isRead = true;
                if (!m.isClaimed && (m.gold > 0 || m.gem > 0))
                {
                    m.isClaimed = true;
                    gold = m.gold;
                    gem = m.gem;
                    if (gold > 0) PlayerEconomy.AddGold(gold);
                    if (gem > 0) PlayerEconomy.AddGem(gem);
                    Save();
                    return true;
                }
                Save();
                return false;
            }
            return false;
        }
    }
}
