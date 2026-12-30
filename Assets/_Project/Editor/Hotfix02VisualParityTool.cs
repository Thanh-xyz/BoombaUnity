#if UNITY_EDITOR
using BoomBa.AI;
using BoomBa.Player;
using BoomBa.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.Editor
{
    public static class Hotfix02VisualParityTool
    {
        private const string LobbyScenePath = "Assets/_Project/Scenes/LobbyScene.unity";
        private const string BattleScenePath = "Assets/_Project/Scenes/BattleScene.unity";
        private const string CirclePath = "Assets/BoomBaAssets/UI_Original/homescene/circle.png";
        private const string BombIconPath = "Assets/BoomBaAssets/UI_Original/bomb_icons/ico_bomb_1.png";

        [MenuItem("BoomBa/HOTFIX_02/Apply Visual Parity Fixes")]
        public static void ApplyAll()
        {
            ConfigureSprite(CirclePath);
            Sprite circleSp = AssetDatabase.LoadAssetAtPath<Sprite>(CirclePath);
            Sprite bombIconSp = AssetDatabase.LoadAssetAtPath<Sprite>(BombIconPath);

            FixLobbyScene();
            FixBattleScene(circleSp, bombIconSp);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[HOTFIX_02] Applied all 6 Visual Parity fixes to LobbyScene and BattleScene!");
        }

        private static void ConfigureSprite(string path)
        {
            var imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp == null) return;
            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Single;
            imp.filterMode = FilterMode.Bilinear;
            imp.textureCompression = TextureImporterCompression.Uncompressed;
            imp.mipmapEnabled = false;
            imp.alphaIsTransparency = true;
            imp.SaveAndReimport();
        }

        private static void FixLobbyScene()
        {
            var scene = EditorSceneManager.OpenScene(LobbyScenePath, OpenSceneMode.Single);
            var lobby = Object.FindFirstObjectByType<LobbySceneController>();
            if (lobby == null) return;

            Color panelColor = new Color(0.063f, 0.125f, 0.200f, 0.97f); // alpha = 0.97f

            (GameObject panel, Button closeBtn)[] panels =
            {
                (lobby.equipPanel != null ? lobby.equipPanel.gameObject : null, lobby.equipPanel != null ? lobby.equipPanel.closeButton : null),
                (lobby.mapSelectPanel != null ? lobby.mapSelectPanel.gameObject : null, lobby.mapSelectPanel != null ? lobby.mapSelectPanel.closeButton : null),
                (lobby.upgradePanel != null ? lobby.upgradePanel.gameObject : null, lobby.upgradePanel != null ? lobby.upgradePanel.closeButton : null),
                (lobby.dailyRewardPanel != null ? lobby.dailyRewardPanel.gameObject : null, lobby.dailyRewardPanel != null ? lobby.dailyRewardPanel.closeButton : null),
                (lobby.campaignPanel != null ? lobby.campaignPanel.gameObject : null, lobby.campaignPanel != null ? lobby.campaignPanel.closeButton : null),
            };

            foreach (var (panel, closeBtn) in panels)
            {
                if (panel == null) continue;
                var rt = panel.GetComponent<RectTransform>();
                if (rt != null)
                {
                    // Shift panel slightly left to (210, -30) so CloseButton X is 100% inside screen!
                    rt.anchoredPosition = new Vector2(210f, -30f);
                    rt.sizeDelta = new Vector2(740f, 520f);
                }
                var img = panel.GetComponent<Image>();
                if (img != null) img.color = panelColor;

                if (closeBtn != null)
                {
                    var cRt = closeBtn.GetComponent<RectTransform>();
                    if (cRt != null)
                    {
                        cRt.anchoredPosition = new Vector2(330f, 228f);
                        cRt.sizeDelta = new Vector2(50f, 50f);
                    }
                }
                panel.transform.SetAsLastSibling();
                EditorUtility.SetDirty(panel);
            }

            EditorUtility.SetDirty(lobby);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, LobbyScenePath);
        }

        private static void FixBattleScene(Sprite circleSp, Sprite bombIconSp)
        {
            var scene = EditorSceneManager.OpenScene(BattleScenePath, OpenSceneMode.Single);

            // 1. Camera orthographicSize = 6.15f for crisp YouTube-style arena framing
            var cam = Camera.main;
            if (cam != null)
            {
                cam.orthographicSize = 6.15f;
                EditorUtility.SetDirty(cam);
            }

            // 2. Attach OverheadUnitUI (overhead Name + HP bar + green foot circle for Player)
            var player = Object.FindFirstObjectByType<PlayerController>();
            if (player != null)
            {
                var oh = player.GetComponent<OverheadUnitUI>();
                if (oh == null) oh = player.gameObject.AddComponent<OverheadUnitUI>();
                oh.footCircleSprite = circleSp;
                EditorUtility.SetDirty(oh);
            }

            var bot = Object.FindFirstObjectByType<BotController>();
            if (bot != null)
            {
                var oh = bot.GetComponent<OverheadUnitUI>();
                if (oh == null) oh = bot.gameObject.AddComponent<OverheadUnitUI>();
                oh.footCircleSprite = circleSp;
                EditorUtility.SetDirty(oh);
            }

            var hud = Object.FindFirstObjectByType<BattleHUD>();
            if (hud != null)
            {
                // 3. Fix overlapping 2 avatar faces at top-left: remove old static sprite from PlayerAvatarFrame!
                var avatarFrameGo = GameObject.Find("PlayerAvatarFrame");
                if (avatarFrameGo != null)
                {
                    var frameImg = avatarFrameGo.GetComponent<Image>();
                    if (frameImg != null)
                    {
                        frameImg.sprite = null;
                        frameImg.color = new Color(0.10f, 0.14f, 0.20f, 0.72f);
                        EditorUtility.SetDirty(frameImg);
                    }
                }
                if (hud.playerPortraitImage != null)
                {
                    hud.playerPortraitImage.preserveAspect = true;
                    hud.playerPortraitImage.color = Color.white;
                    var pRt = hud.playerPortraitImage.GetComponent<RectTransform>();
                    if (pRt != null)
                    {
                        pRt.anchorMin = Vector2.zero;
                        pRt.anchorMax = Vector2.one;
                        pRt.offsetMin = new Vector2(3, 3);
                        pRt.offsetMax = new Vector2(-3, -3);
                    }
                    EditorUtility.SetDirty(hud.playerPortraitImage);
                }

                // Compact top-left & top-right HUD panels slightly for cleaner arena view
                CompactTopPanel("PlayerHudPanel", 0.88f);
                CompactTopPanel("BotHudPanel", 0.88f);

                // 4. Reshape bottom-right Bomb / Z / X buttons into YouTube-style circular arc!
                // Re-enable any parent of skillButton/petSkillButton, and only disable stray square Image component (not its children!)
                Transform pCur = hud.skillButton != null ? hud.skillButton.transform.parent : null;
                while (pCur != null) { pCur.gameObject.SetActive(true); pCur = pCur.parent; }
                pCur = hud.petSkillButton != null ? hud.petSkillButton.transform.parent : null;
                while (pCur != null) { pCur.gameObject.SetActive(true); pCur = pCur.parent; }

                var allImgs = Object.FindObjectsByType<Image>(FindObjectsInactive.Include, FindObjectsSortMode.None);
                foreach (var im in allImgs)
                {
                    if (im.gameObject.name.ToLowerInvariant().Contains("skill")
                        && im.gameObject != hud.skillButton?.gameObject
                        && im.gameObject != hud.petSkillButton?.gameObject
                        && !im.transform.IsChildOf(hud.skillButton.transform)
                        && !im.transform.IsChildOf(hud.petSkillButton.transform))
                    {
                        im.enabled = false;
                        EditorUtility.SetDirty(im);
                    }
                }
                StyleCircularBombButton(hud.bombButton, circleSp, bombIconSp);
                StyleCircularSkillButton(hud.skillButton, ref hud.skillIconImage, hud.skillLabelText, circleSp, new Vector2(-195f, 76f), 84f, "Z");
                StyleCircularSkillButton(hud.petSkillButton, ref hud.petSkillIconImage, null, circleSp, new Vector2(-180f, 174f), 80f, "X");

                EditorUtility.SetDirty(hud);
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, BattleScenePath);
        }

        private static void CompactTopPanel(string name, float scale)
        {
            var go = GameObject.Find(name);
            if (go != null)
            {
                go.transform.localScale = new Vector3(scale, scale, 1f);
                EditorUtility.SetDirty(go);
            }
        }

        private static void StyleCircularBombButton(Button bombBtn, Sprite circleSp, Sprite bombIconSp)
        {
            if (bombBtn == null) return;
            var rt = bombBtn.GetComponent<RectTransform>();
            if (rt != null)
            {
                rt.anchorMin = new Vector2(1f, 0f);
                rt.anchorMax = new Vector2(1f, 0f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = new Vector2(-82f, 82f);
                rt.sizeDelta = new Vector2(112f, 112f);
            }

            var bgImg = bombBtn.GetComponent<Image>();
            if (bgImg != null && circleSp != null)
            {
                bgImg.sprite = circleSp;
                bgImg.color = new Color(0.14f, 0.24f, 0.36f, 0.92f);
                bgImg.preserveAspect = true;
            }

            // Hide old offset child icons/labels and place one crisp centered Bomb icon
            for (int i = 0; i < bombBtn.transform.childCount; i++)
            {
                var ch = bombBtn.transform.GetChild(i);
                if (ch.name == "CenteredBombIcon" || ch.name == "KeyBadge") continue;
                var txt = ch.GetComponent<Text>();
                if (txt != null) txt.gameObject.SetActive(false);
                else if (ch.GetComponent<Image>() != null) ch.gameObject.SetActive(false);
            }

            Transform iconT = bombBtn.transform.Find("CenteredBombIcon");
            Image iconImg;
            if (iconT == null)
            {
                var go = new GameObject("CenteredBombIcon");
                go.transform.SetParent(bombBtn.transform, false);
                var iRt = go.AddComponent<RectTransform>();
                iRt.anchoredPosition = Vector2.zero;
                iRt.sizeDelta = new Vector2(78f, 78f);
                iconImg = go.AddComponent<Image>();
                iconImg.raycastTarget = false;
            }
            else
            {
                iconImg = iconT.GetComponent<Image>();
            }
            if (iconImg != null && bombIconSp != null)
            {
                iconImg.sprite = bombIconSp;
                iconImg.preserveAspect = true;
                iconImg.color = Color.white;
            }

            EnsureKeyBadge(bombBtn.transform, "SPACE", new Vector2(0f, -44f), new Vector2(64f, 22f), 12);
        }

        private static void StyleCircularSkillButton(Button btn, ref Image skillIconImg, Text existingLabel, Sprite circleSp, Vector2 anchoredPos, float size, string keyText)
        {
            if (btn == null) return;
            var rt = btn.GetComponent<RectTransform>();
            if (rt != null)
            {
                rt.anchorMin = new Vector2(1f, 0f);
                rt.anchorMax = new Vector2(1f, 0f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = anchoredPos;
                rt.sizeDelta = new Vector2(size, size);
            }

            Sprite currentIcon = skillIconImg != null ? skillIconImg.sprite : (btn.image != null ? btn.image.sprite : null);

            // Outer circular frame + Mask
            var outerImg = btn.GetComponent<Image>();
            if (outerImg != null && circleSp != null)
            {
                outerImg.sprite = circleSp;
                outerImg.color = new Color(0.16f, 0.34f, 0.54f, 0.95f);
                outerImg.preserveAspect = true;
            }

            // Inner circular masked icon
            Transform maskT = btn.transform.Find("CircleMask");
            if (maskT == null)
            {
                var maskGo = new GameObject("CircleMask");
                maskGo.transform.SetParent(btn.transform, false);
                var mRt = maskGo.AddComponent<RectTransform>();
                mRt.anchorMin = Vector2.zero; mRt.anchorMax = Vector2.one;
                mRt.offsetMin = new Vector2(5, 5); mRt.offsetMax = new Vector2(-5, -5);
                var mImg = maskGo.AddComponent<Image>();
                mImg.sprite = circleSp;
                mImg.color = Color.white;
                var mask = maskGo.AddComponent<Mask>();
                mask.showMaskGraphic = false;
                maskGo.transform.SetAsFirstSibling();

                var iconGo = new GameObject("SkillIcon");
                iconGo.transform.SetParent(maskGo.transform, false);
                var iRt = iconGo.AddComponent<RectTransform>();
                iRt.anchorMin = Vector2.zero; iRt.anchorMax = Vector2.one;
                iRt.offsetMin = Vector2.zero; iRt.offsetMax = Vector2.zero;
                var iImg = iconGo.AddComponent<Image>();
                iImg.sprite = currentIcon;
                iImg.preserveAspect = true;
                iImg.raycastTarget = false;
                skillIconImg = iImg;
            }
            else
            {
                var iT = maskT.Find("SkillIcon");
                if (iT != null)
                {
                    skillIconImg = iT.GetComponent<Image>();
                    if (skillIconImg != null && currentIcon != null) skillIconImg.sprite = currentIcon;
                }
            }

            // Keep dynamic skill name neatly tucked beneath button if present, and add compact Z / X badge at bottom-right
            if (existingLabel != null)
            {
                var lRt = existingLabel.GetComponent<RectTransform>();
                if (lRt != null) lRt.anchoredPosition = new Vector2(0f, -size * 0.62f);
                existingLabel.fontSize = 14;
            }

            // Hide legacy "X - Pet" text if cloned
            for (int i = 0; i < btn.transform.childCount; i++)
            {
                var ch = btn.transform.GetChild(i);
                var t = ch.GetComponent<Text>();
                if (t != null && t != existingLabel && ch.name != "KeyBadge" && t.text.Contains("X -"))
                    t.gameObject.SetActive(false);
            }

            EnsureKeyBadge(btn.transform, keyText, new Vector2(size * 0.34f, -size * 0.34f), new Vector2(26f, 26f), 14);
        }

        private static void EnsureKeyBadge(Transform parent, string label, Vector2 pos, Vector2 size, int fontSize)
        {
            Transform bT = parent.Find("KeyBadge");
            GameObject badgeGo;
            if (bT == null)
            {
                badgeGo = new GameObject("KeyBadge");
                badgeGo.transform.SetParent(parent, false);
                var rt = badgeGo.AddComponent<RectTransform>();
                rt.anchoredPosition = pos;
                rt.sizeDelta = size;
                var bg = badgeGo.AddComponent<Image>();
                bg.color = new Color(0.08f, 0.12f, 0.18f, 0.92f);
                bg.raycastTarget = false;

                var txtGo = new GameObject("Text");
                txtGo.transform.SetParent(badgeGo.transform, false);
                var tRt = txtGo.AddComponent<RectTransform>();
                tRt.anchorMin = Vector2.zero; tRt.anchorMax = Vector2.one;
                tRt.offsetMin = Vector2.zero; tRt.offsetMax = Vector2.zero;
                var t = txtGo.AddComponent<Text>();
                t.text = label;
                t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                t.fontSize = fontSize;
                t.fontStyle = FontStyle.Bold;
                t.alignment = TextAnchor.MiddleCenter;
                t.color = Color.yellow;
                t.raycastTarget = false;
            }
            else
            {
                badgeGo = bT.gameObject;
                var t = badgeGo.GetComponentInChildren<Text>();
                if (t != null) t.text = label;
            }
            badgeGo.transform.SetAsLastSibling();
        }
    }
}
#endif
