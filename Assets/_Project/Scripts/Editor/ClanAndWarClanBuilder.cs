#if UNITY_EDITOR
using BoomBa.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.Editor
{
    public static class ClanAndWarClanBuilder
    {
        private const string LobbyScenePath = "Assets/_Project/Scenes/LobbyScene.unity";
        private const string UiRoot = "Assets/BoomBaAssets/UI_Original";

        [MenuItem("BoomBa/Vertical Slices/Build VS02 Clan & WarClan")]
        public static void BuildVS02()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogError("[VS02] Stop Play Mode before running ClanAndWarClanBuilder!");
                return;
            }

            EnsureNineSlice($"{UiRoot}/common/background/bgr_round_1.png", new Vector4(24, 24, 24, 24));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_round_7.png", new Vector4(24, 24, 24, 24));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_content_1.png", new Vector4(18, 18, 18, 18));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_content_12.png", new Vector4(14, 10, 14, 10));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_content_15.png", new Vector4(16, 16, 16, 16));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_content_21.png", new Vector4(16, 16, 16, 16));
            EnsureNineSlice($"{UiRoot}/common/button/btn_type1_1.png", new Vector4(16, 12, 16, 12));
            EnsureNineSlice($"{UiRoot}/common/button/btn_type1_3.png", new Vector4(16, 12, 16, 12));
            EnsureNineSlice($"{UiRoot}/common/button/btn_type1_4.png", new Vector4(16, 12, 16, 12));
            AssetDatabase.Refresh();

            var scene = EditorSceneManager.OpenScene(LobbyScenePath, OpenSceneMode.Single);
            var lobby = UnityEngine.Object.FindFirstObjectByType<LobbySceneController>();
            var canvas = UnityEngine.Object.FindFirstObjectByType<Canvas>();
            if (lobby == null || canvas == null)
            {
                Debug.LogError("[VS02] Missing LobbySceneController or Canvas!");
                return;
            }

            string[] oldNames = { "VS02_ClanPanel", "VS02_WarClanMapPanel" };
            foreach (var n in oldNames)
            {
                var old = canvas.transform.Find(n);
                if (old != null) UnityEngine.Object.DestroyImmediate(old.gameObject);
            }

            // Load sprites
            Sprite sceneBg = LoadFirstSprite($"{UiRoot}/scene/background.png");
            Sprite bgrRound1 = LoadFirstSprite($"{UiRoot}/common/background/bgr_round_1.png");
            Sprite bgrRound7 = LoadFirstSprite($"{UiRoot}/common/background/bgr_round_7.png");
            Sprite bgrContent1 = LoadFirstSprite($"{UiRoot}/common/background/bgr_content_1.png");
            Sprite bgrContent12 = LoadFirstSprite($"{UiRoot}/common/background/bgr_content_12.png");
            Sprite bgrContent15 = LoadFirstSprite($"{UiRoot}/common/background/bgr_content_15.png");
            Sprite bgrContent21 = LoadFirstSprite($"{UiRoot}/common/background/bgr_content_21.png");
            Sprite roomTitle = LoadFirstSprite($"{UiRoot}/roomscene/title.png");
            Sprite btnBack = LoadFirstSprite($"{UiRoot}/common/button/btn_back.png");
            Sprite btnClose1 = LoadFirstSprite($"{UiRoot}/common/button/btn_close_1.png");
            Sprite btnType11 = LoadFirstSprite($"{UiRoot}/common/button/btn_type1_1.png");
            Sprite btnType13 = LoadFirstSprite($"{UiRoot}/common/button/btn_type1_3.png");
            Sprite btnType14 = LoadFirstSprite($"{UiRoot}/common/button/btn_type1_4.png");
            Sprite tab3On = LoadFirstSprite($"{UiRoot}/common/tab/tab_3_on.png");
            Sprite tab32On = LoadFirstSprite($"{UiRoot}/common/tab/tab_3_2_on.png");
            Sprite progBg = LoadFirstSprite($"{UiRoot}/common/progress/progress_bar4.png");
            Sprite progFill = LoadFirstSprite($"{UiRoot}/common/progress/progress_bar5.png");
            Sprite bgrLvl3 = LoadFirstSprite($"{UiRoot}/common/other/bgr_lvl_3.png");
            Sprite redDotSp = LoadFirstSprite($"{UiRoot}/common/notification.png");
            Sprite gemIcon = LoadFirstSprite($"{UiRoot}/common/icon/gem.png");
            Sprite bgrItemLbl = LoadFirstSprite($"{UiRoot}/equipscene/bgr_item_lable.png");

            Sprite clanIconMember = LoadFirstSprite($"{UiRoot}/clanscene/icon_member.png");
            Sprite clanDiemDanh = LoadFirstSprite($"{UiRoot}/clanscene/diem_danh.png");
            Sprite clanDiemDanhHide = LoadFirstSprite($"{UiRoot}/clanscene/diem_danh_hide.png");
            Sprite clanChat = LoadFirstSprite($"{UiRoot}/clanscene/chat.png");
            Sprite clanRank = LoadFirstSprite($"{UiRoot}/clanscene/rank.png");
            Sprite clanSetting = LoadFirstSprite($"{UiRoot}/clanscene/setting.png");
            Sprite clanCamp = LoadFirstSprite($"{UiRoot}/clanscene/camp.png");
            Sprite clanFind = LoadFirstSprite($"{UiRoot}/clanscene/find_btn.png");
            Sprite clanRefresh = LoadFirstSprite($"{UiRoot}/clanscene/refresh_btn.png");
            Sprite clanLobbyIcon = LoadFirstSprite($"{UiRoot}/lobby_icons/clan.png");

            var flags = new Sprite[13];
            for (int i = 0; i < 13; i++)
                flags[i] = LoadFirstSprite($"{UiRoot}/clanscene/icon/clan_flag_{i + 1}.png");

            var rankMedals = new Sprite[]
            {
                LoadFirstSprite($"{UiRoot}/clanscene/clan_rank1.png"),
                LoadFirstSprite($"{UiRoot}/clanscene/clan_rank2.png"),
                LoadFirstSprite($"{UiRoot}/clanscene/clan_rank3.png")
            };

            Sprite warMapNormal = LoadFirstSprite($"{UiRoot}/warclan/bgr_map_clan_normal.png");
            Sprite warMapSuper = LoadFirstSprite($"{UiRoot}/warclan/bgr_map_clan.png");
            Sprite warTabNormal = LoadFirstSprite($"{UiRoot}/warclan/tab_normal.png");
            Sprite warTabSuper = LoadFirstSprite($"{UiRoot}/warclan/tab_super.png");
            Sprite warTitle = LoadFirstSprite($"{UiRoot}/warclan/bgr_title.png");
            Sprite warItem0 = LoadFirstSprite($"{UiRoot}/warclan/bgr_item_0.png");
            Sprite warItem1 = LoadFirstSprite($"{UiRoot}/warclan/bgr_item_1.png");
            Sprite warRankBtn = LoadFirstSprite($"{UiRoot}/warclan/Rank_btn.png");
            Sprite warStatBtn = LoadFirstSprite($"{UiRoot}/warclan/Statistical_btn.png");

            var normalGates = new Sprite[11];
            var superGates = new Sprite[11];
            for (int i = 0; i < 11; i++)
            {
                normalGates[i] = LoadFirstSprite($"{UiRoot}/warclan/gate_{i + 1}_normal.png");
                superGates[i] = LoadFirstSprite($"{UiRoot}/warclan/gate_{i + 1}.png");
            }

            Color goldCol = new Color(1f, 0.86f, 0.25f, 1f);
            Color cyanCol = new Color(0.45f, 0.96f, 1f, 1f);

            // =========================================================================
            // 1. VS02_ClanPanel (PopupClanCreate + HomeClan + Flag + Rank + Setting)
            // =========================================================================
            var clanRoot = CreateFullScreenGo("VS02_ClanPanel", canvas.transform);
            var clanCtrl = clanRoot.AddComponent<ClanPanelController>();
            clanCtrl.clanFlagSprites = flags;
            clanCtrl.rankMedalSprites = rankMedals;
            clanCtrl.itemBgSprite = bgrContent15;
            clanCtrl.joinBtnSprite = btnType11;
            clanCtrl.checkInActiveSprite = clanDiemDanh;
            clanCtrl.checkInDoneSprite = clanDiemDanhHide;
            clanCtrl.tabOnSprite = tab3On;
            clanCtrl.tabOffSprite = tab32On;

            // --- 1A. PopupClanCreate (895x592) ---
            var createOverlay = CreateFullScreenGo("PopupClanCreate", clanRoot.transform);
            createOverlay.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.65f);
            clanCtrl.popupClanCreateRoot = createOverlay;

            var cPanel = CreateSliced("Bgr", createOverlay.transform, bgrRound1, Vector2.zero, new Vector2(895f, 592f), Color.white);
            CreateTxt("Title", cPanel.transform, "BANG HỘI", new Vector2(0f, 260f), new Vector2(360f, 40f), 26, goldCol, TextAnchor.MiddleCenter);
            clanCtrl.createCloseButton = CreateBtn("BtnClose", cPanel.transform, btnClose1, "", new Vector2(420f, 268f), new Vector2(64f, 66f), 16, Color.white, false);

            // 4 Tabs
            string[] tabLabels = { "Gợi ý", "Thành lập", "Tìm kiếm", "Xếp hạng" };
            clanCtrl.createTabButtons = new Button[4];
            clanCtrl.createTabContents = new GameObject[4];
            for (int i = 0; i < 4; i++)
            {
                clanCtrl.createTabButtons[i] = CreateBtn($"Tab_{i}", cPanel.transform, tab3On, tabLabels[i], new Vector2(-285f + i * 190f, 204f), new Vector2(180f, 46f), 18, Color.white, true);
            }

            var contentBox = CreateSliced("ContentBox", cPanel.transform, bgrContent1, new Vector2(0f, -34f), new Vector2(835f, 425f), Color.white);

            // Tab 0: Gợi ý
            var tab0 = CreateEmpty("Tab0_Suggest", contentBox.transform, Vector2.zero, new Vector2(810f, 405f));
            clanCtrl.createTabContents[0] = tab0;
            clanCtrl.refreshSuggestButton = CreateBtn("RefreshBtn", tab0.transform, clanRefresh, "", new Vector2(365f, 178f), new Vector2(46f, 46f), 14, Color.white, false);
            CreateTxt("Hint0", tab0.transform, "Danh sách Bang hội gợi ý (Gia nhập miễn phí):", new Vector2(-60f, 178f), new Vector2(560f, 32f), 17, goldCol, TextAnchor.MiddleLeft);
            clanCtrl.suggestListContent = CreateScrollList("ScrollSuggest", tab0.transform, bgrContent21, new Vector2(0f, -20f), new Vector2(790f, 345f), 6f);

            // Tab 1: Thành lập
            var tab1 = CreateEmpty("Tab1_Create", contentBox.transform, Vector2.zero, new Vector2(810f, 405f));
            clanCtrl.createTabContents[1] = tab1;
            CreateTxt("LblName", tab1.transform, "Tên Bang hội:", new Vector2(-240f, 130f), new Vector2(180f, 34f), 18, Color.white, TextAnchor.MiddleRight);
            clanCtrl.createNameInput = CreateInput("InputName", tab1.transform, bgrContent12, "Nhập tên Bang (ít nhất 2 ký tự)...", new Vector2(40f, 130f), new Vector2(340f, 44f));

            CreateTxt("LblFlag", tab1.transform, "Cờ Bang:", new Vector2(-240f, 55f), new Vector2(180f, 34f), 18, Color.white, TextAnchor.MiddleRight);
            clanCtrl.createFlagPreview = CreateImg("FlagPreview", tab1.transform, flags[0], new Vector2(-70f, 55f), new Vector2(76f, 76f), Color.white, true);
            clanCtrl.chooseFlagButton = CreateBtn("BtnChooseFlag", tab1.transform, btnType11, "Chọn Cờ", new Vector2(65f, 55f), new Vector2(140f, 44f), 17, Color.white, true);

            CreateTxt("LblSlogan", tab1.transform, "Khẩu hiệu:", new Vector2(-240f, -25f), new Vector2(180f, 34f), 18, Color.white, TextAnchor.MiddleRight);
            clanCtrl.createSloganInput = CreateInput("InputSlogan", tab1.transform, bgrContent12, "Nhập khẩu hiệu Bang hội...", new Vector2(40f, -25f), new Vector2(340f, 44f));

            var costBar = CreateEmpty("CostBar", tab1.transform, new Vector2(0f, -92f), new Vector2(260f, 38f));
            CreateImg("GemIco", costBar.transform, gemIcon, new Vector2(-72f, 0f), new Vector2(32f, 32f), Color.white, true);
            CreateTxt("CostTxt", costBar.transform, "Phí lập Bang: 500 Gem", new Vector2(26f, 0f), new Vector2(210f, 32f), 18, cyanCol, TextAnchor.MiddleLeft);

            clanCtrl.confirmCreateButton = CreateBtn("BtnConfirmCreate", tab1.transform, btnType11, "THÀNH LẬP BANG", new Vector2(0f, -145f), new Vector2(240f, 54f), 20, Color.white, true);
            clanCtrl.createFeedbackText = CreateTxt("Feedback", tab1.transform, "", new Vector2(0f, -188f), new Vector2(620f, 30f), 16, goldCol, TextAnchor.MiddleCenter);

            // Tab 2: Tìm kiếm
            var tab2 = CreateEmpty("Tab2_Search", contentBox.transform, Vector2.zero, new Vector2(810f, 405f));
            clanCtrl.createTabContents[2] = tab2;
            clanCtrl.searchQueryInput = CreateInput("InputSearch", tab2.transform, bgrContent12, "Nhập tên hoặc ID Bang...", new Vector2(-175f, 168f), new Vector2(360f, 44f));
            clanCtrl.searchByIdToggle = CreateToggle("ToggleById", tab2.transform, "Tìm theo ID", new Vector2(95f, 168f));
            clanCtrl.searchSubmitButton = CreateBtn("BtnFind", tab2.transform, clanFind, "", new Vector2(260f, 168f), new Vector2(110f, 46f), 16, Color.white, false);
            clanCtrl.searchListContent = CreateScrollList("ScrollSearch", tab2.transform, bgrContent21, new Vector2(0f, -24f), new Vector2(790f, 330f), 6f);

            // Tab 3: Xếp hạng
            var tab3 = CreateEmpty("Tab3_Rank", contentBox.transform, Vector2.zero, new Vector2(810f, 405f));
            clanCtrl.createTabContents[3] = tab3;
            clanCtrl.createRankListContent = CreateScrollList("ScrollCreateRank", tab3.transform, bgrContent21, Vector2.zero, new Vector2(790f, 385f), 6f);

            // --- 1B. HomeClan (ClanScene.unity YAML) ---
            var homeRoot = CreateFullScreenGo("HomeClan", clanRoot.transform);
            clanCtrl.homeClanRoot = homeRoot;
            CreateFullScreenImg("HomeBg", homeRoot.transform, sceneBg, Color.white);
            var hTitleBar = CreateTopBar("HomeTitleBar", homeRoot.transform, roomTitle, 58f);
            clanCtrl.homeBackButton = CreateBtn("BtnBack", hTitleBar.transform, btnBack, "", new Vector2(-550f, 0f), new Vector2(140f, 50f), 16, Color.white, false);
            CreateTxt("HomeTitleTxt", hTitleBar.transform, "BANG HỘI", Vector2.zero, new Vector2(360f, 44f), 26, goldCol, TextAnchor.MiddleCenter);

            // MenuPanel (left, 472 wide)
            var menuPanel = CreateSliced("MenuPanel", homeRoot.transform, bgrRound7, new Vector2(-365f, -20f), new Vector2(472f, 595f), Color.white);
            clanCtrl.homeFlagIcon = CreateImg("IconClan", menuPanel.transform, flags[0], new Vector2(-165f, 228f), new Vector2(96f, 96f), Color.white, true);
            clanCtrl.homeClanNameText = CreateTxt("NameClan", menuPanel.transform, "Tên Bang", new Vector2(35f, 250f), new Vector2(280f, 36f), 23, goldCol, TextAnchor.MiddleLeft);
            clanCtrl.homeClanIdText = CreateTxt("IdClan", menuPanel.transform, "ID: 2001", new Vector2(35f, 218f), new Vector2(280f, 28f), 16, cyanCol, TextAnchor.MiddleLeft);
            CreateImg("MemIcon", menuPanel.transform, clanIconMember, new Vector2(-95f, 186f), new Vector2(28f, 28f), Color.white, true);
            clanCtrl.homeMemberCountText = CreateTxt("MemCount", menuPanel.transform, "5/15", new Vector2(-10f, 186f), new Vector2(120f, 28f), 17, Color.white, TextAnchor.MiddleLeft);

            // EXP bar + Level badge
            var lvlBadge = CreateImg("LvlBadge", menuPanel.transform, bgrLvl3, new Vector2(-175f, 134f), new Vector2(76f, 36f), Color.white, true);
            clanCtrl.homeLevelText = CreateTxt("LvlTxt", lvlBadge.transform, "Lv.1", Vector2.zero, new Vector2(70f, 30f), 16, goldCol, TextAnchor.MiddleCenter);
            var expBg = CreateImg("ExpBg", menuPanel.transform, progBg, new Vector2(45f, 134f), new Vector2(320f, 28f), Color.white, false);
            var expFill = CreateImg("ExpFill", expBg.transform, progFill, Vector2.zero, new Vector2(312f, 20f), Color.white, false);
            expFill.type = Image.Type.Filled; expFill.fillMethod = Image.FillMethod.Horizontal; expFill.fillAmount = 0.25f;
            clanCtrl.homeExpFillImage = expFill;
            clanCtrl.homeExpText = CreateTxt("ExpTxt", expBg.transform, "EXP: 0/400", Vector2.zero, new Vector2(300f, 26f), 14, Color.white, TextAnchor.MiddleCenter);

            // Slogan box
            var sloganBox = CreateSliced("SloganBox", menuPanel.transform, bgrContent15, new Vector2(0f, 68f), new Vector2(424f, 68f), Color.white);
            clanCtrl.homeSloganText = CreateTxt("SloganTxt", sloganBox.transform, "\"Đoàn kết là sức mạnh!\"", Vector2.zero, new Vector2(395f, 54f), 16, Color.white, TextAnchor.MiddleCenter);

            // 4 Function buttons
            clanCtrl.checkInButton = CreateBtn("BtnCheckIn", menuPanel.transform, clanDiemDanh, "", new Vector2(-156f, -20f), new Vector2(92f, 82f), 14, Color.white, false);
            clanCtrl.checkInButtonImage = clanCtrl.checkInButton.image;
            clanCtrl.checkInRedDot = CreateImg("RedDot", clanCtrl.checkInButton.transform, redDotSp, new Vector2(34f, 30f), new Vector2(26f, 26f), Color.white, true).gameObject;
            clanCtrl.clanChatButton = CreateBtn("BtnChat", menuPanel.transform, clanChat, "", new Vector2(-52f, -20f), new Vector2(92f, 82f), 14, Color.white, false);
            clanCtrl.clanRankButton = CreateBtn("BtnRank", menuPanel.transform, clanRank, "", new Vector2(52f, -20f), new Vector2(92f, 82f), 14, Color.white, false);
            clanCtrl.clanSettingButton = CreateBtn("BtnSetting", menuPanel.transform, clanSetting, "", new Vector2(156f, -20f), new Vector2(92f, 82f), 14, Color.white, false);

            // Big WarClan Camp button (422x129)
            clanCtrl.warClanCampButton = CreateBtn("Button_Camp", menuPanel.transform, clanCamp, "BANG CHIẾN", new Vector2(0f, -142f), new Vector2(422f, 118f), 24, goldCol, false);

            // Toast & LeaveClan
            clanCtrl.homeToastText = CreateTxt("HomeToast", menuPanel.transform, "", new Vector2(-58f, -242f), new Vector2(300f, 52f), 14, cyanCol, TextAnchor.MiddleLeft);
            clanCtrl.leaveClanButton = CreateBtn("LeaveClan", menuPanel.transform, btnType13, "Rời Bang", new Vector2(158f, -246f), new Vector2(115f, 50f), 16, Color.white, true);

            // MemberPanel (right, 636 wide)
            var memPanel = CreateSliced("MemberPanel", homeRoot.transform, bgrRound1, new Vector2(245f, -20f), new Vector2(636f, 595f), Color.white);
            CreateTxt("MemTitle", memPanel.transform, "THÀNH VIÊN BANG HỘI", new Vector2(0f, 262f), new Vector2(440f, 38f), 22, goldCol, TextAnchor.MiddleCenter);
            clanCtrl.memberListContent = CreateScrollList("ScrollMembers", memPanel.transform, bgrContent1, new Vector2(0f, -20f), new Vector2(600f, 510f), 6f);

            // --- 1C. Sub-Popup: PopupGuildFlag (13 flags) ---
            var flagOverlay = CreateFullScreenGo("PopupGuildFlag", clanRoot.transform);
            flagOverlay.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.7f);
            var flagBox = CreateSliced("Bgr", flagOverlay.transform, bgrRound7, Vector2.zero, new Vector2(620f, 440f), Color.white);
            CreateTxt("Title", flagBox.transform, "CHỌN CỜ BANG (13 MẪU)", new Vector2(0f, 184f), new Vector2(420f, 36f), 22, goldCol, TextAnchor.MiddleCenter);
            clanCtrl.flagCloseButton = CreateBtn("Close", flagBox.transform, btnClose1, "", new Vector2(286f, 192f), new Vector2(60f, 62f), 14, Color.white, false);
            var gridGo = CreateEmpty("FlagGrid", flagBox.transform, new Vector2(0f, -16f), new Vector2(560f, 330f));
            var glg = gridGo.AddComponent<GridLayoutGroup>();
            glg.cellSize = new Vector2(92f, 92f);
            glg.spacing = new Vector2(16f, 16f);
            glg.childAlignment = TextAnchor.MiddleCenter;
            clanCtrl.flagGridContent = gridGo.transform;
            clanCtrl.popupGuildFlagRoot = flagOverlay;

            // --- 1D. Sub-Popup: PopupRankTopClan ---
            var rankOverlay = CreateFullScreenGo("PopupRankTopClan", clanRoot.transform);
            rankOverlay.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.7f);
            var rankBox = CreateSliced("Bgr", rankOverlay.transform, bgrRound7, Vector2.zero, new Vector2(840f, 560f), Color.white);
            CreateTxt("Title", rankBox.transform, "BẢNG XẾP HẠNG BANG HỘI", new Vector2(0f, 242f), new Vector2(480f, 38f), 24, goldCol, TextAnchor.MiddleCenter);
            clanCtrl.topClanCloseButton = CreateBtn("Close", rankBox.transform, btnClose1, "", new Vector2(394f, 252f), new Vector2(60f, 62f), 14, Color.white, false);
            clanCtrl.topClanListContent = CreateScrollList("ScrollTopClan", rankBox.transform, bgrContent21, new Vector2(0f, 10f), new Vector2(790f, 395f), 6f);
            clanCtrl.topClanMyRankText = CreateTxt("MyRankTxt", rankBox.transform, "", new Vector2(0f, -228f), new Vector2(740f, 34f), 18, cyanCol, TextAnchor.MiddleCenter);
            clanCtrl.popupRankTopClanRoot = rankOverlay;

            // --- 1E. Sub-Popup: PopupClanSetting ---
            var setOverlay = CreateFullScreenGo("PopupClanSetting", clanRoot.transform);
            setOverlay.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.7f);
            var setBox = CreateSliced("Bgr", setOverlay.transform, bgrRound7, Vector2.zero, new Vector2(560f, 360f), Color.white);
            CreateTxt("Title", setBox.transform, "CÀI ĐẶT BANG HỘI", new Vector2(0f, 142f), new Vector2(360f, 36f), 22, goldCol, TextAnchor.MiddleCenter);
            clanCtrl.settingCloseButton = CreateBtn("Close", setBox.transform, btnClose1, "", new Vector2(256f, 152f), new Vector2(58f, 60f), 14, Color.white, false);
            clanCtrl.settingFlagPreview = CreateImg("SetFlag", setBox.transform, flags[0], new Vector2(-120f, 54f), new Vector2(76f, 76f), Color.white, true);
            clanCtrl.settingChooseFlagButton = CreateBtn("SetChooseFlag", setBox.transform, btnType11, "Đổi Cờ", new Vector2(40f, 54f), new Vector2(150f, 44f), 17, Color.white, true);
            clanCtrl.settingSloganInput = CreateInput("SetSlogan", setBox.transform, bgrContent12, "Khẩu hiệu mới...", new Vector2(0f, -28f), new Vector2(420f, 44f));
            clanCtrl.settingSaveButton = CreateBtn("SetSave", setBox.transform, btnType11, "LƯU THAY ĐỔI", new Vector2(0f, -112f), new Vector2(210f, 48f), 18, Color.white, true);
            clanCtrl.popupClanSettingRoot = setOverlay;

            clanRoot.SetActive(false);

            // =========================================================================
            // 2. VS02_WarClanMapPanel (MapWarClanScene.unity + PopupInfoGateWarClan)
            // =========================================================================
            var warRoot = CreateFullScreenGo("VS02_WarClanMapPanel", canvas.transform);
            var warCtrl = warRoot.AddComponent<WarClanMapController>();
            warCtrl.normalMapSprite = warMapNormal;
            warCtrl.superMapSprite = warMapSuper;
            warCtrl.normalGateSprites = normalGates;
            warCtrl.superGateSprites = superGates;
            warCtrl.rowBg0 = warItem0;
            warCtrl.rowBg1 = warItem1;

            warCtrl.mapBackgroundImage = CreateFullScreenImg("WarMapBg", warRoot.transform, warMapNormal, Color.white);
            var wTitleBar = CreateTopBar("WarTitleBar", warRoot.transform, roomTitle, 58f);
            warCtrl.backButton = CreateBtn("BtnBack", wTitleBar.transform, btnBack, "", new Vector2(-550f, 0f), new Vector2(140f, 50f), 16, Color.white, false);
            CreateTxt("WarTitleTxt", wTitleBar.transform, "BẢN ĐỒ BANG CHIẾN (11 LÃNH THỔ)", Vector2.zero, new Vector2(520f, 44f), 24, goldCol, TextAnchor.MiddleCenter);

            // Mode Tabs: Normal ("THƯỜNG" overlay) & Super (already has "CAO CẤP" on sprite)
            warCtrl.normalTabButton = CreateBtn("Button_Normal", warRoot.transform, warTabNormal, "THƯỜNG", new Vector2(-115f, 268f), new Vector2(200f, 56f), 20, Color.white, false);
            warCtrl.superTabButton = CreateBtn("Button_Super", warRoot.transform, warTabSuper, "", new Vector2(115f, 268f), new Vector2(200f, 56f), 20, Color.white, false);

            // Top-right Rank & Statistical buttons
            warCtrl.rankButton = CreateBtn("Rank_btn", warRoot.transform, warRankBtn, "", new Vector2(510f, 265f), new Vector2(72f, 72f), 14, Color.white, false);
            warCtrl.statisticalButton = CreateBtn("Statistical_btn", warRoot.transform, warStatBtn, "", new Vector2(590f, 265f), new Vector2(72f, 72f), 14, Color.white, false);
            warCtrl.toastText = CreateTxt("WarToast", warRoot.transform, "Chọn 1 trong 11 lãnh thổ để khiêu chiến Bang Chiến!", new Vector2(0f, -328f), new Vector2(880f, 34f), 17, goldCol, TextAnchor.MiddleCenter);

            // 11 Territory Gates distributed cleanly across the map
            Vector2[] gatePositions =
            {
                new Vector2(-460f,  120f), new Vector2(-240f,  155f), new Vector2(   0f,  135f), new Vector2( 250f,  155f), new Vector2( 470f,  120f),
                new Vector2(-380f,  -40f), new Vector2(-130f,  -15f), new Vector2( 130f,  -15f), new Vector2( 380f,  -40f),
                new Vector2(-210f, -195f), new Vector2( 210f, -195f)
            };
            warCtrl.gateButtons = new Button[11];
            warCtrl.gatePointLabels = new Text[11];
            for (int i = 0; i < 11; i++)
            {
                var gBtn = CreateBtn($"Gate_{i + 1}", warRoot.transform, normalGates[i], "", gatePositions[i], new Vector2(128f, 118f), 14, Color.white, false);
                gBtn.image.preserveAspect = true;
                warCtrl.gateButtons[i] = gBtn;
                warCtrl.gatePointLabels[i] = CreateTxt("GateLbl", gBtn.transform, $"Cổng {i + 1}\n0 đ", new Vector2(0f, -66f), new Vector2(130f, 40f), 14, Color.white, TextAnchor.MiddleCenter);
            }

            // PopupInfoGateWarClan (1015x573)
            var gInfoOverlay = CreateFullScreenGo("PopupInfoGateWarClan", warRoot.transform);
            gInfoOverlay.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.7f);
            var gInfoBox = CreateSliced("Bgr", gInfoOverlay.transform, bgrRound7, Vector2.zero, new Vector2(1015f, 573f), Color.white);
            var gTitleBg = CreateImg("TitleBg", gInfoBox.transform, warTitle, new Vector2(0f, 250f), new Vector2(680f, 54f), Color.white, false);
            warCtrl.gateInfoTitleText = CreateTxt("TitleTxt", gTitleBg.transform, "LÃNH THỔ BANG CHIẾN #1", Vector2.zero, new Vector2(640f, 42f), 22, goldCol, TextAnchor.MiddleCenter);
            warCtrl.gateInfoCloseButton = CreateBtn("Close", gInfoBox.transform, btnClose1, "", new Vector2(478f, 260f), new Vector2(64f, 66f), 16, Color.white, false);

            // Left: PanelRank
            var pRank = CreateSliced("PanelRank", gInfoBox.transform, bgrContent21, new Vector2(-245f, -20f), new Vector2(455f, 445f), Color.white);
            CreateTxt("RankHdr", pRank.transform, "BXH CHIẾM GIỮ LÃNH THỔ", new Vector2(0f, 198f), new Vector2(400f, 32f), 18, goldCol, TextAnchor.MiddleCenter);
            warCtrl.gateRankListContent = CreateScrollList("ScrollGateRank", pRank.transform, bgrContent1, new Vector2(0f, 12f), new Vector2(430f, 330f), 4f);
            var yourClanBar = CreateSliced("YourClan", pRank.transform, warItem1, new Vector2(0f, -188f), new Vector2(430f, 44f), Color.white);
            warCtrl.yourClanGateText = CreateTxt("YourClanTxt", yourClanBar.transform, "Bang của bạn: #1", Vector2.zero, new Vector2(410f, 34f), 16, goldCol, TextAnchor.MiddleCenter);

            // Right: PanelDetail
            var pDetail = CreateSliced("PanelDetail", gInfoBox.transform, bgrContent21, new Vector2(245f, -20f), new Vector2(455f, 445f), Color.white);
            CreateTxt("DetailHdr", pDetail.transform, "THÔNG TIN & PHẦN THƯỞNG", new Vector2(0f, 198f), new Vector2(400f, 32f), 18, goldCol, TextAnchor.MiddleCenter);
            warCtrl.gateDetailDescText = CreateTxt("DetailDesc", pDetail.transform, "", new Vector2(0f, 118f), new Vector2(410f, 100f), 16, Color.white, TextAnchor.MiddleCenter);

            var rewardChip1 = CreateImg("RewardChip1", pDetail.transform, bgrItemLbl, new Vector2(-105f, -8f), new Vector2(180f, 76f), Color.white, false);
            CreateTxt("R1", rewardChip1.transform, "Thắng: +50 đ\n+3,000 Gold", Vector2.zero, new Vector2(165f, 64f), 15, new Color(0.5f, 1f, 0.55f, 1f), TextAnchor.MiddleCenter);
            var rewardChip2 = CreateImg("RewardChip2", pDetail.transform, bgrItemLbl, new Vector2(105f, -8f), new Vector2(180f, 76f), Color.white, false);
            CreateTxt("R2", rewardChip2.transform, "+150 EXP Bang\n+20 Huy hiệu", Vector2.zero, new Vector2(165f, 64f), 15, cyanCol, TextAnchor.MiddleCenter);

            warCtrl.enterGateBattleButton = CreateBtn("BtnEnterWar", pDetail.transform, btnType14, "VÀO LÃNH THỔ", new Vector2(0f, -155f), new Vector2(225f, 65f), 20, Color.white, true);
            warCtrl.popupGateInfoRoot = gInfoOverlay;
            gInfoOverlay.SetActive(false);

            warRoot.SetActive(false);

            // =========================================================================
            // 3. Wire LobbySceneController + Lobby Clan button
            // =========================================================================
            lobby.clanPanel = clanCtrl;
            lobby.warClanMapPanel = warCtrl;

            Transform btnParent = lobby.hinh1HomeGroup != null ? lobby.hinh1HomeGroup.transform : canvas.transform;
            var oldClanBtn = btnParent.Find("VS02_BtnClan");
            if (oldClanBtn != null) UnityEngine.Object.DestroyImmediate(oldClanBtn.gameObject);
            var clanBtn = CreateBtn("VS02_BtnClan", btnParent, clanLobbyIcon, "", new Vector2(-435f, -295f), new Vector2(78f, 78f), 14, Color.white, false);
            clanBtn.image.preserveAspect = true;
            CreateTxt("ClanLbl", clanBtn.transform, "Bang Hội", new Vector2(0f, -44f), new Vector2(100f, 24f), 14, Color.white, TextAnchor.MiddleCenter);
            lobby.clanButton = clanBtn;

            EditorUtility.SetDirty(lobby);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[VS02] Built ClanPanel, WarClanMapPanel & Lobby Clan button in LobbyScene.unity!");
        }

        // ==================== Helpers ====================
        private static Sprite LoadFirstSprite(string assetPath)
        {
            var sp = AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
            if (sp != null) return sp;
            var all = AssetDatabase.LoadAllAssetsAtPath(assetPath);
            if (all != null) foreach (var o in all) if (o is Sprite s) return s;
            return null;
        }

        private static void EnsureNineSlice(string path, Vector4 border)
        {
            var imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp == null) return;
            bool changed = false;
            if (imp.textureType != TextureImporterType.Sprite) { imp.textureType = TextureImporterType.Sprite; changed = true; }
            if (imp.spriteBorder != border) { imp.spriteBorder = border; changed = true; }
            if (changed) imp.SaveAndReimport();
        }

        private static GameObject CreateFullScreenGo(string name, Transform parent)
        {
            var g = new GameObject(name);
            g.transform.SetParent(parent, false);
            var rt = g.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            return g;
        }

        private static Image CreateFullScreenImg(string name, Transform parent, Sprite sp, Color col)
        {
            var g = CreateFullScreenGo(name, parent);
            var img = g.AddComponent<Image>();
            img.sprite = sp; img.color = col;
            return img;
        }

        private static GameObject CreateTopBar(string name, Transform parent, Sprite sp, float h)
        {
            var g = new GameObject(name);
            g.transform.SetParent(parent, false);
            var rt = g.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f); rt.anchorMax = new Vector2(1f, 1f); rt.pivot = new Vector2(0.5f, 1f);
            rt.anchoredPosition = Vector2.zero; rt.sizeDelta = new Vector2(0f, h);
            var img = g.AddComponent<Image>();
            img.sprite = sp; img.color = Color.white;
            return g;
        }

        private static GameObject CreateEmpty(string name, Transform parent, Vector2 pos, Vector2 size)
        {
            var g = new GameObject(name);
            g.transform.SetParent(parent, false);
            var rt = g.AddComponent<RectTransform>();
            rt.anchoredPosition = pos; rt.sizeDelta = size;
            return g;
        }

        private static Image CreateImg(string name, Transform parent, Sprite sp, Vector2 pos, Vector2 size, Color col, bool preserveAspect)
        {
            var g = CreateEmpty(name, parent, pos, size);
            var img = g.AddComponent<Image>();
            img.sprite = sp; img.color = col; img.preserveAspect = preserveAspect; img.raycastTarget = false;
            return img;
        }

        private static GameObject CreateSliced(string name, Transform parent, Sprite sp, Vector2 pos, Vector2 size, Color col)
        {
            var g = CreateEmpty(name, parent, pos, size);
            var img = g.AddComponent<Image>();
            img.sprite = sp; img.type = sp != null ? Image.Type.Sliced : Image.Type.Simple; img.color = col;
            return g;
        }

        private static Button CreateBtn(string name, Transform parent, Sprite sp, string label, Vector2 pos, Vector2 size, int fontSize, Color textCol, bool sliced)
        {
            var g = CreateEmpty(name, parent, pos, size);
            var img = g.AddComponent<Image>();
            img.sprite = sp; img.type = (sliced && sp != null) ? Image.Type.Sliced : Image.Type.Simple; img.color = Color.white;
            var btn = g.AddComponent<Button>();
            btn.targetGraphic = img;
            if (!string.IsNullOrEmpty(label))
                CreateTxt("Text", g.transform, label, Vector2.zero, size - new Vector2(10f, 6f), fontSize, textCol, TextAnchor.MiddleCenter);
            return btn;
        }

        private static Text CreateTxt(string name, Transform parent, string text, Vector2 pos, Vector2 size, int fontSize, Color col, TextAnchor align)
        {
            var g = CreateEmpty(name, parent, pos, size);
            var t = g.AddComponent<Text>();
            t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ?? Resources.GetBuiltinResource<Font>("Arial.ttf");
            t.text = text; t.fontSize = fontSize; t.fontStyle = FontStyle.Bold; t.color = col; t.alignment = align; t.raycastTarget = false;
            var ol = g.AddComponent<Outline>();
            ol.effectColor = new Color(0f, 0f, 0f, 0.85f);
            ol.effectDistance = new Vector2(1.2f, -1.2f);
            return t;
        }

        private static InputField CreateInput(string name, Transform parent, Sprite bg, string placeholder, Vector2 pos, Vector2 size)
        {
            var g = CreateSliced(name, parent, bg, pos, size, Color.white);
            var inp = g.AddComponent<InputField>();
            var txt = CreateTxt("Text", g.transform, "", Vector2.zero, size - new Vector2(20f, 8f), 17, Color.white, TextAnchor.MiddleLeft);
            txt.supportRichText = false;
            var ph = CreateTxt("Placeholder", g.transform, placeholder, Vector2.zero, size - new Vector2(20f, 8f), 16, new Color(0.75f, 0.78f, 0.85f, 0.8f), TextAnchor.MiddleLeft);
            inp.textComponent = txt;
            inp.placeholder = ph;
            return inp;
        }

        private static Toggle CreateToggle(string name, Transform parent, string label, Vector2 pos)
        {
            var g = CreateEmpty(name, parent, pos, new Vector2(145f, 36f));
            var tog = g.AddComponent<Toggle>();
            var bg = CreateEmpty("Bg", g.transform, new Vector2(-50f, 0f), new Vector2(28f, 28f));
            var bgImg = bg.AddComponent<Image>(); bgImg.color = new Color(0.2f, 0.25f, 0.35f, 1f);
            var chk = CreateEmpty("Check", bg.transform, Vector2.zero, new Vector2(18f, 18f));
            var chkImg = chk.AddComponent<Image>(); chkImg.color = new Color(0.35f, 0.95f, 0.45f, 1f);
            tog.targetGraphic = bgImg; tog.graphic = chkImg; tog.isOn = false;
            CreateTxt("Lbl", g.transform, label, new Vector2(18f, 0f), new Vector2(105f, 30f), 15, Color.white, TextAnchor.MiddleLeft);
            return tog;
        }

        private static Transform CreateScrollList(string name, Transform parent, Sprite bgSprite, Vector2 pos, Vector2 size, float spacing)
        {
            var root = CreateSliced(name, parent, bgSprite, pos, size, Color.white);
            var sr = root.AddComponent<ScrollRect>();
            sr.horizontal = false; sr.vertical = true; sr.movementType = ScrollRect.MovementType.Clamped;

            var vp = new GameObject("Viewport");
            vp.transform.SetParent(root.transform, false);
            var vpRt = vp.AddComponent<RectTransform>();
            vpRt.anchorMin = Vector2.zero; vpRt.anchorMax = Vector2.one;
            vpRt.offsetMin = new Vector2(8f, 8f); vpRt.offsetMax = new Vector2(-8f, -8f);
            vp.AddComponent<Image>().color = new Color(1f, 1f, 1f, 0.01f);
            vp.AddComponent<RectMask2D>();
            sr.viewport = vpRt;

            var content = new GameObject("Content");
            content.transform.SetParent(vp.transform, false);
            var cRt = content.AddComponent<RectTransform>();
            cRt.anchorMin = new Vector2(0f, 1f); cRt.anchorMax = new Vector2(1f, 1f); cRt.pivot = new Vector2(0.5f, 1f);
            cRt.anchoredPosition = Vector2.zero; cRt.sizeDelta = Vector2.zero;
            var vlg = content.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = spacing; vlg.padding = new RectOffset(4, 4, 6, 6);
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = false; vlg.childControlHeight = false;
            vlg.childForceExpandWidth = false; vlg.childForceExpandHeight = false;
            content.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            sr.content = cRt;
            return content.transform;
        }
    }
}
#endif
