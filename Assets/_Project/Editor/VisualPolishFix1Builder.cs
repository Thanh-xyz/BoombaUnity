#if UNITY_EDITOR
using BoomBa.Battle;
using BoomBa.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.Editor
{
    public static class VisualPolishFix1Builder
    {
        private const string LobbyScenePath = "Assets/_Project/Scenes/LobbyScene.unity";
        private const string BattleScenePath = "Assets/_Project/Scenes/BattleScene.unity";
        private const string ConsumeFolder = "Assets/BoomBaAssets/UI_Original/consume";

        [MenuItem("BoomBa/Fix/Apply Visual Fix 01")]
        public static void ApplyVisualFix01()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogError("[VISUAL_FIX_01] Stop Play Mode before running VisualPolishFix1Builder!");
                return;
            }

            // 1. Ensure all 11 authentic battle item icons (consume_{18,38..47}.png) are Single Sprites
            var ids = BattleConsumableController.AuthenticBattleItemIds;
            var authenticSprites = new Sprite[ids.Length];
            int loadedCount = 0;

            for (int i = 0; i < ids.Length; i++)
            {
                string path = $"{ConsumeFolder}/consume_{ids[i]}.png";
                var imp = AssetImporter.GetAtPath(path) as TextureImporter;
                if (imp != null)
                {
                    bool dirty = false;
                    if (imp.textureType != TextureImporterType.Sprite) { imp.textureType = TextureImporterType.Sprite; dirty = true; }
                    if (imp.spriteImportMode != SpriteImportMode.Single) { imp.spriteImportMode = SpriteImportMode.Single; dirty = true; }
                    if (!imp.alphaIsTransparency) { imp.alphaIsTransparency = true; dirty = true; }
                    if (dirty) imp.SaveAndReimport();
                }

                Sprite sp = AssetDatabase.LoadAssetAtPath<Sprite>(path);
                if (sp == null)
                {
                    var all = AssetDatabase.LoadAllAssetsAtPath(path);
                    if (all != null) foreach (var o in all) if (o is Sprite s) { sp = s; break; }
                }
                authenticSprites[i] = sp;
                if (sp != null) loadedCount++;
                else Debug.LogWarning($"[VISUAL_FIX_01] Missing sprite at {path}");
            }

            // 2. Patch LobbyScene.unity
            var lobbyScene = EditorSceneManager.OpenScene(LobbyScenePath, OpenSceneMode.Single);
            var ufoCtrl = UnityEngine.Object.FindFirstObjectByType<UfoAndChooseEquipController>(FindObjectsInactive.Include);
            if (ufoCtrl != null)
            {
                ufoCtrl.authenticBattleItemSprites = authenticSprites;
                if (ufoCtrl.chooseGridContent != null)
                {
                    var grid = ufoCtrl.chooseGridContent.GetComponent<GridLayoutGroup>();
                    if (grid != null)
                    {
                        grid.cellSize = new Vector2(88f, 92f);
                        grid.spacing = new Vector2(8f, 8f);
                        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
                        grid.constraintCount = 6;
                    }
                }
                EditorUtility.SetDirty(ufoCtrl);
            }

            // Shift BottomChatBox upward above the 4 bottom dock buttons (original y=-285 -> -225, idempotent)
            GameObject bottomChat = GameObject.Find("BottomChatBox");
            if (bottomChat == null)
            {
                foreach (var tr in UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                {
                    if (tr.name == "BottomChatBox") { bottomChat = tr.gameObject; break; }
                }
            }
            if (bottomChat != null)
            {
                var rt = bottomChat.GetComponent<RectTransform>();
                if (rt != null)
                {
                    float oldY = rt.anchoredPosition.y;
                    // Original center-anchored y was -285 (overlapping dock at y=-290); place cleanly at y=-225
                    rt.anchoredPosition = new Vector2(rt.anchoredPosition.x, -225f);
                    EditorUtility.SetDirty(rt);
                    Debug.Log($"[VISUAL_FIX_01] Positioned BottomChatBox y: {oldY:F1} -> {rt.anchoredPosition.y:F1}");
                }
            }

            EditorSceneManager.MarkSceneDirty(lobbyScene);
            EditorSceneManager.SaveScene(lobbyScene, LobbyScenePath);

            // 3. Patch BattleScene.unity
            var battleScene = EditorSceneManager.OpenScene(BattleScenePath, OpenSceneMode.Single);
            var hud = UnityEngine.Object.FindFirstObjectByType<BattleHUD>(FindObjectsInactive.Include);
            if (hud != null)
            {
                hud.authenticBattleItemSprites = authenticSprites;
                if (hud.itemButtons != null)
                {
                    for (int i = 0; i < hud.itemButtons.Length; i++)
                    {
                        var btn = hud.itemButtons[i];
                        if (btn == null) continue;
                        var keyBadge = btn.transform.Find("KeyBadge")?.GetComponent<Text>();
                        if (keyBadge != null)
                        {
                            var bRt = keyBadge.rectTransform;
                            bRt.sizeDelta = new Vector2(88f, 20f);
                            bRt.anchoredPosition = new Vector2(0f, 26f);
                            keyBadge.fontSize = 11;
                            keyBadge.horizontalOverflow = HorizontalWrapMode.Overflow;
                            keyBadge.verticalOverflow = VerticalWrapMode.Overflow;
                            EditorUtility.SetDirty(keyBadge);
                        }
                    }
                }
                EditorUtility.SetDirty(hud);
            }

            EditorSceneManager.MarkSceneDirty(battleScene);
            EditorSceneManager.SaveScene(battleScene, BattleScenePath);
            AssetDatabase.SaveAssets();

            Debug.Log($"[VISUAL_FIX_01] Applied successfully! Loaded {loadedCount}/{ids.Length} authentic consume sprites & patched LobbyScene + BattleScene.");
        }
    }
}
#endif
