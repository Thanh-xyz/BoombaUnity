#if UNITY_EDITOR
using System.IO;
using BoomBa.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.Editor
{
    public static class EventsAndQuickMenuBuilder
    {
        private const string LobbyScenePath = "Assets/_Project/Scenes/LobbyScene.unity";
        private const string UiRoot = "Assets/BoomBaAssets/UI_Original";
        private const string FirstRechargeSrc = "/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/inform/first_recharge.png";
        private const string FirstRechargeDst = "Assets/BoomBaAssets/UI_Original/inform/first_recharge.png";

        [MenuItem("BoomBa/Vertical Slices/Build VS04 Events FirstRecharge & QuickMenu")]
        public static void BuildVS04()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogError("[VS04] Stop Play Mode before running EventsAndQuickMenuBuilder!");
                return;
            }

            // Ensure first_recharge.png exists (PNG only, never .meta)
            if (!File.Exists(FirstRechargeDst) && File.Exists(FirstRechargeSrc))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(FirstRechargeDst));
                File.Copy(FirstRechargeSrc, FirstRechargeDst, true);
            }
            AssetDatabase.ImportAsset(FirstRechargeDst, ImportAssetOptions.ForceUpdate);
            EnsureSpriteType(FirstRechargeDst);
            EnsureNineSlice($"{UiRoot}/common/background/bgr_round_1.png", new Vector4(24, 24, 24, 24));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_content_1.png", new Vector4(18, 18, 18, 18));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_content_17.png", new Vector4(18, 18, 18, 18));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_content_24.png", new Vector4(24, 24, 24, 24));
            EnsureNineSlice($"{UiRoot}/common/button/btn_type1_1.png", new Vector4(16, 12, 16, 12));
            EnsureNineSlice($"{UiRoot}/common/button/btn_type1_2.png", new Vector4(16, 12, 16, 12));
            AssetDatabase.Refresh();

            var scene = EditorSceneManager.OpenScene(LobbyScenePath, OpenSceneMode.Single);
            var lobby = UnityEngine.Object.FindFirstObjectByType<LobbySceneController>();
            var canvas = UnityEngine.Object.FindFirstObjectByType<Canvas>();
            if (lobby == null || canvas == null)
            {
                Debug.LogError("[VS04] Missing LobbySceneController or Canvas!");
                return;
            }

            string[] oldNames = { "VS04_PopupEvent", "VS04_PopupFirstRecharge", "VS04_QuickMenu" };
            foreach (var n in oldNames)
            {
                var old = canvas.transform.Find(n);
                if (old != null) UnityEngine.Object.DestroyImmediate(old.gameObject);
            }

            // Load sprites
            Sprite bgrRound1 = LoadFirstSprite($"{UiRoot}/common/background/bgr_round_1.png");
            Sprite bgrContent1 = LoadFirstSprite($"{UiRoot}/common/background/bgr_content_1.png");
            Sprite bgrContent17 = LoadFirstSprite($"{UiRoot}/common/background/bgr_content_17.png");
            Sprite bgrContent24 = LoadFirstSprite($"{UiRoot}/common/background/bgr_content_24.png");
            Sprite btnClose1 = LoadFirstSprite($"{UiRoot}/common/button/btn_close_1.png");
            Sprite btnType11 = LoadFirstSprite($"{UiRoot}/common/button/btn_type1_1.png");
            Sprite btnType12 = LoadFirstSprite($"{UiRoot}/common/button/btn_type1_2.png");
            Sprite bgrItemLbl = LoadFirstSprite($"{UiRoot}/equipscene/bgr_item_lable.png");
            Sprite mailLine = LoadFirstSprite($"{UiRoot}/mail/line.png");
            Sprite redDotSp = LoadFirstSprite($"{UiRoot}/common/notification.png");
            Sprite maskRound = LoadFirstSprite($"{UiRoot}/effect/mask_round.png");
            Sprite roundBorder2 = LoadFirstSprite($"{UiRoot}/common/border/round_border2.png");
            Sprite tickSp = LoadFirstSprite($"{UiRoot}/common/tick.png");

            Sprite evtBgr = LoadFirstSprite($"{UiRoot}/event/bgr_event.png");
            Sprite evtBalloon = LoadFirstSprite($"{UiRoot}/event/event_balloon.png");
            Sprite evtDoing = LoadFirstSprite($"{UiRoot}/event/event_doing.png");
            Sprite evtFocus = LoadFirstSprite($"{UiRoot}/event/event_focus.png");
            Sprite evtTitle = LoadFirstSprite($"{UiRoot}/event/event_title.png");

            Sprite firstRechargeBanner = LoadFirstSprite(FirstRechargeDst);
            Sprite lobbyEventIcon = LoadFirstSprite($"{UiRoot}/lobby_icons/event.png");
            Sprite lobbyOnlineIcon = LoadFirstSprite($"{UiRoot}/lobby_icons/online_mission.png");
            Sprite lobbyVipIcon = LoadFirstSprite($"{UiRoot}/lobby_icons/icon_vip_home.png");

            Color goldCol = new Color(1f, 0.86f, 0.25f, 1f);
            Color cyanCol = new Color(0.45f, 0.96f, 1f, 1f);

            // =========================================================================
            // 1. VS04_PopupEvent (1066x600)
            // =========================================================================
            var evtRoot = CreateFullScreenGo("VS04_PopupEvent", canvas.transform);
            evtRoot.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.65f);
            var evtCtrl = evtRoot.AddComponent<EventPopupController>();
            evtCtrl.tabFocusSprite = evtFocus;
            evtCtrl.tabDoingSprite = evtDoing;
            evtCtrl.itemBgSprite = bgrContent17;
            evtCtrl.btnActiveSprite = btnType11;
            evtCtrl.btnDisabledSprite = btnType12;

            var evtBox = CreateSliced("Bgr", evtRoot.transform, bgrRound1, Vector2.zero, new Vector2(1066f, 600f), Color.white);
            var eTitleBg = CreateImg("EventTitle", evtBox.transform, evtTitle, new Vector2(0f, 272f), new Vector2(412f, 85f), Color.white, true);
            CreateTxt("TitleTxt", eTitleBg.transform, "SỰ KIỆN", new Vector2(0f, 4f), new Vector2(300f, 42f), 26, goldCol, TextAnchor.MiddleCenter);
            evtCtrl.closeButton = CreateBtn("Close", evtBox.transform, btnClose1, "", new Vector2(506f, 274f), new Vector2(64f, 66f), 14, Color.white, false);

            // Left column (340x500)
            var leftCol = CreateImg("LeftTabsBg", evtBox.transform, evtBgr, new Vector2(-340f, -20f), new Vector2(340f, 500f), Color.white, false);
            evtCtrl.tabListContent = CreateScrollList("ScrollTabs", leftCol.transform, null, Vector2.zero, new Vector2(320f, 476f), 10f);

            // Right column (670x500)
            var rightCol = CreateSliced("RightContent", evtBox.transform, bgrContent1, new Vector2(175f, -20f), new Vector2(670f, 500f), Color.white);
            CreateImg("Balloon", rightCol.transform, evtBalloon, new Vector2(-285f, 195f), new Vector2(72f, 72f), Color.white, true);
            evtCtrl.eventTitleText = CreateTxt("EvtTitle", rightCol.transform, "Sự kiện", new Vector2(10f, 210f), new Vector2(510f, 34f), 22, goldCol, TextAnchor.MiddleLeft);
            evtCtrl.eventTimeText = CreateTxt("EvtTime", rightCol.transform, "", new Vector2(10f, 180f), new Vector2(510f, 26f), 15, cyanCol, TextAnchor.MiddleLeft);
            evtCtrl.eventDescText = CreateTxt("EvtDesc", rightCol.transform, "", new Vector2(0f, 134f), new Vector2(620f, 48f), 15, Color.white, TextAnchor.MiddleLeft);
            evtCtrl.eventProgressText = CreateTxt("EvtProg", rightCol.transform, "Tiến độ hiện tại: 0", new Vector2(0f, 92f), new Vector2(620f, 28f), 17, new Color(0.55f, 1f, 0.65f, 1f), TextAnchor.MiddleLeft);
            evtCtrl.milestoneListContent = CreateScrollList("ScrollMilestones", rightCol.transform, null, new Vector2(0f, -68f), new Vector2(640f, 290f), 8f);
            evtCtrl.toastText = CreateTxt("EvtToast", rightCol.transform, "", new Vector2(0f, -228f), new Vector2(620f, 28f), 15, goldCol, TextAnchor.MiddleCenter);
            evtRoot.SetActive(false);

            // =========================================================================
            // 2. VS04_PopupFirstRecharge (1136x640)
            // =========================================================================
            var frRoot = CreateFullScreenGo("VS04_PopupFirstRecharge", canvas.transform);
            frRoot.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.72f);
            var frCtrl = frRoot.AddComponent<FirstRechargePopupController>();

            var banner = CreateImg("Banner", frRoot.transform, firstRechargeBanner, Vector2.zero, new Vector2(1060f, 600f), Color.white, true);
            frCtrl.closeButton = CreateBtn("Close", banner.transform, btnClose1, "", new Vector2(495f, 265f), new Vector2(64f, 66f), 14, Color.white, false);

            // Toggle "Không thông báo hôm nay"
            var togGo = CreateEmpty("ToggleHideToday", banner.transform, new Vector2(-280f, -248f), new Vector2(280f, 40f));
            var tog = togGo.AddComponent<Toggle>();
            var tBg = CreateImg("Bg", togGo.transform, maskRound, new Vector2(-115f, 0f), new Vector2(32f, 32f), new Color(0.15f, 0.2f, 0.3f, 0.9f), true);
            CreateImg("Border", tBg.transform, roundBorder2, Vector2.zero, new Vector2(34f, 34f), Color.white, true);
            var tChk = CreateImg("Tick", tBg.transform, tickSp, Vector2.zero, new Vector2(26f, 26f), Color.white, true);
            tog.targetGraphic = tBg; tog.graphic = tChk;
            CreateTxt("Lbl", togGo.transform, "Không thông báo hôm nay", new Vector2(25f, 0f), new Vector2(240f, 32f), 16, Color.white, TextAnchor.MiddleLeft);
            frCtrl.hideTodayToggle = tog;

            // Action button (230x65)
            frCtrl.actionButton = CreateBtn("Action", banner.transform, btnType11, "Nạp ngay (+100 Gem)", new Vector2(0f, -236f), new Vector2(240f, 65f), 19, Color.white, true);
            frCtrl.actionButtonText = frCtrl.actionButton.GetComponentInChildren<Text>();
            frCtrl.feedbackText = CreateTxt("Feedback", banner.transform, "", new Vector2(0f, -282f), new Vector2(760f, 30f), 16, goldCol, TextAnchor.MiddleCenter);
            frRoot.SetActive(false);

            // =========================================================================
            // 3. VS04_QuickMenu (1066x500)
            // =========================================================================
            var qmRoot = CreateFullScreenGo("VS04_QuickMenu", canvas.transform);
            qmRoot.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.65f);
            var qmCtrl = qmRoot.AddComponent<QuickMenuPopupController>();
            qmCtrl.catBtnSprite = bgrItemLbl;
            qmCtrl.itemBgSprite = bgrContent17;
            qmCtrl.goBtnSprite = btnType11;

            var qmBox = CreateSliced("Bgr", qmRoot.transform, bgrContent24, Vector2.zero, new Vector2(1066f, 520f), Color.white);
            var qmTitleBg = CreateImg("TitleBg", qmBox.transform, bgrItemLbl, new Vector2(0f, 232f), new Vector2(360f, 56f), Color.white, false);
            CreateTxt("TitleTxt", qmTitleBg.transform, "TRƯỞNG THÀNH (HƯỚNG DẪN)", Vector2.zero, new Vector2(340f, 40f), 20, goldCol, TextAnchor.MiddleCenter);
            qmCtrl.closeButton = CreateBtn("Close", qmBox.transform, btnClose1, "", new Vector2(506f, 236f), new Vector2(64f, 66f), 14, Color.white, false);

            qmCtrl.categoryListContent = CreateScrollList("ScrollCats", qmBox.transform, bgrContent1, new Vector2(-395f, -15f), new Vector2(226f, 435f), 5f);
            CreateImg("Divider", qmBox.transform, mailLine, new Vector2(-272f, -15f), new Vector2(4f, 430f), Color.white, false);
            qmCtrl.functionListContent = CreateScrollList("ScrollFuncs", qmBox.transform, bgrContent1, new Vector2(125f, -15f), new Vector2(770f, 435f), 8f);
            qmRoot.SetActive(false);

            // =========================================================================
            // 4. Wire LobbySceneController + Lobby Buttons
            // =========================================================================
            lobby.eventPanel = evtCtrl;
            lobby.firstRechargePanel = frCtrl;
            lobby.quickMenuPanel = qmCtrl;

            Transform homeParent = lobby.hinh1HomeGroup != null ? lobby.hinh1HomeGroup.transform : canvas.transform;
            string[] oldBtns = { "VS04_BtnEvent", "VS04_BtnFirstRecharge", "VS04_BtnQuickMenu" };
            foreach (var n in oldBtns)
            {
                var ob = homeParent.Find(n);
                if (ob != null) UnityEngine.Object.DestroyImmediate(ob.gameObject);
            }

            var evBtn = CreateBtn("VS04_BtnEvent", homeParent, lobbyEventIcon, "", new Vector2(-235f, -295f), new Vector2(78f, 78f), 14, Color.white, false);
            evBtn.image.preserveAspect = true;
            CreateTxt("Lbl", evBtn.transform, "Sự Kiện", new Vector2(0f, -44f), new Vector2(100f, 24f), 14, Color.white, TextAnchor.MiddleCenter);
            var evDot = CreateImg("RedDot", evBtn.transform, redDotSp, new Vector2(28f, 28f), new Vector2(24f, 24f), Color.white, true).gameObject;
            lobby.eventButton = evBtn;
            lobby.eventRedDot = evDot;

            var frBtn = CreateBtn("VS04_BtnFirstRecharge", homeParent, lobbyVipIcon, "", new Vector2(-135f, -295f), new Vector2(78f, 78f), 14, Color.white, false);
            frBtn.image.preserveAspect = true;
            CreateTxt("Lbl", frBtn.transform, "Nạp Đầu", new Vector2(0f, -44f), new Vector2(100f, 24f), 14, goldCol, TextAnchor.MiddleCenter);
            lobby.firstRechargeButton = frBtn;

            var qmBtn = CreateBtn("VS04_BtnQuickMenu", homeParent, lobbyOnlineIcon, "", new Vector2(-35f, -295f), new Vector2(78f, 78f), 14, Color.white, false);
            qmBtn.image.preserveAspect = true;
            CreateTxt("Lbl", qmBtn.transform, "Trưởng Thành", new Vector2(0f, -44f), new Vector2(115f, 24f), 13, cyanCol, TextAnchor.MiddleCenter);
            lobby.quickMenuButton = qmBtn;

            EditorUtility.SetDirty(lobby);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[VS04] Built PopupEvent, PopupFirstRecharge, QuickMenu & Lobby buttons in LobbyScene.unity!");
        }

        // ==================== Helpers ====================
        private static Sprite LoadFirstSprite(string assetPath)
        {
            var sp = AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
            if (sp != null) return sp;
            var all = AssetDatabase.LoadAllAssetsAtPath(assetPath);
            if (all != null) foreach (var o in all) if (o is Sprite s) return s;
            return null;
        }

        private static void EnsureSpriteType(string path)
        {
            var imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp != null && imp.textureType != TextureImporterType.Sprite)
            {
                imp.textureType = TextureImporterType.Sprite;
                imp.SaveAndReimport();
            }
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

        private static GameObject CreateFullScreenGo(string name, Transform parent)
        {
            var g = new GameObject(name);
            g.transform.SetParent(parent, false);
            var rt = g.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            return g;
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

        private static GameObject CreateSliced(string name, Transform parent, Sprite sp, Vector2 pos, Vector2 size, Color col)
        {
            var g = CreateEmpty(name, parent, pos, size);
            var img = g.AddComponent<Image>();
            img.sprite = sp; img.type = sp != null ? Image.Type.Sliced : Image.Type.Simple; img.color = col;
            return g;
        }

        private static Button CreateBtn(string name, Transform parent, Sprite sp, string label, Vector2 pos, Vector2 size, int fontSize, Color textCol, bool sliced)
        {
            var g = CreateEmpty(name, parent, pos, size);
            var img = g.AddComponent<Image>();
            img.sprite = sp; img.type = (sliced && sp != null) ? Image.Type.Sliced : Image.Type.Simple; img.color = Color.white;
            var btn = g.AddComponent<Button>();
            btn.targetGraphic = img;
            if (!string.IsNullOrEmpty(label))
                CreateTxt("Text", g.transform, label, Vector2.zero, size - new Vector2(10f, 6f), fontSize, textCol, TextAnchor.MiddleCenter);
            return btn;
        }

        private static Text CreateTxt(string name, Transform parent, string text, Vector2 pos, Vector2 size, int fontSize, Color col, TextAnchor align)
        {
            var g = CreateEmpty(name, parent, pos, size);
            var t = g.AddComponent<Text>();
            t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ?? Resources.GetBuiltinResource<Font>("Arial.ttf");
            t.text = text; t.fontSize = fontSize; t.fontStyle = FontStyle.Bold; t.color = col; t.alignment = align; t.raycastTarget = false;
            var ol = g.AddComponent<Outline>();
            ol.effectColor = new Color(0f, 0f, 0f, 0.85f);
            ol.effectDistance = new Vector2(1.2f, -1.2f);
            return t;
        }

        private static Transform CreateScrollList(string name, Transform parent, Sprite bgSprite, Vector2 pos, Vector2 size, float spacing)
        {
            var root = CreateEmpty(name, parent, pos, size);
            var img = root.AddComponent<Image>();
            img.sprite = bgSprite;
            img.type = bgSprite != null ? Image.Type.Sliced : Image.Type.Simple;
            img.color = bgSprite != null ? Color.white : new Color(0f, 0f, 0f, 0.01f);

            var sr = root.AddComponent<ScrollRect>();
            sr.horizontal = false; sr.vertical = true; sr.movementType = ScrollRect.MovementType.Clamped;

            var vp = new GameObject("Viewport");
            vp.transform.SetParent(root.transform, false);
            var vpRt = vp.AddComponent<RectTransform>();
            vpRt.anchorMin = Vector2.zero; vpRt.anchorMax = Vector2.one;
            vpRt.offsetMin = new Vector2(6f, 6f); vpRt.offsetMax = new Vector2(-6f, -6f);
            vp.AddComponent<Image>().color = new Color(1f, 1f, 1f, 0.01f);
            vp.AddComponent<RectMask2D>();
            sr.viewport = vpRt;

            var content = new GameObject("Content");
            content.transform.SetParent(vp.transform, false);
            var cRt = content.AddComponent<RectTransform>();
            cRt.anchorMin = new Vector2(0f, 1f); cRt.anchorMax = new Vector2(1f, 1f); cRt.pivot = new Vector2(0.5f, 1f);
            cRt.anchoredPosition = Vector2.zero; cRt.sizeDelta = Vector2.zero;
            var vlg = content.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = spacing; vlg.padding = new RectOffset(4, 4, 6, 6);
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = false; vlg.childControlHeight = false;
            vlg.childForceExpandWidth = false; vlg.childForceExpandHeight = false;
            content.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            sr.content = cRt;
            return content.transform;
        }
    }
}
#endif
