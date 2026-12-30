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
    public static class UI02EquipPopupBuilder
    {
        private const string LobbyScenePath = "Assets/_Project/Scenes/LobbyScene.unity";
        private const string UiRoot = "Assets/BoomBaAssets/UI_Original";
        private const string GadgetIconDir = "Assets/BoomBaAssets/UI_Original/gadget_icons";

        [MenuItem("BoomBa/UI_02/Build PopupEquip Exact 5 Refs")]
        public static void BuildPopupEquip()
        {
            // Ensure 9-slice borders & Sprite settings on all Section 1B assets
            EnsureNineSlice($"{UiRoot}/common/background/bgr_round_1.png", new Vector4(24, 24, 24, 24));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_content_1.png", new Vector4(20, 20, 20, 20));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_content_2.png", new Vector4(20, 20, 20, 20));
            EnsureNineSlice($"{UiRoot}/equipscene/bgr_char.png", new Vector4(16, 16, 16, 16));
            EnsureSingleSprite($"{UiRoot}/common/other/bgr_lvl_1.png");
            if (Directory.Exists(GadgetIconDir))
            {
                foreach (var f in Directory.GetFiles(GadgetIconDir, "gadget_*.png"))
                    EnsureSingleSprite(f.Replace("\\", "/"));
            }

            var scene = EditorSceneManager.OpenScene(LobbyScenePath, OpenSceneMode.Single);
            var lobby = Object.FindFirstObjectByType<LobbySceneController>();
            var canvas = Object.FindFirstObjectByType<Canvas>();
            if (lobby == null || canvas == null)
            {
                Debug.LogError("[UI_02] Missing LobbySceneController or Canvas!");
                return;
            }

            // Clean any stray dark pedestal box left behind THÁM HIỂM on Lobby
            var allImgs = canvas.GetComponentsInChildren<Image>(true);
            foreach (var im in allImgs)
            {
                if (im.sprite != null && im.sprite.name.Contains("bgr_char") &&
                    (lobby.equipPanel == null || !im.transform.IsChildOf(lobby.equipPanel.transform)))
                {
                    im.gameObject.SetActive(false);
                    lobby.previewPedestalGo = im.gameObject;
                }
            }

            if (lobby.equipPanel != null) Object.DestroyImmediate(lobby.equipPanel.gameObject);
            var existing = canvas.transform.Find("PopupEquip");
            if (existing != null) Object.DestroyImmediate(existing.gameObject);

            // Dimmed fullscreen backdrop
            var rootGo = new GameObject("PopupEquip");
            rootGo.transform.SetParent(canvas.transform, false);
            var rootRt = rootGo.AddComponent<RectTransform>();
            rootRt.anchorMin = Vector2.zero; rootRt.anchorMax = Vector2.one;
            rootRt.offsetMin = Vector2.zero; rootRt.offsetMax = Vector2.zero;
            rootGo.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.56f);

            var ctrl = rootGo.AddComponent<EquipPanelController>();
            ctrl.useSixTabExactLayout = true;

            // ==================== EXACT YAML SECTION 1B (1136x640 scaled 1.10x to 1280x720) ====================
            // PopupEquip/Bgr: size=(1086, 606), anchor=(0.5, 0.5), sprite=common/background/bgr_round_1.png (Sliced)
            var bgr = CreateSliced("Bgr", rootGo.transform, LoadSprite($"{UiRoot}/common/background/bgr_round_1.png"), Color.white, Vector2.zero, new Vector2(1086f, 606f));
            bgr.GetComponent<RectTransform>().localScale = new Vector3(1.10f, 1.08f, 1f);

            // PopupEquip/Bgr/Scroll View (TabBar): pos=(-10, 240), size=(1028, 120)
            var tabBar = new GameObject("TabBar");
            tabBar.transform.SetParent(bgr.transform, false);
            var tbRt = tabBar.AddComponent<RectTransform>();
            tbRt.anchoredPosition = new Vector2(-10f, 240f);
            tbRt.sizeDelta = new Vector2(1028f, 120f);

            string[] tabNames = { "Nhân vật", "Bom", "Thú cưng", "Trang phục", "Phụ kiện", "Danh hiệu" };
            Sprite tabOn = LoadSprite($"{UiRoot}/common/tab/tab_0_on.png");
            Sprite tabOff = LoadSprite($"{UiRoot}/common/tab/tab_0_off.png");
            ctrl.tabOnSprite = tabOn;
            ctrl.tabOffSprite = tabOff;
            ctrl.sixTabButtons = new Button[6];
            for (int i = 0; i < 6; i++)
            {
                float tx = -422f + i * 164f;
                var tb = CreateBtn($"Tab_{i}", tabBar.transform, i == 0 ? tabOn : tabOff, tabNames[i], new Vector2(tx, 10f), new Vector2(158f, 52f), 19, new Color(0.28f, 0.14f, 0.04f, 1f), false);
                tb.GetComponent<Image>().color = i == 0 ? new Color(1f, 0.78f, 0.08f, 1f) : new Color(0.86f, 0.76f, 0.64f, 1f);
                ctrl.sixTabButtons[i] = tb;
            }

            // PopupEquip/Bgr/Brg_Content: pos=(0, -30), size=(1050, 507), sprite=common/background/bgr_content_1.png (Sliced)
            var contentBg = CreateSliced("Brg_Content", bgr.transform, LoadSprite($"{UiRoot}/common/background/bgr_content_1.png"), new Color(0.957f, 0.925f, 0.878f, 1f), new Vector2(0f, -30f), new Vector2(1050f, 507f));

            // PopupEquip/Bgr/Button_Equip_Close: anchor=(1, 1), pos=(-13, -21), size=(64, 66)
            ctrl.closeButton = CreateBtn("Button_Equip_Close", bgr.transform, LoadSprite($"{UiRoot}/common/button/btn_close_1.png"), "", new Vector2(-13f, -21f), new Vector2(64f, 66f), 20, Color.white, false);
            var closeRt = ctrl.closeButton.GetComponent<RectTransform>();
            closeRt.anchorMin = closeRt.anchorMax = new Vector2(1f, 1f);
            closeRt.anchoredPosition = new Vector2(-13f, -21f);

            // ==================== PanelCharacter (LEFT): anchor=(0, 0.5), pos=(10, 0), size=(340, 480) ====================
            var panelChar = CreateSliced("PanelCharacter", contentBg.transform, LoadSprite($"{UiRoot}/equipscene/bgr_char.png"), Color.white, Vector2.zero, new Vector2(340f, 480f));
            var pcRt = panelChar.GetComponent<RectTransform>();
            pcRt.anchorMin = pcRt.anchorMax = new Vector2(0f, 0.5f);
            pcRt.pivot = new Vector2(0f, 0.5f);
            pcRt.anchoredPosition = new Vector2(10f, 0f);

            // Symbol banner & Live Spine UI Previews (Pet left, Hero center, Bomb right) standing directly on pedestal!
            ctrl.leftSymbolText = CreateTxt("SymbolLabel", panelChar.transform, "BOMBER", new Vector2(0f, 206f), new Vector2(260f, 30f), 22, new Color(1f, 0.85f, 0.20f, 1f), TextAnchor.MiddleCenter, true);
            ctrl.leftPetSpine = CreateSpinePreview("LeftPetSpine", panelChar.transform, new Vector2(-102f, 26f), 0.72f);
            ctrl.leftHeroSpine = CreateSpinePreview("LeftHeroSpine", panelChar.transform, new Vector2(0f, 20f), 0.92f);
            ctrl.leftBombSpine = CreateSpinePreview("LeftBombSpine", panelChar.transform, new Vector2(104f, 22f), 0.78f);

            // Stats Box at bottom half of PanelCharacter
            var statsBox = CreateSliced("StatsBox", panelChar.transform, LoadSprite($"{UiRoot}/equipscene/bgr_item_lable.png"), new Color(0.043f, 0.133f, 0.220f, 0.86f), new Vector2(0f, -124f), new Vector2(316f, 210f));
            CreateImg("HpIco", statsBox.transform, LoadSprite($"{UiRoot}/common/icon/icon_hp.png"), new Vector2(-116f, 76f), new Vector2(34f, 34f), true);
            ctrl.leftHpText = CreateTxt("TotalHp", statsBox.transform, "415", new Vector2(18f, 76f), new Vector2(180f, 30f), 24, Color.white, TextAnchor.MiddleCenter, true);
            CreateImg("AtkIco", statsBox.transform, LoadSprite($"{UiRoot}/common/icon/icon_atk.png"), new Vector2(-116f, 40f), new Vector2(34f, 34f), true);
            ctrl.leftAtkText = CreateTxt("TotalAtk", statsBox.transform, "355", new Vector2(18f, 40f), new Vector2(180f, 30f), 24, Color.white, TextAnchor.MiddleCenter, true);

            ctrl.lengthSegments = BuildSegmentBar(statsBox.transform, "LengthBar", "Độ dài", LoadSprite($"{UiRoot}/common/icon/power.png"), 2f);
            ctrl.speedSegments = BuildSegmentBar(statsBox.transform, "SpeedBar", "Tốc độ", LoadSprite($"{UiRoot}/common/icon/speed.png"), -36f);
            ctrl.countSegments = BuildSegmentBar(statsBox.transform, "CountBar", "Số lượng", LoadSprite($"{UiRoot}/common/icon/bom.png"), -74f);

            CreateTxt("LegendDefault", statsBox.transform, "Mặc định", new Vector2(-84f, -96f), new Vector2(90f, 18f), 12, Color.white, TextAnchor.MiddleRight, true);
            CreateColorSquare("BlueSq", statsBox.transform, new Vector2(-28f, -96f), new Vector2(13f, 13f), new Color(0f, 0.66f, 1f, 1f));
            CreateTxt("LegendMax", statsBox.transform, "Tối đa", new Vector2(54f, -96f), new Vector2(70f, 18f), 12, Color.white, TextAnchor.MiddleRight, true);
            CreateColorSquare("GoldSq", statsBox.transform, new Vector2(100f, -96f), new Vector2(13f, 13f), new Color(1f, 0.72f, 0f, 1f));

            // ==================== Scroll_Item (RIGHT): anchor=(1, 0.5), pos=(-5, 0), size=(690, 480) ====================
            var scrollGo = CreateSliced("Scroll_Item", contentBg.transform, LoadSprite($"{UiRoot}/common/background/bgr_content_2.png"), new Color(0.95f, 0.91f, 0.85f, 0.96f), Vector2.zero, new Vector2(690f, 480f));
            var sRt = scrollGo.GetComponent<RectTransform>();
            sRt.anchorMin = sRt.anchorMax = new Vector2(1f, 0.5f);
            sRt.pivot = new Vector2(1f, 0.5f);
            sRt.anchoredPosition = new Vector2(-5f, 0f);
            scrollGo.AddComponent<RectMask2D>();
            var sr = scrollGo.AddComponent<ScrollRect>();
            sr.horizontal = false; sr.vertical = true; sr.scrollSensitivity = 35f;

            var contentGo = new GameObject("Content");
            contentGo.transform.SetParent(scrollGo.transform, false);
            var cRt = contentGo.AddComponent<RectTransform>();
            cRt.anchorMin = new Vector2(0.5f, 1f); cRt.anchorMax = new Vector2(0.5f, 1f);
            cRt.pivot = new Vector2(0.5f, 1f);
            cRt.anchoredPosition = Vector2.zero;
            cRt.sizeDelta = new Vector2(666f, 520f);
            sr.content = cRt; sr.viewport = sRt;

            ctrl.scrollViewportRoot = scrollGo;
            ctrl.scrollContentRoot = cRt;
            ctrl.scrollRect = sr;

            // ==================== PanelGadget (TAB 5 — EXACT YAML 1B): anchor=(1, 0.5), pos=(-30, 0), size=(640, 480) ====================
            var hexGo = new GameObject("PanelGadget");
            hexGo.transform.SetParent(contentBg.transform, false);
            var hRt = hexGo.AddComponent<RectTransform>();
            hRt.anchorMin = hRt.anchorMax = new Vector2(1f, 0.5f);
            hRt.pivot = new Vector2(1f, 0.5f);
            hRt.anchoredPosition = new Vector2(-30f, 0f);
            hRt.sizeDelta = new Vector2(640f, 480f);
            var hImg = hexGo.AddComponent<Image>();
            hImg.sprite = LoadSprite($"{UiRoot}/equipscene/gadget_bgr.png");
            hImg.color = Color.white;

            // Exact 6 YAML anchors, pivots & positions for the 6 100x100 gadget slots
            Vector2[] slotAnchors =
            {
                new Vector2(0.5f, 1.0f), // Slot 0 (Top, Lv.1)
                new Vector2(1.0f, 1.0f), // Slot 1 (Top-Right, Lv.5)
                new Vector2(1.0f, 0.0f), // Slot 2 (Bottom-Right, Lv.10)
                new Vector2(0.5f, 0.0f), // Slot 3 (Bottom, Lv.20)
                new Vector2(0.0f, 0.0f), // Slot 4 (Bottom-Left, Lv.30)
                new Vector2(0.0f, 1.0f), // Slot 5 (Top-Left, Lv.40)
            };
            Vector2[] slotPositions =
            {
                new Vector2(0f, -10f),
                new Vector2(-100f, -90f),
                new Vector2(-100f, 105f),
                new Vector2(0f, 10f),
                new Vector2(100f, 105f),
                new Vector2(100f, -90f),
            };

            Sprite neonFrame = LoadSprite($"{UiRoot}/equipscene/bgr_item_lable.png");
            Sprite lvlStar = LoadSprite($"{UiRoot}/common/other/bgr_lvl_1.png");
            ctrl.gadgetHexButtons = new Button[6];
            ctrl.gadgetHexIcons = new Image[6];
            ctrl.gadgetHexLabels = new Text[6];
            ctrl.gadgetHexLevelBadges = new GameObject[6];
            ctrl.gadgetHexLevelTexts = new Text[6];

            for (int i = 0; i < 6; i++)
            {
                var slotGo = CreateSliced($"Slot_{i}", hexGo.transform, neonFrame, new Color(0.08f, 0.25f, 0.42f, 0.96f), Vector2.zero, new Vector2(100f, 100f));
                var slRt = slotGo.GetComponent<RectTransform>();
                slRt.anchorMin = slRt.anchorMax = slotAnchors[i];
                slRt.pivot = slotAnchors[i];
                slRt.anchoredPosition = slotPositions[i];

                var sb = slotGo.AddComponent<Button>(); sb.targetGraphic = slotGo.GetComponent<Image>();
                var ico = CreateImg("Icon", slotGo.transform, LoadSprite($"{UiRoot}/equipscene/gadget_lock.png"), new Vector2(0f, 10f), new Vector2(46f, 52f), true);
                var lbl = CreateTxt("Lbl", slotGo.transform, $"Lv. {i * 10}", new Vector2(0f, -30f), new Vector2(92f, 24f), 15, Color.yellow, TextAnchor.MiddleCenter, true);

                // Exact YAML Level Badge: common/other/bgr_lvl_1.png (47x46, anchor=(1,0), pos=(-5, 11.5))
                var badge = CreateImg("LvlBadge", slotGo.transform, lvlStar, Vector2.zero, new Vector2(47f, 46f), true);
                var bRt = badge.rectTransform;
                bRt.anchorMin = bRt.anchorMax = new Vector2(1f, 0f);
                bRt.anchoredPosition = new Vector2(-5f, 11.5f);
                var bTxt = CreateTxt("LvlTxt", badge.transform, "1", Vector2.zero, new Vector2(40f, 28f), 17, Color.white, TextAnchor.MiddleCenter, true);
                badge.gameObject.SetActive(false);

                ctrl.gadgetHexButtons[i] = sb;
                ctrl.gadgetHexIcons[i] = ico;
                ctrl.gadgetHexLabels[i] = lbl;
                ctrl.gadgetHexLevelBadges[i] = badge.gameObject;
                ctrl.gadgetHexLevelTexts[i] = bTxt;
            }
            ctrl.gadgetHexStatusText = CreateTxt("HexStatus", hexGo.transform, "", new Vector2(0f, -228f), new Vector2(620f, 24f), 14, Color.cyan, TextAnchor.MiddleCenter, true);
            hexGo.SetActive(false);
            ctrl.gadgetHexRoot = hexGo;

            // Wire Art Assets + all 24 real gadget icons (gadget_1..24.png)
            ctrl.cardCreamSprite = LoadSprite($"{UiRoot}/common/background/bgr_content_1.png");
            ctrl.cardNeonSprite = neonFrame;
            ctrl.labelBannerSprite = LoadSprite($"{UiRoot}/equipscene/bgr_label.png");
            ctrl.levelStarBadgeSprite = lvlStar;
            ctrl.hpIconSprite = LoadSprite($"{UiRoot}/common/icon/icon_hp.png");
            ctrl.atkIconSprite = LoadSprite($"{UiRoot}/common/icon/icon_atk.png");
            ctrl.infoIconSprite = LoadSprite($"{UiRoot}/equipscene/btn_info.png");
            ctrl.lockIconSprite = LoadSprite($"{UiRoot}/roomscene/Lock.png");
            ctrl.gadgetLockSprite = LoadSprite($"{UiRoot}/equipscene/gadget_lock.png");
            ctrl.gadgetAddSprite = LoadSprite($"{UiRoot}/equipscene/gadget_add.png");
            ctrl.gadgetIconSprites = new Sprite[24];
            for (int g = 1; g <= 24; g++)
                ctrl.gadgetIconSprites[g - 1] = LoadSprite($"{GadgetIconDir}/gadget_{g}.png");

            ctrl.rankBorderSprites = new[]
            {
                LoadSprite($"{UiRoot}/common/border/round_border1.png"),
                LoadSprite($"{UiRoot}/common/border/round_border2.png"),
                LoadSprite($"{UiRoot}/common/border/round_border3.png"),
                LoadSprite($"{UiRoot}/common/border/round_border4.png"),
                LoadSprite($"{UiRoot}/common/border/round_border5.png"),
            };
            ctrl.hero1SkinSkeletons = new[]
            {
                AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>("Assets/BoomBaAssets/Spine/hero/1/Player1_SkeletonData.asset"),
                AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>("Assets/BoomBaAssets/Spine/hero/2/Player2_SkeletonData.asset"),
                AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>("Assets/BoomBaAssets/Spine/hero/3/Player3_SkeletonData.asset"),
                AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>("Assets/BoomBaAssets/Spine/hero/4/Player4_SkeletonData.asset"),
            };

            rootGo.transform.SetAsLastSibling();
            rootGo.SetActive(false);
            lobby.equipPanel = ctrl;

            EditorUtility.SetDirty(lobby);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, LobbyScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[UI_02] Built PopupEquip using exact Section 1B YAML coordinates + 24 real gadget_*.png icons + live Spine UI previews!");
        }

        private static SkeletonGraphic CreateSpinePreview(string name, Transform parent, Vector2 pos, float scale)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.localScale = new Vector3(scale, scale, 1f);
            var sg = go.AddComponent<SkeletonGraphic>();
            sg.raycastTarget = false;
            return sg;
        }

        private static Image[] BuildSegmentBar(Transform parent, string name, string title, Sprite icon, float y)
        {
            CreateImg($"{name}_Ico", parent, icon, new Vector2(-126f, y - 4f), new Vector2(28f, 28f), true);
            CreateTxt($"{name}_Lbl", parent, title, new Vector2(-56f, y + 9f), new Vector2(100f, 16f), 12, Color.white, TextAnchor.MiddleLeft, true);

            var segs = new Image[10];
            for (int i = 0; i < 10; i++)
            {
                float sx = -94f + i * 20.5f;
                segs[i] = CreateColorSquare($"{name}_S{i}", parent, new Vector2(sx, y - 9f), new Vector2(17.5f, 12.5f), new Color(0.067f, 0.094f, 0.125f, 1f));
            }
            return segs;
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
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var img = go.AddComponent<Image>();
            img.sprite = sp;
            img.type = Image.Type.Sliced;
            img.color = color;
            return go;
        }

        private static Image CreateImg(string name, Transform parent, Sprite sp, Vector2 pos, Vector2 size, bool preserveAspect)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var img = go.AddComponent<Image>();
            img.sprite = sp;
            img.preserveAspect = preserveAspect;
            img.raycastTarget = false;
            return img;
        }

        private static Image CreateColorSquare(string name, Transform parent, Vector2 pos, Vector2 size, Color color)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var img = go.AddComponent<Image>();
            img.color = color;
            img.raycastTarget = false;
            return img;
        }

        private static Button CreateBtn(string name, Transform parent, Sprite sp, string label, Vector2 pos, Vector2 size, int fontSize, Color textColor, bool outline)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var img = go.AddComponent<Image>();
            img.sprite = sp;
            img.preserveAspect = string.IsNullOrEmpty(label);
            var btn = go.AddComponent<Button>();
            btn.targetGraphic = img;
            if (!string.IsNullOrEmpty(label))
                CreateTxt("Label", go.transform, label, Vector2.zero, size - new Vector2(8f, 4f), fontSize, textColor, TextAnchor.MiddleCenter, outline);
            return btn;
        }

        private static Text CreateTxt(string name, Transform parent, string text, Vector2 pos, Vector2 size, int fontSize, Color color, TextAnchor align, bool outline)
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
            t.raycastTarget = false;
            if (outline)
            {
                var o = go.AddComponent<Outline>();
                o.effectColor = Color.black;
                o.effectDistance = new Vector2(1.4f, -1.4f);
            }
            return t;
        }

        private static Sprite LoadSprite(string path) => AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
}
#endif
