#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using BoomBa.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.Editor
{
    public static class UI14ExplorationActivitiesBuilder
    {
        private const string LobbyScenePath = "Assets/_Project/Scenes/LobbyScene.unity";
        private const string UiRoot = "Assets/BoomBaAssets/UI_Original";

        [MenuItem("BoomBa/UI_14/Build Hunting, MaterialAction, SysTable & WorldBoss Cards")]
        public static void BuildUI14()
        {
            EnsureFolderSprites($"{UiRoot}/material_icons", "material_*.png");
            EnsureNineSlice($"{UiRoot}/common/background/bgr_round_7.png", new Vector4(24, 24, 24, 24));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_content_21.png", new Vector4(18, 18, 18, 18));
            EnsureNineSlice($"{UiRoot}/common/button/btn_type1_2.png", new Vector4(18, 12, 18, 12));
            AssetDatabase.Refresh();

            var scene = EditorSceneManager.OpenScene(LobbyScenePath, OpenSceneMode.Single);
            var lobby = UnityEngine.Object.FindFirstObjectByType<LobbySceneController>();
            var canvas = UnityEngine.Object.FindFirstObjectByType<Canvas>();
            if (lobby == null || canvas == null)
            {
                Debug.LogError("[UI_14] Missing LobbySceneController or Canvas!");
                return;
            }

            // Clean old UI_14 root if re-running
            var oldRoot = canvas.transform.Find("UI14_ExplorationActivities");
            if (oldRoot != null) UnityEngine.Object.DestroyImmediate(oldRoot.gameObject);

            var rootGo = new GameObject("UI14_ExplorationActivities");
            rootGo.transform.SetParent(canvas.transform, false);
            var rRt = rootGo.AddComponent<RectTransform>();
            rRt.anchorMin = Vector2.zero; rRt.anchorMax = Vector2.one;
            rRt.offsetMin = Vector2.zero; rRt.offsetMax = Vector2.zero;

            var ctrl = rootGo.AddComponent<ExplorationActivitiesController>();
            ctrl.lobby = lobby;

            // Shared sprites
            Sprite bgrRound7 = LoadSprite($"{UiRoot}/common/background/bgr_round_7.png");
            Sprite bgrContent21 = LoadSprite($"{UiRoot}/common/background/bgr_content_21.png");
            Sprite bgrChat = LoadSprite($"{UiRoot}/roomscene/bgr_chat.png");
            Sprite bgrItemLbl = LoadSprite($"{UiRoot}/equipscene/bgr_item_lable.png");
            Sprite btnClose1 = LoadSprite($"{UiRoot}/common/button/btn_close_1.png");
            Sprite btnType12 = LoadSprite($"{UiRoot}/common/button/btn_type1_2.png");
            Sprite addBtn2 = LoadSprite($"{UiRoot}/common/button/Add_btn_2.png");
            Sprite lableLock = LoadSprite($"{UiRoot}/actionscene/lable_lock.png");
            Sprite roundBorder1 = LoadSprite($"{UiRoot}/common/border/round_border1.png");
            Sprite maskRound = LoadSprite($"{UiRoot}/effect/mask_round.png");
            Sprite itemGold = LoadSprite($"{UiRoot}/common/item_gold.png");
            Sprite iconToxic = LoadSprite($"{UiRoot}/actionscene/icon_toxic.png");
            Sprite elemTable = LoadSprite($"{UiRoot}/actionscene/element_table.png");

            ctrl.bgrItemLabelSprite = bgrItemLbl;
            ctrl.itemGoldSprite = itemGold;
            ctrl.roundBorder1Sprite = roundBorder1;
            ctrl.maskRoundSprite = maskRound;
            ctrl.btnType12Sprite = btnType12;
            ctrl.iconToxicSprite = iconToxic;

            var matList = new List<Sprite>();
            if (Directory.Exists($"{UiRoot}/material_icons"))
            {
                var files = Directory.GetFiles($"{UiRoot}/material_icons", "material_*.png");
                Array.Sort(files);
                foreach (var f in files)
                {
                    var sp = LoadSprite(f.Replace("\\", "/"));
                    if (sp != null) matList.Add(sp);
                }
            }
            ctrl.materialIcons = matList.ToArray();

            Sprite[] sampleMonsters =
            {
                LoadSprite($"{UiRoot}/avatar_monster/ava_monster_1.png"),
                LoadSprite($"{UiRoot}/avatar_monster/ava_monster_3.png"),
                LoadSprite($"{UiRoot}/avatar_monster/ava_monster_6.png"),
            };

            Color goldTitle = new Color(0.992f, 0.718f, 0f, 1f); // #FDB700
            Color cyanText = new Color(0.380f, 0.976f, 1f, 1f);  // #61F9FF

            // ==================== 0. Activity Hub (action_1 / action_2 / action_3 + Ngũ Hành) ====================
            var hubRoot = CreateBackdropRoot("PopupActivityHub", rootGo.transform, new Color(0f, 0f, 0f, 0.62f), out var hubBack);
            var hubBgr = CreateSliced("Bgr", hubRoot.transform, bgrRound7, Vector2.zero, new Vector2(960f, 440f), Color.white);
            CreateTxt("Title", hubBgr.transform, "HOẠT ĐỘNG THÁM HIỂM", new Vector2(0f, 186f), new Vector2(460f, 38f), 26, goldTitle, TextAnchor.MiddleCenter, true);
            ctrl.hubCloseBtn = CreateBtn("Close", hubBgr.transform, btnClose1, "", new Vector2(448f, 192f), new Vector2(64f, 66f), 16, Color.white, false);
            ctrl.hubHuntingBtn = CreateBtn("Action1_Hunting", hubBgr.transform, LoadSprite($"{UiRoot}/actionscene/action_1.png"), "ĐI SĂN", new Vector2(-285f, 10f), new Vector2(260f, 240f), 22, Color.white, true);
            ctrl.hubMaterialBtn = CreateBtn("Action2_Material", hubBgr.transform, LoadSprite($"{UiRoot}/actionscene/action_2.png"), "TINH THẠCH", new Vector2(0f, 10f), new Vector2(260f, 240f), 22, Color.white, true);
            ctrl.hubWorldBossBtn = CreateBtn("Action3_WorldBoss", hubBgr.transform, LoadSprite($"{UiRoot}/actionscene/action_3.png"), "BOSS THẾ GIỚI", new Vector2(285f, 10f), new Vector2(260f, 240f), 22, Color.white, true);
            ctrl.hubElementTableBtn = CreateBtn("BtnSysTable", hubBgr.transform, btnType12, "Bảng Ngũ Hành", new Vector2(0f, -162f), new Vector2(240f, 54f), 20, Color.white, true);
            ctrl.activityHubRoot = hubRoot;
            ctrl.hubBackdropBtn = hubBack;
            hubRoot.SetActive(false);

            // ==================== 1. PopupHunting (835x556, bgr_round_7) ====================
            var pHunt = CreateBackdropRoot("PopupHunting", rootGo.transform, new Color(0f, 0f, 0f, 0.59f), out var hBack);
            var hBgr = CreateSliced("Bgr", pHunt.transform, bgrRound7, Vector2.zero, new Vector2(835f, 556f), Color.white);
            CreateTxt("Title", hBgr.transform, "ĐI SĂN", new Vector2(0f, 246f), new Vector2(280f, 38f), 26, goldTitle, TextAnchor.MiddleCenter, true);
            ctrl.huntingCloseBtn = CreateBtn("Close", hBgr.transform, btnClose1, "", new Vector2(394f, 250f), new Vector2(65f, 67f), 16, Color.white, false);

            var hEnemy = CreateSliced("Enemy", hBgr.transform, bgrChat, new Vector2(-199f, 152f), new Vector2(370f, 118f), Color.white);
            CreateTxt("EnemyLbl", hEnemy.transform, "Tiêu diệt", new Vector2(-110f, 40f), new Vector2(130f, 26f), 18, cyanText, TextAnchor.MiddleLeft, true);
            for (int i = 0; i < sampleMonsters.Length; i++)
                CreateImg($"M_{i}", hEnemy.transform, sampleMonsters[i], new Vector2(-100f + i * 96f, -12f), new Vector2(72f, 72f), Color.white, true);

            var hStt = CreateSliced("Label_Stt", hBgr.transform, lableLock, new Vector2(170f, 188f), new Vector2(275f, 43f), Color.white);
            ctrl.huntingAttemptsTxt = CreateTxt("SttTxt", hStt.transform, "Lượt còn lại: 3/3", Vector2.zero, new Vector2(240f, 30f), 17, Color.white, TextAnchor.MiddleCenter, true);
            ctrl.huntingAddAttemptBtn = CreateBtn("AddTimesWar", hBgr.transform, addBtn2, "", new Vector2(335f, 188f), new Vector2(48f, 48f), 14, Color.white, false);

            var hDesc = CreateSliced("Desc", hBgr.transform, bgrChat, new Vector2(198f, 126f), new Vector2(370f, 68f), Color.white);
            CreateTxt("DescTxt", hDesc.transform, "* Cấp VIP càng cao số lượt tham gia càng nhiều.", Vector2.zero, new Vector2(350f, 56f), 17, cyanText, TextAnchor.MiddleCenter, true);

            var hScroll = CreateSliced("Gate", hBgr.transform, bgrContent21, new Vector2(0f, -92f), new Vector2(773f, 318f), Color.white);
            hScroll.AddComponent<RectMask2D>();
            var hSr = hScroll.AddComponent<ScrollRect>(); hSr.horizontal = false; hSr.vertical = true; hSr.scrollSensitivity = 35f;
            var hGrid = CreateGridContent("GateList", hScroll.transform, new Vector2(745f, 130f), new Vector2(0f, 10f), 1);
            hSr.content = hGrid; hSr.viewport = hScroll.GetComponent<RectTransform>();
            ctrl.huntingStatusTxt = CreateTxt("Status", hBgr.transform, "", new Vector2(0f, -264f), new Vector2(760f, 24f), 15, Color.yellow, TextAnchor.MiddleCenter, true);

            ctrl.popupHunting = pHunt;
            ctrl.huntingBackdropBtn = hBack;
            ctrl.huntingGateListContent = hGrid;
            pHunt.SetActive(false);

            // ==================== 2. PopupMaterialAction (898x577, bgr_round_7) ====================
            var pMat = CreateBackdropRoot("PopupMaterialAction", rootGo.transform, new Color(0f, 0f, 0f, 0.59f), out var mBack);
            var mBgr = CreateSliced("Bgr", pMat.transform, bgrRound7, Vector2.zero, new Vector2(898f, 577f), Color.white);
            CreateTxt("Title", mBgr.transform, "TINH THẠCH", new Vector2(0f, 250f), new Vector2(300f, 38f), 26, goldTitle, TextAnchor.MiddleCenter, true);
            ctrl.materialCloseBtn = CreateBtn("Close", mBgr.transform, btnClose1, "", new Vector2(422f, 256f), new Vector2(65f, 67f), 16, Color.white, false);

            var mEnemy = CreateSliced("Enemy", mBgr.transform, bgrChat, new Vector2(-232f, 160f), new Vector2(370f, 118f), Color.white);
            CreateTxt("EnemyLbl", mEnemy.transform, "Mục tiêu", new Vector2(-110f, 40f), new Vector2(130f, 26f), 18, cyanText, TextAnchor.MiddleLeft, true);
            for (int i = 0; i < sampleMonsters.Length; i++)
                CreateImg($"M_{i}", mEnemy.transform, sampleMonsters[i], new Vector2(-100f + i * 96f, -12f), new Vector2(72f, 72f), Color.white, true);

            var mStt = CreateSliced("Label_Stt", mBgr.transform, lableLock, new Vector2(188f, 196f), new Vector2(275f, 43f), Color.white);
            ctrl.materialAttemptsTxt = CreateTxt("SttTxt", mStt.transform, "Lượt còn lại: 3/3", Vector2.zero, new Vector2(240f, 30f), 17, Color.white, TextAnchor.MiddleCenter, true);
            ctrl.materialAddAttemptBtn = CreateBtn("AddTimesWar", mBgr.transform, addBtn2, "", new Vector2(354f, 196f), new Vector2(48f, 48f), 14, Color.white, false);

            var mDesc = CreateSliced("Desc", mBgr.transform, bgrChat, new Vector2(219f, 134f), new Vector2(370f, 68f), Color.white);
            CreateTxt("DescTxt", mDesc.transform, "* Thu thập Tinh Thạch nâng cấp Bom & Trang bị.", Vector2.zero, new Vector2(350f, 56f), 17, cyanText, TextAnchor.MiddleCenter, true);

            var mScroll = CreateSliced("GridPanel", mBgr.transform, bgrContent21, new Vector2(0f, -92f), new Vector2(846f, 344f), Color.white);
            mScroll.AddComponent<RectMask2D>();
            var mSr = mScroll.AddComponent<ScrollRect>(); mSr.horizontal = false; mSr.vertical = true; mSr.scrollSensitivity = 35f;
            var mGrid = CreateGridContent("MatGateList", mScroll.transform, new Vector2(819f, 130f), new Vector2(0f, 10f), 1);
            mSr.content = mGrid; mSr.viewport = mScroll.GetComponent<RectTransform>();
            ctrl.materialStatusTxt = CreateTxt("Status", mBgr.transform, "", new Vector2(0f, -274f), new Vector2(820f, 24f), 15, Color.yellow, TextAnchor.MiddleCenter, true);

            ctrl.popupMaterialAction = pMat;
            ctrl.materialBackdropBtn = mBack;
            ctrl.materialGateListContent = mGrid;
            pMat.SetActive(false);

            // ==================== 3. PopupSysTable (539x339, element_table.png + 5 elements) ====================
            var pSys = CreateBackdropRoot("PopupSysTable", rootGo.transform, new Color(0f, 0f, 0f, 0.55f), out var sBack);
            var sImg = CreateImg("Image", pSys.transform, elemTable, Vector2.zero, new Vector2(539f, 339f), Color.white, false);
            sImg.raycastTarget = true;
            ctrl.sysTableCloseBtn = CreateBtn("Close", sImg.transform, btnClose1, "", new Vector2(261f, 166f), new Vector2(60f, 60f), 16, Color.white, false);

            Color darkLbl = new Color(0.196f, 0.196f, 0.196f, 1f); // #323232
            string[] elemNames = { "Lửa", "Đất", "Sét", "Nước", "Cây" };
            float[] elemYs = { 104.4f, 57.9f, 7.6f, -43.1f, -91.6f };
            for (int i = 0; i < 5; i++)
                CreateTxt($"Elem_{i}", sImg.transform, elemNames[i], new Vector2(-96.1f, elemYs[i]), new Vector2(120f, 30f), 20, darkLbl, TextAnchor.MiddleCenter, false);
            CreateTxt("CounterLbl", sImg.transform, "Khắc chế", new Vector2(164.5f, -121.8f), new Vector2(140f, 30f), 19, darkLbl, TextAnchor.MiddleCenter, false);

            ctrl.popupSysTable = pSys;
            ctrl.sysTableBackdropBtn = sBack;
            pSys.SetActive(false);

            // ==================== 4. Upgrade PopupWorldBoss Top 5 Cards (ItemWorldBoss 655x110) ====================
            if (lobby.worldBossPanel != null)
            {
                var wbRoot = lobby.worldBossPanel.transform;
                var oldShowcase = wbRoot.Find("UI14_ItemWorldBossShowcase");
                if (oldShowcase != null) UnityEngine.Object.DestroyImmediate(oldShowcase.gameObject);
                // Keep WorldBossPanel clean; its leaderboard already renders cyan Top 5 and reward modal from UI_05
            }

            EditorUtility.SetDirty(ctrl);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, LobbyScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log($"[UI_14] Built PopupActivityHub, PopupHunting, PopupMaterialAction ({matList.Count} material icons) & PopupSysTable!");
        }

        private static RectTransform CreateGridContent(string name, Transform parent, Vector2 cellSize, Vector2 spacing, int cols)
        {
            var go = new GameObject(name); go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = new Vector2(cellSize.x + 20f, 300f);
            var glg = go.AddComponent<GridLayoutGroup>();
            glg.cellSize = cellSize; glg.spacing = spacing;
            glg.padding = new RectOffset(10, 10, 10, 10);
            glg.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            glg.constraintCount = cols;
            go.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            return rt;
        }

        private static GameObject CreateBackdropRoot(string name, Transform parent, Color col, out Button backdropBtn)
        {
            var go = new GameObject(name); go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>(); rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            var im = go.AddComponent<Image>(); im.color = col;
            backdropBtn = go.AddComponent<Button>(); backdropBtn.targetGraphic = im;
            return go;
        }

        private static GameObject CreateSliced(string name, Transform parent, Sprite sp, Vector2 pos, Vector2 size, Color col)
        {
            var go = new GameObject(name); go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = size;
            var im = go.AddComponent<Image>(); im.sprite = sp; im.type = sp != null ? Image.Type.Sliced : Image.Type.Simple; im.color = col;
            return go;
        }

        private static Image CreateImg(string name, Transform parent, Sprite sp, Vector2 pos, Vector2 size, Color col, bool aspect)
        {
            var go = new GameObject(name); go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = size;
            var im = go.AddComponent<Image>(); im.sprite = sp; im.color = col; im.preserveAspect = aspect; im.raycastTarget = false;
            return im;
        }

        private static Text CreateTxt(string name, Transform parent, string text, Vector2 pos, Vector2 size, int fs, Color col, TextAnchor align, bool outline)
        {
            var go = new GameObject(name); go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = size;
            var t = go.AddComponent<Text>(); t.text = text; t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            t.fontSize = fs; t.fontStyle = FontStyle.Bold; t.alignment = align; t.color = col; t.raycastTarget = false;
            if (outline) { var o = go.AddComponent<Outline>(); o.effectColor = Color.black; o.effectDistance = new Vector2(1.4f, -1.4f); }
            return t;
        }

        private static Button CreateBtn(string name, Transform parent, Sprite sp, string label, Vector2 pos, Vector2 size, int fs, Color col, bool outline)
        {
            var go = new GameObject(name); go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = size;
            var im = go.AddComponent<Image>(); im.sprite = sp;
            im.type = (sp != null && sp.border != Vector4.zero) ? Image.Type.Sliced : Image.Type.Simple;
            im.preserveAspect = (sp != null && sp.border == Vector4.zero);
            var btn = go.AddComponent<Button>(); btn.targetGraphic = im;
            if (!string.IsNullOrEmpty(label)) CreateTxt("Lbl", go.transform, label, Vector2.zero, size - new Vector2(8f, 4f), fs, col, TextAnchor.MiddleCenter, outline);
            return btn;
        }

        private static void EnsureFolderSprites(string folder, string pattern)
        {
            if (!Directory.Exists(folder)) return;
            foreach (var f in Directory.GetFiles(folder, pattern))
            {
                string p = f.Replace("\\", "/");
                var imp = AssetImporter.GetAtPath(p) as TextureImporter;
                if (imp == null) continue;
                bool dirty = false;
                if (imp.textureType != TextureImporterType.Sprite) { imp.textureType = TextureImporterType.Sprite; dirty = true; }
                if (imp.spriteImportMode != SpriteImportMode.Single) { imp.spriteImportMode = SpriteImportMode.Single; dirty = true; }
                if (dirty) imp.SaveAndReimport();
            }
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

        private static Sprite LoadSprite(string path)
        {
            var sp = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sp != null) return sp;
            var imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp != null) { imp.textureType = TextureImporterType.Sprite; imp.spriteImportMode = SpriteImportMode.Single; imp.SaveAndReimport(); sp = AssetDatabase.LoadAssetAtPath<Sprite>(path); }
            return sp;
        }
    }
}
#endif
