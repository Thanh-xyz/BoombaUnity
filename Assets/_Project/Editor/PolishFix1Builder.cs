using System;
using System.Collections.Generic;
using System.IO;
using BoomBa.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace BoomBa.Editor
{
    public static class PolishFix1Builder
    {
        private const string ConsumeDir = "Assets/BoomBaAssets/UI_Original/consume";
        private const string LobbyScenePath = "Assets/_Project/Scenes/LobbyScene.unity";

        [MenuItem("BoomBa/Fix/Apply Polish Fix 01")]
        public static void Apply()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogError("[PolishFix1Builder] Stop Play Mode before running Apply Polish Fix 01.");
                return;
            }

            if (!Directory.Exists(ConsumeDir))
            {
                Debug.LogError($"[PolishFix1Builder] Missing directory: {ConsumeDir}");
                return;
            }

            string[] files = Directory.GetFiles(ConsumeDir, "consume_*.png", SearchOption.TopDirectoryOnly);
            var sprites = new List<Sprite>(files.Length);
            for (int i = 0; i < files.Length; i++)
            {
                string assetPath = files[i].Replace('\\', '/');
                var sp = AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
                if (sp != null)
                    sprites.Add(sp);
            }

            sprites.Sort((a, b) => string.Compare(a.name, b.name, StringComparison.Ordinal));

            var scene = EditorSceneManager.OpenScene(LobbyScenePath, OpenSceneMode.Single);
            var shop = UnityEngine.Object.FindFirstObjectByType<ShopAndSellPanelController>(FindObjectsInactive.Include);
            if (shop == null)
            {
                Debug.LogError("[PolishFix1Builder] ShopAndSellPanelController not found in LobbyScene.unity.");
                return;
            }

            shop.consumeIconSprites = sprites.ToArray();
            EditorUtility.SetDirty(shop);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);

            Debug.Log($"[PolishFix1Builder] Wired {sprites.Count} consume_*.png sprites to ShopAndSellPanelController in LobbyScene.unity.");
        }
    }
}
