#if UNITY_EDITOR
using System.Collections.Generic;
using BoomBa.Bomb;
using BoomBa.Core;
using BoomBa.Data;
using BoomBa.Grid;
using BoomBa.Player;
using Spine.Unity;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.U2D.Sprites;
using UnityEngine;

namespace BoomBa.Editor
{
    public static class ItemAndVfxSetupTool
    {
        private const string ItemAtlasPath = "Assets/BoomBaAssets/Items/img01.png";
        private const string BattleScenePath = "Assets/_Project/Scenes/BattleScene.unity";
        private const float ItemPPU = 55f;

        private static readonly (string name, Rect rect)[] VerifiedItemRects =
        {
            ("Item_1_Bomb",      new Rect(7, 815, 52, 50)),
            ("Item_2_Fire",      new Rect(70, 816, 43, 65)),
            ("Item_3_Shoes",     new Rect(7, 748, 52, 58)),
            ("Item_5_Gloves",    new Rect(233, 814, 55, 46)),
            ("Item_7_MaxPower",  new Rect(121, 813, 46, 67)),
            ("Item_8_MaxShoes",  new Rect(64, 748, 52, 56)),
            ("Item_9_PushBomb",  new Rect(121, 748, 62, 51)),
            ("Item_13_Superman", new Rect(199, 748, 51, 51)),
            ("Item_41_Reset",    new Rect(244, 679, 54, 53)),
            ("Item_42_MaxBomb",  new Rect(314, 674, 52, 55)),
        };

        [MenuItem("BoomBa/P03/Slice Items & Wire Explosion VFX")]
        public static void RunSetup()
        {
            // 1. Slice img01.png using verified m_Rects
            SliceItemAtlas();

            var sprites = new Dictionary<string, Sprite>();
            foreach (var obj in AssetDatabase.LoadAllAssetsAtPath(ItemAtlasPath))
            {
                if (obj is Sprite sp) sprites[sp.name] = sp;
            }

            // 2. Create / update PowerUpData assets
            var puBomb = UpsertPowerUp("Assets/_Project/Data/PowerUp_Bomb.asset", PowerUpType.ExtraBomb, "+1 Bom", 1f, GetSp(sprites, "Item_1_Bomb"));
            var puFire = UpsertPowerUp("Assets/_Project/Data/PowerUp_Fire.asset", PowerUpType.ExtraFire, "+1 Lửa", 1f, GetSp(sprites, "Item_2_Fire"));
            var puSpeed = UpsertPowerUp("Assets/_Project/Data/PowerUp_Speed.asset", PowerUpType.ExtraSpeed, "+1 Tốc độ", 1f, GetSp(sprites, "Item_3_Shoes"));
            var puMaxPower = UpsertPowerUp("Assets/_Project/Data/PowerUp_MaxPower.asset", PowerUpType.MaxPower, "Power Max", 1f, GetSp(sprites, "Item_7_MaxPower"));
            var puMaxSpeed = UpsertPowerUp("Assets/_Project/Data/PowerUp_MaxSpeed.asset", PowerUpType.MaxSpeed, "Speed Max", 1f, GetSp(sprites, "Item_8_MaxShoes"));
            var puMaxBomb = UpsertPowerUp("Assets/_Project/Data/PowerUp_MaxBomb.asset", PowerUpType.MaxBomb, "Bomb Max", 1f, GetSp(sprites, "Item_42_MaxBomb"));
            var puShield = UpsertPowerUp("Assets/_Project/Data/PowerUp_Shield.asset", PowerUpType.Shield, "Khiên", 1f, GetSp(sprites, "Item_13_Superman"));
            var puHeal = AssetDatabase.LoadAssetAtPath<PowerUpData>("Assets/_Project/Data/PowerUp_Heal.asset");

            // 3. Load Spine explosion VFX (all 4 elements)
            var vfxThuy = AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>("Assets/BoomBaAssets/Spine/effect/explosive/thuy/skeleton_SkeletonData.asset");
            var vfxKim  = AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>("Assets/BoomBaAssets/Spine/effect/explosive/kim/skeleton_SkeletonData.asset");
            var vfxMoc  = AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>("Assets/BoomBaAssets/Spine/effect/explosive/moc/skeleton_SkeletonData.asset");
            var vfxTho  = AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>("Assets/BoomBaAssets/Spine/effect/explosive/tho/skeleton_SkeletonData.asset");

            // 4. Wire BattleScene.unity
            var scene = EditorSceneManager.OpenScene(BattleScenePath, OpenSceneMode.Single);

            var grid = Object.FindFirstObjectByType<GridManager>();
            if (grid != null)
            {
                grid.powerUpTable = new[] { puBomb, puFire, puSpeed, puMaxPower, puMaxSpeed, puMaxBomb, puShield, puHeal };
                EditorUtility.SetDirty(grid);
            }

            var bombMgr = Object.FindFirstObjectByType<BombManager>();
            if (bombMgr != null)
            {
                bombMgr.defaultExplosionVfx = vfxThuy;
                bombMgr.elementExplosionVfx = new[] { vfxThuy, vfxKim, vfxMoc, vfxTho };
                bombMgr.chainDetonateDelay = 0.06f;
                EditorUtility.SetDirty(bombMgr);
            }

            var audioMgr = Object.FindFirstObjectByType<AudioManager>();
            if (audioMgr != null)
            {
                audioMgr.shieldClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/shield.ogg");
                EditorUtility.SetDirty(audioMgr);
            }

            var player = Object.FindFirstObjectByType<PlayerController>();
            if (player != null)
            {
                var pStats = player.GetComponent<UnitStats>();
                if (pStats != null) { pStats.heroDbId = 1; EditorUtility.SetDirty(pStats); }
            }

            var bot = Object.FindFirstObjectByType<BoomBa.AI.BotController>();
            if (bot != null)
            {
                var bStats = bot.GetComponent<UnitStats>();
                if (bStats != null) { bStats.heroDbId = 2; EditorUtility.SetDirty(bStats); }
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, BattleScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"[P03Setup] Sliced {sprites.Count} items from img01.png, wired 8 PowerUpData assets, 4 Spine explosion VFX (default=thuy), and shield.ogg!");
        }

        private static Sprite GetSp(Dictionary<string, Sprite> map, string key)
        {
            return map.TryGetValue(key, out Sprite sp) ? sp : null;
        }

        private static PowerUpData UpsertPowerUp(string path, PowerUpType type, string displayName, float amount, Sprite icon)
        {
            var asset = AssetDatabase.LoadAssetAtPath<PowerUpData>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<PowerUpData>();
                AssetDatabase.CreateAsset(asset, path);
            }
            asset.type = type;
            asset.displayName = displayName;
            asset.amount = amount;
            if (icon != null) asset.iconSprite = icon;
            EditorUtility.SetDirty(asset);
            return asset;
        }

        private static void SliceItemAtlas()
        {
            var importer = AssetImporter.GetAtPath(ItemAtlasPath) as TextureImporter;
            if (importer == null)
            {
                Debug.LogError($"[P03Setup] Missing {ItemAtlasPath}");
                return;
            }

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Multiple;
            importer.spritePixelsPerUnit = ItemPPU;
            importer.filterMode = FilterMode.Bilinear;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.npotScale = TextureImporterNPOTScale.None;

            var factory = new SpriteDataProviderFactories();
            factory.Init();
            var dataProvider = factory.GetSpriteEditorDataProviderFromObject(importer);
            dataProvider.InitSpriteEditorDataProvider();

            var rects = new List<SpriteRect>();
            foreach (var (name, rect) in VerifiedItemRects)
            {
                rects.Add(new SpriteRect
                {
                    name = name,
                    rect = rect,
                    alignment = SpriteAlignment.Center,
                    pivot = new Vector2(0.5f, 0.5f),
                    spriteID = GUID.Generate()
                });
            }

            dataProvider.SetSpriteRects(rects.ToArray());
            dataProvider.Apply();
            importer.SaveAndReimport();
        }
    }
}
#endif
