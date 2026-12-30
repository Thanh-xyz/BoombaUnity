#if UNITY_EDITOR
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
    public static class SocialAndProfileBuilder
    {
        private const string LobbyScenePath = "Assets/_Project/Scenes/LobbyScene.unity";
        private const string UiRoot = "Assets/BoomBaAssets/UI_Original";
        private const string RosterCatalogPath = "Assets/BoomBaAssets/FullEquipRosterCatalog.asset";

        [MenuItem("BoomBa/Vertical Slices/Build VS03 Social & Profile")]
        public static void BuildVS03()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogError("[VS03] Stop Play Mode before running SocialAndProfileBuilder!");
                return;
            }

            EnsureNineSlice($"{UiRoot}/common/background/bgr_round_1.png", new Vector4(24, 24, 24, 24));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_round_7.png", new Vector4(24, 24, 24, 24));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_content_1.png", new Vector4(18, 18, 18, 18));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_content_2.png", new Vector4(14, 10, 14, 10));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_content_3.png", new Vector4(14, 10, 14, 10));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_content_10.png", new Vector4(18, 18, 18, 18));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_content_16.png", new Vector4(20, 20, 20, 20));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_content_21.png", new Vector4(16, 16, 16, 16));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_content_22.png", new Vector4(14, 10, 14, 10));
            EnsureNineSlice($"{UiRoot}/chat/chat_me.png", new Vector4(18, 14, 18, 14));
            EnsureNineSlice($"{UiRoot}/chat/chat_other.png", new Vector4(18, 14, 18, 14));
            AssetDatabase.Refresh();

            var scene = EditorSceneManager.OpenScene(LobbyScenePath, OpenSceneMode.Single);
            var lobby = UnityEngine.Object.FindFirstObjectByType<LobbySceneController>();
            var canvas = UnityEngine.Object.FindFirstObjectByType<Canvas>();
            if (lobby == null || canvas == null)
            {
                Debug.LogError("[VS03] Missing LobbySceneController or Canvas!");
                return;
            }

            string[] oldNames = { "VS03_PopupChat", "VS03_FriendsPopup", "VS03_PlayerProfile" };
            foreach (var n in oldNames)
            {
                var old = canvas.transform.Find(n);
                if (old != null) UnityEngine.Object.DestroyImmediate(old.gameObject);
            }

            var catalog = AssetDatabase.LoadAssetAtPath<FullEquipRosterCatalog>(RosterCatalogPath);
            var spineUiMat = GetOrCreateSpineUiMaterial();

            // Load sprites
            Sprite bgrRound1 = LoadFirstSprite($"{UiRoot}/common/background/bgr_round_1.png");
            Sprite bgrRound7 = LoadFirstSprite($"{UiRoot}/common/background/bgr_round_7.png");
            Sprite bgrContent1 = LoadFirstSprite($"{UiRoot}/common/background/bgr_content_1.png");
            Sprite bgrContent2 = LoadFirstSprite($"{UiRoot}/common/background/bgr_content_2.png");
            Sprite bgrContent3 = LoadFirstSprite($"{UiRoot}/common/background/bgr_content_3.png");
            Sprite bgrContent10 = LoadFirstSprite($"{UiRoot}/common/background/bgr_content_10.png");
            Sprite bgrContent16 = LoadFirstSprite($"{UiRoot}/common/background/bgr_content_16.png");
            Sprite bgrContent21 = LoadFirstSprite($"{UiRoot}/common/background/bgr_content_21.png");
            Sprite bgrContent22 = LoadFirstSprite($"{UiRoot}/common/background/bgr_content_22.png");
            Sprite btnClose1 = LoadFirstSprite($"{UiRoot}/common/button/btn_close_1.png");
            Sprite btnType11 = LoadFirstSprite($"{UiRoot}/common/button/btn_type1_1.png");
            Sprite btnType13 = LoadFirstSprite($"{UiRoot}/common/button/btn_type1_3.png");
            Sprite btnType15 = LoadFirstSprite($"{UiRoot}/common/button/btn_type1_5.png");
            Sprite btn1 = LoadFirstSprite($"{UiRoot}/loginscene/btn_1.png");
            Sprite loginPopup1 = LoadFirstSprite($"{UiRoot}/loginscene/popup1.png");
            Sprite tab3On = LoadFirstSprite($"{UiRoot}/common/tab/tab_3_on.png");
            Sprite tab3Off = LoadFirstSprite($"{UiRoot}/common/tab/tab_3_off.png");
            Sprite tab32On = LoadFirstSprite($"{UiRoot}/common/tab/tab_3_2_on.png");
            Sprite redDotSp = LoadFirstSprite($"{UiRoot}/common/notification.png");
            Sprite progBg = LoadFirstSprite($"{UiRoot}/common/progress/progress_bar4.png");
            Sprite progFill = LoadFirstSprite($"{UiRoot}/common/progress/progress_bar5.png");
            Sprite bgrLvl2 = LoadFirstSprite($"{UiRoot}/common/other/bgr_lvl_2.png");
            Sprite vipSp = LoadFirstSprite($"{UiRoot}/setting/vip.png");
            Sprite bgrInfo = LoadFirstSprite($"{UiRoot}/roomscene/bgr_info.png");
            Sprite trophyIcon = LoadFirstSprite($"{UiRoot}/common/icon/trophy.png");
            Sprite goldIcon = LoadFirstSprite($"{UiRoot}/common/icon/gold.png");
            Sprite gemIcon = LoadFirstSprite($"{UiRoot}/common/icon/gem.png");
            Sprite loaIcon = LoadFirstSprite($"{UiRoot}/common/icon/loa.png");
            Sprite chatMe = LoadFirstSprite($"{UiRoot}/chat/chat_me.png");
            Sprite chatOther = LoadFirstSprite($"{UiRoot}/chat/chat_other.png");
            Sprite avaBorder = LoadFirstSprite($"{UiRoot}/avataricon/avatar_border.png");

            Sprite bgrCauHon = LoadFirstSprite($"{UiRoot}/friends/bgr_cauhon.png");
            Sprite goldRingSp = LoadFirstSprite($"{UiRoot}/friends/gold_ring.png");
            Sprite diamondRingSp = LoadFirstSprite($"{UiRoot}/friends/diamond_ring.png");
            Sprite marrySp = LoadFirstSprite($"{UiRoot}/friends/marry.png");
            Sprite divorceSp = LoadFirstSprite($"{UiRoot}/friends/divorce.png");
            Sprite giveGiftSp = LoadFirstSprite($"{UiRoot}/friends/give_a_gift.png");
            Sprite optOn = LoadFirstSprite($"{UiRoot}/friends/option_on.png");
            Sprite optOff = LoadFirstSprite($"{UiRoot}/friends/option_off.png");
            Sprite addFriendLobbyIcon = LoadFirstSprite($"{UiRoot}/homescene/btn_add_friend.png");

            var userAvatars = new Sprite[33];
            for (int i = 0; i < 33; i++)
                userAvatars[i] = LoadFirstSprite($"{UiRoot}/useravatar/ico_avatar_{i}.png");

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

            Color goldCol = new Color(1f, 0.86f, 0.25f, 1f);
            Color cyanCol = new Color(0.45f, 0.96f, 1f, 1f);

            // =========================================================================
            // 1. VS03_PopupChat (1030x600)
            // =========================================================================
            var chatRoot = CreateFullScreenGo("VS03_PopupChat", canvas.transform);
            chatRoot.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.65f);
            var chatCtrl = chatRoot.AddComponent<ChatPopupController>();
            chatCtrl.bubbleMeSprite = chatMe;
            chatCtrl.bubbleOtherSprite = chatOther;
            chatCtrl.avatarBorderSprite = avaBorder;
            chatCtrl.tabOnSprite = tab3On;
            chatCtrl.tabOffSprite = tab3Off;
            chatCtrl.userAvatarSprites = userAvatars;

            var chatBox = CreateSliced("Bgr", chatRoot.transform, bgrRound7, Vector2.zero, new Vector2(1030f, 600f), Color.white);
            CreateTxt("Title", chatBox.transform, "TRÒ CHUYỆN", new Vector2(0f, 262f), new Vector2(360f, 40f), 25, goldCol, TextAnchor.MiddleCenter);
            chatCtrl.closeButton = CreateBtn("Close", chatBox.transform, btnClose1, "", new Vector2(486f, 272f), new Vector2(64f, 66f), 14, Color.white, false);

            string[] chNames = { "Thế giới", "Bang hội", "Phòng", "Hệ thống" };
            chatCtrl.channelTabButtons = new Button[4];
            for (int i = 0; i < 4; i++)
                chatCtrl.channelTabButtons[i] = CreateBtn($"TabCh_{i}", chatBox.transform, tab3On, chNames[i], new Vector2(-330f + i * 220f, 206f), new Vector2(205f, 46f), 18, Color.white, true);

            chatCtrl.messagesContent = CreateScrollList("ScrollChat", chatBox.transform, bgrContent21, new Vector2(0f, 12f), new Vector2(960f, 325f), 8f, out var chatSr);
            chatCtrl.scrollRect = chatSr;

            // Quick phrases
            string[] qpLabels = { "Chào mọi người!", "Lập team 2v2?", "GG! Quá hay!" };
            chatCtrl.quickPhraseButtons = new Button[3];
            for (int i = 0; i < 3; i++)
                chatCtrl.quickPhraseButtons[i] = CreateBtn($"Quick_{i}", chatBox.transform, bgrContent22, qpLabels[i], new Vector2(-300f + i * 300f, -180f), new Vector2(270f, 34f), 14, cyanCol, true);

            // Bottom input bar
            CreateImg("LoaIcon", chatBox.transform, loaIcon, new Vector2(-445f, -238f), new Vector2(46f, 46f), Color.white, true);
            chatCtrl.speakerCountText = CreateTxt("LoaQty", chatBox.transform, "x3", new Vector2(-395f, -238f), new Vector2(56f, 32f), 17, goldCol, TextAnchor.MiddleLeft);
            chatCtrl.messageInput = CreateInput("InputMsg", chatBox.transform, bgrContent22, "Nhập tin nhắn...", new Vector2(-20f, -238f), new Vector2(660f, 48f));
            chatCtrl.sendButton = CreateBtn("BtnSend", chatBox.transform, btn1, "GỬI", new Vector2(400f, -238f), new Vector2(146f, 50f), 19, Color.white, true);
            chatRoot.SetActive(false);

            // =========================================================================
            // 2. VS03_FriendsPopup (960x584) + PopupGiveAGift + PopupMarries (660x510)
            // =========================================================================
            var frRoot = CreateFullScreenGo("VS03_FriendsPopup", canvas.transform);
            frRoot.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.65f);
            var frCtrl = frRoot.AddComponent<FriendsAndMarryController>();
            frCtrl.itemBgSprite = bgrContent1;
            frCtrl.btnGreenSprite = btnType11;
            frCtrl.btnRedSprite = btnType13;
            frCtrl.btnBlueSprite = btnType15;
            frCtrl.giveGiftIcon = giveGiftSp;
            frCtrl.optionOnSprite = optOn;
            frCtrl.optionOffSprite = optOff;
            frCtrl.goldIcon = goldIcon;
            frCtrl.gemIcon = gemIcon;
            frCtrl.userAvatarSprites = userAvatars;
            frCtrl.rankSmallSprites = rankSmall;

            var frBox = CreateSliced("Bgr", frRoot.transform, bgrRound1, Vector2.zero, new Vector2(960f, 584f), Color.white);
            CreateTxt("Title", frBox.transform, "BẠN BÈ & KẾT HÔN", new Vector2(0f, 256f), new Vector2(400f, 40f), 25, goldCol, TextAnchor.MiddleCenter);
            frCtrl.closeButton = CreateBtn("Close", frBox.transform, btnClose1, "", new Vector2(452f, 264f), new Vector2(64f, 66f), 14, Color.white, false);

            string[] frTabs = { "Bạn bè", "Lời mời", "Thêm bạn" };
            frCtrl.tabButtons = new Button[3];
            for (int i = 0; i < 3; i++)
                frCtrl.tabButtons[i] = CreateBtn($"TabFr_{i}", frBox.transform, tab32On, frTabs[i], new Vector2(-280f + i * 200f, 200f), new Vector2(185f, 46f), 18, Color.white, true);
            frCtrl.requestRedDot = CreateImg("ReqDot", frCtrl.tabButtons[1].transform, redDotSp, new Vector2(76f, 16f), new Vector2(24f, 24f), Color.white, true).gameObject;
            frCtrl.friendCountText = CreateTxt("CountTxt", frBox.transform, "Bạn bè: 4/100", new Vector2(320f, 200f), new Vector2(220f, 34f), 17, goldCol, TextAnchor.MiddleRight);

            // Search bar (Tab 2 only)
            var sBar = CreateEmpty("SearchBar", frBox.transform, new Vector2(0f, 142f), new Vector2(860f, 48f));
            frCtrl.searchInput = CreateInput("SearchInput", sBar.transform, bgrContent3, "Nhập tên người chơi cần tìm...", new Vector2(-90f, 0f), new Vector2(620f, 44f));
            frCtrl.searchButton = CreateBtn("BtnSearch", sBar.transform, btnType11, "Tìm", new Vector2(315f, 0f), new Vector2(130f, 44f), 17, Color.white, true);
            frCtrl.searchBarRoot = sBar;

            frCtrl.listContent = CreateScrollList("ScrollFriends", frBox.transform, bgrContent21, new Vector2(0f, -45f), new Vector2(890f, 370f), 6f, out _);
            frCtrl.toastText = CreateTxt("Toast", frBox.transform, "", new Vector2(0f, -254f), new Vector2(840f, 32f), 16, cyanCol, TextAnchor.MiddleCenter);

            // --- PopupGiveAGift (620x520) ---
            var giftOverlay = CreateFullScreenGo("PopupGiveAGift", frRoot.transform);
            giftOverlay.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.72f);
            var giftBox = CreateSliced("Bgr", giftOverlay.transform, bgrRound7, Vector2.zero, new Vector2(620f, 520f), Color.white);
            frCtrl.giftTargetText = CreateTxt("GiftTarget", giftBox.transform, "Tặng quà", new Vector2(0f, 224f), new Vector2(520f, 36f), 20, goldCol, TextAnchor.MiddleCenter);
            frCtrl.giftCloseButton = CreateBtn("Close", giftBox.transform, btnClose1, "", new Vector2(284f, 232f), new Vector2(60f, 62f), 14, Color.white, false);
            frCtrl.giftListContent = CreateScrollList("ScrollGifts", giftBox.transform, bgrContent21, new Vector2(0f, -4f), new Vector2(580f, 380f), 6f, out _);
            frCtrl.giftFeedbackText = CreateTxt("GiftFeedback", giftBox.transform, "", new Vector2(0f, -222f), new Vector2(560f, 32f), 16, cyanCol, TextAnchor.MiddleCenter);
            frCtrl.popupGiveGiftRoot = giftOverlay;

            // --- PopupMarries (660x510) ---
            var marryOverlay = CreateFullScreenGo("PopupMarries", frRoot.transform);
            marryOverlay.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.72f);
            var marryBox = CreateSliced("Bgr", marryOverlay.transform, bgrContent16, Vector2.zero, new Vector2(660f, 510f), Color.white);
            CreateTxt("MarryTitle", marryBox.transform, "CẦU HÔN", new Vector2(0f, 215f), new Vector2(360f, 40f), 26, goldCol, TextAnchor.MiddleCenter);
            frCtrl.marryTargetText = CreateTxt("MarryTarget", marryBox.transform, "Cầu hôn...", new Vector2(0f, 172f), new Vector2(560f, 32f), 18, cyanCol, TextAnchor.MiddleCenter);
            frCtrl.proposalInput = CreateInput("InputMsg", marryBox.transform, bgrCauHon, "Nhập lời cầu hôn...", new Vector2(0f, 95f), new Vector2(540f, 82f));

            // Ring Gold (1000 Gem) vs Ring Diamond (10000 Gem)
            var rGold = CreateEmpty("RingGold", marryBox.transform, new Vector2(-145f, -30f), new Vector2(240f, 110f));
            CreateImg("RingIco", rGold.transform, goldRingSp, new Vector2(-70f, 10f), new Vector2(68f, 68f), Color.white, true);
            CreateTxt("RingLbl", rGold.transform, "Nhẫn Vàng\n1,000 Gem", new Vector2(35f, 10f), new Vector2(140f, 54f), 16, goldCol, TextAnchor.MiddleLeft);
            frCtrl.goldRingOptionBtn = CreateBtn("OptGold", rGold.transform, optOn, "", new Vector2(0f, -40f), new Vector2(36f, 36f), 14, Color.white, false);
            frCtrl.goldRingCheckImg = frCtrl.goldRingOptionBtn.image;

            var rDia = CreateEmpty("RingDiamond", marryBox.transform, new Vector2(145f, -30f), new Vector2(240f, 110f));
            CreateImg("RingIco", rDia.transform, diamondRingSp, new Vector2(-70f, 10f), new Vector2(68f, 68f), Color.white, true);
            CreateTxt("RingLbl", rDia.transform, "Nhẫn Kim Cương\n10,000 Gem", new Vector2(35f, 10f), new Vector2(150f, 54f), 15, cyanCol, TextAnchor.MiddleLeft);
            frCtrl.diamondRingOptionBtn = CreateBtn("OptDia", rDia.transform, optOff, "", new Vector2(0f, -40f), new Vector2(36f, 36f), 14, Color.white, false);
            frCtrl.diamondRingCheckImg = frCtrl.diamondRingOptionBtn.image;

            frCtrl.marrySendButton = CreateBtn("BtnSendMarry", marryBox.transform, btnType11, "GỬI CẦU HÔN", new Vector2(-115f, -152f), new Vector2(195f, 54f), 18, Color.white, true);
            frCtrl.marryCancelButton = CreateBtn("BtnCancelMarry", marryBox.transform, btn1, "HỦY", new Vector2(115f, -152f), new Vector2(165f, 54f), 18, Color.white, true);
            frCtrl.marryFeedbackText = CreateTxt("MarryFeedback", marryBox.transform, "", new Vector2(0f, -214f), new Vector2(600f, 32f), 16, goldCol, TextAnchor.MiddleCenter);
            frCtrl.popupMarriesRoot = marryOverlay;

            frRoot.SetActive(false);

            // =========================================================================
            // 3. VS03_PlayerProfile (InfoPlayerCommon + PopupChangeAvatar + PopupChangeName)
            // =========================================================================
            var profRoot = CreateFullScreenGo("VS03_PlayerProfile", canvas.transform);
            profRoot.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.65f);
            var profCtrl = profRoot.AddComponent<PlayerProfileController>();
            profCtrl.rosterCatalog = catalog;
            profCtrl.spineUiMaterial = spineUiMat;
            profCtrl.userAvatarSprites = userAvatars;
            profCtrl.rankLargeSprites = rankLarge;
            profCtrl.rankTierBanners = rankBanners;

            // InfoPlayerCommon (950x600)
            var profBox = CreateSliced("InfoPlayerCommon", profRoot.transform, bgrRound7, Vector2.zero, new Vector2(950f, 600f), Color.white);
            profCtrl.infoPanelRoot = profBox;
            CreateTxt("Title", profBox.transform, "HỒ SƠ CÁ NHÂN", new Vector2(0f, 260f), new Vector2(400f, 40f), 25, goldCol, TextAnchor.MiddleCenter);
            profCtrl.closeButton = CreateBtn("Close", profBox.transform, btnClose1, "", new Vector2(446f, 268f), new Vector2(64f, 66f), 14, Color.white, false);

            // Left: Info (440x450)
            var leftInfo = CreateImg("Info", profBox.transform, bgrInfo, new Vector2(-215f, -15f), new Vector2(440f, 450f), Color.white, false);
            var avaBtn = CreateBtn("AvatarBtn", leftInfo.transform, userAvatars[0], "", new Vector2(-140f, 155f), new Vector2(92f, 92f), 14, Color.white, false);
            avaBtn.image.preserveAspect = true;
            CreateImg("AvaBorder", avaBtn.transform, avaBorder, Vector2.zero, new Vector2(102f, 102f), Color.white, true);
            profCtrl.avatarImage = avaBtn.image;
            profCtrl.changeAvatarButton = avaBtn;

            profCtrl.playerNameText = CreateTxt("Name", leftInfo.transform, "BoomerVN", new Vector2(30f, 175f), new Vector2(215f, 34f), 21, goldCol, TextAnchor.MiddleLeft);
            profCtrl.changeNameButton = CreateBtn("BtnRename", leftInfo.transform, btnType11, "Đổi tên", new Vector2(158f, 175f), new Vector2(92f, 34f), 14, Color.white, true);
            profCtrl.playerIdText = CreateTxt("Id", leftInfo.transform, "ID: 100001", new Vector2(30f, 142f), new Vector2(215f, 26f), 15, cyanCol, TextAnchor.MiddleLeft);
            CreateImg("Vip", leftInfo.transform, vipSp, new Vector2(-38f, 110f), new Vector2(74f, 30f), Color.white, true);

            // Level + EXP bar
            var lvlBg = CreateImg("LvlBg", leftInfo.transform, bgrLvl2, new Vector2(-145f, 52f), new Vector2(78f, 34f), Color.white, true);
            profCtrl.levelText = CreateTxt("LvlTxt", lvlBg.transform, "Lv.1", Vector2.zero, new Vector2(70f, 28f), 15, goldCol, TextAnchor.MiddleCenter);
            var expBg = CreateImg("ExpBg", leftInfo.transform, progBg, new Vector2(45f, 52f), new Vector2(280f, 26f), Color.white, false);
            var expFill = CreateImg("ExpFill", expBg.transform, progFill, Vector2.zero, new Vector2(272f, 18f), Color.white, false);
            expFill.type = Image.Type.Filled; expFill.fillMethod = Image.FillMethod.Horizontal;
            profCtrl.expFillImage = expFill;
            profCtrl.expText = CreateTxt("ExpTxt", expBg.transform, "0/100", Vector2.zero, new Vector2(260f, 24f), 14, Color.white, TextAnchor.MiddleCenter);

            // Hero Spine
            var sgGo = CreateEmpty("HeroSpine", leftInfo.transform, new Vector2(0f, -125f), new Vector2(160f, 160f));
            sgGo.GetComponent<RectTransform>().localScale = new Vector3(0.85f, 0.85f, 1f);
            var sg = sgGo.AddComponent<SkeletonGraphic>();
            sg.material = spineUiMat; sg.raycastTarget = false;
            profCtrl.heroSpine = sg;

            // Right: PanelRank (395x450)
            var rightRank = CreateSliced("PanelRank", profBox.transform, bgrContent10, new Vector2(235f, -15f), new Vector2(395f, 450f), Color.white);
            profCtrl.rankTierBanner = CreateImg("RankBanner", rightRank.transform, rankBanners[0], new Vector2(0f, 182f), new Vector2(240f, 46f), Color.white, true);
            profCtrl.rankBadgeIcon = CreateImg("RankBadge", rightRank.transform, rankLarge[0], new Vector2(0f, 92f), new Vector2(124f, 124f), Color.white, true);
            profCtrl.rankNameText = CreateTxt("RankName", rightRank.transform, "Chưa xếp hạng", new Vector2(0f, 12f), new Vector2(320f, 32f), 20, goldCol, TextAnchor.MiddleCenter);

            CreateImg("TrophyIco", rightRank.transform, trophyIcon, new Vector2(-60f, -30f), new Vector2(32f, 32f), Color.white, true);
            profCtrl.trophyText = CreateTxt("TrophyVal", rightRank.transform, "0", new Vector2(25f, -30f), new Vector2(140f, 30f), 20, goldCol, TextAnchor.MiddleLeft);
            profCtrl.winsText = CreateTxt("WinsTxt", rightRank.transform, "Thắng: 0", new Vector2(0f, -70f), new Vector2(320f, 28f), 17, Color.white, TextAnchor.MiddleCenter);
            profCtrl.streakText = CreateTxt("StreakTxt", rightRank.transform, "Chuỗi thắng: 0", new Vector2(0f, -100f), new Vector2(320f, 28f), 17, cyanCol, TextAnchor.MiddleCenter);
            profCtrl.clanNameText = CreateTxt("ClanTxt", rightRank.transform, "Bang hội: Chưa có", new Vector2(0f, -135f), new Vector2(340f, 30f), 17, new Color(0.55f, 1f, 0.65f, 1f), TextAnchor.MiddleCenter);

            // Friend-only action bar
            var fAct = CreateEmpty("FriendActions", rightRank.transform, new Vector2(0f, -188f), new Vector2(360f, 64f));
            profCtrl.intimacyText = CreateTxt("Intimacy", fAct.transform, "Thân mật: 0", new Vector2(-115f, 0f), new Vector2(125f, 30f), 15, new Color(1f, 0.65f, 0.85f, 1f), TextAnchor.MiddleLeft);
            profCtrl.friendGiftButton = CreateBtn("BtnFGift", fAct.transform, giveGiftSp, "", new Vector2(10f, 0f), new Vector2(54f, 54f), 14, Color.white, false);
            profCtrl.friendMarryButton = CreateBtn("BtnFMarry", fAct.transform, marrySp, "", new Vector2(85f, 0f), new Vector2(54f, 54f), 14, Color.white, false);
            profCtrl.friendDivorceButton = CreateBtn("BtnFDivorce", fAct.transform, divorceSp, "", new Vector2(150f, 0f), new Vector2(54f, 54f), 14, Color.white, false);
            profCtrl.friendActionsGroup = fAct;

            // --- PopupChangeAvatar (770x550) ---
            var avaOverlay = CreateFullScreenGo("PopupChangeAvatar", profRoot.transform);
            avaOverlay.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.72f);
            var avaBox = CreateSliced("Bgr", avaOverlay.transform, bgrRound1, Vector2.zero, new Vector2(770f, 550f), Color.white);
            CreateTxt("Title", avaBox.transform, "CHỌN AVATAR (33 MẪU)", new Vector2(0f, 236f), new Vector2(440f, 38f), 23, goldCol, TextAnchor.MiddleCenter);
            profCtrl.avatarCloseButton = CreateBtn("Close", avaBox.transform, btnClose1, "", new Vector2(356f, 246f), new Vector2(60f, 62f), 14, Color.white, false);

            var avaGridGo = CreateEmpty("AvatarGrid", avaBox.transform, new Vector2(0f, -20f), new Vector2(710f, 440f));
            var glg = avaGridGo.AddComponent<GridLayoutGroup>();
            glg.cellSize = new Vector2(78f, 78f);
            glg.spacing = new Vector2(10f, 10f);
            glg.childAlignment = TextAnchor.MiddleCenter;
            profCtrl.avatarGridContent = avaGridGo.transform;
            profCtrl.popupChangeAvatarRoot = avaOverlay;

            // --- PopupChangeName (550x350) ---
            var nameOverlay = CreateFullScreenGo("PopupChangeName", profRoot.transform);
            nameOverlay.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.72f);
            var nameBox = CreateImg("Bgr", nameOverlay.transform, loginPopup1, Vector2.zero, new Vector2(550f, 350f), Color.white, false);
            CreateTxt("Title", nameBox.transform, "ĐỔI TÊN NHÂN VẬT", new Vector2(0f, 126f), new Vector2(380f, 38f), 22, goldCol, TextAnchor.MiddleCenter);
            profCtrl.changeNameCloseButton = CreateBtn("Close", nameBox.transform, btnClose1, "", new Vector2(246f, 140f), new Vector2(56f, 58f), 14, Color.white, false);
            profCtrl.currentNameLabel = CreateTxt("CurName", nameBox.transform, "Tên hiện tại: BoomerVN", new Vector2(0f, 66f), new Vector2(460f, 30f), 17, cyanCol, TextAnchor.MiddleCenter);
            profCtrl.newNameInput = CreateInput("InputNewName", nameBox.transform, bgrContent2, "Nhập tên mới (2-16 ký tự)...", new Vector2(0f, 4f), new Vector2(410f, 46f));
            profCtrl.confirmChangeNameButton = CreateBtn("BtnConfirmName", nameBox.transform, btn1, "ĐỔI TÊN", new Vector2(0f, -72f), new Vector2(200f, 52f), 19, Color.white, true);
            profCtrl.changeNameFeedbackText = CreateTxt("Feedback", nameBox.transform, "", new Vector2(0f, -124f), new Vector2(460f, 28f), 15, goldCol, TextAnchor.MiddleCenter);
            profCtrl.popupChangeNameRoot = nameOverlay;

            profRoot.SetActive(false);

            // =========================================================================
            // 4. Wire LobbySceneController + Lobby Buttons (CHAT, Friends, Profile Avatar)
            // =========================================================================
            lobby.chatPopup = chatCtrl;
            lobby.friendsPanel = frCtrl;
            lobby.profilePanel = profCtrl;
            lobby.userAvatarSprites = userAvatars;

            // Find existing CHAT button on Lobby dock or create one
            Transform homeParent = lobby.hinh1HomeGroup != null ? lobby.hinh1HomeGroup.transform : canvas.transform;
            Button existingChatBtn = FindButtonByNameRecursive(canvas.transform, "Chat");
            if (existingChatBtn != null)
            {
                lobby.chatDockButton = existingChatBtn;
            }
            else
            {
                var oldChat = homeParent.Find("VS03_BtnChat");
                if (oldChat != null) UnityEngine.Object.DestroyImmediate(oldChat.gameObject);
                lobby.chatDockButton = CreateBtn("VS03_BtnChat", homeParent, LoadFirstSprite($"{UiRoot}/lobby_icons/chat.png"), "", new Vector2(-535f, -295f), new Vector2(78f, 78f), 14, Color.white, false);
            }

            // Friends button on Lobby
            var oldFrBtn = homeParent.Find("VS03_BtnFriends");
            if (oldFrBtn != null) UnityEngine.Object.DestroyImmediate(oldFrBtn.gameObject);
            var frBtn = CreateBtn("VS03_BtnFriends", homeParent, addFriendLobbyIcon, "", new Vector2(-335f, -295f), new Vector2(78f, 78f), 14, Color.white, false);
            frBtn.image.preserveAspect = true;
            CreateTxt("FrLbl", frBtn.transform, "Bạn Bè", new Vector2(0f, -44f), new Vector2(100f, 24f), 14, Color.white, TextAnchor.MiddleCenter);
            lobby.friendsButton = frBtn;

            // Make top-left avatarPortraitImage clickable to open Player Profile
            if (lobby.avatarPortraitImage != null)
            {
                lobby.avatarPortraitImage.raycastTarget = true;
                var avaClickBtn = lobby.avatarPortraitImage.GetComponent<Button>();
                if (avaClickBtn == null) avaClickBtn = lobby.avatarPortraitImage.gameObject.AddComponent<Button>();
                lobby.profileAvatarButton = avaClickBtn;
            }

            EditorUtility.SetDirty(lobby);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[VS03] Built PopupChat, FriendsPopup, PopupGiveAGift, PopupMarries, InfoPlayerCommon, PopupChangeAvatar, PopupChangeName in LobbyScene.unity!");
        }

        // ==================== Helpers ====================
        private static Button FindButtonByNameRecursive(Transform root, string nameContains)
        {
            foreach (var b in root.GetComponentsInChildren<Button>(true))
                if (b.name.IndexOf(nameContains, System.StringComparison.OrdinalIgnoreCase) >= 0 && !b.name.StartsWith("VS0"))
                    return b;
            return null;
        }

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

        private static GameObject CreateFullScreenGo(string name, Transform parent)
        {
            var g = new GameObject(name);
            g.transform.SetParent(parent, false);
            var rt = g.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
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

        private static Transform CreateScrollList(string name, Transform parent, Sprite bgSprite, Vector2 pos, Vector2 size, float spacing, out ScrollRect outSr)
        {
            var root = CreateSliced(name, parent, bgSprite, pos, size, Color.white);
            var sr = root.AddComponent<ScrollRect>();
            sr.horizontal = false; sr.vertical = true; sr.movementType = ScrollRect.MovementType.Clamped;
            outSr = sr;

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
