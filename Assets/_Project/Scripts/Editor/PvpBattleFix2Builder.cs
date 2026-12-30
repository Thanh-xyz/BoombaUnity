#if UNITY_EDITOR
using Spine.Unity;
using UnityEditor;
using UnityEngine;

namespace BoomBa.Editor
{
    public static class PvpBattleFix2Builder
    {
        private const string BombPrefabPath = "Assets/_Project/Prefabs/Bomb.prefab";
        private const string PetPrefabPath = "Assets/_Project/Prefabs/Pet_Companion.prefab";

        [MenuItem("BoomBa/Vertical Slices/Build PVP_FIX_02 Authentic Pet Bomb & No Ice Slide")]
        public static void BuildPvpFix02()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogError("[PVP_FIX_02] Stop Play Mode before running PvpBattleFix2Builder!");
                return;
            }

            // 1. Bomb.prefab: SpineVisual pos=(0, -0.32, 0), scale=(1.65, 1.65, 1)
            if (AssetDatabase.LoadAssetAtPath<GameObject>(BombPrefabPath) != null)
            {
                var bombRoot = PrefabUtility.LoadPrefabContents(BombPrefabPath);
                var sk = bombRoot.GetComponentInChildren<SkeletonAnimation>(true);
                if (sk != null)
                {
                    sk.transform.localPosition = new Vector3(0f, -0.32f, 0f);
                    sk.transform.localScale = new Vector3(1.65f, 1.65f, 1f);
                    sk.pmaVertexColors = false;
                }
                PrefabUtility.SaveAsPrefabAsset(bombRoot, BombPrefabPath);
                PrefabUtility.UnloadPrefabContents(bombRoot);
            }

            // 2. Pet_Companion.prefab: SpineVisual pos=(0, -0.10, 0), scale=(1.15, 1.15, 1)
            if (AssetDatabase.LoadAssetAtPath<GameObject>(PetPrefabPath) != null)
            {
                var petRoot = PrefabUtility.LoadPrefabContents(PetPrefabPath);
                var sk = petRoot.GetComponentInChildren<SkeletonAnimation>(true);
                if (sk != null)
                {
                    sk.transform.localPosition = new Vector3(0f, -0.10f, 0f);
                    sk.transform.localScale = new Vector3(1.15f, 1.15f, 1f);
                    sk.pmaVertexColors = false;
                }
                PrefabUtility.SaveAsPrefabAsset(petRoot, PetPrefabPath);
                PrefabUtility.UnloadPrefabContents(petRoot);
            }

            AssetDatabase.SaveAssets();
            Debug.Log("[PVP_FIX_02] Updated Bomb.prefab (1.65x, y=-0.32) & Pet_Companion.prefab (1.15x, y=-0.10)!");
        }
    }
}
#endif
