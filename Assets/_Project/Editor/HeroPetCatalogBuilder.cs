#if UNITY_EDITOR
using System.IO;
using BoomBa.Core;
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
    public static class HeroPetCatalogBuilder
    {
        private const string IconsDir = "Assets/BoomBaAssets/P04_Icons";
        private const string HeroesDir = "Assets/_Project/Data/Heroes";
        private const string PetsDir = "Assets/_Project/Data/Pets";
        private const string BattleScenePath = "Assets/_Project/Scenes/BattleScene.unity";

        private static readonly int[] PortraitIds = { 1, 11, 21, 31, 41, 51 };
        private static readonly float[] HeroCooldowns = { 60f, 60f, 30f, 10f, 15f, 60f };
        private static readonly float[] PetCooldowns = { 30f, 30f, 40f, 30f, 40f, 40f };
        private static readonly float[] PetDurations = { 30f, 10f, 0f, 0f, 0f, 2f };

        [MenuItem("BoomBa/P04/Build Hero & Pet Assets")]
        public static void BuildAll()
        {
            // 1. Ensure all Spine assets (Hero 1..6, Pet 1..6, 11 Skill VFX) have URP 2D Materials, Atlas & SkeletonData
            SpineAssetImporterTool.GenerateAllSpineAssets();

            // 2. Configure P04 icons & trap sprite
            ConfigureIcons();

            Directory.CreateDirectory(HeroesDir);
            Directory.CreateDirectory(PetsDir);

            GameDatabaseLoader.EnsureLoaded(true);
            HeroDatabaseLoader.EnsurePetsLoaded(true);

            // 3. Build Hero_1..6.asset
            var heroAssets = new CharacterData[6];
            for (int i = 0; i < 6; i++)
            {
                int id = i + 1;
                var db = HeroDatabaseLoader.GetHeroById(id);
                string path = $"{HeroesDir}/Hero_{id}.asset";
                var asset = AssetDatabase.LoadAssetAtPath<CharacterData>(path);
                if (asset == null)
                {
                    asset = ScriptableObject.CreateInstance<CharacterData>();
                    AssetDatabase.CreateAsset(asset, path);
                }

                asset.id = $"hero_{id}";
                asset.heroId = id;
                asset.characterName = db != null ? db.name : $"Hero {id}";
                asset.baseHp = db != null ? db.hp : 65;
                asset.hpPerLv = db != null ? db.shp : 50;
                asset.baseAtk = db != null ? db.atk : 55;
                asset.atkPerLv = db != null ? db.satk : 45;
                asset.boomMin = db != null ? db.boom_min : 1;
                asset.boomMax = db != null ? db.boom_max : 8;
                asset.lengthMin = db != null ? db.length_min : 1;
                asset.lengthMax = db != null ? db.length_max : 7;
                asset.speedMin = db != null ? db.speed_min : 4;
                asset.speedMax = db != null ? db.speed_max : 9;
                asset.startBombCount = asset.boomMin;
                asset.startBombRange = asset.lengthMin;
                asset.moveSpeed = GameDatabaseLoader.ConvertSpeedLevelToUnits(asset.speedMin);
                asset.skillId = id;
                asset.skillName = db != null ? db.skill_name : $"Skill {id}";
                asset.cooldownSec = HeroCooldowns[i];
                asset.portraitSprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{IconsDir}/ico_chac_{PortraitIds[i]}.png");
                asset.skillIcon = AssetDatabase.LoadAssetAtPath<Sprite>($"{IconsDir}/skill_hero{id}_1.png");
                asset.skeletonDataAsset = AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>($"Assets/BoomBaAssets/Spine/hero/{id}/Player{id}_SkeletonData.asset");

                EditorUtility.SetDirty(asset);
                heroAssets[i] = asset;
            }

            // 4. Build Pet_1..6.asset
            var petAssets = new PetData[6];
            for (int i = 0; i < 6; i++)
            {
                int id = i + 1;
                var db = HeroDatabaseLoader.GetPetById(id);
                string path = $"{PetsDir}/Pet_{id}.asset";
                var asset = AssetDatabase.LoadAssetAtPath<PetData>(path);
                if (asset == null)
                {
                    asset = ScriptableObject.CreateInstance<PetData>();
                    AssetDatabase.CreateAsset(asset, path);
                }

                asset.id = id;
                asset.petName = db != null ? db.name : $"Pet {id}";
                asset.hp = db != null ? db.hp : 45;
                asset.sHp = db != null ? db.sHp : 14;
                asset.atk = db != null ? db.atk : 55;
                asset.sAtk = db != null ? db.sAtk : 16;
                asset.isBike = (id == 6) || (db != null && db.lstBike != null && db.lstBike.Length > 0);
                asset.isFly = db != null && db.lstFly != null && db.lstFly.Length > 0;
                asset.skillName1 = db != null ? db.skill_name_1 : $"PetSkill {id}";
                asset.skillDesc1 = db != null ? db.skill_1 : "";
                asset.skillCooldown = PetCooldowns[i];
                asset.skillDuration = PetDurations[i];
                asset.lv15Bonuses = db != null ? db.skill_15 : "";
                asset.lv30Bonuses = db != null ? db.skill_30 : "";
                asset.icon = AssetDatabase.LoadAssetAtPath<Sprite>($"{IconsDir}/ico_pet_{id}.png");
                asset.skillIcon = AssetDatabase.LoadAssetAtPath<Sprite>($"{IconsDir}/skill_pet{id}_1.png");
                asset.skeletonDataAsset = AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>($"Assets/BoomBaAssets/Spine/pet/{id}/Pet{id}_SkeletonData.asset");

                EditorUtility.SetDirty(asset);
                petAssets[i] = asset;
            }

            AssetDatabase.SaveAssets();

            // 5. Wire BattleScene.unity
            WireBattleScene(heroAssets, petAssets);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[P04Builder] Built Hero_1..6.asset, Pet_1..6.asset, and wired BattleScene.unity!");
        }

        private static void ConfigureIcons()
        {
            if (!Directory.Exists(IconsDir)) return;
            foreach (string file in Directory.GetFiles(IconsDir, "*.png"))
            {
                string path = file.Replace("\\", "/");
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer == null) continue;
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = path.EndsWith("trap.png") ? 55f : 100f;
                importer.filterMode = FilterMode.Bilinear;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.mipmapEnabled = false;
                importer.alphaIsTransparency = true;
                importer.SaveAndReimport();
            }
        }

        private static void WireBattleScene(CharacterData[] heroes, PetData[] pets)
        {
            var scene = EditorSceneManager.OpenScene(BattleScenePath, OpenSceneMode.Single);

            var player = Object.FindFirstObjectByType<PlayerController>();
            var petFollower = Object.FindFirstObjectByType<PetFollower>();
            if (player != null)
            {
                var pStats = player.GetComponent<UnitStats>();
                if (pStats != null)
                {
                    pStats.characterData = heroes[0];
                    pStats.heroDbId = 1;
                    EditorUtility.SetDirty(pStats);
                }

                var heroSkill = player.GetComponent<HeroSkillController>();
                if (heroSkill == null) heroSkill = player.gameObject.AddComponent<HeroSkillController>();
                heroSkill.heroCatalog = heroes;
                heroSkill.healVfx = LoadSkel("Assets/BoomBaAssets/Spine/effect/buff_heal/skeleton_SkeletonData.asset");
                heroSkill.shieldVfx = LoadSkel("Assets/BoomBaAssets/Spine/game/shield/Shield_SkeletonData.asset");
                heroSkill.berserkVfx = LoadSkel("Assets/BoomBaAssets/Spine/effect/buff_atk/skeleton_SkeletonData.asset");
                heroSkill.bearTrapSprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{IconsDir}/trap.png");
                EditorUtility.SetDirty(heroSkill);

                var petSkill = player.GetComponent<PetSkillController>();
                if (petSkill == null) petSkill = player.gameObject.AddComponent<PetSkillController>();
                petSkill.petCatalog = pets;
                petSkill.petFollower = petFollower;
                petSkill.activePetId = 1;
                petSkill.penguinVfx = LoadSkel("Assets/BoomBaAssets/Spine/effect/pet_penguin/SkillPet_SkeletonData.asset");
                petSkill.turtleVfx = LoadSkel("Assets/BoomBaAssets/Spine/effect/turtle/skeleton_SkeletonData.asset");
                petSkill.chickenVfx = LoadSkel("Assets/BoomBaAssets/Spine/effect/pet_chicken/skeleton_SkeletonData.asset");
                petSkill.eggVfx = LoadSkel("Assets/BoomBaAssets/Spine/effect/pet_chicken/egg/skeleton_SkeletonData.asset");
                petSkill.pandaVfx = LoadSkel("Assets/BoomBaAssets/Spine/effect/pet_panda/skeleton_SkeletonData.asset");
                petSkill.pandaPopVfx = LoadSkel("Assets/BoomBaAssets/Spine/effect/pet_panda/no/skeleton_SkeletonData.asset");
                petSkill.bananaVfx = LoadSkel("Assets/BoomBaAssets/Spine/effect/banana/Pet_SkeletonData.asset");
                petSkill.freezeVfx = LoadSkel("Assets/BoomBaAssets/Spine/effect/pet_ngua/freeze2s/skeleton_SkeletonData.asset");
                EditorUtility.SetDirty(petSkill);

                player.heroSkill = heroSkill;
                player.petSkill = petSkill;
                EditorUtility.SetDirty(player);
            }

            if (petFollower != null)
            {
                petFollower.currentPetData = pets[0];
                EditorUtility.SetDirty(petFollower);
            }

            var audioMgr = Object.FindFirstObjectByType<AudioManager>();
            if (audioMgr != null)
            {
                audioMgr.bearTrapClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/bear_trap.ogg");
                audioMgr.amuletClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/amulet.ogg");
                audioMgr.radarClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/rada.ogg");
                audioMgr.rescueClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/cuuthuong.ogg");
                audioMgr.clearStageClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/clearStage.ogg");
                EditorUtility.SetDirty(audioMgr);
            }

            // Wire Pet Skill button on HUD (clone Hero skillButton if petSkillButton not yet created)
            var hud = Object.FindFirstObjectByType<BattleHUD>();
            if (hud != null && hud.skillButton != null)
            {
                if (hud.skillIconImage == null)
                    hud.skillIconImage = hud.skillButton.GetComponent<Image>();
                if (hud.skillIconImage != null && heroes[0].skillIcon != null)
                    hud.skillIconImage.sprite = heroes[0].skillIcon;

                if (hud.petSkillButton == null)
                {
                    var clone = Object.Instantiate(hud.skillButton.gameObject, hud.skillButton.transform.parent);
                    clone.name = "PetSkillButton";
                    var rt = clone.GetComponent<RectTransform>();
                    var srcRt = hud.skillButton.GetComponent<RectTransform>();
                    if (rt != null && srcRt != null)
                    {
                        rt.anchoredPosition = srcRt.anchoredPosition + new Vector2(-115f, 0f);
                    }
                    hud.petSkillButton = clone.GetComponent<Button>();
                    hud.petSkillIconImage = clone.GetComponent<Image>();
                    if (hud.petSkillIconImage != null && pets[0].skillIcon != null)
                        hud.petSkillIconImage.sprite = pets[0].skillIcon;

                    var imgs = clone.GetComponentsInChildren<Image>(true);
                    if (imgs.Length > 1) hud.petSkillCooldownOverlay = imgs[1];
                    var texts = clone.GetComponentsInChildren<Text>(true);
                    if (texts.Length > 0) hud.petSkillCooldownText = texts[0];
                    if (texts.Length > 1) texts[1].text = "X - Pet";
                }
                EditorUtility.SetDirty(hud);
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, BattleScenePath);
        }

        private static SkeletonDataAsset LoadSkel(string path) => AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>(path);
    }
}
#endif
