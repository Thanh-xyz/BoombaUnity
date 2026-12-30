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
    public static class UI08SelectCharRoomEndgameBuilder
    {
        private const string LoginScenePath = "Assets/_Project/Scenes/LoginScene.unity";
        private const string BattleScenePath = "Assets/_Project/Scenes/BattleScene.unity";
        private const string UiRoot = "Assets/BoomBaAssets/UI_Original";

        [MenuItem("BoomBa/UI_08/Build SelectChar, RoomSlot & EndGame")]
        public static void BuildAll()
        {
            PrepareSprites();
            BuildSelectCharacterInLogin();
            BuildAuthenticEndGameInBattle();

            EditorSceneManager.OpenScene(LoginScenePath, OpenSceneMode.Single);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[UI_08] Built PopupSelectCharacter (LoginScene) and PopupEndGame (BattleScene) exact YAML layouts!");
        }

        private static void PrepareSprites()
        {
            EnsureNineSlice($"{UiRoot}/common/background/bgr_round_1.png", new Vector4(24, 24, 24, 24));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_content_1.png", new Vector4(20, 20, 20, 20));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_content_2.png", new Vector4(20, 20, 20, 20));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_content_15.png", new Vector4(18, 18, 18, 18));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_content_16.png", new Vector4(24, 24, 24, 24));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_content_20.png", new Vector4(18, 18, 18, 18));
            EnsureNineSlice($"{UiRoot}/equipscene/bgr_label.png", new Vector4(14, 10, 14, 10));
            EnsureNineSlice($"{UiRoot}/loginscene/btn_1.png", new Vector4(18, 14, 18, 14));

            string[] singles =
            {
                $"{UiRoot}/selectcharacter/bgr-select-char.png", $"{UiRoot}/selectcharacter/boy.png",
                $"{UiRoot}/selectcharacter/girl.png", $"{UiRoot}/selectcharacter/active1.png",
                $"{UiRoot}/selectcharacter/active2.png", $"{UiRoot}/common/progress/progress_bar.png",
                $"{UiRoot}/common/progress/progress_bar1.png", $"{UiRoot}/common/progress/progress_bar2.png",
                $"{UiRoot}/common/progress/progress_bar3.png", $"{UiRoot}/common/icon/exp.png",
                $"{UiRoot}/common/icon/trophy.png", $"{UiRoot}/common/button/Add_btn_2.png",
                $"{UiRoot}/common/button/report.png", $"{UiRoot}/gamescene/event_2.png",
                $"{UiRoot}/useravatar/ico_avatar_0.png", $"{UiRoot}/rank/rank_2.png",
                $"{UiRoot}/avataricon/avatar_border.png"
            };
            foreach (var s in singles) EnsureSingleSprite(s);
        }

        // ==================== 1. POPUP SELECT CHARACTER (800x575 in LoginScene) ====================
        private static void BuildSelectCharacterInLogin()
        {
            var scene = EditorSceneManager.OpenScene(LoginScenePath, OpenSceneMode.Single);
            var login = Object.FindFirstObjectByType<LoginSceneController>();
            var canvas = Object.FindFirstObjectByType<Canvas>();
            if (login == null || canvas == null) return;

            if (login.selectCharPopup != null) Object.DestroyImmediate(login.selectCharPopup);
            var old = canvas.transform.Find("PopupSelectCharacter");
            if (old != null) Object.DestroyImmediate(old.gameObject);

            var root = new GameObject("PopupSelectCharacter");
            root.transform.SetParent(canvas.transform, false);
            var rRt = root.AddComponent<RectTransform>();
            rRt.anchorMin = Vector2.zero; rRt.anchorMax = Vector2.one;
            rRt.offsetMin = Vector2.zero; rRt.offsetMax = Vector2.zero;
            root.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.56f);

            var content = CreateSliced("Content", root.transform, LoadSprite($"{UiRoot}/common/background/bgr_round_1.png"), Color.white, Vector2.zero, new Vector2(820f, 580f));
            CreateTxt("Title", content.transform, "Chọn Nhân Vật", new Vector2(0f, 250f), new Vector2(460f, 46f), 34, new Color(0.992f, 0.718f, 0f, 1f), TextAnchor.MiddleCenter, true);
            var panel = CreateSliced("Panel", content.transform, LoadSprite($"{UiRoot}/common/background/bgr_content_1.png"), new Color(0.957f, 0.925f, 0.878f, 1f), new Vector2(0f, -24f), new Vector2(780f, 488f));

            // Left Column: Detail (309x445, selectcharacter/bgr-select-char.png)
            var detail = CreateImg("Detail", panel.transform, LoadSprite($"{UiRoot}/selectcharacter/bgr-select-char.png"), new Vector2(-202f, 0f), new Vector2(316f, 452f), false);

            // Live Spine Hero Preview inside Detail
            var spGo = new GameObject("SpineHero");
            spGo.transform.SetParent(detail.transform, false);
            var spRt = spGo.AddComponent<RectTransform>();
            spRt.anchoredPosition = new Vector2(0f, 40f);
            spRt.localScale = new Vector3(1.35f, 1.35f, 1f);
            var sg = spGo.AddComponent<SkeletonGraphic>();
            sg.raycastTarget = false;
            var girlSkel = AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>("Assets/BoomBaAssets/Spine/hero/1/Player1_SkeletonData.asset");
            var boySkel = AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>("Assets/BoomBaAssets/Spine/hero/21/Player21_SkeletonData.asset");
            if (girlSkel != null)
            {
                sg.skeletonDataAsset = girlSkel;
                if (girlSkel.atlasAssets != null && girlSkel.atlasAssets.Length > 0 && girlSkel.atlasAssets[0].materials.Length > 0)
                    sg.material = girlSkel.atlasAssets[0].materials[0];
                sg.startingAnimation = "Idle_Down";
                sg.startingLoop = true;
                sg.Initialize(true);
            }
            login.previewHeroSpine = sg;
            login.girlSkeletonAsset = girlSkel;
            login.boySkeletonAsset = boySkel;

            // Bottom Stats Box Idx (278x182, bgr_content_2.png) with 3 progress bars (Bomb, Power, Speed)
            var idxBox = CreateSliced("Idx", detail.transform, LoadSprite($"{UiRoot}/common/background/bgr_content_2.png"), Color.white, new Vector2(0f, -124f), new Vector2(284f, 184f));
            BuildStatProgressRow(idxBox.transform, "Bomb", LoadSprite($"{UiRoot}/common/icon/bom.png"), 54f, 0.25f, 0.80f);
            BuildStatProgressRow(idxBox.transform, "Power", LoadSprite($"{UiRoot}/common/icon/power.png"), 12f, 0.20f, 0.72f);
            BuildStatProgressRow(idxBox.transform, "Speed", LoadSprite($"{UiRoot}/common/icon/speed.png"), -30f, 0.42f, 0.88f);

            // Legend row: Mặc định (active2) + Tối đa (active1)
            CreateTxt("DefLbl", idxBox.transform, "Mặc định", new Vector2(-82f, -68f), new Vector2(90f, 22f), 14, new Color(0.25f, 0.18f, 0.12f, 1f), TextAnchor.MiddleRight, false);
            CreateImg("DefSq", idxBox.transform, LoadSprite($"{UiRoot}/selectcharacter/active2.png"), new Vector2(-22f, -68f), new Vector2(18f, 18f), true);
            CreateTxt("MaxLbl", idxBox.transform, "Tối đa", new Vector2(48f, -68f), new Vector2(72f, 22f), 14, new Color(0.25f, 0.18f, 0.12f, 1f), TextAnchor.MiddleRight, false);
            CreateImg("MaxSq", idxBox.transform, LoadSprite($"{UiRoot}/selectcharacter/active1.png"), new Vector2(98f, -68f), new Vector2(18f, 18f), true);

            // Right Column: Boy (Sanji) & Girl (Baby) + InputField + Hoàn tất
            var rightCol = new GameObject("CharCol");
            rightCol.transform.SetParent(panel.transform, false);
            var rcRt = rightCol.AddComponent<RectTransform>();
            rcRt.anchoredPosition = new Vector2(180f, 0f);
            rcRt.sizeDelta = new Vector2(360f, 445f);

            var girlBorder = CreateSliced("GirlBorder", rightCol.transform, LoadSprite($"{UiRoot}/common/background/bgr_content_20.png"), new Color(1f, 0.85f, 0.2f, 1f), new Vector2(-86f, 128f), new Vector2(132f, 152f));
            login.girlSunNgoButton = CreateBtn("GirlBtn", girlBorder.transform, LoadSprite($"{UiRoot}/selectcharacter/girl.png"), "", new Vector2(0f, 12f), new Vector2(114f, 114f), 18, Color.black, false);
            CreateTxt("GirlName", girlBorder.transform, "Sún Ngơ (Baby)", new Vector2(0f, -56f), new Vector2(130f, 26f), 16, Color.black, TextAnchor.MiddleCenter, false);
            login.girlSelectionBorder = girlBorder.GetComponent<Image>();

            var boyBorder = CreateSliced("BoyBorder", rightCol.transform, LoadSprite($"{UiRoot}/common/background/bgr_content_20.png"), new Color(1f, 1f, 1f, 0.4f), new Vector2(86f, 128f), new Vector2(132f, 152f));
            login.boyMocXoanButton = CreateBtn("BoyBtn", boyBorder.transform, LoadSprite($"{UiRoot}/selectcharacter/boy.png"), "", new Vector2(0f, 12f), new Vector2(114f, 114f), 18, Color.black, false);
            CreateTxt("BoyName", boyBorder.transform, "Mốc Xoăn (Sanji)", new Vector2(0f, -56f), new Vector2(136f, 26f), 16, Color.black, TextAnchor.MiddleCenter, false);
            login.boySelectionBorder = boyBorder.GetComponent<Image>();

            // Name InputField (350x70, bgr_content_20.png)
            var inGo = CreateSliced("NameInput", rightCol.transform, LoadSprite($"{UiRoot}/common/background/bgr_content_20.png"), Color.white, new Vector2(0f, -24f), new Vector2(350f, 66f));
            var inp = inGo.AddComponent<InputField>();
            var ph = CreateTxt("Placeholder", inGo.transform, "Tên nhân vật ...", Vector2.zero, new Vector2(320f, 44f), 20, new Color(0.2f, 0.2f, 0.2f, 0.6f), TextAnchor.MiddleCenter, false);
            var it = CreateTxt("Text", inGo.transform, "", Vector2.zero, new Vector2(320f, 44f), 22, Color.black, TextAnchor.MiddleCenter, false);
            inp.placeholder = ph; inp.textComponent = it;
            login.nameInputField = inp;

            login.errorText = CreateTxt("ErrorTxt", rightCol.transform, "", new Vector2(0f, -74f), new Vector2(340f, 26f), 16, Color.red, TextAnchor.MiddleCenter, false);
            login.confirmCharButton = CreateBtn("BtnConfirm", rightCol.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_1.png"), "Hoàn tất", new Vector2(0f, -152f), new Vector2(210f, 76f), 25, Color.white, true);
            login.closePopupButton = CreateBtn("CloseSelect", content.transform, LoadSprite($"{UiRoot}/common/button/btn_close_1.png"), "", new Vector2(394f, 274f), new Vector2(64f, 66f), 18, Color.white, false);

            root.transform.SetAsLastSibling();
            root.SetActive(false);
            login.selectCharPopup = root;

            EditorUtility.SetDirty(login);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, LoginScenePath);
        }

        private static void BuildStatProgressRow(Transform parent, string name, Sprite icon, float y, float defFill, float maxFill)
        {
            CreateImg($"{name}_Ico", parent, icon, new Vector2(-114f, y), new Vector2(34f, 34f), true);
            var bg = CreateImg($"{name}_Bg", parent, LoadSprite($"{UiRoot}/common/progress/progress_bar3.png"), new Vector2(22f, y), new Vector2(194f, 16f), false);
            var maxBar = CreateImg($"{name}_Max", bg.transform, LoadSprite($"{UiRoot}/common/progress/progress_bar2.png"), Vector2.zero, new Vector2(194f, 16f), false);
            maxBar.type = Image.Type.Filled; maxBar.fillMethod = Image.FillMethod.Horizontal; maxBar.fillAmount = maxFill;
            var defBar = CreateImg($"{name}_Def", bg.transform, LoadSprite($"{UiRoot}/common/progress/progress_bar1.png"), Vector2.zero, new Vector2(194f, 16f), false);
            defBar.type = Image.Type.Filled; defBar.fillMethod = Image.FillMethod.Horizontal; defBar.fillAmount = defFill;
            CreateImg($"{name}_Frame", bg.transform, LoadSprite($"{UiRoot}/common/progress/progress_bar.png"), Vector2.zero, new Vector2(196f, 18f), false);
        }

        // ==================== 2. POPUP END GAME (933px in BattleScene — EXACT YAML) ====================
        private static void BuildAuthenticEndGameInBattle()
        {
            var scene = EditorSceneManager.OpenScene(BattleScenePath, OpenSceneMode.Single);
            var hud = Object.FindFirstObjectByType<BattleHUD>();
            var canvas = Object.FindFirstObjectByType<Canvas>();
            if (hud == null || canvas == null) return;

            if (hud.endGamePanel != null) Object.DestroyImmediate(hud.endGamePanel);
            var old = canvas.transform.Find("PopupEndGame");
            if (old != null) Object.DestroyImmediate(old.gameObject);

            var root = new GameObject("PopupEndGame");
            root.transform.SetParent(canvas.transform, false);
            var rRt = root.AddComponent<RectTransform>();
            rRt.anchorMin = Vector2.zero; rRt.anchorMax = Vector2.one;
            rRt.offsetMin = Vector2.zero; rRt.offsetMax = Vector2.zero;
            root.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.80f);

            // Main Bgr: width=933, height=540, scale=0.96, bgr_content_16.png (Sliced)
            var bgr = CreateSliced("Bgr", root.transform, LoadSprite($"{UiRoot}/common/background/bgr_content_16.png"), Color.white, new Vector2(0f, -26f), new Vector2(933f, 540f));
            bgr.GetComponent<RectTransform>().localScale = new Vector3(0.96f, 0.96f, 1f);

            // Title Banner at top: title_Win.png (677x162)
            var titleImg = CreateImg("TitleBanner", bgr.transform, LoadSprite($"{UiRoot}/gamescene/popupendgame/title_Win.png"), new Vector2(0f, 266f), new Vector2(540f, 130f), true);
            hud.endGameTitleImage = titleImg;
            hud.winTitleSprite = LoadSprite($"{UiRoot}/gamescene/popupendgame/title_Win.png");
            hud.loseTitleSprite = LoadSprite($"{UiRoot}/gamescene/popupendgame/title_Lose.png");

            // 3 Stars: Star_1 (-131, scale=0.8), Star_2 (0, scale=1.0), Star_3 (+131, scale=0.8)
            Sprite starOn = LoadSprite($"{UiRoot}/gamescene/popupendgame/star.png");
            Sprite starOff = LoadSprite($"{UiRoot}/gamescene/popupendgame/star_off.png");
            hud.starOnSprite = starOn;
            hud.starOffSprite = starOff;
            hud.starIcons = new Image[3];
            float[] starX = { -126f, 0f, 126f };
            float[] starSc = { 0.82f, 1.0f, 0.82f };
            for (int s = 0; s < 3; s++)
            {
                var st = CreateImg($"Star_{s + 1}", bgr.transform, starOn, new Vector2(starX[s], 162f), new Vector2(104f, 114f), true);
                st.rectTransform.localScale = new Vector3(starSc[s], starSc[s], 1f);
                hud.starIcons[s] = st;
            }

            // Subtitle text neatly below stars
            hud.endGameSubtitleText = CreateTxt("Subtitle", bgr.transform, "CHÚC MỪNG! CHIẾN THẮNG (3 SAO)!", new Vector2(0f, 88f), new Vector2(780f, 52f), 21, Color.yellow, TextAnchor.MiddleCenter, true);

            // 4 Reward Pills (Exp, Gold, Trophy, Gem) using equipscene/bgr_label.png
            Sprite pillSp = LoadSprite($"{UiRoot}/equipscene/bgr_label.png");
            hud.endExpText = CreateEndRewardPill(bgr.transform, "ExpPill", pillSp, LoadSprite($"{UiRoot}/common/icon/exp.png"), "+100", new Vector2(-300f, 24f));
            hud.endGoldText = CreateEndRewardPill(bgr.transform, "GoldPill", pillSp, LoadSprite($"{UiRoot}/common/icon/gold.png"), "+1,000", new Vector2(-100f, 24f));
            hud.endTrophyText = CreateEndRewardPill(bgr.transform, "TrophyPill", pillSp, LoadSprite($"{UiRoot}/common/icon/trophy.png"), "+25", new Vector2(100f, 24f));
            hud.endGemText = CreateEndRewardPill(bgr.transform, "GemPill", pillSp, LoadSprite($"{UiRoot}/common/icon/gem.png"), "+5", new Vector2(300f, 24f));

            // Panel_User (2 Teams PlayerView1 cards: bgr_content_20.png, ico_avatar_0 + avatar_border)
            CreateEndPlayerRow(bgr.transform, "PlayerLeft", new Vector2(-222f, -72f), "BoomerVN (Đội Xanh)", true);
            CreateEndPlayerRow(bgr.transform, "PlayerRight", new Vector2(222f, -72f), "Trẩu Tre (Đội Đỏ)", false);

            // PanelLoseAction (hidden on Win, shown on Lose with Upgrade / Discovery / Chest buttons)
            var loseAct = CreateSliced("PanelLoseAction", bgr.transform, LoadSprite($"{UiRoot}/common/background/bgr_content_15.png"), new Color(1f, 1f, 1f, 0.94f), new Vector2(0f, -72f), new Vector2(860f, 128f));
            CreateTxt("LoseHint", loseAct.transform, "Bạn hãy tăng sức mạnh bằng cách:", new Vector2(0f, 44f), new Vector2(600f, 28f), 20, new Color(0.2f, 0.2f, 0.2f, 1f), TextAnchor.MiddleCenter, false);
            CreateImg("HintUpgrade", loseAct.transform, LoadSprite($"{UiRoot}/lobby_icons/upgrade_bomb.png"), new Vector2(-240f, -12f), new Vector2(68f, 64f), true);
            CreateImg("HintExplore", loseAct.transform, LoadSprite($"{UiRoot}/gamescene/event_2.png"), new Vector2(0f, -12f), new Vector2(210f, 70f), true);
            CreateImg("HintChest", loseAct.transform, LoadSprite($"{UiRoot}/lobby_icons/chest.png"), new Vector2(240f, -12f), new Vector2(68f, 64f), true);
            loseAct.SetActive(false);
            hud.endLoseActionPanel = loseAct;

            // Bottom Action Buttons (horizontal: Chơi lại + Xác nhận về Sảnh using loginscene/btn_1.png!)
            hud.restartButton = CreateBtn("RestartBtn", bgr.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_1.png"), "Chơi lại", new Vector2(-156f, -198f), new Vector2(236f, 68f), 24, Color.white, true);
            hud.endLobbyButton = CreateBtn("ConfirmLobbyBtn", bgr.transform, LoadSprite($"{UiRoot}/loginscene/btn_1.png"), "Xác nhận", new Vector2(156f, -198f), new Vector2(260f, 72f), 25, Color.white, true);

            root.transform.SetAsLastSibling();
            root.SetActive(false);
            hud.endGamePanel = root;

            EditorUtility.SetDirty(hud);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, BattleScenePath);
        }

        private static Text CreateEndRewardPill(Transform parent, string name, Sprite bg, Sprite icon, string val, Vector2 pos)
        {
            var pill = CreateSliced(name, parent, bg, Color.white, pos, new Vector2(174f, 44f));
            CreateImg("Ico", pill.transform, icon, new Vector2(-72f, 0f), new Vector2(44f, 44f), true);
            return CreateTxt("Val", pill.transform, val, new Vector2(14f, 0f), new Vector2(120f, 34f), 23, Color.white, TextAnchor.MiddleCenter, true);
        }

        private static void CreateEndPlayerRow(Transform parent, string name, Vector2 pos, string playerName, bool isSelf)
        {
            var card = CreateSliced(name, parent, LoadSprite($"{UiRoot}/common/background/bgr_content_20.png"), Color.white, pos, new Vector2(416f, 94f));
            var ava = CreateImg("AvaBorder", card.transform, LoadSprite($"{UiRoot}/avataricon/avatar_border.png"), new Vector2(-156f, 0f), new Vector2(76f, 76f), true);
            CreateImg("AvaIco", ava.transform, LoadSprite($"{UiRoot}/useravatar/ico_avatar_0.png"), Vector2.zero, new Vector2(64f, 64f), true);
            CreateImg("RankIco", card.transform, LoadSprite($"{UiRoot}/rank/rank_2.png"), new Vector2(-92f, 0f), new Vector2(48f, 48f), true);
            CreateTxt("PName", card.transform, playerName, new Vector2(20f, 0f), new Vector2(190f, 32f), 18, Color.white, TextAnchor.MiddleLeft, true);
            if (!isSelf)
            {
                CreateImg("Add", card.transform, LoadSprite($"{UiRoot}/common/button/Add_btn_2.png"), new Vector2(124f, 0f), new Vector2(44f, 44f), true);
                CreateImg("Rep", card.transform, LoadSprite($"{UiRoot}/common/button/report.png"), new Vector2(174f, 0f), new Vector2(40f, 42f), true);
            }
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
