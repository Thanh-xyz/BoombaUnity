#if UNITY_EDITOR
using System.Collections.Generic;
using BoomBa.Monster;
using BoomBa.UI;
using Spine.Unity;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.Editor
{
    public static class P05SceneSetupTool
    {
        private const string BattleScenePath = "Assets/_Project/Scenes/BattleScene.unity";

        [MenuItem("BoomBa/P05/Build Monsters & Wire Endgame")]
        public static void RunSetup()
        {
            // 1. Generate URP 2D Material + Atlas + SkeletonData for monster/1..15 & win/lose/draw/stageclear
            SpineAssetImporterTool.GenerateAllSpineAssets();

            // 2. Collect all 15 Spine 3.4.02 monster SkeletonDataAssets
            var monsters = new List<SkeletonDataAsset>();
            for (int i = 1; i <= 15; i++)
            {
                string folder = $"Assets/BoomBaAssets/Spine/monster/{i}";
                string[] guids = AssetDatabase.FindAssets("t:SkeletonDataAsset", new[] { folder });
                if (guids.Length > 0)
                {
                    var skel = AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>(AssetDatabase.GUIDToAssetPath(guids[0]));
                    if (skel != null) monsters.Add(skel);
                }
            }

            var winVfx = AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>("Assets/BoomBaAssets/Spine/effect/win/skeleton_SkeletonData.asset");
            var loseVfx = AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>("Assets/BoomBaAssets/Spine/effect/lose/skeleton_SkeletonData.asset");
            var drawVfx = AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>("Assets/BoomBaAssets/Spine/effect/draw/skeleton_SkeletonData.asset");

            // 3. Wire BattleScene.unity
            var scene = EditorSceneManager.OpenScene(BattleScenePath, OpenSceneMode.Single);

            var spawner = Object.FindFirstObjectByType<MonsterSpawner>();
            if (spawner == null)
            {
                var go = new GameObject("MonsterSpawner");
                spawner = go.AddComponent<MonsterSpawner>();
            }
            spawner.monsterSkeletons = monsters.ToArray();
            spawner.spawnTestMonsters = false; // Press M or set true for PvE wave
            EditorUtility.SetDirty(spawner);

            var hud = Object.FindFirstObjectByType<BattleHUD>();
            if (hud != null)
            {
                hud.winVfx = winVfx;
                hud.loseVfx = loseVfx;
                hud.drawVfx = drawVfx;

                // Create 3 Star icons on EndGamePanel if not yet present
                if (hud.endGamePanel != null && (hud.starIcons == null || hud.starIcons.Length < 3))
                {
                    var stars = new Image[3];
                    var starContainer = hud.endGamePanel.transform.Find("StarsRow");
                    if (starContainer == null)
                    {
                        var rowGo = new GameObject("StarsRow");
                        rowGo.transform.SetParent(hud.endGamePanel.transform, false);
                        var rowRt = rowGo.AddComponent<RectTransform>();
                        rowRt.anchorMin = new Vector2(0.5f, 0.5f);
                        rowRt.anchorMax = new Vector2(0.5f, 0.5f);
                        rowRt.anchoredPosition = new Vector2(0f, 65f);
                        rowRt.sizeDelta = new Vector2(220f, 60f);
                        starContainer = rowGo.transform;

                        for (int s = 0; s < 3; s++)
                        {
                            var sGo = new GameObject($"Star_{s + 1}");
                            sGo.transform.SetParent(starContainer, false);
                            var sRt = sGo.AddComponent<RectTransform>();
                            sRt.anchoredPosition = new Vector2((s - 1) * 68f, 0f);
                            sRt.sizeDelta = new Vector2(52f, 52f);
                            var img = sGo.AddComponent<Image>();
                            img.color = new Color(1f, 0.85f, 0.1f, 1f);
                            stars[s] = img;
                        }
                    }
                    else
                    {
                        for (int s = 0; s < 3; s++)
                        {
                            var t = starContainer.Find($"Star_{s + 1}");
                            if (t != null) stars[s] = t.GetComponent<Image>();
                        }
                    }
                    hud.starIcons = stars;
                }
                EditorUtility.SetDirty(hud);
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, BattleScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"[P05Setup] Wired {monsters.Count}/15 Spine 3.4.02 monsters, 3 Star icons, and Win/Lose/Draw Spine VFX!");
        }
    }
}
#endif
