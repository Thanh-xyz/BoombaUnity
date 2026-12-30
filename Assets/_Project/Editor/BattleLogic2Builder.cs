#if UNITY_EDITOR
using BoomBa.Data;
using BoomBa.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace BoomBa.Editor
{
    public static class BattleLogic2Builder
    {
        private const string PetsFolder = "Assets/_Project/Data/Pets";
        private const string PlayerPrefabPath = "Assets/_Project/Prefabs/Player_TiLun.prefab";
        private const string BotPrefabPath = "Assets/_Project/Prefabs/Bot_TrauTre.prefab";
        private const string BattleScenePath = "Assets/_Project/Scenes/BattleScene.unity";

        [MenuItem("BoomBa/Fix/Apply Battle Logic 02")]
        public static void ApplyBattleLogic02()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogError("[BATTLE_LOGIC_02] Stop Play Mode before running BattleLogic2Builder!");
                return;
            }

            // 1. Update isBike on all Pet_*.asset according to authentic pet.txt lstBike {6,7,8,10,11}
            int updatedPets = 0;
            string[] guids = AssetDatabase.FindAssets("t:PetData", new[] { PetsFolder });
            for (int i = 0; i < guids.Length; i++)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[i]);
                var pet = AssetDatabase.LoadAssetAtPath<PetData>(path);
                if (pet == null) continue;
                bool expectedBike = PetFollower.IsBaseBikePetId(pet.id);
                if (pet.isBike != expectedBike)
                {
                    pet.isBike = expectedBike;
                    EditorUtility.SetDirty(pet);
                    updatedPets++;
                }
            }

            // 2. Set CircleCollider2D.radius = 0.28f on Player & Bot prefabs
            SetPrefabColliderRadius(PlayerPrefabPath, 0.28f);
            SetPrefabColliderRadius(BotPrefabPath, 0.28f);

            // 3. Set CircleCollider2D.radius = 0.28f on Player & Bot inside BattleScene.unity
            var scene = EditorSceneManager.OpenScene(BattleScenePath, OpenSceneMode.Single);
            foreach (var p in UnityEngine.Object.FindObjectsByType<PlayerController>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                var col = p.GetComponent<CircleCollider2D>();
                if (col != null) { col.radius = 0.28f; EditorUtility.SetDirty(col); }
                p.cornerSlideThreshold = 0.45f;
                EditorUtility.SetDirty(p);
            }
            foreach (var b in UnityEngine.Object.FindObjectsByType<BoomBa.AI.BotController>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                var col = b.GetComponent<CircleCollider2D>();
                if (col != null) { col.radius = 0.28f; EditorUtility.SetDirty(col); }
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, BattleScenePath);
            AssetDatabase.SaveAssets();

            Debug.Log($"[BATTLE_LOGIC_02] Applied! Updated {updatedPets} PetData isBike flags, set Player/Bot collider radius=0.28f, saved BattleScene.unity.");
        }

        private static void SetPrefabColliderRadius(string prefabPath, float radius)
        {
            if (AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath) == null) return;
            var root = PrefabUtility.LoadPrefabContents(prefabPath);
            var col = root.GetComponent<CircleCollider2D>();
            if (col != null) col.radius = radius;
            PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
            PrefabUtility.UnloadPrefabContents(root);
        }
    }
}
#endif
