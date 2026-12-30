#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using BoomBa.Core;
using BoomBa.Data;
using BoomBa.UI;
using Spine.Unity;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace BoomBa.Editor
{
    public static class AuditFix1Builder
    {
        private const string SrcBombRoot = "/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/spine/bomb";
        private const string DstBombRoot = "Assets/BoomBaAssets/Spine/bomb";
        private const string RosterCatalogPath = "Assets/BoomBaAssets/FullEquipRosterCatalog.asset";
        private const string SoundsDir = "Assets/BoomBaAssets/Sounds";
        private const string LobbyScenePath = "Assets/_Project/Scenes/LobbyScene.unity";
        private const string BattleScenePath = "Assets/_Project/Scenes/BattleScene.unity";

        [MenuItem("BoomBa/Audit/Apply Audit Fix 01")]
        public static void ApplyAuditFix01()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogError("[AUDIT_FIX_01] Stop Play Mode before running AuditFix1Builder!");
                return;
            }

            // 1. Import & build Boom53 and Boom54 (3.6.36 -> 3.4.02, deform -> ffd, URP 2D Sprite-Unlit-Default)
            int[] missingIds = { 53, 54 };
            foreach (int id in missingIds)
            {
                string srcDir = Path.Combine(SrcBombRoot, id.ToString());
                string dstDir = Path.Combine(Application.dataPath, "BoomBaAssets/Spine/bomb", id.ToString());
                if (!Directory.Exists(srcDir))
                {
                    Debug.LogError($"[AUDIT_FIX_01] Missing source bomb dir: {srcDir}");
                    continue;
                }
                Directory.CreateDirectory(dstDir);

                foreach (string file in Directory.GetFiles(srcDir))
                {
                    string name = Path.GetFileName(file);
                    if (name.EndsWith(".meta", StringComparison.OrdinalIgnoreCase) ||
                        name.EndsWith(".asset", StringComparison.OrdinalIgnoreCase) ||
                        name.EndsWith(".mat", StringComparison.OrdinalIgnoreCase))
                        continue;

                    if (name.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
                    {
                        File.Copy(file, Path.Combine(dstDir, name), true);
                    }
                    else if (name.EndsWith(".atlas.atlas", StringComparison.OrdinalIgnoreCase))
                    {
                        string outName = name.Substring(0, name.Length - ".atlas.atlas".Length) + ".atlas.txt";
                        File.Copy(file, Path.Combine(dstDir, outName), true);
                    }
                    else if (name.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
                    {
                        string json = File.ReadAllText(file);
                        json = Regex.Replace(json, @"""spine""\s*:\s*""[^""]+""", "\"spine\":\"3.4.02\"");
                        json = json.Replace("\"deform\"", "\"ffd\"");
                        File.WriteAllText(Path.Combine(dstDir, name), json);
                    }
                }
            }

            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

            Shader shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
            if (shader == null) shader = Shader.Find("Sprites/Default");

            var builtBombs = new Dictionary<int, SkeletonDataAsset>();
            foreach (int id in missingIds)
            {
                string assetDir = $"{DstBombRoot}/{id}";
                var skel = BuildSpineAssetInFolder(assetDir, shader);
                if (skel != null)
                {
                    var sd = skel.GetSkeletonData(true);
                    if (sd != null)
                    {
                        builtBombs[id] = skel;
                    }
                    else
                    {
                        Debug.LogError($"[AUDIT_FIX_01] SkeletonData parse failed for Boom{id} at {assetDir}");
                    }
                }
            }

            // Upsert Boom53 & Boom54 into FullEquipRosterCatalog.bombSpines
            var catalog = AssetDatabase.LoadAssetAtPath<FullEquipRosterCatalog>(RosterCatalogPath);
            int totalBombSpines = 0;
            if (catalog != null)
            {
                foreach (var kv in builtBombs)
                {
                    int idx = catalog.bombSpines.FindIndex(e => e.id == kv.Key);
                    var entry = new FullEquipRosterCatalog.SpineEntry { id = kv.Key, skeleton = kv.Value };
                    if (idx >= 0) catalog.bombSpines[idx] = entry;
                    else catalog.bombSpines.Add(entry);
                }
                catalog.bombSpines.Sort((a, b) => a.id.CompareTo(b.id));
                totalBombSpines = catalog.bombSpines.Count;
                EditorUtility.SetDirty(catalog);
            }
            else
            {
                Debug.LogError($"[AUDIT_FIX_01] Missing {RosterCatalogPath}");
            }

            // 2. Update all BombData assets in Assets/_Project/Data/ with fuseTime < 2.9f -> 3.0f
            int updatedBombDataCount = 0;
            string[] bombDataGuids = AssetDatabase.FindAssets("t:BombData", new[] { "Assets/_Project/Data" });
            foreach (string guid in bombDataGuids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var bd = AssetDatabase.LoadAssetAtPath<BombData>(path);
                if (bd != null && bd.fuseTime < 2.9f)
                {
                    bd.fuseTime = 3.0f;
                    EditorUtility.SetDirty(bd);
                    updatedBombDataCount++;
                }
            }

            AssetDatabase.SaveAssets();

            // 3. Wire authentic AudioClips in LobbyScene.unity
            var lobbyScene = EditorSceneManager.OpenScene(LobbyScenePath, OpenSceneMode.Single);
            var luckySpin = UnityEngine.Object.FindFirstObjectByType<LuckySpinPanelController>(FindObjectsInactive.Include);
            if (luckySpin != null)
            {
                luckySpin.spinClip = LoadClip("sm_spinning.ogg");
                luckySpin.resultClip = LoadClip("sm_result.ogg");
                EditorUtility.SetDirty(luckySpin);
            }

            var slotMachine = UnityEngine.Object.FindFirstObjectByType<SlotMachinePanelController>(FindObjectsInactive.Include);
            if (slotMachine != null)
            {
                slotMachine.betClip = LoadClip("sm_bet.ogg");
                slotMachine.spinClip = LoadClip("sm_spinning.ogg");
                slotMachine.resultClip = LoadClip("sm_result.ogg");
                slotMachine.cashoutClip = LoadClip("sm_cashout.ogg");
                slotMachine.stopReelClip = LoadClip("button_click.ogg");
                EditorUtility.SetDirty(slotMachine);
            }

            var upgradePanel = UnityEngine.Object.FindFirstObjectByType<UpgradePanelController>(FindObjectsInactive.Include);
            if (upgradePanel != null)
            {
                upgradePanel.levelUpClip = LoadClip("levelUp.ogg");
                EditorUtility.SetDirty(upgradePanel);
            }

            var luckyBox = UnityEngine.Object.FindFirstObjectByType<LuckyBoxPanelController>(FindObjectsInactive.Include);
            if (luckyBox != null)
            {
                luckyBox.openChestClip = LoadClip("open_chest.ogg");
                EditorUtility.SetDirty(luckyBox);
            }

            EditorSceneManager.MarkSceneDirty(lobbyScene);
            EditorSceneManager.SaveScene(lobbyScene, LobbyScenePath);

            // 4. Wire authentic AudioClips (including 9 new clips) in BattleScene.unity
            var battleScene = EditorSceneManager.OpenScene(BattleScenePath, OpenSceneMode.Single);
            var audioMgr = UnityEngine.Object.FindFirstObjectByType<AudioManager>(FindObjectsInactive.Include);
            if (audioMgr != null)
            {
                audioMgr.alertClip = LoadClip("alert.ogg");
                audioMgr.openChestClip = LoadClip("open_chest.ogg");
                audioMgr.levelUpClip = LoadClip("levelUp.ogg");
                audioMgr.bombInvisibleClip = LoadClip("bombInvisible.ogg");
                audioMgr.antiRadarClip = LoadClip("anti_rada.ogg");
                audioMgr.stealShieldClip = LoadClip("steal_shield.ogg");
                audioMgr.crabAttackClip = LoadClip("crab_attack.ogg");
                audioMgr.popsicleBreakerClip = LoadClip("popsicle_breaker.ogg");
                audioMgr.lensClip = LoadClip("lens.ogg");
                EditorUtility.SetDirty(audioMgr);
            }
            else
            {
                Debug.LogError("[AUDIT_FIX_01] AudioManager not found in BattleScene.unity!");
            }

            EditorSceneManager.MarkSceneDirty(battleScene);
            EditorSceneManager.SaveScene(battleScene, BattleScenePath);
            AssetDatabase.SaveAssets();

            Debug.Log($"[AUDIT_FIX_01] Done! BuiltBombs={builtBombs.Count}/2, TotalCatalogBombSpines={totalBombSpines}, UpdatedBombData={updatedBombDataCount}, LobbyAudio={(luckySpin != null && slotMachine != null && upgradePanel != null && luckyBox != null ? "OK" : "PARTIAL")}, BattleAudio={(audioMgr != null ? "OK" : "NULL")}");
        }

        private static AudioClip LoadClip(string fileName)
        {
            string path = $"{SoundsDir}/{fileName}";
            var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
            if (clip == null) Debug.LogWarning($"[AUDIT_FIX_01] AudioClip not found: {path}");
            return clip;
        }

        private static SkeletonDataAsset BuildSpineAssetInFolder(string assetDir, Shader shader)
        {
            string[] atlasGuids = AssetDatabase.FindAssets("t:TextAsset", new[] { assetDir });
            string atlasTxtPath = null;
            foreach (string g in atlasGuids)
            {
                string p = AssetDatabase.GUIDToAssetPath(g);
                if (p.EndsWith(".atlas.txt", StringComparison.OrdinalIgnoreCase)) { atlasTxtPath = p; break; }
            }
            if (string.IsNullOrEmpty(atlasTxtPath))
            {
                Debug.LogError($"[AUDIT_FIX_01] Missing .atlas.txt in {assetDir}");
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
                    Debug.LogError($"[AUDIT_FIX_01] Missing texture {texPath}");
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
                Debug.LogError($"[AUDIT_FIX_01] Missing .json in {assetDir}");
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
            skelAsset.defaultMix = 0f;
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
                if (t.EndsWith(".png", StringComparison.OrdinalIgnoreCase) && !pages.Contains(t))
                    pages.Add(t);
            }
            return pages;
        }
    }
}
#endif
