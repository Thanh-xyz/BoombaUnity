#if UNITY_EDITOR
using System.Collections.Generic;
using BoomBa.UI;
using Spine.Unity;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.Editor
{
    public static class UI05CampaignWorldBossBuilder
    {
        private const string LobbyScenePath = "Assets/_Project/Scenes/LobbyScene.unity";
        private const string UiRoot = "Assets/BoomBaAssets/UI_Original";
        private const string MapBossPath = "Assets/BoomBaAssets/UI_Original/roomscene/map_boss.png";

        [MenuItem("BoomBa/UI_05/Build GateBoss & WorldBoss")]
        public static void BuildAll()
        {
            PrepareSprites();

            var scene = EditorSceneManager.OpenScene(LobbyScenePath, OpenSceneMode.Single);
            var lobby = Object.FindFirstObjectByType<LobbySceneController>();
            var canvas = Object.FindFirstObjectByType<Canvas>();
            if (lobby == null || canvas == null) return;

            BuildCampaignAndGateBoss(canvas.transform, lobby);
            BuildPopupWorldBoss(canvas.transform, lobby);

            EditorUtility.SetDirty(lobby);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, LobbyScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[UI_05] Built Island Map + PopupGateBoss (15 stages, 3 stars, sweep) and PopupWorldBoss (+PopupRewardWorldBoss)!");
        }

        private static void PrepareSprites()
        {
            EnsureNineSlice($"{UiRoot}/common/background/bgr_round_1.png", new Vector4(24, 24, 24, 24));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_round_7.png", new Vector4(24, 24, 24, 24));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_content_1.png", new Vector4(20, 20, 20, 20));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_content_6.png", new Vector4(20, 20, 20, 20));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_content_7.png", new Vector4(16, 16, 16, 16));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_content_10.png", new Vector4(20, 20, 20, 20));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_content_12.png", new Vector4(16, 16, 16, 16));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_content_21.png", new Vector4(20, 20, 20, 20));
            EnsureNineSlice($"{UiRoot}/common/bgr-popup.png", new Vector4(20, 20, 20, 20));
            EnsureNineSlice($"{UiRoot}/common/button/btn_type3_2.png", new Vector4(16, 16, 16, 16));
            EnsureNineSlice($"{UiRoot}/common/button/btn_type1_3.png", new Vector4(16, 16, 16, 16));
            EnsureNineSlice($"{UiRoot}/common/other/bgr_lable.png", new Vector4(14, 10, 14, 10));
            EnsureNineSlice($"{UiRoot}/roomscene/bgr_chat.png", new Vector4(14, 10, 14, 10));

            string[] singles =
            {
                $"{UiRoot}/roomscene/btn_canquet.png", $"{UiRoot}/roomscene/btn_canquetx10.png",
                $"{UiRoot}/roomscene/the_canquet.png", $"{UiRoot}/roomscene/star.png",
                $"{UiRoot}/roomscene/star_0.png", $"{UiRoot}/roomscene/star_1.png",
                $"{UiRoot}/actionscene/lable_lock.png", $"{UiRoot}/actionscene/icon_info_gift.png",
                $"{UiRoot}/common/button/Add_btn_2.png"
            };
            foreach (var s in singles) EnsureSingleSprite(s);
        }

        private static void BuildCampaignAndGateBoss(Transform canvas, LobbySceneController lobby)
        {
            if (lobby.campaignPanel != null) Object.DestroyImmediate(lobby.campaignPanel.gameObject);
            var old = canvas.Find("PopupCampaignGateBoss");
            if (old != null) Object.DestroyImmediate(old.gameObject);

            var root = CreateFullscreenRoot("PopupCampaignGateBoss", canvas, new Color(0f, 0f, 0f, 0.56f));
            var ctrl = root.AddComponent<CampaignPanelController>();
            ctrl.useExactYamlLayout = true;

            var holder = CreateScaledHolder(root.transform, 1.08f, 1.06f);

            // ==================== A. 7-ISLAND WORLD MAP VIEW ====================
            var mapView = new GameObject("IslandMapView");
            mapView.transform.SetParent(holder.transform, false);
            var mvRt = mapView.AddComponent<RectTransform>();
            mvRt.sizeDelta = new Vector2(1136f, 640f);
            var mvBg = mapView.AddComponent<Image>();
            mvBg.sprite = LoadSprite($"{UiRoot}/scene/background.png");

            ctrl.headerStarsText = CreateTxt("MapHeader", mapView.transform, "CHIẾN DỊCH THÁM HIỂM (7 ĐẢO BOSS)", new Vector2(0f, 276f), new Vector2(760f, 44f), 28, Color.yellow, TextAnchor.MiddleCenter, true);
            ctrl.islandCloseButton = CreateBtn("CloseMap", mapView.transform, LoadSprite($"{UiRoot}/common/button/btn_close_1.png"), "", new Vector2(525f, 278f), new Vector2(64f, 66f), 18, Color.white, false);

            var islands = LoadIslandSprites();
            string[] islandNames = { "Khu Rừng", "Băng Tuyết", "Nham Thạch", "Bánh Kẹo", "Sa Mạc", "Thuyền Chiến", "Đại Dương" };
            ctrl.islandButtons = new Button[7];
            for (int i = 0; i < 7; i++)
            {
                int col = i < 4 ? i : (i - 4);
                int row = i < 4 ? 0 : 1;
                float x = row == 0 ? (-360f + col * 240f) : (-240f + col * 240f);
                float y = row == 0 ? 90f : -145f;
                Sprite islSp = i < islands.Count ? islands[i] : null;
                var ib = CreateBtn($"Island_{i}", mapView.transform, islSp, islandNames[i], new Vector2(x, y), new Vector2(220f, 215f), 20, Color.white, true);
                ib.GetComponentInChildren<Text>().rectTransform.anchoredPosition = new Vector2(0f, -82f);
                var starBadge = CreateImg("StarBadge", ib.transform, LoadSprite($"{UiRoot}/roomscene/star.png"), new Vector2(-70f, -50f), new Vector2(56f, 56f), true);
                CreateTxt("Req", starBadge.transform, $"{i * 6}★", new Vector2(0f, -6f), new Vector2(48f, 22f), 14, Color.white, TextAnchor.MiddleCenter, true);
                ctrl.islandButtons[i] = ib;
            }
            ctrl.islandMapRoot = mapView;

            // ==================== B. POPUP GATE BOSS (1025x590 — EXACT YAML) ====================
            var gateRoot = CreateSliced("PopupGateBoss", holder.transform, LoadSprite($"{UiRoot}/common/background/bgr_round_1.png"), Color.white, Vector2.zero, new Vector2(1025f, 590f));
            var gateInner = CreateSliced("bgrContent", gateRoot.transform, LoadSprite($"{UiRoot}/common/background/bgr_content_1.png"), new Color(0.957f, 0.925f, 0.878f, 1f), Vector2.zero, new Vector2(975f, 540f));

            ctrl.closeButton = CreateBtn("Button_Close", gateRoot.transform, LoadSprite($"{UiRoot}/common/button/btn_close_1.png"), "", Vector2.zero, new Vector2(64f, 66f), 18, Color.white, false);
            var closeRt = ctrl.closeButton.GetComponent<RectTransform>();
            closeRt.anchorMin = closeRt.anchorMax = new Vector2(1f, 1f);
            closeRt.anchoredPosition = new Vector2(-14.5f, -22.6f);

            // Left Column: ScrollView of 15 ItemGate (pos=(-260, 0), size=(420, 500), bgr_content_12.png)
            var leftScroll = CreateSliced("ScrollView", gateInner.transform, LoadSprite($"{UiRoot}/common/background/bgr_content_12.png"), Color.white, new Vector2(-260f, 0f), new Vector2(420f, 500f));
            leftScroll.AddComponent<RectMask2D>();
            var sr = leftScroll.AddComponent<ScrollRect>(); sr.horizontal = false; sr.vertical = true; sr.scrollSensitivity = 35f;

            var listGo = new GameObject("GateList");
            listGo.transform.SetParent(leftScroll.transform, false);
            var lRt = listGo.AddComponent<RectTransform>();
            lRt.anchorMin = new Vector2(0.5f, 1f); lRt.anchorMax = new Vector2(0.5f, 1f);
            lRt.pivot = new Vector2(0.5f, 1f);
            lRt.sizeDelta = new Vector2(408f, 15 * 86f + 16f);
            sr.content = lRt; sr.viewport = leftScroll.GetComponent<RectTransform>();

            Sprite gateItemSp = LoadSprite($"{UiRoot}/common/button/btn_type3_2.png");
            Sprite star0 = LoadSprite($"{UiRoot}/roomscene/star_0.png");
            Sprite star1 = LoadSprite($"{UiRoot}/roomscene/star_1.png");
            ctrl.starOffSprite = star0; ctrl.starOnSprite = star1;
            ctrl.stageButtons = new Button[15];
            ctrl.stageLabels = new Text[15];
            ctrl.gateStarImages = new Image[45];

            for (int i = 0; i < 15; i++)
            {
                var item = CreateBtn($"ItemGate_{i + 1}", listGo.transform, gateItemSp, "", new Vector2(0f, -46f - i * 86f), new Vector2(398f, 78f), 22, Color.black, false);
                var ir = item.GetComponent<RectTransform>();
                ir.anchorMin = ir.anchorMax = new Vector2(0.5f, 1f);
                ir.anchoredPosition = new Vector2(0f, -46f - i * 86f);
                item.GetComponent<Image>().type = Image.Type.Sliced;
                var lbl = CreateTxt("Name", item.transform, $"Ải {i + 1}", new Vector2(-94f, 0f), new Vector2(180f, 32f), 22, new Color(0.251f, 0.212f, 0.180f, 1f), TextAnchor.MiddleLeft, false);
                ctrl.stageButtons[i] = item;
                ctrl.stageLabels[i] = lbl;

                float[] sx = { 48f, 105f, 162f };
                for (int s = 0; s < 3; s++)
                {
                    var stImg = CreateImg($"Star_{s}", item.transform, star0, new Vector2(sx[s], 2f), new Vector2(48f, 52f), true);
                    ctrl.gateStarImages[i * 3 + s] = stImg;
                }
            }

            // Right Column: BgInfo (pos=(203, 0), size=(496, 500), common/bgr-popup.png)
            var bgInfo = CreateSliced("BgInfo", gateInner.transform, LoadSprite($"{UiRoot}/common/bgr-popup.png"), Color.white, new Vector2(215f, 0f), new Vector2(496f, 500f));
            Color darkBrown = new Color(0.282f, 0.251f, 0.224f, 1f);

            ctrl.selectedStageInfoText = CreateTxt("StageTitle", bgInfo.transform, "Ải 1 — Khu Rừng Nguyên Sinh", new Vector2(-80f, 214f), new Vector2(310f, 28f), 19, darkBrown, TextAnchor.MiddleLeft, false);
            ctrl.selectedStageAttemptsText = CreateTxt("NumberWar", bgInfo.transform, "Đã đánh 0/3 lần", new Vector2(148f, 214f), new Vector2(170f, 26f), 17, new Color(0.56f, 0.51f, 0.46f, 1f), TextAnchor.MiddleRight, false);

            // Enemies strip (bgr_content_7.png)
            CreateTxt("EnemyLbl", bgInfo.transform, "Đối thủ:", new Vector2(-178f, 178f), new Vector2(110f, 24f), 17, darkBrown, TextAnchor.MiddleLeft, false);
            var enemyStrip = CreateSliced("EnemyStrip", bgInfo.transform, LoadSprite($"{UiRoot}/common/background/bgr_content_7.png"), Color.white, new Vector2(0f, 108f), new Vector2(464f, 110f));
            var bossSkel = AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>("Assets/BoomBaAssets/Spine/monster/3/Boss01_SkeletonData.asset");
            var bossMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/BoomBaAssets/Spine/monster/3/Boss01_Material.mat");
            if (bossSkel != null)
            {
                var bsGo = new GameObject("BossPreview"); bsGo.transform.SetParent(enemyStrip.transform, false);
                var bsRt = bsGo.AddComponent<RectTransform>(); bsRt.anchoredPosition = new Vector2(-140f, -40f); bsRt.localScale = new Vector3(0.42f, 0.42f, 1f);
                var sg = bsGo.AddComponent<SkeletonGraphic>(); sg.skeletonDataAsset = bossSkel; if (bossMat != null) sg.material = bossMat;
                sg.startingAnimation = PickValidAnim(bossSkel); sg.startingLoop = true; sg.raycastTarget = false; sg.Initialize(true);
            }
            CreateTxt("BossInfo", enemyStrip.transform, "Boss01 + Quái Rừng\n(Khắc Hệ: Lửa +25% DMG)", new Vector2(60f, 0f), new Vector2(280f, 70f), 17, Color.white, TextAnchor.MiddleLeft, true);

            // Rewards strip (bgr_content_12.png)
            CreateTxt("RewLbl", bgInfo.transform, "Bạn có thể nhận:", new Vector2(-148f, 34f), new Vector2(170f, 24f), 17, darkBrown, TextAnchor.MiddleLeft, false);
            var rewStrip = CreateSliced("RewardStrip", bgInfo.transform, LoadSprite($"{UiRoot}/common/background/bgr_content_12.png"), Color.white, new Vector2(0f, -34f), new Vector2(464f, 106f));
            string[] rewIcons = { $"{UiRoot}/common/icon/gold.png", $"{UiRoot}/common/icon/gem.png", $"{UiRoot}/consume/consume_1.png", $"{UiRoot}/consume/consume_5.png" };
            for (int r = 0; r < rewIcons.Length; r++)
                CreateImg($"Rew_{r}", rewStrip.transform, LoadSprite(rewIcons[r]), new Vector2(-150f + r * 100f, 0f), new Vector2(68f, 68f), true);

            // 3 Action Buttons: Quét 10, Càn quét, Thám hiểm
            ctrl.quickSweep10Button = CreateBtn("Button_QuickAttack_X10", bgInfo.transform, LoadSprite($"{UiRoot}/roomscene/btn_canquetx10.png"), "Quét 10", new Vector2(-156f, -138f), new Vector2(142f, 50f), 17, Color.white, true);
            ctrl.quickSweep10Button.GetComponentInChildren<Text>().rectTransform.anchoredPosition = new Vector2(18f, 0f);
            ctrl.quickSweep1Button = CreateBtn("Button_QuickAttack", bgInfo.transform, LoadSprite($"{UiRoot}/roomscene/btn_canquet.png"), "Càn quét", new Vector2(-4f, -138f), new Vector2(142f, 50f), 17, Color.white, true);
            ctrl.quickSweep1Button.GetComponentInChildren<Text>().rectTransform.anchoredPosition = new Vector2(18f, 0f);
            ctrl.attackStageButton = CreateBtn("Button_Attack", bgInfo.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_1.png"), "Thám hiểm", new Vector2(158f, -138f), new Vector2(168f, 64f), 22, Color.white, true);

            // Bottom Cost Row: Bom càn quét + Tốn thể lực
            CreateTxt("BomLbl", bgInfo.transform, "Bom càn quét:", new Vector2(-168f, -214f), new Vector2(130f, 26f), 16, darkBrown, TextAnchor.MiddleLeft, false);
            CreateImg("BomIco", bgInfo.transform, LoadSprite($"{UiRoot}/roomscene/the_canquet.png"), new Vector2(-78f, -212f), new Vector2(44f, 44f), true);
            ctrl.quickSweepTicketText = CreateTxt("BomVal", bgInfo.transform, "25", new Vector2(-34f, -214f), new Vector2(46f, 26f), 19, darkBrown, TextAnchor.MiddleLeft, false);

            CreateTxt("StaLbl", bgInfo.transform, "Tốn thể lực:", new Vector2(102f, -214f), new Vector2(110f, 26f), 16, darkBrown, TextAnchor.MiddleLeft, false);
            CreateImg("StaIco", bgInfo.transform, LoadSprite($"{UiRoot}/common/icon/energy.png"), new Vector2(174f, -214f), new Vector2(36f, 36f), true);
            ctrl.staminaCostText = CreateTxt("StaVal", bgInfo.transform, "5", new Vector2(212f, -214f), new Vector2(40f, 26f), 19, darkBrown, TextAnchor.MiddleLeft, false);

            ctrl.gateFeedbackText = CreateTxt("Feedback", bgInfo.transform, "", new Vector2(0f, -180f), new Vector2(460f, 24f), 14, new Color(0.1f, 0.6f, 0.1f, 1f), TextAnchor.MiddleCenter, false);
            ctrl.gateBackToMapButton = CreateBtn("BackMapBtn", gateRoot.transform, LoadSprite($"{UiRoot}/common/button/btn_type3_2.png"), "← 7 Đảo", new Vector2(-436f, 272f), new Vector2(120f, 36f), 16, darkBrown, false);

            gateRoot.SetActive(false);
            ctrl.gateBossPopupRoot = gateRoot;

            root.transform.SetAsLastSibling();
            root.SetActive(false);
            lobby.campaignPanel = ctrl;
        }

        private static void BuildPopupWorldBoss(Transform canvas, LobbySceneController lobby)
        {
            if (lobby.worldBossPanel != null) Object.DestroyImmediate(lobby.worldBossPanel.gameObject);
            var old = canvas.Find("PopupWorldBoss");
            if (old != null) Object.DestroyImmediate(old.gameObject);

            var root = CreateFullscreenRoot("PopupWorldBoss", canvas, new Color(0f, 0f, 0f, 0.62f));
            var ctrl = root.AddComponent<WorldBossPanelController>();

            var holder = CreateScaledHolder(root.transform, 1.08f, 1.06f);

            // Main Frame: 1008x580, bgr_round_7.png (Dark Purple-Blue!)
            var bgr = CreateSliced("Bgr", holder.transform, LoadSprite($"{UiRoot}/common/background/bgr_round_7.png"), Color.white, Vector2.zero, new Vector2(1008f, 580f));
            CreateTxt("Title", bgr.transform, "BOSS THẾ GIỚI", new Vector2(0f, 244f), new Vector2(460f, 44f), 30, new Color(1f, 0.612f, 0.243f, 1f), TextAnchor.MiddleCenter, true);

            ctrl.closeButton = CreateBtn("Close", bgr.transform, LoadSprite($"{UiRoot}/common/button/btn_close_1.png"), "", Vector2.zero, new Vector2(65f, 67f), 18, Color.white, false);
            var cRt = ctrl.closeButton.GetComponent<RectTransform>();
            cRt.anchorMin = cRt.anchorMax = new Vector2(1f, 1f);
            cRt.anchoredPosition = new Vector2(-16.3f, -17.1f);

            // Left Column: Attempts + Boss Portrait + Green Timer + Attack Button
            var sttBg = CreateImg("Label_Stt", bgr.transform, LoadSprite($"{UiRoot}/actionscene/lable_lock.png"), new Vector2(-347f, 232f), new Vector2(235f, 43f), false);
            ctrl.attemptsLabelText = CreateTxt("SttTxt", sttBg.transform, "Lượt: 3/3", Vector2.zero, new Vector2(180f, 30f), 17, Color.white, TextAnchor.MiddleCenter, true);
            ctrl.addAttemptButton = CreateBtn("AddTimesWar", sttBg.transform, LoadSprite($"{UiRoot}/common/button/Add_btn_2.png"), "", new Vector2(114f, 0f), new Vector2(46f, 46f), 14, Color.white, false);

            var bossFrame = CreateSliced("BossFrame", bgr.transform, LoadSprite($"{UiRoot}/common/background/bgr_content_6.png"), Color.white, new Vector2(-346f, 20f), new Vector2(246f, 332f));
            var bossCore = CreateSliced("BossCore", bossFrame.transform, LoadSprite($"{UiRoot}/common/background/bgr_content_10.png"), new Color(0.18f, 0.14f, 0.30f, 1f), Vector2.zero, new Vector2(226f, 312f));

            var darkSkel = AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>("Assets/BoomBaAssets/Spine/monster/15/boss_dark_SkeletonData.asset");
            var darkMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/BoomBaAssets/Spine/monster/15/boss_dark_Material.mat");
            if (darkSkel != null)
            {
                var bsGo = new GameObject("WorldBossSpine"); bsGo.transform.SetParent(bossCore.transform, false);
                var bsRt = bsGo.AddComponent<RectTransform>(); bsRt.anchoredPosition = new Vector2(0f, -110f); bsRt.localScale = new Vector3(0.68f, 0.68f, 1f);
                var sg = bsGo.AddComponent<SkeletonGraphic>(); sg.skeletonDataAsset = darkSkel; if (darkMat != null) sg.material = darkMat;
                sg.startingAnimation = PickValidAnim(darkSkel); sg.startingLoop = true; sg.raycastTarget = false; sg.Initialize(true);
            }
            ctrl.infoRewardButton = CreateBtn("Info_btn", bossFrame.transform, LoadSprite($"{UiRoot}/actionscene/icon_info_gift.png"), "", new Vector2(-72f, 118f), new Vector2(62f, 64f), 14, Color.white, false);

            var timeBg = CreateSliced("Time", bgr.transform, LoadSprite($"{UiRoot}/common/other/bgr_lable.png"), Color.white, new Vector2(-346f, -172f), new Vector2(235f, 44f));
            ctrl.timerText = CreateTxt("TimeVal", timeBg.transform, "00:59:58", Vector2.zero, new Vector2(210f, 34f), 21, new Color(0.196f, 0.867f, 0.302f, 1f), TextAnchor.MiddleCenter, true);

            ctrl.startBossButton = CreateBtn("BtnAttack", bgr.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_3.png"), "Tấn công", new Vector2(-347f, -236f), new Vector2(204f, 64f), 22, Color.white, true);

            // Right Column: RankAtk (685x470, bgr_content_21.png) + Cyan Header (#61F9FF)
            var rankPanel = CreateSliced("RankAtk", bgr.transform, LoadSprite($"{UiRoot}/common/background/bgr_content_21.png"), Color.white, new Vector2(142f, -34f), new Vector2(674f, 466f));
            CreateTxt("RankHdr", rankPanel.transform, "Xếp hạng sát thương", new Vector2(180f, 254f), new Vector2(300f, 30f), 19, new Color(0.380f, 0.976f, 1f, 1f), TextAnchor.MiddleRight, true);
            ctrl.infoText = CreateTxt("WbInfo", rankPanel.transform, "", new Vector2(0f, 194f), new Vector2(640f, 36f), 17, Color.yellow, TextAnchor.MiddleCenter, true);
            ctrl.leaderboardText = CreateTxt("WbTop5", rankPanel.transform, "", new Vector2(0f, -14f), new Vector2(620f, 340f), 21, Color.white, TextAnchor.UpperLeft, true);

            // Sub-Popup: PopupRewardWorldBoss (673x577, bgr_round_7.png)
            var rewPop = CreateSliced("PopupRewardWorldBoss", holder.transform, LoadSprite($"{UiRoot}/common/background/bgr_round_7.png"), Color.white, Vector2.zero, new Vector2(673f, 577f));
            CreateTxt("RewTitle", rewPop.transform, "PHẦN THƯỞNG", new Vector2(0f, 250f), new Vector2(360f, 38f), 26, new Color(0.992f, 0.718f, 0f, 1f), TextAnchor.MiddleCenter, true);
            var rewBody = CreateSliced("RankRew", rewPop.transform, LoadSprite($"{UiRoot}/common/background/bgr_content_21.png"), Color.white, new Vector2(0f, 10f), new Vector2(625f, 415f));
            CreateTxt("RewList", rewBody.transform,
                "★ Mốc 3,000+ DMG (Top 1):  +100,000 Gold  •  +50 Kim Cương\n\n" +
                "★ Mốc 1,500+ DMG (Top 2-3): +40,000 Gold  •  +20 Kim Cương\n\n" +
                "★ Mốc 500+ DMG (Top 4-10):  +15,000 Gold  •  +5 Kim Cương\n\n" +
                "★ Tham gia đánh Boss TG:     +5,000 Gold  •  +120 EXP",
                Vector2.zero, new Vector2(580f, 340f), 20, Color.white, TextAnchor.MiddleLeft, true);
            var descBar = CreateSliced("Desc", rewPop.transform, LoadSprite($"{UiRoot}/roomscene/bgr_chat.png"), Color.white, new Vector2(0f, -234f), new Vector2(626f, 48f));
            CreateTxt("DescTxt", descBar.transform, "* Phần thưởng sẽ được gửi qua hộp thư sau khi kết thúc sự kiện.", Vector2.zero, new Vector2(600f, 34f), 16, new Color(0.380f, 0.976f, 1f, 1f), TextAnchor.MiddleCenter, true);
            ctrl.rewardCloseButton = CreateBtn("CloseRew", rewPop.transform, LoadSprite($"{UiRoot}/common/button/btn_close_1.png"), "", new Vector2(316f, 268f), new Vector2(64f, 66f), 18, Color.white, false);
            rewPop.SetActive(false);
            ctrl.rewardPopupRoot = rewPop;

            root.transform.SetAsLastSibling();
            root.SetActive(false);
            lobby.worldBossPanel = ctrl;
        }

        private static string PickValidAnim(SkeletonDataAsset skel)
        {
            var sd = skel != null ? skel.GetSkeletonData(false) : null;
            if (sd == null || sd.Animations == null || sd.Animations.Count == 0) return "";
            if (sd.FindAnimation("Idle_Down") != null) return "Idle_Down";
            if (sd.FindAnimation("Idle") != null) return "Idle";
            return sd.Animations.Items[0].Name;
        }

        private static List<Sprite> LoadIslandSprites()
        {
            var list = new List<Sprite>();
            foreach (var a in AssetDatabase.LoadAllAssetsAtPath(MapBossPath))
                if (a is Sprite s) list.Add(s);
            return list;
        }

        private static GameObject CreateFullscreenRoot(string name, Transform canvas, Color dimColor)
        {
            var go = new GameObject(name); go.transform.SetParent(canvas, false);
            var rt = go.AddComponent<RectTransform>(); rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            go.AddComponent<Image>().color = dimColor;
            return go;
        }

        private static GameObject CreateScaledHolder(Transform parent, float sx, float sy)
        {
            var go = new GameObject("Holder"); go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>(); rt.sizeDelta = new Vector2(1136f, 640f);
            rt.localScale = new Vector3(sx, sy, 1f);
            return go;
        }

        private static void EnsureSingleSprite(string path)
        {
            var imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp == null) return;
            bool dirty = false;
            if (imp.textureType != TextureImporterType.Sprite) { imp.textureType = TextureImporterType.Sprite; dirty = true; }
            if (imp.spriteImportMode != SpriteImportMode.Single) { imp.spriteImportMode = SpriteImportMode.Single; dirty = true; }
            if (!imp.alphaIsTransparency) { imp.alphaIsTransparency = true; dirty = true; }
            if (imp.mipmapEnabled) { imp.mipmapEnabled = false; dirty = true; }
            if (dirty) imp.SaveAndReimport();
        }

        private static void EnsureNineSlice(string path, Vector4 border)
        {
            var imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp == null) return;
            bool dirty = false;
            if (imp.textureType != TextureImporterType.Sprite) { imp.textureType = TextureImporterType.Sprite; dirty = true; }
            if (imp.spriteBorder != border) { imp.spriteBorder = border; dirty = true; }
            if (dirty) imp.SaveAndReimport();
        }

        private static GameObject CreateSliced(string name, Transform parent, Sprite sp, Color color, Vector2 pos, Vector2 size)
        {
            var go = new GameObject(name); go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = size;
            var img = go.AddComponent<Image>(); img.sprite = sp; img.type = Image.Type.Sliced; img.color = color;
            return go;
        }

        private static Image CreateImg(string name, Transform parent, Sprite sp, Vector2 pos, Vector2 size, bool preserveAspect)
        {
            var go = new GameObject(name); go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = size;
            var img = go.AddComponent<Image>(); img.sprite = sp; img.preserveAspect = preserveAspect; img.raycastTarget = false;
            return img;
        }

        private static Button CreateBtn(string name, Transform parent, Sprite sp, string label, Vector2 pos, Vector2 size, int fontSize, Color textColor, bool outline)
        {
            var go = new GameObject(name); go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = size;
            var img = go.AddComponent<Image>(); img.sprite = sp; img.preserveAspect = string.IsNullOrEmpty(label);
            var btn = go.AddComponent<Button>(); btn.targetGraphic = img;
            if (!string.IsNullOrEmpty(label)) CreateTxt("Label", go.transform, label, Vector2.zero, size - new Vector2(8f, 4f), fontSize, textColor, TextAnchor.MiddleCenter, outline);
            return btn;
        }

        private static Text CreateTxt(string name, Transform parent, string text, Vector2 pos, Vector2 size, int fontSize, Color color, TextAnchor align, bool outline)
        {
            var go = new GameObject(name); go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = size;
            var t = go.AddComponent<Text>(); t.text = text; t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            t.fontSize = fontSize; t.fontStyle = FontStyle.Bold; t.alignment = align; t.color = color; t.raycastTarget = false;
            if (outline) { var o = go.AddComponent<Outline>(); o.effectColor = Color.black; o.effectDistance = new Vector2(1.4f, -1.4f); }
            return t;
        }

        private static Sprite LoadSprite(string path) => AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
}
#endif
