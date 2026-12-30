using System.Collections.Generic;
using System.IO;
using System.Linq;
using Spine;
using Spine.Unity;
using UnityEditor;
using UnityEngine;

namespace BoomBa.Editor
{
    public static class SpineAssetImporterTool
    {
        private const string SpineRootFolder = "Assets/BoomBaAssets/Spine";

        [MenuItem("BoomBa/Spine/Generate Atlas & SkeletonData Assets")]
        public static void GenerateAllSpineAssets()
        {
            Shader shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
            if (shader == null)
                shader = Shader.Find("Sprites/Default");

            if (shader == null)
            {
                Debug.LogError("[SpineImporter] Could not find URP 2D Sprite-Unlit-Default or Sprites/Default shader!");
                return;
            }

            string[] atlasGuids = AssetDatabase.FindAssets("t:TextAsset", new[] { SpineRootFolder });
            int createdCount = 0;
            int verifiedCount = 0;

            foreach (string guid in atlasGuids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (!path.EndsWith(".atlas.txt")) continue;

                string dir = Path.GetDirectoryName(path).Replace("\\", "/");
                string baseName = Path.GetFileName(path).Replace(".atlas.txt", "");

                TextAsset atlasText = AssetDatabase.LoadAssetAtPath<TextAsset>(path);
                if (atlasText == null) continue;

                // Parse page PNG names referenced in the .atlas.txt
                var pageNames = ParseAtlasPages(atlasText.text);
                var materials = new List<Material>();

                foreach (string pageFile in pageNames)
                {
                    string texPath = $"{dir}/{pageFile}";
                    ConfigureSpineTexture(texPath);
                    Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath);
                    if (tex == null)
                    {
                        Debug.LogError($"[SpineImporter] Missing texture {texPath} for {path}");
                        continue;
                    }

                    string matBase = Path.GetFileNameWithoutExtension(pageFile);
                    string matPath = $"{dir}/{matBase}_Material.mat";
                    Material mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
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
                    if (mat.HasProperty("_MainTex"))
                        mat.SetTexture("_MainTex", tex);
                    if (mat.HasProperty("_Color"))
                        mat.SetColor("_Color", Color.white);
                    EditorUtility.SetDirty(mat);
                    materials.Add(mat);
                }

                if (materials.Count == 0) continue;

                // Create or update AtlasAsset
                string atlasAssetPath = $"{dir}/{baseName}_Atlas.asset";
                AtlasAsset atlasAsset = AssetDatabase.LoadAssetAtPath<AtlasAsset>(atlasAssetPath);
                if (atlasAsset == null)
                {
                    atlasAsset = ScriptableObject.CreateInstance<AtlasAsset>();
                    AssetDatabase.CreateAsset(atlasAsset, atlasAssetPath);
                }
                atlasAsset.atlasFile = atlasText;
                atlasAsset.materials = materials.ToArray();
                atlasAsset.Clear();
                EditorUtility.SetDirty(atlasAsset);

                // Find matching JSON skeleton file
                string jsonPath = $"{dir}/{baseName}.json";
                TextAsset jsonText = AssetDatabase.LoadAssetAtPath<TextAsset>(jsonPath);
                if (jsonText == null)
                {
                    // Fallback: any .json in the same directory
                    string[] jsonFiles = Directory.GetFiles(dir, "*.json");
                    if (jsonFiles.Length > 0)
                        jsonText = AssetDatabase.LoadAssetAtPath<TextAsset>(jsonFiles[0].Replace("\\", "/"));
                }

                if (jsonText == null)
                {
                    Debug.LogError($"[SpineImporter] Missing skeleton .json in {dir}");
                    continue;
                }

                // Create or update SkeletonDataAsset
                string skelAssetPath = $"{dir}/{baseName}_SkeletonData.asset";
                SkeletonDataAsset skelAsset = AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>(skelAssetPath);
                if (skelAsset == null)
                {
                    skelAsset = ScriptableObject.CreateInstance<SkeletonDataAsset>();
                    AssetDatabase.CreateAsset(skelAsset, skelAssetPath);
                }
                skelAsset.atlasAssets = new[] { atlasAsset };
                skelAsset.skeletonJSON = jsonText;
                skelAsset.scale = 0.01f;
                skelAsset.defaultMix = 0.1f;
                skelAsset.Clear();
                EditorUtility.SetDirty(skelAsset);
                createdCount++;

                // Verify skeleton loads and list animations
                SkeletonData data = skelAsset.GetSkeletonData(false);
                if (data != null)
                {
                    verifiedCount++;
                    string anims = string.Join(", ", data.Animations.Items.Take(data.Animations.Count).Select(a => a.Name));
                    Debug.Log($"[SpineImporter] OK: {skelAssetPath} | Spine={data.Version} | Anims({data.Animations.Count}): [{anims}]");
                }
                else
                {
                    Debug.LogError($"[SpineImporter] FAILED to load SkeletonData: {skelAssetPath}");
                }
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"[SpineImporter] Finished! Processed={createdCount}, Verified={verifiedCount}, Shader={shader.name}");
        }

        private static List<string> ParseAtlasPages(string atlasContent)
        {
            var pages = new List<string>();
            if (string.IsNullOrEmpty(atlasContent)) return pages;

            string[] lines = atlasContent.Replace("\r", "").Split('\n');
            for (int i = 0; i < lines.Length; i++)
            {
                string trimmed = lines[i].Trim();
                if (trimmed.EndsWith(".png", System.StringComparison.OrdinalIgnoreCase))
                {
                    if (!pages.Contains(trimmed))
                        pages.Add(trimmed);
                }
            }
            return pages;
        }

        private static void ConfigureSpineTexture(string texPath)
        {
            var importer = AssetImporter.GetAtPath(texPath) as TextureImporter;
            if (importer == null) return;

            bool changed = false;
            if (importer.textureType != TextureImporterType.Default)
            {
                importer.textureType = TextureImporterType.Default;
                changed = true;
            }
            if (!importer.alphaIsTransparency)
            {
                importer.alphaIsTransparency = true;
                changed = true;
            }
            if (importer.mipmapEnabled)
            {
                importer.mipmapEnabled = false;
                changed = true;
            }
            if (importer.npotScale != TextureImporterNPOTScale.None)
            {
                importer.npotScale = TextureImporterNPOTScale.None;
                changed = true;
            }
            if (importer.wrapMode != TextureWrapMode.Clamp)
            {
                importer.wrapMode = TextureWrapMode.Clamp;
                changed = true;
            }
            if (importer.textureCompression != TextureImporterCompression.Uncompressed)
            {
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                changed = true;
            }

            if (changed)
            {
                importer.SaveAndReimport();
            }
        }
    }
}
