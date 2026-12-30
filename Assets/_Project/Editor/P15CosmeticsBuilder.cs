#if UNITY_EDITOR
using BoomBa.UI;
using Spine.Unity;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.Editor
{
    public static class P15CosmeticsBuilder
    {
        private const string UiRoot = "Assets/BoomBaAssets/UI_Original";
        private const string SliceBgPath = "Assets/BoomBaAssets/UI_Original/equipscene/bgr_item_lable.png";
        private const string LobbyScenePath = "Assets/_Project/Scenes/LobbyScene.unity";

        [MenuItem("BoomBa/P15/Build Skin, Symbol & Stone UI")]
        public static void BuildAll()
        {
            var scene = EditorSceneManager.OpenScene(LobbyScenePath, OpenSceneMode.Single);
            var lobby = Object.FindFirstObjectByType<LobbySceneController>();
            var canvas = Object.FindFirstObjectByType<Canvas>();
            if (lobby == null || canvas == null) return;

            Sprite slicedBg = AssetDatabase.LoadAssetAtPath<Sprite>(SliceBgPath);
            Color panelColor = new Color(0.063f, 0.125f, 0.200f, 0.97f);
            Color slotColor = new Color(0.118f, 0.208f, 0.302f, 0.95f);

            if (lobby.cosmeticButton == null)
                lobby.cosmeticButton = CreateBtn("CosmeticBtn", canvas.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_1.png"), "THỜI TRANG / ĐÁ", new Vector2(-40, -205), new Vector2(155, 42), 14);

            if (lobby.cosmeticPanel == null)
            {
                var panel = CreateSlicedPanel("SkinSymbolStonePanel", canvas.transform, slicedBg, panelColor, new Vector2(210, -30), new Vector2(740, 520));
                var cp = panel.AddComponent<SkinSymbolStonePanelController>();
                cp.tabSkinButton = CreateBtn("TabSkin", panel.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_1.png"), "TRANG PHỤC", new Vector2(-200, 215), new Vector2(180, 48), 17);
                cp.tabSymbolButton = CreateBtn("TabSymbol", panel.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_2.png"), "DANH HIỆU", new Vector2(0, 215), new Vector2(180, 48), 17);
                cp.tabStoneButton = CreateBtn("TabStone", panel.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_1.png"), "ĐÁ KHẢM", new Vector2(200, 215), new Vector2(180, 48), 17);
                cp.closeButton = CreateBtn("CloseCosmetic", panel.transform, LoadSprite($"{UiRoot}/common/button/btn_close_1.png"), "", new Vector2(330, 228), new Vector2(50, 50), 18);

                cp.optionButtons = new Button[4];
                cp.optionLabels = new Text[4];
                for (int i = 0; i < 4; i++)
                {
                    int col = i % 2;
                    int row = i / 2;
                    Vector2 pos = new Vector2(-170 + col * 340, 85 - row * 125);
                    var b = CreateBtn($"Opt_{i}", panel.transform, slicedBg, $"Mục {i + 1}", pos, new Vector2(310, 102), 18);
                    var img = b.GetComponent<Image>(); img.type = Image.Type.Sliced; img.color = slotColor;
                    cp.optionButtons[i] = b;
                    cp.optionLabels[i] = b.GetComponentInChildren<Text>();
                }

                cp.summaryText = CreateTxt("Summary", panel.transform, "", new Vector2(0, -175), new Vector2(680, 72), 19, Color.yellow);
                cp.hero1SkinSkeletons = new[]
                {
                    AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>("Assets/BoomBaAssets/Spine/hero/1/Player1_SkeletonData.asset"),
                    AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>("Assets/BoomBaAssets/Spine/hero/2/Player2_SkeletonData.asset"),
                    AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>("Assets/BoomBaAssets/Spine/hero/3/Player3_SkeletonData.asset"),
                    AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>("Assets/BoomBaAssets/Spine/hero/4/Player4_SkeletonData.asset"),
                };
                panel.transform.SetAsLastSibling();
                lobby.cosmeticPanel = cp;
            }

            EditorUtility.SetDirty(lobby);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, LobbyScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[P15Builder] Built SkinSymbolStonePanel (3 tabs) in LobbyScene!");
        }

        private static GameObject CreateSlicedPanel(string name, Transform parent, Sprite sp, Color color, Vector2 pos, Vector2 size)
        {
            var go = new GameObject(name); go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = size;
            var img = go.AddComponent<Image>(); img.sprite = sp; img.type = Image.Type.Sliced; img.color = color;
            return go;
        }

        private static Text CreateTxt(string name, Transform parent, string text, Vector2 pos, Vector2 size, int fontSize, Color color)
        {
            var go = new GameObject(name); go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = size;
            var t = go.AddComponent<Text>(); t.text = text; t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            t.fontSize = fontSize; t.fontStyle = FontStyle.Bold; t.alignment = TextAnchor.MiddleCenter; t.color = color;
            var o = go.AddComponent<Outline>(); o.effectColor = new Color(0f, 0f, 0f, 0.75f);
            return t;
        }

        private static Button CreateBtn(string name, Transform parent, Sprite sp, string label, Vector2 pos, Vector2 size, int fontSize)
        {
            var go = new GameObject(name); go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = size;
            var img = go.AddComponent<Image>(); img.sprite = sp; if (sp == null) img.color = new Color(0.2f, 0.55f, 0.85f, 1f);
            var btn = go.AddComponent<Button>(); btn.targetGraphic = img;
            if (!string.IsNullOrEmpty(label)) CreateTxt("Label", go.transform, label, Vector2.zero, size - new Vector2(10, 6), fontSize, Color.white);
            return btn;
        }

        private static Sprite LoadSprite(string path) => AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
}
#endif
