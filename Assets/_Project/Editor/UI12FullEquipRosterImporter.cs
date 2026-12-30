#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using BoomBa.Data;
using BoomBa.UI;
using Spine.Unity;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace BoomBa.Editor
{
    public static class UI12FullEquipRosterImporter
    {
        private const string LobbyScenePath = "Assets/_Project/Scenes/LobbyScene.unity";
        private const string CatalogPath = "Assets/BoomBaAssets/FullEquipRosterCatalog.asset";
        private const string UiRoot = "Assets/BoomBaAssets/UI_Original";
        private const string SpineRoot = "Assets/BoomBaAssets/Spine";

        [MenuItem("BoomBa/UI_12/Import All 218 Spines & Wire Full Roster")]
        public static void ImportAllAndWire()
        {
            // 1. Ensure Sprite import settings for all UI_12 icon folders
            AssetDatabase.StartAssetEditing();
            try
            {
                EnsureFolderSprites($"{UiRoot}/bomb_icons", "ico_bomb_*.png");
                EnsureFolderSprites($"{UiRoot}/pet_icons", "ico_pet_*.png");
                EnsureFolderSprites($"{UiRoot}/pet_skills", "*.png");
                EnsureFolderSprites($"{UiRoot}/hero_icons", "ico_chac_*.png");
                EnsureFolderSprites($"{UiRoot}/avatar_body", "ico_body_*.png");
                EnsureFolderSprites($"{UiRoot}/danh_hieu", "ico_danh_hieu_*.png");
            }
            finally
            {
                AssetDatabase.StopAssetEditing();
            }
            AssetDatabase.Refresh();

            // 2. Build all SkeletonDataAssets (hero 117, pet 16, bomb 67 skipping 53/54, danhhieu 18)
            var catalog = AssetDatabase.LoadAssetAtPath<FullEquipRosterCatalog>(CatalogPath);
            if (catalog == null)
            {
                catalog = ScriptableObject.CreateInstance<FullEquipRosterCatalog>();
                AssetDatabase.CreateAsset(catalog, CatalogPath);
            }

            catalog.heroSpines = ImportSpineCategory($"{SpineRoot}/hero", null);
            catalog.petSpines = ImportSpineCategory($"{SpineRoot}/pet", null);
            catalog.bombSpines = ImportSpineCategory($"{SpineRoot}/bomb", new HashSet<int> { 53, 54 });
            catalog.symbolSpines = ImportSpineCategory($"{SpineRoot}/danhhieu", null);

            catalog.heroIcons = LoadIdSprites($"{UiRoot}/hero_icons", @"ico_chac_(\d+)\.png$");
            catalog.bombIcons = LoadIdSprites($"{UiRoot}/bomb_icons", @"ico_bomb_(\d+)\.png$");
            catalog.petIcons = LoadIdSprites($"{UiRoot}/pet_icons", @"ico_pet_(\d+)\.png$");

            EditorUtility.SetDirty(catalog);
            AssetDatabase.SaveAssets();

            // 3. Wire FullEquipRosterCatalog + LeftSymbolSpine + 51 pet_skills onto PopupEquip in LobbyScene
            var scene = EditorSceneManager.OpenScene(LobbyScenePath, OpenSceneMode.Single);
            var lobby = UnityEngine.Object.FindFirstObjectByType<LobbySceneController>();
            if (lobby == null || lobby.equipPanel == null)
            {
                Debug.LogError("[UI_12] Missing LobbySceneController or EquipPanelController!");
                return;
            }

            var ctrl = lobby.equipPanel;
            ctrl.fullRoster = catalog;

            // Update petSkillSprites with all 51 skill PNGs
            var skList = new List<Sprite>();
            if (Directory.Exists($"{UiRoot}/pet_skills"))
            {
                var files = Directory.GetFiles($"{UiRoot}/pet_skills", "*.png");
                Array.Sort(files);
                foreach (var f in files)
                {
                    var sp = AssetDatabase.LoadAssetAtPath<Sprite>(f.Replace("\\", "/"));
                    if (sp != null) skList.Add(sp);
                }
            }
            ctrl.petSkillSprites = skList.ToArray();

            // Add LeftSymbolSpine above LeftHeroSpine on PanelCharacter
            var panelChar = ctrl.transform.Find("Bgr/Brg_Content/PanelCharacter");
            if (panelChar != null)
            {
                var oldSym = panelChar.Find("LeftSymbolSpine");
                if (oldSym != null) UnityEngine.Object.DestroyImmediate(oldSym.gameObject);

                var symGo = new GameObject("LeftSymbolSpine");
                symGo.transform.SetParent(panelChar, false);
                var rt = symGo.AddComponent<RectTransform>();
                rt.anchoredPosition = new Vector2(0f, 184f);
                rt.localScale = new Vector3(0.55f, 0.55f, 1f);
                var sg = symGo.AddComponent<SkeletonGraphic>();
                sg.raycastTarget = false;
                var firstSym = catalog.GetSymbolSkeleton(1);
                if (firstSym != null)
                {
                    sg.skeletonDataAsset = firstSym;
                    if (firstSym.atlasAssets != null && firstSym.atlasAssets.Length > 0 && firstSym.atlasAssets[0].materials.Length > 0)
                        sg.material = firstSym.atlasAssets[0].materials[0];
                    sg.startingAnimation = "animation";
                    sg.startingLoop = true;
                }
                ctrl.leftSymbolSpine = sg;
            }

            EditorUtility.SetDirty(ctrl);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, LobbyScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log($"[UI_12] Imported full roster! HeroSpines={catalog.heroSpines.Count}, BombSpines={catalog.bombSpines.Count}, PetSpines={catalog.petSpines.Count}, SymbolSpines={catalog.symbolSpines.Count}, HeroIcons={catalog.heroIcons.Count}, BombIcons={catalog.bombIcons.Count}, PetIcons={catalog.petIcons.Count}, PetSkills={skList.Count}");
        }

        private static List<FullEquipRosterCatalog.SpineEntry> ImportSpineCategory(string categoryDir, HashSet<int> skipIds)
        {
            var result = new List<FullEquipRosterCatalog.SpineEntry>();
            if (!Directory.Exists(categoryDir)) return result;

            var shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default") ?? Shader.Find("Sprites/Default");
            var subDirs = Directory.GetDirectories(categoryDir);
            Array.Sort(subDirs, (a, b) =>
            {
                int.TryParse(Path.GetFileName(a), out int ia);
                int.TryParse(Path.GetFileName(b), out int ib);
                return ia.CompareTo(ib);
            });

            AssetDatabase.StartAssetEditing();
            try
            {
                foreach (var dir in subDirs)
                {
                    string folderName = Path.GetFileName(dir);
                    if (!int.TryParse(folderName, out int id)) continue;
                    if (skipIds != null && skipIds.Contains(id)) continue;

                    string assetDir = dir.Replace("\\", "/");
                    var existingSkels = Directory.GetFiles(assetDir, "*_SkeletonData.asset");
                    SkeletonDataAsset skel = null;
                    if (existingSkels.Length > 0)
                    {
                        skel = AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>(existingSkels[0].Replace("\\", "/"));
                    }

                    if (skel == null)
                    {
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
                            string pngBase = Path.GetFileNameWithoutExtension(pAsset);
                            string matPath = $"{assetDir}/{pngBase}_Material.mat";
                            var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
                            if (mat == null)
                            {
                                mat = new Material(shader);
                                mat.mainTexture = tex;
                                AssetDatabase.CreateAsset(mat, matPath);
                            }
                            mats.Add(mat);
                        }
                        if (mats.Count == 0) continue;

                        string atlasPath = $"{assetDir}/{baseName}_Atlas.asset";
                        var atlas = AssetDatabase.LoadAssetAtPath<AtlasAsset>(atlasPath);
                        if (atlas == null)
                        {
                            atlas = ScriptableObject.CreateInstance<AtlasAsset>();
                            atlas.atlasFile = atlasTxt;
                            atlas.materials = mats.ToArray();
                            AssetDatabase.CreateAsset(atlas, atlasPath);
                        }

                        string skelPath = $"{assetDir}/{baseName}_SkeletonData.asset";
                        skel = ScriptableObject.CreateInstance<SkeletonDataAsset>();
                        skel.atlasAssets = new[] { atlas };
                        skel.skeletonJSON = jsonTxt;
                        skel.scale = 0.01f;
                        AssetDatabase.CreateAsset(skel, skelPath);
                    }

                    if (skel != null)
                        result.Add(new FullEquipRosterCatalog.SpineEntry { id = id, skeleton = skel });
                }
            }
            finally
            {
                AssetDatabase.StopAssetEditing();
            }
            return result;
        }

        private static List<FullEquipRosterCatalog.SpriteEntry> LoadIdSprites(string folder, string regexPattern)
        {
            var list = new List<FullEquipRosterCatalog.SpriteEntry>();
            if (!Directory.Exists(folder)) return list;
            var rx = new Regex(regexPattern, RegexOptions.IgnoreCase);
            foreach (var f in Directory.GetFiles(folder, "*.png"))
            {
                var m = rx.Match(Path.GetFileName(f));
                if (!m.Success || !int.TryParse(m.Groups[1].Value, out int id)) continue;
                var sp = AssetDatabase.LoadAssetAtPath<Sprite>(f.Replace("\\", "/"));
                if (sp != null) list.Add(new FullEquipRosterCatalog.SpriteEntry { id = id, sprite = sp });
            }
            list.Sort((a, b) => a.id.CompareTo(b.id));
            return list;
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
    }
}
#endif
