#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using BoomBa.Data;
using BoomBa.Grid;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace BoomBa.Editor
{
    public static class AuditFix2Builder
    {
        private const string DataDir = "Assets/_Project/Data";
        private const string ItemsSheetPath = "Assets/BoomBaAssets/Items/img01.png";
        private const string BattleScenePath = "Assets/_Project/Scenes/BattleScene.unity";

        [MenuItem("BoomBa/Audit/Apply Audit Fix 02")]
        public static void ApplyAuditFix02()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogError("[AUDIT_FIX_02] Stop Play Mode before running AuditFix2Builder!");
                return;
            }

            // 1. Load sub-sprites from img01.png
            var subSprites = new Dictionary<string, Sprite>(StringComparer.OrdinalIgnoreCase);
            UnityEngine.Object[] allObjs = AssetDatabase.LoadAllAssetsAtPath(ItemsSheetPath);
            for (int i = 0; i < allObjs.Length; i++)
            {
                if (allObjs[i] is Sprite sp)
                    subSprites[sp.name] = sp;
            }

            // 2. Ensure 3 missing PowerUpData assets exist
            EnsurePowerUpAsset("PowerUp_PushBomb", PowerUpType.PushBomb, "Đẩy bom", 1f, subSprites, "Item_9_PushBomb");
            EnsurePowerUpAsset("PowerUp_Gloves", PowerUpType.Gloves, "Găng tay", 1f, subSprites, "Item_5_Gloves");
            EnsurePowerUpAsset("PowerUp_Superman", PowerUpType.Superman, "Siêu nhân", 6f, subSprites, "Item_13_Superman");
            AssetDatabase.SaveAssets();

            // 3. Collect all 11 PowerUpData assets in Assets/_Project/Data/
            string[] guids = AssetDatabase.FindAssets("t:PowerUpData", new[] { DataDir });
            var list = new List<PowerUpData>();
            foreach (string g in guids)
            {
                var p = AssetDatabase.LoadAssetAtPath<PowerUpData>(AssetDatabase.GUIDToAssetPath(g));
                if (p != null) list.Add(p);
            }
            list.Sort((a, b) => a.type.CompareTo(b.type));

            // 4. Wire into GridManager.powerUpTable in BattleScene.unity
            var scene = EditorSceneManager.OpenScene(BattleScenePath, OpenSceneMode.Single);
            var grid = UnityEngine.Object.FindFirstObjectByType<GridManager>(FindObjectsInactive.Include);
            if (grid == null)
            {
                Debug.LogError("[AUDIT_FIX_02] GridManager not found in BattleScene.unity!");
                return;
            }

            grid.powerUpTable = list.ToArray();
            EditorUtility.SetDirty(grid);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, BattleScenePath);
            AssetDatabase.SaveAssets();

            Debug.Log($"[AUDIT_FIX_02] Done! SubSprites={subSprites.Count}, PowerUpTableCount={list.Count} wired to GridManager in BattleScene.unity.");
        }

        private static PowerUpData EnsurePowerUpAsset(
            string assetName, PowerUpType type, string displayName, float amount,
            Dictionary<string, Sprite> spriteMap, string spriteKey)
        {
            string path = $"{DataDir}/{assetName}.asset";
            var asset = AssetDatabase.LoadAssetAtPath<PowerUpData>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<PowerUpData>();
                AssetDatabase.CreateAsset(asset, path);
            }

            asset.type = type;
            asset.displayName = displayName;
            asset.amount = amount;
            if (spriteMap.TryGetValue(spriteKey, out var sp) && sp != null)
                asset.iconSprite = sp;
            else
                Debug.LogWarning($"[AUDIT_FIX_02] Sub-sprite '{spriteKey}' not found in {ItemsSheetPath}");

            EditorUtility.SetDirty(asset);
            return asset;
        }
    }
}
#endif
