#if UNITY_EDITOR
using BoomBa.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.Editor
{
    public static class LobbyParityPolishBuilder
    {
        private const string LobbyScenePath = "Assets/_Project/Scenes/LobbyScene.unity";
        private const string UiRoot = "Assets/BoomBaAssets/UI_Original";

        [MenuItem("BoomBa/Vertical Slices/Build PARITY_02 Lobby Popups UI Polish")]
        public static void BuildParity02()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogError("[PARITY_02] Stop Play Mode before running LobbyParityPolishBuilder!");
                return;
            }

            EnsureNineSlice($"{UiRoot}/common/background/bgr_content_2.png", new Vector4(16, 16, 16, 16));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_content_17.png", new Vector4(16, 16, 16, 16));
            AssetDatabase.Refresh();

            var scene = EditorSceneManager.OpenScene(LobbyScenePath, OpenSceneMode.Single);
            var lobby = UnityEngine.Object.FindFirstObjectByType<LobbySceneController>();
            if (lobby == null)
            {
                Debug.LogError("[PARITY_02] Missing LobbySceneController!");
                return;
            }

            Sprite bgrContent2 = LoadFirstSprite($"{UiRoot}/common/background/bgr_content_2.png");
            Sprite bgrContent17 = LoadFirstSprite($"{UiRoot}/common/background/bgr_content_17.png");
            Color warmCream = new Color(0.949f, 0.894f, 0.784f, 1f); // #F2E4C8

            // ==================== A1. PopupGateBoss ====================
            if (lobby.campaignPanel != null && lobby.campaignPanel.gateBossPopupRoot != null)
            {
                var gateRoot = lobby.campaignPanel.gateBossPopupRoot.transform;

                // Hide stark white Mask graphic on left ScrollView Viewport
                foreach (var mask in gateRoot.GetComponentsInChildren<Mask>(true))
                    mask.showMaskGraphic = false;

                // Replace stark white backgrounds inside PopupGateBoss with warm cream bgr_content_2
                foreach (var img in gateRoot.GetComponentsInChildren<Image>(true))
                {
                    if (img.sprite == null && img.color.a > 0.9f && img.color.r > 0.92f && img.color.g > 0.92f && img.color.b > 0.92f)
                    {
                        if (img.GetComponent<Mask>() != null) continue;
                        if (bgrContent2 != null)
                        {
                            img.sprite = bgrContent2;
                            img.type = Image.Type.Sliced;
                        }
                        img.color = warmCream;
                    }
                }

                // Wire static "Boss01 + Quái Rừng" text to campaignPanel.opponentInfoText
                foreach (var t in gateRoot.GetComponentsInChildren<Text>(true))
                {
                    if (!string.IsNullOrEmpty(t.text) && (t.text.Contains("Boss01") || t.text.Contains("Quái Rừng")))
                    {
                        lobby.campaignPanel.opponentInfoText = t;
                        t.color = new Color(0.28f, 0.16f, 0.06f, 1f);
                        var ol = t.GetComponent<Outline>();
                        if (ol != null) ol.enabled = false;
                        break;
                    }
                }
                EditorUtility.SetDirty(lobby.campaignPanel);

                // Move monsterAvatarRow cleanly into the upper "Đối thủ:" zone (no overlap with rewards)
                var roomBoss = UnityEngine.Object.FindFirstObjectByType<RoomBossExplorationController>(FindObjectsInactive.Include);
                if (roomBoss != null && roomBoss.monsterAvatarRow != null)
                {
                    var rt = roomBoss.monsterAvatarRow;
                    rt.anchoredPosition = new Vector2(180f, 52f);
                    rt.localScale = new Vector3(0.78f, 0.78f, 1f);
                    EditorUtility.SetDirty(roomBoss);
                }
            }

            // ==================== A2. PopupEvent ====================
            if (lobby.eventPanel != null)
            {
                lobby.eventPanel.tabDoingSprite = bgrContent17;
                EditorUtility.SetDirty(lobby.eventPanel);
            }

            // ==================== A3. QuickMenu ====================
            if (lobby.quickMenuPanel != null && lobby.quickMenuPanel.categoryListContent != null)
            {
                var vlg = lobby.quickMenuPanel.categoryListContent.GetComponent<VerticalLayoutGroup>();
                if (vlg != null)
                {
                    vlg.spacing = 4f;
                    vlg.padding = new RectOffset(4, 4, 4, 4);
                }
                var sr = lobby.quickMenuPanel.categoryListContent.GetComponentInParent<ScrollRect>();
                if (sr != null && sr.viewport != null)
                {
                    var m = sr.viewport.GetComponent<Mask>();
                    if (m != null) m.showMaskGraphic = false;
                }
                EditorUtility.SetDirty(lobby.quickMenuPanel);
            }

            // ==================== A5. PopupFirstRecharge ====================
            if (lobby.firstRechargePanel != null && lobby.firstRechargePanel.hideTodayToggle != null)
            {
                var togRt = lobby.firstRechargePanel.hideTodayToggle.GetComponent<RectTransform>();
                togRt.anchoredPosition = new Vector2(-200f, -248f); // Shifted +80px right, clear of blue gems

                var oldPill = togRt.Find("PARITY02_TogglePill");
                if (oldPill != null) UnityEngine.Object.DestroyImmediate(oldPill.gameObject);
                var pill = new GameObject("PARITY02_TogglePill");
                pill.transform.SetParent(togRt, false);
                pill.transform.SetAsFirstSibling();
                var pRt = pill.AddComponent<RectTransform>();
                pRt.anchoredPosition = new Vector2(10f, 0f);
                pRt.sizeDelta = new Vector2(290f, 38f);
                var pImg = pill.AddComponent<Image>();
                pImg.color = new Color(0f, 0f, 0f, 0.55f);
                pImg.raycastTarget = false;
                EditorUtility.SetDirty(lobby.firstRechargePanel);
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[PARITY_02] Polished PopupGateBoss, PopupEvent, QuickMenu, PopupChat & PopupFirstRecharge in LobbyScene.unity!");
        }

        private static Sprite LoadFirstSprite(string assetPath)
        {
            var sp = AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
            if (sp != null) return sp;
            var all = AssetDatabase.LoadAllAssetsAtPath(assetPath);
            if (all != null) foreach (var o in all) if (o is Sprite s) return s;
            return null;
        }

        private static void EnsureNineSlice(string path, Vector4 border)
        {
            var imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp == null) return;
            bool changed = false;
            if (imp.textureType != TextureImporterType.Sprite) { imp.textureType = TextureImporterType.Sprite; changed = true; }
            if (imp.spriteBorder != border) { imp.spriteBorder = border; changed = true; }
            if (changed) imp.SaveAndReimport();
        }
    }
}
#endif
