#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using BoomBa.UI;
using Spine.Unity;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.Editor
{
    public static class UI11UfoAndChooseEquipBuilder
    {
        private const string LobbyScenePath = "Assets/_Project/Scenes/LobbyScene.unity";
        private const string UiRoot = "Assets/BoomBaAssets/UI_Original";

        [MenuItem("BoomBa/UI_11/Build Tab 7 UFO, PopupUFO, ChooseEquip & BoomAll")]
        public static void BuildUI11()
        {
            EnsureNineSlice($"{UiRoot}/common/background/bgr_content_7.png", new Vector4(16, 16, 16, 16));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_content_15.png", new Vector4(16, 16, 16, 16));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_content_16.png", new Vector4(16, 16, 16, 16));
            EnsureFolderSprites($"{UiRoot}/ufo_icons", "ico_ufo_*.png");
            EnsureFolderSprites($"{UiRoot}/consume", "consume_*.png");

            // Build 5 UFO SkeletonDataAssets (3.4.02, URP 2D Sprite-Unlit-Default)
            var ufoSkels = new SkeletonDataAsset[5];
            for (int i = 1; i <= 5; i++)
                ufoSkels[i - 1] = BuildSpineSkeletonData($"Assets/BoomBaAssets/Spine/UFO/{i}", $"UFO{i}");

            // Also ensure Eff_uppet is wired on EquipSubPopupsController if present
            var effUppet = AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>("Assets/BoomBaAssets/Spine/VFX/arrow_pet/Eff_uppet_SkeletonData.asset");
            AssetDatabase.Refresh();

            var scene = EditorSceneManager.OpenScene(LobbyScenePath, OpenSceneMode.Single);
            var lobby = Object.FindFirstObjectByType<LobbySceneController>();
            if (lobby == null || lobby.equipPanel == null)
            {
                Debug.LogError("[UI_11] Missing LobbySceneController or EquipPanelController!");
                return;
            }

            var equipCtrl = lobby.equipPanel;
            var equipGo = equipCtrl.gameObject;

            var sub = equipGo.GetComponent<EquipSubPopupsController>();
            if (sub != null && sub.effUppetSpine != null && effUppet != null)
            {
                sub.effUppetSpine.skeletonDataAsset = effUppet;
                if (effUppet.atlasAssets != null && effUppet.atlasAssets.Length > 0 && effUppet.atlasAssets[0].materials.Length > 0)
                    sub.effUppetSpine.material = effUppet.atlasAssets[0].materials[0];
            }

            // 1. Expand TabBar from 6 Tabs to 7 Tabs (+ "Thú cưỡi")
            var bgr = equipGo.transform.Find("Bgr");
            var tabBar = bgr != null ? bgr.Find("TabBar") : null;
            if (tabBar != null)
            {
                for (int i = tabBar.childCount - 1; i >= 0; i--)
                    Object.DestroyImmediate(tabBar.GetChild(i).gameObject);

                string[] tabNames = { "Nhân vật", "Bom", "Thú cưng", "Trang phục", "Phụ kiện", "Danh hiệu", "Thú cưỡi" };
                equipCtrl.sixTabButtons = new Button[7];
                for (int i = 0; i < 7; i++)
                {
                    float tx = -426f + i * 141f;
                    var tb = CreateBtn($"Tab_{i}", tabBar, i == 0 ? equipCtrl.tabOnSprite : equipCtrl.tabOffSprite, tabNames[i], new Vector2(tx, 10f), new Vector2(137f, 50f), 17, new Color(0.28f, 0.14f, 0.04f, 1f), false);
                    tb.GetComponent<Image>().color = i == 0 ? new Color(1f, 0.78f, 0.08f, 1f) : new Color(0.86f, 0.76f, 0.64f, 1f);
                    equipCtrl.sixTabButtons[i] = tb;
                }
            }

            // 2. Add LeftUfoSpine below LeftHeroSpine on PanelCharacter
            var ufoCtrl = equipGo.GetComponent<UfoAndChooseEquipController>();
            if (ufoCtrl == null) ufoCtrl = equipGo.AddComponent<UfoAndChooseEquipController>();
            ufoCtrl.equipPanel = equipCtrl;
            ufoCtrl.ufoSkeletons = ufoSkels;
            ufoCtrl.ufoIcons = new Sprite[5];
            for (int i = 1; i <= 5; i++)
                ufoCtrl.ufoIcons[i - 1] = LoadSprite($"{UiRoot}/ufo_icons/ico_ufo_{i}.png");

            var panelChar = bgr?.Find("Brg_Content/PanelCharacter");
            if (panelChar != null)
            {
                var oldUfo = panelChar.Find("LeftUfoSpine");
                if (oldUfo != null) Object.DestroyImmediate(oldUfo.gameObject);
                ufoCtrl.leftUfoSpine = CreateSpineGraphic("LeftUfoSpine", panelChar, ufoSkels[0], "Idle", new Vector2(0f, -10f), 0.75f);
                if (equipCtrl.leftHeroSpine != null)
                    ufoCtrl.leftUfoSpine.transform.SetSiblingIndex(equipCtrl.leftHeroSpine.transform.GetSiblingIndex());
            }

            // Remove old UI_11 popups if rebuilding
            foreach (var n in new[] { "PopupUFO", "PopupChooseEquip", "PopupBoomAll" })
            {
                var ex = equipGo.transform.Find(n);
                if (ex != null) Object.DestroyImmediate(ex.gameObject);
            }

            // Shared sprites
            Sprite bgrRound1 = LoadSprite($"{UiRoot}/common/background/bgr_round_1.png");
            Sprite bgrRound4 = LoadSprite($"{UiRoot}/common/background/bgr_round_4.png");
            Sprite bgrContent1 = LoadSprite($"{UiRoot}/common/background/bgr_content_1.png");
            Sprite bgrContent7 = LoadSprite($"{UiRoot}/common/background/bgr_content_7.png");
            Sprite bgrContent15 = LoadSprite($"{UiRoot}/common/background/bgr_content_15.png");
            Sprite bgrContent16 = LoadSprite($"{UiRoot}/common/background/bgr_content_16.png");
            Sprite btnClose1 = LoadSprite($"{UiRoot}/common/button/btn_close_1.png");
            Sprite btnType1 = LoadSprite($"{UiRoot}/common/button/btn_type1_1.png");
            Sprite maskRound = LoadSprite($"{UiRoot}/effect/mask_round.png");
            Sprite roundBorder1 = LoadSprite($"{UiRoot}/common/border/round_border1.png");
            Sprite bgrLabel = LoadSprite($"{UiRoot}/equipscene/bgr_label.png");
            Sprite progBg = LoadSprite($"{UiRoot}/common/progress/progress_bar4.png");
            Sprite progFill = LoadSprite($"{UiRoot}/common/progress/progress_bar5.png");
            Sprite hpIco = LoadSprite($"{UiRoot}/common/icon/icon_hp.png");
            Sprite atkIco = LoadSprite($"{UiRoot}/common/icon/icon_atk.png");

            ufoCtrl.bgrItemLabelSprite = LoadSprite($"{UiRoot}/equipscene/bgr_item_lable.png");
            ufoCtrl.labelSymbolSprite = LoadSprite($"{UiRoot}/equipscene/label_symbol.png");
            ufoCtrl.btnJoinSprite = LoadSprite($"{UiRoot}/equipscene/btn_join.png");
            ufoCtrl.gemSprite = LoadSprite($"{UiRoot}/common/icon/gem.png");
            ufoCtrl.hpIconSprite = hpIco;
            ufoCtrl.atkIconSprite = atkIco;
            ufoCtrl.infoSymbolSprite = LoadSprite($"{UiRoot}/equipscene/info_symbol.png");
            ufoCtrl.focusItem2Sprite = LoadSprite($"{UiRoot}/common/focus/focus_item_2.png");
            ufoCtrl.maskRoundSprite = maskRound;
            ufoCtrl.roundBorder1Sprite = roundBorder1;
            ufoCtrl.bgrContent6Sprite = LoadSprite($"{UiRoot}/common/background/bgr_content_6.png");
            ufoCtrl.bgrRound4Sprite = bgrRound4;
            ufoCtrl.bgrLabelSprite = bgrLabel;
            ufoCtrl.bgrLvl1Sprite = LoadSprite($"{UiRoot}/common/other/bgr_lvl_1.png");

            var consumeList = new List<Sprite>();
            if (Directory.Exists($"{UiRoot}/consume"))
            {
                var files = Directory.GetFiles($"{UiRoot}/consume", "consume_*.png");
                System.Array.Sort(files);
                foreach (var f in files)
                {
                    var sp = LoadSprite(f.Replace("\\", "/"));
                    if (sp != null) consumeList.Add(sp);
                }
            }
            ufoCtrl.consumeItemSprites = consumeList.ToArray();

            // ==================== 3. PopupUFO (740x520.8) ====================
            var pUfo = CreateBackdropRoot("PopupUFO", equipGo.transform, new Color(0f, 0f, 0f, 0.71f), out var ufoBackBtn);
            var uContent = CreateSliced("Content", pUfo.transform, bgrRound1, Vector2.zero, new Vector2(740f, 520.8f), Color.white);
            CreateSliced("BgrContent", uContent.transform, bgrContent1, Vector2.zero, new Vector2(690f, 470.8f), Color.white);

            // PanelUFO (630x240)
            var uPanel = CreateSliced("PanelUFO", uContent.transform, bgrRound4, new Vector2(0f, 96f), new Vector2(630f, 240f), Color.white);
            ufoCtrl.popupUfoSpine = CreateSpineGraphic("aniUfo", uPanel.transform, ufoSkels[0], "Idle", new Vector2(-210f, -20f), 1.15f);
            ufoCtrl.popupUfoNameTxt = CreateTxt("NameUFO", uPanel.transform, "Đĩa bay (Lv.1)", new Vector2(60f, 76f), new Vector2(340f, 34f), 20, new Color(0.28f, 0.14f, 0.04f, 1f), TextAnchor.MiddleLeft, false);

            var uExpBar = CreateSliced("Level", uPanel.transform, bgrLabel, new Vector2(86f, 26f), new Vector2(343f, 30f), Color.white);
            var uExpBg = CreateSliced("ExpBgr", uExpBar.transform, progBg, Vector2.zero, new Vector2(320f, 16f), Color.white);
            var uExpFillGo = new GameObject("Fill");
            uExpFillGo.transform.SetParent(uExpBg.transform, false);
            var ufrt = uExpFillGo.AddComponent<RectTransform>();
            ufrt.anchorMin = Vector2.zero; ufrt.anchorMax = new Vector2(0.3f, 1f);
            ufrt.offsetMin = Vector2.one; ufrt.offsetMax = -Vector2.one;
            var ufImg = uExpFillGo.AddComponent<Image>();
            ufImg.sprite = progFill; ufImg.type = Image.Type.Sliced;
            ufoCtrl.popupUfoExpFill = ufImg;
            ufoCtrl.popupUfoExpTxt = CreateTxt("ExpTxt", uExpBg.transform, "25/100", Vector2.zero, new Vector2(310f, 20f), 13, Color.white, TextAnchor.MiddleCenter, true);
            ufoCtrl.popupUfoExpDeltaTxt = CreateTxt("ExpDelta", uExpBar.transform, "", new Vector2(180f, 22f), new Vector2(90f, 24f), 16, new Color(0.467f, 0.882f, 0.486f, 1f), TextAnchor.MiddleLeft, true);

            var uHpBar = CreateSliced("Hp", uPanel.transform, bgrLabel, new Vector2(0f, -44f), new Vector2(160f, 30f), Color.white);
            CreateImg("HpIco", uHpBar.transform, hpIco, new Vector2(-68f, 0f), new Vector2(36f, 35f), Color.white, true);
            ufoCtrl.popupUfoHpTxt = CreateTxt("HpVal", uHpBar.transform, "20", new Vector2(12f, 0f), new Vector2(106f, 24f), 18, Color.white, TextAnchor.MiddleCenter, true);

            var uAtkBar = CreateSliced("Atk", uPanel.transform, bgrLabel, new Vector2(186f, -44f), new Vector2(160f, 30f), Color.white);
            CreateImg("AtkIco", uAtkBar.transform, atkIco, new Vector2(-68f, 0f), new Vector2(36f, 35f), Color.white, true);
            ufoCtrl.popupUfoAtkTxt = CreateTxt("AtkVal", uAtkBar.transform, "20", new Vector2(12f, 0f), new Vector2(106f, 24f), 18, Color.white, TextAnchor.MiddleCenter, true);

            // GridView (620x125, bgr_content_7)
            var uGridBg = CreateSliced("GridView", uContent.transform, bgrContent7, new Vector2(0f, -94f), new Vector2(620f, 125f), Color.white);
            var uGlg = uGridBg.AddComponent<GridLayoutGroup>();
            uGlg.cellSize = new Vector2(100f, 100f);
            uGlg.spacing = new Vector2(14f, 0f);
            uGlg.childAlignment = TextAnchor.MiddleCenter;

            var uClose = CreateBtn("Button_Close", uContent.transform, btnClose1, "", Vector2.zero, new Vector2(60f, 62f), 18, Color.white, false);
            var ucRt = uClose.GetComponent<RectTransform>();
            ucRt.anchorMin = ucRt.anchorMax = new Vector2(1f, 1f);
            ucRt.anchoredPosition = new Vector2(-8f, -16f);

            ufoCtrl.popupUfo = pUfo;
            ufoCtrl.ufoBackdropBtn = ufoBackBtn;
            ufoCtrl.ufoCloseBtn = uClose;
            ufoCtrl.ufoAcceptBtn = CreateBtn("Button_Accept", uContent.transform, btnType1, "Đồng ý", new Vector2(0f, -199f), new Vector2(190f, 60f), 24, Color.white, true);
            ufoCtrl.popupUfoMaterialGrid = uGridBg.GetComponent<RectTransform>();
            pUfo.SetActive(false);

            // ==================== 4. PopupChooseEquip (725x500) ====================
            var pChoose = CreateBackdropRoot("PopupChooseEquip", equipGo.transform, new Color(0f, 0f, 0f, 0.39f), out var chBackBtn);
            var cBgr = CreateSliced("Bgr", pChoose.transform, bgrRound1, Vector2.zero, new Vector2(725f, 500f), Color.white);
            CreateSliced("bgr", cBgr.transform, bgrContent1, new Vector2(0f, -18f), new Vector2(677f, 420f), Color.white);
            CreateTxt("BoardName", cBgr.transform, "TRANG BỊ TRẬN", new Vector2(0f, 214f), new Vector2(360f, 40f), 28, Color.white, TextAnchor.MiddleCenter, true);

            var cClose = CreateBtn("Button_Close", cBgr.transform, btnClose1, "", Vector2.zero, new Vector2(64f, 66f), 18, Color.white, false);
            var ccRt = cClose.GetComponent<RectTransform>();
            ccRt.anchorMin = ccRt.anchorMax = new Vector2(1f, 1f);
            ccRt.anchoredPosition = new Vector2(-16f, -20f);

            // bgr_slot (240x120, bgr_content_15) with Slot1 & Slot2 (90x90)
            var slotBg = CreateSliced("bgr_slot", cBgr.transform, bgrContent15, new Vector2(0f, 118f), new Vector2(240f, 120f), Color.white);
            ufoCtrl.slot1Btn = CreateBtn("Slot1", slotBg.transform, maskRound, "", new Vector2(-52.7f, 0f), new Vector2(90f, 90f), 14, Color.white, false);
            ufoCtrl.slot1Icon = CreateImg("Icon", ufoCtrl.slot1Btn.transform, null, Vector2.zero, new Vector2(72f, 72f), Color.white, true);
            CreateImg("Border", ufoCtrl.slot1Btn.transform, roundBorder1, Vector2.zero, new Vector2(92f, 92f), Color.white, true);

            ufoCtrl.slot2Btn = CreateBtn("Slot2", slotBg.transform, maskRound, "", new Vector2(53.3f, 0f), new Vector2(90f, 90f), 14, Color.white, false);
            ufoCtrl.slot2Icon = CreateImg("Icon", ufoCtrl.slot2Btn.transform, null, Vector2.zero, new Vector2(72f, 72f), Color.white, true);
            CreateImg("Border", ufoCtrl.slot2Btn.transform, roundBorder1, Vector2.zero, new Vector2(92f, 92f), Color.white, true);

            ufoCtrl.chooseToastTxt = CreateTxt("Toast", cBgr.transform, "Chọn tối đa 2 vật phẩm tiêu hao mang vào trận", new Vector2(0f, 44f), new Vector2(620f, 26f), 16, new Color(0.28f, 0.14f, 0.04f, 1f), TextAnchor.MiddleCenter, false);

            // Scroll_Item (630x250, bgr_content_16)
            var cScroll = CreateSliced("Scroll_Item", cBgr.transform, bgrContent16, new Vector2(0f, -94f), new Vector2(630f, 250f), Color.white);
            cScroll.AddComponent<RectMask2D>();
            var cSr = cScroll.AddComponent<ScrollRect>();
            cSr.horizontal = false; cSr.vertical = true; cSr.scrollSensitivity = 35f;

            var cGrid = new GameObject("GridItem");
            cGrid.transform.SetParent(cScroll.transform, false);
            var cgRt = cGrid.AddComponent<RectTransform>();
            cgRt.anchorMin = new Vector2(0.5f, 1f); cgRt.anchorMax = new Vector2(0.5f, 1f);
            cgRt.pivot = new Vector2(0.5f, 1f);
            cgRt.anchoredPosition = Vector2.zero;
            cgRt.sizeDelta = new Vector2(610f, 240f);
            var cGlg = cGrid.AddComponent<GridLayoutGroup>();
            cGlg.cellSize = new Vector2(100f, 100f);
            cGlg.spacing = new Vector2(10f, 10f);
            cGlg.padding = new RectOffset(20, 20, 14, 14);
            cGlg.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            cGlg.constraintCount = 5;
            cGrid.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            cSr.content = cgRt; cSr.viewport = cScroll.GetComponent<RectTransform>();

            ufoCtrl.popupChooseEquip = pChoose;
            ufoCtrl.chooseBackdropBtn = chBackBtn;
            ufoCtrl.chooseCloseBtn = cClose;
            ufoCtrl.chooseGridContent = cgRt;
            pChoose.SetActive(false);

            // ==================== 5. PopupBoomAll (780x460, Grid 340x130) ====================
            var pBoom = CreateBackdropRoot("PopupBoomAll", equipGo.transform, new Color(0f, 0f, 0f, 0.50f), out var bBackBtn);
            var bContent = CreateSliced("Content", pBoom.transform, bgrRound1, Vector2.zero, new Vector2(780f, 460f), Color.white);
            var bScroll = CreateSliced("ScrollView", bContent.transform, bgrContent1, Vector2.zero, new Vector2(740f, 420f), Color.white);
            bScroll.AddComponent<RectMask2D>();
            var bSr = bScroll.AddComponent<ScrollRect>();
            bSr.horizontal = false; bSr.vertical = true; bSr.scrollSensitivity = 35f;

            var bGrid = new GameObject("gGroup");
            bGrid.transform.SetParent(bScroll.transform, false);
            var bgRt = bGrid.AddComponent<RectTransform>();
            bgRt.anchorMin = new Vector2(0.5f, 1f); bgRt.anchorMax = new Vector2(0.5f, 1f);
            bgRt.pivot = new Vector2(0.5f, 1f);
            bgRt.anchoredPosition = Vector2.zero;
            bgRt.sizeDelta = new Vector2(720f, 400f);
            var bGlg = bGrid.AddComponent<GridLayoutGroup>();
            bGlg.cellSize = new Vector2(340f, 130f);
            bGlg.spacing = new Vector2(10f, 10f);
            bGlg.padding = new RectOffset(15, 15, 14, 14);
            bGlg.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            bGlg.constraintCount = 2;
            bGrid.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            bSr.content = bgRt; bSr.viewport = bScroll.GetComponent<RectTransform>();

            var bClose = CreateBtn("Close", bContent.transform, btnClose1, "", Vector2.zero, new Vector2(64f, 66f), 18, Color.white, false);
            var bcRt = bClose.GetComponent<RectTransform>();
            bcRt.anchorMin = bcRt.anchorMax = new Vector2(1f, 1f);
            bcRt.anchoredPosition = new Vector2(-7f, -4.1f);

            ufoCtrl.popupBoomAll = pBoom;
            ufoCtrl.boomAllBackdropBtn = bBackBtn;
            ufoCtrl.boomAllCloseBtn = bClose;
            ufoCtrl.boomAllGridContent = bgRt;
            pBoom.SetActive(false);

            EditorUtility.SetDirty(equipCtrl);
            EditorUtility.SetDirty(ufoCtrl);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, LobbyScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log($"[UI_11] Built 7-Tab PopupEquip + 5 UFO Spines + PopupUFO + PopupChooseEquip ({consumeList.Count} items) + PopupBoomAll!");
        }

        private static SkeletonDataAsset BuildSpineSkeletonData(string folder, string baseName)
        {
            string skelPath = $"{folder}/{baseName}_SkeletonData.asset";
            var existing = AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>(skelPath);
            if (existing != null) return existing;

            AssetDatabase.Refresh();
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>($"{folder}/{baseName}.png");
            var atlasTxt = AssetDatabase.LoadAssetAtPath<TextAsset>($"{folder}/{baseName}.atlas.txt");
            var jsonTxt = AssetDatabase.LoadAssetAtPath<TextAsset>($"{folder}/{baseName}.json");
            if (tex == null || atlasTxt == null || jsonTxt == null) return null;

            string matPath = $"{folder}/{baseName}_Material.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (mat == null)
            {
                var shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default") ?? Shader.Find("Sprites/Default");
                mat = new Material(shader);
                mat.mainTexture = tex;
                AssetDatabase.CreateAsset(mat, matPath);
            }

            string atlasPath = $"{folder}/{baseName}_Atlas.asset";
            var atlas = AssetDatabase.LoadAssetAtPath<AtlasAsset>(atlasPath);
            if (atlas == null)
            {
                atlas = ScriptableObject.CreateInstance<AtlasAsset>();
                atlas.atlasFile = atlasTxt;
                atlas.materials = new[] { mat };
                AssetDatabase.CreateAsset(atlas, atlasPath);
            }

            var skel = ScriptableObject.CreateInstance<SkeletonDataAsset>();
            skel.atlasAssets = new[] { atlas };
            skel.skeletonJSON = jsonTxt;
            skel.scale = 0.01f;
            AssetDatabase.CreateAsset(skel, skelPath);
            AssetDatabase.SaveAssets();
            return skel;
        }

        private static SkeletonGraphic CreateSpineGraphic(string name, Transform parent, SkeletonDataAsset data, string anim, Vector2 pos, float scale)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.localScale = new Vector3(scale, scale, 1f);
            var sg = go.AddComponent<SkeletonGraphic>();
            sg.raycastTarget = false;
            if (data != null)
            {
                sg.skeletonDataAsset = data;
                if (data.atlasAssets != null && data.atlasAssets.Length > 0 && data.atlasAssets[0] != null &&
                    data.atlasAssets[0].materials != null && data.atlasAssets[0].materials.Length > 0)
                    sg.material = data.atlasAssets[0].materials[0];
                sg.startingAnimation = anim;
                sg.startingLoop = true;
            }
            return sg;
        }

        private static GameObject CreateBackdropRoot(string name, Transform parent, Color col, out Button backdropBtn)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            var im = go.AddComponent<Image>();
            im.color = col;
            backdropBtn = go.AddComponent<Button>();
            backdropBtn.targetGraphic = im;
            return go;
        }

        private static GameObject CreateSliced(string name, Transform parent, Sprite sp, Vector2 pos, Vector2 size, Color col)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = pos; rt.sizeDelta = size;
            var im = go.AddComponent<Image>();
            im.sprite = sp; im.type = sp != null ? Image.Type.Sliced : Image.Type.Simple;
            im.color = col;
            return go;
        }

        private static Image CreateImg(string name, Transform parent, Sprite sp, Vector2 pos, Vector2 size, Color col, bool aspect)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = pos; rt.sizeDelta = size;
            var im = go.AddComponent<Image>();
            im.sprite = sp; im.color = col; im.preserveAspect = aspect; im.raycastTarget = false;
            return im;
        }

        private static Text CreateTxt(string name, Transform parent, string text, Vector2 pos, Vector2 size, int fs, Color col, TextAnchor align, bool outline)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = pos; rt.sizeDelta = size;
            var t = go.AddComponent<Text>();
            t.text = text;
            t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            t.fontSize = fs; t.fontStyle = FontStyle.Bold;
            t.alignment = align; t.color = col; t.raycastTarget = false;
            if (outline)
            {
                var o = go.AddComponent<Outline>();
                o.effectColor = Color.black; o.effectDistance = new Vector2(1.4f, -1.4f);
            }
            return t;
        }

        private static Button CreateBtn(string name, Transform parent, Sprite sp, string label, Vector2 pos, Vector2 size, int fs, Color col, bool outline)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = pos; rt.sizeDelta = size;
            var im = go.AddComponent<Image>();
            im.sprite = sp; im.type = (sp != null && sp.border != Vector4.zero) ? Image.Type.Sliced : Image.Type.Simple;
            im.preserveAspect = (sp != null && sp.border == Vector4.zero);
            var btn = go.AddComponent<Button>();
            btn.targetGraphic = im;
            if (!string.IsNullOrEmpty(label))
                CreateTxt("Lbl", go.transform, label, Vector2.zero, size - new Vector2(8f, 4f), fs, col, TextAnchor.MiddleCenter, outline);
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
            if (imp.spriteImportMode != SpriteImportMode.Single) { imp.spriteImportMode = SpriteImportMode.Single; dirty = true; }
            if (imp.spriteBorder != border) { imp.spriteBorder = border; dirty = true; }
            if (dirty) imp.SaveAndReimport();
        }

        private static Sprite LoadSprite(string path)
        {
            var sp = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sp != null) return sp;
            var imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp != null)
            {
                imp.textureType = TextureImporterType.Sprite;
                imp.spriteImportMode = SpriteImportMode.Single;
                imp.SaveAndReimport();
                sp = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            }
            return sp;
        }
    }
}
#endif
