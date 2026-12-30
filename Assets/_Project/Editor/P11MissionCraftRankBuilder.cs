#if UNITY_EDITOR
using BoomBa.Core;
using BoomBa.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.Editor
{
    public static class P11MissionCraftRankBuilder
    {
        private const string UiRoot = "Assets/BoomBaAssets/UI_Original";
        private const string SliceBgPath = "Assets/BoomBaAssets/UI_Original/equipscene/bgr_item_lable.png";
        private const string LobbyScenePath = "Assets/_Project/Scenes/LobbyScene.unity";

        [MenuItem("BoomBa/P11/Build Mission, Craft & Rank UI")]
        public static void BuildAll()
        {
            var scene = EditorSceneManager.OpenScene(LobbyScenePath, OpenSceneMode.Single);
            var lobby = Object.FindFirstObjectByType<LobbySceneController>();
            var canvas = Object.FindFirstObjectByType<Canvas>();
            if (lobby == null || canvas == null) return;

            Sprite slicedBg = AssetDatabase.LoadAssetAtPath<Sprite>(SliceBgPath);
            Color panelColor = new Color(0.063f, 0.125f, 0.200f, 0.97f);

            // Rank badge sprites (Rank_1..7)
            var badges = new Sprite[7];
            for (int i = 0; i < 7; i++)
                badges[i] = LoadSprite($"{UiRoot}/common/titlerankname/Rank_{i + 1}.png");
            lobby.rankBadgeSprites = badges;

            if (lobby.missionButton == null)
            {
                lobby.missionButton = CreateBtn("MissionButton", canvas.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_1.png"), "NHIỆM VỤ", new Vector2(-460, -205), new Vector2(170, 42), 15);
                var dotGo = new GameObject("RedDot");
                dotGo.transform.SetParent(lobby.missionButton.transform, false);
                var dRt = dotGo.AddComponent<RectTransform>();
                dRt.anchoredPosition = new Vector2(74, 15);
                dRt.sizeDelta = new Vector2(16, 16);
                var dImg = dotGo.AddComponent<Image>();
                dImg.color = Color.red;
                lobby.missionRedDot = dotGo;
            }
            if (lobby.craftButton == null)
                lobby.craftButton = CreateBtn("CraftButton", canvas.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_2.png"), "CHẾ TẠO", new Vector2(-210, -205), new Vector2(145, 42), 15);

            // MissionPanel
            if (lobby.missionPanel == null)
            {
                var panel = CreateSlicedPanel("MissionPanel", canvas.transform, slicedBg, panelColor, new Vector2(210, -30), new Vector2(740, 520));
                var mp = panel.AddComponent<MissionPanelController>();
                CreateTxt("Title", panel.transform, "NHIỆM VỤ HÀNG NGÀY", new Vector2(-20, 222), new Vector2(560, 42), 24, Color.yellow);
                mp.closeButton = CreateBtn("CloseMission", panel.transform, LoadSprite($"{UiRoot}/common/button/btn_close_1.png"), "", new Vector2(330, 228), new Vector2(50, 50), 18);
                mp.completeBtnSprite = LoadSprite($"{UiRoot}/common/button/btn_type1_1.png");
                mp.incompleteBtnSprite = LoadSprite($"{UiRoot}/common/button/btn_type1_2.png");
                mp.getGoldClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/GetGold.ogg");

                mp.missionTitleTexts = new Text[5];
                mp.claimButtons = new Button[5];
                for (int i = 0; i < 5; i++)
                {
                    float y = 140f - i * 68f;
                    var t = CreateTxt($"MTitle_{i}", panel.transform, MissionManager.Missions[i].title, new Vector2(-105, y), new Vector2(440, 46), 17, Color.white);
                    t.alignment = TextAnchor.MiddleLeft;
                    mp.missionTitleTexts[i] = t;
                    mp.claimButtons[i] = CreateBtn($"MClaim_{i}", panel.transform, mp.incompleteBtnSprite, "0/1", new Vector2(225, y), new Vector2(165, 46), 16);
                }
                mp.statusText = CreateTxt("MStatus", panel.transform, "", new Vector2(0, -210), new Vector2(680, 40), 18, Color.green);
                panel.transform.SetAsLastSibling();
                lobby.missionPanel = mp;
            }

            // CraftPanel
            if (lobby.craftPanel == null)
            {
                var panel = CreateSlicedPanel("CraftPanel", canvas.transform, slicedBg, panelColor, new Vector2(210, -30), new Vector2(740, 520));
                var cp = panel.AddComponent<CraftPanelController>();
                CreateTxt("Title", panel.transform, "CHẾ TẠO NGUYÊN LIỆU (GRAFT 3 → 1)", new Vector2(-20, 222), new Vector2(580, 42), 23, Color.yellow);
                cp.closeButton = CreateBtn("CloseCraft", panel.transform, LoadSprite($"{UiRoot}/common/button/btn_close_1.png"), "", new Vector2(330, 228), new Vector2(50, 50), 18);
                cp.inventoryText = CreateTxt("CraftInv", panel.transform, "", new Vector2(0, 95), new Vector2(660, 140), 19, Color.white);
                cp.craftTier1To2Button = CreateBtn("Craft1To2", panel.transform, LoadSprite($"{UiRoot}/loginscene/btn_1.png"), "GHÉP 3× Bậc 1 → Bậc 2", new Vector2(-165, -45), new Vector2(280, 56), 17);
                cp.craftTier2To3Button = CreateBtn("Craft2To3", panel.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_1.png"), "GHÉP 3× Bậc 2 → Bậc 3", new Vector2(165, -45), new Vector2(280, 56), 17);
                cp.buyTier1Button = CreateBtn("BuyTier1", panel.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_2.png"), "MUA 3× Bậc 1 (3,000 G)", new Vector2(0, -125), new Vector2(280, 52), 17);
                cp.feedbackText = CreateTxt("CraftFeedback", panel.transform, "", new Vector2(0, -195), new Vector2(680, 44), 19, Color.green);
                cp.openChestClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/open_chest.ogg");
                panel.transform.SetAsLastSibling();
                lobby.craftPanel = cp;
            }

            EditorUtility.SetDirty(lobby);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, LobbyScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[P11Builder] Built MissionPanel (red dot + 3 states), CraftPanel (3->1), and RankSystem in LobbyScene!");
        }

        private static GameObject CreateSlicedPanel(string name, Transform parent, Sprite sp, Color color, Vector2 pos, Vector2 size)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = pos; rt.sizeDelta = size;
            var img = go.AddComponent<Image>();
            img.sprite = sp; img.type = Image.Type.Sliced; img.color = color;
            return go;
        }

        private static Text CreateTxt(string name, Transform parent, string text, Vector2 pos, Vector2 size, int fontSize, Color color)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = pos; rt.sizeDelta = size;
            var t = go.AddComponent<Text>();
            t.text = text; t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            t.fontSize = fontSize; t.fontStyle = FontStyle.Bold;
            t.alignment = TextAnchor.MiddleCenter; t.color = color;
            var o = go.AddComponent<Outline>(); o.effectColor = new Color(0f, 0f, 0f, 0.75f);
            return t;
        }

        private static Button CreateBtn(string name, Transform parent, Sprite sp, string label, Vector2 pos, Vector2 size, int fontSize)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = pos; rt.sizeDelta = size;
            var img = go.AddComponent<Image>();
            img.sprite = sp; if (sp == null) img.color = new Color(0.2f, 0.55f, 0.85f, 1f);
            var btn = go.AddComponent<Button>(); btn.targetGraphic = img;
            if (!string.IsNullOrEmpty(label)) CreateTxt("Label", go.transform, label, Vector2.zero, size - new Vector2(10, 6), fontSize, Color.white);
            return btn;
        }

        private static Sprite LoadSprite(string path) => AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
}
#endif
