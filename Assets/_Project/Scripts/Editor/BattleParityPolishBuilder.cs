#if UNITY_EDITOR
using BoomBa.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.Editor
{
    public static class BattleParityPolishBuilder
    {
        private const string BattleScenePath = "Assets/_Project/Scenes/BattleScene.unity";
        private const string UiRoot = "Assets/BoomBaAssets/UI_Original";

        [MenuItem("BoomBa/Vertical Slices/Build PARITY_01 Battle HUD & EndGame Polish")]
        public static void BuildParity01()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogError("[PARITY_01] Stop Play Mode before running BattleParityPolishBuilder!");
                return;
            }

            EnsureNineSlice($"{UiRoot}/common/background/bgr_content_16.png", new Vector4(24, 24, 24, 24));
            AssetDatabase.Refresh();

            var scene = EditorSceneManager.OpenScene(BattleScenePath, OpenSceneMode.Single);
            var hud = UnityEngine.Object.FindFirstObjectByType<BattleHUD>();
            var canvas = hud != null ? hud.GetComponentInParent<Canvas>() : UnityEngine.Object.FindFirstObjectByType<Canvas>();
            if (hud == null || canvas == null)
            {
                Debug.LogError("[PARITY_01] Missing BattleHUD or Canvas!");
                return;
            }

            Sprite bgrContent16 = LoadFirstSprite($"{UiRoot}/common/background/bgr_content_16.png");
            Sprite maskRound = LoadFirstSprite($"{UiRoot}/effect/mask_round.png");
            Sprite border1 = LoadFirstSprite($"{UiRoot}/common/border/round_border1.png");

            // 1. Apply warm cream bgr_content_16.png to PopupEndGame main frame
            if (hud.endGamePanel != null && bgrContent16 != null)
            {
                var panelImg = hud.endGamePanel.GetComponent<Image>();
                // If root is dim backdrop, apply bgr_content_16 to its inner panel child; else to root
                Image frameImg = null;
                foreach (var img in hud.endGamePanel.GetComponentsInChildren<Image>(true))
                {
                    if (img.gameObject == hud.endGamePanel) continue;
                    var rt = img.GetComponent<RectTransform>();
                    if (rt != null && rt.rect.width >= 500f && rt.rect.height >= 350f)
                    {
                        frameImg = img;
                        break;
                    }
                }
                if (frameImg == null) frameImg = panelImg;
                if (frameImg != null)
                {
                    frameImg.sprite = bgrContent16;
                    frameImg.type = Image.Type.Sliced;
                    frameImg.color = Color.white;
                }
            }

            // 2. Move [Q] & [E] round consumable slots to right margin above X / Z / SPACE (outside 13x13 board)
            var consRoot = canvas.transform.Find("BATTLE01_Consumables");
            if (consRoot != null)
            {
                var consRt = consRoot.GetComponent<RectTransform>();
                consRt.anchorMin = new Vector2(1f, 0f);
                consRt.anchorMax = new Vector2(1f, 0f);
                consRt.pivot = new Vector2(1f, 0f);
                consRt.anchoredPosition = new Vector2(-18f, 278f);
                consRt.sizeDelta = new Vector2(142f, 70f);

                for (int i = 0; i < hud.itemButtons.Length; i++)
                {
                    var btn = hud.itemButtons[i];
                    if (btn == null) continue;
                    var bRt = btn.GetComponent<RectTransform>();
                    bRt.anchoredPosition = new Vector2(-36f + i * 72f, 35f);
                    bRt.sizeDelta = new Vector2(62f, 62f);
                    var bgImg = btn.GetComponent<Image>();
                    if (bgImg != null && maskRound != null) bgImg.sprite = maskRound;
                    var bdr = btn.transform.Find("Border")?.GetComponent<Image>();
                    if (bdr != null)
                    {
                        if (border1 != null) bdr.sprite = border1;
                        bdr.GetComponent<RectTransform>().sizeDelta = new Vector2(62f, 62f);
                    }
                    var ico = btn.transform.Find("Icon")?.GetComponent<RectTransform>();
                    if (ico != null) ico.sizeDelta = new Vector2(38f, 38f);
                    var cd = btn.transform.Find("CooldownOverlay")?.GetComponent<RectTransform>();
                    if (cd != null) cd.sizeDelta = new Vector2(58f, 58f);
                }
            }

            // 3. Add dark translucent pill backdrop behind playerStatsSummaryText & botNameText
            AddPillBackdrop(hud.playerStatsSummaryText, "PARITY01_PlayerStatsPill", new Vector2(20f, 8f));
            AddPillBackdrop(hud.botNameText, "PARITY01_BotNamePill", new Vector2(20f, 8f));

            EditorUtility.SetDirty(hud);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[PARITY_01] Polished BattleHUD ([Q]/[E] right margin, pills, killFeed) & PopupEndGame (bgr_content_16)!");
        }

        private static void AddPillBackdrop(Text targetText, string pillName, Vector2 padding)
        {
            if (targetText == null || targetText.transform.parent == null) return;
            var parent = targetText.transform.parent;
            var old = parent.Find(pillName);
            if (old != null) UnityEngine.Object.DestroyImmediate(old.gameObject);

            var pill = new GameObject(pillName);
            pill.transform.SetParent(parent, false);
            int idx = targetText.transform.GetSiblingIndex();
            pill.transform.SetSiblingIndex(idx);

            var tRt = targetText.GetComponent<RectTransform>();
            var pRt = pill.AddComponent<RectTransform>();
            pRt.anchorMin = tRt.anchorMin;
            pRt.anchorMax = tRt.anchorMax;
            pRt.pivot = tRt.pivot;
            pRt.anchoredPosition = tRt.anchoredPosition;
            pRt.sizeDelta = tRt.sizeDelta + padding;

            var img = pill.AddComponent<Image>();
            img.color = new Color(0f, 0f, 0f, 0.45f);
            img.raycastTarget = false;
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
