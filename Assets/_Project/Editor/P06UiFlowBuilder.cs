#if UNITY_EDITOR
using System.IO;
using BoomBa.Bomb;
using BoomBa.Data;
using BoomBa.UI;
using Spine.Unity;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace BoomBa.Editor
{
    public static class P06UiFlowBuilder
    {
        private const string LoginScenePath = "Assets/_Project/Scenes/LoginScene.unity";
        private const string LobbyScenePath = "Assets/_Project/Scenes/LobbyScene.unity";
        private const string BattleScenePath = "Assets/_Project/Scenes/BattleScene.unity";
        private const string UiRoot = "Assets/BoomBaAssets/UI_Original";

        [MenuItem("BoomBa/P06/Build Login & Lobby Scenes")]
        public static void BuildAll()
        {
            // 1. Generate URP 2D Spine assets for Boom3..8
            SpineAssetImporterTool.GenerateAllSpineAssets();
            ConfigureBombIcons();

            // Load shared catalogs
            var heroes = new CharacterData[6];
            for (int i = 0; i < 6; i++)
                heroes[i] = AssetDatabase.LoadAssetAtPath<CharacterData>($"Assets/_Project/Data/Heroes/Hero_{i + 1}.asset");

            var pets = new PetData[6];
            for (int i = 0; i < 6; i++)
                pets[i] = AssetDatabase.LoadAssetAtPath<PetData>($"Assets/_Project/Data/Pets/Pet_{i + 1}.asset");

            var bombSkels = new SkeletonDataAsset[8];
            var bombIcons = new Sprite[8];
            for (int i = 0; i < 8; i++)
            {
                bombSkels[i] = AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>($"Assets/BoomBaAssets/Spine/bomb/{i + 1}/Boom{i + 1}_SkeletonData.asset");
                bombIcons[i] = LoadSprite($"{UiRoot}/bomb_icons/ico_bomb_{i + 1}.png");
            }

            // 2. Build LoginScene
            BuildLoginScene();

            // 3. Build LobbyScene
            BuildLobbyScene(heroes, pets, bombSkels, bombIcons);

            // 4. Wire BattleScene (bombCatalog + Return to Lobby buttons)
            WireBattleScene(bombSkels);

            // 5. Update Build Settings: 0: LoginScene, 1: LobbyScene, 2: BattleScene
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(LoginScenePath, true),
                new EditorBuildSettingsScene(LobbyScenePath, true),
                new EditorBuildSettingsScene(BattleScenePath, true)
            };

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[P06Builder] Built LoginScene, LobbyScene, updated BattleScene, and configured BuildSettings (0:Login, 1:Lobby, 2:Battle)!");
        }

        private static void ConfigureBombIcons()
        {
            string dir = $"{UiRoot}/bomb_icons";
            if (!Directory.Exists(dir)) return;
            foreach (string f in Directory.GetFiles(dir, "*.png"))
            {
                var imp = AssetImporter.GetAtPath(f.Replace("\\", "/")) as TextureImporter;
                if (imp == null) continue;
                imp.textureType = TextureImporterType.Sprite;
                imp.spriteImportMode = SpriteImportMode.Single;
                imp.spritePixelsPerUnit = 100f;
                imp.filterMode = FilterMode.Bilinear;
                imp.textureCompression = TextureImporterCompression.Uncompressed;
                imp.mipmapEnabled = false;
                imp.alphaIsTransparency = true;
                imp.SaveAndReimport();
            }
        }

        private static void BuildLoginScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateCamera(new Color(0.12f, 0.24f, 0.35f, 1f));
            CreateEventSystem();
            var canvas = CreateCanvas("LoginCanvas");

            // Fullscreen background
            var bg = CreateImage("Background", canvas.transform, LoadSprite($"{UiRoot}/scene/background.png"), Vector2.zero, new Vector2(1280, 720));
            bg.rectTransform.anchorMin = Vector2.zero;
            bg.rectTransform.anchorMax = Vector2.one;
            bg.rectTransform.offsetMin = Vector2.zero;
            bg.rectTransform.offsetMax = Vector2.zero;

            // Logo
            var logo = CreateImage("Logo", canvas.transform, LoadSprite($"{UiRoot}/loginscene/logo.png"), new Vector2(0, 145), new Vector2(540, 230));
            logo.preserveAspect = true;

            // Welcome status
            var statusText = CreateText("WelcomeStatus", canvas.transform, "Chào mừng tới BoomBa!", new Vector2(0, -15), new Vector2(760, 46), 24, Color.white);

            // Play Now Button
            var playBtn = CreateButton("PlayNowButton", canvas.transform, LoadSprite($"{UiRoot}/loginscene/btn_1.png"), "CHƠI NGAY", new Vector2(0, -125), new Vector2(280, 78), 28);

            // PopupSelectCharacter
            var popup = CreatePanel("PopupSelectCharacter", canvas.transform, LoadSprite($"{UiRoot}/selectcharacter/bgr-select-char.png"), Vector2.zero, new Vector2(760, 520));
            CreateText("PopupTitle", popup.transform, "CHỌN NHÂN VẬT KHỞI ĐẦU", new Vector2(0, 210), new Vector2(520, 48), 28, Color.yellow);

            // Girl (Sún Ngơ id=1)
            var girlBorder = CreateImage("GirlBorder", popup.transform, null, new Vector2(-175, 55), new Vector2(210, 220));
            girlBorder.color = Color.yellow;
            var girlBtn = CreateButton("GirlButton", girlBorder.transform, LoadSprite($"{UiRoot}/selectcharacter/girl.png"), "", Vector2.zero, new Vector2(194, 204), 18);
            girlBtn.image.preserveAspect = true;
            CreateText("GirlLabel", girlBorder.transform, "Sún Ngơ (Hồi máu)", new Vector2(0, -128), new Vector2(220, 32), 20, Color.white);

            // Boy (Mốc Xoăn id=3)
            var boyBorder = CreateImage("BoyBorder", popup.transform, null, new Vector2(175, 55), new Vector2(210, 220));
            boyBorder.color = new Color(1f, 1f, 1f, 0.35f);
            var boyBtn = CreateButton("BoyButton", boyBorder.transform, LoadSprite($"{UiRoot}/selectcharacter/boy.png"), "", Vector2.zero, new Vector2(194, 204), 18);
            boyBtn.image.preserveAspect = true;
            CreateText("BoyLabel", boyBorder.transform, "Mốc Xoăn (Cuồng bạo)", new Vector2(0, -128), new Vector2(240, 32), 20, Color.white);

            // Name InputField
            var inputBg = CreateImage("NameInputField", popup.transform, LoadSprite($"{UiRoot}/loginscene/round_rect.png"), new Vector2(0, -125), new Vector2(400, 52));
            var inputField = inputBg.gameObject.AddComponent<InputField>();
            var placeholder = CreateText("Placeholder", inputBg.transform, "Nhập tên nhân vật...", Vector2.zero, new Vector2(360, 40), 22, new Color(0.3f, 0.3f, 0.3f, 0.8f));
            var inputText = CreateText("Text", inputBg.transform, "", Vector2.zero, new Vector2(360, 40), 22, Color.black);
            inputField.textComponent = inputText;
            inputField.placeholder = placeholder;

            var errorTxt = CreateText("ErrorText", popup.transform, "", new Vector2(0, -165), new Vector2(460, 30), 18, new Color(1f, 0.35f, 0.35f, 1f));
            var confirmBtn = CreateButton("ConfirmButton", popup.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_1.png"), "XÁC NHẬN", new Vector2(0, -212), new Vector2(220, 58), 24);
            var closeBtn = CreateButton("CloseButton", popup.transform, LoadSprite($"{UiRoot}/common/button/btn_close_1.png"), "", new Vector2(345, 225), new Vector2(54, 54), 18);

            // Controller
            var ctrlGo = new GameObject("LoginSceneController");
            var ctrl = ctrlGo.AddComponent<LoginSceneController>();
            ctrl.bgmClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/background_0.ogg");
            ctrl.clickClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/button_click.ogg");
            ctrl.playNowButton = playBtn;
            ctrl.welcomeStatusText = statusText;
            ctrl.selectCharPopup = popup;
            ctrl.girlSunNgoButton = girlBtn;
            ctrl.boyMocXoanButton = boyBtn;
            ctrl.girlSelectionBorder = girlBorder;
            ctrl.boySelectionBorder = boyBorder;
            ctrl.nameInputField = inputField;
            ctrl.errorText = errorTxt;
            ctrl.confirmCharButton = confirmBtn;
            ctrl.closePopupButton = closeBtn;

            EditorSceneManager.SaveScene(scene, LoginScenePath);
        }

        private static void BuildLobbyScene(CharacterData[] heroes, PetData[] pets, SkeletonDataAsset[] bombSkels, Sprite[] bombIcons)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateCamera(new Color(0.14f, 0.25f, 0.36f, 1f));
            CreateEventSystem();

            // World-space Lobby Background SpriteRenderer so Spine 3.4.02 previews sit crisply in front of it!
            var bgGo = new GameObject("LobbyBackdrop");
            bgGo.transform.position = new Vector3(0f, 0f, 5f);
            var bgSr = bgGo.AddComponent<SpriteRenderer>();
            bgSr.sprite = LoadSprite($"{UiRoot}/scene/background.png");
            bgSr.sortingLayerName = "Ground";
            bgSr.sortingOrder = -50;
            bgGo.transform.localScale = new Vector3(1.5f, 1.5f, 1f);

            // World-space Spine 3.4.02 Previews (Hero + Pet + Bomb)
            var heroPrev = CreateSpinePreview("HeroPreviewSpine", heroes[4] != null ? heroes[4].skeletonDataAsset : heroes[0].skeletonDataAsset, new Vector3(-2.6f, -1.3f, 0f), 2.4f, "Idle_Down");
            var petPrev  = CreateSpinePreview("PetPreviewSpine", pets[0] != null ? pets[0].skeletonDataAsset : null, new Vector3(-4.5f, -1.3f, 0f), 1.65f, "Idle_Down");
            var bombPrev = CreateSpinePreview("BombPreviewSpine", bombSkels[0], new Vector3(-0.9f, -1.25f, 0f), 2.0f, "Idle");

            // UI Overlay Canvas
            var canvas = CreateCanvas("LobbyCanvas");

            // Top Info Banner
            var topBar = CreateImage("TopInfoBar", canvas.transform, LoadSprite($"{UiRoot}/homescene/title_info_player.png"), new Vector2(0, 305), new Vector2(1180, 92));
            var nameTxt = CreateText("PlayerNameText", topBar.transform, "Boomer | Lv.1", new Vector2(-380, 14), new Vector2(380, 38), 26, Color.yellow);
            var statsTxt = CreateText("PlayerStatsText", topBar.transform, "HP: 65 | ATK: 55", new Vector2(120, 14), new Vector2(680, 38), 21, Color.white);
            var summaryTxt = CreateText("SelectedSummaryText", topBar.transform, "Tướng • Bom • Pet • Map", new Vector2(0, -24), new Vector2(1120, 32), 19, new Color(0.9f, 1f, 0.85f, 1f));

            // Right-side Main Menu Buttons
            var equipBtn = CreateButton("EquipButton", canvas.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_1.png"), "TRANG BỊ\n(Hero / Bom / Pet)", new Vector2(380, 105), new Vector2(310, 88), 22);
            var mapBtn = CreateButton("MapSelectButton", canvas.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_2.png"), "CHỌN MAP & CHẾ ĐỘ\n(6 Theme / PvP / PvE)", new Vector2(380, -5), new Vector2(310, 88), 22);
            var battleBtn = CreateButton("EnterBattleButton", canvas.transform, LoadSprite($"{UiRoot}/loginscene/btn_1.png"), "VÀO TRẬN!", new Vector2(380, -135), new Vector2(310, 96), 30);
            var backBtn = CreateButton("BackToLoginButton", canvas.transform, LoadSprite($"{UiRoot}/common/button/btn_back.png"), "", new Vector2(-585, 305), new Vector2(64, 64), 18);

            // --- EquipPanel ---
            var equipPanelGo = CreatePanel("EquipPanel", canvas.transform, LoadSprite($"{UiRoot}/equipscene/bgr_char.png"), new Vector2(150, -25), new Vector2(780, 520));
            var equipCtrl = equipPanelGo.AddComponent<EquipPanelController>();
            equipCtrl.tabHeroButton = CreateButton("TabHero", equipPanelGo.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_1.png"), "NHÂN VẬT (6)", new Vector2(-225, 215), new Vector2(195, 52), 18);
            equipCtrl.tabBombButton = CreateButton("TabBomb", equipPanelGo.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_2.png"), "BOM (8)", new Vector2(-15, 215), new Vector2(195, 52), 18);
            equipCtrl.tabPetButton = CreateButton("TabPet", equipPanelGo.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_1.png"), "THÚ CƯNG (6)", new Vector2(195, 215), new Vector2(195, 52), 18);
            equipCtrl.closeButton = CreateButton("CloseEquip", equipPanelGo.transform, LoadSprite($"{UiRoot}/common/button/btn_close_1.png"), "", new Vector2(355, 225), new Vector2(52, 52), 18);

            equipCtrl.itemButtons = new Button[8];
            equipCtrl.itemIcons = new Image[8];
            equipCtrl.itemLabels = new Text[8];
            for (int i = 0; i < 8; i++)
            {
                int col = i % 4;
                int row = i / 4;
                Vector2 pos = new Vector2(-245 + col * 164, 95 - row * 145);
                var slotBtn = CreateButton($"Slot_{i + 1}", equipPanelGo.transform, LoadSprite($"{UiRoot}/equipscene/Rounded.png"), "", pos, new Vector2(148, 128), 16);
                var iconImg = CreateImage("Icon", slotBtn.transform, null, new Vector2(0, 14), new Vector2(82, 82));
                var lblTxt = CreateText("Label", slotBtn.transform, $"Item {i + 1}", new Vector2(0, -44), new Vector2(140, 30), 16, Color.black);
                equipCtrl.itemButtons[i] = slotBtn;
                equipCtrl.itemIcons[i] = iconImg;
                equipCtrl.itemLabels[i] = lblTxt;
            }
            equipCtrl.detailTitleText = CreateText("DetailTitle", equipPanelGo.transform, "", new Vector2(0, -148), new Vector2(720, 34), 22, Color.yellow);
            equipCtrl.detailStatsText = CreateText("DetailStats", equipPanelGo.transform, "", new Vector2(0, -188), new Vector2(720, 44), 17, Color.white);
            equipCtrl.detailSkillText = CreateText("DetailSkill", equipPanelGo.transform, "", new Vector2(0, -230), new Vector2(720, 44), 16, new Color(0.8f, 1f, 0.9f, 1f));

            // --- MapSelectPanel ---
            var mapPanelGo = CreatePanel("MapSelectPanel", canvas.transform, LoadSprite($"{UiRoot}/equipscene/bgr_char.png"), new Vector2(150, -25), new Vector2(780, 520));
            var mapCtrl = mapPanelGo.AddComponent<MapSelectPanelController>();
            CreateText("MapPanelTitle", mapPanelGo.transform, "CHỌN BẢN ĐỒ (6 THEME) & CHẾ ĐỘ", new Vector2(-20, 215), new Vector2(560, 44), 24, Color.yellow);
            mapCtrl.closeButton = CreateButton("CloseMap", mapPanelGo.transform, LoadSprite($"{UiRoot}/common/button/btn_close_1.png"), "", new Vector2(355, 225), new Vector2(52, 52), 18);

            mapCtrl.mapButtons = new Button[6];
            mapCtrl.mapLabels = new Text[6];
            mapCtrl.mapStarTexts = new Text[6];
            for (int i = 0; i < 6; i++)
            {
                int col = i % 2;
                int row = i / 2;
                Vector2 pos = new Vector2(-180 + col * 360, 120 - row * 95);
                var mBtn = CreateButton($"MapBtn_{i + 1}", mapPanelGo.transform, LoadSprite($"{UiRoot}/roomscene/name_map.png"), "", pos, new Vector2(330, 78), 18);
                var mLbl = CreateText("Title", mBtn.transform, MapSelectPanelController.FeaturedMaps[i].title, new Vector2(0, 12), new Vector2(310, 34), 18, Color.white);
                var mStar = CreateText("Stars", mBtn.transform, "☆☆☆", new Vector2(0, -18), new Vector2(200, 30), 22, Color.yellow);
                mapCtrl.mapButtons[i] = mBtn;
                mapCtrl.mapLabels[i] = mLbl;
                mapCtrl.mapStarTexts[i] = mStar;
            }

            mapCtrl.modePvpButton = CreateButton("ModePvP", mapPanelGo.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_1.png"), "Chế độ: PvP Bot", new Vector2(-190, -185), new Vector2(230, 56), 20);
            mapCtrl.modePveButton = CreateButton("ModePvE", mapPanelGo.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_2.png"), "Chế độ: PvE Quái", new Vector2(60, -185), new Vector2(230, 56), 20);
            mapCtrl.startBattleButton = CreateButton("StartBattle", mapPanelGo.transform, LoadSprite($"{UiRoot}/loginscene/btn_1.png"), "VÀO TRẬN!", new Vector2(275, -185), new Vector2(180, 62), 22);

            // Controller
            var ctrlGo = new GameObject("LobbySceneController");
            var ctrl = ctrlGo.AddComponent<LobbySceneController>();
            ctrl.bgmClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/background_0.ogg");
            ctrl.clickClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/button_click.ogg");
            ctrl.heroCatalog = heroes;
            ctrl.petCatalog = pets;
            ctrl.bombSkeletons = bombSkels;
            ctrl.bombIcons = bombIcons;
            ctrl.playerNameText = nameTxt;
            ctrl.playerStatsText = statsTxt;
            ctrl.selectedSummaryText = summaryTxt;
            ctrl.heroPreviewSpine = heroPrev;
            ctrl.petPreviewSpine = petPrev;
            ctrl.bombPreviewSpine = bombPrev;
            ctrl.equipButton = equipBtn;
            ctrl.mapSelectButton = mapBtn;
            ctrl.enterBattleButton = battleBtn;
            ctrl.backToLoginButton = backBtn;
            ctrl.equipPanel = equipCtrl;
            ctrl.mapSelectPanel = mapCtrl;

            EditorSceneManager.SaveScene(scene, LobbyScenePath);
        }

        private static void WireBattleScene(SkeletonDataAsset[] bombSkels)
        {
            var scene = EditorSceneManager.OpenScene(BattleScenePath, OpenSceneMode.Single);

            var bombMgr = Object.FindFirstObjectByType<BombManager>();
            if (bombMgr != null)
            {
                bombMgr.bombCatalog = bombSkels;
                EditorUtility.SetDirty(bombMgr);
            }

            var hud = Object.FindFirstObjectByType<BattleHUD>();
            if (hud != null)
            {
                // Add "Về Sảnh" button to PausePanel
                if (hud.pausePanel != null && hud.pauseLobbyButton == null)
                {
                    hud.pauseLobbyButton = CreateButton("PauseLobbyButton", hud.pausePanel.transform,
                        LoadSprite($"{UiRoot}/common/button/btn_type1_2.png"), "VỀ SẢNH", new Vector2(0, -125), new Vector2(220, 56), 22);
                }

                // Add "Về Sảnh" button to EndGamePanel
                if (hud.endGamePanel != null && hud.endLobbyButton == null)
                {
                    hud.endLobbyButton = CreateButton("EndLobbyButton", hud.endGamePanel.transform,
                        LoadSprite($"{UiRoot}/common/button/btn_type1_2.png"), "VỀ SẢNH", new Vector2(0, -135), new Vector2(220, 56), 22);
                }
                EditorUtility.SetDirty(hud);
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, BattleScenePath);
        }

        private static SkeletonAnimation CreateSpinePreview(string name, SkeletonDataAsset skel, Vector3 pos, float scale, string anim)
        {
            var go = new GameObject(name);
            go.transform.position = pos;
            go.transform.localScale = new Vector3(scale, scale, 1f);
            var sa = go.AddComponent<SkeletonAnimation>();
            sa.skeletonDataAsset = skel;
            sa.pmaVertexColors = false;
            sa.loop = true;
            if (skel != null)
            {
                sa.Initialize(true);
                sa.AnimationName = anim;
            }
            var mr = go.GetComponent<MeshRenderer>();
            if (mr != null) { mr.sortingLayerName = "Characters"; mr.sortingOrder = 10; }
            return sa;
        }

        private static Camera CreateCamera(Color bgColor)
        {
            var go = new GameObject("Main Camera");
            go.tag = "MainCamera";
            go.transform.position = new Vector3(0f, 0f, -10f);
            var cam = go.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 5f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = bgColor;
            go.AddComponent<AudioListener>();
            return cam;
        }

        private static void CreateEventSystem()
        {
            var go = new GameObject("EventSystem");
            go.AddComponent<EventSystem>();
            go.AddComponent<StandaloneInputModule>();
        }

        private static Canvas CreateCanvas(string name)
        {
            var go = new GameObject(name);
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            scaler.matchWidthOrHeight = 0.5f;
            go.AddComponent<GraphicRaycaster>();
            return canvas;
        }

        private static GameObject CreatePanel(string name, Transform parent, Sprite sprite, Vector2 pos, Vector2 size)
        {
            var img = CreateImage(name, parent, sprite, pos, size);
            if (sprite == null) img.color = new Color(0.1f, 0.14f, 0.22f, 0.94f);
            return img.gameObject;
        }

        private static Image CreateImage(string name, Transform parent, Sprite sprite, Vector2 pos, Vector2 size)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var img = go.AddComponent<Image>();
            img.sprite = sprite;
            return img;
        }

        private static Text CreateText(string name, Transform parent, string text, Vector2 pos, Vector2 size, int fontSize, Color color)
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
            t.alignment = TextAnchor.MiddleCenter;
            t.color = color;
            var outline = go.AddComponent<Outline>();
            outline.effectColor = new Color(0f, 0f, 0f, 0.7f);
            return t;
        }

        private static Button CreateButton(string name, Transform parent, Sprite sprite, string label, Vector2 pos, Vector2 size, int fontSize)
        {
            var img = CreateImage(name, parent, sprite, pos, size);
            if (sprite == null) img.color = new Color(0.2f, 0.55f, 0.85f, 1f);
            var btn = img.gameObject.AddComponent<Button>();
            btn.targetGraphic = img;
            if (!string.IsNullOrEmpty(label))
            {
                CreateText("Label", img.transform, label, Vector2.zero, size - new Vector2(12, 8), fontSize, Color.white);
            }
            return btn;
        }

        private static Sprite LoadSprite(string path) => AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
}
#endif
