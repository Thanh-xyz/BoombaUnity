#if UNITY_EDITOR
using BoomBa.Battle;
using BoomBa.Player;
using BoomBa.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.Editor
{
    public static class BattlePolishBuilder
    {
        private const string BattleScenePath = "Assets/_Project/Scenes/BattleScene.unity";
        private const string UiRoot = "Assets/BoomBaAssets/UI_Original";

        [MenuItem("BoomBa/Vertical Slices/Build BATTLE_01 Battle Polish")]
        public static void BuildBattle01()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogError("[BATTLE_01] Stop Play Mode before running BattlePolishBuilder!");
                return;
            }

            var scene = EditorSceneManager.OpenScene(BattleScenePath, OpenSceneMode.Single);
            var player = UnityEngine.Object.FindFirstObjectByType<PlayerController>();
            var hud = UnityEngine.Object.FindFirstObjectByType<BattleHUD>();
            var canvas = hud != null ? hud.GetComponentInParent<Canvas>() : UnityEngine.Object.FindFirstObjectByType<Canvas>();

            if (player == null || hud == null || canvas == null)
            {
                Debug.LogError("[BATTLE_01] Missing PlayerController, BattleHUD, or Canvas in BattleScene!");
                return;
            }

            // 1. Attach BattleConsumableController to Player
            var consumables = player.GetComponent<BattleConsumableController>();
            if (consumables == null) consumables = player.gameObject.AddComponent<BattleConsumableController>();
            player.consumables = consumables;
            hud.consumables = consumables;
            EditorUtility.SetDirty(player);

            // Cleanup old BATTLE_01 UI (idempotent)
            string[] oldNames = { "BATTLE01_Consumables", "BATTLE01_CountdownBanner", "BATTLE01_KillFeedPanel", "BATTLE01_BotNameText" };
            foreach (var n in oldNames)
            {
                var old = canvas.transform.Find(n);
                if (old != null) UnityEngine.Object.DestroyImmediate(old.gameObject);
            }

            Sprite maskRound = LoadFirstSprite($"{UiRoot}/effect/mask_round.png");
            Sprite border1 = LoadFirstSprite($"{UiRoot}/common/border/round_border1.png");
            Sprite bgrRound7 = LoadFirstSprite($"{UiRoot}/common/background/bgr_round_7.png");
            Sprite iconQ = LoadFirstSprite($"{UiRoot}/common/icon/energy.png") ?? LoadFirstSprite($"{UiRoot}/common/icon/gold.png");
            Sprite iconE = LoadFirstSprite($"{UiRoot}/common/icon/gem.png") ?? LoadFirstSprite($"{UiRoot}/common/icon/trophy.png");

            // 2. Two round consumable buttons [Q] and [E] near bottom-right action cluster
            var consRoot = CreateEmpty("BATTLE01_Consumables", canvas.transform, Vector2.zero, Vector2.zero);
            var consRt = consRoot.GetComponent<RectTransform>();
            consRt.anchorMin = new Vector2(1f, 0f);
            consRt.anchorMax = new Vector2(1f, 0f);
            consRt.pivot = new Vector2(1f, 0f);
            consRt.anchoredPosition = new Vector2(-260f, 36f);
            consRt.sizeDelta = new Vector2(170f, 84f);

            hud.itemButtons = new Button[2];
            hud.itemIcons = new Image[2];
            hud.itemCooldownOverlays = new Image[2];
            hud.itemChargeTexts = new Text[2];

            string[] keys = { "Q", "E" };
            Sprite[] slotIcons = { iconQ, iconE };
            for (int i = 0; i < 2; i++)
            {
                var slotGo = CreateEmpty($"ConsumableSlot_{keys[i]}", consRoot.transform, new Vector2(-42f + i * 86f, 42f), new Vector2(74f, 74f));
                var bgImg = slotGo.AddComponent<Image>();
                bgImg.sprite = maskRound;
                bgImg.color = new Color(0.12f, 0.2f, 0.35f, 0.92f);
                var btn = slotGo.AddComponent<Button>();
                btn.targetGraphic = bgImg;

                var icoImg = CreateImg("Icon", slotGo.transform, slotIcons[i], Vector2.zero, new Vector2(46f, 46f), Color.white, true);
                CreateImg("Border", slotGo.transform, border1, Vector2.zero, new Vector2(74f, 74f), Color.white, true);

                var cdGo = CreateEmpty("CooldownOverlay", slotGo.transform, Vector2.zero, new Vector2(70f, 70f));
                var cdImg = cdGo.AddComponent<Image>();
                cdImg.sprite = maskRound;
                cdImg.color = new Color(0f, 0f, 0f, 0.65f);
                cdImg.type = Image.Type.Filled;
                cdImg.fillMethod = Image.FillMethod.Radial360;
                cdImg.fillAmount = 0f;
                cdImg.raycastTarget = false;

                CreateTxt("KeyBadge", slotGo.transform, $"[{keys[i]}]", new Vector2(-24f, 26f), new Vector2(34f, 22f), 14, new Color(1f, 0.9f, 0.3f, 1f), TextAnchor.MiddleCenter);
                var chargeTxt = CreateTxt("Charges", slotGo.transform, "x2", new Vector2(20f, -24f), new Vector2(40f, 24f), 16, Color.white, TextAnchor.MiddleCenter);

                hud.itemButtons[i] = btn;
                hud.itemIcons[i] = icoImg;
                hud.itemCooldownOverlays[i] = cdImg;
                hud.itemChargeTexts[i] = chargeTxt;
            }

            // 3. CountdownBanner (center screen, fontSize=84, black outline)
            var cdBanner = CreateTxt("BATTLE01_CountdownBanner", canvas.transform, "3", Vector2.zero, new Vector2(600f, 140f), 84, new Color(1f, 0.88f, 0.2f, 1f), TextAnchor.MiddleCenter);
            var cdOl = cdBanner.GetComponent<Outline>();
            if (cdOl != null) cdOl.effectDistance = new Vector2(3f, -3f);
            cdBanner.gameObject.SetActive(false);
            hud.countdownBannerText = cdBanner;

            // 4. KillFeedPanel (top center)
            var kfGo = CreateEmpty("BATTLE01_KillFeedPanel", canvas.transform, Vector2.zero, new Vector2(560f, 44f));
            var kfRt = kfGo.GetComponent<RectTransform>();
            kfRt.anchorMin = new Vector2(0.5f, 1f);
            kfRt.anchorMax = new Vector2(0.5f, 1f);
            kfRt.pivot = new Vector2(0.5f, 1f);
            kfRt.anchoredPosition = new Vector2(0f, -72f);
            var kfImg = kfGo.AddComponent<Image>();
            kfImg.sprite = bgrRound7;
            kfImg.type = bgrRound7 != null ? Image.Type.Sliced : Image.Type.Simple;
            kfImg.color = new Color(0.15f, 0.08f, 0.1f, 0.92f);
            kfImg.raycastTarget = false;
            var kfTxt = CreateTxt("KillFeedText", kfGo.transform, "", Vector2.zero, new Vector2(530f, 36f), 19, new Color(1f, 0.88f, 0.35f, 1f), TextAnchor.MiddleCenter);
            kfGo.SetActive(false);
            hud.killFeedPanel = kfGo;
            hud.killFeedText = kfTxt;

            // 5. BotNameText (top right near bot HP frame)
            var bnGo = CreateEmpty("BATTLE01_BotNameText", canvas.transform, Vector2.zero, new Vector2(220f, 30f));
            var bnRt = bnGo.GetComponent<RectTransform>();
            bnRt.anchorMin = new Vector2(1f, 1f);
            bnRt.anchorMax = new Vector2(1f, 1f);
            bnRt.pivot = new Vector2(1f, 1f);
            bnRt.anchoredPosition = new Vector2(-120f, -14f);
            var bnTxt = bnGo.AddComponent<Text>();
            bnTxt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ?? Resources.GetBuiltinResource<Font>("Arial.ttf");
            bnTxt.text = "Đối thủ AI";
            bnTxt.fontSize = 18;
            bnTxt.fontStyle = FontStyle.Bold;
            bnTxt.color = new Color(1f, 0.85f, 0.35f, 1f);
            bnTxt.alignment = TextAnchor.MiddleRight;
            bnTxt.raycastTarget = false;
            var bnOl = bnGo.AddComponent<Outline>();
            bnOl.effectColor = new Color(0f, 0f, 0f, 0.9f);
            bnOl.effectDistance = new Vector2(1.4f, -1.4f);
            hud.botNameText = bnTxt;

            EditorUtility.SetDirty(hud);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[BATTLE_01] Built Consumables [Q]/[E], CountdownBanner, KillFeedPanel, BotNameText in BattleScene.unity!");
        }

        private static Sprite LoadFirstSprite(string assetPath)
        {
            var sp = AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
            if (sp != null) return sp;
            var all = AssetDatabase.LoadAllAssetsAtPath(assetPath);
            if (all != null) foreach (var o in all) if (o is Sprite s) return s;
            return null;
        }

        private static GameObject CreateEmpty(string name, Transform parent, Vector2 pos, Vector2 size)
        {
            var g = new GameObject(name);
            g.transform.SetParent(parent, false);
            var rt = g.AddComponent<RectTransform>();
            rt.anchoredPosition = pos; rt.sizeDelta = size;
            return g;
        }

        private static Image CreateImg(string name, Transform parent, Sprite sp, Vector2 pos, Vector2 size, Color col, bool preserveAspect)
        {
            var g = CreateEmpty(name, parent, pos, size);
            var img = g.AddComponent<Image>();
            img.sprite = sp; img.color = col; img.preserveAspect = preserveAspect; img.raycastTarget = false;
            return img;
        }

        private static Text CreateTxt(string name, Transform parent, string text, Vector2 pos, Vector2 size, int fontSize, Color col, TextAnchor align)
        {
            var g = CreateEmpty(name, parent, pos, size);
            var t = g.AddComponent<Text>();
            t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ?? Resources.GetBuiltinResource<Font>("Arial.ttf");
            t.text = text; t.fontSize = fontSize; t.fontStyle = FontStyle.Bold; t.color = col; t.alignment = align; t.raycastTarget = false;
            var ol = g.AddComponent<Outline>();
            ol.effectColor = new Color(0f, 0f, 0f, 0.9f);
            ol.effectDistance = new Vector2(1.4f, -1.4f);
            return t;
        }
    }
}
#endif
