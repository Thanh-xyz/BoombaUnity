#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using BoomBa.Data;
using BoomBa.Grid;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.U2D.Sprites;
using UnityEngine;

namespace BoomBa.Editor
{
    public static class MapThemeAtlasSlicer
    {
        private const string MetaBombResourcesRoot = "/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources";
        private const string MapThemesFolder = "Assets/BoomBaAssets/MapThemes";
        private const string CatalogAssetPath = "Assets/_Project/Data/MapThemeCatalog.asset";
        private const string BattleScenePath = "Assets/_Project/Scenes/BattleScene.unity";
        private const float TilePPU = 55f;

        private static readonly (string theme, string atlasFile)[] ThemeConfigs =
        {
            ("grass", "map1_atlat.png"),
            ("ice", "map1_atlat.png"),
            ("desert", "Samac_atlat.png"),
            ("candy", "candy_atlas.png"),
            ("volcano", "macma_atlat.png"),
            ("boat", "thuyen_chien_atlat.png"),
            ("sea", "map_boss_tg3.png"),
            ("angcovat", "tinh_thach_atlat.png"),
            ("gold1", "san_vang_atlat.png"),
            ("gold", "gold1/san_vang_atlat.png"),
        };

        private struct ParsedRect
        {
            public string kind;
            public int imgId;
            public Rect rect;
        }

        [MenuItem("BoomBa/Map/Slice Map Themes & Build Catalog")]
        public static void SliceAllAndBuildCatalog()
        {
            var guidToAssetPath = BuildGuidToAssetMap(Path.Combine(MetaBombResourcesRoot, "images/map"));

            var catalog = AssetDatabase.LoadAssetAtPath<MapThemeCatalog>(CatalogAssetPath);
            if (catalog == null)
            {
                catalog = ScriptableObject.CreateInstance<MapThemeCatalog>();
                AssetDatabase.CreateAsset(catalog, CatalogAssetPath);
            }
            catalog.themes.Clear();

            // Configure conveyor, pit, and caltrops sprites at PPU=55
            const string movePath = "Assets/BoomBaAssets/MapThemes/move/move1.png";
            const string pitPath = "Assets/BoomBaAssets/UI_Original/map/Pit.png";
            const string caltropsPath = "Assets/BoomBaAssets/UI_Original/map/nail.png";

            // move1.png is a 275x165 spritesheet (5x3 grid of 55x55 right-pointing chevron tiles)
            // Slice the five top-row conveyor animation frames.
            var moveRects = new List<ParsedRect>();
            for (int frame = 0; frame < 5; frame++)
                moveRects.Add(new ParsedRect { kind = "Move", imgId = frame, rect = new Rect(frame * 55f, 110f, 55f, 55f) });
            SliceMultipleAtlas(movePath, moveRects, TilePPU);
            Sprite conveyorFrame0 = null;
            foreach (var obj in AssetDatabase.LoadAllAssetsAtPath(movePath))
            {
                if (obj is Sprite sp && sp.name == "Move_0")
                {
                    conveyorFrame0 = sp;
                    break;
                }
            }

            ConfigureSingleSprite(pitPath, TilePPU);
            ConfigureSingleSprite(caltropsPath, TilePPU);

            catalog.conveyorSprite = conveyorFrame0;
            catalog.pitSprite = AssetDatabase.LoadAssetAtPath<Sprite>(pitPath);
            catalog.caltropsSprite = AssetDatabase.LoadAssetAtPath<Sprite>(caltropsPath);

            int totalSlices = 0;

            foreach (var (theme, atlasFile) in ThemeConfigs)
            {
                string themeDir = $"{MapThemesFolder}/{theme}";
                string bgrPath = $"{themeDir}/bgr.png";
                string bgr1Path = $"{themeDir}/bgr_1.png";
                string bgr2Path = $"{themeDir}/bgr_2.png";
                string atlasPath = atlasFile.Contains("/") ? $"{MapThemesFolder}/{atlasFile}" : $"{themeDir}/{atlasFile}";

                ConfigureSingleSprite(bgrPath, TilePPU);
                ConfigureSingleSprite(bgr1Path, TilePPU);
                ConfigureSingleSprite(bgr2Path, TilePPU);

                string prefabTheme = string.Equals(theme, "gold", StringComparison.OrdinalIgnoreCase) ? "gold1" : theme;
                var parsedRects = ExtractThemeRects(prefabTheme, guidToAssetPath);
                if (!string.Equals(theme, "gold", StringComparison.OrdinalIgnoreCase))
                {
                    SliceMultipleAtlas(atlasPath, parsedRects, TilePPU);
                    totalSlices += parsedRects.Count;
                }

                // Load sliced sprites back
                var subAssets = AssetDatabase.LoadAllAssetsAtPath(atlasPath);
                var spriteByName = new Dictionary<string, Sprite>();
                foreach (var obj in subAssets)
                {
                    if (obj is Sprite sp)
                        spriteByName[sp.name] = sp;
                }

                var entry = new MapThemeCatalog.ThemeEntry
                {
                    themeName = theme,
                    cameraBgColor = MapThemeCatalog.GetCameraColor(theme),
                    bgrSprite = AssetDatabase.LoadAssetAtPath<Sprite>(bgrPath),
                    bgrLeftSprite = AssetDatabase.LoadAssetAtPath<Sprite>(bgr1Path),
                    bgrRightSprite = AssetDatabase.LoadAssetAtPath<Sprite>(bgr2Path),
                    tiles = new List<MapThemeCatalog.TileSpriteEntry>()
                };

                foreach (var pr in parsedRects)
                {
                    string spName = $"{pr.kind}_{pr.imgId}";
                    if (spriteByName.TryGetValue(spName, out Sprite sp))
                    {
                        entry.tiles.Add(new MapThemeCatalog.TileSpriteEntry
                        {
                            kind = pr.kind,
                            imgId = pr.imgId,
                            sprite = sp
                        });
                    }
                }

                catalog.themes.Add(entry);
                Debug.Log($"[MapSlicer] Theme '{theme}': sliced {entry.tiles.Count} Stone/Wood tiles from {atlasFile}");
            }

            EditorUtility.SetDirty(catalog);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"[MapSlicer] Built {CatalogAssetPath} with {catalog.themes.Count} themes and {totalSlices} total sliced tiles!");

            ConfigureBattleScene(catalog);
        }

        private static void ConfigureBattleScene(MapThemeCatalog catalog)
        {
            var scene = EditorSceneManager.OpenScene(BattleScenePath, OpenSceneMode.Single);
            var grid = UnityEngine.Object.FindFirstObjectByType<GridManager>();
            if (grid != null)
            {
                grid.themeCatalog = catalog;
                grid.useJsonMap = true;
                grid.mapId = 1;
                grid.width = 13;
                grid.height = 13;
                grid.cellSize = 1f;
                EditorUtility.SetDirty(grid);
            }

            var cam = Camera.main;
            if (cam != null)
            {
                cam.orthographic = true;
                cam.backgroundColor = MapThemeCatalog.GetCameraColor("Grass");
                EditorUtility.SetDirty(cam);
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, BattleScenePath);
            Debug.Log("[MapSlicer] Updated BattleScene.unity with MapThemeCatalog, useJsonMap=true, mapId=1 (preserved Camera orthographicSize)");
        }

        private static Dictionary<string, string> BuildGuidToAssetMap(string rootDir)
        {
            var map = new Dictionary<string, string>();
            if (!Directory.Exists(rootDir)) return map;

            var guidRegex = new Regex(@"guid:\s*([0-9a-f]+)");
            foreach (string metaPath in Directory.GetFiles(rootDir, "*.asset.meta", SearchOption.AllDirectories))
            {
                string txt = File.ReadAllText(metaPath);
                var m = guidRegex.Match(txt);
                if (m.Success)
                {
                    map[m.Groups[1].Value] = metaPath.Substring(0, metaPath.Length - 5);
                }
            }
            return map;
        }

        private static List<ParsedRect> ExtractThemeRects(string theme, Dictionary<string, string> guidToAssetPath)
        {
            var list = new List<ParsedRect>();
            string prefabDir = Path.Combine(MetaBombResourcesRoot, "prefabs/game/map", theme);
            if (!Directory.Exists(prefabDir)) return list;

            var nameRegex = new Regex(@"^(Stone|Wood|Background)_(\d+)\.prefab$");
            var spriteGuidRegex = new Regex(@"m_Sprite:\s*\{fileID:\s*\d+,\s*guid:\s*([0-9a-f]+)");
            var rectRegex = new Regex(@"m_Rect:\s*\r?\n\s*serializedVersion:\s*\d+\s*\r?\n\s*x:\s*([0-9.\-]+)\s*\r?\n\s*y:\s*([0-9.\-]+)\s*\r?\n\s*width:\s*([0-9.\-]+)\s*\r?\n\s*height:\s*([0-9.\-]+)");

            string[] files = Directory.GetFiles(prefabDir, "*.prefab");
            Array.Sort(files, StringComparer.Ordinal);

            foreach (string prefabPath in files)
            {
                string fileName = Path.GetFileName(prefabPath);
                var nm = nameRegex.Match(fileName);
                if (!nm.Success) continue;

                string kind = nm.Groups[1].Value;
                int imgId = int.Parse(nm.Groups[2].Value);

                string prefabTxt = File.ReadAllText(prefabPath);
                var sm = spriteGuidRegex.Match(prefabTxt);
                if (!sm.Success) continue;

                if (!guidToAssetPath.TryGetValue(sm.Groups[1].Value, out string assetPath)) continue;
                if (!File.Exists(assetPath)) continue;

                string assetTxt = File.ReadAllText(assetPath);
                var rm = rectRegex.Match(assetTxt);
                if (!rm.Success) continue;

                float x = float.Parse(rm.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);
                float y = float.Parse(rm.Groups[2].Value, System.Globalization.CultureInfo.InvariantCulture);
                float w = float.Parse(rm.Groups[3].Value, System.Globalization.CultureInfo.InvariantCulture);
                float h = float.Parse(rm.Groups[4].Value, System.Globalization.CultureInfo.InvariantCulture);

                list.Add(new ParsedRect
                {
                    kind = kind,
                    imgId = imgId,
                    rect = new Rect(x, y, w, h)
                });
            }

            return list;
        }

        private static void ConfigureSingleSprite(string assetPath, float ppu)
        {
            var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null) return;

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = ppu;
            importer.filterMode = FilterMode.Bilinear;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.SaveAndReimport();
        }

        private static void SliceMultipleAtlas(string atlasPath, List<ParsedRect> rects, float ppu)
        {
            var importer = AssetImporter.GetAtPath(atlasPath) as TextureImporter;
            if (importer == null)
            {
                Debug.LogError($"[MapSlicer] Missing atlas texture at {atlasPath}");
                return;
            }

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Multiple;
            importer.spritePixelsPerUnit = ppu;
            importer.filterMode = FilterMode.Bilinear;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.npotScale = TextureImporterNPOTScale.None;

            var factory = new SpriteDataProviderFactories();
            factory.Init();
            var dataProvider = factory.GetSpriteEditorDataProviderFromObject(importer);
            dataProvider.InitSpriteEditorDataProvider();

            var spriteRects = new List<SpriteRect>(rects.Count);
            foreach (var pr in rects)
            {
                // Align tile base (bottom 55px) to the center of the 1x1 grid cell
                float pivotY = pr.rect.height > 0.01f ? Mathf.Clamp01(27.5f / pr.rect.height) : 0.5f;
                spriteRects.Add(new SpriteRect
                {
                    name = $"{pr.kind}_{pr.imgId}",
                    rect = pr.rect,
                    alignment = SpriteAlignment.Custom,
                    pivot = new Vector2(0.5f, pivotY),
                    spriteID = GUID.Generate()
                });
            }

            dataProvider.SetSpriteRects(spriteRects.ToArray());
            dataProvider.Apply();

            importer.SaveAndReimport();
        }
    }
}
#endif
