#if UNITY_EDITOR
using BoomBa.UI;
using Spine.Unity;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.Editor
{
    public static class Orig01BattleHudBuilder
    {
        private const string BattleScenePath = "Assets/_Project/Scenes/BattleScene.unity";
        private const string BombPrefabPath = "Assets/_Project/Prefabs/Bomb.prefab";

        [MenuItem("BoomBa/Vertical Slices/Build ORIG_01 Bomb Center Random Map & Clean HUD")]
        public static void BuildOrig01()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogError("[ORIG_01] Stop Play Mode before running Orig01BattleHudBuilder!");
                return;
            }

            // 1. Update Bomb.prefab: SpineVisual at exact center (0, 0, 0), scale (1.55, 1.55, 1)
            if (AssetDatabase.LoadAssetAtPath<GameObject>(BombPrefabPath) != null)
            {
                var bombRoot = PrefabUtility.LoadPrefabContents(BombPrefabPath);
                var sk = bombRoot.GetComponentInChildren<SkeletonAnimation>(true);
                if (sk != null)
                {
                    sk.transform.localPosition = Vector3.zero;
                    sk.transform.localScale = new Vector3(1.55f, 1.55f, 1f);
                    sk.pmaVertexColors = false;
                }
                PrefabUtility.SaveAsPrefabAsset(bombRoot, BombPrefabPath);
                PrefabUtility.UnloadPrefabContents(bombRoot);
            }

            // 2. Clean BattleScene HUD: shrink left/right pills so they stay completely inside side margins
            var scene = EditorSceneManager.OpenScene(BattleScenePath, OpenSceneMode.Single);
            var hud = UnityEngine.Object.FindFirstObjectByType<BattleHUD>();
            var canvas = hud != null ? hud.GetComponentInParent<Canvas>() : UnityEngine.Object.FindFirstObjectByType<Canvas>();
            if (hud == null || canvas == null)
            {
                Debug.LogError("[ORIG_01] Missing BattleHUD or Canvas in BattleScene!");
                return;
            }

            // Left margin: playerStatsSummaryText + PARITY01_PlayerStatsPill -> 168x26, fontSize 13, inside left margin
            if (hud.playerStatsSummaryText != null)
            {
                var rt = hud.playerStatsSummaryText.GetComponent<RectTransform>();
                rt.anchorMin = new Vector2(0f, 1f);
                rt.anchorMax = new Vector2(0f, 1f);
                rt.pivot = new Vector2(0f, 1f);
                rt.anchoredPosition = new Vector2(0f, -132f);
                rt.sizeDelta = new Vector2(168f, 26f);

                hud.playerStatsSummaryText.fontSize = 13;
                hud.playerStatsSummaryText.alignment = TextAnchor.MiddleCenter;
                hud.playerStatsSummaryText.resizeTextForBestFit = true;
                hud.playerStatsSummaryText.resizeTextMinSize = 10;
                hud.playerStatsSummaryText.resizeTextMaxSize = 13;
                hud.playerStatsSummaryText.horizontalOverflow = HorizontalWrapMode.Wrap;
                hud.playerStatsSummaryText.verticalOverflow = VerticalWrapMode.Truncate;

                ConfigurePill(hud.playerStatsSummaryText, "PARITY01_PlayerStatsPill", new Vector2(168f, 26f), new Color(0f, 0f, 0f, 0.48f));
            }

            // Right margin: botNameText + PARITY01_BotNamePill -> 156x26, fontSize 15, right margin above Chat/Pause
            if (hud.botNameText != null)
            {
                var rt = hud.botNameText.GetComponent<RectTransform>();
                rt.anchorMin = new Vector2(1f, 1f);
                rt.anchorMax = new Vector2(1f, 1f);
                rt.pivot = new Vector2(1f, 1f);
                rt.anchoredPosition = new Vector2(-16f, -82f);
                rt.sizeDelta = new Vector2(156f, 26f);

                hud.botNameText.fontSize = 15;
                hud.botNameText.alignment = TextAnchor.MiddleCenter;
                hud.botNameText.resizeTextForBestFit = true;
                hud.botNameText.resizeTextMinSize = 11;
                hud.botNameText.resizeTextMaxSize = 15;
                hud.botNameText.horizontalOverflow = HorizontalWrapMode.Wrap;
                hud.botNameText.verticalOverflow = VerticalWrapMode.Truncate;

                ConfigurePill(hud.botNameText, "PARITY01_BotNamePill", new Vector2(156f, 26f), new Color(0f, 0f, 0f, 0.48f));
            }

            // Ensure [Q] & [E] consumables stay strictly inside right margin above X / Z / SPACE
            var consRoot = canvas.transform.Find("BATTLE01_Consumables");
            if (consRoot != null)
            {
                var consRt = consRoot.GetComponent<RectTransform>();
                consRt.anchorMin = new Vector2(1f, 0f);
                consRt.anchorMax = new Vector2(1f, 0f);
                consRt.pivot = new Vector2(1f, 0f);
                consRt.anchoredPosition = new Vector2(-18f, 278f);
                consRt.sizeDelta = new Vector2(142f, 70f);
            }

            EditorUtility.SetDirty(hud);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Debug.Log("[ORIG_01] Updated Bomb.prefab (pos=0, scale=1.55) & cleaned BattleHUD pills (168x26 left, 156x26 right)!");
        }

        private static void ConfigurePill(Text targetText, string pillName, Vector2 size, Color bgColor)
        {
            if (targetText == null || targetText.transform.parent == null) return;
            var parent = targetText.transform.parent;
            var existing = parent.Find(pillName);
            GameObject pill = existing != null ? existing.gameObject : new GameObject(pillName);
            if (existing == null)
            {
                pill.transform.SetParent(parent, false);
                pill.transform.SetSiblingIndex(targetText.transform.GetSiblingIndex());
            }

            var tRt = targetText.GetComponent<RectTransform>();
            var pRt = pill.GetComponent<RectTransform>();
            if (pRt == null) pRt = pill.AddComponent<RectTransform>();
            pRt.anchorMin = tRt.anchorMin;
            pRt.anchorMax = tRt.anchorMax;
            pRt.pivot = tRt.pivot;
            pRt.anchoredPosition = tRt.anchoredPosition;
            pRt.sizeDelta = size;

            var img = pill.GetComponent<Image>();
            if (img == null) img = pill.AddComponent<Image>();
            img.color = bgColor;
            img.raycastTarget = false;
        }
    }
}
#endif
