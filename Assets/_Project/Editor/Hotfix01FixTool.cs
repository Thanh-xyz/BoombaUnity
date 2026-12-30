#if UNITY_EDITOR
using BoomBa.Data;
using BoomBa.Player;
using BoomBa.UI;
using Spine.Unity;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.Editor
{
    public static class Hotfix01FixTool
    {
        private const string UiRoot = "Assets/BoomBaAssets/UI_Original";
        private const string SliceBgPath = "Assets/BoomBaAssets/UI_Original/equipscene/bgr_item_lable.png";
        private const string PedestalPath = "Assets/BoomBaAssets/UI_Original/equipscene/bgr_char.png";
        private const string LobbyScenePath = "Assets/_Project/Scenes/LobbyScene.unity";
        private const string BattleScenePath = "Assets/_Project/Scenes/BattleScene.unity";
        private const string BotPrefabPath = "Assets/_Project/Prefabs/Bot_TrauTre.prefab";

        // True avatarId mapping from character.txt
        private static readonly (int heroId, int avatarId)[] HeroAvatarMapping =
        {
            (1, 1),   // Sún Ngơ
            (2, 11),  // Trẩu Tre
            (3, 21),  // Mốc Xoăn
            (4, 31),  // Phệ Dô
            (5, 41),  // Tí Lùn
            (6, 51),  // Tiên cá
            (7, 84),  // Sóc
        };

        [MenuItem("BoomBa/HOTFIX_01/Apply Hero Mapping & UI Fixes")]
        public static void ApplyAllFixes()
        {
            // 1. Generate URP 2D Material + Atlas + SkeletonData for hero/{11,21,31,41,51,84}
            SpineAssetImporterTool.GenerateAllSpineAssets();

            // 2. Fix Hero_1..7.asset skeletonDataAsset mappings using true avatarId
            var heroes = FixHeroAssets();

            // 3. Fix Bot_TrauTre.prefab to use Player11_SkeletonData + Hero_2.asset
            FixBotPrefab(heroes[1]);

            // 4. Configure 9-slice on bgr_item_lable.png (16,16,16,16)
            ConfigureNineSlice(SliceBgPath, new Vector4(16, 16, 16, 16));
            Sprite slicedBg = AssetDatabase.LoadAssetAtPath<Sprite>(SliceBgPath);
            Sprite pedestalSp = AssetDatabase.LoadAssetAtPath<Sprite>(PedestalPath);

            // 5. Fix LobbyScene UI graphics & layout
            FixLobbyScene(heroes, slicedBg, pedestalSp);

            // 6. Fix BattleScene HUD portraits & dynamic skill label + Bot visual
            FixBattleScene(heroes);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[HOTFIX_01] Applied true Hero avatarId mapping (1,11,21,31,41,51,84), LobbyScene 9-slice/layout fixes, and BattleHUD portraits/skill label!");
        }

        private static CharacterData[] FixHeroAssets()
        {
            var result = new CharacterData[7];
            var fallback41 = AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>("Assets/BoomBaAssets/Spine/hero/41/Player41_SkeletonData.asset");

            for (int i = 0; i < HeroAvatarMapping.Length; i++)
            {
                var (heroId, avatarId) = HeroAvatarMapping[i];
                string heroPath = $"Assets/_Project/Data/Heroes/Hero_{heroId}.asset";
                var hero = AssetDatabase.LoadAssetAtPath<CharacterData>(heroPath);
                string skelPath = $"Assets/BoomBaAssets/Spine/hero/{avatarId}/Player{avatarId}_SkeletonData.asset";
                var skel = AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>(skelPath);

                // Validate runtime SkeletonData parse (especially Player51 & Player84)
                bool parsedOk = false;
                if (skel != null)
                {
                    skel.Clear();
                    var sd = skel.GetSkeletonData(false);
                    parsedOk = (sd != null && sd.Animations.Count > 0);
                }

                if (!parsedOk)
                {
                    Debug.LogWarning($"[HOTFIX_01] Hero {heroId} (Player{avatarId}) failed Spine 3.4 parse; falling back to Player41.");
                    skel = fallback41;
                }
                else
                {
                    Debug.Log($"[HOTFIX_01] Verified Hero {heroId} -> Player{avatarId}_SkeletonData OK!");
                }

                if (hero != null)
                {
                    hero.skeletonDataAsset = skel;
                    EditorUtility.SetDirty(hero);
                }
                result[i] = hero;
            }
            return result;
        }

        private static void FixBotPrefab(CharacterData trauTreHero)
        {
            if (trauTreHero == null || trauTreHero.skeletonDataAsset == null) return;
            GameObject root = PrefabUtility.LoadPrefabContents(BotPrefabPath);
            if (root == null) return;
            try
            {
                var stats = root.GetComponent<UnitStats>();
                if (stats != null)
                {
                    stats.characterData = trauTreHero;
                    stats.heroDbId = 2;
                }
                var sk = root.GetComponentInChildren<SkeletonAnimation>();
                if (sk != null)
                {
                    sk.skeletonDataAsset = trauTreHero.skeletonDataAsset;
                    sk.pmaVertexColors = false;
                    sk.Initialize(true);
                    sk.AnimationName = "Idle_Down";
                }
                PrefabUtility.SaveAsPrefabAsset(root, BotPrefabPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        private static void ConfigureNineSlice(string path, Vector4 border)
        {
            var imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp == null) return;
            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Single;
            imp.spriteBorder = border;
            imp.filterMode = FilterMode.Bilinear;
            imp.textureCompression = TextureImporterCompression.Uncompressed;
            imp.mipmapEnabled = false;
            imp.alphaIsTransparency = true;
            imp.SaveAndReimport();
        }

        private static void FixLobbyScene(CharacterData[] heroes, Sprite slicedBg, Sprite pedestalSp)
        {
            var scene = EditorSceneManager.OpenScene(LobbyScenePath, OpenSceneMode.Single);
            var lobby = Object.FindFirstObjectByType<LobbySceneController>();
            var canvas = Object.FindFirstObjectByType<Canvas>();
            if (lobby == null || canvas == null) return;

            lobby.heroCatalog = heroes;

            // 1. Replace TopInfoBar with clean 9-sliced dark navy bar (#102438E8, 1240x86)
            var topBar = GameObject.Find("TopInfoBar");
            if (topBar != null)
            {
                var rt = topBar.GetComponent<RectTransform>();
                rt.anchoredPosition = new Vector2(0, 310);
                rt.sizeDelta = new Vector2(1240, 86);
                var img = topBar.GetComponent<Image>();
                if (img != null && slicedBg != null)
                {
                    img.sprite = slicedBg;
                    img.type = Image.Type.Sliced;
                    ColorUtility.TryParseHtmlString("#102438E8", out Color topColor);
                    img.color = topColor;
                }
            }

            // 2. Move Spine Preview to LEFT side so popups never cover it!
            if (lobby.heroPreviewSpine != null)
            {
                lobby.heroPreviewSpine.transform.position = new Vector3(-4.0f, -1.5f, 0f);
                lobby.heroPreviewSpine.transform.localScale = new Vector3(2.3f, 2.3f, 1f);
                lobby.heroPreviewSpine.skeletonDataAsset = heroes[4] != null ? heroes[4].skeletonDataAsset : heroes[0].skeletonDataAsset;
                lobby.heroPreviewSpine.pmaVertexColors = false;
                lobby.heroPreviewSpine.Initialize(true);
                lobby.heroPreviewSpine.AnimationName = "Idle_Down";
            }
            if (lobby.petPreviewSpine != null)
            {
                lobby.petPreviewSpine.transform.position = new Vector3(-5.5f, -1.5f, 0f);
                lobby.petPreviewSpine.transform.localScale = new Vector3(1.6f, 1.6f, 1f);
            }
            if (lobby.bombPreviewSpine != null)
            {
                lobby.bombPreviewSpine.transform.position = new Vector3(-2.7f, -1.45f, 0f);
                lobby.bombPreviewSpine.transform.localScale = new Vector3(1.85f, 1.85f, 1f);
            }

            // Add upright pedestal behind preview in world space (proper vertical aspect ratio)
            var pedestal = GameObject.Find("PreviewPedestal");
            if (pedestal == null && pedestalSp != null)
            {
                pedestal = new GameObject("PreviewPedestal");
                pedestal.transform.position = new Vector3(-4.0f, -0.35f, 2f);
                pedestal.transform.localScale = new Vector3(1.05f, 1.05f, 1f);
                var sr = pedestal.AddComponent<SpriteRenderer>();
                sr.sprite = pedestalSp;
                sr.sortingLayerName = "Ground";
                sr.sortingOrder = -20;
                sr.color = new Color(1f, 1f, 1f, 0.85f);
            }

            // 3. Re-style & position ALL right-hand panels at (240, -30), size (740, 520), 9-slice #14263AEF
            ColorUtility.TryParseHtmlString("#14263AEF", out Color panelColor);
            ColorUtility.TryParseHtmlString("#1E354DF0", out Color slotColor);

            GameObject[] rightPanels =
            {
                lobby.equipPanel != null ? lobby.equipPanel.gameObject : null,
                lobby.mapSelectPanel != null ? lobby.mapSelectPanel.gameObject : null,
                lobby.upgradePanel != null ? lobby.upgradePanel.gameObject : null,
                lobby.dailyRewardPanel != null ? lobby.dailyRewardPanel.gameObject : null,
                lobby.campaignPanel != null ? lobby.campaignPanel.gameObject : null,
            };

            foreach (var p in rightPanels)
            {
                if (p == null) continue;
                var rt = p.GetComponent<RectTransform>();
                if (rt != null)
                {
                    rt.anchoredPosition = new Vector2(240f, -30f);
                    rt.sizeDelta = new Vector2(740f, 520f);
                }
                var img = p.GetComponent<Image>();
                if (img != null && slicedBg != null)
                {
                    img.sprite = slicedBg;
                    img.type = Image.Type.Sliced;
                    img.color = panelColor;
                }
                // Ensure popup panels render ABOVE all main Lobby buttons!
                p.transform.SetAsLastSibling();
            }

            // 4. Fix EquipPanel slots: replace Rounded.png with 9-sliced bgr_item_lable.png (#1E354DF0), white bold labels + outline
            if (lobby.equipPanel != null && lobby.equipPanel.itemButtons != null)
            {
                for (int i = 0; i < lobby.equipPanel.itemButtons.Length; i++)
                {
                    var btn = lobby.equipPanel.itemButtons[i];
                    if (btn == null) continue;
                    var img = btn.GetComponent<Image>();
                    if (img != null && slicedBg != null)
                    {
                        img.sprite = slicedBg;
                        img.type = Image.Type.Sliced;
                        img.color = slotColor;
                    }
                    if (lobby.equipPanel.itemIcons != null && i < lobby.equipPanel.itemIcons.Length && lobby.equipPanel.itemIcons[i] != null)
                    {
                        lobby.equipPanel.itemIcons[i].preserveAspect = true;
                    }
                    if (lobby.equipPanel.itemLabels != null && i < lobby.equipPanel.itemLabels.Length && lobby.equipPanel.itemLabels[i] != null)
                    {
                        var lbl = lobby.equipPanel.itemLabels[i];
                        lbl.color = Color.white;
                        lbl.fontStyle = FontStyle.Bold;
                        var outline = lbl.GetComponent<Outline>();
                        if (outline == null) outline = lbl.gameObject.AddComponent<Outline>();
                        outline.effectColor = new Color(0f, 0f, 0f, 0.9f);
                        outline.effectDistance = new Vector2(1.5f, -1.5f);
                    }
                }
                EditorUtility.SetDirty(lobby.equipPanel);
            }

            // Also fix DailyRewardPanel day slots so they don't use striped Rounded.png
            if (lobby.dailyRewardPanel != null && lobby.dailyRewardPanel.dayButtons != null)
            {
                for (int i = 0; i < lobby.dailyRewardPanel.dayButtons.Length; i++)
                {
                    var btn = lobby.dailyRewardPanel.dayButtons[i];
                    if (btn == null) continue;
                    var img = btn.GetComponent<Image>();
                    if (img != null && slicedBg != null)
                    {
                        img.sprite = slicedBg;
                        img.type = Image.Type.Sliced;
                        img.color = slotColor;
                    }
                    if (lobby.dailyRewardPanel.dayLabels != null && i < lobby.dailyRewardPanel.dayLabels.Length && lobby.dailyRewardPanel.dayLabels[i] != null)
                    {
                        lobby.dailyRewardPanel.dayLabels[i].color = Color.white;
                    }
                }
            }

            EditorUtility.SetDirty(lobby);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, LobbyScenePath);
        }

        private static void FixBattleScene(CharacterData[] heroes)
        {
            var scene = EditorSceneManager.OpenScene(BattleScenePath, OpenSceneMode.Single);

            // Wire updated Hero_1..7 on HeroSkillController
            var heroSkill = Object.FindFirstObjectByType<HeroSkillController>();
            if (heroSkill != null)
            {
                heroSkill.heroCatalog = heroes;
                EditorUtility.SetDirty(heroSkill);
            }

            // Ensure Bot in BattleScene has Hero_2 (Trẩu Tre) + Player11
            var bot = Object.FindFirstObjectByType<BoomBa.AI.BotController>();
            if (bot != null && heroes[1] != null)
            {
                var bStats = bot.GetComponent<UnitStats>();
                if (bStats != null) { bStats.characterData = heroes[1]; bStats.heroDbId = 2; EditorUtility.SetDirty(bStats); }
                var bSk = bot.GetComponentInChildren<SkeletonAnimation>();
                if (bSk != null && heroes[1].skeletonDataAsset != null)
                {
                    bSk.skeletonDataAsset = heroes[1].skeletonDataAsset;
                    bSk.pmaVertexColors = false;
                    bSk.Initialize(true);
                    bSk.AnimationName = "Idle_Down";
                    EditorUtility.SetDirty(bSk);
                }
            }

            // Wire BattleHUD portraits (fill the 2 blank white avatar boxes) + dynamic skill label
            var hud = Object.FindFirstObjectByType<BattleHUD>();
            if (hud != null)
            {
                hud.playerPortraitImage = null;
                hud.botPortraitImage = null;
                var allImages = Object.FindObjectsByType<Image>(FindObjectsSortMode.None);
                foreach (var img in allImages)
                {
                    string n = img.gameObject.name.ToLowerInvariant();
                    if (n == "playerportrait" || n == "player_portrait")
                        hud.playerPortraitImage = img;
                    else if (n == "botportrait" || n == "bot_portrait")
                        hud.botPortraitImage = img;
                }
                // Fallback if exact child names differ
                if (hud.playerPortraitImage == null)
                {
                    foreach (var img in allImages)
                    {
                        string n = img.gameObject.name.ToLowerInvariant();
                        if (n.Contains("playeravatar") && img.transform.childCount > 0)
                        {
                            hud.playerPortraitImage = img.transform.GetChild(0).GetComponent<Image>();
                            break;
                        }
                    }
                }

                // Apply default portraits right in edit mode too
                if (hud.playerPortraitImage != null && heroes[0] != null && heroes[0].portraitSprite != null)
                {
                    hud.playerPortraitImage.sprite = heroes[0].portraitSprite;
                    hud.playerPortraitImage.preserveAspect = true;
                    hud.playerPortraitImage.color = Color.white;
                    EditorUtility.SetDirty(hud.playerPortraitImage);
                }
                if (hud.botPortraitImage != null && heroes[1] != null && heroes[1].portraitSprite != null)
                {
                    hud.botPortraitImage.sprite = heroes[1].portraitSprite;
                    hud.botPortraitImage.preserveAspect = true;
                    hud.botPortraitImage.color = Color.white;
                    EditorUtility.SetDirty(hud.botPortraitImage);
                }

                // Find "Z - Bật nhảy" label text for dynamic skill label
                if (hud.skillLabelText == null)
                {
                    var allTexts = Object.FindObjectsByType<Text>(FindObjectsSortMode.None);
                    foreach (var t in allTexts)
                    {
                        if (t != null && (t.text.Contains("Bật nhảy") || t.gameObject.name.ToLowerInvariant().Contains("skilllabel")))
                        {
                            hud.skillLabelText = t;
                            break;
                        }
                    }
                }
                if (hud.skillLabelText != null && heroes[0] != null)
                {
                    hud.skillLabelText.text = $"Z - {heroes[0].skillName}";
                    EditorUtility.SetDirty(hud.skillLabelText);
                }

                Debug.Log($"[HOTFIX_01] BattleHUD wired: playerPortrait={(hud.playerPortraitImage != null ? hud.playerPortraitImage.name : "NULL")}, botPortrait={(hud.botPortraitImage != null ? hud.botPortraitImage.name : "NULL")}, skillLabel={(hud.skillLabelText != null ? hud.skillLabelText.name : "NULL")}");
                EditorUtility.SetDirty(hud);
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, BattleScenePath);
        }
    }
}
#endif
