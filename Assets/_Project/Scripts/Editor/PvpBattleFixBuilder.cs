#if UNITY_EDITOR
using BoomBa.Bomb;
using Spine.Unity;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace BoomBa.Editor
{
    public static class PvpBattleFixBuilder
    {
        private const string BattleScenePath = "Assets/_Project/Scenes/BattleScene.unity";
        private const string BombPrefabPath = "Assets/_Project/Prefabs/Bomb.prefab";
        private const string PetPrefabPath = "Assets/_Project/Prefabs/Pet_Companion.prefab";

        [MenuItem("BoomBa/Vertical Slices/Build PVP_FIX_01 Battle Physics VFX & Map Fixes")]
        public static void BuildPvpFix01()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogError("[PVP_FIX_01] Stop Play Mode before running PvpBattleFixBuilder!");
                return;
            }

            // 1. Center Bomb.prefab Spine visual (y = -0.06f, scale = 1.05f)
            if (AssetDatabase.LoadAssetAtPath<GameObject>(BombPrefabPath) != null)
            {
                var bombRoot = PrefabUtility.LoadPrefabContents(BombPrefabPath);
                var sk = bombRoot.GetComponentInChildren<SkeletonAnimation>(true);
                if (sk != null)
                {
                    sk.transform.localPosition = new Vector3(0f, -0.06f, 0f);
                    sk.transform.localScale = new Vector3(1.05f, 1.05f, 1f);
                }
                PrefabUtility.SaveAsPrefabAsset(bombRoot, BombPrefabPath);
                PrefabUtility.UnloadPrefabContents(bombRoot);
            }

            // 2. Center Pet_Companion.prefab Spine visual (y = -0.10f, scale = 0.95f)
            if (AssetDatabase.LoadAssetAtPath<GameObject>(PetPrefabPath) != null)
            {
                var petRoot = PrefabUtility.LoadPrefabContents(PetPrefabPath);
                var sk = petRoot.GetComponentInChildren<SkeletonAnimation>(true);
                if (sk != null)
                {
                    sk.transform.localPosition = new Vector3(0f, -0.10f, 0f);
                    sk.transform.localScale = new Vector3(0.95f, 0.95f, 1f);
                }
                PrefabUtility.SaveAsPrefabAsset(petRoot, PetPrefabPath);
                PrefabUtility.UnloadPrefabContents(petRoot);
            }

            // 3. Set BombManager.chainDetonateDelay = 0f in BattleScene.unity
            var scene = EditorSceneManager.OpenScene(BattleScenePath, OpenSceneMode.Single);
            var bm = UnityEngine.Object.FindFirstObjectByType<BombManager>();
            if (bm != null)
            {
                bm.chainDetonateDelay = 0f;
                EditorUtility.SetDirty(bm);
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Debug.Log("[PVP_FIX_01] Updated Bomb.prefab, Pet_Companion.prefab & BattleScene BombManager (chainDetonateDelay=0)!");
        }
    }
}
#endif
