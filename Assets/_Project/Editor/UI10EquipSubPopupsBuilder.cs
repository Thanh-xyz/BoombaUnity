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
    public static class UI10EquipSubPopupsBuilder
    {
        private const string LobbyScenePath = "Assets/_Project/Scenes/LobbyScene.unity";
        private const string UiRoot = "Assets/BoomBaAssets/UI_Original";
        private const string EffUppetDir = "Assets/BoomBaAssets/Spine/VFX/arrow_pet";

        [MenuItem("BoomBa/UI_10/Build GadgetAll, UpgradeAvatar & Tooltips")]
        public static void BuildUI10SubPopups()
        {
            // 1. Ensure 9-slice & readable Texture2D for gem_mega Rect(159,264,100,100)
            EnsureNineSlice($"{UiRoot}/common/background/bgr_content_10.png", new Vector4(16, 16, 16, 16));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_content_12.png", new Vector4(16, 16, 16, 16));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_content_23.png", new Vector4(18, 18, 18, 18));
            EnsureNineSlice($"{UiRoot}/common/button/btn_type1_1.png", new Vector4(18, 12, 18, 12));
            EnsureReadableTexture($"{UiRoot}/sprites/gameoffline.png");
            EnsureFolderSprites($"{UiRoot}/avatar_body", "ico_body_*.png");

            // 2. Import Eff_uppet Spine 3.4.02 (URP 2D Sprite-Unlit-Default, pmaVertexColors = false)
            var effUppetSkel = BuildSpineSkeletonData(EffUppetDir, "Eff_uppet");
            var levelUpSkel = AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>("Assets/BoomBaAssets/Spine/effect/levelup/skeleton_SkeletonData.asset");
            AssetDatabase.Refresh();

            var scene = EditorSceneManager.OpenScene(LobbyScenePath, OpenSceneMode.Single);
            var lobby = Object.FindFirstObjectByType<LobbySceneController>();
            if (lobby == null || lobby.equipPanel == null)
            {
                Debug.LogError("[UI_10] Missing LobbySceneController or EquipPanelController!");
                return;
            }

            var equipGo = lobby.equipPanel.gameObject;
            var sub = equipGo.GetComponent<EquipSubPopupsController>();
            if (sub == null) sub = equipGo.AddComponent<EquipSubPopupsController>();
            sub.equipPanel = lobby.equipPanel;

            // Remove old instances if rebuilding
            string[] oldNames = { "PopupGadgetAll", "PopupUpgradeAvatar", "ToolTipInfoSkill", "ToolTipUpgradePet" };
            foreach (var n in oldNames)
            {
                var ex = equipGo.transform.Find(n);
                if (ex != null) Object.DestroyImmediate(ex.gameObject);
            }

            // Shared sprites
            Sprite bgrRound1 = LoadSprite($"{UiRoot}/common/background/bgr_round_1.png");
            Sprite bgrContent1 = LoadSprite($"{UiRoot}/common/background/bgr_content_1.png");
            Sprite bgrContent10 = LoadSprite($"{UiRoot}/common/background/bgr_content_10.png");
            Sprite bgrContent12 = LoadSprite($"{UiRoot}/common/background/bgr_content_12.png");
            Sprite bgrContent23 = LoadSprite($"{UiRoot}/common/background/bgr_content_23.png");
            Sprite btnClose1 = LoadSprite($"{UiRoot}/common/button/btn_close_1.png");
            Sprite btnType1 = LoadSprite($"{UiRoot}/common/button/btn_type1_1.png");
            Sprite maskRound = LoadSprite($"{UiRoot}/effect/mask_round.png");
            Sprite maskUi = LoadSprite($"{UiRoot}/effect/mask_ui.png");
            Sprite bgrLabel = LoadSprite($"{UiRoot}/equipscene/bgr_label.png");
            Sprite iconGold = LoadSprite($"{UiRoot}/common/Icon_Gold.png");
            Sprite starSp = LoadSprite($"{UiRoot}/luckyspin/star.png");

            sub.bgrContent10Sprite = bgrContent10;
            sub.bgrLabelSprite = bgrLabel;
            sub.maskRoundSprite = maskRound;
            sub.bgrLvl1Sprite = LoadSprite($"{UiRoot}/common/other/bgr_lvl_1.png");
            sub.shapeLineSprite = LoadSprite($"{UiRoot}/common/other/Shape.png");
            sub.hpIconSprite = LoadSprite($"{UiRoot}/common/icon/icon_hp.png");
            sub.atkIconSprite = LoadSprite($"{UiRoot}/common/icon/icon_atk.png");
            sub.infoSymbolSprite = LoadSprite($"{UiRoot}/equipscene/info_symbol.png");
            sub.focusItem0Sprite = LoadSprite($"{UiRoot}/common/focus/focus_item_0.png");
            sub.focusItem2Sprite = LoadSprite($"{UiRoot}/common/focus/focus_item_2.png");
            sub.rankBorderSprites = lobby.equipPanel.rankBorderSprites;
            sub.gameOfflineTexture = AssetDatabase.LoadAssetAtPath<Texture2D>($"{UiRoot}/sprites/gameoffline.png");

            var bodyList = new List<Sprite>();
            if (Directory.Exists($"{UiRoot}/avatar_body"))
            {
                var files = Directory.GetFiles($"{UiRoot}/avatar_body", "ico_body_*.png");
                System.Array.Sort(files);
                foreach (var f in files)
                {
                    var sp = LoadSprite(f.Replace("\\", "/"));
                    if (sp != null) bodyList.Add(sp);
                }
            }
            sub.avatarBodySprites = bodyList.ToArray();

            // ==================== 1. PopupGadgetAll (700x460, Grid 300x140 spacing 10x10) ====================
            var pGadget = CreateBackdropRoot("PopupGadgetAll", equipGo.transform, new Color(0f, 0f, 0f, 0.50f), null, out var gBackdropBtn);
            var gContent = CreateSliced("Content", pGadget.transform, bgrRound1, Vector2.zero, new Vector2(700f, 460f), Color.white);
            var gScroll = CreateSliced("ScrollView", gContent.transform, bgrContent1, Vector2.zero, new Vector2(660f, 420f), Color.white);
            gScroll.AddComponent<RectMask2D>();
            var gSr = gScroll.AddComponent<ScrollRect>();
            gSr.horizontal = false; gSr.vertical = true; gSr.scrollSensitivity = 35f;

            var gGroup = new GameObject("gGroup");
            gGroup.transform.SetParent(gScroll.transform, false);
            var gRt = gGroup.AddComponent<RectTransform>();
            gRt.anchorMin = new Vector2(0.5f, 1f); gRt.anchorMax = new Vector2(0.5f, 1f);
            gRt.pivot = new Vector2(0.5f, 1f);
            gRt.anchoredPosition = Vector2.zero;
            gRt.sizeDelta = new Vector2(640f, 400f);
            var glg = gGroup.AddComponent<GridLayoutGroup>();
            glg.cellSize = new Vector2(300f, 140f);
            glg.spacing = new Vector2(10f, 10f);
            glg.padding = new RectOffset(15, 15, 14, 14);
            glg.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            glg.constraintCount = 2;
            var csf = gGroup.AddComponent<ContentSizeFitter>();
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            gSr.content = gRt; gSr.viewport = gScroll.GetComponent<RectTransform>();

            var gClose = CreateBtn("Close", gContent.transform, btnClose1, "", Vector2.zero, new Vector2(64f, 66f), 18, Color.white, false);
            var gcRt = gClose.GetComponent<RectTransform>();
            gcRt.anchorMin = gcRt.anchorMax = new Vector2(1f, 1f);
            gcRt.anchoredPosition = new Vector2(-7f, -4.1f);

            sub.popupGadgetAll = pGadget;
            sub.gadgetGridContent = gRt;
            sub.gadgetAllCloseBtn = gClose;
            sub.gadgetAllBackdropBtn = gBackdropBtn;
            pGadget.SetActive(false);

            // ==================== 2. PopupUpgradeAvatar (584x345) ====================
            var pAvatar = CreateBackdropRoot("PopupUpgradeAvatar", equipGo.transform, new Color(0f, 0f, 0f, 0.64f), null, out var aBackdropBtn);
            var aBgr = CreateSliced("Bgr", pAvatar.transform, bgrRound1, Vector2.zero, new Vector2(584f, 345f), Color.white);
            CreateSliced("bgrcontent", aBgr.transform, bgrContent1, Vector2.zero, new Vector2(548f, 309f), Color.white);
            var aClose = CreateBtn("Close", aBgr.transform, btnClose1, "", Vector2.zero, new Vector2(64f, 66f), 18, Color.white, false);
            var acRt = aClose.GetComponent<RectTransform>();
            acRt.anchorMin = acRt.anchorMax = new Vector2(1f, 1f);
            acRt.anchoredPosition = new Vector2(-16f, -16.4f);

            // Top bgrInfo (bgr_content_12)
            var aInfo = CreateSliced("bgrInfo", aBgr.transform, bgrContent12, new Vector2(0f, 79f), new Vector2(496f, 123f), Color.white);
            var aMask = CreateImg("ItemUI", aInfo.transform, maskRound, new Vector2(-188.9f, 0f), new Vector2(100f, 100f), Color.white, true);
            sub.avatarIconImg = CreateImg("BodyIcon", aMask.transform, bodyList.Count > 0 ? bodyList[0] : null, Vector2.zero, new Vector2(86f, 86f), Color.white, true);
            sub.avatarBorderImg = CreateImg("Border", aMask.transform, sub.rankBorderSprites != null && sub.rankBorderSprites.Length > 0 ? sub.rankBorderSprites[0] : null, Vector2.zero, new Vector2(102f, 102f), Color.white, true);

            Color darkGray = new Color(0.310f, 0.294f, 0.294f, 1f); // #4F4B4B
            sub.avatarNameTxt = CreateTxt("Name", aInfo.transform, "Trang phục", new Vector2(42f, 34f), new Vector2(320f, 28f), 20, Color.white, TextAnchor.MiddleLeft, true);
            CreateTxt("CurrLvlLbl", aInfo.transform, "Cấp độ hiện tại:", new Vector2(-10f, 0f), new Vector2(210f, 28f), 20, darkGray, TextAnchor.MiddleLeft, false);
            sub.avatarCurrLvlTxt = CreateTxt("CurrLvlVal", aInfo.transform, "1", new Vector2(160f, 0f), new Vector2(90f, 28f), 20, Color.white, TextAnchor.MiddleLeft, true);
            CreateTxt("NextLvlLbl", aInfo.transform, "Cấp độ tiếp theo:", new Vector2(-10f, -33f), new Vector2(210f, 28f), 20, darkGray, TextAnchor.MiddleLeft, false);
            sub.avatarNextLvlTxt = CreateTxt("NextLvlVal", aInfo.transform, "2", new Vector2(160f, -33f), new Vector2(90f, 28f), 20, Color.white, TextAnchor.MiddleLeft, true);

            // Bottom Price, Percent, Upgrade button
            CreateTxt("PriceLbl", aBgr.transform, "Giá:", new Vector2(-92f, -10.3f), new Vector2(120f, 28f), 20, darkGray, TextAnchor.MiddleRight, false);
            var priceBg = CreateSliced("BgrPrice", aBgr.transform, bgrLabel, new Vector2(72f, -10.3f), new Vector2(175f, 30f), Color.white);
            CreateImg("GoldIco", priceBg.transform, iconGold, new Vector2(-72f, 0f), new Vector2(30f, 30f), Color.white, true);
            sub.avatarPriceTxt = CreateTxt("PriceVal", priceBg.transform, "7,500", new Vector2(14f, 0f), new Vector2(128f, 26f), 19, Color.white, TextAnchor.MiddleCenter, true);

            CreateTxt("PercentLbl", aBgr.transform, "Tỉ lệ thành công:", new Vector2(-38f, -47.3f), new Vector2(210f, 28f), 20, darkGray, TextAnchor.MiddleRight, false);
            sub.avatarPercentTxt = CreateTxt("PercentVal", aBgr.transform, "100 %", new Vector2(120f, -47.3f), new Vector2(100f, 28f), 20, Color.white, TextAnchor.MiddleLeft, true);

            sub.avatarUpgradeBtn = CreateBtn("Button_Upgrade", aBgr.transform, btnType1, "Nâng cấp", new Vector2(0f, -104.4f), new Vector2(175f, 65f), 20, Color.white, true);
            sub.popupUpgradeAvatar = pAvatar;
            sub.avatarCloseBtn = aClose;
            sub.avatarBackdropBtn = aBackdropBtn;
            pAvatar.SetActive(false);

            // ==================== 3. ToolTipInfoSkill (680px, bgr_content_23, #45FEF3) ====================
            var pSkill = CreateBackdropRoot("ToolTipInfoSkill", equipGo.transform, new Color(0f, 0f, 0f, 0.39f), null, out var sBackdropBtn);
            var sContent = CreateSliced("Content", pSkill.transform, bgrContent23, Vector2.zero, new Vector2(680f, 200f), Color.white);
            sub.tooltipSkillNameTxt = CreateTxt("Name", sContent.transform, "Tên kỹ năng", new Vector2(0f, 52f), new Vector2(620f, 36f), 22, Color.white, TextAnchor.MiddleCenter, true);
            sub.tooltipSkillDescTxt = CreateTxt("Desc", sContent.transform, "Mô tả chi tiết kỹ năng.", new Vector2(0f, -20f), new Vector2(620f, 108f), 20, new Color(0.271f, 0.996f, 0.953f, 1f), TextAnchor.MiddleCenter, true);
            sub.tooltipInfoSkill = pSkill;
            sub.tooltipSkillBackdropBtn = sBackdropBtn;
            pSkill.SetActive(false);

            // ==================== 4. ToolTipUpgradePet (700px, bgr_content_23, PetLv1 -> Eff_uppet -> PetLv2) ====================
            var pPet = CreateBackdropRoot("ToolTipUpgradePet", equipGo.transform, new Color(0f, 0f, 0f, 0.39f), maskUi, out var pBackdropBtn);
            var petContent = CreateSliced("Content", pPet.transform, bgrContent23, Vector2.zero, new Vector2(700f, 430f), Color.white);

            // Row TienHoa (top)
            var lv1Mask = CreateImg("PetLv1", petContent.transform, maskRound, new Vector2(-165f, 118f), new Vector2(118f, 118f), Color.white, true);
            sub.petLv1Icon = CreateImg("PetIco1", lv1Mask.transform, null, Vector2.zero, new Vector2(96f, 96f), Color.white, true);
            sub.petLv1Border = CreateImg("Border1", lv1Mask.transform, sub.rankBorderSprites != null && sub.rankBorderSprites.Length > 0 ? sub.rankBorderSprites[0] : null, Vector2.zero, new Vector2(122f, 122f), Color.white, true);

            sub.effUppetSpine = CreateSpineGraphic("next", petContent.transform, effUppetSkel, "Idle", new Vector2(0f, 118f), 0.85f);

            var lv2Mask = CreateImg("PetLv2", petContent.transform, maskRound, new Vector2(165f, 118f), new Vector2(118f, 118f), Color.white, true);
            sub.petLv2Icon = CreateImg("PetIco2", lv2Mask.transform, null, Vector2.zero, new Vector2(96f, 96f), Color.white, true);
            sub.petLv2Border = CreateImg("Border2", lv2Mask.transform, sub.rankBorderSprites != null && sub.rankBorderSprites.Length > 1 ? sub.rankBorderSprites[1] : null, Vector2.zero, new Vector2(122f, 122f), Color.white, true);
            sub.levelUpVfxSpine = CreateSpineGraphic("lvup", lv2Mask.transform, levelUpSkel, null, Vector2.zero, 0.7f);
            sub.levelUpVfxSpine.gameObject.SetActive(false);

            // PetInfo Require
            Color cyanCol = new Color(0.271f, 0.890f, 1f, 1f);  // #45E3FF
            Color goldCol = new Color(1f, 0.847f, 0f, 1f);      // #FFD800
            CreateTxt("ReqHeader", petContent.transform, "Yêu cầu:", new Vector2(-240f, 26f), new Vector2(160f, 30f), 20, Color.white, TextAnchor.MiddleLeft, true);

            // Condition 1: Star
            CreateImg("StarIco", petContent.transform, starSp, new Vector2(-180f, -14f), new Vector2(40f, 40f), Color.white, true);
            CreateTxt("StarLbl", petContent.transform, "Sao", new Vector2(-95f, -14f), new Vector2(110f, 30f), 20, cyanCol, TextAnchor.MiddleLeft, true);
            sub.petStarReqTxt = CreateTxt("StarVal", petContent.transform, "1 / 2", new Vector2(85f, -14f), new Vector2(140f, 30f), 20, goldCol, TextAnchor.MiddleLeft, true);

            // Condition 2: gem_mega (Rect 159,264,100,100 on gameoffline.png)
            sub.gemMegaIconImg = CreateImg("GemMegaIco", petContent.transform, null, new Vector2(-180f, -58f), new Vector2(42f, 42f), Color.white, true);
            CreateTxt("MegaLbl", petContent.transform, "Đá Mega", new Vector2(-80f, -58f), new Vector2(140f, 30f), 20, cyanCol, TextAnchor.MiddleLeft, true);
            sub.petMegaReqTxt = CreateTxt("MegaVal", petContent.transform, "10 / 2", new Vector2(85f, -58f), new Vector2(140f, 30f), 20, goldCol, TextAnchor.MiddleLeft, true);

            // Bonus Stat line
            sub.petBonusStatTxt = CreateTxt("Stat", petContent.transform, "Tăng thêm +30% máu và tấn công của thú cưng", new Vector2(0f, -104f), new Vector2(640f, 32f), 20, Color.white, TextAnchor.MiddleCenter, true);

            // Action button ("Tiến hóa")
            sub.petEvolveBtn = CreateBtn("Action", petContent.transform, btnType1, "Tiến hóa", new Vector2(0f, -162f), new Vector2(160f, 58f), 20, Color.white, true);
            sub.tooltipUpgradePet = pPet;
            sub.tooltipPetBackdropBtn = pBackdropBtn;
            pPet.SetActive(false);

            EditorUtility.SetDirty(sub);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, LobbyScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log($"[UI_10] Built PopupGadgetAll, PopupUpgradeAvatar ({bodyList.Count} ico_body), ToolTipInfoSkill & ToolTipUpgradePet (Eff_uppet={effUppetSkel != null})!");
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
            if (tex == null || atlasTxt == null || jsonTxt == null)
            {
                Debug.LogWarning($"[UI_10] Missing Spine source files in {folder}");
                return null;
            }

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

        private static GameObject CreateBackdropRoot(string name, Transform parent, Color col, Sprite sp, out Button backdropBtn)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            var im = go.AddComponent<Image>();
            im.sprite = sp; im.color = col;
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
                CreateTxt("Lbl", go.transform, label, Vector2.zero, size - new Vector2(10f, 6f), fs, col, TextAnchor.MiddleCenter, outline);
            return btn;
        }

        private static void EnsureReadableTexture(string path)
        {
            var imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp == null) return;
            if (!imp.isReadable) { imp.isReadable = true; imp.SaveAndReimport(); }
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
