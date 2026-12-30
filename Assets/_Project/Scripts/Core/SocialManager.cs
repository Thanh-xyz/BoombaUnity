using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace BoomBa.Core
{
    public enum ChatChannel
    {
        World = 0,
        Clan = 1,
        Room = 2,
        System = 3
    }

    [Serializable]
    public class ChatMessageEntry
    {
        public string senderName;
        public int avatarId;
        public string text;
        public bool isMe;
        public string timestamp;
    }

    [Serializable]
    public class FriendEntry
    {
        public int id;
        public string name;
        public int avatarId;
        public int level;
        public int rankId;
        public int trophy;
        public int intimacy;
        public bool isOnline;
        public bool isSpouse;
    }

    [Serializable]
    public class MarryGiftEntry
    {
        public int id;
        public string name;
        public int value;
        public int rank;
    }

    public static class SocialManager
    {
        public const int MaxFriends = 100;
        public const int CostGoldRingGem = 1000;
        public const int CostDiamondRingGem = 10000;

        private const string KeySpeakerCount = "BoomBa_Social_SpeakerCount";
        private const string KeyFriendsJson = "BoomBa_Social_FriendsJson";
        private const string KeyRequestsJson = "BoomBa_Social_RequestsJson";
        private const string KeySpouseId = "BoomBa_Social_SpouseId";
        private const string KeySpouseRing = "BoomBa_Social_SpouseRing";

        [Serializable] private class FriendListWrapper { public List<FriendEntry> items = new List<FriendEntry>(); }
        [Serializable] private class GiftListWrapper { public MarryGiftEntry[] items; }

        public static event Action<ChatChannel> OnChatUpdated;

        private static bool _chatInit;
        private static readonly Dictionary<ChatChannel, List<ChatMessageEntry>> _chats = new Dictionary<ChatChannel, List<ChatMessageEntry>>();

        private static bool _friendsLoaded;
        private static List<FriendEntry> _friends = new List<FriendEntry>();
        private static List<FriendEntry> _requests = new List<FriendEntry>();

        private static bool _giftsLoaded;
        private static readonly List<MarryGiftEntry> _gifts = new List<MarryGiftEntry>();

        private static readonly FriendEntry[] SearchPool =
        {
            new FriendEntry { id = 301, name = "BãoCát",     avatarId = 12, level = 22, rankId = 10, trophy = 1120, intimacy = 0, isOnline = true },
            new FriendEntry { id = 302, name = "ĐộcVương",   avatarId = 15, level = 26, rankId = 13, trophy = 1620, intimacy = 0, isOnline = false },
            new FriendEntry { id = 303, name = "KimCương99", avatarId = 19, level = 31, rankId = 22, trophy = 2950, intimacy = 0, isOnline = true },
            new FriendEntry { id = 304, name = "BomberPro",  avatarId = 24, level = 18, rankId = 7,  trophy = 850,  intimacy = 0, isOnline = true }
        };

        // ==================== CHAT ====================
        private static void EnsureChatInitialized()
        {
            if (_chatInit) return;
            _chatInit = true;
            foreach (ChatChannel ch in Enum.GetValues(typeof(ChatChannel)))
                _chats[ch] = new List<ChatMessageEntry>();

            _chats[ChatChannel.World].Add(new ChatMessageEntry { senderName = "VuaBom_VN", avatarId = 3, text = "Chào mừng các Boomer đến với Boom Bá!", isMe = false, timestamp = "12:00" });
            _chats[ChatChannel.World].Add(new ChatMessageEntry { senderName = "BôngXinh", avatarId = 6, text = "Ai đánh 2v2 xếp hạng không nào?", isMe = false, timestamp = "12:02" });
            _chats[ChatChannel.Clan].Add(new ChatMessageEntry { senderName = "HỏaLong", avatarId = 8, text = "Nhớ điểm danh Bang và đánh Bang Chiến nhé anh em!", isMe = false, timestamp = "12:05" });
            _chats[ChatChannel.Room].Add(new ChatMessageEntry { senderName = "Hệ Thống", avatarId = 0, text = "Kênh chat Phòng chờ sẵn sàng.", isMe = false, timestamp = "12:00" });
            _chats[ChatChannel.System].Add(new ChatMessageEntry { senderName = "Hệ Thống", avatarId = 0, text = "Chúc bạn chơi game vui vẻ! Giftcode: BOOMBA2026", isMe = false, timestamp = "12:00" });
        }

        public static int SpeakerCount
        {
            get => Mathf.Max(0, PlayerPrefs.GetInt(KeySpeakerCount, 3));
            set { PlayerPrefs.SetInt(KeySpeakerCount, Mathf.Max(0, value)); PlayerPrefs.Save(); }
        }

        public static IReadOnlyList<ChatMessageEntry> GetMessages(ChatChannel channel)
        {
            EnsureChatInitialized();
            return _chats[channel];
        }

        public static bool SendChat(ChatChannel channel, string text)
        {
            EnsureChatInitialized();
            string clean = (text ?? "").Trim();
            if (string.IsNullOrEmpty(clean)) return false;
            if (clean.Length > 120) clean = clean.Substring(0, 120);

            string pName = string.IsNullOrEmpty(GameSessionConfig.PlayerName) ? "BoomerVN" : GameSessionConfig.PlayerName;
            _chats[channel].Add(new ChatMessageEntry
            {
                senderName = pName,
                avatarId = GameSessionConfig.SelectedAvatarIconId,
                text = clean,
                isMe = true,
                timestamp = DateTime.Now.ToString("HH:mm")
            });
            OnChatUpdated?.Invoke(channel);
            return true;
        }

        // ==================== FRIENDS ====================
        private static void EnsureFriendsLoaded()
        {
            if (_friendsLoaded) return;
            _friendsLoaded = true;

            string fJson = PlayerPrefs.GetString(KeyFriendsJson, "");
            string rJson = PlayerPrefs.GetString(KeyRequestsJson, "");

            if (!string.IsNullOrEmpty(fJson))
            {
                var fw = JsonUtility.FromJson<FriendListWrapper>(fJson);
                if (fw != null && fw.items != null) _friends = fw.items;
            }
            else
            {
                _friends = new List<FriendEntry>
                {
                    new FriendEntry { id = 101, name = "BôngXinh",    avatarId = 6,  level = 25, rankId = 14, trophy = 1720, intimacy = 8,  isOnline = true },
                    new FriendEntry { id = 102, name = "HỏaLong",     avatarId = 8,  level = 28, rankId = 16, trophy = 1950, intimacy = 15, isOnline = true },
                    new FriendEntry { id = 103, name = "TíLùnMaster", avatarId = 4,  level = 32, rankId = 19, trophy = 2420, intimacy = 5,  isOnline = false },
                    new FriendEntry { id = 104, name = "SúnNgơPro",   avatarId = 11, level = 35, rankId = 21, trophy = 2680, intimacy = 12, isOnline = true }
                };
            }

            if (!string.IsNullOrEmpty(rJson))
            {
                var rw = JsonUtility.FromJson<FriendListWrapper>(rJson);
                if (rw != null && rw.items != null) _requests = rw.items;
            }
            else
            {
                _requests = new List<FriendEntry>
                {
                    new FriendEntry { id = 201, name = "LôiĐế",   avatarId = 9,  level = 24, rankId = 12, trophy = 1520, intimacy = 0, isOnline = true },
                    new FriendEntry { id = 202, name = "BăngTâm", avatarId = 14, level = 21, rankId = 11, trophy = 1260, intimacy = 0, isOnline = true },
                    new FriendEntry { id = 203, name = "GàConVN", avatarId = 2,  level = 12, rankId = 3,  trophy = 210,  intimacy = 0, isOnline = false }
                };
            }

            SyncSpouseFlags();
        }

        private static void SaveFriends()
        {
            PlayerPrefs.SetString(KeyFriendsJson, JsonUtility.ToJson(new FriendListWrapper { items = _friends }));
            PlayerPrefs.SetString(KeyRequestsJson, JsonUtility.ToJson(new FriendListWrapper { items = _requests }));
            PlayerPrefs.Save();
        }

        private static void SyncSpouseFlags()
        {
            int spId = SpouseFriendId;
            for (int i = 0; i < _friends.Count; i++)
                _friends[i].isSpouse = (_friends[i].id == spId && spId > 0);
        }

        public static void ResetSocialDefaultsForTest()
        {
            _friendsLoaded = false;
            PlayerPrefs.DeleteKey(KeyFriendsJson);
            PlayerPrefs.DeleteKey(KeyRequestsJson);
            SpouseFriendId = 0;
            SpouseRingType = -1;
            PlayerPrefs.Save();
            EnsureFriendsLoaded();
        }

        public static List<FriendEntry> GetFriends()
        {
            EnsureFriendsLoaded();
            return new List<FriendEntry>(_friends);
        }

        public static List<FriendEntry> GetIncomingRequests()
        {
            EnsureFriendsLoaded();
            return new List<FriendEntry>(_requests);
        }

        public static FriendEntry GetFriendById(int id)
        {
            EnsureFriendsLoaded();
            for (int i = 0; i < _friends.Count; i++)
                if (_friends[i].id == id) return _friends[i];
            return null;
        }

        public static List<FriendEntry> SearchUsers(string query)
        {
            EnsureFriendsLoaded();
            string q = (query ?? "").Trim();
            var res = new List<FriendEntry>();
            for (int i = 0; i < SearchPool.Length; i++)
            {
                var u = SearchPool[i];
                if (GetFriendById(u.id) != null) continue;
                if (string.IsNullOrEmpty(q) || u.name.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0)
                    res.Add(u);
            }
            return res;
        }

        public static bool AcceptFriendRequest(int id)
        {
            EnsureFriendsLoaded();
            if (_friends.Count >= MaxFriends) return false;
            for (int i = 0; i < _requests.Count; i++)
            {
                if (_requests[i].id == id)
                {
                    var req = _requests[i];
                    _requests.RemoveAt(i);
                    if (GetFriendById(req.id) == null) _friends.Add(req);
                    SaveFriends();
                    return true;
                }
            }
            return false;
        }

        public static bool RejectFriendRequest(int id)
        {
            EnsureFriendsLoaded();
            for (int i = 0; i < _requests.Count; i++)
            {
                if (_requests[i].id == id)
                {
                    _requests.RemoveAt(i);
                    SaveFriends();
                    return true;
                }
            }
            return false;
        }

        public static bool AddFriendFromSearch(int id)
        {
            EnsureFriendsLoaded();
            if (_friends.Count >= MaxFriends || GetFriendById(id) != null) return false;
            for (int i = 0; i < SearchPool.Length; i++)
            {
                if (SearchPool[i].id == id)
                {
                    var s = SearchPool[i];
                    _friends.Add(new FriendEntry
                    {
                        id = s.id, name = s.name, avatarId = s.avatarId, level = s.level,
                        rankId = s.rankId, trophy = s.trophy, intimacy = 0, isOnline = s.isOnline, isSpouse = false
                    });
                    SaveFriends();
                    return true;
                }
            }
            return false;
        }

        public static bool RemoveFriend(int id)
        {
            EnsureFriendsLoaded();
            for (int i = 0; i < _friends.Count; i++)
            {
                if (_friends[i].id == id)
                {
                    if (SpouseFriendId == id) Divorce();
                    _friends.RemoveAt(i);
                    SaveFriends();
                    return true;
                }
            }
            return false;
        }

        // ==================== GIFTS & MARRIAGE ====================
        public static void EnsureGiftsLoaded()
        {
            if (_giftsLoaded) return;
            _giftsLoaded = true;
            _gifts.Clear();

            string path = Path.Combine(Application.dataPath, "BoomBaAssets", "Database", "item_marries.txt");
            if (!File.Exists(path)) return;
            try
            {
                string raw = File.ReadAllText(path);
                if (raw.Length > 0 && raw[0] == '\uFEFF') raw = raw.Substring(1);
                var w = JsonUtility.FromJson<GiftListWrapper>("{\"items\":" + raw.Trim() + "}");
                if (w != null && w.items != null) _gifts.AddRange(w.items);
            }
            catch (Exception ex) { Debug.LogWarning($"[SocialManager] item_marries.txt error: {ex.Message}"); }
        }

        public static IReadOnlyList<MarryGiftEntry> GetMarryGifts()
        {
            EnsureGiftsLoaded();
            return _gifts;
        }

        public static bool IsGiftGoldCost(MarryGiftEntry g) => g != null && g.rank <= 2;

        public static int GetGiftCost(MarryGiftEntry g)
        {
            if (g == null) return 0;
            return g.rank <= 2 ? g.value * 100 : g.value;
        }

        public static bool TrySendGift(int friendId, int giftId, out string msg)
        {
            msg = "";
            EnsureFriendsLoaded();
            EnsureGiftsLoaded();
            var friend = GetFriendById(friendId);
            if (friend == null) { msg = "Không tìm thấy bạn bè!"; return false; }

            MarryGiftEntry gift = null;
            for (int i = 0; i < _gifts.Count; i++)
                if (_gifts[i].id == giftId) { gift = _gifts[i]; break; }
            if (gift == null) { msg = "Quà tặng không tồn tại!"; return false; }

            int cost = GetGiftCost(gift);
            bool useGold = IsGiftGoldCost(gift);
            bool paid = useGold ? PlayerEconomy.TrySpendGold(cost) : PlayerEconomy.TrySpendGem(cost);
            if (!paid)
            {
                msg = useGold ? $"Cần {cost:N0} Gold để tặng {gift.name}!" : $"Cần {cost:N0} Gem để tặng {gift.name}!";
                return false;
            }

            friend.intimacy += gift.value;
            SaveFriends();
            msg = $"Đã tặng {gift.name} cho {friend.name}! (+{gift.value} Thân mật)";
            return true;
        }

        public static int SpouseFriendId
        {
            get => PlayerPrefs.GetInt(KeySpouseId, 0);
            private set { PlayerPrefs.SetInt(KeySpouseId, value); PlayerPrefs.Save(); }
        }

        public static int SpouseRingType
        {
            get => PlayerPrefs.GetInt(KeySpouseRing, -1);
            private set { PlayerPrefs.SetInt(KeySpouseRing, value); PlayerPrefs.Save(); }
        }

        public static bool TryProposeMarriage(int friendId, int ringOption, string proposalMsg, out string msg)
        {
            msg = "";
            EnsureFriendsLoaded();
            if (SpouseFriendId > 0) { msg = "Bạn đã kết hôn rồi!"; return false; }
            if (string.IsNullOrWhiteSpace(proposalMsg)) { msg = "Vui lòng nhập lời cầu hôn!"; return false; }
            var friend = GetFriendById(friendId);
            if (friend == null) { msg = "Không tìm thấy bạn bè!"; return false; }
            if (friend.intimacy < 10) { msg = "Cần ít nhất 10 điểm Thân mật để cầu hôn!"; return false; }

            int cost = ringOption == 1 ? CostDiamondRingGem : CostGoldRingGem;
            if (!PlayerEconomy.TrySpendGem(cost))
            {
                msg = $"Cần {cost:N0} Kim cương để mua nhẫn cầu hôn!";
                return false;
            }

            SpouseFriendId = friend.id;
            SpouseRingType = ringOption == 1 ? 1 : 0;
            friend.isSpouse = true;
            friend.intimacy += 50;
            SaveFriends();
            msg = $"Chúc mừng! Bạn và {friend.name} đã kết hôn! (+50 Thân mật)";
            return true;
        }

        public static void Divorce()
        {
            EnsureFriendsLoaded();
            SpouseFriendId = 0;
            SpouseRingType = -1;
            SyncSpouseFlags();
            SaveFriends();
        }

        // ==================== NAME & AVATAR ====================
        public static bool TryChangeName(string newName, out string msg)
        {
            msg = "";
            string clean = (newName ?? "").Trim();
            if (clean.Length < 2 || clean.Length > 16)
            {
                msg = "Tên nhân vật phải từ 2 đến 16 ký tự!";
                return false;
            }
            GameSessionConfig.PlayerName = clean;
            msg = $"Đã đổi tên thành '{clean}'!";
            return true;
        }

        public static void SetAvatarIcon(int avatarId)
        {
            GameSessionConfig.SelectedAvatarIconId = Mathf.Clamp(avatarId, 0, 32);
        }
    }
}
