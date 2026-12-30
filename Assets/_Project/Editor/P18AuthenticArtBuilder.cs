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
    public static class P18AuthenticArtBuilder
    {
        private const string LobbyScenePath = "Assets/_Project/Scenes/LobbyScene.unity";
        private const string BattleScenePath = "Assets/_Project/Scenes/BattleScene.unity";
        private const string IconDir = "Assets/BoomBaAssets/UI_Original/lobby_icons";
        private const string CommonIconDir = "Assets/BoomBaAssets/UI_Original/common/icon";
        private const string Bomb3DPath = "Assets/BoomBaAssets/UI_Original/loading/bomb/Boom01-Idle_0.png";
        private const string MapBossPath = "Assets/BoomBaAssets/UI_Original/roomscene/map_boss.png";
        private const string EndPopupDir = "Assets/BoomBaAssets/UI_Original/gamescene/popupendgame";
        private const string CirclePath = "Assets/BoomBaAssets/UI_Original/gamescene/circle.png";

        [MenuItem("BoomBa/P18/Apply Authentic Original Art Overhaul")]
        public static void ApplyAll()
        {
            PrepareSpritesAndSpine();
            OverhaulLobbyScene();
            OverhaulBattleScene();

            EditorSceneManager.OpenScene(LobbyScenePath, OpenSceneMode.Single);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[P18Builder] Applied Authentic Original Art Overhaul (21 icons, 4 Spine UI, 7 Islands, 3D Bomb & Clean BattleHUD)!");
        }

        private static void PrepareSpritesAndSpine()
        {
            // 1. Ensure all 21 lobby icons + bomb + endgame stars are Sprite (Single)
            if (Directory.Exists(IconDir))
            {
                foreach (var f in Directory.GetFiles(IconDir, "*.png"))
                    EnsureSingleSprite(f.Replace("\\", "/"));
            }
            EnsureSingleSprite(Bomb3DPath);
            EnsureSingleSprite($"{EndPopupDir}/star.png");
            EnsureSingleSprite($"{EndPopupDir}/star_off.png");
            EnsureSingleSprite($"{EndPopupDir}/title_Win.png");
            EnsureSingleSprite($"{EndPopupDir}/title_Lose.png");
            EnsureSingleSprite($"{CommonIconDir}/gold.png");
            EnsureSingleSprite($"{CommonIconDir}/gem.png");

            // 2. Slice map_boss.png (1352x756) into 7 island sprites (4x2 grid)
            SliceMapBossIslands();

            // 3. Import 4 Spine UI assets (trangbi, thamhiem, tranhcup, loading) using URP 2D material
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

        private static void SliceMapBossIslands()
        {
            var imp = AssetImporter.GetAtPath(MapBossPath) as TextureImporter;
            if (imp == null) return;
#pragma warning disable CS0618
            if (imp.spriteImportMode == SpriteImportMode.Multiple && imp.spritesheet != null && imp.spritesheet.Length >= 7)
                return;
#pragma warning restore CS0618

            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Multiple;
            imp.alphaIsTransparency = true;
            imp.mipmapEnabled = false;

            // 1352 x 756 -> 4 cols x 2 rows = 338 x 378 per cell (7 islands)
            int w = 338, h = 378;
            var metas = new List<SpriteMetaData>();
            string[] names = { "Island_Forest", "Island_Ice", "Island_Volcano", "Island_Candy", "Island_Desert", "Island_Ship", "Island_Ocean" };
            for (int i = 0; i < 7; i++)
            {
                int col = i % 4;
                int row = i / 4; // 0 = top row, 1 = bottom row
                float y = (1 - row) * h;
                metas.Add(new SpriteMetaData
                {
                    name = names[i],
                    rect = new Rect(col * w, y, w, h),
                    pivot = new Vector2(0.5f, 0.5f),
                    alignment = (int)SpriteAlignment.Center
                });
            }
#pragma warning disable CS0618
            imp.spritesheet = metas.ToArray();
#pragma warning restore CS0618
            imp.SaveAndReimport();
        }

        private static void OverhaulLobbyScene()
        {
            var scene = EditorSceneManager.OpenScene(LobbyScenePath, OpenSceneMode.Single);
            var lobby = Object.FindFirstObjectByType<LobbySceneController>();
            var canvas = Object.FindFirstObjectByType<Canvas>();
            if (lobby == null || canvas == null) return;

            // 1. Authentic Top-Left Player Profile Frame (PlayerBGR + Avatar + Level bar) + Gold/Gem Icons
            BuildAuthenticTopProfileDecor(canvas.transform, lobby);

            // 2. Replace Left Dock (5 buttons) with Authentic 96x87 Cartoon Icons + crisp label underneath
            StyleAsOriginalIconButton(lobby.dailyRewardButton, $"{IconDir}/daily_mission.png", new Vector2(-568f, 200f), 62f, "Quà 7 Ngày");
            StyleAsOriginalIconButton(lobby.missionButton, $"{IconDir}/mission.png", new Vector2(-568f, 114f), 62f, "Nhiệm Vụ");
            StyleAsOriginalIconButton(lobby.mailButton, $"{IconDir}/mail.png", new Vector2(-568f, 28f), 62f, "Hộp Thư");
            StyleAsOriginalIconButton(lobby.vipButton, $"{IconDir}/icon_vip_home.png", new Vector2(-568f, -58f), 62f, "VIP");
            StyleAsOriginalIconButton(lobby.settingsButton, $"{IconDir}/setting.png", new Vector2(-568f, -144f), 62f, "Cài Đặt");

            if (lobby.missionRedDot != null) lobby.missionRedDot.GetComponent<RectTransform>().anchoredPosition = new Vector2(24f, 24f);
            if (lobby.mailRedDot != null) lobby.mailRedDot.GetComponent<RectTransform>().anchoredPosition = new Vector2(24f, 24f);

            // Compact Music / SFX toggles neatly under Settings
            if (lobby.musicToggleButton != null)
                lobby.musicToggleButton.GetComponent<RectTransform>().anchoredPosition = new Vector2(-598f, -212f);
            if (lobby.sfxToggleButton != null)
                lobby.sfxToggleButton.GetComponent<RectTransform>().anchoredPosition = new Vector2(-522f, -212f);

            // 3. Replace Bottom Dock (9 buttons) with Authentic Cartoon Icons (NO flat gray/green rectangles!)
            StyleAsOriginalIconButton(lobby.luckyBoxButton, $"{IconDir}/chest.png", new Vector2(-480f, -308f), 58f, "Rương");
            StyleAsOriginalIconButton(lobby.luckySpinButton, $"{IconDir}/lucky_spin.png", new Vector2(-360f, -308f), 58f, "Vòng Quay");
            StyleAsOriginalIconButton(lobby.slotMachineButton, $"{IconDir}/slotmachine.png", new Vector2(-240f, -308f), 58f, "Slot");
            StyleAsOriginalIconButton(lobby.shopButton, $"{IconDir}/shop.png", new Vector2(-120f, -308f), 58f, "Cửa Hàng");
            StyleAsOriginalIconButton(lobby.craftButton, $"{IconDir}/icon_graft.png", new Vector2(0f, -308f), 58f, "Chế Tạo");
            StyleAsOriginalIconButton(lobby.gadgetButton, $"{IconDir}/inventory.png", new Vector2(120f, -308f), 58f, "Phụ Kiện");
            StyleAsOriginalIconButton(lobby.petFoodButton, $"{IconDir}/rank.png", new Vector2(240f, -308f), 58f, "Pet Ăn");
            StyleAsOriginalIconButton(lobby.cosmeticButton, $"{IconDir}/upgrade_bomb.png", new Vector2(360f, -308f), 58f, "Thời Trang");
            StyleAsOriginalIconButton(lobby.worldBossButton, $"{IconDir}/event.png", new Vector2(480f, -308f), 58f, "Boss TG");

            // 4. Replace Right Main Menu Buttons with 3 Authentic Spine UI Buildings + 2 Icon Shortcuts
            StyleAsSpineBuildingButton(
                lobby.campaignButton,
                "Assets/BoomBaAssets/Spine/ui/thamhiem/skeleton_SkeletonData.asset",
                "Assets/BoomBaAssets/Spine/ui/thamhiem/skeleton_Material.mat",
                "Idle",
                new Vector2(235f, 110f), new Vector2(210f, 155f), 0.34f, new Vector2(0f, -40f), "THÁM HIỂM PvE"
            );
            StyleAsSpineBuildingButton(
                lobby.equipButton,
                "Assets/BoomBaAssets/Spine/ui/trangbi/skeleton_SkeletonData.asset",
                "Assets/BoomBaAssets/Spine/ui/trangbi/skeleton_Material.mat",
                "animation",
                new Vector2(475f, 110f), new Vector2(210f, 155f), 0.34f, new Vector2(0f, -40f), "TRANG BỊ"
            );
            StyleAsSpineBuildingButton(
                lobby.enterBattleButton,
                "Assets/BoomBaAssets/Spine/ui/tranhcup/Cup_SkeletonData.asset",
                "Assets/BoomBaAssets/Spine/ui/tranhcup/Cup_Material.mat",
                "Idle",
                new Vector2(355f, -95f), new Vector2(240f, 165f), 0.36f, new Vector2(0f, -45f), "TRANH CÚP • VÀO TRẬN!"
            );

            StyleAsOriginalIconButton(lobby.upgradeButton, $"{IconDir}/upgrade_bomb.png", new Vector2(145f, -110f), 74f, "Nâng Cấp");

            // Map Select button uses 3D Island sprite from map_boss.png!
            Sprite firstIsland = LoadIslandSprite(0);
            if (firstIsland != null)
                StyleAsOriginalIconButtonSprite(lobby.mapSelectButton, firstIsland, new Vector2(545f, -110f), 86f, "Chọn Map");
            else
                StyleAsOriginalIconButton(lobby.mapSelectButton, $"{IconDir}/rank.png", new Vector2(545f, -110f), 74f, "Chọn Map");

            // 5. Attach 3D Island sprites to MapSelectPanel map buttons if present
            if (lobby.mapSelectPanel != null && lobby.mapSelectPanel.mapButtons != null)
            {
                for (int i = 0; i < lobby.mapSelectPanel.mapButtons.Length; i++)
                {
                    var mb = lobby.mapSelectPanel.mapButtons[i];
                    if (mb == null) continue;
                    Sprite isl = LoadIslandSprite(i % 7);
                    if (isl == null) continue;
                    Transform existing = mb.transform.Find("IslandIcon");
                    Image iconImg;
                    if (existing != null) iconImg = existing.GetComponent<Image>();
                    else
                    {
                        var go = new GameObject("IslandIcon");
                        go.transform.SetParent(mb.transform, false);
                        var rt = go.AddComponent<RectTransform>();
                        rt.anchoredPosition = new Vector2(-58f, 0f);
                        rt.sizeDelta = new Vector2(52f, 44f);
                        iconImg = go.AddComponent<Image>();
                        iconImg.raycastTarget = false;
                    }
                    iconImg.sprite = isl;
                    iconImg.preserveAspect = true;
                }
            }

            EditorUtility.SetDirty(lobby);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, LobbyScenePath);
        }

        private static void BuildAuthenticTopProfileDecor(Transform canvasTransform, LobbySceneController lobby)
        {
            Transform existingCanvas = canvasTransform.Find("P18_TopProfileDecor");
            if (existingCanvas != null) Object.DestroyImmediate(existingCanvas.gameObject);

            Transform parent = (lobby.playerNameText != null && lobby.playerNameText.transform.parent != null)
                ? lobby.playerNameText.transform.parent
                : canvasTransform;

            Transform existingLocal = parent.Find("P18_TopProfileDecor");
            if (existingLocal != null) Object.DestroyImmediate(existingLocal.gameObject);

            var root = new GameObject("P18_TopProfileDecor");
            root.transform.SetParent(parent, false);
            var rRt = root.AddComponent<RectTransform>();
            rRt.anchorMin = new Vector2(0.5f, 0.5f); rRt.anchorMax = new Vector2(0.5f, 0.5f);
            rRt.anchoredPosition = Vector2.zero;
            rRt.sizeDelta = new Vector2(1280f, 80f);
            // Put behind TopInfoBar texts!
            root.transform.SetSiblingIndex(0);

            // PlayerBGR + Avatar + Level bar neatly behind PlayerNameText
            CreateDecorImg("PlayerBGR", root.transform, LoadSprite($"{IconDir}/PlayerBGR.png"), new Vector2(-385f, 2f), new Vector2(335f, 54f));
            CreateDecorImg("AvatarFrame", root.transform, LoadSprite($"{IconDir}/Avatar.png"), new Vector2(-542f, 2f), new Vector2(54f, 54f));
            CreateDecorImg("LevelBg", root.transform, LoadSprite($"{IconDir}/level_bgr.png"), new Vector2(-368f, -18f), new Vector2(190f, 12f));
            CreateDecorImg("LevelFill", root.transform, LoadSprite($"{IconDir}/process_level.png"), new Vector2(-398f, -18f), new Vector2(126f, 12f));

            // Gold & Gem authentic icons neatly placed beside stats text
            CreateDecorImg("GoldIcon", root.transform, LoadSprite($"{CommonIconDir}/gold.png"), new Vector2(-148f, 14f), new Vector2(26f, 26f));
            CreateDecorImg("GemIcon", root.transform, LoadSprite($"{CommonIconDir}/gem.png"), new Vector2(52f, 14f), new Vector2(24f, 24f));

            if (lobby.playerNameText != null)
                lobby.playerNameText.rectTransform.anchoredPosition = new Vector2(-335f, 14f);
        }

        private static void CreateDecorImg(string name, Transform parent, Sprite sp, Vector2 pos, Vector2 size)
        {
            if (sp == null) return;
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var img = go.AddComponent<Image>();
            img.sprite = sp;
            img.preserveAspect = true;
            img.raycastTarget = false;
        }

        private static void StyleAsOriginalIconButton(Button btn, string spritePath, Vector2 pos, float iconSize, string label)
        {
            StyleAsOriginalIconButtonSprite(btn, LoadSprite(spritePath), pos, iconSize, label);
        }

        private static void StyleAsOriginalIconButtonSprite(Button btn, Sprite sp, Vector2 pos, float iconSize, string label)
        {
            if (btn == null) return;
            var rt = btn.GetComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(iconSize + 24f, iconSize + 22f);

            // Remove any previous Spine child if re-running
            var oldSpine = btn.transform.Find("SpineUI");
            if (oldSpine != null) Object.DestroyImmediate(oldSpine.gameObject);

            // Replace flat rectangle button background with transparent authentic cartoon icon!
            var img = btn.GetComponent<Image>();
            if (img != null && sp != null)
            {
                img.sprite = sp;
                img.type = Image.Type.Simple;
                img.preserveAspect = true;
                img.color = Color.white;
            }

            // Crisp small white-with-black-outline label neatly below the icon
            var txt = btn.GetComponentInChildren<Text>(true);
            if (txt != null)
            {
                if (!string.IsNullOrEmpty(label)) txt.text = label;
                txt.fontSize = 13;
                txt.fontStyle = FontStyle.Bold;
                txt.color = Color.white;
                txt.alignment = TextAnchor.MiddleCenter;
                txt.horizontalOverflow = HorizontalWrapMode.Overflow;
                txt.verticalOverflow = VerticalWrapMode.Overflow;
                txt.rectTransform.anchoredPosition = new Vector2(0f, -(iconSize * 0.5f + 4f));
                txt.rectTransform.sizeDelta = new Vector2(iconSize + 36f, 20f);
                var outline = txt.GetComponent<Outline>() ?? txt.gameObject.AddComponent<Outline>();
                outline.effectColor = new Color(0f, 0f, 0f, 0.92f);
                outline.effectDistance = new Vector2(1.4f, -1.4f);
            }
        }

        private static void StyleAsSpineBuildingButton(
            Button btn, string skelPath, string matPath, string animName,
            Vector2 pos, Vector2 size, float scale, Vector2 spineOffset, string label)
        {
            if (btn == null) return;
            var rt = btn.GetComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;

            // Make button hit-area transparent so Spine building shines cleanly without flat rectangle box
            var bgImg = btn.GetComponent<Image>();
            if (bgImg != null)
            {
                bgImg.sprite = null;
                bgImg.color = new Color(0f, 0f, 0f, 0.01f);
            }

            var oldSpine = btn.transform.Find("SpineUI");
            if (oldSpine != null) Object.DestroyImmediate(oldSpine.gameObject);

            var skelAsset = AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>(skelPath);
            var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (skelAsset != null)
            {
                var spGo = new GameObject("SpineUI");
                spGo.transform.SetParent(btn.transform, false);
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

            var txt = btn.GetComponentInChildren<Text>(true);
            if (txt != null)
            {
                txt.text = label;
                txt.fontSize = 18;
                txt.fontStyle = FontStyle.Bold;
                txt.color = new Color(1f, 0.95f, 0.45f, 1f);
                txt.alignment = TextAnchor.MiddleCenter;
                txt.horizontalOverflow = HorizontalWrapMode.Overflow;
                txt.rectTransform.anchoredPosition = new Vector2(0f, -size.y * 0.45f);
                txt.rectTransform.sizeDelta = new Vector2(size.x + 20f, 28f);
                txt.transform.SetAsLastSibling();
                var outline = txt.GetComponent<Outline>() ?? txt.gameObject.AddComponent<Outline>();
                outline.effectColor = Color.black;
                outline.effectDistance = new Vector2(1.8f, -1.8f);
            }
        }

        private static void OverhaulBattleScene()
        {
            var scene = EditorSceneManager.OpenScene(BattleScenePath, OpenSceneMode.Single);
            var hud = Object.FindFirstObjectByType<BattleHUD>();
            if (hud == null) return;

            // 1. Remove bulky Top-Left & Top-Right gray/blue HP panels (HP is on OverheadUnitUI like YouTube original!)
            HideTopHpPanelElements(hud);

            // 2. Clean compact Timer + mini stats at Top-Left
            if (hud.timerText != null)
            {
                var tRt = hud.timerText.rectTransform;
                var parentImg = hud.timerText.transform.parent != null ? hud.timerText.transform.parent.GetComponent<Image>() : null;
                if (parentImg != null && parentImg.gameObject != hud.gameObject)
                {
                    parentImg.color = new Color(0.05f, 0.08f, 0.14f, 0.72f);
                    var pRt = parentImg.rectTransform;
                    pRt.sizeDelta = new Vector2(126f, 44f);
                }
                hud.timerText.color = Color.white;
                hud.timerText.fontSize = 24;
                var o = hud.timerText.GetComponent<Outline>() ?? hud.timerText.gameObject.AddComponent<Outline>();
                o.effectColor = Color.black;
            }
            if (hud.playerStatsSummaryText != null)
            {
                hud.playerStatsSummaryText.color = new Color(1f, 0.96f, 0.6f, 1f);
                hud.playerStatsSummaryText.fontSize = 15;
                var o = hud.playerStatsSummaryText.GetComponent<Outline>() ?? hud.playerStatsSummaryText.gameObject.AddComponent<Outline>();
                o.effectColor = Color.black;
            }

            // 3. Replace SPACE Bomb button icon with authentic 3D glossy Bomb (Boom01-Idle_0.png) inside subtle circle
            Sprite bomb3D = LoadSprite(Bomb3DPath);
            Sprite circleSp = LoadSprite(CirclePath);
            if (hud.bombButton != null && bomb3D != null)
            {
                var btnImg = hud.bombButton.GetComponent<Image>();
                if (btnImg != null && circleSp != null)
                {
                    btnImg.sprite = circleSp;
                    btnImg.preserveAspect = true;
                    btnImg.color = new Color(1f, 1f, 1f, 0.35f);
                }

                var childImgs = hud.bombButton.GetComponentsInChildren<Image>(true);
                bool replaced = false;
                foreach (var ci in childImgs)
                {
                    if (ci.gameObject == hud.bombButton.gameObject) continue;
                    bool isKeyBadge = ci.name.IndexOf("Key", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                                      ci.name.IndexOf("Badge", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                                      ci.GetComponentInChildren<Text>(true) != null;
                    if (isKeyBadge)
                    {
                        ci.sprite = circleSp;
                        ci.color = new Color(0.05f, 0.08f, 0.12f, 0.85f);
                        ci.rectTransform.sizeDelta = new Vector2(56f, 22f);
                        continue;
                    }
                    if (!replaced)
                    {
                        ci.sprite = bomb3D;
                        ci.preserveAspect = true;
                        ci.color = Color.white;
                        ci.rectTransform.anchoredPosition = new Vector2(0f, 4f);
                        ci.rectTransform.sizeDelta = new Vector2(84f, 84f);
                        replaced = true;
                    }
                    else
                    {
                        ci.enabled = false;
                    }
                }
                if (!replaced)
                {
                    var go = new GameObject("Bomb3DIcon");
                    go.transform.SetParent(hud.bombButton.transform, false);
                    var rt = go.AddComponent<RectTransform>();
                    rt.anchoredPosition = Vector2.zero;
                    rt.sizeDelta = new Vector2(84f, 84f);
                    var im = go.AddComponent<Image>();
                    im.sprite = bomb3D;
                    im.preserveAspect = true;
                    im.raycastTarget = false;
                }
            }

            // 4. EndGamePanel: assign authentic 3D Stars (gamescene/popupendgame/star & star_off) + Title Win/Lose
            Sprite star3D = LoadSprite($"{EndPopupDir}/star.png");
            Sprite starOff3D = LoadSprite($"{EndPopupDir}/star_off.png");
            Sprite winTitle = LoadSprite($"{EndPopupDir}/title_Win.png");
            Sprite loseTitle = LoadSprite($"{EndPopupDir}/title_Lose.png");

            if (star3D != null) hud.starOnSprite = star3D;
            if (starOff3D != null) hud.starOffSprite = starOff3D;
            if (winTitle != null) hud.winTitleSprite = winTitle;
            if (loseTitle != null) hud.loseTitleSprite = loseTitle;

            if (hud.starIcons != null && star3D != null)
            {
                for (int i = 0; i < hud.starIcons.Length; i++)
                {
                    if (hud.starIcons[i] == null) continue;
                    hud.starIcons[i].sprite = star3D;
                    hud.starIcons[i].preserveAspect = true;
                    hud.starIcons[i].color = Color.white;
                    hud.starIcons[i].rectTransform.sizeDelta = new Vector2(72f, 72f);
                }
            }

            EditorUtility.SetDirty(hud);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, BattleScenePath);
        }

        private static void HideTopHpPanelElements(BattleHUD hud)
        {
            Canvas rootCanvas = hud.GetComponentInParent<Canvas>();

            // 1. Climb from playerPortraitImage to direct child of Canvas -> disable its bulky gray panel Image!
            if (hud.playerPortraitImage != null)
            {
                Transform topPanel = ClimbToCanvasChild(hud.playerPortraitImage.transform, rootCanvas);
                if (topPanel != null)
                {
                    var pImg = topPanel.GetComponent<Image>();
                    if (pImg != null) pImg.enabled = false;
                }
                hud.playerPortraitImage.gameObject.SetActive(false);
                if (hud.playerPortraitImage.transform.parent != null && hud.playerPortraitImage.transform.parent != topPanel)
                    hud.playerPortraitImage.transform.parent.gameObject.SetActive(false);
            }
            if (hud.playerHpFill != null)
            {
                if (hud.playerHpFill.transform.parent != null && hud.playerHpFill.transform.parent.name.IndexOf("Hp", System.StringComparison.OrdinalIgnoreCase) >= 0)
                    hud.playerHpFill.transform.parent.gameObject.SetActive(false);
                else
                    hud.playerHpFill.gameObject.SetActive(false);
            }
            if (hud.playerHpText != null) hud.playerHpText.gameObject.SetActive(false);

            // 2. Climb from botPortraitImage to direct child of Canvas -> hide the entire bulky blue Bot HP box!
            if (hud.botPortraitImage != null)
            {
                Transform botPanel = ClimbToCanvasChild(hud.botPortraitImage.transform, rootCanvas);
                if (botPanel != null)
                {
                    bool hasUtilBtns = (hud.pauseButton != null && hud.pauseButton.transform.IsChildOf(botPanel)) ||
                                       (hud.chatButton != null && hud.chatButton.transform.IsChildOf(botPanel));
                    if (!hasUtilBtns)
                        botPanel.gameObject.SetActive(false);
                    else
                    {
                        var pImg = botPanel.GetComponent<Image>();
                        if (pImg != null) pImg.enabled = false;
                        foreach (Transform ch in botPanel)
                        {
                            if ((hud.pauseButton != null && hud.pauseButton.transform.IsChildOf(ch)) ||
                                (hud.chatButton != null && hud.chatButton.transform.IsChildOf(ch)))
                                continue;
                            ch.gameObject.SetActive(false);
                        }
                    }
                }
                hud.botPortraitImage.gameObject.SetActive(false);
            }
            if (hud.botHpFill != null)
            {
                if (hud.botHpFill.transform.parent != null && hud.botHpFill.transform.parent.name.IndexOf("Hp", System.StringComparison.OrdinalIgnoreCase) >= 0)
                    hud.botHpFill.transform.parent.gameObject.SetActive(false);
                else
                    hud.botHpFill.gameObject.SetActive(false);
            }
            if (hud.botHpText != null) hud.botHpText.gameObject.SetActive(false);
        }

        private static Transform ClimbToCanvasChild(Transform t, Canvas canvas)
        {
            if (t == null || canvas == null) return t?.parent;
            Transform cur = t;
            while (cur.parent != null && cur.parent != canvas.transform)
                cur = cur.parent;
            return cur;
        }

        private static Sprite LoadIslandSprite(int idx)
        {
            var assets = AssetDatabase.LoadAllAssetsAtPath(MapBossPath);
            var list = new List<Sprite>();
            foreach (var a in assets)
                if (a is Sprite s) list.Add(s);
            return idx >= 0 && idx < list.Count ? list[idx] : null;
        }

        private static Sprite LoadSprite(string path) => AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
}
#endif
