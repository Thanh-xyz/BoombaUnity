#if UNITY_EDITOR
using System;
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
    public static class UI13ExplorationRoomBossBuilder
    {
        private const string LobbyScenePath = "Assets/_Project/Scenes/LobbyScene.unity";
        private const string UiRoot = "Assets/BoomBaAssets/UI_Original";
        private const string SpineMonsterRoot = "Assets/BoomBaAssets/Spine/monster";

        [MenuItem("BoomBa/UI_13/Import Monster 16..28 & Build RoomBoss Exploration")]
        public static void BuildUI13()
        {
            // 1. Import 13 new monster Spines (16..28) -> SkeletonDataAsset (URP 2D Sprite-Unlit-Default)
            int importedMonsters = ImportMonsters16To28();

            // 2. Ensure Sprite settings for ava_monster_*.png & roomscene UI & slice map_boss_super.png like map_boss.png
            EnsureFolderSprites($"{UiRoot}/avatar_monster", "ava_monster_*.png");
            EnsureNineSlice($"{UiRoot}/common/tooltip/tip1_content.png", new Vector4(14, 14, 14, 14));
            SliceSuperIslandsLikeNormal();
            AssetDatabase.Refresh();

            var scene = EditorSceneManager.OpenScene(LobbyScenePath, OpenSceneMode.Single);
            var lobby = UnityEngine.Object.FindFirstObjectByType<LobbySceneController>();
            if (lobby == null || lobby.campaignPanel == null)
            {
                Debug.LogError("[UI_13] Missing LobbySceneController or CampaignPanelController!");
                return;
            }

            var camp = lobby.campaignPanel;
            var root = camp.gameObject;
            var expl = root.GetComponent<RoomBossExplorationController>();
            if (expl == null) expl = root.AddComponent<RoomBossExplorationController>();
            expl.campaignPanel = camp;
            expl.lobby = lobby;

            // Load 26 ava_monster sprites
            var avaList = new List<Sprite>();
            if (Directory.Exists($"{UiRoot}/avatar_monster"))
            {
                var files = Directory.GetFiles($"{UiRoot}/avatar_monster", "ava_monster_*.png");
                Array.Sort(files);
                foreach (var f in files)
                {
                    var sp = LoadSprite(f.Replace("\\", "/"));
                    if (sp != null) avaList.Add(sp);
                }
            }
            expl.monsterAvatarSprites = avaList.ToArray();

            // Load 7 normal & 7 super island sprites
            expl.normalIslandSprites = LoadMultipleSprites($"{UiRoot}/roomscene/map_boss.png");
            expl.superIslandSprites = LoadMultipleSprites($"{UiRoot}/roomscene/map_boss_super.png");
            expl.normalBackdropSprite = LoadSprite($"{UiRoot}/roomscene/bgr_xephang.png");
            expl.superBackdropSprite = LoadSprite($"{UiRoot}/roomscene/bgr_boss_super.png");

            // ==================== A. UPGRADE IslandMapView ====================
            var mapView = camp.islandMapRoot != null ? camp.islandMapRoot.transform : null;
            if (mapView != null)
            {
                // Remove old UI_13 additions if re-running
                foreach (var n in new[] { "UI13_MiddleBg", "UI13_BottomControls", "UI13_PartySlots" })
                {
                    var ex = mapView.Find(n);
                    if (ex != null) UnityEngine.Object.DestroyImmediate(ex.gameObject);
                }

                // Middle backdrop (bgr_xephang / bgr_boss_super) right behind the 7 islands
                var midGo = new GameObject("UI13_MiddleBg");
                midGo.transform.SetParent(mapView, false);
                midGo.transform.SetSiblingIndex(0);
                var mrt = midGo.AddComponent<RectTransform>();
                mrt.anchoredPosition = new Vector2(0f, 18f);
                mrt.sizeDelta = new Vector2(1136f, 464f);
                var mImg = midGo.AddComponent<Image>();
                mImg.sprite = expl.normalBackdropSprite;
                mImg.raycastTarget = false;
                expl.middleBackdropImage = mImg;

                expl.modeHeaderTitleTxt = camp.headerStarsText;

                // Attach 7 Real Boss Spines onto the 7 Islands!
                // Island 0: 3/Boss01 | 1: 6/boss_beast | 2: 15/boss_dark | 3: 12/Boss04_jelly | 4: 9/03_golem | 5: 25/skeleton | 6: 28/Boss_earless
                int[] bossIds = { 3, 6, 15, 12, 9, 25, 28 };
                expl.islandImages = new Image[7];
                expl.islandBossSpines = new SkeletonGraphic[7];
                for (int i = 0; i < 7 && camp.islandButtons != null && i < camp.islandButtons.Length; i++)
                {
                    var ib = camp.islandButtons[i];
                    if (ib == null) continue;
                    expl.islandImages[i] = ib.GetComponent<Image>();
                    var oldBoss = ib.transform.Find("IslandBossSpine");
                    if (oldBoss != null) UnityEngine.Object.DestroyImmediate(oldBoss.gameObject);

                    var bSkel = LoadMonsterSkeleton(bossIds[i]);
                    var sg = CreateSpineGraphic("IslandBossSpine", ib.transform, bSkel, "Idle_Down", new Vector2(0f, 12f), 0.38f);
                    expl.islandBossSpines[i] = sg;
                }

                // Bottom Controls Bar: Normal / RISKY + PanelSetting_1 (Chat + Items_btn) + RankBossBtn
                var bot = new GameObject("UI13_BottomControls");
                bot.transform.SetParent(mapView, false);
                var botRt = bot.AddComponent<RectTransform>();
                botRt.anchorMin = Vector2.zero; botRt.anchorMax = Vector2.one;
                botRt.offsetMin = Vector2.zero; botRt.offsetMax = Vector2.zero;

                // TabButton (Normal & RISKY) bottom-left
                expl.normalModeBtn = CreateBtn("Normal", bot.transform, LoadSprite($"{UiRoot}/roomscene/btn_normal.png"), "Thường", new Vector2(-490f, -245f), new Vector2(96f, 100f), 17, Color.white, true);
                expl.normalModeBtn.GetComponentInChildren<Text>().rectTransform.anchoredPosition = new Vector2(0f, -36f);

                expl.superModeBtn = CreateBtn("RISKY", bot.transform, LoadSprite($"{UiRoot}/roomscene/btn_super.png"), "Siêu khó", new Vector2(-385f, -245f), new Vector2(96f, 100f), 17, Color.white, true);
                expl.superModeBtn.GetComponentInChildren<Text>().rectTransform.anchoredPosition = new Vector2(0f, -36f);

                // PanelSetting_1: bgr_chat + Chat + Equip_btn (Items_btn.png) + RankBoss
                var chatBar = CreateSliced("PanelSetting_1", bot.transform, LoadSprite($"{UiRoot}/roomscene/bgr_chat.png"), new Vector2(-115f, -258f), new Vector2(380f, 76f), Color.white);
                expl.chatBtn = CreateBtn("Button_Chat", chatBar.transform, LoadSprite($"{UiRoot}/lobby_icons/chat.png"), "", new Vector2(-148f, 2f), new Vector2(72f, 66f), 14, Color.white, false);
                CreateTxt("ChatLine1", chatBar.transform, "[Tổ đội] Sẵn sàng săn Boss Siêu Khó!", new Vector2(36f, 14f), new Vector2(270f, 22f), 14, new Color(0.373f, 0.796f, 0.996f, 1f), TextAnchor.MiddleLeft, true);
                CreateTxt("ChatLine2", chatBar.transform, "[Hệ thống] Đảo 6 & 7 đã mở khóa!", new Vector2(36f, -12f), new Vector2(270f, 22f), 14, new Color(0.373f, 0.796f, 0.996f, 1f), TextAnchor.MiddleLeft, true);

                expl.equipItemsBtn = CreateBtn("Equip_btn", bot.transform, LoadSprite($"{UiRoot}/roomscene/Items_btn.png"), "", new Vector2(138f, -256f), new Vector2(96f, 76f), 14, Color.white, false);
                expl.rankBossBtn = CreateBtn("RankBossBtn", bot.transform, LoadSprite($"{UiRoot}/rank/rank_2.png"), "BXH Boss", new Vector2(252f, -256f), new Vector2(96f, 76f), 15, Color.yellow, true);
                expl.rankBossBtn.GetComponentInChildren<Text>().rectTransform.anchoredPosition = new Vector2(0f, -34f);

                // 2 Team Party Slots (Slot1 & Slot2) bottom-right
                var party = new GameObject("UI13_PartySlots");
                party.transform.SetParent(mapView, false);
                Sprite bgrAva = LoadSprite($"{UiRoot}/common/bgr_ava.png");
                Sprite bgrTitle = LoadSprite($"{UiRoot}/roomscene/bgr_title.png");
                Sprite masterIco = LoadSprite($"{UiRoot}/roomscene/boos_room.png");
                Sprite readySp = LoadSprite($"{UiRoot}/roomscene/ready.png");
                Sprite inviteSp = LoadSprite($"{UiRoot}/roomscene/invite.png");

                var s1 = CreateSliced("Slot1", party.transform, bgrAva, new Vector2(380f, -256f), new Vector2(134f, 78f), Color.white);
                CreateImg("Master", s1.transform, masterIco, new Vector2(-46f, 20f), new Vector2(30f, 30f), Color.white, true);
                CreateImg("Ready", s1.transform, readySp, new Vector2(26f, 18f), new Vector2(68f, 34f), Color.white, true);
                var t1 = CreateImg("Title1", s1.transform, bgrTitle, new Vector2(0f, -22f), new Vector2(124f, 30f), Color.white, false);
                CreateTxt("Name1", t1.transform, "BoomerVN", Vector2.zero, new Vector2(114f, 24f), 14, Color.white, TextAnchor.MiddleCenter, true);

                var s2 = CreateSliced("Slot2", party.transform, bgrAva, new Vector2(516f, -256f), new Vector2(120f, 78f), Color.white);
                CreateImg("Invite", s2.transform, inviteSp, new Vector2(0f, 6f), new Vector2(46f, 46f), Color.white, true);
                CreateTxt("InvLbl", s2.transform, "Mời bạn", new Vector2(0f, -24f), new Vector2(100f, 22f), 14, Color.yellow, TextAnchor.MiddleCenter, true);
            }

            // ==================== B. ItemAvaMonster Row inside PopupGateBoss ====================
            if (camp.gateBossPopupRoot != null)
            {
                var bgInfo = camp.gateBossPopupRoot.transform.Find("bgrContent/BgInfo");
                if (bgInfo != null)
                {
                    var oldRow = bgInfo.Find("UI13_MonsterAvatars");
                    if (oldRow != null) UnityEngine.Object.DestroyImmediate(oldRow.gameObject);

                    var rowGo = new GameObject("UI13_MonsterAvatars");
                    rowGo.transform.SetParent(bgInfo, false);
                    var rrt = rowGo.AddComponent<RectTransform>();
                    rrt.anchoredPosition = new Vector2(0f, -18f);
                    rrt.sizeDelta = new Vector2(450f, 92f);
                    var hlg = rowGo.AddComponent<HorizontalLayoutGroup>();
                    hlg.spacing = 14f;
                    hlg.childAlignment = TextAnchor.MiddleCenter;
                    hlg.childForceExpandWidth = false;
                    hlg.childForceExpandHeight = false;
                    expl.monsterAvatarRow = rrt;
                }
            }

            // ==================== C. RankBoss Popup (993.8x597) & ToolTopBoss (190x60) ====================
            foreach (var n in new[] { "RankBoss", "ToolTopBoss" })
            {
                var ex = root.transform.Find(n);
                if (ex != null) UnityEngine.Object.DestroyImmediate(ex.gameObject);
            }

            var rankRoot = CreateBackdropRoot("RankBoss", root.transform, new Color(0f, 0f, 0f, 0.62f), out var rbBack);
            var rbFrame = CreateSliced("Bgr", rankRoot.transform, LoadSprite($"{UiRoot}/common/bgr-popup.png"), Vector2.zero, new Vector2(993.8f, 597f), Color.white);
            var rbInner = CreateSliced("bgrContent", rbFrame.transform, LoadSprite($"{UiRoot}/common/background/bgr_content_1.png"), new Vector2(0f, -22f), new Vector2(942f, 500f), Color.white);

            var rbClose = CreateBtn("Close", rbFrame.transform, LoadSprite($"{UiRoot}/common/button/btn_close_1.png"), "", new Vector2(462f, 266f), new Vector2(68f, 68f), 18, Color.white, false);
            Sprite tabOff = LoadSprite($"{UiRoot}/common/tab/tab_0_off.png");
            expl.tabThisWeekBtn = CreateBtn("TabThisWeek", rbFrame.transform, tabOff, "Tuần này", new Vector2(-280f, 246f), new Vector2(190f, 52f), 22, Color.white, true);
            expl.tabLastWeekBtn = CreateBtn("TabLastWeek", rbFrame.transform, tabOff, "Tuần trước", new Vector2(-80f, 246f), new Vector2(190f, 52f), 22, Color.white, true);

            Color brownLbl = new Color(0.478f, 0.349f, 0.239f, 1f); // #7A593D
            CreateTxt("BossLbl", rbFrame.transform, "Boss:", new Vector2(105f, 246f), new Vector2(90f, 36f), 24, brownLbl, TextAnchor.MiddleRight, false);
            expl.bossDropdownBtn = CreateBtn("BoxSearch", rbFrame.transform, LoadSprite($"{UiRoot}/equipscene/bgr_label.png"), "Đảo 1: Khu Rừng", new Vector2(288f, 246f), new Vector2(261f, 48f), 19, Color.white, true);
            expl.bossDropdownLabel = expl.bossDropdownBtn.GetComponentInChildren<Text>();

            // Table Header
            CreateTxt("ColLeader", rbInner.transform, "Chủ phòng", new Vector2(-194f, 206f), new Vector2(220f, 36f), 24, brownLbl, TextAnchor.MiddleCenter, false);
            CreateTxt("ColTime", rbInner.transform, "Thời gian", new Vector2(113f, 206f), new Vector2(160f, 36f), 24, brownLbl, TextAnchor.MiddleCenter, false);
            CreateTxt("ColTeam", rbInner.transform, "Đội", new Vector2(313f, 206f), new Vector2(120f, 36f), 24, brownLbl, TextAnchor.MiddleCenter, false);

            var listBox = new GameObject("GridView");
            listBox.transform.SetParent(rbInner.transform, false);
            var lbRt = listBox.AddComponent<RectTransform>();
            lbRt.anchoredPosition = new Vector2(0f, 24f);
            lbRt.sizeDelta = new Vector2(860f, 320f);
            var vlg = listBox.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 6f;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childForceExpandWidth = false;
            vlg.childForceExpandHeight = false;
            expl.rankBossListContent = lbRt;

            expl.bestScoreWeekTxt = CreateTxt("BestScoreWeek", rbInner.transform, "Thành tích tốt nhất tuần này: 00:28", new Vector2(0f, -168f), new Vector2(840f, 32f), 21, brownLbl, TextAnchor.MiddleCenter, false);
            expl.bestScoreAllTxt = CreateTxt("BestScore", rbInner.transform, "Kỷ lục mọi thời đại: 00:22", new Vector2(0f, -206f), new Vector2(840f, 32f), 21, brownLbl, TextAnchor.MiddleCenter, false);

            // Dropdown list (ItemTypeMapRank 251x55)
            var ddList = CreateSliced("BossDropdownList", rbFrame.transform, LoadSprite($"{UiRoot}/common/background/bgr_content_1.png"), new Vector2(288f, 40f), new Vector2(265f, 360f), Color.white);
            var ddVlg = ddList.AddComponent<VerticalLayoutGroup>();
            ddVlg.spacing = 4f; ddVlg.padding = new RectOffset(6, 6, 6, 6);
            string[] islNames = { "Đảo 1: Khu Rừng", "Đảo 2: Băng Tuyết", "Đảo 3: Sa Mạc", "Đảo 4: Bánh Kẹo", "Đảo 5: Nham Thạch", "Đảo 6: Thuyền Chiến", "Đảo 7: Đại Dương" };
            for (int i = 0; i < islNames.Length; i++)
            {
                var opt = CreateBtn($"ItemTypeMapRank_{i}", ddList.transform, LoadSprite($"{UiRoot}/equipscene/bgr_label.png"), islNames[i], Vector2.zero, new Vector2(248f, 44f), 18, Color.white, true);
                int capI = i;
                opt.onClick.AddListener(() => expl.SelectRankBossFilter(capI));
            }
            ddList.SetActive(false);

            expl.rankBossPopup = rankRoot;
            expl.rankBossBackdropBtn = rbBack;
            expl.rankBossCloseBtn = rbClose;
            expl.bossDropdownListRoot = ddList;
            rankRoot.SetActive(false);

            // ToolTopBoss (190x60)
            var ttRoot = CreateBackdropRoot("ToolTopBoss", root.transform, new Color(0f, 0f, 0f, 0.25f), out var ttBack);
            var ttBox = CreateSliced("TipContent", ttRoot.transform, LoadSprite($"{UiRoot}/common/tooltip/tip1_content.png"), new Vector2(0f, 40f), new Vector2(320f, 70f), Color.white);
            CreateImg("Arrow", ttBox.transform, LoadSprite($"{UiRoot}/common/tooltip/tip1_arrow.png"), new Vector2(0f, -40f), new Vector2(20f, 10f), Color.white, true);
            expl.toolTopBossTxt = CreateTxt("TipTxt", ttBox.transform, "Quái vật — Hệ Lửa", Vector2.zero, new Vector2(296f, 52f), 20, Color.white, TextAnchor.MiddleCenter, true);
            expl.toolTopBossRoot = ttRoot;
            expl.toolTopBossBackdropBtn = ttBack;
            ttRoot.SetActive(false);

            EditorUtility.SetDirty(expl);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, LobbyScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log($"[UI_13] Imported {importedMonsters} new monster Spines (16..28), wired 7 Boss Spines, Normal/RISKY modes, 26 ava_monster, RankBoss & ToolTopBoss!");
        }

        private static int ImportMonsters16To28()
        {
            var shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default") ?? Shader.Find("Sprites/Default");
            int count = 0;
            AssetDatabase.StartAssetEditing();
            try
            {
                for (int id = 16; id <= 28; id++)
                {
                    string assetDir = $"{SpineMonsterRoot}/{id}";
                    if (!Directory.Exists(assetDir)) continue;
                    if (Directory.GetFiles(assetDir, "*_SkeletonData.asset").Length > 0) { count++; continue; }

                    var jsons = Directory.GetFiles(assetDir, "*.json");
                    var atlases = Directory.GetFiles(assetDir, "*.atlas.txt");
                    var pngs = Directory.GetFiles(assetDir, "*.png");
                    if (jsons.Length == 0 || atlases.Length == 0 || pngs.Length == 0) continue;

                    string baseName = Path.GetFileNameWithoutExtension(jsons[0]);
                    var jsonTxt = AssetDatabase.LoadAssetAtPath<TextAsset>(jsons[0].Replace("\\", "/"));
                    var atlasTxt = AssetDatabase.LoadAssetAtPath<TextAsset>(atlases[0].Replace("\\", "/"));
                    if (jsonTxt == null || atlasTxt == null) continue;

                    var mats = new List<Material>();
                    foreach (var png in pngs)
                    {
                        string pAsset = png.Replace("\\", "/");
                        var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(pAsset);
                        if (tex == null) continue;
                        string matPath = $"{assetDir}/{Path.GetFileNameWithoutExtension(pAsset)}_Material.mat";
                        var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
                        if (mat == null) { mat = new Material(shader); mat.mainTexture = tex; AssetDatabase.CreateAsset(mat, matPath); }
                        mats.Add(mat);
                    }
                    if (mats.Count == 0) continue;

                    string atlasPath = $"{assetDir}/{baseName}_Atlas.asset";
                    var atlas = AssetDatabase.LoadAssetAtPath<AtlasAsset>(atlasPath);
                    if (atlas == null) { atlas = ScriptableObject.CreateInstance<AtlasAsset>(); atlas.atlasFile = atlasTxt; atlas.materials = mats.ToArray(); AssetDatabase.CreateAsset(atlas, atlasPath); }

                    string skelPath = $"{assetDir}/{baseName}_SkeletonData.asset";
                    var skel = ScriptableObject.CreateInstance<SkeletonDataAsset>();
                    skel.atlasAssets = new[] { atlas };
                    skel.skeletonJSON = jsonTxt;
                    skel.scale = 0.01f;
                    AssetDatabase.CreateAsset(skel, skelPath);
                    count++;
                }
            }
            finally { AssetDatabase.StopAssetEditing(); }
            return count;
        }

        private static SkeletonDataAsset LoadMonsterSkeleton(int monsterId)
        {
            string dir = $"{SpineMonsterRoot}/{monsterId}";
            if (!Directory.Exists(dir)) return null;
            var skels = Directory.GetFiles(dir, "*_SkeletonData.asset");
            if (skels.Length > 0) return AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>(skels[0].Replace("\\", "/"));
            return null;
        }

        private static void SliceSuperIslandsLikeNormal()
        {
            string normalPath = $"{UiRoot}/roomscene/map_boss.png";
            string superPath = $"{UiRoot}/roomscene/map_boss_super.png";
            var normImp = AssetImporter.GetAtPath(normalPath) as TextureImporter;
            var supImp = AssetImporter.GetAtPath(superPath) as TextureImporter;
            if (normImp == null || supImp == null) return;

            var normSprites = LoadMultipleSprites(normalPath);
            if (normSprites == null || normSprites.Length == 0) return;

            if (supImp.spriteImportMode != SpriteImportMode.Multiple || LoadMultipleSprites(superPath).Length < normSprites.Length)
            {
                supImp.textureType = TextureImporterType.Sprite;
                supImp.spriteImportMode = SpriteImportMode.Multiple;
                var metas = new SpriteMetaData[normSprites.Length];
                for (int i = 0; i < normSprites.Length; i++)
                {
                    metas[i] = new SpriteMetaData
                    {
                        name = $"map_boss_super_{i}",
                        rect = normSprites[i].rect,
                        pivot = new Vector2(0.5f, 0.5f),
                        alignment = (int)SpriteAlignment.Center
                    };
                }
#pragma warning disable CS0618
                supImp.spritesheet = metas;
#pragma warning restore CS0618
                supImp.SaveAndReimport();
            }
        }

        private static Sprite[] LoadMultipleSprites(string path)
        {
            var objs = AssetDatabase.LoadAllAssetsAtPath(path);
            var list = new List<Sprite>();
            foreach (var o in objs) if (o is Sprite sp) list.Add(sp);
            list.Sort((a, b) => string.Compare(a.name, b.name, StringComparison.Ordinal));
            return list.ToArray();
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
                if (data.atlasAssets != null && data.atlasAssets.Length > 0 && data.atlasAssets[0] != null && data.atlasAssets[0].materials.Length > 0)
                    sg.material = data.atlasAssets[0].materials[0];
                sg.startingAnimation = anim;
                sg.startingLoop = true;
            }
            return sg;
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
