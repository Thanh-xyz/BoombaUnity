using System.Collections.Generic;
using BoomBa.Core;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.UI
{
    public class ClanPanelController : MonoBehaviour
    {
        [Header("Root Views")]
        public GameObject popupClanCreateRoot;
        public GameObject homeClanRoot;
        public GameObject popupGuildFlagRoot;
        public GameObject popupRankTopClanRoot;
        public GameObject popupClanSettingRoot;

        [Header("PopupClanCreate")]
        public Button createCloseButton;
        public Button[] createTabButtons; // 0: Gợi ý, 1: Thành lập, 2: Tìm kiếm, 3: Xếp hạng
        public GameObject[] createTabContents;
        public Button refreshSuggestButton;
        public Transform suggestListContent;
        public InputField createNameInput;
        public InputField createSloganInput;
        public Image createFlagPreview;
        public Button chooseFlagButton;
        public Button confirmCreateButton;
        public Text createFeedbackText;
        public InputField searchQueryInput;
        public Toggle searchByIdToggle;
        public Button searchSubmitButton;
        public Transform searchListContent;
        public Transform createRankListContent;

        [Header("HomeClan")]
        public Button homeBackButton;
        public Image homeFlagIcon;
        public Text homeClanNameText;
        public Text homeClanIdText;
        public Text homeMemberCountText;
        public Text homeLevelText;
        public Image homeExpFillImage;
        public Text homeExpText;
        public Text homeSloganText;
        public Button checkInButton;
        public Image checkInButtonImage;
        public GameObject checkInRedDot;
        public Button clanChatButton;
        public Button clanRankButton;
        public Button clanSettingButton;
        public Button warClanCampButton;
        public Button leaveClanButton;
        public Text homeToastText;
        public Transform memberListContent;

        [Header("Sub-Popups (Flag, Rank, Setting)")]
        public Transform flagGridContent;
        public Button flagCloseButton;
        public Transform topClanListContent;
        public Text topClanMyRankText;
        public Button topClanCloseButton;
        public InputField settingSloganInput;
        public Image settingFlagPreview;
        public Button settingChooseFlagButton;
        public Button settingSaveButton;
        public Button settingCloseButton;

        [Header("Sprites")]
        public Sprite[] clanFlagSprites; // 13 (clan_flag_1..13)
        public Sprite[] rankMedalSprites; // 3 (clan_rank1..3)
        public Sprite itemBgSprite;
        public Sprite joinBtnSprite;
        public Sprite checkInActiveSprite;
        public Sprite checkInDoneSprite;
        public Sprite tabOnSprite;
        public Sprite tabOffSprite;

        private LobbySceneController _lobby;
        private Font _font;
        private int _selectedFlagId = 1;
        private bool _pickingFlagForSetting;
        private int _activeCreateTab;

        public void Initialize(LobbySceneController lobby)
        {
            _lobby = lobby;
            _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ?? Resources.GetBuiltinResource<Font>("Arial.ttf");

            if (createCloseButton != null) createCloseButton.onClick.AddListener(() => { _lobby?.PlayClick(); _lobby?.CloseAllSubPanels(); });
            if (homeBackButton != null) homeBackButton.onClick.AddListener(() => { _lobby?.PlayClick(); _lobby?.CloseAllSubPanels(); });

            if (createTabButtons != null)
            {
                for (int i = 0; i < createTabButtons.Length; i++)
                {
                    int idx = i;
                    if (createTabButtons[i] != null) createTabButtons[i].onClick.AddListener(() => SelectCreateTab(idx));
                }
            }

            if (refreshSuggestButton != null) refreshSuggestButton.onClick.AddListener(() => { _lobby?.PlayClick(); RefreshSuggestedList(); });
            if (chooseFlagButton != null) chooseFlagButton.onClick.AddListener(() => OpenFlagPicker(false));
            if (confirmCreateButton != null) confirmCreateButton.onClick.AddListener(OnConfirmCreateClan);
            if (searchSubmitButton != null) searchSubmitButton.onClick.AddListener(OnSearchClans);

            if (checkInButton != null) checkInButton.onClick.AddListener(OnClickCheckIn);
            if (clanChatButton != null) clanChatButton.onClick.AddListener(() =>
            {
                _lobby?.PlayClick();
                if (homeToastText != null) homeToastText.text = "[Bang] Chào mừng anh em đến với Bang hội!";
            });
            if (clanRankButton != null) clanRankButton.onClick.AddListener(OpenTopClanPopup);
            if (clanSettingButton != null) clanSettingButton.onClick.AddListener(OpenSettingPopup);
            if (warClanCampButton != null) warClanCampButton.onClick.AddListener(() => _lobby?.OpenWarClanMap());
            if (leaveClanButton != null) leaveClanButton.onClick.AddListener(OnClickLeaveClan);

            if (flagCloseButton != null) flagCloseButton.onClick.AddListener(() => { if (popupGuildFlagRoot != null) popupGuildFlagRoot.SetActive(false); });
            if (topClanCloseButton != null) topClanCloseButton.onClick.AddListener(() => { if (popupRankTopClanRoot != null) popupRankTopClanRoot.SetActive(false); });
            if (settingChooseFlagButton != null) settingChooseFlagButton.onClick.AddListener(() => OpenFlagPicker(true));
            if (settingSaveButton != null) settingSaveButton.onClick.AddListener(OnSaveSettings);
            if (settingCloseButton != null) settingCloseButton.onClick.AddListener(() => { if (popupClanSettingRoot != null) popupClanSettingRoot.SetActive(false); });

            BuildFlagGrid();
            CloseSubPopups();
        }

        private void CloseSubPopups()
        {
            if (popupGuildFlagRoot != null) popupGuildFlagRoot.SetActive(false);
            if (popupRankTopClanRoot != null) popupRankTopClanRoot.SetActive(false);
            if (popupClanSettingRoot != null) popupClanSettingRoot.SetActive(false);
        }

        public void RefreshView()
        {
            CloseSubPopups();
            bool hasClan = ClanManager.HasClan;
            if (popupClanCreateRoot != null) popupClanCreateRoot.SetActive(!hasClan);
            if (homeClanRoot != null) homeClanRoot.SetActive(hasClan);

            if (!hasClan)
            {
                SelectCreateTab(_activeCreateTab);
                UpdateFlagPreview(createFlagPreview, _selectedFlagId);
            }
            else
            {
                RefreshHomeClan();
            }
        }

        public void SelectCreateTab(int tabIndex)
        {
            _activeCreateTab = Mathf.Clamp(tabIndex, 0, 3);
            if (createTabContents != null)
                for (int i = 0; i < createTabContents.Length; i++)
                    if (createTabContents[i] != null) createTabContents[i].SetActive(i == _activeCreateTab);

            if (createTabButtons != null)
            {
                for (int i = 0; i < createTabButtons.Length; i++)
                {
                    if (createTabButtons[i] != null && createTabButtons[i].image != null)
                    {
                        bool on = (i == _activeCreateTab);
                        if (tabOnSprite != null && tabOffSprite != null)
                            createTabButtons[i].image.sprite = on ? tabOnSprite : tabOffSprite;
                        createTabButtons[i].image.color = on ? Color.white : new Color(0.78f, 0.82f, 0.88f, 1f);
                    }
                }
            }

            if (_activeCreateTab == 0) RefreshSuggestedList();
            else if (_activeCreateTab == 2) OnSearchClans();
            else if (_activeCreateTab == 3) RefreshClanRankList(createRankListContent, null);
        }

        private void RefreshSuggestedList()
        {
            PopulateClanSummaryList(suggestListContent, ClanManager.GetSuggestedClans(), true, false);
        }

        private void OnSearchClans()
        {
            string q = searchQueryInput != null ? searchQueryInput.text : "";
            bool byId = searchByIdToggle != null && searchByIdToggle.isOn;
            PopulateClanSummaryList(searchListContent, ClanManager.SearchClans(q, byId), true, false);
        }

        private void OnConfirmCreateClan()
        {
            _lobby?.PlayClick();
            string cName = createNameInput != null ? createNameInput.text : "";
            string cSlogan = createSloganInput != null ? createSloganInput.text : "";
            if (ClanManager.TryCreateClan(cName, cSlogan, _selectedFlagId, out string err))
            {
                if (createFeedbackText != null) createFeedbackText.text = "Thành lập Bang thành công!";
                _lobby?.RefreshAll();
                RefreshView();
            }
            else
            {
                if (createFeedbackText != null) createFeedbackText.text = err;
            }
        }

        private void RefreshHomeClan()
        {
            UpdateFlagPreview(homeFlagIcon, ClanManager.ClanFlagId);
            if (homeClanNameText != null) homeClanNameText.text = ClanManager.ClanName;
            if (homeClanIdText != null) homeClanIdText.text = $"ID: {ClanManager.ClanId}";

            var members = ClanManager.GetClanMembers();
            int maxMem = ClanManager.GetMaxMembersForLevel(ClanManager.ClanLevel);
            if (homeMemberCountText != null) homeMemberCountText.text = $"{members.Count}/{maxMem}";
            if (homeLevelText != null) homeLevelText.text = $"Lv.{ClanManager.ClanLevel}";

            int reqExp = ClanManager.GetExpRequiredForNextLevel(ClanManager.ClanLevel);
            if (homeExpText != null) homeExpText.text = reqExp > 0 ? $"EXP: {ClanManager.ClanExp}/{reqExp}" : "MAX LEVEL";
            if (homeExpFillImage != null) homeExpFillImage.fillAmount = reqExp > 0 ? Mathf.Clamp01((float)ClanManager.ClanExp / reqExp) : 1f;
            if (homeSloganText != null) homeSloganText.text = $"\"{ClanManager.ClanSlogan}\"";

            bool canCheck = ClanManager.CanCheckInToday();
            if (checkInRedDot != null) checkInRedDot.SetActive(canCheck);
            if (checkInButtonImage != null && checkInActiveSprite != null && checkInDoneSprite != null)
                checkInButtonImage.sprite = canCheck ? checkInActiveSprite : checkInDoneSprite;

            // Member list
            if (memberListContent != null)
            {
                for (int i = memberListContent.childCount - 1; i >= 0; i--)
                    Destroy(memberListContent.GetChild(i).gameObject);

                foreach (var m in members)
                {
                    var row = CreateRow(memberListContent, $"Member_{m.name}", 580f, 64f, itemBgSprite);
                    Color nameCol = m.isMe ? new Color(1f, 0.92f, 0.35f, 1f) : Color.white;
                    CreateText("Name", row.transform, m.name, new Vector2(-175f, 0f), new Vector2(190f, 36f), 18, nameCol, TextAnchor.MiddleLeft);
                    CreateText("Role", row.transform, m.isLeader ? "Bang chủ" : "Thành viên", new Vector2(0f, 0f), new Vector2(130f, 34f), 16, m.isLeader ? new Color(1f, 0.68f, 0.25f, 1f) : new Color(0.75f, 0.92f, 1f, 1f), TextAnchor.MiddleCenter);
                    CreateText("Lv", row.transform, $"Lv.{m.level}", new Vector2(115f, 0f), new Vector2(80f, 34f), 16, Color.white, TextAnchor.MiddleCenter);
                    CreateText("Check", row.transform, $"Đ.Danh: {m.checkInCount}", new Vector2(215f, 0f), new Vector2(115f, 34f), 15, new Color(0.55f, 1f, 0.65f, 1f), TextAnchor.MiddleRight);
                }
            }
        }

        private void OnClickCheckIn()
        {
            _lobby?.PlayClick();
            if (ClanManager.TryCheckIn(out int exp, out int gold, out int med))
            {
                if (homeToastText != null) homeToastText.text = $"Điểm danh thành công! +{exp} EXP Bang, +{gold:N0} Gold, +{med} Huy hiệu Bang!";
                _lobby?.RefreshAll();
                RefreshHomeClan();
            }
            else
            {
                if (homeToastText != null) homeToastText.text = "Hôm nay bạn đã điểm danh Bang rồi!";
            }
        }

        private void OnClickLeaveClan()
        {
            _lobby?.PlayClick();
            ClanManager.LeaveClan();
            RefreshView();
        }

        public void OpenTopClanPopup()
        {
            _lobby?.PlayClick();
            if (popupRankTopClanRoot == null) return;
            popupRankTopClanRoot.SetActive(true);
            popupRankTopClanRoot.transform.SetAsLastSibling();
            RefreshClanRankList(topClanListContent, topClanMyRankText);
        }

        private void OpenSettingPopup()
        {
            _lobby?.PlayClick();
            if (popupClanSettingRoot == null) return;
            _selectedFlagId = ClanManager.ClanFlagId;
            if (settingSloganInput != null) settingSloganInput.text = ClanManager.ClanSlogan;
            UpdateFlagPreview(settingFlagPreview, _selectedFlagId);
            popupClanSettingRoot.SetActive(true);
            popupClanSettingRoot.transform.SetAsLastSibling();
        }

        private void OnSaveSettings()
        {
            _lobby?.PlayClick();
            string sl = settingSloganInput != null ? settingSloganInput.text : ClanManager.ClanSlogan;
            ClanManager.UpdateClanSettings(sl, _selectedFlagId);
            if (popupClanSettingRoot != null) popupClanSettingRoot.SetActive(false);
            RefreshHomeClan();
        }

        private void OpenFlagPicker(bool forSetting)
        {
            _lobby?.PlayClick();
            _pickingFlagForSetting = forSetting;
            if (popupGuildFlagRoot == null) return;
            popupGuildFlagRoot.SetActive(true);
            popupGuildFlagRoot.transform.SetAsLastSibling();
        }

        private void BuildFlagGrid()
        {
            if (flagGridContent == null || clanFlagSprites == null) return;
            for (int i = flagGridContent.childCount - 1; i >= 0; i--)
                Destroy(flagGridContent.GetChild(i).gameObject);

            for (int i = 0; i < clanFlagSprites.Length; i++)
            {
                int flagId = i + 1;
                var go = new GameObject($"Flag_{flagId}");
                go.transform.SetParent(flagGridContent, false);
                var img = go.AddComponent<Image>();
                img.sprite = clanFlagSprites[i];
                img.preserveAspect = true;
                var btn = go.AddComponent<Button>();
                btn.targetGraphic = img;
                btn.onClick.AddListener(() =>
                {
                    _lobby?.PlayClick();
                    _selectedFlagId = flagId;
                    UpdateFlagPreview(_pickingFlagForSetting ? settingFlagPreview : createFlagPreview, _selectedFlagId);
                    if (popupGuildFlagRoot != null) popupGuildFlagRoot.SetActive(false);
                });
            }
        }

        private void RefreshClanRankList(Transform container, Text myRankLabel)
        {
            var list = ClanManager.GetTopClans(out int myRank);
            PopulateClanSummaryList(container, list, false, true);
            if (myRankLabel != null)
                myRankLabel.text = myRank > 0 ? $"Hạng Bang bạn: #{myRank}  •  Lv.{ClanManager.ClanLevel}" : "Bạn chưa gia nhập Bang hội";
        }

        private void PopulateClanSummaryList(Transform container, List<ClanSummaryEntry> list, bool showJoinBtn, bool showRankBadge)
        {
            if (container == null) return;
            for (int i = container.childCount - 1; i >= 0; i--)
                Destroy(container.GetChild(i).gameObject);

            for (int i = 0; i < list.Count; i++)
            {
                var c = list[i];
                var row = CreateRow(container, $"ItemClan_{c.id}", 760f, 76f, itemBgSprite);

                if (showRankBadge)
                {
                    if (i < 3 && rankMedalSprites != null && i < rankMedalSprites.Length && rankMedalSprites[i] != null)
                        CreateImg("RankMedal", row.transform, rankMedalSprites[i], new Vector2(-335f, 0f), new Vector2(48f, 48f));
                    else
                        CreateText("RankNum", row.transform, $"#{i + 1}", new Vector2(-335f, 0f), new Vector2(54f, 36f), 18, Color.white, TextAnchor.MiddleCenter);
                }

                Sprite flagSp = GetFlagSprite(c.flagId);
                float flagX = showRankBadge ? -275f : -330f;
                CreateImg("Flag", row.transform, flagSp, new Vector2(flagX, 0f), new Vector2(56f, 56f));

                Color nameCol = c.isPlayerClan ? new Color(1f, 0.92f, 0.3f, 1f) : Color.white;
                CreateText("Name", row.transform, $"{c.name} (ID:{c.id})", new Vector2(flagX + 165f, 14f), new Vector2(255f, 30f), 17, nameCol, TextAnchor.MiddleLeft);
                CreateText("Slogan", row.transform, c.slogan, new Vector2(flagX + 165f, -14f), new Vector2(255f, 24f), 13, new Color(0.82f, 0.9f, 1f, 1f), TextAnchor.MiddleLeft);
                CreateText("LvMem", row.transform, $"Lv.{c.level}  •  {c.memberCount}/{c.maxMembers}", new Vector2(120f, 0f), new Vector2(150f, 32f), 16, new Color(1f, 0.88f, 0.35f, 1f), TextAnchor.MiddleCenter);

                if (showJoinBtn)
                {
                    var btnGo = new GameObject("BtnJoin");
                    btnGo.transform.SetParent(row.transform, false);
                    var bRt = btnGo.AddComponent<RectTransform>();
                    bRt.anchoredPosition = new Vector2(290f, 0f);
                    bRt.sizeDelta = new Vector2(130f, 46f);
                    var bImg = btnGo.AddComponent<Image>();
                    bImg.sprite = joinBtnSprite;
                    bImg.type = joinBtnSprite != null ? Image.Type.Sliced : Image.Type.Simple;
                    var btn = btnGo.AddComponent<Button>();
                    btn.targetGraphic = bImg;
                    CreateText("Txt", btnGo.transform, "Gia nhập", Vector2.zero, new Vector2(120f, 36f), 16, Color.white, TextAnchor.MiddleCenter);
                    int capturedId = c.id;
                    btn.onClick.AddListener(() =>
                    {
                        _lobby?.PlayClick();
                        if (ClanManager.JoinClan(capturedId)) RefreshView();
                    });
                }
                else
                {
                    CreateText("Score", row.transform, $"{c.score:N0} đ", new Vector2(290f, 0f), new Vector2(120f, 32f), 17, new Color(0.45f, 1f, 0.55f, 1f), TextAnchor.MiddleRight);
                }
            }
        }

        private Sprite GetFlagSprite(int flagId)
        {
            if (clanFlagSprites == null || clanFlagSprites.Length == 0) return null;
            return clanFlagSprites[Mathf.Clamp(flagId - 1, 0, clanFlagSprites.Length - 1)];
        }

        private void UpdateFlagPreview(Image img, int flagId)
        {
            if (img == null) return;
            img.sprite = GetFlagSprite(flagId);
            img.preserveAspect = true;
        }

        private GameObject CreateRow(Transform parent, string name, float w, float h, Sprite bg)
        {
            var g = new GameObject(name);
            g.transform.SetParent(parent, false);
            var rt = g.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(w, h);
            var le = g.AddComponent<LayoutElement>();
            le.preferredWidth = w; le.preferredHeight = h;
            var img = g.AddComponent<Image>();
            img.sprite = bg;
            img.type = bg != null ? Image.Type.Sliced : Image.Type.Simple;
            return g;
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
            ol.effectDistance = new Vector2(1.2f, -1.2f);
            return t;
        }
    }
}
