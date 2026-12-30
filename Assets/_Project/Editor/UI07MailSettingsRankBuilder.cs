#if UNITY_EDITOR
using BoomBa.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.Editor
{
    public static class UI07MailSettingsRankBuilder
    {
        private const string LobbyScenePath = "Assets/_Project/Scenes/LobbyScene.unity";
        private const string UiRoot = "Assets/BoomBaAssets/UI_Original";

        [MenuItem("BoomBa/UI_07/Build Mail, Setting, Giftcode & RankTop")]
        public static void BuildAll()
        {
            PrepareSprites();

            var scene = EditorSceneManager.OpenScene(LobbyScenePath, OpenSceneMode.Single);
            var lobby = Object.FindFirstObjectByType<LobbySceneController>();
            var canvas = Object.FindFirstObjectByType<Canvas>();
            if (lobby == null || canvas == null) return;

            BuildMailPopup(canvas.transform, lobby);
            BuildPopupSettingAndGiftcode(canvas.transform, lobby);
            BuildRankTopAndDetail(canvas.transform, lobby);

            // Re-wire RightRankBtn if present on Hinh1_HomeGroup to open RankTop
            if (lobby.hinh1HomeGroup != null)
            {
                var rightRank = lobby.hinh1HomeGroup.transform.Find("RightRankBtn");
                if (rightRank != null)
                {
                    var rb = rightRank.GetComponent<Button>();
                    if (rb != null)
                    {
                        for (int i = rb.onClick.GetPersistentEventCount() - 1; i >= 0; i--)
                            UnityEditor.Events.UnityEventTools.RemovePersistentListener(rb.onClick, i);
                        UnityEditor.Events.UnityEventTools.AddPersistentListener(rb.onClick, lobby.OpenRankTopPanel);
                    }
                }
            }

            EditorUtility.SetDirty(lobby);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, LobbyScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[UI_07] Built MailPopup, PopupSetting (+PopupGiftCode) & RankTop (+PopupRankDetail)!");
        }

        private static void PrepareSprites()
        {
            EnsureNineSlice($"{UiRoot}/common/background/bgr_round_1.png", new Vector4(24, 24, 24, 24));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_round_7.png", new Vector4(24, 24, 24, 24));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_content_1.png", new Vector4(20, 20, 20, 20));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_content_2.png", new Vector4(20, 20, 20, 20));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_content_10.png", new Vector4(20, 20, 20, 20));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_content_13.png", new Vector4(16, 16, 16, 16));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_content_22.png", new Vector4(20, 20, 20, 20));
            EnsureNineSlice($"{UiRoot}/common/button/btn_type1_1.png", new Vector4(16, 16, 16, 16));
            EnsureNineSlice($"{UiRoot}/common/button/btn_type1_3.png", new Vector4(16, 16, 16, 16));

            string[] singles =
            {
                $"{UiRoot}/mail/line.png", $"{UiRoot}/common/other/Ellipse.png",
                $"{UiRoot}/setting/title.png", $"{UiRoot}/setting/nen_on.png",
                $"{UiRoot}/setting/hieu_ung_on.png", $"{UiRoot}/setting/dp_on.png",
                $"{UiRoot}/setting/joy_on.png", $"{UiRoot}/setting/bgr_round.png",
                $"{UiRoot}/setting/Shape-5-copy-2.png", $"{UiRoot}/equipscene/info_symbol.png",
                $"{UiRoot}/common/titlerankname/Rank_Title.png"
            };
            foreach (var s in singles) EnsureSingleSprite(s);
        }

        // ==================== 1. MAIL POPUP (1080x570, 2 COLUMNS + mail/line.png) ====================
        private static void BuildMailPopup(Transform canvas, LobbySceneController lobby)
        {
            if (lobby.mailPanel != null) Object.DestroyImmediate(lobby.mailPanel.gameObject);
            var old = canvas.Find("MailPopup");
            if (old != null) Object.DestroyImmediate(old.gameObject);

            var root = CreateFullscreenRoot("MailPopup", canvas, new Color(0f, 0f, 0f, 0.55f));
            var ctrl = root.AddComponent<MailPanelController>();
            ctrl.getGoldClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/GetGold.ogg");

            var holder = CreateScaledHolder(root.transform, 1.06f, 1.05f);
            var bgr = CreateSliced("Bgr", holder.transform, LoadSprite($"{UiRoot}/common/background/bgr_round_1.png"), Color.white, Vector2.zero, new Vector2(1080f, 570f));
            var content = CreateSliced("bgr_content", bgr.transform, LoadSprite($"{UiRoot}/common/background/bgr_content_1.png"), new Color(0.957f, 0.925f, 0.878f, 1f), new Vector2(0f, -10f), new Vector2(1040f, 520f));

            // Vertical divider line (mail/line.png at x=-262)
            CreateImg("DividerLine", content.transform, LoadSprite($"{UiRoot}/mail/line.png"), new Vector2(-262f, 0f), new Vector2(4f, 480f), false);

            // Left Inbox List (5 mail rows)
            Sprite rowSp = LoadSprite($"{UiRoot}/common/background/bgr_content_2.png");
            ctrl.mailRowButtons = new Button[5];
            ctrl.mailRowTexts = new Text[5];
            for (int i = 0; i < 5; i++)
            {
                var rb = CreateBtn($"MailRow_{i}", content.transform, rowSp, $"Thư {i + 1}", new Vector2(-390f, 190f - i * 86f), new Vector2(228f, 74f), 17, new Color(0.25f, 0.18f, 0.12f, 1f), false);
                rb.GetComponent<Image>().type = Image.Type.Sliced;
                ctrl.mailRowButtons[i] = rb;
                ctrl.mailRowTexts[i] = rb.GetComponentInChildren<Text>();
            }

            // Right PanelContent (740x480)
            var rightBg = CreateSliced("PanelContent", content.transform, rowSp, new Color(1f, 1f, 1f, 0.52f), new Vector2(128f, 0f), new Vector2(740f, 480f));
            CreateTxt("TitleLbl", rightBg.transform, "HỘP THƯ", new Vector2(-240f, 206f), new Vector2(200f, 34f), 22, new Color(0.39f, 0.39f, 0.39f, 1f), TextAnchor.MiddleLeft, false);

            var bodyScroll = CreateSliced("BodyBox", rightBg.transform, rowSp, new Color(1f, 1f, 1f, 0.45f), new Vector2(0f, 42f), new Vector2(690f, 260f));
            ctrl.selectedMailBodyText = CreateTxt("Value_Content", bodyScroll.transform, "", Vector2.zero, new Vector2(650f, 230f), 21, Color.black, TextAnchor.UpperLeft, false);

            // Bottom RewardLayout + Receive Button (btn_type1_1.png)
            var rewBar = CreateSliced("RewardLayout", rightBg.transform, rowSp, new Color(0.92f, 0.85f, 0.74f, 0.75f), new Vector2(0f, -162f), new Vector2(690f, 114f));
            CreateImg("GoldIco", rewBar.transform, LoadSprite($"{UiRoot}/common/icon/gold.png"), new Vector2(-272f, 0f), new Vector2(56f, 56f), true);
            CreateImg("GemIco", rewBar.transform, LoadSprite($"{UiRoot}/common/icon/gem.png"), new Vector2(-192f, 0f), new Vector2(52f, 52f), true);
            CreateTxt("GiftNote", rewBar.transform, "Quà đính kèm trong thư", new Vector2(-20f, 0f), new Vector2(260f, 36f), 18, new Color(0.32f, 0.24f, 0.16f, 1f), TextAnchor.MiddleLeft, false);
            ctrl.claimSelectedButton = CreateBtn("Receive", rewBar.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_1.png"), "Nhận", new Vector2(248f, 0f), new Vector2(150f, 64f), 23, Color.white, true);

            ctrl.closeButton = CreateBtn("Close_Btn", bgr.transform, LoadSprite($"{UiRoot}/common/button/btn_close_1.png"), "", new Vector2(526f, 272f), new Vector2(64f, 66f), 18, Color.white, false);

            root.transform.SetAsLastSibling();
            root.SetActive(false);
            lobby.mailPanel = ctrl;
        }

        // ==================== 2. POPUP SETTING (814x437) & POPUP GIFTCODE (460x334) ====================
        private static void BuildPopupSettingAndGiftcode(Transform canvas, LobbySceneController lobby)
        {
            if (lobby.settingsPanel != null) Object.DestroyImmediate(lobby.settingsPanel.gameObject);
            var old = canvas.Find("PopupSetting");
            if (old != null) Object.DestroyImmediate(old.gameObject);

            var root = CreateFullscreenRoot("PopupSetting", canvas, new Color(0f, 0f, 0f, 0.62f));
            var ctrl = root.AddComponent<SettingsPopupController>();
            ctrl.getGoldClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/GetGold.ogg");

            var holder = CreateScaledHolder(root.transform, 1.12f, 1.12f);
            var content = CreateSliced("Content", holder.transform, LoadSprite($"{UiRoot}/common/background/bgr_round_1.png"), Color.white, Vector2.zero, new Vector2(820f, 444f));
            var bgr = CreateSliced("bgr", content.transform, LoadSprite($"{UiRoot}/common/background/bgr_content_1.png"), new Color(0.957f, 0.925f, 0.878f, 1f), Vector2.zero, new Vector2(786f, 410f));

            Color brownLbl = new Color(0.424f, 0.341f, 0.239f, 1f);
            Sprite box10 = LoadSprite($"{UiRoot}/common/background/bgr_content_10.png");
            Sprite titleRib = LoadSprite($"{UiRoot}/setting/title.png");
            Sprite ellipse = LoadSprite($"{UiRoot}/common/other/Ellipse.png");

            // Top-Left PanelSound (480x178)
            var soundPanel = CreateSliced("PanelSound", bgr.transform, box10, Color.white, new Vector2(-132f, 98f), new Vector2(486f, 180f));
            var sRib = CreateImg("TitleRib", soundPanel.transform, titleRib, new Vector2(-142f, 70f), new Vector2(180f, 38f), false);
            CreateTxt("Lbl", sRib.transform, "Âm thanh", Vector2.zero, new Vector2(160f, 28f), 18, Color.white, TextAnchor.MiddleCenter, true);

            ctrl.musicToggleButton = CreateRoundSettingBtn("Music", soundPanel.transform, ellipse, LoadSprite($"{UiRoot}/setting/nen_on.png"), "Nhạc nền", new Vector2(-110f, -6f), brownLbl);
            ctrl.sfxToggleButton = CreateRoundSettingBtn("Effect", soundPanel.transform, ellipse, LoadSprite($"{UiRoot}/setting/hieu_ung_on.png"), "Hiệu ứng", new Vector2(88f, -6f), brownLbl);

            // Bottom-Left PanelControl (480x178, 4 round buttons)
            var ctrlPanel = CreateSliced("PanelControl", bgr.transform, box10, Color.white, new Vector2(-132f, -96f), new Vector2(486f, 180f));
            var cRib = CreateImg("TitleRib", ctrlPanel.transform, titleRib, new Vector2(-142f, 70f), new Vector2(180f, 38f), false);
            CreateTxt("Lbl", cRib.transform, "Điều khiển", Vector2.zero, new Vector2(160f, 28f), 18, Color.white, TextAnchor.MiddleCenter, true);

            string[] ctrlNames = { "D-Pad", "Joy Move", "Joy Fix 1", "Joy Fix 2" };
            string[] ctrlIcons = { $"{UiRoot}/setting/dp_on.png", $"{UiRoot}/setting/joy_on.png", $"{UiRoot}/setting/joy_on.png", $"{UiRoot}/setting/joy_on.png" };
            ctrl.controlModeButtons = new Button[4];
            for (int i = 0; i < 4; i++)
                ctrl.controlModeButtons[i] = CreateRoundSettingBtn($"Ctrl_{i}", ctrlPanel.transform, ellipse, LoadSprite(ctrlIcons[i]), ctrlNames[i], new Vector2(-176f + i * 116f, -6f), brownLbl);

            // Right PanelOther (256x374)
            var otherPanel = CreateSliced("PanelOther", bgr.transform, box10, Color.white, new Vector2(252f, 0f), new Vector2(256f, 374f));
            CreateTxt("NameLbl", otherPanel.transform, "Hiện tên nhân vật", new Vector2(0f, 142f), new Vector2(220f, 28f), 18, brownLbl, TextAnchor.MiddleCenter, false);

            // DisplayName Slider Switch (setting/bgr_round.png + Shape-5-copy-2.png)
            var swBtn = CreateBtn("DisplayNameSwitch", otherPanel.transform, LoadSprite($"{UiRoot}/setting/bgr_round.png"), "", new Vector2(0f, 96f), new Vector2(226f, 46f), 18, Color.white, false);
            var knob = CreateImg("Knob", swBtn.transform, LoadSprite($"{UiRoot}/setting/Shape-5-copy-2.png"), new Vector2(-56f, 0f), new Vector2(112f, 46f), false);
            CreateTxt("OnOff", swBtn.transform, "Bật       Tắt", Vector2.zero, new Vector2(210f, 32f), 20, Color.white, TextAnchor.MiddleCenter, true);
            ctrl.displayNameButton = swBtn;
            ctrl.displayNameKnob = knob.rectTransform;

            ctrl.openGiftcodeButton = CreateBtn("OpenGiftcode", otherPanel.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_4.png"), "Giftcode", new Vector2(0f, 16f), new Vector2(208f, 52f), 21, Color.white, true);
            ctrl.closeButton = CreateBtn("ButtonPlay", otherPanel.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_1.png"), "Tiếp tục", new Vector2(0f, -54f), new Vector2(208f, 54f), 22, Color.white, true);
            ctrl.logoutButton = CreateBtn("ButtonQuit", otherPanel.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_3.png"), "Đăng xuất", new Vector2(0f, -124f), new Vector2(208f, 54f), 22, Color.white, true);

            // Sub-Popup: PopupGiftCode (460x334)
            var gcRoot = CreateSliced("PopupGiftCode", holder.transform, LoadSprite($"{UiRoot}/common/background/bgr_round_1.png"), Color.white, Vector2.zero, new Vector2(460f, 334f));
            CreateTxt("GcTitle", gcRoot.transform, "QUÀ TẶNG (GIFTCODE)", new Vector2(0f, 134f), new Vector2(360f, 34f), 23, Color.yellow, TextAnchor.MiddleCenter, true);
            var gcInner = CreateSliced("GcPanel", gcRoot.transform, LoadSprite($"{UiRoot}/common/background/bgr_content_1.png"), new Color(0.957f, 0.925f, 0.878f, 1f), new Vector2(0f, -16f), new Vector2(424f, 252f));

            var inGo = CreateSliced("GiftInput", gcInner.transform, LoadSprite($"{UiRoot}/common/background/bgr_content_13.png"), Color.white, new Vector2(0f, 42f), new Vector2(350f, 66f));
            var inp = inGo.AddComponent<InputField>();
            var ph = CreateTxt("Placeholder", inGo.transform, "Nhập mã (BOOMBA2026)...", Vector2.zero, new Vector2(320f, 44f), 19, new Color(0.25f, 0.25f, 0.25f, 0.7f), TextAnchor.MiddleCenter, false);
            var it = CreateTxt("Text", inGo.transform, "", Vector2.zero, new Vector2(320f, 44f), 21, Color.black, TextAnchor.MiddleCenter, false);
            inp.placeholder = ph; inp.textComponent = it;
            ctrl.giftcodeInput = inp;

            ctrl.feedbackText = CreateTxt("Feedback", gcInner.transform, "", new Vector2(0f, -12f), new Vector2(390f, 28f), 15, new Color(0.1f, 0.55f, 0.1f, 1f), TextAnchor.MiddleCenter, false);
            ctrl.redeemCodeButton = CreateBtn("SendCode", gcInner.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_1.png"), "Gửi", new Vector2(0f, -72f), new Vector2(198f, 68f), 24, Color.white, true);
            ctrl.giftcodeCloseButton = CreateBtn("CloseGc", gcRoot.transform, LoadSprite($"{UiRoot}/common/button/btn_close_1.png"), "", new Vector2(214f, 152f), new Vector2(60f, 62f), 18, Color.white, false);
            gcRoot.SetActive(false);
            ctrl.giftcodePopupRoot = gcRoot;

            root.transform.SetAsLastSibling();
            root.SetActive(false);
            lobby.settingsPanel = ctrl;
        }

        private static Button CreateRoundSettingBtn(string name, Transform parent, Sprite ellipse, Sprite icon, string label, Vector2 pos, Color labelColor)
        {
            var ring = CreateImg($"{name}_Ring", parent, ellipse, pos, new Vector2(88f, 88f), true);
            var btn = CreateBtn(name, ring.transform, icon, "", Vector2.zero, new Vector2(68f, 68f), 14, Color.white, false);
            CreateTxt("Lbl", ring.transform, label, new Vector2(0f, -54f), new Vector2(114f, 24f), 15, labelColor, TextAnchor.MiddleCenter, false);
            return btn;
        }

        // ==================== 3. RANK TOP (920x620) & POPUP RANK DETAIL (1080x550) ====================
        private static void BuildRankTopAndDetail(Transform canvas, LobbySceneController lobby)
        {
            if (lobby.rankTopPanel != null) Object.DestroyImmediate(lobby.rankTopPanel.gameObject);
            var old = canvas.Find("RankTop");
            if (old != null) Object.DestroyImmediate(old.gameObject);

            var root = CreateFullscreenRoot("RankTop", canvas, new Color(0f, 0f, 0f, 0.65f));
            var ctrl = root.AddComponent<RankTopPanelController>();

            var holder = CreateScaledHolder(root.transform, 1.06f, 1.05f);
            var panel = CreateSliced("Panel", holder.transform, LoadSprite($"{UiRoot}/common/background/bgr_round_7.png"), Color.white, Vector2.zero, new Vector2(920f, 600f));
            CreateTxt("RankTitle", panel.transform, "BẢNG XẾP HẠNG MÙA GIẢI", new Vector2(0f, 262f), new Vector2(560f, 40f), 28, new Color(1f, 0.81f, 0f, 1f), TextAnchor.MiddleCenter, true);

            // Inner Table: Child (bgr_content_22.png)
            var child = CreateSliced("Child", panel.transform, LoadSprite($"{UiRoot}/common/background/bgr_content_22.png"), Color.white, new Vector2(0f, -24f), new Vector2(868f, 512f));
            Color brown = new Color(0.341f, 0.227f, 0.137f, 1f);

            // 3-Column Header: Hạng | Nhân vật | Cúp
            CreateTxt("HdrRank", child.transform, "Hạng", new Vector2(-315f, 224f), new Vector2(180f, 34f), 22, brown, TextAnchor.MiddleCenter, false);
            CreateTxt("HdrName", child.transform, "Nhân vật", new Vector2(-20f, 224f), new Vector2(360f, 34f), 22, brown, TextAnchor.MiddleCenter, false);
            CreateTxt("HdrCup", child.transform, "Cúp", new Vector2(290f, 224f), new Vector2(210f, 34f), 22, brown, TextAnchor.MiddleCenter, false);

            // 7 Rows
            Sprite rowBg = LoadSprite($"{UiRoot}/common/background/bgr_content_2.png");
            ctrl.rowRankTexts = new Text[7];
            ctrl.rowNameTexts = new Text[7];
            ctrl.rowTrophyTexts = new Text[7];
            for (int i = 0; i < 7; i++)
            {
                var row = CreateSliced($"Row_{i}", child.transform, rowBg, i == 6 ? new Color(1f, 0.94f, 0.65f, 0.95f) : new Color(1f, 1f, 1f, 0.65f), new Vector2(0f, 172f - i * 48f), new Vector2(820f, 42f));
                ctrl.rowRankTexts[i] = CreateTxt("R", row.transform, $"#{i + 1}", new Vector2(-315f, 0f), new Vector2(140f, 30f), 20, brown, TextAnchor.MiddleCenter, false);
                ctrl.rowNameTexts[i] = CreateTxt("N", row.transform, "Boomer", new Vector2(-20f, 0f), new Vector2(350f, 30f), 20, brown, TextAnchor.MiddleCenter, false);
                CreateImg("CupIco", row.transform, LoadSprite($"{UiRoot}/common/icon/trophy.png"), new Vector2(225f, 0f), new Vector2(30f, 30f), true);
                ctrl.rowTrophyTexts[i] = CreateTxt("T", row.transform, "1000", new Vector2(305f, 0f), new Vector2(130f, 30f), 20, brown, TextAnchor.MiddleCenter, false);
            }

            // Bottom Me Bar (height=86)
            var meBar = CreateSliced("MeBar", child.transform, rowBg, new Color(0.95f, 0.88f, 0.72f, 0.95f), new Vector2(0f, -196f), new Vector2(830f, 84f));
            ctrl.myRankText = CreateTxt("MeTxt", meBar.transform, "Bạn: #7 • Đồng • 1000 Cúp", new Vector2(-190f, 14f), new Vector2(420f, 30f), 19, brown, TextAnchor.MiddleLeft, false);
            CreateTxt("SeasonLbl", meBar.transform, "Kết thúc mùa:", new Vector2(-285f, -18f), new Vector2(150f, 26f), 17, brown, TextAnchor.MiddleLeft, false);
            ctrl.seasonTimerText = CreateTxt("SeasonTime", meBar.transform, "14 ngày 08:45:12", new Vector2(-95f, -18f), new Vector2(210f, 26f), 18, Color.red, TextAnchor.MiddleLeft, false);
            ctrl.helpDetailButton = CreateBtn("Help", meBar.transform, LoadSprite($"{UiRoot}/equipscene/info_symbol.png"), "", new Vector2(365f, 0f), new Vector2(56f, 56f), 16, Color.white, false);

            ctrl.closeButton = CreateBtn("Close", panel.transform, LoadSprite($"{UiRoot}/common/button/btn_close_1.png"), "", new Vector2(448f, 286f), new Vector2(65f, 65f), 18, Color.white, false);

            // Sub-Popup: PopupRankDetail (1040x520)
            var detRoot = CreateSliced("PopupRankDetail", holder.transform, LoadSprite($"{UiRoot}/common/background/bgr_round_1.png"), Color.white, Vector2.zero, new Vector2(1020f, 520f));
            CreateImg("RankTitleSp", detRoot.transform, LoadSprite($"{UiRoot}/common/titlerankname/Rank_Title.png"), new Vector2(0f, 224f), new Vector2(240f, 52f), true);
            CreateTxt("DetTitle", detRoot.transform, "BẬC XẾP HẠNG", new Vector2(0f, 224f), new Vector2(320f, 40f), 26, new Color(1f, 0.808f, 0f, 1f), TextAnchor.MiddleCenter, true);
            var detInner = CreateSliced("DetInner", detRoot.transform, LoadSprite($"{UiRoot}/common/background/bgr_content_1.png"), new Color(0.957f, 0.925f, 0.878f, 1f), new Vector2(0f, -20f), new Vector2(972f, 424f));
            CreateTxt("RankTiers", detInner.transform,
                "• Tập Sự (0 – 999 Cúp): Quà mùa +10,000 Gold\n" +
                "• Đồng (1,000 – 1,499 Cúp): Quà mùa +25,000 Gold, +20 Gem\n" +
                "• Bạc (1,500 – 2,199 Cúp): Quà mùa +50,000 Gold, +50 Gem\n" +
                "• Vàng (2,200 – 2,999 Cúp): Quà mùa +100,000 Gold, +100 Gem\n" +
                "• Kim Cương & Cao Thủ (3,000+ Cúp): Quà mùa +250,000 Gold, +300 Gem",
                Vector2.zero, new Vector2(880f, 340f), 21, brown, TextAnchor.MiddleLeft, false);
            ctrl.rankDetailCloseButton = CreateBtn("CloseDet", detRoot.transform, LoadSprite($"{UiRoot}/common/button/btn_close_1.png"), "", new Vector2(492f, 244f), new Vector2(64f, 66f), 18, Color.white, false);
            detRoot.SetActive(false);
            ctrl.rankDetailPopupRoot = detRoot;

            root.transform.SetAsLastSibling();
            root.SetActive(false);
            lobby.rankTopPanel = ctrl;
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
