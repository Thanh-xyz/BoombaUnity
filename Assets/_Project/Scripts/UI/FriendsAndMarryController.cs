using BoomBa.Core;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.UI
{
    public class FriendsAndMarryController : MonoBehaviour
    {
        [Header("FriendsPopup")]
        public Button closeButton;
        public Button[] tabButtons; // 0: Bạn bè, 1: Lời mời, 2: Thêm bạn
        public GameObject requestRedDot;
        public Text friendCountText;
        public GameObject searchBarRoot;
        public InputField searchInput;
        public Button searchButton;
        public Transform listContent;
        public Text toastText;

        [Header("PopupGiveAGift")]
        public GameObject popupGiveGiftRoot;
        public Text giftTargetText;
        public Transform giftListContent;
        public Text giftFeedbackText;
        public Button giftCloseButton;

        [Header("PopupMarries")]
        public GameObject popupMarriesRoot;
        public Text marryTargetText;
        public InputField proposalInput;
        public Button goldRingOptionBtn;
        public Image goldRingCheckImg;
        public Button diamondRingOptionBtn;
        public Image diamondRingCheckImg;
        public Button marrySendButton;
        public Button marryCancelButton;
        public Text marryFeedbackText;

        [Header("Sprites")]
        public Sprite itemBgSprite;
        public Sprite btnGreenSprite;
        public Sprite btnRedSprite;
        public Sprite btnBlueSprite;
        public Sprite giveGiftIcon;
        public Sprite optionOnSprite;
        public Sprite optionOffSprite;
        public Sprite goldIcon;
        public Sprite gemIcon;
        public Sprite[] userAvatarSprites; // 33
        public Sprite[] rankSmallSprites;  // 34

        private LobbySceneController _lobby;
        private Font _font;
        private int _activeTab;
        private int _targetFriendId;
        private int _selectedRingOption; // 0 = Gold 1000G, 1 = Diamond 10000G

        public void Initialize(LobbySceneController lobby)
        {
            _lobby = lobby;
            _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ?? Resources.GetBuiltinResource<Font>("Arial.ttf");

            if (closeButton != null) closeButton.onClick.AddListener(() => { _lobby?.PlayClick(); _lobby?.CloseAllSubPanels(); });
            if (tabButtons != null)
            {
                for (int i = 0; i < tabButtons.Length; i++)
                {
                    int idx = i;
                    if (tabButtons[i] != null) tabButtons[i].onClick.AddListener(() => SelectTab(idx));
                }
            }
            if (searchButton != null) searchButton.onClick.AddListener(() => { _lobby?.PlayClick(); RefreshList(); });

            if (giftCloseButton != null) giftCloseButton.onClick.AddListener(() => { if (popupGiveGiftRoot != null) popupGiveGiftRoot.SetActive(false); });

            if (goldRingOptionBtn != null) goldRingOptionBtn.onClick.AddListener(() => SetRingOption(0));
            if (diamondRingOptionBtn != null) diamondRingOptionBtn.onClick.AddListener(() => SetRingOption(1));
            if (marrySendButton != null) marrySendButton.onClick.AddListener(OnConfirmPropose);
            if (marryCancelButton != null) marryCancelButton.onClick.AddListener(() => { if (popupMarriesRoot != null) popupMarriesRoot.SetActive(false); });

            if (popupGiveGiftRoot != null) popupGiveGiftRoot.SetActive(false);
            if (popupMarriesRoot != null) popupMarriesRoot.SetActive(false);
        }

        public void SelectTab(int idx)
        {
            _activeTab = Mathf.Clamp(idx, 0, 2);
            RefreshView();
        }

        public void RefreshView()
        {
            var friends = SocialManager.GetFriends();
            var reqs = SocialManager.GetIncomingRequests();

            if (friendCountText != null) friendCountText.text = $"Bạn bè: {friends.Count}/{SocialManager.MaxFriends}";
            if (requestRedDot != null) requestRedDot.SetActive(reqs.Count > 0);
            if (searchBarRoot != null) searchBarRoot.SetActive(_activeTab == 2);

            if (tabButtons != null)
            {
                for (int i = 0; i < tabButtons.Length; i++)
                    if (tabButtons[i] != null && tabButtons[i].image != null)
                        tabButtons[i].image.color = (i == _activeTab) ? Color.white : new Color(0.75f, 0.8f, 0.86f, 1f);
            }
            RefreshList();
        }

        private void RefreshList()
        {
            if (listContent == null) return;
            for (int i = listContent.childCount - 1; i >= 0; i--)
                Destroy(listContent.GetChild(i).gameObject);

            if (_activeTab == 0)
            {
                var friends = SocialManager.GetFriends();
                foreach (var f in friends) BuildFriendRow(f, 0);
            }
            else if (_activeTab == 1)
            {
                var reqs = SocialManager.GetIncomingRequests();
                foreach (var r in reqs) BuildFriendRow(r, 1);
            }
            else
            {
                string q = searchInput != null ? searchInput.text : "";
                var found = SocialManager.SearchUsers(q);
                foreach (var u in found) BuildFriendRow(u, 2);
            }
        }

        private void BuildFriendRow(FriendEntry f, int mode)
        {
            var row = new GameObject($"ItemFriend_{f.id}");
            row.transform.SetParent(listContent, false);
            var rt = row.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(850f, 82f);
            var le = row.AddComponent<LayoutElement>();
            le.preferredWidth = 850f; le.preferredHeight = 82f;
            var bg = row.AddComponent<Image>();
            bg.sprite = itemBgSprite;
            bg.type = itemBgSprite != null ? Image.Type.Sliced : Image.Type.Simple;

            // Avatar
            Sprite avaSp = (userAvatarSprites != null && userAvatarSprites.Length > 0)
                ? userAvatarSprites[Mathf.Clamp(f.avatarId, 0, userAvatarSprites.Length - 1)] : null;
            CreateImg("Avatar", row.transform, avaSp, new Vector2(-375f, 0f), new Vector2(62f, 62f));

            // Rank small
            Sprite rkSp = (rankSmallSprites != null && rankSmallSprites.Length > 0)
                ? rankSmallSprites[Mathf.Clamp(f.rankId - 1, 0, rankSmallSprites.Length - 1)] : null;
            CreateImg("Rank", row.transform, rkSp, new Vector2(-305f, 0f), new Vector2(46f, 46f));

            string spouseTag = f.isSpouse ? " [Vợ/Chồng]" : "";
            CreateText("Name", row.transform, $"{f.name}{spouseTag}", new Vector2(-150f, 16f), new Vector2(240f, 30f), 18, f.isSpouse ? new Color(1f, 0.55f, 0.78f, 1f) : Color.white, TextAnchor.MiddleLeft);
            CreateText("Sub", row.transform, $"Lv.{f.level}  •  {f.trophy} Cúp  •  Thân mật: {f.intimacy}", new Vector2(-150f, -15f), new Vector2(260f, 26f), 14, new Color(0.75f, 0.94f, 1f, 1f), TextAnchor.MiddleLeft);

            int fId = f.id;
            if (mode == 0)
            {
                CreateSmallBtn("BtnView", row.transform, btnBlueSprite, "Xem", new Vector2(125f, 0f), new Vector2(92f, 44f), () => _lobby?.profilePanel?.OpenFriendProfile(fId));
                CreateSmallBtn("BtnGift", row.transform, btnGreenSprite, "Tặng quà", new Vector2(235f, 0f), new Vector2(108f, 44f), () => OpenGiveGiftPopup(fId));
                CreateSmallBtn("BtnDel", row.transform, btnRedSprite, "Xóa", new Vector2(350f, 0f), new Vector2(88f, 44f), () =>
                {
                    _lobby?.PlayClick();
                    SocialManager.RemoveFriend(fId);
                    RefreshView();
                });
            }
            else if (mode == 1)
            {
                CreateSmallBtn("BtnAccept", row.transform, btnGreenSprite, "Đồng ý", new Vector2(215f, 0f), new Vector2(110f, 44f), () =>
                {
                    _lobby?.PlayClick();
                    SocialManager.AcceptFriendRequest(fId);
                    RefreshView();
                });
                CreateSmallBtn("BtnReject", row.transform, btnRedSprite, "Từ chối", new Vector2(340f, 0f), new Vector2(110f, 44f), () =>
                {
                    _lobby?.PlayClick();
                    SocialManager.RejectFriendRequest(fId);
                    RefreshView();
                });
            }
            else
            {
                CreateSmallBtn("BtnAdd", row.transform, btnGreenSprite, "Kết bạn", new Vector2(310f, 0f), new Vector2(130f, 44f), () =>
                {
                    _lobby?.PlayClick();
                    if (SocialManager.AddFriendFromSearch(fId))
                    {
                        if (toastText != null) toastText.text = $"Đã kết bạn với {f.name}!";
                        RefreshView();
                    }
                });
            }
        }

        // ==================== POPUP GIVE A GIFT ====================
        public void OpenGiveGiftPopup(int friendId)
        {
            _lobby?.PlayClick();
            _targetFriendId = friendId;
            var f = SocialManager.GetFriendById(friendId);
            if (popupGiveGiftRoot == null || f == null) return;
            popupGiveGiftRoot.SetActive(true);
            popupGiveGiftRoot.transform.SetAsLastSibling();
            if (giftTargetText != null) giftTargetText.text = $"Tặng quà cho {f.name} (Thân mật: {f.intimacy})";
            if (giftFeedbackText != null) giftFeedbackText.text = "";
            RefreshGiftList();
        }

        private void RefreshGiftList()
        {
            if (giftListContent == null) return;
            for (int i = giftListContent.childCount - 1; i >= 0; i--)
                Destroy(giftListContent.GetChild(i).gameObject);

            var gifts = SocialManager.GetMarryGifts();
            for (int i = 0; i < gifts.Count; i++)
            {
                var g = gifts[i];
                var row = new GameObject($"Gift_{g.id}");
                row.transform.SetParent(giftListContent, false);
                var rt = row.AddComponent<RectTransform>();
                rt.sizeDelta = new Vector2(560f, 62f);
                var le = row.AddComponent<LayoutElement>();
                le.preferredWidth = 560f; le.preferredHeight = 62f;
                var bg = row.AddComponent<Image>();
                bg.sprite = itemBgSprite;
                bg.type = itemBgSprite != null ? Image.Type.Sliced : Image.Type.Simple;

                CreateImg("GiftIco", row.transform, giveGiftIcon, new Vector2(-235f, 0f), new Vector2(44f, 44f));
                CreateText("GiftName", row.transform, g.name, new Vector2(-120f, 0f), new Vector2(150f, 34f), 18, Color.white, TextAnchor.MiddleLeft);
                CreateText("Intimacy", row.transform, $"+{g.value} Thân mật", new Vector2(20f, 0f), new Vector2(140f, 32f), 15, new Color(1f, 0.65f, 0.85f, 1f), TextAnchor.MiddleCenter);

                bool isGold = SocialManager.IsGiftGoldCost(g);
                int cost = SocialManager.GetGiftCost(g);
                string costStr = isGold ? $"{cost:N0} G" : $"{cost:N0} Gem";
                int capturedGiftId = g.id;
                CreateSmallBtn("BtnSend", row.transform, btnGreenSprite, costStr, new Vector2(195f, 0f), new Vector2(126f, 44f), () =>
                {
                    _lobby?.PlayClick();
                    bool ok = SocialManager.TrySendGift(_targetFriendId, capturedGiftId, out string msg);
                    if (giftFeedbackText != null) giftFeedbackText.text = msg;
                    if (ok)
                    {
                        var f = SocialManager.GetFriendById(_targetFriendId);
                        if (f != null && giftTargetText != null) giftTargetText.text = $"Tặng quà cho {f.name} (Thân mật: {f.intimacy})";
                        RefreshView();
                        _lobby?.RefreshAll();
                    }
                });
            }
        }

        // ==================== POPUP MARRIES ====================
        public void OpenMarriesPopup(int friendId)
        {
            _lobby?.PlayClick();
            _targetFriendId = friendId;
            var f = SocialManager.GetFriendById(friendId);
            if (popupMarriesRoot == null || f == null) return;
            popupMarriesRoot.SetActive(true);
            popupMarriesRoot.transform.SetAsLastSibling();
            if (marryTargetText != null) marryTargetText.text = $"Cầu hôn {f.name} (Thân mật: {f.intimacy})";
            if (proposalInput != null) proposalInput.text = "Hãy làm vợ/chồng mình nhé!";
            if (marryFeedbackText != null) marryFeedbackText.text = "";
            SetRingOption(0);
        }

        public void SetRingOption(int option)
        {
            _selectedRingOption = option == 1 ? 1 : 0;
            if (goldRingCheckImg != null) goldRingCheckImg.sprite = (_selectedRingOption == 0) ? optionOnSprite : optionOffSprite;
            if (diamondRingCheckImg != null) diamondRingCheckImg.sprite = (_selectedRingOption == 1) ? optionOnSprite : optionOffSprite;
        }

        private void OnConfirmPropose()
        {
            _lobby?.PlayClick();
            string msgText = proposalInput != null ? proposalInput.text : "";
            if (SocialManager.TryProposeMarriage(_targetFriendId, _selectedRingOption, msgText, out string feedback))
            {
                if (marryFeedbackText != null) marryFeedbackText.text = feedback;
                RefreshView();
                _lobby?.RefreshAll();
            }
            else
            {
                if (marryFeedbackText != null) marryFeedbackText.text = feedback;
            }
        }

        private void CreateImg(string name, Transform parent, Sprite sp, Vector2 pos, Vector2 size)
        {
            var g = new GameObject(name);
            g.transform.SetParent(parent, false);
            var rt = g.AddComponent<RectTransform>();
            rt.anchoredPosition = pos; rt.sizeDelta = size;
            var img = g.AddComponent<Image>();
            img.sprite = sp; img.preserveAspect = true; img.raycastTarget = false;
        }

        private void CreateSmallBtn(string name, Transform parent, Sprite sp, string label, Vector2 pos, Vector2 size, UnityEngine.Events.UnityAction onClick)
        {
            var g = new GameObject(name);
            g.transform.SetParent(parent, false);
            var rt = g.AddComponent<RectTransform>();
            rt.anchoredPosition = pos; rt.sizeDelta = size;
            var img = g.AddComponent<Image>();
            img.sprite = sp; img.type = sp != null ? Image.Type.Sliced : Image.Type.Simple;
            var btn = g.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(onClick);
            CreateText("Txt", g.transform, label, Vector2.zero, size - new Vector2(8f, 4f), 15, Color.white, TextAnchor.MiddleCenter);
        }

        private Text CreateText(string name, Transform parent, string txt, Vector2 pos, Vector2 size, int fontSize, Color col, TextAnchor align)
        {
            var g = new GameObject(name);
            g.transform.SetParent(parent, false);
            var rt = g.AddComponent<RectTransform>();
            rt.anchoredPosition = pos; rt.sizeDelta = size;
            var t = g.AddComponent<Text>();
            t.font = _font; t.text = txt; t.fontSize = fontSize; t.fontStyle = FontStyle.Bold;
            t.color = col; t.alignment = align; t.raycastTarget = false;
            var ol = g.AddComponent<Outline>();
            ol.effectColor = new Color(0f, 0f, 0f, 0.85f);
            ol.effectDistance = new Vector2(1.1f, -1.1f);
            return t;
        }
    }
}
