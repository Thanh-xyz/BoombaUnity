#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using BoomBa.Battle;
using BoomBa.Data;
using BoomBa.Player;
using Spine.Unity;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace BoomBa.Editor
{
    public static class PetVfxEvo1Builder
    {
        private const string SrcEffectRoot = "/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/spine/effect";
        private const string DstEffectRoot = "Assets/BoomBaAssets/Spine/effect";
        private const string RosterCatalogPath = "Assets/BoomBaAssets/FullEquipRosterCatalog.asset";
        private const string BattleScenePath = "Assets/_Project/Scenes/BattleScene.unity";

        private static readonly string[] EffectSubDirs =
        {
            "fire",
            "pet_trau/feetaura",
            "pet_trau/topaura",
            "pet_trau/hit",
            "buffalo_loop",
            "pet_pikalong/refreshobs",
            "unicorn_aura",
            "binhcuuhoa",
            "invisible",
            "effect_up_pet",
            "show_100x100"
        };

        [MenuItem("BoomBa/Fix/Import Pet VFX & Wire Pet Evo 01")]
        public static void ImportAndWirePetVfxEvo01()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogError("[PET_VFX_EVO_01] Stop Play Mode before running PetVfxEvo1Builder!");
                return;
            }

            // 1. Copy raw PNG / atlas.txt / sanitized JSON (NEVER .meta / .asset / .mat)
            int copiedFolders = 0;
            for (int i = 0; i < EffectSubDirs.Length; i++)
            {
                string sub = EffectSubDirs[i];
                string srcDir = Path.Combine(SrcEffectRoot, sub);
                string dstDir = Path.Combine(Application.dataPath, "BoomBaAssets/Spine/effect", sub);
                if (!Directory.Exists(srcDir))
                {
                    Debug.LogError($"[PET_VFX_EVO_01] Missing source dir: {srcDir}");
                    continue;
                }
                Directory.CreateDirectory(dstDir);

                foreach (string file in Directory.GetFiles(srcDir))
                {
                    string name = Path.GetFileName(file);
                    if (name.EndsWith(".meta") || name.EndsWith(".asset") || name.EndsWith(".mat")) continue;

                    if (name.EndsWith(".png", System.StringComparison.OrdinalIgnoreCase))
                    {
                        File.Copy(file, Path.Combine(dstDir, name), true);
                    }
                    else if (name.EndsWith(".atlas.atlas", System.StringComparison.OrdinalIgnoreCase))
                    {
                        string outName = name.Substring(0, name.Length - ".atlas.atlas".Length) + ".atlas.txt";
                        File.Copy(file, Path.Combine(dstDir, outName), true);
                    }
                    else if (name.EndsWith(".json", System.StringComparison.OrdinalIgnoreCase))
                    {
                        string json = File.ReadAllText(file);
                        // Normalize Spine 3.5+/3.6+ headers & "deform" -> "ffd" for Spine 3.4 runtime
                        json = Regex.Replace(json, @"""spine""\s*:\s*""[^""]+""", "\"spine\":\"3.4.02\"");
                        json = json.Replace("\"deform\"", "\"ffd\"");
                        File.WriteAllText(Path.Combine(dstDir, name), json);
                    }
                }
                copiedFolders++;
            }

            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

            // 2. Generate URP 2D Material + AtlasAsset + SkeletonDataAsset for each of the 11 folders
            Shader shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
            if (shader == null) shader = Shader.Find("Sprites/Default");

            var builtMap = new Dictionary<string, SkeletonDataAsset>();
            int verifiedCount = 0;

            for (int i = 0; i < EffectSubDirs.Length; i++)
            {
                string sub = EffectSubDirs[i];
                string assetDir = $"{DstEffectRoot}/{sub}";
                var skel = BuildSpineAssetInFolder(assetDir, shader);
                if (skel != null)
                {
                    var sd = skel.GetSkeletonData(true);
                    if (sd != null)
                    {
                        builtMap[sub] = skel;
                        verifiedCount++;
                    }
                    else
                    {
                        Debug.LogError($"[PET_VFX_EVO_01] SkeletonData parse failed for {assetDir}");
                    }
                }
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            // 3. Wire into BattleScene.unity
            var scene = EditorSceneManager.OpenScene(BattleScenePath, OpenSceneMode.Single);
            var roster = AssetDatabase.LoadAssetAtPath<FullEquipRosterCatalog>(RosterCatalogPath);

            var petSkill = UnityEngine.Object.FindFirstObjectByType<PetSkillController>(FindObjectsInactive.Include);
            if (petSkill != null)
            {
                if (roster != null) petSkill.rosterCatalog = roster;
                builtMap.TryGetValue("fire", out petSkill.vfxFirePet8);
                builtMap.TryGetValue("pet_trau/feetaura", out petSkill.vfxBuffaloFeetAura);
                builtMap.TryGetValue("pet_trau/hit", out petSkill.vfxBuffaloHit);
                builtMap.TryGetValue("pet_pikalong/refreshobs", out petSkill.vfxDragonRefresh);
                builtMap.TryGetValue("unicorn_aura", out petSkill.vfxUnicornAura);
                builtMap.TryGetValue("invisible", out petSkill.vfxInvisible);
                EditorUtility.SetDirty(petSkill);
            }

            var cons = UnityEngine.Object.FindFirstObjectByType<BattleConsumableController>(FindObjectsInactive.Include);
            if (cons != null)
            {
                builtMap.TryGetValue("binhcuuhoa", out cons.vfxFireExtinguisher);
                builtMap.TryGetValue("invisible", out cons.vfxInvisible);
                EditorUtility.SetDirty(cons);
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, BattleScenePath);
            AssetDatabase.SaveAssets();

            Debug.Log($"[PET_VFX_EVO_01] Done! Copied={copiedFolders}/11, Verified={verifiedCount}/11, Shader={shader?.name}, Roster={(roster != null ? "OK" : "NULL")}");
        }

        private static SkeletonDataAsset BuildSpineAssetInFolder(string assetDir, Shader shader)
        {
            string[] atlasGuids = AssetDatabase.FindAssets("t:TextAsset", new[] { assetDir });
            string atlasTxtPath = null;
            foreach (string g in atlasGuids)
            {
                string p = AssetDatabase.GUIDToAssetPath(g);
                if (p.EndsWith(".atlas.txt")) { atlasTxtPath = p; break; }
            }
            if (string.IsNullOrEmpty(atlasTxtPath))
            {
                Debug.LogError($"[PET_VFX_EVO_01] Missing .atlas.txt in {assetDir}");
                return null;
            }

            string baseName = Path.GetFileName(atlasTxtPath).Replace(".atlas.txt", "");
            var atlasText = AssetDatabase.LoadAssetAtPath<TextAsset>(atlasTxtPath);
            var pages = ParseAtlasPages(atlasText.text);
            var mats = new List<Material>();

            foreach (string pageFile in pages)
            {
                string texPath = $"{assetDir}/{pageFile}";
                var imp = AssetImporter.GetAtPath(texPath) as TextureImporter;
                if (imp != null)
                {
                    imp.textureType = TextureImporterType.Default;
                    imp.alphaIsTransparency = true;
                    imp.mipmapEnabled = false;
                    imp.textureCompression = TextureImporterCompression.Uncompressed;
                    imp.npotScale = TextureImporterNPOTScale.None;
                    imp.SaveAndReimport();
                }

                var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath);
                if (tex == null)
                {
                    Debug.LogError($"[PET_VFX_EVO_01] Missing texture {texPath}");
                    continue;
                }

                string matPath = $"{assetDir}/{Path.GetFileNameWithoutExtension(pageFile)}_Material.mat";
                var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
                if (mat == null)
                {
                    mat = new Material(shader);
                    AssetDatabase.CreateAsset(mat, matPath);
                }
                else
                {
                    mat.shader = shader;
                }
                mat.mainTexture = tex;
                if (mat.HasProperty("_MainTex")) mat.SetTexture("_MainTex", tex);
                if (mat.HasProperty("_Color")) mat.SetColor("_Color", Color.white);
                EditorUtility.SetDirty(mat);
                mats.Add(mat);
            }

            if (mats.Count == 0) return null;

            string atlasAssetPath = $"{assetDir}/{baseName}_Atlas.asset";
            var atlasAsset = AssetDatabase.LoadAssetAtPath<AtlasAsset>(atlasAssetPath);
            if (atlasAsset == null)
            {
                atlasAsset = ScriptableObject.CreateInstance<AtlasAsset>();
                AssetDatabase.CreateAsset(atlasAsset, atlasAssetPath);
            }
            atlasAsset.atlasFile = atlasText;
            atlasAsset.materials = mats.ToArray();
            atlasAsset.Clear();
            EditorUtility.SetDirty(atlasAsset);

            string jsonPath = $"{assetDir}/{baseName}.json";
            var jsonText = AssetDatabase.LoadAssetAtPath<TextAsset>(jsonPath);
            if (jsonText == null)
            {
                string[] jsonFiles = Directory.GetFiles(assetDir, "*.json");
                if (jsonFiles.Length > 0)
                    jsonText = AssetDatabase.LoadAssetAtPath<TextAsset>(jsonFiles[0].Replace("\\", "/"));
            }
            if (jsonText == null)
            {
                Debug.LogError($"[PET_VFX_EVO_01] Missing .json in {assetDir}");
                return null;
            }

            string skelPath = $"{assetDir}/{baseName}_SkeletonData.asset";
            var skelAsset = AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>(skelPath);
            if (skelAsset == null)
            {
                skelAsset = ScriptableObject.CreateInstance<SkeletonDataAsset>();
                AssetDatabase.CreateAsset(skelAsset, skelPath);
            }
            skelAsset.atlasAssets = new[] { atlasAsset };
            skelAsset.skeletonJSON = jsonText;
            skelAsset.scale = 0.01f;
            skelAsset.defaultMix = 0.1f;
            skelAsset.Clear();
            EditorUtility.SetDirty(skelAsset);
            return skelAsset;
        }

        private static List<string> ParseAtlasPages(string content)
        {
            var pages = new List<string>();
            if (string.IsNullOrEmpty(content)) return pages;
            foreach (string line in content.Replace("\r", "").Split('\n'))
            {
                string t = line.Trim();
                if (t.EndsWith(".png", System.StringComparison.OrdinalIgnoreCase) && !pages.Contains(t))
                    pages.Add(t);
            }
            return pages;
        }
    }
}
#endif
