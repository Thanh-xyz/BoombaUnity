using BoomBa.AI;
using BoomBa.Core;
using BoomBa.Player;
using Spine.Unity;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace BoomBa.Editor
{
    public static class SpinePrefabUpgrader
    {
        private const string PlayerPrefabPath = "Assets/_Project/Prefabs/Player_TiLun.prefab";
        private const string BotPrefabPath = "Assets/_Project/Prefabs/Bot_TrauTre.prefab";
        private const string BombPrefabPath = "Assets/_Project/Prefabs/Bomb.prefab";
        private const string PetPrefabPath = "Assets/_Project/Prefabs/Pet_Companion.prefab";
        private const string BattleScenePath = "Assets/_Project/Scenes/BattleScene.unity";

        private const string Player1SkelPath = "Assets/BoomBaAssets/Spine/hero/1/Player1_SkeletonData.asset";
        private const string Player2SkelPath = "Assets/BoomBaAssets/Spine/hero/2/Player2_SkeletonData.asset";
        private const string Pet1SkelPath = "Assets/BoomBaAssets/Spine/pet/1/Pet1_SkeletonData.asset";
        private const string Boom1SkelPath = "Assets/BoomBaAssets/Spine/bomb/1/Boom1_SkeletonData.asset";

        [MenuItem("BoomBa/Spine/Upgrade Prefabs & BattleScene to Spine")]
        public static void UpgradeAll()
        {
            var player1Skel = AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>(Player1SkelPath);
            var player2Skel = AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>(Player2SkelPath);
            var pet1Skel = AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>(Pet1SkelPath);
            var boom1Skel = AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>(Boom1SkelPath);

            if (player1Skel == null || player2Skel == null || pet1Skel == null || boom1Skel == null)
            {
                Debug.LogError("[SpineUpgrader] Missing one or more SkeletonDataAssets! Run 'Generate Atlas & SkeletonData Assets' first.");
                return;
            }

            UpgradeCharacterPrefab(PlayerPrefabPath, player1Skel, isPlayer: true);
            UpgradeCharacterPrefab(BotPrefabPath, player2Skel, isPlayer: false);
            UpgradeBombPrefab(BombPrefabPath, boom1Skel);
            GameObject petPrefab = CreateOrUpdatePetPrefab(PetPrefabPath, pet1Skel);

            UpdateBattleScene(petPrefab);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[SpineUpgrader] Successfully upgraded Player_TiLun, Bot_TrauTre, Bomb, Pet_Companion, and BattleScene to Spine 3.4!");
        }

        private static void UpgradeCharacterPrefab(string prefabPath, SkeletonDataAsset skelData, bool isPlayer)
        {
            GameObject root = PrefabUtility.LoadPrefabContents(prefabPath);
            if (root == null)
            {
                Debug.LogError($"[SpineUpgrader] Could not load prefab: {prefabPath}");
                return;
            }

            try
            {
                // Remove old static/rig visuals (keep Shadow if present)
                for (int i = root.transform.childCount - 1; i >= 0; i--)
                {
                    Transform child = root.transform.GetChild(i);
                    if (child.name == "Shadow") continue;
                    Object.DestroyImmediate(child.gameObject);
                }

                // Remove old rig/visual animator components
                var oldRig = root.GetComponent<CharacterRigAnimator>();
                if (oldRig != null) Object.DestroyImmediate(oldRig);
                var oldVis = root.GetComponent<CharacterVisualAnimator>();
                if (oldVis != null) Object.DestroyImmediate(oldVis);
                var oldRootSr = root.GetComponent<SpriteRenderer>();
                if (oldRootSr != null) Object.DestroyImmediate(oldRootSr);

                // Ensure SortingGroup + YSortRenderer on root
                var sg = root.GetComponent<SortingGroup>();
                if (sg == null) sg = root.AddComponent<SortingGroup>();
                sg.sortingLayerName = "Characters";
                sg.sortingOrder = 0;

                var ySort = root.GetComponent<YSortRenderer>();
                if (ySort == null) ySort = root.AddComponent<YSortRenderer>();
                ySort.targetSortingGroup = sg;
                ySort.targetRenderer = null;
                ySort.referenceTransform = root.transform;
                ySort.orderOffset = 5;

                // Create SpineVisual child
                GameObject spineGo = new GameObject("SpineVisual");
                spineGo.transform.SetParent(root.transform, false);
                spineGo.transform.localPosition = new Vector3(0f, -0.35f, 0f);
                spineGo.transform.localScale = new Vector3(1.15f, 1.15f, 1f);

                var skelAnim = spineGo.AddComponent<SkeletonAnimation>();
                skelAnim.skeletonDataAsset = skelData;
                skelAnim.pmaVertexColors = false;
                skelAnim.loop = true;
                skelAnim.Initialize(true);
                skelAnim.AnimationName = "Idle_Down";

                var mr = spineGo.GetComponent<MeshRenderer>();
                if (mr != null)
                {
                    mr.sortingLayerName = "Characters";
                    mr.sortingOrder = 1;
                }

                // Add & wire SpineCharacterController
                var spineCtrl = root.GetComponent<SpineCharacterController>();
                if (spineCtrl == null) spineCtrl = root.AddComponent<SpineCharacterController>();
                spineCtrl.skeletonAnimation = skelAnim;
                spineCtrl.visualRoot = spineGo.transform;
                spineCtrl.sortingLayerName = "Characters";
                spineCtrl.baseVisualYOffset = -0.35f;

                // Wire UnitStats
                var stats = root.GetComponent<UnitStats>();
                if (stats != null)
                {
                    stats.spineAnimator = spineCtrl;
                    stats.visualRenderer = null;
                    stats.rigRenderers = null;
                    stats.ySortRenderer = ySort;
                }

                // Wire PlayerController or BotController
                if (isPlayer)
                {
                    var pc = root.GetComponent<PlayerController>();
                    if (pc != null)
                    {
                        pc.spineAnimator = spineCtrl;
                        pc.rigAnimator = null;
                        pc.visualAnimator = null;
                    }
                }
                else
                {
                    var bc = root.GetComponent<BotController>();
                    if (bc != null)
                    {
                        bc.spineAnimator = spineCtrl;
                        bc.visualAnimator = null;
                    }
                }

                PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
                Debug.Log($"[SpineUpgrader] Upgraded character prefab: {prefabPath} -> {skelData.name}");
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        private static void UpgradeBombPrefab(string prefabPath, SkeletonDataAsset boomSkel)
        {
            GameObject root = PrefabUtility.LoadPrefabContents(prefabPath);
            if (root == null)
            {
                Debug.LogError($"[SpineUpgrader] Could not load bomb prefab: {prefabPath}");
                return;
            }

            try
            {
                // Clear existing children
                for (int i = root.transform.childCount - 1; i >= 0; i--)
                {
                    Object.DestroyImmediate(root.transform.GetChild(i).gameObject);
                }

                // Remove old SpriteRenderer on root
                var oldSr = root.GetComponent<SpriteRenderer>();
                if (oldSr != null) Object.DestroyImmediate(oldSr);

                root.transform.localScale = Vector3.one;

                // Add SpineVisual child
                GameObject spineGo = new GameObject("SpineVisual");
                spineGo.transform.SetParent(root.transform, false);
                spineGo.transform.localPosition = new Vector3(0f, -0.32f, 0f);
                spineGo.transform.localScale = new Vector3(1.35f, 1.35f, 1f);

                var skelAnim = spineGo.AddComponent<SkeletonAnimation>();
                skelAnim.skeletonDataAsset = boomSkel;
                skelAnim.pmaVertexColors = false;
                skelAnim.loop = true;
                skelAnim.Initialize(true);
                skelAnim.AnimationName = "Idle";

                var mr = spineGo.GetComponent<MeshRenderer>();
                if (mr != null)
                {
                    mr.sortingLayerName = "Bombs";
                    mr.sortingOrder = 0;
                }

                var ySort = root.GetComponent<YSortRenderer>();
                if (ySort == null) ySort = root.AddComponent<YSortRenderer>();
                ySort.targetSortingGroup = null;
                ySort.targetRenderer = null;
                ySort.genericRenderer = mr;
                ySort.referenceTransform = root.transform;

                PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
                Debug.Log($"[SpineUpgrader] Upgraded bomb prefab: {prefabPath} -> {boomSkel.name}");
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        private static GameObject CreateOrUpdatePetPrefab(string prefabPath, SkeletonDataAsset petSkel)
        {
            GameObject root = new GameObject("Pet_Companion");

            var sg = root.AddComponent<SortingGroup>();
            sg.sortingLayerName = "Characters";
            sg.sortingOrder = 0;

            var ySort = root.AddComponent<YSortRenderer>();
            ySort.targetSortingGroup = sg;
            ySort.referenceTransform = root.transform;
            ySort.orderOffset = 3;

            GameObject spineGo = new GameObject("SpineVisual");
            spineGo.transform.SetParent(root.transform, false);
            spineGo.transform.localPosition = new Vector3(0f, -0.30f, 0f);
            spineGo.transform.localScale = new Vector3(0.72f, 0.72f, 1f);

            var skelAnim = spineGo.AddComponent<SkeletonAnimation>();
            skelAnim.skeletonDataAsset = petSkel;
            skelAnim.pmaVertexColors = false;
            skelAnim.loop = true;
            skelAnim.Initialize(true);
            skelAnim.AnimationName = "Idle_Down";

            var mr = spineGo.GetComponent<MeshRenderer>();
            if (mr != null)
            {
                mr.sortingLayerName = "Characters";
                mr.sortingOrder = 1;
            }

            var follower = root.AddComponent<PetFollower>();
            follower.skeletonAnimation = skelAnim;
            follower.sortingLayerName = "Characters";

            GameObject saved = PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
            Object.DestroyImmediate(root);
            Debug.Log($"[SpineUpgrader] Created/Updated pet prefab: {prefabPath} -> {petSkel.name}");
            return saved;
        }

        private static void UpdateBattleScene(GameObject petPrefab)
        {
            var scene = EditorSceneManager.OpenScene(BattleScenePath, OpenSceneMode.Single);

            // Find Player in BattleScene
            var player = Object.FindFirstObjectByType<PlayerController>();

            // Find or instantiate Pet_Companion
            var existingPet = Object.FindFirstObjectByType<PetFollower>();
            GameObject petObj;
            if (existingPet != null)
            {
                petObj = existingPet.gameObject;
            }
            else
            {
                petObj = (GameObject)PrefabUtility.InstantiatePrefab(petPrefab, scene);
                petObj.name = "Pet_Companion";
            }

            var follower = petObj.GetComponent<PetFollower>();
            if (player != null && follower != null)
            {
                follower.target = player.transform;
                petObj.transform.position = player.transform.position + new Vector3(-0.7f, -0.15f, 0f);
                EditorUtility.SetDirty(follower);
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, BattleScenePath);
            Debug.Log($"[SpineUpgrader] Updated and saved BattleScene with Pet_Companion linked to {(player != null ? player.name : "null")}");
        }
    }
}
