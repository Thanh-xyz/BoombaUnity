#if UNITY_EDITOR
using BoomBa.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.Editor
{
    public static class UI06MissionsDailyCraftPetFoodBuilder
    {
        private const string LobbyScenePath = "Assets/_Project/Scenes/LobbyScene.unity";
        private const string UiRoot = "Assets/BoomBaAssets/UI_Original";

        [MenuItem("BoomBa/UI_06/Build Mission, Daily, Craft & PetFood")]
        public static void BuildAll()
        {
            PrepareSprites();

            var scene = EditorSceneManager.OpenScene(LobbyScenePath, OpenSceneMode.Single);
            var lobby = Object.FindFirstObjectByType<LobbySceneController>();
            var canvas = Object.FindFirstObjectByType<Canvas>();
            if (lobby == null || canvas == null) return;

            BuildPopupMission(canvas.transform, lobby);
            BuildPopupSignin7Days(canvas.transform, lobby);
            BuildPopupGraft(canvas.transform, lobby);
            BuildPopupPetFood(canvas.transform, lobby);

            EditorUtility.SetDirty(lobby);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, LobbyScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[UI_06] Built PopupMission, PopupSigninForRewards, PopupGraft (6 SlotSoul) & PopupPetFood!");
        }

        private static void PrepareSprites()
        {
            EnsureNineSlice($"{UiRoot}/common/background/bgr_round_1.png", new Vector4(24, 24, 24, 24));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_round_4.png", new Vector4(20, 20, 20, 20));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_round_7.png", new Vector4(24, 24, 24, 24));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_round_8.png", new Vector4(12, 12, 12, 12));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_content_1.png", new Vector4(20, 20, 20, 20));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_content_7.png", new Vector4(16, 16, 16, 16));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_content_17.png", new Vector4(18, 18, 18, 18));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_content_21.png", new Vector4(20, 20, 20, 20));
            EnsureNineSlice($"{UiRoot}/warclan/bgr_title.png", new Vector4(16, 10, 16, 10));
            EnsureNineSlice($"{UiRoot}/common/button/btn_type1_1.png", new Vector4(16, 16, 16, 16));
            EnsureNineSlice($"{UiRoot}/common/button/btn_type1_2.png", new Vector4(16, 16, 16, 16));
            EnsureNineSlice($"{UiRoot}/common/button/btn_type1_5.png", new Vector4(16, 16, 16, 16));

            string[] singles =
            {
                $"{UiRoot}/common/tab/tab_3_2_on.png", $"{UiRoot}/reward/signin-reward-title_Eng.png",
                $"{UiRoot}/graftscene/bgr_graft.png", $"{UiRoot}/equipscene/rank_pet_1.png",
                $"{UiRoot}/equipscene/bgr_label.png", $"{UiRoot}/common/other/bgr_lvl_2.png",
                $"{UiRoot}/common/progress/progress_bar4.png", $"{UiRoot}/common/progress/progress_bar5.png"
            };
            foreach (var s in singles) EnsureSingleSprite(s);
        }

        // ==================== 1. POPUP MISSION (986x586) ====================
        private static void BuildPopupMission(Transform canvas, LobbySceneController lobby)
        {
            if (lobby.missionPanel != null) Object.DestroyImmediate(lobby.missionPanel.gameObject);
            var old = canvas.Find("PopupMission");
            if (old != null) Object.DestroyImmediate(old.gameObject);

            var root = CreateFullscreenRoot("PopupMission", canvas, new Color(0f, 0f, 0f, 0.50f));
            var ctrl = root.AddComponent<MissionPanelController>();
            ctrl.getGoldClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/GetGold.ogg");
            ctrl.completeBtnSprite = LoadSprite($"{UiRoot}/common/button/btn_type1_1.png");
            ctrl.incompleteBtnSprite = LoadSprite($"{UiRoot}/common/button/btn_type1_2.png");

            var holder = CreateScaledHolder(root.transform, 1.08f, 1.06f);
            var bgr = CreateSliced("Bgr", holder.transform, LoadSprite($"{UiRoot}/common/background/bgr_round_1.png"), Color.white, Vector2.zero, new Vector2(986f, 586f));

            // 3 Horizontal Tabs (tab_3_2_on.png)
            string[] tabs = { "Hàng ngày", "Điểm danh", "Quà 7 ngày" };
            Sprite tabSp = LoadSprite($"{UiRoot}/common/tab/tab_3_2_on.png");
            for (int t = 0; t < 3; t++)
            {
                var tb = CreateBtn($"Tab_{t}", bgr.transform, tabSp, tabs[t], new Vector2(-378f + t * 168f, 250f), new Vector2(160f, 58f), 20, new Color(0.259f, 0.231f, 0.200f, 1f), false);
                if (t > 0) tb.GetComponent<Image>().color = new Color(0.82f, 0.75f, 0.65f, 1f);
            }

            var contentBg = CreateSliced("bgrContent", bgr.transform, LoadSprite($"{UiRoot}/common/background/bgr_content_1.png"), new Color(0.957f, 0.925f, 0.878f, 1f), new Vector2(0f, -24f), new Vector2(930f, 490f));

            // 5 ItemMission cards (888x84, bgr_content_17.png)
            Sprite itemBg = LoadSprite($"{UiRoot}/common/background/bgr_content_17.png");
            Sprite goldIco = LoadSprite($"{UiRoot}/common/icon/gold.png");
            ctrl.missionTitleTexts = new Text[5];
            ctrl.claimButtons = new Button[5];
            for (int i = 0; i < 5; i++)
            {
                var card = CreateSliced($"ItemMission_{i}", contentBg.transform, itemBg, Color.white, new Vector2(0f, 184f - i * 88f), new Vector2(888f, 78f));
                CreateImg("RewIco", card.transform, goldIco, new Vector2(-404f, 0f), new Vector2(52f, 52f), true);
                ctrl.missionTitleTexts[i] = CreateTxt("Title", card.transform, $"Nhiệm vụ {i + 1}", new Vector2(-60f, 0f), new Vector2(590f, 44f), 20, Color.white, TextAnchor.MiddleLeft, true);
                var btn = CreateBtn("Claim_btn", card.transform, ctrl.incompleteBtnSprite, "0/1", new Vector2(338f, 0f), new Vector2(174f, 54f), 19, Color.white, true);
                btn.GetComponent<Image>().type = Image.Type.Sliced;
                ctrl.claimButtons[i] = btn;
            }
            ctrl.statusText = CreateTxt("Status", contentBg.transform, "", new Vector2(0f, -226f), new Vector2(860f, 28f), 17, new Color(0.15f, 0.55f, 0.12f, 1f), TextAnchor.MiddleCenter, false);

            ctrl.closeButton = CreateBtn("Close", bgr.transform, LoadSprite($"{UiRoot}/common/button/btn_close_1.png"), "", new Vector2(474f, 274f), new Vector2(64f, 66f), 18, Color.white, false);

            root.transform.SetAsLastSibling();
            root.SetActive(false);
            lobby.missionPanel = ctrl;
        }

        // ==================== 2. POPUP SIGNIN FOR REWARDS (1060x580) ====================
        private static void BuildPopupSignin7Days(Transform canvas, LobbySceneController lobby)
        {
            if (lobby.dailyRewardPanel != null) Object.DestroyImmediate(lobby.dailyRewardPanel.gameObject);
            var old = canvas.Find("PopupSigninForRewards");
            if (old != null) Object.DestroyImmediate(old.gameObject);

            var root = CreateFullscreenRoot("PopupSigninForRewards", canvas, new Color(0f, 0f, 0f, 0.55f));
            var ctrl = root.AddComponent<DailyRewardPanelController>();
            ctrl.getGoldClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/GetGold.ogg");

            var holder = CreateScaledHolder(root.transform, 1.06f, 1.05f);
            var content = CreateSliced("Content", holder.transform, LoadSprite($"{UiRoot}/common/background/bgr_round_1.png"), Color.white, Vector2.zero, new Vector2(1060f, 580f));
            CreateImg("Banner", content.transform, LoadSprite($"{UiRoot}/reward/signin-reward-title_Eng.png"), new Vector2(0f, 250f), new Vector2(416f, 54f), true);
            CreateTxt("Title", content.transform, "ĐIỂM DANH 7 NGÀY", new Vector2(0f, 250f), new Vector2(390f, 44f), 26, new Color(0.91f, 0.87f, 0f, 1f), TextAnchor.MiddleCenter, true);

            var inner = CreateSliced("Inner", content.transform, LoadSprite($"{UiRoot}/common/background/bgr_content_1.png"), new Color(0.957f, 0.925f, 0.878f, 1f), new Vector2(0f, -24f), new Vector2(1016f, 476f));
            Sprite cardSp = LoadSprite($"{UiRoot}/common/background/bgr_content_17.png");
            Sprite goldIco = LoadSprite($"{UiRoot}/common/icon/gold.png");

            ctrl.dayButtons = new Button[7];
            ctrl.dayLabels = new Text[7];
            for (int i = 0; i < 7; i++)
            {
                int col = i < 4 ? i : (i - 4);
                int row = i < 4 ? 0 : 1;
                float x = row == 0 ? (-345f + col * 230f) : (-230f + col * 230f);
                float y = row == 0 ? 110f : -90f;
                var db = CreateBtn($"Day_{i + 1}", inner.transform, cardSp, $"Ngày {i + 1}", new Vector2(x, y), new Vector2(210f, 175f), 19, Color.white, true);
                db.GetComponent<Image>().type = Image.Type.Sliced;
                CreateImg("Ico", db.transform, goldIco, new Vector2(0f, 26f), new Vector2(64f, 64f), true);
                var lbl = db.GetComponentInChildren<Text>();
                lbl.rectTransform.anchoredPosition = new Vector2(0f, -42f);
                ctrl.dayButtons[i] = db;
                ctrl.dayLabels[i] = lbl;
            }
            ctrl.statusText = CreateTxt("Status", inner.transform, "", new Vector2(0f, -206f), new Vector2(960f, 32f), 19, new Color(0.25f, 0.18f, 0.1f, 1f), TextAnchor.MiddleCenter, false);
            ctrl.closeButton = CreateBtn("Close", content.transform, LoadSprite($"{UiRoot}/common/button/btn_close_1.png"), "", new Vector2(512f, 272f), new Vector2(64f, 66f), 18, Color.white, false);

            root.transform.SetAsLastSibling();
            root.SetActive(false);
            lobby.dailyRewardPanel = ctrl;
        }

        // ==================== 3. POPUP GRAFT (1078x600, bgr_round_7 + 6 SlotSoul) ====================
        private static void BuildPopupGraft(Transform canvas, LobbySceneController lobby)
        {
            if (lobby.craftPanel != null) Object.DestroyImmediate(lobby.craftPanel.gameObject);
            var old = canvas.Find("PopupGraft");
            if (old != null) Object.DestroyImmediate(old.gameObject);

            var root = CreateFullscreenRoot("PopupGraft", canvas, new Color(0f, 0f, 0f, 0.67f));
            var ctrl = root.AddComponent<CraftPanelController>();
            ctrl.openChestClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/open_chest.ogg");

            var holder = CreateScaledHolder(root.transform, 1.06f, 1.05f);
            var content = CreateSliced("Content", holder.transform, LoadSprite($"{UiRoot}/common/background/bgr_round_7.png"), Color.white, Vector2.zero, new Vector2(1078f, 600f));

            // Top Title Bar (warclan/bgr_title.png)
            var titleBar = CreateSliced("TitleBar", content.transform, LoadSprite($"{UiRoot}/warclan/bgr_title.png"), Color.white, new Vector2(0f, 260f), new Vector2(1056f, 56f));
            CreateTxt("TitleLbl", titleBar.transform, "CHẾ TẠO NGUYÊN LIỆU (3 → 1)", new Vector2(-280f, 0f), new Vector2(460f, 38f), 24, Color.white, TextAnchor.MiddleLeft, true);

            // Left Column: Gadget/Panel (bgr_content_21.png, bgr_graft.png circle + 6 SlotSoul)
            var leftPanel = CreateSliced("LeftForge", content.transform, LoadSprite($"{UiRoot}/common/background/bgr_content_21.png"), Color.white, new Vector2(-325f, -32f), new Vector2(376f, 502f));
            CreateImg("MagicCircle", leftPanel.transform, LoadSprite($"{UiRoot}/graftscene/bgr_graft.png"), new Vector2(0f, 114f), new Vector2(280f, 260f), true);

            var resultSlot = CreateImg("ResultSlot", leftPanel.transform, LoadSprite($"{UiRoot}/common/border/round_border1.png"), new Vector2(0f, 128f), new Vector2(96f, 96f), true);
            CreateImg("ResIco", resultSlot.transform, LoadSprite($"{UiRoot}/consume/consume_5.png"), Vector2.zero, new Vector2(74f, 74f), true);

            // 6 SlotSoul (2 rows x 3 cols: x = -106, 0, +106; y = -20, -108)
            Sprite slotBorder = LoadSprite($"{UiRoot}/common/background/bgr_round_8.png");
            float[] sx = { -106f, 0f, 106f };
            float[] sy = { -22f, -110f };
            for (int r = 0; r < 2; r++)
            {
                for (int c = 0; c < 3; c++)
                {
                    int idx = r * 3 + c;
                    var sl = CreateSliced($"SlotSoul_{idx}", leftPanel.transform, slotBorder, Color.white, new Vector2(sx[c], sy[r]), new Vector2(80f, 80f));
                    CreateImg("Ico", sl.transform, LoadSprite($"{UiRoot}/consume/consume_{(idx % 4) + 1}.png"), Vector2.zero, new Vector2(58f, 58f), true);
                    CreateTxt("Qty", sl.transform, "3/3", new Vector2(18f, -24f), new Vector2(44f, 22f), 14, Color.white, TextAnchor.MiddleRight, true);
                }
            }

            // Action Button: btn_type1_5.png ("Chế tạo")
            ctrl.craftTier1To2Button = CreateBtn("Action", leftPanel.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_5.png"), "Chế tạo", new Vector2(0f, -206f), new Vector2(170f, 60f), 23, Color.white, true);

            // Right Column: Main/Brg_Content (bgr_content_21.png)
            var rightPanel = CreateSliced("RightRecipes", content.transform, LoadSprite($"{UiRoot}/common/background/bgr_content_21.png"), Color.white, new Vector2(195f, -32f), new Vector2(630f, 502f));
            ctrl.inventoryText = CreateTxt("InvText", rightPanel.transform, "", new Vector2(0f, 128f), new Vector2(580f, 180f), 21, Color.cyan, TextAnchor.UpperLeft, true);
            ctrl.craftTier2To3Button = CreateBtn("Craft2To3", rightPanel.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_1.png"), "Ghép Bậc 2 → Bậc 3 (3→1)", new Vector2(0f, -36f), new Vector2(360f, 58f), 19, Color.white, true);
            ctrl.buyTier1Button = CreateBtn("BuyTier1", rightPanel.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_2.png"), "Mua 3 Tinh Thiết Bậc 1 (6,000G)", new Vector2(0f, -112f), new Vector2(360f, 54f), 18, Color.white, true);
            ctrl.feedbackText = CreateTxt("Feedback", rightPanel.transform, "", new Vector2(0f, -196f), new Vector2(580f, 44f), 18, Color.yellow, TextAnchor.MiddleCenter, true);

            ctrl.closeButton = CreateBtn("Button_Close", content.transform, LoadSprite($"{UiRoot}/common/button/btn_close_1.png"), "", new Vector2(522f, 282f), new Vector2(64f, 66f), 18, Color.white, false);

            root.transform.SetAsLastSibling();
            root.SetActive(false);
            lobby.craftPanel = ctrl;
        }

        // ==================== 4. POPUP PET FOOD (740x564) ====================
        private static void BuildPopupPetFood(Transform canvas, LobbySceneController lobby)
        {
            if (lobby.petFoodPanel != null) Object.DestroyImmediate(lobby.petFoodPanel.gameObject);
            var old = canvas.Find("PopupPetFood");
            if (old != null) Object.DestroyImmediate(old.gameObject);

            var root = CreateFullscreenRoot("PopupPetFood", canvas, new Color(0f, 0f, 0f, 0.71f));
            var ctrl = root.AddComponent<PetFoodPanelController>();
            ctrl.levelUpClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/levelUp.ogg");

            var holder = CreateScaledHolder(root.transform, 1.08f, 1.06f);
            var content = CreateSliced("Content", holder.transform, LoadSprite($"{UiRoot}/common/background/bgr_round_1.png"), Color.white, Vector2.zero, new Vector2(740f, 564f));
            CreateTxt("Title", content.transform, "CHO THÚ CƯNG ĂN", new Vector2(0f, 250f), new Vector2(460f, 40f), 27, new Color(0.992f, 0.718f, 0f, 1f), TextAnchor.MiddleCenter, true);
            var inner = CreateSliced("BgrContent", content.transform, LoadSprite($"{UiRoot}/common/background/bgr_content_1.png"), new Color(0.957f, 0.925f, 0.878f, 1f), new Vector2(0f, -16f), new Vector2(690f, 488f));

            // PanelPet (630x236, bgr_round_4.png)
            var panelPet = CreateSliced("PanelPet", inner.transform, LoadSprite($"{UiRoot}/common/background/bgr_round_4.png"), Color.white, new Vector2(0f, 112f), new Vector2(630f, 236f));

            var nameBar = CreateImg("NameBoder", panelPet.transform, LoadSprite($"{UiRoot}/equipscene/rank_pet_1.png"), new Vector2(-195f, 94f), new Vector2(186f, 38f), false);
            ctrl.petNameBadgeText = CreateTxt("PetName", nameBar.transform, "Cánh cụt", Vector2.zero, new Vector2(168f, 28f), 17, Color.white, TextAnchor.MiddleCenter, true);

            ctrl.petPortraitImage = CreateImg("IconPet", panelPet.transform, null, new Vector2(-202f, -14f), new Vector2(142f, 142f), true);

            // EXP Bar (equipscene/bgr_label.png + bgr_lvl_2.png + progress_bar4/5)
            var expBar = CreateImg("ExpRow", panelPet.transform, LoadSprite($"{UiRoot}/equipscene/bgr_label.png"), new Vector2(96f, 46f), new Vector2(346f, 34f), false);
            var lvBadge = CreateImg("LvBadge", expBar.transform, LoadSprite($"{UiRoot}/common/other/bgr_lvl_2.png"), new Vector2(-156f, 2f), new Vector2(47f, 46f), true);
            ctrl.petLevelBadgeText = CreateTxt("LvNum", lvBadge.transform, "1", Vector2.zero, new Vector2(36f, 24f), 18, new Color(0.19f, 0.18f, 0.18f, 1f), TextAnchor.MiddleCenter, false);

            var pbBg = CreateImg("PbBg", expBar.transform, LoadSprite($"{UiRoot}/common/progress/progress_bar4.png"), new Vector2(22f, 0f), new Vector2(236f, 18f), false);
            var pbFill = CreateImg("PbFill", pbBg.transform, LoadSprite($"{UiRoot}/common/progress/progress_bar5.png"), Vector2.zero, new Vector2(236f, 18f), false);
            pbFill.type = Image.Type.Filled; pbFill.fillMethod = Image.FillMethod.Horizontal; pbFill.fillAmount = 0.35f;
            ctrl.expFillImage = pbFill;
            ctrl.expValueText = CreateTxt("ExpTxt", pbBg.transform, "0/500", Vector2.zero, new Vector2(220f, 18f), 13, Color.white, TextAnchor.MiddleCenter, true);

            // HP & ATK Boxes
            var hpBox = CreateImg("HpBox", panelPet.transform, LoadSprite($"{UiRoot}/equipscene/bgr_label.png"), new Vector2(8f, -26f), new Vector2(164f, 34f), false);
            CreateImg("HpIco", hpBox.transform, LoadSprite($"{UiRoot}/common/icon/icon_hp.png"), new Vector2(-74f, 0f), new Vector2(36f, 36f), true);
            ctrl.hpValueText = CreateTxt("HpVal", hpBox.transform, "45", new Vector2(10f, 0f), new Vector2(110f, 28f), 18, Color.white, TextAnchor.MiddleCenter, true);

            var atkBox = CreateImg("AtkBox", panelPet.transform, LoadSprite($"{UiRoot}/equipscene/bgr_label.png"), new Vector2(194f, -26f), new Vector2(164f, 34f), false);
            CreateImg("AtkIco", atkBox.transform, LoadSprite($"{UiRoot}/common/icon/icon_atk.png"), new Vector2(-74f, 0f), new Vector2(36f, 36f), true);
            ctrl.atkValueText = CreateTxt("AtkVal", atkBox.transform, "55", new Vector2(10f, 0f), new Vector2(110f, 28f), 18, Color.white, TextAnchor.MiddleCenter, true);

            ctrl.pendingSummaryText = CreateTxt("Pending", panelPet.transform, "Chọn thức ăn bên dưới để tăng EXP cho Pet", new Vector2(96f, -86f), new Vector2(360f, 34f), 15, new Color(0.467f, 0.882f, 0.486f, 1f), TextAnchor.MiddleCenter, true);

            // Food Tray: GridView (620x126, bgr_content_7.png)
            var tray = CreateSliced("GridView", inner.transform, LoadSprite($"{UiRoot}/common/background/bgr_content_7.png"), Color.white, new Vector2(0f, -86f), new Vector2(620f, 126f));
            ctrl.fruitButtons = new Button[4];
            ctrl.fruitLabels = new Text[4];
            Sprite fBg = LoadSprite($"{UiRoot}/common/border/round_border1.png");
            for (int f = 0; f < 4; f++)
            {
                var fb = CreateBtn($"Food_{f}", tray.transform, fBg, $"Món {f + 1}", new Vector2(-216f + f * 144f, 0f), new Vector2(130f, 102f), 14, Color.white, true);
                CreateImg("FoodIco", fb.transform, LoadSprite($"{UiRoot}/consume/consume_{f + 6}.png"), new Vector2(0f, 16f), new Vector2(54f, 54f), true);
                var fl = fb.GetComponentInChildren<Text>();
                fl.rectTransform.anchoredPosition = new Vector2(0f, -28f);
                ctrl.fruitButtons[f] = fb;
                ctrl.fruitLabels[f] = fl;
            }

            // Bottom Accept Button (btn_type1_1.png) & Cancel/Close
            ctrl.confirmButton = CreateBtn("Button_Accept", inner.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_1.png"), "Hoàn tất", new Vector2(0f, -196f), new Vector2(196f, 60f), 23, Color.white, true);
            ctrl.closeButton = CreateBtn("Button_Close", content.transform, LoadSprite($"{UiRoot}/common/button/btn_close_1.png"), "", new Vector2(352f, 264f), new Vector2(62f, 64f), 18, Color.white, false);

            root.transform.SetAsLastSibling();
            root.SetActive(false);
            lobby.petFoodPanel = ctrl;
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
