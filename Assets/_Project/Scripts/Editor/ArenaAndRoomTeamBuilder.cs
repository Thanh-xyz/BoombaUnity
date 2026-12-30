#if UNITY_EDITOR
using System;
using System.IO;
using BoomBa.Data;
using BoomBa.UI;
using Spine.Unity;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.Editor
{
    public static class ArenaAndRoomTeamBuilder
    {
        private const string LobbyScenePath = "Assets/_Project/Scenes/LobbyScene.unity";
        private const string UiRoot = "Assets/BoomBaAssets/UI_Original";
        private const string RosterCatalogPath = "Assets/BoomBaAssets/FullEquipRosterCatalog.asset";

        [MenuItem("BoomBa/Vertical Slices/Build VS01 Arena & RoomTeam PvP")]
        public static void BuildVS01()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogError("[VS01] Stop Play Mode before running ArenaAndRoomTeamBuilder!");
                return;
            }

            EnsureNineSlice($"{UiRoot}/common/background/bgr_round_7.png", new Vector4(24, 24, 24, 24));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_round_8.png", new Vector4(18, 18, 18, 18));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_content_15.png", new Vector4(18, 18, 18, 18));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_content_21.png", new Vector4(18, 18, 18, 18));
            EnsureNineSlice($"{UiRoot}/common/button/btn_type3_1.png", new Vector4(20, 20, 20, 20));
            EnsureNineSlice($"{UiRoot}/loginscene/btn_1.png", new Vector4(18, 14, 18, 14));
            EnsureNineSlice($"{UiRoot}/roomscene/bgr_chat.png", new Vector4(18, 14, 18, 14));
            EnsureNineSlice($"{UiRoot}/warclan/bgr_item_0.png", new Vector4(14, 10, 14, 10));
            EnsureNineSlice($"{UiRoot}/warclan/bgr_item_1.png", new Vector4(14, 10, 14, 10));
            AssetDatabase.Refresh();

            var scene = EditorSceneManager.OpenScene(LobbyScenePath, OpenSceneMode.Single);
            var lobby = UnityEngine.Object.FindFirstObjectByType<LobbySceneController>();
            var canvas = UnityEngine.Object.FindFirstObjectByType<Canvas>();
            if (lobby == null || canvas == null)
            {
                Debug.LogError("[VS01] Missing LobbySceneController or Canvas in LobbyScene!");
                return;
            }

            // Cleanup previous VS01 objects (idempotent)
            string[] oldNames = { "VS01_RoomTeamPanel", "VS01_ArenaPanel", "VS01_GiftRankAndRankUp", "VS01_PanelSearchArena" };
            foreach (var n in oldNames)
            {
                var existing = canvas.transform.Find(n);
                if (existing != null) UnityEngine.Object.DestroyImmediate(existing.gameObject);
            }

            var catalog = AssetDatabase.LoadAssetAtPath<FullEquipRosterCatalog>(RosterCatalogPath);
            var spineUiMat = GetOrCreateSpineUiMaterial();

            // Load shared sprites
            Sprite sceneBg = LoadFirstSprite($"{UiRoot}/scene/background.png");
            Sprite bgrRound7 = LoadFirstSprite($"{UiRoot}/common/background/bgr_round_7.png");
            Sprite bgrRound8 = LoadFirstSprite($"{UiRoot}/common/background/bgr_round_8.png");
            Sprite bgrContent15 = LoadFirstSprite($"{UiRoot}/common/background/bgr_content_15.png");
            Sprite bgrContent21 = LoadFirstSprite($"{UiRoot}/common/background/bgr_content_21.png");
            Sprite bgrAva = LoadFirstSprite($"{UiRoot}/common/bgr_ava.png");
            Sprite bgrLvl3 = LoadFirstSprite($"{UiRoot}/common/other/bgr_lvl_3.png");
            Sprite btnBack = LoadFirstSprite($"{UiRoot}/common/button/btn_back.png");
            Sprite btnClose1 = LoadFirstSprite($"{UiRoot}/common/button/btn_close_1.png");
            Sprite btnType31 = LoadFirstSprite($"{UiRoot}/common/button/btn_type3_1.png");
            Sprite btn1 = LoadFirstSprite($"{UiRoot}/loginscene/btn_1.png");
            Sprite trophyIcon = LoadFirstSprite($"{UiRoot}/common/icon/trophy.png");
            Sprite medalIcon = LoadFirstSprite($"{UiRoot}/common/icon/icon_medal.png");
            Sprite gemIcon = LoadFirstSprite($"{UiRoot}/common/icon/gem.png");

            Sprite roomBgrXepHang = LoadFirstSprite($"{UiRoot}/roomscene/bgr_xephang.png");
            Sprite roomTitle = LoadFirstSprite($"{UiRoot}/roomscene/title.png");
            Sprite roomBgrTitle = LoadFirstSprite($"{UiRoot}/roomscene/bgr_title.png");
            Sprite roomBossCrown = LoadFirstSprite($"{UiRoot}/roomscene/boos_room.png");
            Sprite roomInvite = LoadFirstSprite($"{UiRoot}/roomscene/invite.png");
            Sprite roomReady = LoadFirstSprite($"{UiRoot}/roomscene/ready.png");
            Sprite roomBgrChat = LoadFirstSprite($"{UiRoot}/roomscene/bgr_chat.png");
            Sprite roomItemsBtn = LoadFirstSprite($"{UiRoot}/roomscene/Items_btn.png");

            Sprite arenaBoard = LoadFirstSprite($"{UiRoot}/arenascene/Board.png");
            Sprite arenaTimerBg = LoadFirstSprite($"{UiRoot}/arenascene/bgr_demthoigian.png");
            Sprite arenaSs = LoadFirstSprite($"{UiRoot}/arenascene/ss.png");
            Sprite bgrSearching = LoadFirstSprite($"{UiRoot}/homescene/Bgr_searching.png");
            Sprite boomSearching = LoadFirstSprite($"{UiRoot}/homescene/boom_seaching.png");
            Sprite bgrLabel = LoadFirstSprite($"{UiRoot}/equipscene/bgr_label.png");
            Sprite infoSymbol = LoadFirstSprite($"{UiRoot}/equipscene/info_symbol.png");
            Sprite winIcon = LoadFirstSprite($"{UiRoot}/setting/thang.png");
            Sprite loseIcon = LoadFirstSprite($"{UiRoot}/setting/thua.png");
            Sprite warItem0 = LoadFirstSprite($"{UiRoot}/warclan/bgr_item_0.png");
            Sprite warItem1 = LoadFirstSprite($"{UiRoot}/warclan/bgr_item_1.png");
            Sprite chatIcon = LoadFirstSprite($"{UiRoot}/lobby_icons/chat.png");

            var rankLarge = new Sprite[34];
            var rankSmall = new Sprite[34];
            for (int i = 0; i < 34; i++)
            {
                rankLarge[i] = LoadFirstSprite($"{UiRoot}/rank/rank_{i + 1}.png");
                rankSmall[i] = LoadFirstSprite($"{UiRoot}/rank/rank_{i + 1}_small.png");
            }
            var rankBanners = new Sprite[7];
            for (int i = 0; i < 7; i++)
                rankBanners[i] = LoadFirstSprite($"{UiRoot}/common/titlerankname/Rank_{i + 1}.png");

            var arenaLabels = new Sprite[5];
            for (int i = 0; i < 5; i++)
                arenaLabels[i] = LoadFirstSprite($"{UiRoot}/arenascene/label_{i + 1}.png");

            Color goldColor = new Color(1f, 0.85f, 0.22f, 1f);
            Color cyanColor = new Color(0.42f, 0.96f, 1f, 1f);

            // =========================================================================
            // 1. PanelSearchArena (shared overlay)
            // =========================================================================
            var searchHost = CreateFullScreenGo("VS01_PanelSearchArena", canvas.transform);
            var searchCtrl = searchHost.AddComponent<SearchArenaOverlay>();

            var searchOverlay = CreateFullScreenGo("OverlayRoot", searchHost.transform);
            var searchDim = searchOverlay.AddComponent<Image>();
            searchDim.color = new Color(0f, 0f, 0f, 0.68f);

            var searchBox = CreateImg("Bgr_searching", searchOverlay.transform, bgrSearching, Vector2.zero, new Vector2(441f, 179f), Color.white, false);
            var bombImg = CreateImg("BoomSearching", searchBox.transform, boomSearching, new Vector2(-135.8f, 0.9f), new Vector2(87f, 84f), Color.white, true);
            var searchStatusTxt = CreateTxt("StatusText", searchBox.transform, "Đang tìm đối thủ...", new Vector2(41f, 23f), new Vector2(260f, 36f), 20, Color.white, TextAnchor.MiddleCenter);
            var searchTimerTxt = CreateTxt("TimerText", searchBox.transform, "00:00", new Vector2(42.7f, -19.7f), new Vector2(220f, 34f), 22, goldColor, TextAnchor.MiddleCenter);
            var searchCancelBtn = CreateBtn("BtnCancel", searchBox.transform, btnClose1, "", new Vector2(218.8f, 75.8f), new Vector2(64f, 66f), 16, Color.white, false);

            searchCtrl.rootOverlay = searchOverlay;
            searchCtrl.searchingBombIcon = bombImg;
            searchCtrl.statusText = searchStatusTxt;
            searchCtrl.timerText = searchTimerTxt;
            searchCtrl.cancelButton = searchCancelBtn;
            searchOverlay.SetActive(false);

            // =========================================================================
            // 2. RoomTeamPanel (RoomTeamScene.unity YAML)
            // =========================================================================
            var roomRoot = CreateFullScreenGo("VS01_RoomTeamPanel", canvas.transform);
            var roomCtrl = roomRoot.AddComponent<RoomTeamPanelController>();
            roomCtrl.rosterCatalog = catalog;
            roomCtrl.spineUiMaterial = spineUiMat;
            roomCtrl.searchOverlay = searchCtrl;
            roomCtrl.rankLargeSprites = rankLarge;
            roomCtrl.rankSmallSprites = rankSmall;
            roomCtrl.rankTierBanners = rankBanners;

            CreateFullScreenImg("Background", roomRoot.transform, sceneBg, Color.white);

            // Top title bar
            var roomTitleBar = CreateTopBar("TitleBar", roomRoot.transform, roomTitle, 58f);
            roomCtrl.backButton = CreateBtn("ButtonBack", roomTitleBar.transform, btnBack, "", new Vector2(-550f, 0f), new Vector2(140f, 50f), 16, Color.white, false);
            roomCtrl.roomTitleText = CreateTxt("RoomNumber", roomTitleBar.transform, "PHÒNG ĐẤU XẾP HẠNG", Vector2.zero, new Vector2(460f, 44f), 26, goldColor, TextAnchor.MiddleCenter);

            // PanelLeft_1 (hero slots backdrop)
            var panelLeft = CreateImg("PanelLeft_1", roomRoot.transform, roomBgrXepHang, new Vector2(-190f, 12f), new Vector2(680f, 430f), new Color(1f, 1f, 1f, 0.94f), false);

            // Slot1 (1) at (-348, -36) relative to canvas center
            var slot1 = CreateEmpty("Slot1_Player", roomRoot.transform, new Vector2(-348f, -36f), new Vector2(227f, 117f));
            CreateImg("Pedestal", slot1.transform, bgrAva, new Vector2(0f, -20f), new Vector2(227f, 117f), Color.white, true);
            roomCtrl.playerHeroSpine = CreateHeroSpine("PlayerHeroSpine", slot1.transform, new Vector2(0f, -10f), spineUiMat);
            var pNameBg = CreateImg("NameBg", slot1.transform, roomBgrTitle, new Vector2(0f, 138f), new Vector2(210f, 38f), Color.white, false);
            roomCtrl.playerNameText = CreateTxt("PlayerName", pNameBg.transform, "BoomerVN", Vector2.zero, new Vector2(190f, 32f), 18, Color.white, TextAnchor.MiddleCenter);
            roomCtrl.playerRankSmallIcon = CreateImg("RankSmall", slot1.transform, rankSmall[0], new Vector2(-88f, 92f), new Vector2(44f, 44f), Color.white, true);
            var pLvlBg = CreateImg("LvlBg", slot1.transform, bgrLvl3, new Vector2(72f, 92f), new Vector2(76f, 32f), Color.white, true);
            roomCtrl.playerLevelText = CreateTxt("PlayerLvl", pLvlBg.transform, "Lv.1", Vector2.zero, new Vector2(70f, 28f), 16, goldColor, TextAnchor.MiddleCenter);
            CreateImg("BossCrown", slot1.transform, roomBossCrown, new Vector2(0f, 174f), new Vector2(46f, 38f), Color.white, true);
            var ready1 = CreateImg("ReadyBadge", slot1.transform, roomReady, new Vector2(0f, -72f), new Vector2(130f, 38f), Color.white, true);
            CreateTxt("ReadyTxt", ready1.transform, "Sẵn sàng", Vector2.zero, new Vector2(120f, 30f), 16, Color.white, TextAnchor.MiddleCenter);

            // Slot1 (2) at (-40, -36) — Teammate toggle (1v1 <-> 2v2)
            var slot2Go = CreateEmpty("Slot1_Teammate", roomRoot.transform, new Vector2(-40f, -36f), new Vector2(227f, 220f));
            var slot2Hit = slot2Go.AddComponent<Image>();
            slot2Hit.color = new Color(1f, 1f, 1f, 0.01f);
            roomCtrl.teammateSlotButton = slot2Go.AddComponent<Button>();
            CreateImg("Pedestal2", slot2Go.transform, bgrAva, new Vector2(0f, -20f), new Vector2(227f, 117f), Color.white, true);

            var inviteGrp = CreateEmpty("InviteGroup", slot2Go.transform, Vector2.zero, new Vector2(220f, 180f));
            CreateImg("InviteIcon", inviteGrp.transform, roomInvite, new Vector2(0f, 32f), new Vector2(67f, 67f), Color.white, true);
            CreateTxt("InviteLabel", inviteGrp.transform, "Thêm Đồng Đội\n(2v2 Team)", new Vector2(0f, -38f), new Vector2(210f, 52f), 16, cyanColor, TextAnchor.MiddleCenter);
            roomCtrl.inviteGroup = inviteGrp;

            var mateGrp = CreateEmpty("TeammateActiveGroup", slot2Go.transform, Vector2.zero, new Vector2(220f, 220f));
            roomCtrl.teammateHeroSpine = CreateHeroSpine("TeammateHeroSpine", mateGrp.transform, new Vector2(0f, -10f), spineUiMat);
            var mNameBg = CreateImg("MateNameBg", mateGrp.transform, roomBgrTitle, new Vector2(0f, 138f), new Vector2(210f, 38f), Color.white, false);
            roomCtrl.teammateNameText = CreateTxt("MateName", mNameBg.transform, "Đồng Đội AI", Vector2.zero, new Vector2(190f, 32f), 18, Color.white, TextAnchor.MiddleCenter);
            var mLvlBg = CreateImg("MateLvlBg", mateGrp.transform, bgrLvl3, new Vector2(72f, 92f), new Vector2(76f, 32f), Color.white, true);
            roomCtrl.teammateLevelText = CreateTxt("MateLvl", mLvlBg.transform, "Lv.1", Vector2.zero, new Vector2(70f, 28f), 16, goldColor, TextAnchor.MiddleCenter);
            var ready2 = CreateImg("MateReady", mateGrp.transform, roomReady, new Vector2(0f, -72f), new Vector2(130f, 38f), Color.white, true);
            CreateTxt("MateReadyTxt", ready2.transform, "Sẵn sàng", Vector2.zero, new Vector2(120f, 30f), 16, Color.white, TextAnchor.MiddleCenter);
            roomCtrl.teammateActiveGroup = mateGrp;

            // NotifyTrain (only shown when IsPracticeMode == true)
            var notifyTrain = CreateSliced("NotifyTrain", roomRoot.transform, roomBgrChat, new Vector2(-190f, -172f), new Vector2(540f, 38f), new Color(0.15f, 0.25f, 0.45f, 0.92f));
            CreateTxt("NotifyTrainText", notifyTrain.transform, "* Chế độ Luyện tập không cộng/trừ Cúp xếp hạng", Vector2.zero, new Vector2(520f, 32f), 16, goldColor, TextAnchor.MiddleCenter);
            roomCtrl.notifyTrainRoot = notifyTrain;

            // PanelSetting_1 (bottom-left bar: chat + Items_btn -> PopupChooseEquip)
            var panelSetting = CreateSliced("PanelSetting_1", roomRoot.transform, roomBgrChat, new Vector2(-215f, -280f), new Vector2(490f, 86.6f), Color.white);
            roomCtrl.chatButton = CreateBtn("ChatBtn", panelSetting.transform, chatIcon, "", new Vector2(-190f, 0f), new Vector2(68f, 64f), 14, Color.white, false);
            roomCtrl.chatToastText = CreateTxt("ChatToast", panelSetting.transform, "Bấm icon bên trái để chat nhanh...", new Vector2(-10f, 0f), new Vector2(260f, 54f), 15, new Color(0.9f, 0.96f, 1f, 1f), TextAnchor.MiddleLeft);
            roomCtrl.equipItemsButton = CreateBtn("Equip_btn", panelSetting.transform, roomItemsBtn, "", new Vector2(182f, 0f), new Vector2(101f, 80f), 14, Color.white, false);

            // PanelRightTeam (right side, 360x480, btn_type3_1)
            var panelRight = CreateSliced("PanelRightTeam", roomRoot.transform, btnType31, new Vector2(430f, 35f), new Vector2(360f, 470f), Color.white);
            roomCtrl.rankTitleBanner = CreateImg("RankBanner", panelRight.transform, rankBanners[0], new Vector2(0f, 204f), new Vector2(240f, 46f), Color.white, true);
            roomCtrl.rankNameText = CreateTxt("RankNameText", panelRight.transform, "Chưa xếp hạng", new Vector2(0f, 166f), new Vector2(300f, 30f), 20, goldColor, TextAnchor.MiddleCenter);

            var iconRankBtnGo = CreateEmpty("IconRankBtn", panelRight.transform, new Vector2(0f, 92f), new Vector2(130f, 130f));
            roomCtrl.iconRankImage = iconRankBtnGo.AddComponent<Image>();
            roomCtrl.iconRankImage.sprite = rankLarge[0];
            roomCtrl.iconRankImage.preserveAspect = true;
            roomCtrl.iconRankButton = iconRankBtnGo.AddComponent<Button>();
            roomCtrl.iconRankButton.targetGraphic = roomCtrl.iconRankImage;

            // InfoOther stats
            var trophyBar = CreateImg("TrophyBar", panelRight.transform, bgrLabel, new Vector2(0f, 8f), new Vector2(220f, 36f), Color.white, false);
            CreateImg("TrophyIcon", trophyBar.transform, trophyIcon, new Vector2(-84f, 0f), new Vector2(32f, 32f), Color.white, true);
            roomCtrl.trophyText = CreateTxt("TrophyVal", trophyBar.transform, "0", new Vector2(14f, 0f), new Vector2(150f, 30f), 20, goldColor, TextAnchor.MiddleCenter);

            CreateTxt("LblWR", panelRight.transform, "Tỉ lệ thắng:", new Vector2(-78f, -32f), new Vector2(130f, 26f), 15, Color.white, TextAnchor.MiddleLeft);
            roomCtrl.winRateText = CreateTxt("ValWR", panelRight.transform, "0%", new Vector2(78f, -32f), new Vector2(120f, 26f), 16, cyanColor, TextAnchor.MiddleRight);

            CreateTxt("LblStreak", panelRight.transform, "Chuỗi thắng:", new Vector2(-78f, -58f), new Vector2(130f, 26f), 15, Color.white, TextAnchor.MiddleLeft);
            roomCtrl.winStreakText = CreateTxt("ValStreak", panelRight.transform, "0", new Vector2(78f, -58f), new Vector2(120f, 26f), 16, goldColor, TextAnchor.MiddleRight);

            CreateImg("WinIco", panelRight.transform, winIcon, new Vector2(-95f, -90f), new Vector2(30f, 30f), Color.white, true);
            roomCtrl.winsText = CreateTxt("WinsVal", panelRight.transform, "0", new Vector2(-42f, -90f), new Vector2(64f, 28f), 17, new Color(0.45f, 1f, 0.55f, 1f), TextAnchor.MiddleLeft);
            CreateImg("LoseIco", panelRight.transform, loseIcon, new Vector2(35f, -90f), new Vector2(30f, 30f), Color.white, true);
            roomCtrl.lossesText = CreateTxt("LossesVal", panelRight.transform, "0", new Vector2(88f, -90f), new Vector2(64f, 28f), 17, new Color(1f, 0.5f, 0.48f, 1f), TextAnchor.MiddleLeft);

            // Mode buttons (1v1 / 2v2 / Zombie)
            roomCtrl.mode1v1Button = CreateBtn("BtnMode1v1", panelRight.transform, bgrLabel, "1v1", new Vector2(-104f, -132f), new Vector2(96f, 34f), 16, Color.white, false);
            roomCtrl.mode2v2Button = CreateBtn("BtnMode2v2", panelRight.transform, bgrLabel, "2v2", new Vector2(0f, -132f), new Vector2(96f, 34f), 16, Color.white, false);
            roomCtrl.modeZombieButton = CreateBtn("BtnModeZombie", panelRight.transform, bgrLabel, "Zombie", new Vector2(104f, -132f), new Vector2(96f, 34f), 16, Color.white, false);

            // Map selector (< Map >)
            roomCtrl.mapPrevButton = CreateBtn("BtnMapPrev", panelRight.transform, bgrLabel, "<", new Vector2(-132f, -172f), new Vector2(38f, 34f), 18, goldColor, false);
            roomCtrl.mapNameText = CreateTxt("MapName", panelRight.transform, "Map 1 — Rừng Cỏ", new Vector2(0f, -172f), new Vector2(215f, 34f), 14, Color.white, TextAnchor.MiddleCenter);
            roomCtrl.mapNextButton = CreateBtn("BtnMapNext", panelRight.transform, bgrLabel, ">", new Vector2(132f, -172f), new Vector2(38f, 34f), 18, goldColor, false);

            // Arena & GiftRank quick buttons
            roomCtrl.openArenaButton = CreateBtn("BtnOpenArena", panelRight.transform, btn1, "Giải Đấu Trường", new Vector2(-82f, -214f), new Vector2(156f, 38f), 15, Color.white, true);
            roomCtrl.openGiftRankButton = CreateBtn("BtnOpenGiftRank", panelRight.transform, btn1, "Quà Mùa", new Vector2(86f, -214f), new Vector2(146f, 38f), 15, Color.white, true);

            // ButtonStart below PanelRightTeam
            roomCtrl.startButton = CreateBtn("ButtonStart", roomRoot.transform, btn1, "BẮT ĐẦU", new Vector2(430f, -280f), new Vector2(240f, 66f), 24, Color.white, true);
            roomRoot.SetActive(false);

            // =========================================================================
            // 3. ArenaPanel (ArenaScene.unity YAML)
            // =========================================================================
            var arenaRoot = CreateFullScreenGo("VS01_ArenaPanel", canvas.transform);
            var arenaCtrl = arenaRoot.AddComponent<ArenaPanelController>();
            arenaCtrl.rosterCatalog = catalog;
            arenaCtrl.spineUiMaterial = spineUiMat;
            arenaCtrl.searchOverlay = searchCtrl;
            arenaCtrl.rowBg0 = warItem0;
            arenaCtrl.rowBg1 = warItem1;
            arenaCtrl.roundLabelSprites = arenaLabels;
            arenaCtrl.rankSmallSprites = rankSmall;

            CreateFullScreenImg("ArenaBg", arenaRoot.transform, sceneBg, Color.white);
            var arenaTitleBar = CreateTopBar("ArenaTitleBar", arenaRoot.transform, roomTitle, 58f);
            arenaCtrl.backButton = CreateBtn("ButtonBack", arenaTitleBar.transform, btnBack, "", new Vector2(-550f, 0f), new Vector2(140f, 50f), 16, Color.white, false);
            CreateTxt("ArenaTitleTxt", arenaTitleBar.transform, "ĐẤU TRƯỜNG", Vector2.zero, new Vector2(400f, 44f), 26, goldColor, TextAnchor.MiddleCenter);

            // SlotMe at (-348, -36)
            var slotMe = CreateEmpty("SlotMe", arenaRoot.transform, new Vector2(-348f, -36f), new Vector2(227f, 117f));
            CreateImg("MePedestal", slotMe.transform, bgrAva, new Vector2(0f, -20f), new Vector2(227f, 117f), Color.white, true);
            arenaCtrl.meHeroSpine = CreateHeroSpine("MeHeroSpine", slotMe.transform, new Vector2(0f, -10f), spineUiMat);
            var meNameBg = CreateImg("MeNameBg", slotMe.transform, roomBgrTitle, new Vector2(0f, 138f), new Vector2(210f, 38f), Color.white, false);
            arenaCtrl.meNameText = CreateTxt("MeName", meNameBg.transform, "BoomerVN", Vector2.zero, new Vector2(190f, 32f), 18, Color.white, TextAnchor.MiddleCenter);
            arenaCtrl.meRankSmallIcon = CreateImg("MeRankSmall", slotMe.transform, rankSmall[0], new Vector2(-88f, 92f), new Vector2(44f, 44f), Color.white, true);
            var meLvlBg = CreateImg("MeLvlBg", slotMe.transform, bgrLvl3, new Vector2(72f, 92f), new Vector2(76f, 32f), Color.white, true);
            arenaCtrl.meLevelText = CreateTxt("MeLvl", meLvlBg.transform, "Lv.1", Vector2.zero, new Vector2(70f, 28f), 16, goldColor, TextAnchor.MiddleCenter);

            // Stage control buttons on bottom-left
            arenaCtrl.tabGroupButton = CreateBtn("BtnStageGroup", arenaRoot.transform, bgrLabel, "Vòng Bảng", new Vector2(-470f, -280f), new Vector2(130f, 42f), 15, Color.white, false);
            arenaCtrl.tabKnockoutButton = CreateBtn("BtnStageKnockout", arenaRoot.transform, bgrLabel, "Loại Trực Tiếp", new Vector2(-325f, -280f), new Vector2(146f, 42f), 15, Color.white, false);
            arenaCtrl.resetTournamentButton = CreateBtn("BtnResetArena", arenaRoot.transform, bgrLabel, "Giải Mới", new Vector2(-185f, -280f), new Vector2(118f, 42f), 15, goldColor, false);

            // PanelPoint (Group stage standings — 500x440)
            var panelPoint = CreateSliced("PanelPoint", arenaRoot.transform, bgrRound7, new Vector2(220f, 20f), new Vector2(520f, 450f), Color.white);
            arenaCtrl.panelPointRoot = panelPoint;

            var ptHeader = CreateSliced("Header", panelPoint.transform, warItem1, new Vector2(0f, 192f), new Vector2(480f, 42f), Color.white);
            CreateTxt("HeaderTxt", ptHeader.transform, "THÀNH TÍCH VÒNG BẢNG (16 ĐẤU THỦ)", new Vector2(-14f, 0f), new Vector2(400f, 34f), 18, goldColor, TextAnchor.MiddleCenter);
            arenaCtrl.infoRuleButton = CreateBtn("InfoRuleBtn", ptHeader.transform, infoSymbol, "", new Vector2(214f, 0f), new Vector2(36f, 36f), 14, Color.white, false);

            var scrollStandings = CreateScrollList("ScrollRank", panelPoint.transform, bgrContent21, new Vector2(0f, 0f), new Vector2(486f, 320f), 4f);
            arenaCtrl.standingsContent = scrollStandings;

            var yourRankBar = CreateSliced("YourRank", panelPoint.transform, warItem1, new Vector2(0f, -188f), new Vector2(486f, 42f), new Color(1f, 0.92f, 0.55f, 1f));
            arenaCtrl.yourRankIndexText = CreateTxt("MyIdx", yourRankBar.transform, "#16", new Vector2(-190f, 0f), new Vector2(70f, 32f), 18, goldColor, TextAnchor.MiddleCenter);
            arenaCtrl.yourRankNameText = CreateTxt("MyName", yourRankBar.transform, "BoomerVN", new Vector2(-15f, 0f), new Vector2(240f, 32f), 18, Color.white, TextAnchor.MiddleLeft);
            arenaCtrl.yourRankPointsText = CreateTxt("MyPts", yourRankBar.transform, "0 đ", new Vector2(175f, 0f), new Vector2(110f, 32f), 18, new Color(0.45f, 1f, 0.55f, 1f), TextAnchor.MiddleRight);

            var groupTimerBg = CreateImg("PanelTime", panelPoint.transform, arenaTimerBg, new Vector2(-568f, -196f), new Vector2(220f, 88f), Color.white, true);
            CreateTxt("LblTime", groupTimerBg.transform, "CÒN LẠI", new Vector2(0f, 18f), new Vector2(180f, 22f), 13, cyanColor, TextAnchor.MiddleCenter);
            arenaCtrl.groupTimerText = CreateTxt("ValTime", groupTimerBg.transform, "23:59:59", new Vector2(0f, -10f), new Vector2(190f, 32f), 20, goldColor, TextAnchor.MiddleCenter);

            var ruleTip = CreateSliced("RuleTooltip", panelPoint.transform, bgrRound8, new Vector2(0f, 118f), new Vector2(450f, 84f), new Color(0.08f, 0.14f, 0.25f, 0.96f));
            CreateTxt("RuleTipTxt", ruleTip.transform, "16 đấu thủ vòng bảng tính điểm (+30 thắng / +10 thua),\nTop 8 vào vòng loại trực tiếp!", Vector2.zero, new Vector2(420f, 70f), 15, Color.white, TextAnchor.MiddleCenter);
            arenaCtrl.ruleTooltipGo = ruleTip;

            // PanelKnockout (8 / 4 / 2)
            var panelKO = CreateEmpty("PanelKnockout", arenaRoot.transform, Vector2.zero, new Vector2(1280f, 720f));
            arenaCtrl.panelKnockoutRoot = panelKO;

            var boardGo = CreateImg("Board", panelKO.transform, arenaBoard, new Vector2(0f, 175f), new Vector2(343f, 103f), Color.white, true);
            arenaCtrl.roundLabelImage = CreateImg("LabelRound", boardGo.transform, arenaLabels[0], new Vector2(0f, 6f), new Vector2(276f, 76f), Color.white, true);
            arenaCtrl.roundStatusText = CreateTxt("RoundStatus", panelKO.transform, "VÒNG TỨ KẾT (TOP 8)", new Vector2(0f, 96f), new Vector2(440f, 36f), 20, goldColor, TextAnchor.MiddleCenter);

            var koTimerBg = CreateImg("PanelTimeKnockout", panelKO.transform, arenaTimerBg, new Vector2(0f, -150f), new Vector2(220f, 88f), Color.white, true);
            CreateTxt("KoLblTime", koTimerBg.transform, "THỜI GIAN VÒNG", new Vector2(0f, 18f), new Vector2(190f, 22f), 13, cyanColor, TextAnchor.MiddleCenter);
            arenaCtrl.knockoutTimerText = CreateTxt("KoValTime", koTimerBg.transform, "23:59:59", new Vector2(0f, -10f), new Vector2(190f, 32f), 20, goldColor, TextAnchor.MiddleCenter);

            // SlotEnemy at (350, -23)
            var slotEnemy = CreateEmpty("SlotEnemy", panelKO.transform, new Vector2(350f, -23f), new Vector2(227f, 117f));
            CreateImg("EnemyPedestal", slotEnemy.transform, bgrAva, new Vector2(0f, -20f), new Vector2(227f, 117f), Color.white, true);
            arenaCtrl.enemyHeroSpine = CreateHeroSpine("EnemyHeroSpine", slotEnemy.transform, new Vector2(0f, -10f), spineUiMat);
            var waitGo = CreateImg("EnemyWaiting", slotEnemy.transform, arenaSs, new Vector2(0f, 36f), new Vector2(110f, 110f), Color.white, true).gameObject;
            arenaCtrl.enemyWaitingIcon = waitGo;
            var eNameBg = CreateImg("EnemyNameBg", slotEnemy.transform, roomBgrTitle, new Vector2(0f, 138f), new Vector2(210f, 38f), Color.white, false);
            arenaCtrl.enemyNameText = CreateTxt("EnemyName", eNameBg.transform, "Đối Thủ AI", Vector2.zero, new Vector2(190f, 32f), 18, Color.white, TextAnchor.MiddleCenter);

            arenaCtrl.startArenaButton = CreateBtn("ArenaStartBtn", arenaRoot.transform, btn1, "TÌM TRẬN", new Vector2(220f, -280f), new Vector2(240f, 66f), 24, Color.white, true);
            arenaRoot.SetActive(false);

            // =========================================================================
            // 4. PopupGiftRank & PopupRankUp
            // =========================================================================
            var giftHost = CreateFullScreenGo("VS01_GiftRankAndRankUp", canvas.transform);
            var giftCtrl = giftHost.AddComponent<GiftRankAndRankUpController>();
            giftCtrl.itemBgSprite = bgrContent15;
            giftCtrl.medalIconSprite = medalIcon;
            giftCtrl.gemIconSprite = gemIcon;
            giftCtrl.claimBtnSprite = btn1;
            giftCtrl.rankLargeSprites = rankLarge;

            // PopupGiftRank (700x580)
            var giftOverlay = CreateFullScreenGo("PopupGiftRank", giftHost.transform);
            var giftDim = giftOverlay.AddComponent<Image>();
            giftDim.color = new Color(0f, 0f, 0f, 0.68f);

            var giftPanel = CreateSliced("Bgr", giftOverlay.transform, bgrRound7, Vector2.zero, new Vector2(700f, 580f), Color.white);
            CreateTxt("Title", giftPanel.transform, "QUÀ MỐC XẾP HẠNG (34 BẬC)", new Vector2(0f, 255f), new Vector2(520f, 40f), 24, goldColor, TextAnchor.MiddleCenter);
            giftCtrl.giftCloseButton = CreateBtn("BtnClose", giftPanel.transform, btnClose1, "", new Vector2(328f, 266f), new Vector2(64f, 66f), 16, Color.white, false);

            var giftList = CreateScrollList("ScrollGiftRank", giftPanel.transform, bgrRound8, new Vector2(0f, 10f), new Vector2(656f, 430f), 8f);
            giftCtrl.listContent = giftList;

            var noteBg = CreateSliced("NoteBg", giftPanel.transform, roomBgrChat, new Vector2(0f, -242f), new Vector2(640f, 42f), Color.white);
            giftCtrl.noteText = CreateTxt("NoteTxt", noteBg.transform, "Mỗi mốc xếp hạng chỉ nhận 1 lần duy nhất", Vector2.zero, new Vector2(610f, 34f), 16, cyanColor, TextAnchor.MiddleCenter);
            giftCtrl.popupGiftRank = giftOverlay;
            giftOverlay.SetActive(false);

            // PopupRankUp (520x400)
            var rankUpOverlay = CreateFullScreenGo("PopupRankUp", giftHost.transform);
            var ruDim = rankUpOverlay.AddComponent<Image>();
            ruDim.color = new Color(0f, 0f, 0f, 0.72f);

            var ruPanel = CreateSliced("Bgr", rankUpOverlay.transform, bgrRound7, Vector2.zero, new Vector2(520f, 400f), Color.white);
            CreateTxt("Title", ruPanel.transform, "CHÚC MỪNG THĂNG HẠNG!", new Vector2(0f, 152f), new Vector2(460f, 42f), 25, goldColor, TextAnchor.MiddleCenter);
            giftCtrl.rankUpIcon = CreateImg("RankUpIcon", ruPanel.transform, rankLarge[1], new Vector2(0f, 24f), new Vector2(160f, 160f), Color.white, true);
            giftCtrl.rankUpNameText = CreateTxt("RankUpName", ruPanel.transform, "Đồng 5 (100 Cúp)", new Vector2(0f, -86f), new Vector2(420f, 38f), 22, cyanColor, TextAnchor.MiddleCenter);
            giftCtrl.rankUpOkButton = CreateBtn("BtnOk", ruPanel.transform, btn1, "ĐỒNG Ý", new Vector2(0f, -148f), new Vector2(200f, 56f), 20, Color.white, true);
            giftCtrl.popupRankUp = rankUpOverlay;
            rankUpOverlay.SetActive(false);

            // =========================================================================
            // 5. Wire into LobbySceneController & RankTopPanelController
            // =========================================================================
            lobby.roomTeamPanel = roomCtrl;
            lobby.arenaPanel = arenaCtrl;
            lobby.giftRankController = giftCtrl;
            EditorUtility.SetDirty(lobby);

            if (lobby.rankTopPanel != null)
            {
                var rtTransform = lobby.rankTopPanel.transform;
                var oldGiftBtn = rtTransform.Find("VS01_BtnGiftRank");
                if (oldGiftBtn != null) UnityEngine.Object.DestroyImmediate(oldGiftBtn.gameObject);
                lobby.rankTopPanel.giftRankButton = CreateBtn("VS01_BtnGiftRank", rtTransform, btn1, "Quà Mùa", new Vector2(250f, -245f), new Vector2(150f, 44f), 17, Color.white, true);
                EditorUtility.SetDirty(lobby.rankTopPanel);
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[VS01] Built RoomTeamPanel, ArenaPanel, PanelSearchArena, PopupGiftRank, PopupRankUp in LobbyScene.unity!");
        }

        // ==================== Helpers ====================
        private static Sprite LoadFirstSprite(string assetPath)
        {
            var sp = AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
            if (sp != null) return sp;
            var all = AssetDatabase.LoadAllAssetsAtPath(assetPath);
            if (all != null)
            {
                foreach (var obj in all)
                    if (obj is Sprite s) return s;
            }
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

        private static Material GetOrCreateSpineUiMaterial()
        {
            const string matPath = "Assets/BoomBaAssets/Materials/SpineUI_Unlit.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (mat != null) return mat;
            var sh = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default") ?? Shader.Find("Sprites/Default");
            mat = new Material(sh);
            Directory.CreateDirectory(Path.GetDirectoryName(matPath));
            AssetDatabase.CreateAsset(mat, matPath);
            return mat;
        }

        private static SkeletonGraphic CreateHeroSpine(string name, Transform parent, Vector2 pos, Material uiMat)
        {
            var g = new GameObject(name);
            g.transform.SetParent(parent, false);
            var rt = g.AddComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(160f, 160f);
            rt.localScale = new Vector3(0.85f, 0.85f, 1f);
            var sg = g.AddComponent<SkeletonGraphic>();
            sg.material = uiMat;
            sg.raycastTarget = false;
            return sg;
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

        private static Image CreateFullScreenImg(string name, Transform parent, Sprite sp, Color color)
        {
            var g = CreateFullScreenGo(name, parent);
            var img = g.AddComponent<Image>();
            img.sprite = sp;
            img.color = color;
            return img;
        }

        private static GameObject CreateTopBar(string name, Transform parent, Sprite sp, float height)
        {
            var g = new GameObject(name);
            g.transform.SetParent(parent, false);
            var rt = g.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = new Vector2(0f, height);
            var img = g.AddComponent<Image>();
            img.sprite = sp;
            img.color = Color.white;
            return g;
        }

        private static GameObject CreateEmpty(string name, Transform parent, Vector2 pos, Vector2 size)
        {
            var g = new GameObject(name);
            g.transform.SetParent(parent, false);
            var rt = g.AddComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            return g;
        }

        private static Image CreateImg(string name, Transform parent, Sprite sp, Vector2 pos, Vector2 size, Color col, bool preserveAspect)
        {
            var g = CreateEmpty(name, parent, pos, size);
            var img = g.AddComponent<Image>();
            img.sprite = sp;
            img.color = col;
            img.preserveAspect = preserveAspect;
            img.raycastTarget = false;
            return img;
        }

        private static GameObject CreateSliced(string name, Transform parent, Sprite sp, Vector2 pos, Vector2 size, Color col)
        {
            var g = CreateEmpty(name, parent, pos, size);
            var img = g.AddComponent<Image>();
            img.sprite = sp;
            img.type = sp != null ? Image.Type.Sliced : Image.Type.Simple;
            img.color = col;
            return g;
        }

        private static Button CreateBtn(string name, Transform parent, Sprite sp, string label, Vector2 pos, Vector2 size, int fontSize, Color textCol, bool sliced)
        {
            var g = CreateEmpty(name, parent, pos, size);
            var img = g.AddComponent<Image>();
            img.sprite = sp;
            img.type = (sliced && sp != null) ? Image.Type.Sliced : Image.Type.Simple;
            img.color = Color.white;
            var btn = g.AddComponent<Button>();
            btn.targetGraphic = img;
            if (!string.IsNullOrEmpty(label))
                CreateTxt("Text", g.transform, label, Vector2.zero, size - new Vector2(12f, 6f), fontSize, textCol, TextAnchor.MiddleCenter);
            return btn;
        }

        private static Text CreateTxt(string name, Transform parent, string text, Vector2 pos, Vector2 size, int fontSize, Color col, TextAnchor align)
        {
            var g = CreateEmpty(name, parent, pos, size);
            var t = g.AddComponent<Text>();
            t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ?? Resources.GetBuiltinResource<Font>("Arial.ttf");
            t.text = text;
            t.fontSize = fontSize;
            t.fontStyle = FontStyle.Bold;
            t.color = col;
            t.alignment = align;
            t.raycastTarget = false;
            var ol = g.AddComponent<Outline>();
            ol.effectColor = new Color(0f, 0f, 0f, 0.85f);
            ol.effectDistance = new Vector2(1.2f, -1.2f);
            return t;
        }

        private static Transform CreateScrollList(string name, Transform parent, Sprite bgSprite, Vector2 pos, Vector2 size, float spacing)
        {
            var root = CreateSliced(name, parent, bgSprite, pos, size, Color.white);
            var sr = root.AddComponent<ScrollRect>();
            sr.horizontal = false;
            sr.vertical = true;
            sr.movementType = ScrollRect.MovementType.Clamped;

            var vp = new GameObject("Viewport");
            vp.transform.SetParent(root.transform, false);
            var vpRt = vp.AddComponent<RectTransform>();
            vpRt.anchorMin = Vector2.zero; vpRt.anchorMax = Vector2.one;
            vpRt.offsetMin = new Vector2(8f, 8f); vpRt.offsetMax = new Vector2(-8f, -8f);
            var vpImg = vp.AddComponent<Image>();
            vpImg.color = new Color(1f, 1f, 1f, 0.01f);
            vp.AddComponent<RectMask2D>();
            sr.viewport = vpRt;

            var content = new GameObject("Content");
            content.transform.SetParent(vp.transform, false);
            var cRt = content.AddComponent<RectTransform>();
            cRt.anchorMin = new Vector2(0f, 1f);
            cRt.anchorMax = new Vector2(1f, 1f);
            cRt.pivot = new Vector2(0.5f, 1f);
            cRt.anchoredPosition = Vector2.zero;
            cRt.sizeDelta = Vector2.zero;

            var vlg = content.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = spacing;
            vlg.padding = new RectOffset(4, 4, 6, 6);
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = false;
            vlg.childControlHeight = false;
            vlg.childForceExpandWidth = false;
            vlg.childForceExpandHeight = false;

            var csf = content.AddComponent<ContentSizeFitter>();
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            sr.content = cRt;

            return content.transform;
        }
    }
}
#endif
