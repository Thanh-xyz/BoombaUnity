#if UNITY_EDITOR
using BoomBa.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.Editor
{
    public static class P13SlotShopBuilder
    {
        private const string UiRoot = "Assets/BoomBaAssets/UI_Original";
        private const string SliceBgPath = "Assets/BoomBaAssets/UI_Original/equipscene/bgr_item_lable.png";
        private const string LobbyScenePath = "Assets/_Project/Scenes/LobbyScene.unity";

        [MenuItem("BoomBa/P13/Build SlotMachine & Shop UI")]
        public static void BuildAll()
        {
            var scene = EditorSceneManager.OpenScene(LobbyScenePath, OpenSceneMode.Single);
            var lobby = Object.FindFirstObjectByType<LobbySceneController>();
            var canvas = Object.FindFirstObjectByType<Canvas>();
            if (lobby == null || canvas == null) return;

            Sprite slicedBg = AssetDatabase.LoadAssetAtPath<Sprite>(SliceBgPath);
            Color panelColor = new Color(0.063f, 0.125f, 0.200f, 0.97f);
            Color slotColor = new Color(0.118f, 0.208f, 0.302f, 0.95f);

            if (lobby.slotMachineButton == null)
                lobby.slotMachineButton = CreateBtn("SlotMachineBtn", canvas.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_1.png"), "SLOT 3 CUỘN", new Vector2(-40, 215), new Vector2(145, 52), 15);
            if (lobby.shopButton == null)
                lobby.shopButton = CreateBtn("ShopBtn", canvas.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_2.png"), "CỬA HÀNG", new Vector2(-40, 152), new Vector2(145, 52), 15);

            // SlotMachinePanel
            if (lobby.slotMachinePanel == null)
            {
                var panel = CreateSlicedPanel("SlotMachinePanel", canvas.transform, slicedBg, panelColor, new Vector2(210, -30), new Vector2(740, 520));
                var sm = panel.AddComponent<SlotMachinePanelController>();
                CreateTxt("Title", panel.transform, "MÁY SLOT MACHINE (3 CUỘN)", new Vector2(-20, 222), new Vector2(560, 42), 24, Color.yellow);
                sm.closeButton = CreateBtn("CloseSlot", panel.transform, LoadSprite($"{UiRoot}/common/button/btn_close_1.png"), "", new Vector2(330, 228), new Vector2(50, 50), 18);
                sm.jackpotText = CreateTxt("Jackpot", panel.transform, "JACKPOT: 5,000 GEM", new Vector2(0, 165), new Vector2(560, 38), 22, Color.cyan);

                sm.reelTexts = new Text[3];
                for (int r = 0; r < 3; r++)
                {
                    var box = CreateSlicedPanel($"Reel_{r + 1}", panel.transform, slicedBg, slotColor, new Vector2(-180 + r * 180, 55), new Vector2(160, 120));
                    sm.reelTexts[r] = CreateTxt("Sym", box.transform, "Số 7", Vector2.zero, new Vector2(150, 100), 22, Color.yellow);
                }

                sm.betText = CreateTxt("BetTxt", panel.transform, "Cược: 10 Gem", new Vector2(0, -45), new Vector2(460, 36), 20, Color.white);
                sm.minusBetButton = CreateBtn("MinusBet", panel.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_2.png"), "-10", new Vector2(-220, -105), new Vector2(110, 48), 18);
                sm.plusBetButton = CreateBtn("PlusBet", panel.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_2.png"), "+10", new Vector2(-95, -105), new Vector2(110, 48), 18);
                sm.maxBetButton = CreateBtn("MaxBet", panel.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_1.png"), "MAX", new Vector2(30, -105), new Vector2(110, 48), 18);
                sm.spinButton = CreateBtn("SpinBtn", panel.transform, LoadSprite($"{UiRoot}/loginscene/btn_1.png"), "QUAY!", new Vector2(200, -105), new Vector2(190, 56), 22);
                sm.resultText = CreateTxt("Result", panel.transform, "", new Vector2(0, -185), new Vector2(680, 44), 20, Color.green);

                sm.betClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/sm_bet.ogg");
                sm.spinClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/sm_spinning.ogg");
                sm.resultClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/sm_result.ogg");
                sm.cashoutClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/sm_cashout.ogg");
                sm.stopReelClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/popsicle_breaker.ogg");
                panel.transform.SetAsLastSibling();
                lobby.slotMachinePanel = sm;
            }

            // ShopAndSellPanel
            if (lobby.shopPanel == null)
            {
                var panel = CreateSlicedPanel("ShopAndSellPanel", canvas.transform, slicedBg, panelColor, new Vector2(210, -30), new Vector2(740, 520));
                var sp = panel.AddComponent<ShopAndSellPanelController>();
                sp.tabBuyButton = CreateBtn("TabBuy", panel.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_1.png"), "CỬA HÀNG (MUA)", new Vector2(-130, 215), new Vector2(230, 48), 18);
                sp.tabSellButton = CreateBtn("TabSell", panel.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_2.png"), "THANH LÝ (BÁN)", new Vector2(130, 215), new Vector2(230, 48), 18);
                sp.closeButton = CreateBtn("CloseShop", panel.transform, LoadSprite($"{UiRoot}/common/button/btn_close_1.png"), "", new Vector2(330, 228), new Vector2(50, 50), 18);

                sp.rowTexts = new Text[4];
                sp.rowActionButtons = new Button[4];
                for (int i = 0; i < 4; i++)
                {
                    float y = 120f - i * 78f;
                    var t = CreateTxt($"Row_{i}", panel.transform, "", new Vector2(-95, y), new Vector2(460, 50), 18, Color.white);
                    t.alignment = TextAnchor.MiddleLeft;
                    sp.rowTexts[i] = t;
                    sp.rowActionButtons[i] = CreateBtn($"Act_{i}", panel.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_1.png"), "MUA x1", new Vector2(235, y), new Vector2(145, 48), 17);
                }
                sp.statusText = CreateTxt("ShopStatus", panel.transform, "", new Vector2(0, -205), new Vector2(680, 42), 19, Color.yellow);
                sp.cashClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/GetGold.ogg");
                panel.transform.SetAsLastSibling();
                lobby.shopPanel = sp;
            }

            EditorUtility.SetDirty(lobby);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, LobbyScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[P13Builder] Built SlotMachinePanel (3 reels) and ShopAndSellPanel in LobbyScene!");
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
