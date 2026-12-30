#if UNITY_EDITOR
using System.IO;
using BoomBa.Bomb;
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
    public static class P07RosterUpgradeBuilder
    {
        private const string IconsDir = "Assets/BoomBaAssets/P04_Icons";
        private const string BombIconsDir = "Assets/BoomBaAssets/UI_Original/bomb_icons";
        private const string UiRoot = "Assets/BoomBaAssets/UI_Original";
        private const string LobbyScenePath = "Assets/_Project/Scenes/LobbyScene.unity";
        private const string BattleScenePath = "Assets/_Project/Scenes/BattleScene.unity";

        [MenuItem("BoomBa/P07/Build Expanded Roster & Upgrade UI")]
        public static void BuildAll()
        {
            // 1. Generate URP 2D Materials + Atlas + SkeletonData for Player7, Pet7..11, Boom9..15, levelup, bomb_upgrade, open_card
            SpineAssetImporterTool.GenerateAllSpineAssets();
            ConfigureFolderSprites(IconsDir);
            ConfigureFolderSprites(BombIconsDir);

            GameDatabaseLoader.EnsureLoaded(true);
            HeroDatabaseLoader.EnsurePetsLoaded(true);

            // 2. Create Hero_7.asset (Sóc — Tốc hành)
            var hero7 = UpsertHero7();

            // 3. Create Pet_7..11.asset
            var petsAll = new PetData[11];
            for (int i = 0; i < 6; i++)
                petsAll[i] = AssetDatabase.LoadAssetAtPath<PetData>($"Assets/_Project/Data/Pets/Pet_{i + 1}.asset");
            for (int id = 7; id <= 11; id++)
                petsAll[id - 1] = UpsertPet(id);

            var heroesAll = new CharacterData[7];
            for (int i = 0; i < 6; i++)
                heroesAll[i] = AssetDatabase.LoadAssetAtPath<CharacterData>($"Assets/_Project/Data/Heroes/Hero_{i + 1}.asset");
            heroesAll[6] = hero7;

            var bombSkelsAll = new SkeletonDataAsset[15];
            var bombIconsAll = new Sprite[15];
            for (int id = 1; id <= 15; id++)
            {
                bombSkelsAll[id - 1] = AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>($"Assets/BoomBaAssets/Spine/bomb/{id}/Boom{id}_SkeletonData.asset");
                bombIconsAll[id - 1] = AssetDatabase.LoadAssetAtPath<Sprite>($"{BombIconsDir}/ico_bomb_{id}.png");
            }

            AssetDatabase.SaveAssets();

            // 4. Wire LobbyScene (expanded 7 Hero / 15 Bomb / 11 Pet + UpgradePanel + DailyRewardPanel + paging)
            WireLobbyScene(heroesAll, petsAll, bombSkelsAll, bombIconsAll);

            // 5. Wire BattleScene (expanded Hero 1..7, Pet 1..11, Bomb 1..15)
            WireBattleScene(heroesAll, petsAll, bombSkelsAll);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[P07Builder] Built Hero_7, Pet_7..11, Boom_9..15, UpgradePanel & DailyRewardPanel in LobbyScene and updated BattleScene!");
        }

        private static CharacterData UpsertHero7()
        {
            string path = "Assets/_Project/Data/Heroes/Hero_7.asset";
            var asset = AssetDatabase.LoadAssetAtPath<CharacterData>(path);
            if (asset == null) { asset = ScriptableObject.CreateInstance<CharacterData>(); AssetDatabase.CreateAsset(asset, path); }

            var db = HeroDatabaseLoader.GetHeroById(7);
            asset.id = "hero_7";
            asset.heroId = 7;
            asset.characterName = db != null ? db.name : "Sóc";
            asset.baseHp = db != null ? db.hp : 60;
            asset.hpPerLv = db != null ? db.shp : 50;
            asset.baseAtk = db != null ? db.atk : 60;
            asset.atkPerLv = db != null ? db.satk : 50;
            asset.boomMin = db != null ? db.boom_min : 1;
            asset.boomMax = db != null ? db.boom_max : 7;
            asset.lengthMin = db != null ? db.length_min : 1;
            asset.lengthMax = db != null ? db.length_max : 7;
            asset.speedMin = db != null ? db.speed_min : 5;
            asset.speedMax = db != null ? db.speed_max : 10;
            asset.startBombCount = asset.boomMin;
            asset.startBombRange = asset.lengthMin;
            asset.moveSpeed = GameDatabaseLoader.ConvertSpeedLevelToUnits(asset.speedMin);
            asset.skillId = 7;
            asset.skillName = db != null ? db.skill_name : "Tốc hành";
            asset.cooldownSec = 15f;
            asset.portraitSprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{IconsDir}/ico_chac_84.png");
            asset.skillIcon = AssetDatabase.LoadAssetAtPath<Sprite>($"{IconsDir}/skill_hero7_1.png");
            asset.skeletonDataAsset = AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>("Assets/BoomBaAssets/Spine/hero/7/Player7_SkeletonData.asset");
            EditorUtility.SetDirty(asset);
            return asset;
        }

        private static PetData UpsertPet(int id)
        {
            string path = $"Assets/_Project/Data/Pets/Pet_{id}.asset";
            var asset = AssetDatabase.LoadAssetAtPath<PetData>(path);
            if (asset == null) { asset = ScriptableObject.CreateInstance<PetData>(); AssetDatabase.CreateAsset(asset, path); }

            var db = HeroDatabaseLoader.GetPetById(id);
            asset.id = id;
            asset.petName = db != null ? db.name : $"Pet {id}";
            asset.hp = db != null ? db.hp : 55;
            asset.sHp = db != null ? db.sHp : 16;
            asset.atk = db != null ? db.atk : 65;
            asset.sAtk = db != null ? db.sAtk : 18;
            asset.skillName1 = db != null ? db.skill_name_1 : $"Skill Pet {id}";
            asset.skillDesc1 = db != null ? db.skill_1 : "";
            asset.skillCooldown = 35f;
            asset.skillDuration = 8f;
            asset.lv15Bonuses = db != null ? db.skill_15 : "";
            asset.lv30Bonuses = db != null ? db.skill_30 : "";
            asset.icon = AssetDatabase.LoadAssetAtPath<Sprite>($"{IconsDir}/ico_pet_{id}.png");
            asset.skillIcon = AssetDatabase.LoadAssetAtPath<Sprite>($"{IconsDir}/skill_pet{id}_1.png");
            asset.skeletonDataAsset = AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>($"Assets/BoomBaAssets/Spine/pet/{id}/Pet{id}_SkeletonData.asset");
            EditorUtility.SetDirty(asset);
            return asset;
        }

        private static void WireLobbyScene(CharacterData[] heroes, PetData[] pets, SkeletonDataAsset[] bombSkels, Sprite[] bombIcons)
        {
            var scene = EditorSceneManager.OpenScene(LobbyScenePath, OpenSceneMode.Single);
            var lobby = Object.FindFirstObjectByType<LobbySceneController>();
            var canvas = Object.FindFirstObjectByType<Canvas>();
            if (lobby == null || canvas == null) return;

            lobby.heroCatalog = heroes;
            lobby.petCatalog = pets;
            lobby.bombSkeletons = bombSkels;
            lobby.bombIcons = bombIcons;

            // Update EquipPanel labels & add Prev/Next page buttons
            if (lobby.equipPanel != null)
            {
                SetBtnLabel(lobby.equipPanel.tabHeroButton, "NHÂN VẬT (7)");
                SetBtnLabel(lobby.equipPanel.tabBombButton, "BOM (15)");
                SetBtnLabel(lobby.equipPanel.tabPetButton, "THÚ CƯNG (11)");

                if (lobby.equipPanel.prevPageButton == null)
                    lobby.equipPanel.prevPageButton = CreateBtn("PrevPage", lobby.equipPanel.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_2.png"), "< TRƯỚC", new Vector2(-280, -108), new Vector2(120, 38), 16);
                if (lobby.equipPanel.nextPageButton == null)
                    lobby.equipPanel.nextPageButton = CreateBtn("NextPage", lobby.equipPanel.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_1.png"), "SAU >", new Vector2(280, -108), new Vector2(120, 38), 16);
                EditorUtility.SetDirty(lobby.equipPanel);
            }

            // Add Upgrade & Daily buttons on Lobby right column
            if (lobby.upgradeButton == null)
                lobby.upgradeButton = CreateBtn("UpgradeButton", canvas.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_1.png"), "NÂNG CẤP\n(Hero / Bom / Pet)", new Vector2(380, 195), new Vector2(310, 74), 20);
            if (lobby.dailyRewardButton == null)
                lobby.dailyRewardButton = CreateBtn("DailyRewardButton", canvas.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_2.png"), "QUÀ 7 NGÀY", new Vector2(-430, 215), new Vector2(200, 56), 20);

            // Build UpgradePanel
            if (lobby.upgradePanel == null)
            {
                var panel = CreatePanel("UpgradePanel", canvas.transform, LoadSprite($"{UiRoot}/equipscene/bgr_char.png"), new Vector2(150, -25), new Vector2(760, 480));
                var up = panel.AddComponent<UpgradePanelController>();
                up.selectHeroTab = CreateBtn("UpHeroTab", panel.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_1.png"), "HERO", new Vector2(-200, 195), new Vector2(165, 48), 18);
                up.selectBombTab = CreateBtn("UpBombTab", panel.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_2.png"), "BOM", new Vector2(0, 195), new Vector2(165, 48), 18);
                up.selectPetTab = CreateBtn("UpPetTab", panel.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_1.png"), "PET", new Vector2(200, 195), new Vector2(165, 48), 18);
                up.closeButton = CreateBtn("CloseUpgrade", panel.transform, LoadSprite($"{UiRoot}/common/button/btn_close_1.png"), "", new Vector2(345, 205), new Vector2(52, 52), 18);
                up.titleText = CreateTxt("Title", panel.transform, "NÂNG CẤP", new Vector2(0, 105), new Vector2(700, 44), 24, Color.yellow);
                up.statsCompareText = CreateTxt("StatsCompare", panel.transform, "ATK: 100 -> 125", new Vector2(0, 20), new Vector2(680, 90), 22, Color.white);
                up.costText = CreateTxt("CostText", panel.transform, "Chi phí: 25,000 Gold", new Vector2(0, -60), new Vector2(680, 40), 21, Color.yellow);
                up.feedbackText = CreateTxt("FeedbackText", panel.transform, "", new Vector2(0, -105), new Vector2(680, 36), 19, Color.green);
                up.upgradeButton = CreateBtn("DoUpgradeBtn", panel.transform, LoadSprite($"{UiRoot}/loginscene/btn_1.png"), "NÂNG CẤP NGAY!", new Vector2(0, -170), new Vector2(280, 68), 24);
                up.levelUpVfx = AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>("Assets/BoomBaAssets/Spine/effect/levelup/skeleton_SkeletonData.asset");
                up.bombUpgradeVfx = AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>("Assets/BoomBaAssets/Spine/effect/bomb_upgrade/bomb_upgrade_SkeletonData.asset");
                up.levelUpClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/levelUp.ogg");
                lobby.upgradePanel = up;
            }

            // Build DailyRewardPanel
            if (lobby.dailyRewardPanel == null)
            {
                var panel = CreatePanel("DailyRewardPanel", canvas.transform, LoadSprite($"{UiRoot}/equipscene/bgr_char.png"), new Vector2(150, -25), new Vector2(780, 480));
                var dp = panel.AddComponent<DailyRewardPanelController>();
                CreateTxt("DailyTitle", panel.transform, "QUÀ ĐĂNG NHẬP 7 NGÀY", new Vector2(0, 195), new Vector2(520, 44), 26, Color.yellow);
                dp.closeButton = CreateBtn("CloseDaily", panel.transform, LoadSprite($"{UiRoot}/common/button/btn_close_1.png"), "", new Vector2(355, 205), new Vector2(52, 52), 18);
                dp.dayButtons = new Button[7];
                dp.dayLabels = new Text[7];
                for (int d = 0; d < 7; d++)
                {
                    int col = d % 4;
                    int row = d / 4;
                    Vector2 pos = new Vector2(-240 + col * 160, 75 - row * 145);
                    var b = CreateBtn($"Day_{d + 1}", panel.transform, LoadSprite($"{UiRoot}/equipscene/Rounded.png"), $"Ngày {d + 1}", pos, new Vector2(145, 125), 17);
                    dp.dayButtons[d] = b;
                    dp.dayLabels[d] = b.GetComponentInChildren<Text>();
                    if (dp.dayLabels[d] != null) dp.dayLabels[d].color = Color.black;
                }
                dp.statusText = CreateTxt("StatusText", panel.transform, "", new Vector2(0, -185), new Vector2(720, 44), 20, Color.yellow);
                dp.openCardVfx = AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>("Assets/BoomBaAssets/Spine/effect/open_card/cardopen_SkeletonData.asset");
                dp.getGoldClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/GetGold.ogg");
                dp.openChestClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/open_chest.ogg");
                lobby.dailyRewardPanel = dp;
            }

            EditorUtility.SetDirty(lobby);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, LobbyScenePath);
        }

        private static void WireBattleScene(CharacterData[] heroes, PetData[] pets, SkeletonDataAsset[] bombSkels)
        {
            var scene = EditorSceneManager.OpenScene(BattleScenePath, OpenSceneMode.Single);
            var heroSkill = Object.FindFirstObjectByType<HeroSkillController>();
            if (heroSkill != null) { heroSkill.heroCatalog = heroes; EditorUtility.SetDirty(heroSkill); }
            var petSkill = Object.FindFirstObjectByType<PetSkillController>();
            if (petSkill != null) { petSkill.petCatalog = pets; EditorUtility.SetDirty(petSkill); }
            var bombMgr = Object.FindFirstObjectByType<BombManager>();
            if (bombMgr != null) { bombMgr.bombCatalog = bombSkels; EditorUtility.SetDirty(bombMgr); }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, BattleScenePath);
        }

        private static void ConfigureFolderSprites(string dir)
        {
            if (!Directory.Exists(dir)) return;
            foreach (string f in Directory.GetFiles(dir, "*.png"))
            {
                string p = f.Replace("\\", "/");
                var imp = AssetImporter.GetAtPath(p) as TextureImporter;
                if (imp == null) continue;
                if (imp.textureType == TextureImporterType.Sprite && imp.textureCompression == TextureImporterCompression.Uncompressed) continue;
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

        private static void SetBtnLabel(Button btn, string text)
        {
            if (btn == null) return;
            var t = btn.GetComponentInChildren<Text>();
            if (t != null) t.text = text;
        }

        private static GameObject CreatePanel(string name, Transform parent, Sprite sp, Vector2 pos, Vector2 size)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var img = go.AddComponent<Image>();
            img.sprite = sp;
            if (sp == null) img.color = new Color(0.1f, 0.14f, 0.22f, 0.94f);
            return go;
        }

        private static Text CreateTxt(string name, Transform parent, string text, Vector2 pos, Vector2 size, int fontSize, Color color)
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
            var o = go.AddComponent<Outline>();
            o.effectColor = new Color(0f, 0f, 0f, 0.7f);
            return t;
        }

        private static Button CreateBtn(string name, Transform parent, Sprite sp, string label, Vector2 pos, Vector2 size, int fontSize)
        {
            var go = CreatePanel(name, parent, sp, pos, size);
            var btn = go.AddComponent<Button>();
            btn.targetGraphic = go.GetComponent<Image>();
            if (!string.IsNullOrEmpty(label))
                CreateTxt("Label", go.transform, label, Vector2.zero, size - new Vector2(10, 6), fontSize, Color.white);
            return btn;
        }

        private static Sprite LoadSprite(string path) => AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
}
#endif
