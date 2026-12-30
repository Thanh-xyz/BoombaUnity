#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace BoomBa.Editor
{
    public static class BoomBaSpriteAndLayerSetup
    {
        private static readonly string[] RequiredSortingLayers =
        {
            "Ground",
            "Items",
            "Obstacles",
            "Bombs",
            "Characters",
            "VFX",
            "UI"
        };

        [MenuItem("BoomBa/1. Configure Sorting Layers & Sprites")]
        public static void ConfigureAll()
        {
            ConfigureSortingLayers();
            ConfigureSprites();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[BoomBa] Configured Sorting Layers and Sprite Import Settings (Compression=None, Bilinear, MipMaps=false, synced PPU).");
        }

        public static void ConfigureSortingLayers()
        {
            var tagManagerAsset = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset");
            if (tagManagerAsset == null || tagManagerAsset.Length == 0)
            {
                Debug.LogError("[BoomBa] Failed to load TagManager.asset");
                return;
            }

            var serializedObject = new SerializedObject(tagManagerAsset[0]);
            var sortingLayersProp = serializedObject.FindProperty("m_SortingLayers");

            var existingIds = new Dictionary<string, int>();
            for (int i = 0; i < sortingLayersProp.arraySize; i++)
            {
                var elem = sortingLayersProp.GetArrayElementAtIndex(i);
                string name = elem.FindPropertyRelative("name").stringValue;
                int uid = elem.FindPropertyRelative("uniqueID").intValue;
                existingIds[name] = uid;
            }

            sortingLayersProp.ClearArray();
            AddLayerEntry(sortingLayersProp, "Default", 0);
            int nextUid = 1001;
            foreach (string layerName in RequiredSortingLayers)
            {
                int uid = existingIds.TryGetValue(layerName, out int oldUid) && oldUid != 0 ? oldUid : nextUid++;
                AddLayerEntry(sortingLayersProp, layerName, uid);
            }

            serializedObject.ApplyModifiedProperties();
            Debug.Log("[BoomBa] Sorting Layers configured: Default -> Ground -> Items -> Obstacles -> Bombs -> Characters -> VFX -> UI");
        }

        private static void AddLayerEntry(SerializedProperty prop, string name, int uniqueId)
        {
            int idx = prop.arraySize;
            prop.InsertArrayElementAtIndex(idx);
            var elem = prop.GetArrayElementAtIndex(idx);
            elem.FindPropertyRelative("name").stringValue = name;
            elem.FindPropertyRelative("uniqueID").intValue = uniqueId;
        }

        public static void ConfigureSprites()
        {
            // 1. Tiles & APK Blast Sprites (1x1 Unity Unit -> PPU = texture width)
            string[] tilePaths =
            {
                "Assets/_Project/Data/Tiles/tile_grass_light.png",
                "Assets/_Project/Data/Tiles/tile_grass_dark.png",
                "Assets/_Project/Data/Tiles/tile_wall_hard.png",
                "Assets/_Project/Data/Tiles/tile_pillar_hard.png",
                "Assets/_Project/Data/Tiles/tile_bush_soft_1.png",
                "Assets/_Project/Data/Tiles/tile_bush_soft_2.png",
                "Assets/_Project/Data/Tiles/blast_center.png",
                "Assets/_Project/Data/Tiles/blast_arm.png",
                "Assets/_Project/Data/Tiles/blast_end.png"
            };
            foreach (var p in tilePaths)
                ConfigureSprite(p, matchWidthToUnits: 1.0f, pivot: new Vector2(0.5f, 0.5f));

            // 1b. Original APK Map Frame & Side Backdrops (Grass map: 715x715 -> 11 units = 65 PPU)
            ConfigureSprite("Assets/BoomBaAssets/UI_Original/map/grass/bgr.png", matchWidthToUnits: 11.0f, pivot: new Vector2(0.5f, 0.5f));
            ConfigureSprite("Assets/BoomBaAssets/UI_Original/map/grass/bgr_1.png", matchHeightToUnits: 12.6f, pivot: new Vector2(0.5f, 0.5f));
            ConfigureSprite("Assets/BoomBaAssets/UI_Original/map/grass/bgr_2.png", matchHeightToUnits: 12.6f, pivot: new Vector2(0.5f, 0.5f));

            // 1c. Original APK Ground Shadow (Ellipse.png -> ~0.72 units wide)
            ConfigureSprite("Assets/BoomBaAssets/UI_Original/gamescene/Ellipse.png", matchWidthToUnits: 0.72f, pivot: new Vector2(0.5f, 0.5f));

            // 1d. TiLun 2D Modular Rig Parts (synced PPU = 580f, exact joint pivots)
            const float rigPpu = 580f;
            ConfigureSprite("Assets/_Project/Art/Characters/TiLun_Parts/head.png", fixedPpu: rigPpu, pivot: new Vector2(0.5f, 0.08f));
            ConfigureSprite("Assets/_Project/Art/Characters/TiLun_Parts/body.png", fixedPpu: rigPpu, pivot: new Vector2(0.5f, 0.10f));
            ConfigureSprite("Assets/_Project/Art/Characters/TiLun_Parts/hand_l.png", fixedPpu: rigPpu, pivot: new Vector2(0.5f, 0.85f));
            ConfigureSprite("Assets/_Project/Art/Characters/TiLun_Parts/hand_r.png", fixedPpu: rigPpu, pivot: new Vector2(0.5f, 0.85f));
            ConfigureSprite("Assets/_Project/Art/Characters/TiLun_Parts/foot_l.png", fixedPpu: rigPpu, pivot: new Vector2(0.5f, 0.85f));
            ConfigureSprite("Assets/_Project/Art/Characters/TiLun_Parts/foot_r.png", fixedPpu: rigPpu, pivot: new Vector2(0.5f, 0.85f));
            ConfigureSprite("Assets/_Project/Art/Characters/TiLun_Parts/shadow.png", fixedPpu: rigPpu, pivot: new Vector2(0.5f, 0.50f));

            // 2. Heroes (target height ~1.20 units, feet pivot at y=0.18)
            ConfigureSprite("Assets/BoomBaAssets/Sprites_HD/core_6_heroes/ti_lun.png", matchHeightToUnits: 1.20f, pivot: new Vector2(0.5f, 0.18f));
            ConfigureSprite("Assets/BoomBaAssets/Sprites_HD/core_6_heroes/trau_tre.png", matchHeightToUnits: 1.20f, pivot: new Vector2(0.5f, 0.18f));
            ConfigureSprite("Assets/BoomBaAssets/Sprites_HD/core_6_heroes/moc_xoan.png", matchHeightToUnits: 1.20f, pivot: new Vector2(0.5f, 0.18f));
            ConfigureSprite("Assets/BoomBaAssets/Sprites_HD/core_6_heroes/phe_do.png", matchHeightToUnits: 1.20f, pivot: new Vector2(0.5f, 0.18f));
            ConfigureSprite("Assets/BoomBaAssets/Sprites_HD/core_6_heroes/sun_ngo.png", matchHeightToUnits: 1.20f, pivot: new Vector2(0.5f, 0.18f));
            ConfigureSprite("Assets/BoomBaAssets/Sprites_HD/core_6_heroes/tien_ca.png", matchHeightToUnits: 1.20f, pivot: new Vector2(0.5f, 0.18f));

            // 3. Bombs (target diameter ~0.75 units)
            string[] bombPaths =
            {
                "Assets/BoomBaAssets/Sprites_HD/core_8_bombs/bomb_bi_ngo.png",
                "Assets/BoomBaAssets/Sprites_HD/core_8_bombs/bomb_ngua_van.png",
                "Assets/BoomBaAssets/Sprites_HD/core_8_bombs/bomb_bong_da.png",
                "Assets/BoomBaAssets/Sprites_HD/core_8_bombs/bomb_buom_buom.png",
                "Assets/BoomBaAssets/Sprites_HD/core_8_bombs/bomb_capuchino.png",
                "Assets/BoomBaAssets/Sprites_HD/core_8_bombs/bomb_doc_duoc.png",
                "Assets/BoomBaAssets/Sprites_HD/core_8_bombs/bomb_dua_lam.png",
                "Assets/BoomBaAssets/Sprites_HD/core_8_bombs/bomb_kim_tuyen.png"
            };
            foreach (var p in bombPaths)
                ConfigureSprite(p, matchWidthToUnits: 0.75f, pivot: new Vector2(0.5f, 0.5f));

            // 4. Power-up items (target ~0.62 units)
            string[] itemPaths =
            {
                "Assets/BoomBaAssets/UI_Original/common/icon/bom.png",
                "Assets/BoomBaAssets/UI_Original/common/icon/power.png",
                "Assets/BoomBaAssets/UI_Original/common/icon/speed.png",
                "Assets/BoomBaAssets/UI_Original/common/icon/icon_hp.png"
            };
            foreach (var p in itemPaths)
                ConfigureSprite(p, matchWidthToUnits: 0.62f, pivot: new Vector2(0.5f, 0.5f));

            // 5. Original APK HUD & UI Sprites (PPU = 100)
            string[] uiPaths =
            {
                "Assets/BoomBaAssets/Sprites_HD/06_skills_hud/btn_bomb_009.png",
                "Assets/BoomBaAssets/Sprites_HD/core_6_skills/ti_lun_skill.png",
                "Assets/BoomBaAssets/Sprites_HD/core_6_skills/trau_tre_skill.png",
                "Assets/BoomBaAssets/Profiles/heroes_portraits/ti_lun_portrait.png",
                "Assets/BoomBaAssets/Profiles/heroes_portraits/trau_tre_portrait.png",
                "Assets/BoomBaAssets/UI_Original/gamescene/bgr_player.png",
                "Assets/BoomBaAssets/UI_Original/gamescene/bgr_me.png",
                "Assets/BoomBaAssets/UI_Original/gamescene/bgr_other.png",
                "Assets/BoomBaAssets/UI_Original/gamescene/bgr_center.png",
                "Assets/BoomBaAssets/UI_Original/gamescene/health_bar.png",
                "Assets/BoomBaAssets/UI_Original/gamescene/health1.png",
                "Assets/BoomBaAssets/UI_Original/gamescene/health2.png",
                "Assets/BoomBaAssets/UI_Original/gamescene/popupendgame/title_Win.png",
                "Assets/BoomBaAssets/UI_Original/gamescene/popupendgame/title_Lose.png",
                "Assets/BoomBaAssets/UI_Original/common/background/bgr_round_1.png",
                "Assets/BoomBaAssets/UI_Original/common/background/bgr_round_2.png",
                "Assets/BoomBaAssets/UI_Original/common/background/bgr_label_1.png",
                "Assets/BoomBaAssets/UI_Original/common/background/bgr_toast.png",
                "Assets/BoomBaAssets/UI_Original/common/bgr-popup.png",
                "Assets/BoomBaAssets/UI_Original/common/icon_chat.png",
                "Assets/BoomBaAssets/UI_Original/common/button/btn_type1_1.png",
                "Assets/BoomBaAssets/UI_Original/common/button/btn_type1_2.png",
                "Assets/BoomBaAssets/UI_Original/sprites/gameoffline/pause_btn.png"
            };
            foreach (var p in uiPaths)
                ConfigureSprite(p, fixedPpu: 100f, pivot: new Vector2(0.5f, 0.5f));
        }

        private static void ConfigureSprite(
            string assetPath,
            float matchWidthToUnits = 0f,
            float matchHeightToUnits = 0f,
            float fixedPpu = 0f,
            Vector2? pivot = null)
        {
            var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null)
            {
                Debug.LogWarning($"[BoomBa] TextureImporter not found at: {assetPath}");
                return;
            }

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.filterMode = FilterMode.Bilinear;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;

            float ppu = fixedPpu > 0f ? fixedPpu : 100f;
            if (matchWidthToUnits > 0f || matchHeightToUnits > 0f)
            {
                importer.GetSourceTextureWidthAndHeight(out int w, out int h);
                if (matchWidthToUnits > 0f && w > 0)
                    ppu = w / matchWidthToUnits;
                else if (matchHeightToUnits > 0f && h > 0)
                    ppu = h / matchHeightToUnits;
            }

            importer.spritePixelsPerUnit = Mathf.Round(ppu * 10f) / 10f;

            if (pivot.HasValue)
            {
                var settings = new TextureImporterSettings();
                importer.ReadTextureSettings(settings);
                settings.spriteAlignment = (int)SpriteAlignment.Custom;
                settings.spritePivot = pivot.Value;
                importer.SetTextureSettings(settings);
            }

            importer.SaveAndReimport();
        }
    }
}
#endif
