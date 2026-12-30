#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using BoomBa.UI;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace BoomBa.Editor
{
    public class BuildFix1StreamingAssetsSync : IPreprocessBuildWithReport
    {
        private const string LobbyScenePath = "Assets/_Project/Scenes/LobbyScene.unity";
        private const string SoundsDir = "Assets/BoomBaAssets/Sounds";

        public int callbackOrder => 0;

        public void OnPreprocessBuild(BuildReport report)
        {
            SyncStreamingAssets(refreshAssetDb: false);
        }

        [MenuItem("BoomBa/Build/Apply Build Fix 01 (Sync StreamingAssets & Audio)")]
        public static void ApplyBuildFix01()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogError("[BUILD_FIX_01] Stop Play Mode before running Apply Build Fix 01!");
                return;
            }

            int syncedCount = SyncStreamingAssets(refreshAssetDb: true);

            // Wire PetFoodPanelController.levelUpClip & CraftPanelController.openChestClip in LobbyScene.unity
            var lobbyScene = EditorSceneManager.OpenScene(LobbyScenePath, OpenSceneMode.Single);
            var petFood = UnityEngine.Object.FindFirstObjectByType<PetFoodPanelController>(FindObjectsInactive.Include);
            var craft = UnityEngine.Object.FindFirstObjectByType<CraftPanelController>(FindObjectsInactive.Include);

            var levelUpClip = AssetDatabase.LoadAssetAtPath<AudioClip>($"{SoundsDir}/levelUp.ogg");
            var openChestClip = AssetDatabase.LoadAssetAtPath<AudioClip>($"{SoundsDir}/open_chest.ogg");

            if (petFood != null)
            {
                petFood.levelUpClip = levelUpClip;
                EditorUtility.SetDirty(petFood);
            }
            if (craft != null)
            {
                craft.openChestClip = openChestClip;
                EditorUtility.SetDirty(craft);
            }

            EditorSceneManager.MarkSceneDirty(lobbyScene);
            EditorSceneManager.SaveScene(lobbyScene, LobbyScenePath);
            AssetDatabase.SaveAssets();

            Debug.Log($"[BUILD_FIX_01] Done! SyncedFiles={syncedCount}, PetFoodClip={petFood?.levelUpClip?.name}, CraftClip={craft?.openChestClip?.name}");
        }

        public static int SyncStreamingAssets(bool refreshAssetDb = true)
        {
            string srcRoot = Path.Combine(Application.dataPath, "BoomBaAssets");
            string dstRoot = Path.Combine(Application.streamingAssetsPath, "BoomBaAssets");

            int count = 0;

            // 1. Sync entire Database/ (including Database/map/map_*.json)
            count += CopyDirClean(
                Path.Combine(srcRoot, "Database"),
                Path.Combine(dstRoot, "Database"));

            // 2. Sync Loading screen images
            count += CopyFileIfExists(
                Path.Combine(srcRoot, "UI_Original", "scene", "background.png"),
                Path.Combine(dstRoot, "UI_Original", "scene", "background.png"));

            count += CopyFileIfExists(
                Path.Combine(srcRoot, "UI_Original", "loginscene", "logo.png"),
                Path.Combine(dstRoot, "UI_Original", "loginscene", "logo.png"));

            count += CopyDirClean(
                Path.Combine(srcRoot, "UI_Original", "loading", "bomb"),
                Path.Combine(dstRoot, "UI_Original", "loading", "bomb"));

            if (refreshAssetDb)
                AssetDatabase.Refresh();

            Debug.Log($"[BUILD_FIX_01] SyncStreamingAssets complete: {count} files synced to Assets/StreamingAssets/BoomBaAssets/");
            return count;
        }

        [MenuItem("BoomBa/Build/Build Standalone Linux64 Verification")]
        public static void BuildStandaloneLinux64Verification()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogError("[BUILD_FIX_01] Stop Play Mode before building!");
                return;
            }

            SyncStreamingAssets(refreshAssetDb: true);

            var scenes = new List<string>();
            foreach (var s in EditorBuildSettings.scenes)
            {
                if (s != null && s.enabled && !string.IsNullOrEmpty(s.path))
                    scenes.Add(s.path);
            }
            if (scenes.Count == 0)
            {
                scenes.Add("Assets/_Project/Scenes/LoginScene.unity");
                scenes.Add("Assets/_Project/Scenes/LobbyScene.unity");
                scenes.Add("Assets/_Project/Scenes/BattleScene.unity");
            }

            string outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Builds", "Linux"));
            Directory.CreateDirectory(outDir);
            string exePath = Path.Combine(outDir, "BoomBa.x86_64");

            var opts = new BuildPlayerOptions
            {
                scenes = scenes.ToArray(),
                locationPathName = exePath,
                target = BuildTarget.StandaloneLinux64,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(opts);
            BuildSummary summary = report.summary;

            string mapTxtOut = Path.Combine(outDir, "BoomBa_Data", "StreamingAssets", "BoomBaAssets", "Database", "map.txt");
            bool mapTxtExists = File.Exists(mapTxtOut);
            int dbCountOut = 0;
            string dbOutDir = Path.Combine(outDir, "BoomBa_Data", "StreamingAssets", "BoomBaAssets", "Database");
            if (Directory.Exists(dbOutDir))
                dbCountOut = Directory.GetFiles(dbOutDir, "*", SearchOption.AllDirectories).Length;

            Debug.Log($"[BUILD_FIX_01] StandaloneLinux64 Build result={summary.result}, errors={summary.totalErrors}, warnings={summary.totalWarnings}, size={summary.totalSize / (1024f * 1024f):F2} MB, mapTxtExists={mapTxtExists}, dbFilesInBuild={dbCountOut}");
        }

        private static int CopyDirClean(string srcDir, string dstDir)
        {
            if (!Directory.Exists(srcDir))
            {
                Debug.LogWarning($"[BUILD_FIX_01] Missing source dir: {srcDir}");
                return 0;
            }
            Directory.CreateDirectory(dstDir);

            int count = 0;
            foreach (string file in Directory.GetFiles(srcDir, "*", SearchOption.AllDirectories))
            {
                if (file.EndsWith(".meta", StringComparison.OrdinalIgnoreCase)) continue;
                string rel = file.Substring(srcDir.Length).TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                string dstFile = Path.Combine(dstDir, rel);
                string dstSub = Path.GetDirectoryName(dstFile);
                if (!string.IsNullOrEmpty(dstSub)) Directory.CreateDirectory(dstSub);
                File.Copy(file, dstFile, true);
                count++;
            }
            return count;
        }

        private static int CopyFileIfExists(string srcFile, string dstFile)
        {
            if (!File.Exists(srcFile))
            {
                Debug.LogWarning($"[BUILD_FIX_01] Missing source file: {srcFile}");
                return 0;
            }
            string dstDir = Path.GetDirectoryName(dstFile);
            if (!string.IsNullOrEmpty(dstDir)) Directory.CreateDirectory(dstDir);
            File.Copy(srcFile, dstFile, true);
            return 1;
        }
    }
}
#endif
