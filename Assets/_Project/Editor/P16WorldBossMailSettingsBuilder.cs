#if UNITY_EDITOR
using BoomBa.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.Editor
{
    public static class P16WorldBossMailSettingsBuilder
    {
        private const string UiRoot = "Assets/BoomBaAssets/UI_Original";
        private const string SliceBgPath = "Assets/BoomBaAssets/UI_Original/equipscene/bgr_item_lable.png";
        private const string LobbyScenePath = "Assets/_Project/Scenes/LobbyScene.unity";

        [MenuItem("BoomBa/P16/Build WorldBoss, Mail & Settings UI")]
        public static void BuildAll()
        {
            var scene = EditorSceneManager.OpenScene(LobbyScenePath, OpenSceneMode.Single);
            var lobby = Object.FindFirstObjectByType<LobbySceneController>();
            var canvas = Object.FindFirstObjectByType<Canvas>();
            if (lobby == null || canvas == null) return;

            Sprite slicedBg = AssetDatabase.LoadAssetAtPath<Sprite>(SliceBgPath);
            Color panelColor = new Color(0.063f, 0.125f, 0.200f, 0.97f);
            Color slotColor = new Color(0.118f, 0.208f, 0.302f, 0.95f);

            if (lobby.worldBossButton == null)
                lobby.worldBossButton = CreateBtn("WorldBossBtn", canvas.transform, LoadSprite($"{UiRoot}/loginscene/btn_1.png"), "BOSS THẾ GIỚI", new Vector2(-40, -255), new Vector2(155, 42), 14);
            if (lobby.mailButton == null)
            {
                lobby.mailButton = CreateBtn("MailBtn", canvas.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_2.png"), "HỘP THƯ", new Vector2(-40, -305), new Vector2(155, 42), 14);
                var dotGo = new GameObject("MailRedDot");
                dotGo.transform.SetParent(lobby.mailButton.transform, false);
                var dRt = dotGo.AddComponent<RectTransform>(); dRt.anchoredPosition = new Vector2(68, 15); dRt.sizeDelta = new Vector2(16, 16);
                dotGo.AddComponent<Image>().color = Color.red;
                lobby.mailRedDot = dotGo;
            }
            if (lobby.settingsButton == null)
                lobby.settingsButton = CreateBtn("SettingsBtn", canvas.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_1.png"), "CÀI ĐẶT", new Vector2(540, 305), new Vector2(120, 44), 15);

            // 1. WorldBossPanel
            if (lobby.worldBossPanel == null)
            {
                var panel = CreateSlicedPanel("WorldBossPanel", canvas.transform, slicedBg, panelColor, new Vector2(210, -30), new Vector2(740, 520));
                var wb = panel.AddComponent<WorldBossPanelController>();
                CreateTxt("Title", panel.transform, "BOSS THẾ GIỚI (ĐUA SÁT THƯƠNG 60s)", new Vector2(-20, 222), new Vector2(580, 42), 23, Color.yellow);
                wb.closeButton = CreateBtn("CloseWb", panel.transform, LoadSprite($"{UiRoot}/common/button/btn_close_1.png"), "", new Vector2(330, 228), new Vector2(50, 50), 18);
                wb.infoText = CreateTxt("WbInfo", panel.transform, "", new Vector2(0, 125), new Vector2(680, 110), 17, Color.white);
                wb.leaderboardText = CreateTxt("WbTop5", panel.transform, "", new Vector2(0, -35), new Vector2(620, 180), 19, Color.cyan);
                wb.startBossButton = CreateBtn("StartWbBtn", panel.transform, LoadSprite($"{UiRoot}/loginscene/btn_1.png"), "KHIÊU CHIẾN BOSS TG!", new Vector2(0, -195), new Vector2(300, 62), 21);
                panel.transform.SetAsLastSibling();
                lobby.worldBossPanel = wb;
            }

            // 2. MailPanel
            if (lobby.mailPanel == null)
            {
                var panel = CreateSlicedPanel("MailPanel", canvas.transform, slicedBg, panelColor, new Vector2(210, -30), new Vector2(740, 520));
                var mp = panel.AddComponent<MailPanelController>();
                CreateTxt("Title", panel.transform, "HỘP THƯ (MAIL)", new Vector2(-20, 222), new Vector2(520, 42), 24, Color.yellow);
                mp.closeButton = CreateBtn("CloseMail", panel.transform, LoadSprite($"{UiRoot}/common/button/btn_close_1.png"), "", new Vector2(330, 228), new Vector2(50, 50), 18);

                mp.mailRowButtons = new Button[5];
                mp.mailRowTexts = new Text[5];
                for (int i = 0; i < 5; i++)
                {
                    var b = CreateBtn($"MailRow_{i}", panel.transform, slicedBg, $"Thư {i + 1}", new Vector2(-200, 130 - i * 68), new Vector2(280, 56), 16);
                    var img = b.GetComponent<Image>(); img.type = Image.Type.Sliced; img.color = slotColor;
                    mp.mailRowButtons[i] = b;
                    mp.mailRowTexts[i] = b.GetComponentInChildren<Text>();
                }
                mp.selectedMailBodyText = CreateTxt("MailBody", panel.transform, "", new Vector2(155, 25), new Vector2(360, 260), 17, Color.white);
                mp.claimSelectedButton = CreateBtn("ClaimMail", panel.transform, LoadSprite($"{UiRoot}/loginscene/btn_1.png"), "NHẬN QUÀ THƯ", new Vector2(155, -175), new Vector2(240, 54), 19);
                mp.getGoldClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/GetGold.ogg");
                panel.transform.SetAsLastSibling();
                lobby.mailPanel = mp;
            }

            // 3. SettingsPopup
            if (lobby.settingsPanel == null)
            {
                var panel = CreateSlicedPanel("SettingsPopup", canvas.transform, slicedBg, panelColor, new Vector2(210, -30), new Vector2(740, 520));
                var sp = panel.AddComponent<SettingsPopupController>();
                CreateTxt("Title", panel.transform, "CÀI ĐẶT & GIFTCODE", new Vector2(-20, 222), new Vector2(520, 42), 24, Color.yellow);
                sp.closeButton = CreateBtn("CloseSettings", panel.transform, LoadSprite($"{UiRoot}/common/button/btn_close_1.png"), "", new Vector2(330, 228), new Vector2(50, 50), 18);

                sp.musicToggleButton = CreateBtn("SetMusic", panel.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_1.png"), "Nhạc nền: BẬT", new Vector2(-165, 125), new Vector2(280, 54), 18);
                sp.sfxToggleButton = CreateBtn("SetSfx", panel.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_1.png"), "Âm thanh SFX: BẬT", new Vector2(165, 125), new Vector2(280, 54), 18);
                sp.joystickModeButton = CreateBtn("SetJoy", panel.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_2.png"), "Điều khiển: Joystick", new Vector2(-165, 50), new Vector2(280, 54), 18);
                sp.displayNameButton = CreateBtn("SetName", panel.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_2.png"), "Hiện tên: BẬT", new Vector2(165, 50), new Vector2(280, 54), 18);

                // Giftcode InputField
                var inGo = CreateSlicedPanel("GiftcodeInput", panel.transform, LoadSprite($"{UiRoot}/loginscene/round_rect.png"), Color.white, new Vector2(-95, -55), new Vector2(340, 50));
                var inp = inGo.AddComponent<InputField>();
                var ph = CreateTxt("Placeholder", inGo.transform, "Nhập Giftcode (BOOMBA2026)...", Vector2.zero, new Vector2(310, 40), 17, new Color(0.35f, 0.35f, 0.35f, 0.8f));
                var it = CreateTxt("Text", inGo.transform, "", Vector2.zero, new Vector2(310, 40), 19, Color.black);
                inp.placeholder = ph; inp.textComponent = it;
                sp.giftcodeInput = inp;

                sp.redeemCodeButton = CreateBtn("RedeemBtn", panel.transform, LoadSprite($"{UiRoot}/loginscene/btn_1.png"), "ĐỔI MÃ", new Vector2(195, -55), new Vector2(180, 54), 19);
                sp.feedbackText = CreateTxt("Feedback", panel.transform, "", new Vector2(0, -118), new Vector2(680, 40), 18, Color.green);
                sp.logoutButton = CreateBtn("LogoutBtn", panel.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_2.png"), "ĐĂNG XUẤT VỀ LOGIN", new Vector2(0, -195), new Vector2(280, 54), 18);
                sp.getGoldClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/GetGold.ogg");
                panel.transform.SetAsLastSibling();
                lobby.settingsPanel = sp;
            }

            EditorUtility.SetDirty(lobby);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, LobbyScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[P16Builder] Built WorldBossPanel, MailPanel (with red dot), and SettingsPopup (Giftcode BOOMBA2026) in LobbyScene!");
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
