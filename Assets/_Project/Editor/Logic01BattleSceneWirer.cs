#if UNITY_EDITOR
using System.IO;
using BoomBa.Bomb;
using BoomBa.Data;
using BoomBa.Monster;
using BoomBa.Player;
using Spine.Unity;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace BoomBa.Editor
{
    public static class Logic01BattleSceneWirer
    {
        private const string BattleScenePath = "Assets/_Project/Scenes/BattleScene.unity";
        private const string CatalogPath = "Assets/BoomBaAssets/FullEquipRosterCatalog.asset";
        private const string SpineMonsterRoot = "Assets/BoomBaAssets/Spine/monster";

        [MenuItem("BoomBa/LOGIC_01/Wire FullRoster & 28 Monsters in BattleScene")]
        public static void WireBattleScene()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<FullEquipRosterCatalog>(CatalogPath);
            var scene = EditorSceneManager.OpenScene(BattleScenePath, OpenSceneMode.Single);

            int wiredHeroes = 0;
            foreach (var hsc in Object.FindObjectsByType<HeroSkillController>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                hsc.fullRosterCatalog = catalog;
                EditorUtility.SetDirty(hsc);
                wiredHeroes++;
            }

            var bm = Object.FindFirstObjectByType<BombManager>();
            if (bm != null)
            {
                bm.fullRosterCatalog = catalog;
                EditorUtility.SetDirty(bm);
            }

            int wiredMonsters = 0;
            var spawner = Object.FindFirstObjectByType<MonsterSpawner>();
            if (spawner != null)
            {
                var arr = new SkeletonDataAsset[28];
                for (int id = 1; id <= 28; id++)
                {
                    string dir = $"{SpineMonsterRoot}/{id}";
                    if (!Directory.Exists(dir)) continue;
                    var files = Directory.GetFiles(dir, "*_SkeletonData.asset");
                    if (files.Length > 0)
                    {
                        arr[id - 1] = AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>(files[0].Replace("\\", "/"));
                        if (arr[id - 1] != null) wiredMonsters++;
                    }
                }
                spawner.monsterSkeletons = arr;
                EditorUtility.SetDirty(spawner);
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, BattleScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log($"[LOGIC_01] Wired FullEquipRosterCatalog to {wiredHeroes} HeroSkillController(s) + BombManager={bm != null}, and {wiredMonsters}/28 Monsters on MonsterSpawner!");
        }
    }
}
#endif
