#if UNITY_EDITOR
using System.IO;
using BoomBa.UI;
using Spine.Unity;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.Editor
{
    public static class UI01LobbyHinh1Builder
    {
        private const string LobbyScenePath = "Assets/_Project/Scenes/LobbyScene.unity";
        private const string IconDir = "Assets/BoomBaAssets/UI_Original/lobby_icons";
        private const string CommonIconDir = "Assets/BoomBaAssets/UI_Original/common/icon";
        private const string SliceBgPath = "Assets/BoomBaAssets/UI_Original/equipscene/bgr_item_lable.png";
        private const string BgPath = "Assets/BoomBaAssets/UI_Original/scene/background.png";

        [MenuItem("BoomBa/UI_01/Build Lobby Exact Hinh_1")]
        public static void BuildExactHinh1()
        {
            PrepareAssets();

            var scene = EditorSceneManager.OpenScene(LobbyScenePath, OpenSceneMode.Single);
            var lobby = Object.FindFirstObjectByType<LobbySceneController>();
            var canvas = Object.FindFirstObjectByType<Canvas>();
            if (lobby == null || canvas == null)
            {
                Debug.LogError("[UI_01] Missing LobbySceneController or Canvas!");
                return;
            }

            // 1. Clean old TopBar dark bar / P18 decor / old loose audio buttons
            CleanLegacyLobbyChrome(canvas.transform, lobby);

            // 2. Ensure full-screen diamond dark-blue background (UI_Original/scene/background.png)
            Sprite bgSp = LoadSprite(BgPath);
            var allImgs = canvas.GetComponentsInChildren<Image>(true);
            foreach (var im in allImgs)
            {
                if (im.sprite != null && im.sprite.name.Contains("bgr_char"))
                {
                    lobby.previewPedestalGo = im.gameObject;
                    im.gameObject.SetActive(false);
                }
                else if (im.transform.parent == canvas.transform && im.rectTransform.sizeDelta.x >= 1200f && im.rectTransform.sizeDelta.y >= 650f && bgSp != null)
                {
                    im.sprite = bgSp;
                    im.color = Color.white;
                }
            }
            if (lobby.heroPreviewSpine != null) lobby.heroPreviewSpine.gameObject.SetActive(false);
            if (lobby.petPreviewSpine != null) lobby.petPreviewSpine.gameObject.SetActive(false);
            if (lobby.bombPreviewSpine != null) lobby.bombPreviewSpine.gameObject.SetActive(false);

            // 2.5. Rescue any button/text references into Canvas before rebuilding containers (idempotent re-runs!)
            RescueLobbyRefsToCanvas(canvas.transform, lobby);

            // 3. Build Hinh1_TopBar (transparent over diamond bg — NO black bar!)
            Transform topRoot = RecreateContainer("Hinh1_TopBar", canvas.transform);
            BuildTopBar(topRoot, lobby);

            // 4. Build Hinh1_HomeGroup (5 Spine mode cards + Left 4 icons + Right 4 icons + Bottom CHAT & 4 icons + menu_btn)
            Transform homeRoot = RecreateContainer("Hinh1_HomeGroup", canvas.transform);
            lobby.hinh1HomeGroup = homeRoot.gameObject;

            BuildFiveSpineCards(homeRoot, lobby);
            BuildLeftAndRightColumns(homeRoot, lobby);
            BuildBottomDock(homeRoot, lobby);
            BuildExtraMenuDrawer(canvas.transform, lobby);

            // Ensure TopBar & HomeGroup sit behind all sub-panels so popups always render cleanly on top
            topRoot.SetSiblingIndex(1);
            homeRoot.SetSiblingIndex(2);
            if (lobby.extraMenuDrawer != null) lobby.extraMenuDrawer.transform.SetSiblingIndex(3);
            if (lobby.previewPedestalGo != null) lobby.previewPedestalGo.SetActive(false);

            EditorUtility.SetDirty(lobby);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, LobbyScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[UI_01] Built LobbyScene.unity exact Hinh_1 layout (Top Bar + 5 Spine Cards + 4 Left / 4 Right + Bottom CHAT & Menu)!");
        }

        private static void PrepareAssets()
        {
            if (Directory.Exists(IconDir))
            {
                foreach (var f in Directory.GetFiles(IconDir, "*.png"))
                    EnsureSingleSprite(f.Replace("\\", "/"));
            }
            EnsureSingleSprite($"{CommonIconDir}/energy.png");
            EnsureSingleSprite($"{CommonIconDir}/gold.png");
            EnsureSingleSprite($"{CommonIconDir}/gem.png");
            EnsureSingleSprite($"{CommonIconDir}/trophy.png");

            SpineAssetImporterTool.GenerateAllSpineAssets();
            AssetDatabase.Refresh();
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

        private static void CleanLegacyLobbyChrome(Transform canvas, LobbySceneController lobby)
        {
            // Remove P18 decor if present
            var p18 = canvas.Find("P18_TopProfileDecor");
            if (p18 != null) Object.DestroyImmediate(p18.gameObject);

            // Disable old TopInfoBar dark background & redundant stats/summary texts
            if (lobby.playerStatsText != null)
            {
                var p = lobby.playerStatsText.transform.parent;
                if (p != null && p != canvas)
                {
                    var pImg = p.GetComponent<Image>();
                    if (pImg != null) pImg.enabled = false;
                    var p18Local = p.Find("P18_TopProfileDecor");
                    if (p18Local != null) Object.DestroyImmediate(p18Local.gameObject);
                }
                lobby.playerStatsText.gameObject.SetActive(false);
            }
            if (lobby.selectedSummaryText != null) lobby.selectedSummaryText.gameObject.SetActive(false);
            if (lobby.musicToggleButton != null) lobby.musicToggleButton.gameObject.SetActive(false);
            if (lobby.sfxToggleButton != null) lobby.sfxToggleButton.gameObject.SetActive(false);
        }

        private static void RescueLobbyRefsToCanvas(Transform canvas, LobbySceneController lobby)
        {
            // Move existing references safely to canvas root before old containers are destroyed,
            // and auto-create any missing button/text so Builder is 100% idempotent!
            EnsureBtn(ref lobby.campaignButton, "CampaignCardBtn", canvas);
            EnsureBtn(ref lobby.equipButton, "EquipCardBtn", canvas);
            EnsureBtn(ref lobby.worldBossButton, "ActivityCardBtn", canvas);
            EnsureBtn(ref lobby.mapSelectButton, "ArenaCardBtn", canvas);
            EnsureBtn(ref lobby.enterBattleButton, "PracticeCardBtn", canvas);

            EnsureBtn(ref lobby.vipButton, "VipIconBtn", canvas);
            EnsureBtn(ref lobby.dailyRewardButton, "DailyIconBtn", canvas);
            EnsureBtn(ref lobby.slotMachineButton, "EventIconBtn", canvas);
            EnsureBtn(ref lobby.shopButton, "ShopIconBtn", canvas);
            EnsureBtn(ref lobby.mailButton, "MailIconBtn", canvas);
            EnsureBtn(ref lobby.missionButton, "MissionIconBtn", canvas);

            EnsureBtn(ref lobby.luckyBoxButton, "ChestIconBtn", canvas);
            EnsureBtn(ref lobby.luckySpinButton, "SpinIconBtn", canvas);
            EnsureBtn(ref lobby.gadgetButton, "BagIconBtn", canvas);
            EnsureBtn(ref lobby.upgradeButton, "UpgradeIconBtn", canvas);

            EnsureBtn(ref lobby.settingsButton, "SettingsDrawerBtn", canvas);
            EnsureBtn(ref lobby.craftButton, "CraftDrawerBtn", canvas);
            EnsureBtn(ref lobby.cosmeticButton, "CosmeticDrawerBtn", canvas);
            EnsureBtn(ref lobby.petFoodButton, "PetFoodDrawerBtn", canvas);
            EnsureBtn(ref lobby.backToLoginButton, "LogoutDrawerBtn", canvas);

            if (lobby.playerNameText != null) lobby.playerNameText.transform.SetParent(canvas, false);
            else lobby.playerNameText = CreateTxt("PlayerNameText", canvas, "Boomer", Vector2.zero, new Vector2(240f, 30f), 21, Color.white, TextAnchor.MiddleLeft);

            if (lobby.rankBadgeImage != null) lobby.rankBadgeImage.transform.SetParent(canvas, false);
            if (lobby.mailRedDot != null) lobby.mailRedDot.transform.SetParent(canvas, false);
            if (lobby.missionRedDot != null) lobby.missionRedDot.transform.SetParent(canvas, false);
        }

        private static void EnsureBtn(ref Button btn, string name, Transform canvas)
        {
            if (btn != null)
            {
                btn.transform.SetParent(canvas, false);
                return;
            }
            var go = new GameObject(name);
            go.transform.SetParent(canvas, false);
            go.AddComponent<RectTransform>();
            var img = go.AddComponent<Image>();
            btn = go.AddComponent<Button>();
            btn.targetGraphic = img;
        }

        private static Transform RecreateContainer(string name, Transform parent)
        {
            var old = parent.Find(name);
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            return go.transform;
        }

        private static void BuildTopBar(Transform parent, LobbySceneController lobby)
        {
            Sprite slicedBg = LoadSprite(SliceBgPath);

            // 1. PlayerBGR bar (-378, 306, 310x62)
            var infoBg = CreateImg("PlayerInfoBar", parent, LoadSprite($"{IconDir}/PlayerBGR.png"), new Vector2(-378f, 306f), new Vector2(310f, 62f), Color.white, false);

            // Reparent existing playerNameText cleanly onto PlayerInfoBar
            if (lobby.playerNameText != null)
            {
                lobby.playerNameText.transform.SetParent(infoBg.transform, false);
                var nRt = lobby.playerNameText.rectTransform;
                nRt.anchorMin = nRt.anchorMax = new Vector2(0.5f, 0.5f);
                nRt.anchoredPosition = new Vector2(-5f, 13f);
                nRt.sizeDelta = new Vector2(240f, 30f);
                lobby.playerNameText.alignment = TextAnchor.MiddleLeft;
                lobby.playerNameText.fontSize = 21;
                lobby.playerNameText.fontStyle = FontStyle.Bold;
                lobby.playerNameText.color = Color.white;
                var o = lobby.playerNameText.GetComponent<Outline>() ?? lobby.playerNameText.gameObject.AddComponent<Outline>();
                o.effectColor = Color.black; o.effectDistance = new Vector2(1.5f, -1.5f);
            }

            // Level + EXP yellow bar inside PlayerInfoBar
            var lvlBg = CreateImg("LevelBg", infoBg.transform, LoadSprite($"{IconDir}/level_bgr.png"), new Vector2(0f, -18f), new Vector2(218f, 14f), Color.white, false);
            var lvlFill = CreateImg("LevelFill", lvlBg.transform, LoadSprite($"{IconDir}/process_level.png"), Vector2.zero, new Vector2(218f, 14f), Color.white, false);
            lvlFill.type = Image.Type.Filled;
            lvlFill.fillMethod = Image.FillMethod.Horizontal;
            lvlFill.fillAmount = 0.5f;
            lobby.topExpFillImage = lvlFill;

            lobby.topLevelText = CreateTxt("TopLevel", infoBg.transform, "Lv.2", new Vector2(-95f, -11f), new Vector2(70f, 22f), 15, Color.white, TextAnchor.MiddleLeft);
            lobby.topExpText = CreateTxt("TopExp", infoBg.transform, "50/185", new Vector2(68f, -11f), new Vector2(100f, 22f), 14, Color.white, TextAnchor.MiddleRight);

            // 2. Avatar Frame (-580, 304, 96x96) + Hero Portrait + Rank Badge
            var avaFrame = CreateImg("AvatarFrame", parent, LoadSprite($"{IconDir}/Avatar.png"), new Vector2(-580f, 304f), new Vector2(94f, 94f), Color.white, true);
            CreateImg("AvatarBg", avaFrame.transform, LoadSprite($"{IconDir}/bgr_ava.png"), Vector2.zero, new Vector2(78f, 78f), Color.white, true);
            lobby.avatarPortraitImage = CreateImg("HeroPortrait", avaFrame.transform, null, Vector2.zero, new Vector2(72f, 72f), Color.white, true);
            if (lobby.rankBadgeImage != null)
            {
                lobby.rankBadgeImage.transform.SetParent(avaFrame.transform, false);
                lobby.rankBadgeImage.rectTransform.anchoredPosition = new Vector2(34f, -32f);
                lobby.rankBadgeImage.rectTransform.sizeDelta = new Vector2(40f, 40f);
                lobby.rankBadgeImage.gameObject.SetActive(true);
            }

            // 3. Purple Trophy Ribbon (-194, 304)
            var ribGo = new GameObject("TrophyRibbon");
            ribGo.transform.SetParent(parent, false);
            var ribRt = ribGo.AddComponent<RectTransform>();
            ribRt.anchoredPosition = new Vector2(-194f, 304f);
            ribRt.sizeDelta = new Vector2(68f, 74f);
            var ribImg = ribGo.AddComponent<Image>();
            ribImg.sprite = slicedBg; ribImg.type = Image.Type.Sliced;
            ribImg.color = new Color(0.54f, 0.25f, 0.78f, 0.96f);
            var ribBtn = ribGo.AddComponent<Button>(); ribBtn.targetGraphic = ribImg;
            lobby.rankTopButton = ribBtn;
            CreateImg("TrophyIcon", ribGo.transform, LoadSprite($"{CommonIconDir}/trophy.png"), new Vector2(0f, 12f), new Vector2(40f, 40f), Color.white, true);
            lobby.topTrophyText = CreateTxt("TrophyVal", ribGo.transform, "1000", new Vector2(0f, -20f), new Vector2(66f, 22f), 15, Color.white, TextAnchor.MiddleCenter);

            // 4. Three Resource Pills (Energy, Gold, Gem) with green '+' Add_Btn.png
            lobby.topEnergyText = BuildResourcePill(parent, "EnergyPill", new Vector2(-22f, 312f), $"{CommonIconDir}/energy.png", "30/30", slicedBg, null);
            lobby.topGoldText = BuildResourcePill(parent, "GoldPill", new Vector2(215f, 312f), $"{CommonIconDir}/gold.png", "180,000", slicedBg, lobby.shopButton);
            lobby.topGemText = BuildResourcePill(parent, "GemPill", new Vector2(455f, 312f), $"{CommonIconDir}/gem.png", "765", slicedBg, lobby.shopButton);
        }

        private static Text BuildResourcePill(Transform parent, string name, Vector2 pos, string iconPath, string initialText, Sprite slicedBg, Button addTarget)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(188f, 42f);
            var img = go.AddComponent<Image>();
            img.sprite = slicedBg; img.type = Image.Type.Sliced;
            img.color = new Color(0.11f, 0.26f, 0.44f, 0.88f);

            CreateImg("Icon", go.transform, LoadSprite(iconPath), new Vector2(-84f, 0f), new Vector2(46f, 46f), Color.white, true);
            var txt = CreateTxt("Value", go.transform, initialText, new Vector2(-4f, 0f), new Vector2(126f, 32f), 20, Color.white, TextAnchor.MiddleCenter);

            var addImg = CreateImg("AddBtn", go.transform, LoadSprite($"{IconDir}/Add_Btn.png"), new Vector2(84f, 0f), new Vector2(42f, 42f), Color.white, true);
            addImg.raycastTarget = true;
            var addBtn = addImg.gameObject.AddComponent<Button>();
            addBtn.targetGraphic = addImg;
            return txt;
        }

        private static void BuildFiveSpineCards(Transform parent, LobbySceneController lobby)
        {
            // Col 1 (Left tall): THÁM HIỂM -> CampaignPanel
            SetupSpineCard(
                lobby.campaignButton, parent,
                new Vector2(-332f, 22f), new Vector2(290f, 420f),
                "Assets/BoomBaAssets/Spine/ui/thamhiem/skeleton_SkeletonData.asset",
                "Assets/BoomBaAssets/Spine/ui/thamhiem/skeleton_Material.mat",
                "Idle", 1.15f, new Vector2(0f, 0f),
                "THÁM HIỂM", new Vector2(-128f, 178f), 28, null
            );

            // Col 2 Top: TRANG BỊ -> EquipPanel
            SetupSpineCard(
                lobby.equipButton, parent,
                new Vector2(-12f, 142f), new Vector2(310f, 180f),
                "Assets/BoomBaAssets/Spine/ui/trangbi/skeleton_SkeletonData.asset",
                "Assets/BoomBaAssets/Spine/ui/trangbi/skeleton_Material.mat",
                "animation", 1.15f, new Vector2(0f, 0f),
                "TRANG BỊ", new Vector2(-138f, 58f), 27, null
            );

            // Col 2 Bottom: HOẠT ĐỘNG -> WorldBossPanel
            SetupSpineCard(
                lobby.worldBossButton, parent,
                new Vector2(-12f, -72f), new Vector2(310f, 225f),
                "Assets/BoomBaAssets/Spine/ui/hoatdong/skeleton_SkeletonData.asset",
                "Assets/BoomBaAssets/Spine/ui/hoatdong/skeleton_Material.mat",
                "Idle", 1.15f, new Vector2(0f, 0f),
                "HOẠT ĐỘNG", new Vector2(-138f, -80f), 27, null
            );

            // Col 3 Top: ĐẤU TRƯỜNG -> MapSelectPanel
            SetupSpineCard(
                lobby.mapSelectButton, parent,
                new Vector2(318f, 116f), new Vector2(310f, 232f),
                "Assets/BoomBaAssets/Spine/ui/dautruong/skeleton_SkeletonData.asset",
                "Assets/BoomBaAssets/Spine/ui/dautruong/skeleton_Material.mat",
                "Idle", 1.15f, new Vector2(0f, 0f),
                "ĐẤU TRƯỜNG", new Vector2(-138f, 84f), 27, "PvP • 2v2 • Zombie"
            );

            // Col 3 Bottom: LUYỆN TẬP -> EnterBattle (PvP Bot)
            SetupSpineCard(
                lobby.enterBattleButton, parent,
                new Vector2(318f, -102f), new Vector2(310f, 172f),
                "Assets/BoomBaAssets/Spine/ui/luyentap/skeleton_SkeletonData.asset",
                "Assets/BoomBaAssets/Spine/ui/luyentap/skeleton_Material.mat",
                "Idle", 1.15f, new Vector2(0f, 0f),
                "LUYỆN TẬP", new Vector2(-138f, 54f), 27, null
            );
        }

        private static void SetupSpineCard(
            Button btn, Transform parent, Vector2 pos, Vector2 size,
            string skelPath, string matPath, string animName, float scale, Vector2 spineOffset,
            string title, Vector2 titlePos, int fontSize, string subtitle)
        {
            if (btn == null) return;
            btn.transform.SetParent(parent, false);
            btn.gameObject.SetActive(true);

            var rt = btn.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;

            // Subtle rounded hit-area behind Spine artwork (the Spine art already has authentic rounded corners!)
            var bgImg = btn.GetComponent<Image>();
            if (bgImg != null)
            {
                bgImg.sprite = LoadSprite(SliceBgPath);
                bgImg.type = Image.Type.Sliced;
                bgImg.color = new Color(0.95f, 0.98f, 1f, 0.85f);
            }

            // Clear old children except primary Text (we will recreate clean inner container)
            for (int i = btn.transform.childCount - 1; i >= 0; i--)
            {
                var ch = btn.transform.GetChild(i);
                if (ch.GetComponent<Text>() != null && ch.name == "Label") continue;
                Object.DestroyImmediate(ch.gameObject);
            }

            // Inner container (2px inset for crisp rounded border)
            var inner = new GameObject("CardMask");
            inner.transform.SetParent(btn.transform, false);
            var iRt = inner.AddComponent<RectTransform>();
            iRt.anchorMin = Vector2.zero; iRt.anchorMax = Vector2.one;
            iRt.offsetMin = new Vector2(2f, 2f);
            iRt.offsetMax = new Vector2(-2f, -2f);
            var iBg = inner.AddComponent<Image>();
            iBg.sprite = LoadSprite(SliceBgPath);
            iBg.type = Image.Type.Sliced;
            iBg.color = new Color(0.06f, 0.12f, 0.20f, 0.95f);
            iBg.raycastTarget = false;

            var skelAsset = AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>(skelPath);
            var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (skelAsset != null)
            {
                var spGo = new GameObject("SpineUI");
                spGo.transform.SetParent(inner.transform, false);
                var spRt = spGo.AddComponent<RectTransform>();
                spRt.anchoredPosition = spineOffset;
                spRt.localScale = new Vector3(scale, scale, 1f);

                var sg = spGo.AddComponent<SkeletonGraphic>();
                sg.skeletonDataAsset = skelAsset;
                if (mat != null) sg.material = mat;
                sg.initialSkinName = "default";
                sg.startingAnimation = animName;
                sg.startingLoop = true;
                sg.raycastTarget = false;
                sg.Initialize(true);
            }

            // Crisp bold white uppercase title with thick black outline (exact Hinh_1.png style)
            var lbl = btn.GetComponentInChildren<Text>(true);
            if (lbl == null)
                lbl = CreateTxt("Label", btn.transform, title, titlePos, new Vector2(size.x - 24f, 40f), fontSize, Color.white, TextAnchor.MiddleLeft);
            else
            {
                lbl.transform.SetParent(btn.transform, false);
                lbl.transform.SetAsLastSibling();
                lbl.text = title;
                lbl.fontSize = fontSize;
                lbl.fontStyle = FontStyle.Bold;
                lbl.color = Color.white;
                lbl.alignment = TextAnchor.MiddleLeft;
                lbl.horizontalOverflow = HorizontalWrapMode.Overflow;
                var lRt = lbl.rectTransform;
                lRt.anchorMin = lRt.anchorMax = new Vector2(0.5f, 0.5f);
                lRt.pivot = new Vector2(0f, 0.5f);
                lRt.anchoredPosition = titlePos;
                lRt.sizeDelta = new Vector2(size.x - 24f, 40f);
                var o = lbl.GetComponent<Outline>() ?? lbl.gameObject.AddComponent<Outline>();
                o.effectColor = Color.black;
                o.effectDistance = new Vector2(2.2f, -2.2f);
            }
            lbl.rectTransform.pivot = new Vector2(0f, 0.5f);
            lbl.rectTransform.anchoredPosition = titlePos;

            if (!string.IsNullOrEmpty(subtitle))
            {
                var sub = CreateTxt("Subtitle", btn.transform, subtitle, titlePos + new Vector2(2f, -30f), new Vector2(240f, 26f), 16, new Color(1f, 0.38f, 0.22f, 1f), TextAnchor.MiddleLeft);
                sub.rectTransform.pivot = new Vector2(0f, 0.5f);
            }
        }

        private static void BuildLeftAndRightColumns(Transform parent, LobbySceneController lobby)
        {
            // Left Column (x = -575, 4 icons)
            PlaceSideIcon(lobby.vipButton, parent, $"{IconDir}/icon_vip_home.png", new Vector2(-575f, 185f), 64f, "VIP", false);
            PlaceSideIcon(lobby.dailyRewardButton, parent, $"{IconDir}/daily_mission.png", new Vector2(-575f, 78f), 64f, "Điểm danh", true);
            PlaceSideIcon(lobby.slotMachineButton, parent, $"{IconDir}/event.png", new Vector2(-575f, -32f), 64f, "Sự kiện", true);

            // 4th Left icon: Online Nhận quà
            var onlineGo = new GameObject("OnlineRewardBtn");
            onlineGo.transform.SetParent(parent, false);
            onlineGo.AddComponent<RectTransform>();
            onlineGo.AddComponent<Image>();
            var onlineBtn = onlineGo.AddComponent<Button>();
            lobby.onlineRewardButton = onlineBtn;
            PlaceSideIcon(onlineBtn, parent, $"{IconDir}/online_mission.png", new Vector2(-575f, -145f), 64f, "Online\nNhận quà", false);
            lobby.onlineTimerText = CreateTxt("OnlineTimer", onlineBtn.transform, "00:05:00", new Vector2(0f, -66f), new Vector2(96f, 20f), 13, new Color(0.25f, 1f, 0.35f, 1f), TextAnchor.MiddleCenter);

            // Right Column (x = +575, 4 icons)
            var rankGo = new GameObject("RightRankBtn");
            rankGo.transform.SetParent(parent, false);
            rankGo.AddComponent<RectTransform>();
            rankGo.AddComponent<Image>();
            var rankBtn = rankGo.AddComponent<Button>();
            PlaceSideIcon(rankBtn, parent, $"{IconDir}/rank.png", new Vector2(575f, 185f), 64f, "Bảng\nxếp hạng", false);
            // Wire right rank icon to also open WorldBoss/Leaderboard via LobbySceneController.rankTopButton or listener
            if (lobby.rankTopButton == null) lobby.rankTopButton = rankBtn;
            else
            {
                // Keep both working cleanly by attaching a tiny helper or invoking via UnityEvent
                UnityEditor.Events.UnityEventTools.AddPersistentListener(rankBtn.onClick, lobby.OpenWorldBossPanel);
            }

            PlaceSideIcon(lobby.shopButton, parent, $"{IconDir}/shop.png", new Vector2(575f, 78f), 64f, "Cửa hàng", false);
            PlaceSideIcon(lobby.mailButton, parent, $"{IconDir}/clan.png", new Vector2(575f, -32f), 64f, "Hộp thư", false);
            if (lobby.mailRedDot != null)
            {
                lobby.mailRedDot.transform.SetParent(lobby.mailButton.transform, false);
                lobby.mailRedDot.GetComponent<RectTransform>().anchoredPosition = new Vector2(24f, 24f);
            }
            PlaceSideIcon(lobby.missionButton, parent, $"{IconDir}/mission.png", new Vector2(575f, -145f), 64f, "Nhiệm vụ", false);
            if (lobby.missionRedDot != null)
            {
                lobby.missionRedDot.transform.SetParent(lobby.missionButton.transform, false);
                lobby.missionRedDot.GetComponent<RectTransform>().anchoredPosition = new Vector2(24f, 24f);
            }
        }

        private static void BuildBottomDock(Transform parent, LobbySceneController lobby)
        {
            Sprite slicedBg = LoadSprite(SliceBgPath);

            // Left CHAT pill (-335, -285, 550x88)
            var chatBox = CreateImg("BottomChatBox", parent, slicedBg, new Vector2(-335f, -285f), new Vector2(550f, 88f), new Color(0.05f, 0.11f, 0.18f, 0.86f), false);
            chatBox.type = Image.Type.Sliced;
            CreateImg("ChatIcon", chatBox.transform, LoadSprite($"{IconDir}/chat.png"), new Vector2(-232f, 6f), new Vector2(56f, 52f), Color.white, true);
            CreateTxt("ChatLbl", chatBox.transform, "CHAT", new Vector2(-232f, -28f), new Vector2(64f, 20f), 14, Color.white, TextAnchor.MiddleCenter);
            CreateTxt("ChatLine1", chatBox.transform, "<color=#3CFF52>(TG)</color><color=#42C6FF>BoomerVN:</color> Chào mừng tới Boom Bá Online!", new Vector2(36f, 14f), new Vector2(450f, 26f), 16, Color.white, TextAnchor.MiddleLeft);
            CreateTxt("ChatLine2", chatBox.transform, "<color=#FF5B4D>(HT)</color><color=#FFD84D>Hệ thống:</color> Nhập giftcode BOOMBA2026 trong Cài Đặt!", new Vector2(36f, -16f), new Vector2(450f, 26f), 16, Color.white, TextAnchor.MiddleLeft);

            // Right Action Dock pill (+290, -285, 640x88)
            var rightBox = CreateImg("BottomActionBox", parent, slicedBg, new Vector2(290f, -285f), new Vector2(640f, 88f), new Color(0.05f, 0.11f, 0.18f, 0.86f), false);
            rightBox.type = Image.Type.Sliced;

            PlaceSideIcon(lobby.luckyBoxButton, parent, $"{IconDir}/chest.png", new Vector2(55f, -282f), 58f, "Rương báu", false);
            PlaceSideIcon(lobby.luckySpinButton, parent, $"{IconDir}/lucky_spin.png", new Vector2(185f, -282f), 58f, "Quay\nmay mắn", false);
            PlaceSideIcon(lobby.gadgetButton, parent, $"{IconDir}/inventory.png", new Vector2(315f, -282f), 58f, "Túi đồ", false);
            PlaceSideIcon(lobby.upgradeButton, parent, $"{IconDir}/upgrade_bomb.png", new Vector2(445f, -282f), 58f, "Nâng cấp", false);

            // Big green round menu_btn at bottom-right corner (+568, -285, 92x92) with red '!' badge
            var menuGo = new GameObject("MenuToggleBtn");
            menuGo.transform.SetParent(parent, false);
            var mRt = menuGo.AddComponent<RectTransform>();
            mRt.anchoredPosition = new Vector2(568f, -285f);
            mRt.sizeDelta = new Vector2(92f, 92f);
            var mImg = menuGo.AddComponent<Image>();
            mImg.sprite = LoadSprite($"{IconDir}/menu_btn.png");
            mImg.preserveAspect = true;
            var mBtn = menuGo.AddComponent<Button>(); mBtn.targetGraphic = mImg;
            lobby.menuToggleButton = mBtn;
            CreateRedExclamationBadge(menuGo.transform, new Vector2(32f, 32f));
        }

        private static void BuildExtraMenuDrawer(Transform canvas, LobbySceneController lobby)
        {
            var old = canvas.Find("ExtraMenuDrawer");
            if (old != null) Object.DestroyImmediate(old.gameObject);

            Sprite slicedBg = LoadSprite(SliceBgPath);
            var drawer = CreateImg("ExtraMenuDrawer", canvas, slicedBg, new Vector2(430f, -182f), new Vector2(380f, 92f), new Color(0.06f, 0.14f, 0.24f, 0.96f), false);
            drawer.type = Image.Type.Sliced;
            drawer.raycastTarget = true;
            lobby.extraMenuDrawer = drawer.gameObject;

            PlaceSideIcon(lobby.settingsButton, drawer.transform, $"{IconDir}/setting.png", new Vector2(-144f, 6f), 46f, "Cài Đặt", false);
            PlaceSideIcon(lobby.craftButton, drawer.transform, $"{IconDir}/icon_graft.png", new Vector2(-72f, 6f), 46f, "Chế Tạo", false);
            PlaceSideIcon(lobby.cosmeticButton, drawer.transform, $"{IconDir}/upgrade_bomb.png", new Vector2(0f, 6f), 46f, "Thời Trang", false);
            PlaceSideIcon(lobby.petFoodButton, drawer.transform, $"{IconDir}/online_mission.png", new Vector2(72f, 6f), 46f, "Pet Ăn", false);
            if (lobby.backToLoginButton != null)
                PlaceSideIcon(lobby.backToLoginButton, drawer.transform, $"{IconDir}/setting.png", new Vector2(144f, 6f), 46f, "Đăng Xuất", false);

            drawer.gameObject.SetActive(false);
        }

        private static void PlaceSideIcon(Button btn, Transform parent, string spritePath, Vector2 pos, float size, string label, bool showRedBadge)
        {
            if (btn == null) return;
            btn.transform.SetParent(parent, false);
            btn.gameObject.SetActive(true);
            var rt = btn.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(size + 8f, size + 8f);

            var oldSpine = btn.transform.Find("SpineUI");
            if (oldSpine != null) Object.DestroyImmediate(oldSpine.gameObject);
            var oldBadge = btn.transform.Find("RedExcl");
            if (oldBadge != null) Object.DestroyImmediate(oldBadge.gameObject);

            var img = btn.GetComponent<Image>();
            Sprite sp = LoadSprite(spritePath);
            if (img != null && sp != null)
            {
                img.sprite = sp;
                img.type = Image.Type.Simple;
                img.preserveAspect = true;
                img.color = Color.white;
            }

            var txt = btn.GetComponentInChildren<Text>(true);
            if (txt == null)
                txt = CreateTxt("Label", btn.transform, label, new Vector2(0f, -(size * 0.5f + 6f)), new Vector2(size + 36f, 34f), 14, Color.white, TextAnchor.MiddleCenter);
            else
            {
                txt.text = label;
                txt.fontSize = 14;
                txt.fontStyle = FontStyle.Bold;
                txt.color = Color.white;
                txt.alignment = TextAnchor.MiddleCenter;
                txt.horizontalOverflow = HorizontalWrapMode.Overflow;
                txt.verticalOverflow = VerticalWrapMode.Overflow;
                txt.rectTransform.anchoredPosition = new Vector2(0f, -(size * 0.5f + 6f));
                txt.rectTransform.sizeDelta = new Vector2(size + 36f, 34f);
                var o = txt.GetComponent<Outline>() ?? txt.gameObject.AddComponent<Outline>();
                o.effectColor = Color.black; o.effectDistance = new Vector2(1.5f, -1.5f);
            }

            if (showRedBadge)
                CreateRedExclamationBadge(btn.transform, new Vector2(size * 0.38f, size * 0.36f));
        }

        private static void CreateRedExclamationBadge(Transform parent, Vector2 pos)
        {
            var go = new GameObject("RedExcl");
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(22f, 22f);
            var img = go.AddComponent<Image>();
            img.color = new Color(0.92f, 0.15f, 0.15f, 1f);
            img.raycastTarget = false;
            CreateTxt("Bang", go.transform, "!", Vector2.zero, new Vector2(20f, 20f), 15, Color.white, TextAnchor.MiddleCenter);
        }

        private static Image CreateImg(string name, Transform parent, Sprite sp, Vector2 pos, Vector2 size, Color color, bool preserveAspect)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var img = go.AddComponent<Image>();
            img.sprite = sp;
            img.color = color;
            img.preserveAspect = preserveAspect;
            img.raycastTarget = false;
            return img;
        }

        private static Text CreateTxt(string name, Transform parent, string text, Vector2 pos, Vector2 size, int fontSize, Color color, TextAnchor align)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var t = go.AddComponent<Text>();
            t.text = text;
            t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            t.fontSize = fontSize;
            t.fontStyle = FontStyle.Bold;
            t.alignment = align;
            t.color = color;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            var o = go.AddComponent<Outline>();
            o.effectColor = Color.black;
            o.effectDistance = new Vector2(1.5f, -1.5f);
            return t;
        }

        private static Sprite LoadSprite(string path) => AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
}
#endif
