#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.Editor
{
    public static class WaitingScreenFix1Builder
    {
        private const string LobbyScenePath = "Assets/_Project/Scenes/LobbyScene.unity";

        [MenuItem("BoomBa/Fix/Apply Waiting Screen Fix 01")]
        public static void ApplyWaitingScreenFix01()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogError("[WAITING_FIX_01] Stop Play Mode before running WaitingScreenFix1Builder!");
                return;
            }

            var scene = EditorSceneManager.OpenScene(LobbyScenePath, OpenSceneMode.Single);
            int updatedCount = 0;

            // 1. VS01_PanelSearchArena -> StatusText
            Transform searchPanel = FindByNameRecursive("VS01_PanelSearchArena");
            if (searchPanel != null)
            {
                Transform statusTr = FindChildRecursive(searchPanel, "StatusText");
                if (statusTr != null)
                {
                    var rt = statusTr.GetComponent<RectTransform>();
                    if (rt != null)
                    {
                        rt.sizeDelta = new Vector2(310f, 54f);
                        rt.anchoredPosition = new Vector2(46f, 22f);
                    }
                    var txt = statusTr.GetComponent<Text>();
                    if (txt != null)
                    {
                        txt.fontSize = 18;
                        txt.horizontalOverflow = HorizontalWrapMode.Wrap;
                        txt.verticalOverflow = VerticalWrapMode.Overflow;
                        EditorUtility.SetDirty(txt);
                        updatedCount++;
                    }
                    EditorUtility.SetDirty(statusTr.gameObject);
                }
            }

            // 2. VS01_RoomTeamPanel -> High-contrast text on cream right card
            Transform roomPanel = FindByNameRecursive("VS01_RoomTeamPanel");
            if (roomPanel != null)
            {
                Color brown = new Color(0.28f, 0.14f, 0.04f, 1f);
                Color blue = new Color(0.08f, 0.36f, 0.62f, 1f);
                Color orange = new Color(0.76f, 0.40f, 0.02f, 1f);

                string[] brownNames = { "LblWR", "LblStreak", "MapName" };
                foreach (var n in brownNames)
                {
                    if (SetTextColor(roomPanel, n, brown)) updatedCount++;
                }
                if (SetTextColor(roomPanel, "ValWR", blue)) updatedCount++;
                if (SetTextColor(roomPanel, "ValStreak", orange)) updatedCount++;
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, LobbyScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log($"[WAITING_FIX_01] Applied! Updated {updatedCount} UI text elements & saved LobbyScene.unity.");
        }

        private static bool SetTextColor(Transform root, string childName, Color color)
        {
            Transform tr = FindChildRecursive(root, childName);
            if (tr == null) return false;
            var txt = tr.GetComponent<Text>();
            if (txt == null) return false;
            txt.color = color;
            EditorUtility.SetDirty(txt);
            return true;
        }

        private static Transform FindByNameRecursive(string targetName)
        {
            foreach (var tr in UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (tr.name == targetName) return tr;
            }
            return null;
        }

        private static Transform FindChildRecursive(Transform parent, string targetName)
        {
            if (parent == null) return null;
            foreach (Transform ch in parent)
            {
                if (ch.name == targetName) return ch;
                var found = FindChildRecursive(ch, targetName);
                if (found != null) return found;
            }
            return null;
        }
    }
}
#endif
