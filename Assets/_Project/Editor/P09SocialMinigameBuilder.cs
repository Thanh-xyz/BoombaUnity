#if UNITY_EDITOR
using BoomBa.Core;
using BoomBa.UI;
using Spine.Unity;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.Editor
{
    public static class P09SocialMinigameBuilder
    {
        private const string UiRoot = "Assets/BoomBaAssets/UI_Original";
        private const string SliceBgPath = "Assets/BoomBaAssets/UI_Original/equipscene/bgr_item_lable.png";
        private const string LobbyScenePath = "Assets/_Project/Scenes/LobbyScene.unity";
        private const string BattleScenePath = "Assets/_Project/Scenes/BattleScene.unity";
        private const string BotPrefabPath = "Assets/_Project/Prefabs/Bot_TrauTre.prefab";

        [MenuItem("BoomBa/P09/Build LuckyBox, Spin & 2v2")]
        public static void BuildAll()
        {
            SpineAssetImporterTool.GenerateAllSpineAssets();
            WireLobbyScene();
            WireBattleScene();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[P09Builder] Built LuckyBox, LuckySpin (8π/15f), 2v2 Mode button, and wired BattleScene.botPrefab!");
        }

        private static void WireLobbyScene()
        {
            var scene = EditorSceneManager.OpenScene(LobbyScenePath, OpenSceneMode.Single);
            var lobby = Object.FindFirstObjectByType<LobbySceneController>();
            var canvas = Object.FindFirstObjectByType<Canvas>();
            if (lobby == null || canvas == null) return;

            Sprite slicedBg = AssetDatabase.LoadAssetAtPath<Sprite>(SliceBgPath);
            Color panelColor = new Color(0.063f, 0.125f, 0.200f, 0.97f);

            // Left-side compact utility buttons for LuckyBox & LuckySpin
            if (lobby.luckyBoxButton == null)
                lobby.luckyBoxButton = CreateBtn("LuckyBoxButton", canvas.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_2.png"), "RƯƠNG MAY MẮN", new Vector2(-210, 215), new Vector2(185, 52), 16);
            if (lobby.luckySpinButton == null)
                lobby.luckySpinButton = CreateBtn("LuckySpinButton", canvas.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_1.png"), "VÒNG QUAY", new Vector2(-210, 152), new Vector2(185, 52), 16);

            // Add 2v2 Team mode button on MapSelectPanel
            if (lobby.mapSelectPanel != null && lobby.mapSelectPanel.mode2v2Button == null)
            {
                lobby.mapSelectPanel.mode2v2Button = CreateBtn("Mode2v2", lobby.mapSelectPanel.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_1.png"), "2v2 Team", new Vector2(-190, -230), new Vector2(180, 44), 17);
                EditorUtility.SetDirty(lobby.mapSelectPanel);
            }

            // Build LuckyBoxPanel
            if (lobby.luckyBoxPanel == null)
            {
                var panel = CreateSlicedPanel("LuckyBoxPanel", canvas.transform, slicedBg, panelColor, new Vector2(210, -30), new Vector2(740, 520));
                var lb = panel.AddComponent<LuckyBoxPanelController>();
                CreateTxt("Title", panel.transform, "RƯƠNG MAY MẮN (VÀNG / KIM CƯƠNG)", new Vector2(-20, 222), new Vector2(580, 42), 23, Color.yellow);
                lb.closeButton = CreateBtn("CloseBox", panel.transform, LoadSprite($"{UiRoot}/common/button/btn_close_1.png"), "", new Vector2(330, 228), new Vector2(50, 50), 18);

                // Left column: Gold Chest
                CreateTxt("GoldTitle", panel.transform, "RƯƠNG VÀNG", new Vector2(-175, 130), new Vector2(260, 36), 22, Color.yellow);
                lb.goldFreeText = CreateTxt("GoldFree", panel.transform, "Miễn phí", new Vector2(-175, 88), new Vector2(280, 30), 17, Color.green);
                lb.goldBox1Button = CreateBtn("GoldBox1", panel.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_1.png"), "Mở x1 (10,000 G)", new Vector2(-175, 25), new Vector2(230, 56), 18);
                lb.goldBox10Button = CreateBtn("GoldBox10", panel.transform, LoadSprite($"{UiRoot}/loginscene/btn_1.png"), "Mở x10 (90,000 G)", new Vector2(-175, -50), new Vector2(230, 56), 18);

                // Right column: Gem Chest
                CreateTxt("GemTitle", panel.transform, "RƯƠNG KIM CƯƠNG", new Vector2(175, 130), new Vector2(260, 36), 22, Color.cyan);
                lb.gemFreeText = CreateTxt("GemFree", panel.transform, "Miễn phí", new Vector2(175, 88), new Vector2(280, 30), 17, Color.green);
                lb.gemBox1Button = CreateBtn("GemBox1", panel.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_2.png"), "Mở x1 (50 Gem)", new Vector2(175, 25), new Vector2(230, 56), 18);
                lb.gemBox10Button = CreateBtn("GemBox10", panel.transform, LoadSprite($"{UiRoot}/loginscene/btn_1.png"), "Mở x10 (450 Gem)", new Vector2(175, -50), new Vector2(230, 56), 18);

                lb.resultText = CreateTxt("ResultText", panel.transform, "", new Vector2(0, -165), new Vector2(680, 64), 19, Color.white);
                lb.openGiftVfx = AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>("Assets/BoomBaAssets/Spine/effect/effect_open_gift/item_showing_SkeletonData.asset");
                lb.openChestClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/open_chest.ogg");
                panel.transform.SetAsLastSibling();
                lobby.luckyBoxPanel = lb;
            }

            // Build LuckySpinPanel
            if (lobby.luckySpinPanel == null)
            {
                var panel = CreateSlicedPanel("LuckySpinPanel", canvas.transform, slicedBg, panelColor, new Vector2(210, -30), new Vector2(740, 520));
                var ls = panel.AddComponent<LuckySpinPanelController>();
                CreateTxt("Title", panel.transform, "VÒNG QUAY MAY MẮN (8 Ô — 10 GEM)", new Vector2(-20, 222), new Vector2(580, 42), 23, Color.yellow);
                ls.closeButton = CreateBtn("CloseSpin", panel.transform, LoadSprite($"{UiRoot}/common/button/btn_close_1.png"), "", new Vector2(330, 228), new Vector2(50, 50), 18);

                var wheelGo = new GameObject("SpinWheel");
                wheelGo.transform.SetParent(panel.transform, false);
                var wRt = wheelGo.AddComponent<RectTransform>();
                wRt.anchoredPosition = new Vector2(0, 25);
                wRt.sizeDelta = new Vector2(260, 260);
                var wImg = wheelGo.AddComponent<Image>();
                wImg.sprite = LoadSprite($"{UiRoot}/luckyspin/spin_1.png");
                if (wImg.sprite == null) wImg.sprite = LoadSprite($"{UiRoot}/homescene/circle.png");
                wImg.preserveAspect = true;
                ls.wheelTransform = wRt;

                // Pointer marker at top
                CreateTxt("Pointer", panel.transform, "▼", new Vector2(0, 165), new Vector2(40, 40), 30, Color.yellow);

                ls.spinButton = CreateBtn("DoSpinBtn", panel.transform, LoadSprite($"{UiRoot}/loginscene/btn_1.png"), "QUAY (10 GEM)", new Vector2(0, -145), new Vector2(240, 60), 22);
                ls.statusText = CreateTxt("SpinStatus", panel.transform, "", new Vector2(0, -210), new Vector2(680, 42), 19, Color.cyan);
                ls.spinClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/sm_spinning.ogg");
                ls.resultClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/sm_result.ogg");
                panel.transform.SetAsLastSibling();
                lobby.luckySpinPanel = ls;
            }

            EditorUtility.SetDirty(lobby);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, LobbyScenePath);
        }

        private static void WireBattleScene()
        {
            var scene = EditorSceneManager.OpenScene(BattleScenePath, OpenSceneMode.Single);
            var gm = Object.FindFirstObjectByType<GameManager>();
            if (gm != null)
            {
                gm.botPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(BotPrefabPath);
                EditorUtility.SetDirty(gm);
            }
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, BattleScenePath);
        }

        private static GameObject CreateSlicedPanel(string name, Transform parent, Sprite sp, Color color, Vector2 pos, Vector2 size)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var img = go.AddComponent<Image>();
            img.sprite = sp;
            img.type = Image.Type.Sliced;
            img.color = color;
            return go;
        }

        private static Text CreateTxt(string name, Transform parent, string text, Vector2 pos, Vector2 size, int fontSize, Color color)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var t = go.AddComponent<Text>();
            t.text = text;
            t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            t.fontSize = fontSize;
            t.fontStyle = FontStyle.Bold;
            t.alignment = TextAnchor.MiddleCenter;
            t.color = color;
            var o = go.AddComponent<Outline>();
            o.effectColor = new Color(0f, 0f, 0f, 0.75f);
            return t;
        }

        private static Button CreateBtn(string name, Transform parent, Sprite sp, string label, Vector2 pos, Vector2 size, int fontSize)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var img = go.AddComponent<Image>();
            img.sprite = sp;
            if (sp == null) img.color = new Color(0.2f, 0.55f, 0.85f, 1f);
            var btn = go.AddComponent<Button>();
            btn.targetGraphic = img;
            if (!string.IsNullOrEmpty(label))
                CreateTxt("Label", go.transform, label, Vector2.zero, size - new Vector2(10, 6), fontSize, Color.white);
            return btn;
        }

        private static Sprite LoadSprite(string path) => AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
}
#endif
