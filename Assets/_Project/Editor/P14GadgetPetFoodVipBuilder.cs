#if UNITY_EDITOR
using BoomBa.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.Editor
{
    public static class P14GadgetPetFoodVipBuilder
    {
        private const string UiRoot = "Assets/BoomBaAssets/UI_Original";
        private const string SliceBgPath = "Assets/BoomBaAssets/UI_Original/equipscene/bgr_item_lable.png";
        private const string LobbyScenePath = "Assets/_Project/Scenes/LobbyScene.unity";

        [MenuItem("BoomBa/P14/Build Gadget, PetFood & VIP UI")]
        public static void BuildAll()
        {
            var scene = EditorSceneManager.OpenScene(LobbyScenePath, OpenSceneMode.Single);
            var lobby = Object.FindFirstObjectByType<LobbySceneController>();
            var canvas = Object.FindFirstObjectByType<Canvas>();
            if (lobby == null || canvas == null) return;

            Sprite slicedBg = AssetDatabase.LoadAssetAtPath<Sprite>(SliceBgPath);
            Color panelColor = new Color(0.063f, 0.125f, 0.200f, 0.97f);
            Color slotColor = new Color(0.118f, 0.208f, 0.302f, 0.95f);

            // Compact bottom-left row for Gadget / PetFood / VIP
            if (lobby.gadgetButton == null)
                lobby.gadgetButton = CreateBtn("GadgetButton", canvas.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_1.png"), "PHỤ KIỆN (6)", new Vector2(-210, -255), new Vector2(145, 42), 14);
            if (lobby.petFoodButton == null)
                lobby.petFoodButton = CreateBtn("PetFoodButton", canvas.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_2.png"), "CHO PET ĂN", new Vector2(-210, -305), new Vector2(145, 42), 14);
            if (lobby.vipButton == null)
                lobby.vipButton = CreateBtn("VipButton", canvas.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_1.png"), "QUYỀN LỢI VIP", new Vector2(-460, -255), new Vector2(170, 42), 15);

            // 1. GadgetPanel (6 Slots)
            if (lobby.gadgetPanel == null)
            {
                var panel = CreateSlicedPanel("GadgetPanel", canvas.transform, slicedBg, panelColor, new Vector2(210, -30), new Vector2(740, 520));
                var gp = panel.AddComponent<GadgetPanelController>();
                CreateTxt("Title", panel.transform, "PHỤ KIỆN 6 Ô (GADGET)", new Vector2(-20, 222), new Vector2(560, 42), 24, Color.yellow);
                gp.closeButton = CreateBtn("CloseGadget", panel.transform, LoadSprite($"{UiRoot}/common/button/btn_close_1.png"), "", new Vector2(330, 228), new Vector2(50, 50), 18);

                gp.bgrUnlockedSprite = LoadSprite($"{UiRoot}/equipscene/gadget_bgr.png");
                gp.bgrLockedSprite = LoadSprite($"{UiRoot}/equipscene/gadget_lock.png");
                gp.slotButtons = new Button[6];
                gp.slotLabels = new Text[6];
                gp.slotBgImages = new Image[6];

                for (int i = 0; i < 6; i++)
                {
                    int col = i % 3;
                    int row = i / 3;
                    Vector2 pos = new Vector2(-205 + col * 205, 110 - row * 120);
                    var b = CreateBtn($"GadgetSlot_{i + 1}", panel.transform, slicedBg, $"Ô {i + 1}", pos, new Vector2(185, 100), 16);
                    var img = b.GetComponent<Image>();
                    img.type = Image.Type.Sliced;
                    img.color = slotColor;
                    gp.slotButtons[i] = b;
                    gp.slotBgImages[i] = img;
                    gp.slotLabels[i] = b.GetComponentInChildren<Text>();
                }

                gp.detailText = CreateTxt("Detail", panel.transform, "", new Vector2(0, -125), new Vector2(690, 72), 17, Color.white);
                gp.equipToggleButton = CreateBtn("EquipToggle", panel.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_1.png"), "GẮN PHỤ KIỆN", new Vector2(-145, -205), new Vector2(230, 52), 18);
                gp.upgradeGadgetButton = CreateBtn("UpgradeGadget", panel.transform, LoadSprite($"{UiRoot}/loginscene/btn_1.png"), "NÂNG CẤP", new Vector2(145, -205), new Vector2(230, 52), 18);
                gp.levelUpClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/levelUp.ogg");
                panel.transform.SetAsLastSibling();
                lobby.gadgetPanel = gp;
            }

            // 2. PetFoodPanel
            if (lobby.petFoodPanel == null)
            {
                var panel = CreateSlicedPanel("PetFoodPanel", canvas.transform, slicedBg, panelColor, new Vector2(210, -30), new Vector2(740, 520));
                var pf = panel.AddComponent<PetFoodPanelController>();
                CreateTxt("Title", panel.transform, "CHO PET ĂN TRÁI CÂY (MAX LV.30)", new Vector2(-20, 222), new Vector2(580, 42), 23, Color.yellow);
                pf.closeButton = CreateBtn("ClosePetFood", panel.transform, LoadSprite($"{UiRoot}/common/button/btn_close_1.png"), "", new Vector2(330, 228), new Vector2(50, 50), 18);
                pf.petInfoText = CreateTxt("PetInfo", panel.transform, "THÚ CƯNG", new Vector2(0, 165), new Vector2(680, 36), 19, Color.cyan);

                pf.fruitButtons = new Button[8];
                pf.fruitLabels = new Text[8];
                for (int i = 0; i < 8; i++)
                {
                    int col = i % 4;
                    int row = i / 4;
                    Vector2 pos = new Vector2(-240 + col * 160, 70 - row * 115);
                    var b = CreateBtn($"Fruit_{i + 1}", panel.transform, slicedBg, $"Quả {i + 1}", pos, new Vector2(146, 98), 15);
                    var img = b.GetComponent<Image>();
                    img.type = Image.Type.Sliced;
                    img.color = slotColor;
                    pf.fruitButtons[i] = b;
                    pf.fruitLabels[i] = b.GetComponentInChildren<Text>();
                }

                pf.pendingSummaryText = CreateTxt("Pending", panel.transform, "", new Vector2(0, -135), new Vector2(680, 44), 17, Color.yellow);
                pf.confirmButton = CreateBtn("ConfirmFeed", panel.transform, LoadSprite($"{UiRoot}/loginscene/btn_1.png"), "XÁC NHẬN", new Vector2(-135, -205), new Vector2(220, 52), 20);
                pf.cancelButton = CreateBtn("CancelFeed", panel.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_2.png"), "HỦY (HOÀN TRẢ)", new Vector2(135, -205), new Vector2(220, 52), 18);
                pf.levelUpClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/levelUp.ogg");
                panel.transform.SetAsLastSibling();
                lobby.petFoodPanel = pf;
            }

            // 3. VipBenefitPanel
            if (lobby.vipPanel == null)
            {
                var panel = CreateSlicedPanel("VipBenefitPanel", canvas.transform, slicedBg, panelColor, new Vector2(210, -30), new Vector2(740, 520));
                var vp = panel.AddComponent<VipBenefitPanelController>();
                vp.headerText = CreateTxt("VipHeader", panel.transform, "QUYỀN LỢI VIP", new Vector2(-20, 218), new Vector2(620, 44), 21, new Color(0.992f, 0.898f, 0.286f, 1f));
                vp.closeButton = CreateBtn("CloseVip", panel.transform, LoadSprite($"{UiRoot}/common/button/btn_close_1.png"), "", new Vector2(330, 228), new Vector2(50, 50), 18);

                vp.benefitsText = CreateTxt("VipBenefits", panel.transform, "", new Vector2(0, 25), new Vector2(670, 270), 19, new Color(0.992f, 0.898f, 0.286f, 1f));
                vp.benefitsText.alignment = TextAnchor.MiddleLeft;
                vp.statusText = CreateTxt("VipStatus", panel.transform, "", new Vector2(0, -135), new Vector2(680, 40), 17, Color.white);

                vp.prevVipButton = CreateBtn("PrevVip", panel.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_2.png"), "< VIP TRƯỚC", new Vector2(-220, -205), new Vector2(165, 50), 16);
                vp.claimGiftButton = CreateBtn("ClaimVip", panel.transform, LoadSprite($"{UiRoot}/loginscene/btn_1.png"), "NHẬN QUÀ VIP", new Vector2(0, -205), new Vector2(220, 54), 19);
                vp.nextVipButton = CreateBtn("NextVip", panel.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_1.png"), "VIP SAU >", new Vector2(220, -205), new Vector2(165, 50), 16);
                vp.getGoldClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/GetGold.ogg");
                panel.transform.SetAsLastSibling();
                lobby.vipPanel = vp;
            }

            EditorUtility.SetDirty(lobby);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, LobbyScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[P14Builder] Built GadgetPanel (6 slots), PetFoodPanel (whitelist + Max Lv30), and VipBenefitPanel (#FDE549) in LobbyScene!");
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
