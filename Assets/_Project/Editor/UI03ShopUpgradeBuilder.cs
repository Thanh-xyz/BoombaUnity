#if UNITY_EDITOR
using System.IO;
using BoomBa.UI;
using Spine.Unity;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.Editor
{
    public static class UI03ShopUpgradeBuilder
    {
        private const string LobbyScenePath = "Assets/_Project/Scenes/LobbyScene.unity";
        private const string UiRoot = "Assets/BoomBaAssets/UI_Original";
        private const string LobbyIcons = "Assets/BoomBaAssets/UI_Original/lobby_icons";
        private const string ConsumeDir = "Assets/BoomBaAssets/UI_Original/consume";
        private const string GadgetDir = "Assets/BoomBaAssets/UI_Original/gadget_icons";

        [MenuItem("BoomBa/UI_03/Build PopupShop & PopupUpgradeBoom")]
        public static void BuildAll()
        {
            PrepareSprites();

            var scene = EditorSceneManager.OpenScene(LobbyScenePath, OpenSceneMode.Single);
            var lobby = Object.FindFirstObjectByType<LobbySceneController>();
            var canvas = Object.FindFirstObjectByType<Canvas>();
            if (lobby == null || canvas == null) return;

            BuildPopupShop(canvas.transform, lobby);
            BuildPopupUpgradeBoom(canvas.transform, lobby);

            EditorUtility.SetDirty(lobby);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, LobbyScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[UI_03] Built PopupShop (with roof, 6 vertical tabs, 2-col ShopItem & Buy/Sell modal) and PopupUpgradeBoom (with forge panel_left, Spine bomb & Lucky_Slot)!");
        }

        private static void PrepareSprites()
        {
            EnsureNineSlice($"{UiRoot}/common/background/bgr_round_1.png", new Vector4(24, 24, 24, 24));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_round_2.png", new Vector4(24, 24, 24, 24));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_content_1.png", new Vector4(20, 20, 20, 20));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_content_2.png", new Vector4(20, 20, 20, 20));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_content_3.png", new Vector4(16, 16, 16, 16));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_content_5.png", new Vector4(16, 16, 16, 16));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_content_10.png", new Vector4(20, 20, 20, 20));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_content_15.png", new Vector4(20, 20, 20, 20));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_label_1.png", new Vector4(16, 12, 16, 12));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_lable.png", new Vector4(12, 8, 12, 8));
            EnsureSingleSprite($"{UiRoot}/effect/mask_round.png");
            EnsureSingleSprite($"{UiRoot}/effect/mask_ui.png");
            EnsureSingleSprite($"{UiRoot}/shopscene/shop-roof.png");
            EnsureSingleSprite($"{UiRoot}/shopscene/material/panel_left.png");
            EnsureSingleSprite($"{UiRoot}/shopscene/material/panel_gadget.png");
            EnsureSingleSprite($"{UiRoot}/shopscene/material/Lucky_Slot.png");
            EnsureSingleSprite($"{UiRoot}/common/tab/tab_4_on.png");
            EnsureSingleSprite($"{UiRoot}/common/tab/tab_4_off.png");
            EnsureSingleSprite($"{UiRoot}/common/tab/tab_3_on.png");
            EnsureSingleSprite($"{UiRoot}/common/tab/tab_3_off.png");
            EnsureSingleSprite($"{UiRoot}/common/button/btn_type1_4.png");
            EnsureSingleSprite($"{UiRoot}/common/button/btn_plus.png");
            EnsureSingleSprite($"{UiRoot}/common/button/btn_minus.png");
            EnsureSingleSprite($"{UiRoot}/equipscene/btn_join.png");
            EnsureSingleSprite($"{UiRoot}/common/Icon_Gold.png");

            if (Directory.Exists(ConsumeDir))
            {
                foreach (var f in Directory.GetFiles(ConsumeDir, "consume_*.png"))
                    EnsureSingleSprite(f.Replace("\\", "/"));
            }
        }

        private static void BuildPopupShop(Transform canvas, LobbySceneController lobby)
        {
            if (lobby.shopPanel != null) Object.DestroyImmediate(lobby.shopPanel.gameObject);
            var old = canvas.Find("PopupShop");
            if (old != null) Object.DestroyImmediate(old.gameObject);

            var root = new GameObject("PopupShop");
            root.transform.SetParent(canvas, false);
            var rRt = root.AddComponent<RectTransform>();
            rRt.anchorMin = Vector2.zero; rRt.anchorMax = Vector2.one;
            rRt.offsetMin = Vector2.zero; rRt.offsetMax = Vector2.zero;
            var dimImg = root.AddComponent<Image>(); dimImg.color = new Color(0f, 0f, 0f, 0.78f);
            var bgBtn = root.AddComponent<Button>(); bgBtn.targetGraphic = dimImg;

            var ctrl = root.AddComponent<ShopAndSellPanelController>();
            ctrl.useExactYamlLayout = true;
            ctrl.backdropCloseButton = bgBtn;
            ctrl.cashClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/GetGold.ogg");

            // Scaled container (1136x640 -> 1280x720)
            var holder = new GameObject("Content");
            holder.transform.SetParent(root.transform, false);
            var hRt = holder.AddComponent<RectTransform>();
            hRt.sizeDelta = new Vector2(1136f, 640f);
            hRt.localScale = new Vector3(1.06f, 1.04f, 1f);

            // Left Vertical Tabs (Scroll View: anchor=(0,0)-(0,1), pos=(70,0), width=220)
            var tabCol = new GameObject("VerticalTabs");
            tabCol.transform.SetParent(holder.transform, false);
            var tcRt = tabCol.AddComponent<RectTransform>();
            tcRt.anchoredPosition = new Vector2(-462f, -24f);
            tcRt.sizeDelta = new Vector2(210f, 480f);

            string[] catNames = { "Tiêu hao", "Bom", "Nhân vật", "Thú cưng", "Phụ kiện", "Thanh lý" };
            Sprite t4On = LoadSprite($"{UiRoot}/common/tab/tab_4_on.png");
            Sprite t4Off = LoadSprite($"{UiRoot}/common/tab/tab_4_off.png");
            ctrl.tabOnSprite = t4On; ctrl.tabOffSprite = t4Off;
            ctrl.verticalTabButtons = new Button[6];
            for (int i = 0; i < 6; i++)
            {
                var tb = CreateBtn($"Tab_{i}", tabCol.transform, i == 0 ? t4On : t4Off, catNames[i], new Vector2(0f, 190f - i * 74f), new Vector2(204f, 66f), 20, Color.white, true);
                tb.GetComponentInChildren<Text>().rectTransform.anchoredPosition = new Vector2(-18f, -3f);
                ctrl.verticalTabButtons[i] = tb;
            }

            // Main Panel: pos=(50, -20), size=(930, 600), bgr_round_2.png
            var panel = CreateSliced("Panel", holder.transform, LoadSprite($"{UiRoot}/common/background/bgr_round_2.png"), Color.white, new Vector2(50f, -20f), new Vector2(930f, 600f));

            // Shop body: anchor=(0.5,0), pos=(0,15), size=(855, 510), bgr_content_10.png
            var shopBody = CreateSliced("shop", panel.transform, LoadSprite($"{UiRoot}/common/background/bgr_content_10.png"), Color.white, Vector2.zero, new Vector2(855f, 510f));
            var sbRt = shopBody.GetComponent<RectTransform>();
            sbRt.anchorMin = sbRt.anchorMax = new Vector2(0.5f, 0f);
            sbRt.pivot = new Vector2(0.5f, 0f);
            sbRt.anchoredPosition = new Vector2(0f, 15f);

            // Product Grid Viewport (2 cols, cellSize=(350, 150), spacing=(16, 12))
            var round = CreateSliced("round", shopBody.transform, LoadSprite($"{UiRoot}/equipscene/Rounded.png"), new Color(1f, 1f, 1f, 0.92f), new Vector2(0f, 34f), new Vector2(825f, 415f));
            round.AddComponent<RectMask2D>();
            var sr = round.AddComponent<ScrollRect>();
            sr.horizontal = false; sr.vertical = true; sr.scrollSensitivity = 35f;

            var gridGo = new GameObject("gridGroup");
            gridGo.transform.SetParent(round.transform, false);
            var gRt = gridGo.AddComponent<RectTransform>();
            gRt.anchorMin = new Vector2(0.5f, 1f); gRt.anchorMax = new Vector2(0.5f, 1f);
            gRt.pivot = new Vector2(0.5f, 1f);
            gRt.anchoredPosition = Vector2.zero;
            gRt.sizeDelta = new Vector2(780f, 600f);
            var glg = gridGo.AddComponent<GridLayoutGroup>();
            glg.cellSize = new Vector2(350f, 150f);
            glg.spacing = new Vector2(18f, 12f);
            glg.padding = new RectOffset(28, 16, 14, 14);
            glg.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            glg.constraintCount = 2;
            var csf = gridGo.AddComponent<ContentSizeFitter>();
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            sr.content = gRt; sr.viewport = round.GetComponent<RectTransform>();
            ctrl.gridContentRoot = gRt; ctrl.gridScrollRect = sr;

            // Bottom Refresh Bar (height=75)
            ctrl.bottomRefreshLabel = CreateTxt("RefreshLbl", shopBody.transform, "Tự động làm mới:", new Vector2(-210f, -214f), new Vector2(320f, 36f), 20, new Color(0.533f, 0.435f, 0.341f, 1f), TextAnchor.MiddleLeft, false);
            ctrl.bottomTimerText = CreateTxt("TimerTxt", shopBody.transform, "02:59:45", new Vector2(10f, -214f), new Vector2(130f, 36f), 22, Color.red, TextAnchor.MiddleLeft, false);
            ctrl.refreshShopButton = CreateBtn("RefreshBtn", shopBody.transform, LoadSprite($"{UiRoot}/equipscene/btn_join.png"), "Làm mới (10)", new Vector2(280f, -214f), new Vector2(185f, 50f), 18, Color.white, true);

            // Roof (Red-White Striped Awning: anchor=(0.5, 1), pos=(0, 30), size=(978, 140))
            var roof = CreateImg("Roof", panel.transform, LoadSprite($"{UiRoot}/shopscene/shop-roof.png"), Vector2.zero, new Vector2(978f, 140f), false);
            roof.rectTransform.anchorMin = roof.rectTransform.anchorMax = new Vector2(0.5f, 1f);
            roof.rectTransform.anchoredPosition = new Vector2(0f, 18f);

            // Gold & Gem pills inside Roof
            ctrl.roofGoldText = CreateCurrencyPill(roof.transform, "GoldPill", new Vector2(-130f, -14f), $"{UiRoot}/common/icon/gold.png", "180,000");
            ctrl.roofGemText = CreateCurrencyPill(roof.transform, "GemPill", new Vector2(130f, -14f), $"{UiRoot}/common/icon/gem.png", "765");

            // Close button (anchor=(1,1), pos=(-45, -105), size=(64,66))
            ctrl.closeButton = CreateBtn("Close", panel.transform, LoadSprite($"{UiRoot}/common/button/btn_close_1.png"), "", Vector2.zero, new Vector2(64f, 66f), 18, Color.white, false);
            var cRt = ctrl.closeButton.GetComponent<RectTransform>();
            cRt.anchorMin = cRt.anchorMax = new Vector2(1f, 1f);
            cRt.anchoredPosition = new Vector2(-34f, -72f);

            // Build PopupBuyItem / PopupSellItem Modal (700x525)
            BuildTradeModal(root.transform, ctrl);

            // Wire Shop sprites
            ctrl.shopItemBgSprite = LoadSprite($"{UiRoot}/common/background/bgr_content_15.png");
            ctrl.priceLabelSprite = LoadSprite($"{UiRoot}/common/background/bgr_label_1.png");
            ctrl.levelBadgeSprite = LoadSprite($"{UiRoot}/common/other/bgr_lvl_1.png");
            ctrl.goldIconSprite = LoadSprite($"{UiRoot}/common/icon/gold.png");
            ctrl.gemIconSprite = LoadSprite($"{UiRoot}/common/icon/gem.png");
            ctrl.rankBorderSprites = LoadRankBorders();
            ctrl.consumeIconSprites = new Sprite[16];
            for (int c = 1; c <= 16; c++)
                ctrl.consumeIconSprites[c - 1] = LoadSprite($"{ConsumeDir}/consume_{c}.png");
            ctrl.gadgetIconSprites = new Sprite[24];
            for (int g = 1; g <= 24; g++)
                ctrl.gadgetIconSprites[g - 1] = LoadSprite($"{GadgetDir}/gadget_{g}.png");

            root.transform.SetAsLastSibling();
            root.SetActive(false);
            lobby.shopPanel = ctrl;
        }

        private static void BuildTradeModal(Transform parent, ShopAndSellPanelController ctrl)
        {
            var modal = new GameObject("PopupTradeModal");
            modal.transform.SetParent(parent, false);
            var mRt = modal.AddComponent<RectTransform>();
            mRt.anchorMin = Vector2.zero; mRt.anchorMax = Vector2.one;
            mRt.offsetMin = Vector2.zero; mRt.offsetMax = Vector2.zero;
            modal.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.55f);

            var frame = CreateSliced("Frame", modal.transform, LoadSprite($"{UiRoot}/common/background/bgr_round_1.png"), Color.white, Vector2.zero, new Vector2(700f, 500f));
            var inner = CreateSliced("Inner", frame.transform, LoadSprite($"{UiRoot}/common/background/bgr_content_1.png"), new Color(0.957f, 0.925f, 0.878f, 1f), Vector2.zero, new Vector2(660f, 460f));
            var box = CreateSliced("ItemBox", inner.transform, LoadSprite($"{UiRoot}/common/background/bgr_content_2.png"), Color.white, new Vector2(0f, 36f), new Vector2(630f, 330f));

            ctrl.modalItemIcon = CreateImg("ItemIcon", box.transform, LoadSprite($"{UiRoot}/common/icon/gold.png"), new Vector2(-225f, 65f), new Vector2(110f, 110f), true);
            ctrl.modalTitleText = CreateTxt("Title", box.transform, "Vật phẩm", new Vector2(65f, 108f), new Vector2(430f, 36f), 24, Color.black, TextAnchor.MiddleLeft, false);
            ctrl.modalDescText = CreateTxt("Desc", box.transform, "Mô tả vật phẩm", new Vector2(65f, 45f), new Vector2(430f, 70f), 19, new Color(0.33f, 0.33f, 0.33f, 1f), TextAnchor.UpperLeft, false);

            // Quantity +/- row
            ctrl.modalMinusButton = CreateBtn("Minus", box.transform, LoadSprite($"{UiRoot}/common/button/btn_minus.png"), "", new Vector2(-45f, -45f), new Vector2(54f, 54f), 18, Color.white, false);
            var qtyBg = CreateSliced("QtyBg", box.transform, LoadSprite($"{UiRoot}/common/background/bgr_content_3.png"), Color.white, new Vector2(45f, -45f), new Vector2(105f, 46f));
            ctrl.modalQtyText = CreateTxt("Qty", qtyBg.transform, "1", Vector2.zero, new Vector2(96f, 34f), 22, Color.white, TextAnchor.MiddleCenter, true);
            ctrl.modalPlusButton = CreateBtn("Plus", box.transform, LoadSprite($"{UiRoot}/common/button/btn_plus.png"), "", new Vector2(135f, -45f), new Vector2(54f, 54f), 18, Color.white, false);

            // Total cost pill
            var totBg = CreateSliced("TotalBg", box.transform, LoadSprite($"{UiRoot}/common/background/bgr_content_3.png"), Color.white, new Vector2(45f, -112f), new Vector2(230f, 48f));
            ctrl.modalCurrencyIcon = CreateImg("CurIco", totBg.transform, LoadSprite($"{UiRoot}/common/icon/gold.png"), new Vector2(-84f, 0f), new Vector2(38f, 38f), true);
            ctrl.modalTotalCostText = CreateTxt("TotalVal", totBg.transform, "1,000", new Vector2(18f, 0f), new Vector2(150f, 34f), 22, Color.white, TextAnchor.MiddleCenter, true);

            // Confirm & Close buttons
            ctrl.modalConfirmButton = CreateBtn("ConfirmBtn", inner.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_1.png"), "Mua", new Vector2(0f, -182f), new Vector2(170f, 64f), 24, Color.white, true);
            ctrl.modalConfirmLabel = ctrl.modalConfirmButton.GetComponentInChildren<Text>();
            ctrl.modalCloseButton = CreateBtn("CloseModal", frame.transform, LoadSprite($"{UiRoot}/common/button/btn_close_1.png"), "", new Vector2(334f, 234f), new Vector2(64f, 66f), 18, Color.white, false);

            modal.SetActive(false);
            ctrl.tradeModalRoot = modal;
        }

        private static void BuildPopupUpgradeBoom(Transform canvas, LobbySceneController lobby)
        {
            if (lobby.upgradePanel != null) Object.DestroyImmediate(lobby.upgradePanel.gameObject);
            var old = canvas.Find("PopupUpgradeBoom");
            if (old != null) Object.DestroyImmediate(old.gameObject);

            var root = new GameObject("PopupUpgradeBoom");
            root.transform.SetParent(canvas, false);
            var rRt = root.AddComponent<RectTransform>();
            rRt.anchorMin = Vector2.zero; rRt.anchorMax = Vector2.one;
            rRt.offsetMin = Vector2.zero; rRt.offsetMax = Vector2.zero;
            root.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.92f);

            var ctrl = root.AddComponent<UpgradePanelController>();
            ctrl.useExactYamlLayout = true;
            ctrl.levelUpClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/levelUp.ogg");

            var holder = new GameObject("Holder");
            holder.transform.SetParent(root.transform, false);
            var hRt = holder.AddComponent<RectTransform>();
            hRt.sizeDelta = new Vector2(1136f, 640f);
            hRt.localScale = new Vector3(1.10f, 1.08f, 1f);

            // Top_Bar: 3 resource pills (Stamina, Gold, Diamond)
            ctrl.topEnergyText = CreateCurrencyPill(holder.transform, "Stamina", new Vector2(-210f, 290f), $"{UiRoot}/common/icon/energy.png", "30/30");
            ctrl.topGoldText = CreateCurrencyPill(holder.transform, "Gold", new Vector2(0f, 290f), $"{UiRoot}/common/icon/gold.png", "180,000");
            ctrl.topGemText = CreateCurrencyPill(holder.transform, "Diamond", new Vector2(210f, 290f), $"{UiRoot}/common/icon/gem.png", "765");

            // Main Content Frame: pos=(0, -26), size=(1028, 544), bgr_round_1.png
            var content = CreateSliced("Content", holder.transform, LoadSprite($"{UiRoot}/common/background/bgr_round_1.png"), Color.white, new Vector2(0f, -26f), new Vector2(1028f, 544f));

            // Close button: anchor=(1,1), pos=(-13, -21), size=(64,66)
            ctrl.closeButton = CreateBtn("Button_Close", content.transform, LoadSprite($"{UiRoot}/common/button/btn_close_1.png"), "", Vector2.zero, new Vector2(64f, 66f), 18, Color.white, false);
            var cRt = ctrl.closeButton.GetComponent<RectTransform>();
            cRt.anchorMin = cRt.anchorMax = new Vector2(1f, 1f);
            cRt.anchoredPosition = new Vector2(-13f, -21f);

            // ==================== LEFT FORGE COLUMN (360x518, shopscene/material/panel_left.png) ====================
            var forgeBg = CreateImg("UpgradeLeft", content.transform, LoadSprite($"{UiRoot}/shopscene/material/panel_left.png"), new Vector2(-320f, 0f), new Vector2(360f, 518f), false);
            ctrl.leftForgeBg = forgeBg;
            ctrl.forgeBombPanelSprite = LoadSprite($"{UiRoot}/shopscene/material/panel_left.png");
            ctrl.forgeGadgetPanelSprite = LoadSprite($"{UiRoot}/shopscene/material/panel_gadget.png");

            // Center Bomb Spine preview inside forge slot
            var spGo = new GameObject("ForgeBombSpine");
            spGo.transform.SetParent(forgeBg.transform, false);
            var spRt = spGo.AddComponent<RectTransform>();
            spRt.anchoredPosition = new Vector2(0f, 45f);
            spRt.localScale = new Vector3(1.15f, 1.15f, 1f);
            ctrl.forgeBombSpine = spGo.AddComponent<SkeletonGraphic>();
            ctrl.forgeBombSpine.raycastTarget = false;

            ctrl.forgeGadgetIcon = CreateImg("ForgeGadgetIcon", forgeBg.transform, null, new Vector2(0f, 100f), new Vector2(100f, 100f), true);
            ctrl.forgeGadgetIcon.gameObject.SetActive(false);

            // BuaMayMan (Lucky_Slot.png at (-124, 185), 96x96)
            var luckyBtn = CreateBtn("BuaMayMan", forgeBg.transform, LoadSprite($"{UiRoot}/shopscene/material/Lucky_Slot.png"), "", new Vector2(-120f, 188f), new Vector2(96f, 96f), 14, Color.white, false);
            CreateImg("CharmIcon", luckyBtn.transform, LoadSprite($"{ConsumeDir}/consume_5.png"), Vector2.zero, new Vector2(66f, 66f), true);
            ctrl.luckyCharmLabel = CreateTxt("CharmLbl", luckyBtn.transform, "Bùa may mắn", new Vector2(0f, -54f), new Vector2(115f, 22f), 13, Color.yellow, TextAnchor.MiddleCenter, true);
            ctrl.luckyCharmButton = luckyBtn;

            // 3 Material slots below bomb (-101, 5, +103 at y = -53)
            float[] matX = { -102f, 2f, 104f };
            ctrl.materialQtyTexts = new Text[3];
            for (int m = 0; m < 3; m++)
            {
                var mSlot = CreateImg($"Material_{m}", forgeBg.transform, LoadSprite($"{UiRoot}/avataricon/avatar_border.png"), new Vector2(matX[m], -54f), new Vector2(78f, 78f), true);
                CreateImg("StoneIco", mSlot.transform, LoadSprite($"{ConsumeDir}/consume_{m + 1}.png"), new Vector2(0f, 4f), new Vector2(52f, 52f), true);
                ctrl.materialQtyTexts[m] = CreateTxt("Qty", mSlot.transform, "1/1", new Vector2(0f, -24f), new Vector2(68f, 20f), 15, new Color(0.145f, 0.655f, 0.612f, 1f), TextAnchor.MiddleCenter, true);
            }

            // 3 Bottom Info Rows (Yellow #FFD50F labels + bgr_lable.png boxes)
            Color lblGold = new Color(1f, 0.835f, 0.059f, 1f);
            CreateTxt("CurrLvlLbl", forgeBg.transform, "Cấp hiện tại:", new Vector2(-115f, -135f), new Vector2(110f, 26f), 15, lblGold, TextAnchor.MiddleLeft, true);
            var lvBox = CreateSliced("LvBox", forgeBg.transform, LoadSprite($"{UiRoot}/common/background/bgr_lable.png"), Color.white, new Vector2(-5f, -135f), new Vector2(96f, 34f));
            ctrl.currLvlValueText = CreateTxt("Val", lvBox.transform, "Lv.1", Vector2.zero, new Vector2(90f, 28f), 16, Color.white, TextAnchor.MiddleCenter, true);

            CreateTxt("PctLbl", forgeBg.transform, "Tỉ lệ:", new Vector2(-115f, -176f), new Vector2(110f, 26f), 15, lblGold, TextAnchor.MiddleLeft, true);
            var pctBox = CreateSliced("PctBox", forgeBg.transform, LoadSprite($"{UiRoot}/common/background/bgr_lable.png"), Color.white, new Vector2(-5f, -176f), new Vector2(96f, 34f));
            ctrl.percentValueText = CreateTxt("Val", pctBox.transform, "85%", Vector2.zero, new Vector2(90f, 28f), 16, Color.white, TextAnchor.MiddleCenter, true);

            CreateTxt("GoldLbl", forgeBg.transform, "Giá:", new Vector2(-132f, -220f), new Vector2(60f, 26f), 15, lblGold, TextAnchor.MiddleLeft, true);
            var goldBox = CreateSliced("GoldBox", forgeBg.transform, LoadSprite($"{UiRoot}/common/background/bgr_lable.png"), Color.white, new Vector2(-46f, -220f), new Vector2(146f, 36f));
            CreateImg("GIcon", goldBox.transform, LoadSprite($"{UiRoot}/common/Icon_Gold.png"), new Vector2(-56f, 0f), new Vector2(24f, 24f), true);
            ctrl.goldCostValueText = CreateTxt("Val", goldBox.transform, "25,000", new Vector2(12f, 0f), new Vector2(108f, 28f), 16, Color.white, TextAnchor.MiddleCenter, true);

            // Upgrade Button: pos=(105, -220), size=(137, 52), btn_type1_4.png
            ctrl.upgradeButton = CreateBtn("BtnUpgrade", forgeBg.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_4.png"), "Nâng cấp", new Vector2(104f, -220f), new Vector2(137f, 52f), 19, Color.white, true);
            ctrl.feedbackText = CreateTxt("Feedback", forgeBg.transform, "", new Vector2(102f, -156f), new Vector2(140f, 50f), 14, Color.green, TextAnchor.MiddleCenter, true);

            // ==================== RIGHT MAIN COLUMN (width=620) ====================
            var rightCol = new GameObject("MainRight");
            rightCol.transform.SetParent(content.transform, false);
            var rcRt = rightCol.AddComponent<RectTransform>();
            rcRt.anchoredPosition = new Vector2(188f, -2f);
            rcRt.sizeDelta = new Vector2(620f, 518f);

            // 2 Horizontal Tabs (159x63, tab_3_on / tab_3_off)
            Sprite t3On = LoadSprite($"{UiRoot}/common/tab/tab_3_on.png");
            Sprite t3Off = LoadSprite($"{UiRoot}/common/tab/tab_3_off.png");
            ctrl.tabOnSprite = t3On; ctrl.tabOffSprite = t3Off;
            ctrl.tabUpgradeBombBtn = CreateBtn("TabBomb", rightCol.transform, t3On, "Nâng cấp Bom", new Vector2(-212f, 224f), new Vector2(175f, 54f), 17, new Color(0.21f, 0.20f, 0.20f, 1f), false);
            ctrl.tabUpgradeGadgetBtn = CreateBtn("TabGadget", rightCol.transform, t3Off, "Phụ kiện", new Vector2(-32f, 224f), new Vector2(165f, 54f), 17, new Color(0.21f, 0.20f, 0.20f, 1f), false);

            // Brg_Content (620x468, bgr_content_1.png)
            var rBg = CreateSliced("Brg_Content", rightCol.transform, LoadSprite($"{UiRoot}/common/background/bgr_content_1.png"), new Color(0.957f, 0.925f, 0.878f, 1f), new Vector2(0f, -24f), new Vector2(620f, 468f));

            // Scroll_Boom (top: 604x286, bgr_content_2.png)
            var scrollBoom = CreateSliced("Scroll_Boom", rBg.transform, LoadSprite($"{UiRoot}/common/background/bgr_content_2.png"), Color.white, new Vector2(0f, 80f), new Vector2(604f, 286f));
            scrollBoom.AddComponent<RectMask2D>();
            var boomGrid = CreateGridContent("BoomGrid", scrollBoom.transform, new Vector2(88f, 88f), new Vector2(10f, 10f), 6);
            ctrl.rightListContent = boomGrid;

            // Scroll_Inventory (bottom: 604x154, bgr_content_5.png)
            var scrollMat = CreateSliced("Scroll_Inventory", rBg.transform, LoadSprite($"{UiRoot}/common/background/bgr_content_5.png"), Color.white, new Vector2(0f, -150f), new Vector2(604f, 154f));
            CreateTxt("MatTitle", scrollMat.transform, "Nguyên liệu của bạn:", new Vector2(-180f, 56f), new Vector2(220f, 26f), 18, new Color(0.35f, 0.22f, 0.12f, 1f), TextAnchor.MiddleLeft, false);
            var matGrid = CreateGridContent("MatGrid", scrollMat.transform, new Vector2(80f, 80f), new Vector2(14f, 8f), 6);
            matGrid.anchoredPosition = new Vector2(0f, -34f);
            ctrl.rightMaterialContent = matGrid;

            // Wire Art
            ctrl.itemSlotBgSprite = LoadSprite($"{UiRoot}/common/background/bgr_content_2.png");
            ctrl.levelBadgeSprite = LoadSprite($"{UiRoot}/common/other/bgr_lvl_1.png");
            ctrl.rankBorderSprites = LoadRankBorders();
            ctrl.gadgetIconSprites = new Sprite[24];
            for (int g = 1; g <= 24; g++) ctrl.gadgetIconSprites[g - 1] = LoadSprite($"{GadgetDir}/gadget_{g}.png");
            ctrl.materialIconSprites = new Sprite[6];
            for (int m = 1; m <= 6; m++) ctrl.materialIconSprites[m - 1] = LoadSprite($"{ConsumeDir}/consume_{m}.png");

            root.transform.SetAsLastSibling();
            root.SetActive(false);
            lobby.upgradePanel = ctrl;
        }

        private static RectTransform CreateGridContent(string name, Transform parent, Vector2 cellSize, Vector2 spacing, int cols)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -8f);
            rt.sizeDelta = new Vector2(588f, 260f);
            var glg = go.AddComponent<GridLayoutGroup>();
            glg.cellSize = cellSize; glg.spacing = spacing;
            glg.padding = new RectOffset(10, 10, 8, 8);
            glg.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            glg.constraintCount = cols;
            return rt;
        }

        private static Text CreateCurrencyPill(Transform parent, string name, Vector2 pos, string iconPath, string val)
        {
            var bg = CreateSliced(name, parent, LoadSprite($"{LobbyIcons}/PlayerBGR.png"), Color.white, pos, new Vector2(186f, 42f));
            CreateImg("Ico", bg.transform, LoadSprite(iconPath), new Vector2(-80f, 0f), new Vector2(44f, 44f), true);
            var txt = CreateTxt("Val", bg.transform, val, new Vector2(0f, 0f), new Vector2(115f, 30f), 19, Color.white, TextAnchor.MiddleCenter, true);
            CreateImg("Add", bg.transform, LoadSprite($"{LobbyIcons}/Add_Btn.png"), new Vector2(80f, 0f), new Vector2(40f, 40f), true);
            return txt;
        }

        private static Sprite[] LoadRankBorders() => new[]
        {
            LoadSprite($"{UiRoot}/common/border/round_border1.png"),
            LoadSprite($"{UiRoot}/common/border/round_border2.png"),
            LoadSprite($"{UiRoot}/common/border/round_border3.png"),
            LoadSprite($"{UiRoot}/common/border/round_border4.png"),
            LoadSprite($"{UiRoot}/common/border/round_border5.png"),
        };

        private static void EnsureSingleSprite(string path)
        {
            var imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp == null) return;
            bool dirty = false;
            if (imp.textureType != TextureImporterType.Sprite) { imp.textureType = TextureImporterType.Sprite; dirty = true; }
            if (imp.spriteImportMode != SpriteImportMode.Single) { imp.spriteImportMode = SpriteImportMode.Single; dirty = true; }
            if (!imp.alphaIsTransparency) { imp.alphaIsTransparency = true; dirty = true; }
            if (imp.mipmapEnabled) { imp.mipmapEnabled = false; dirty = true; }
            if (dirty) imp.SaveAndReimport();
        }

        private static void EnsureNineSlice(string path, Vector4 border)
        {
            var imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp == null) return;
            bool dirty = false;
            if (imp.textureType != TextureImporterType.Sprite) { imp.textureType = TextureImporterType.Sprite; dirty = true; }
            if (imp.spriteBorder != border) { imp.spriteBorder = border; dirty = true; }
            if (dirty) imp.SaveAndReimport();
        }

        private static GameObject CreateSliced(string name, Transform parent, Sprite sp, Color color, Vector2 pos, Vector2 size)
        {
            var go = new GameObject(name); go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = size;
            var img = go.AddComponent<Image>(); img.sprite = sp; img.type = Image.Type.Sliced; img.color = color;
            return go;
        }

        private static Image CreateImg(string name, Transform parent, Sprite sp, Vector2 pos, Vector2 size, bool preserveAspect)
        {
            var go = new GameObject(name); go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = size;
            var img = go.AddComponent<Image>(); img.sprite = sp; img.preserveAspect = preserveAspect; img.raycastTarget = false;
            return img;
        }

        private static Button CreateBtn(string name, Transform parent, Sprite sp, string label, Vector2 pos, Vector2 size, int fontSize, Color textColor, bool outline)
        {
            var go = new GameObject(name); go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = size;
            var img = go.AddComponent<Image>(); img.sprite = sp; img.preserveAspect = string.IsNullOrEmpty(label);
            var btn = go.AddComponent<Button>(); btn.targetGraphic = img;
            if (!string.IsNullOrEmpty(label)) CreateTxt("Label", go.transform, label, Vector2.zero, size - new Vector2(8f, 4f), fontSize, textColor, TextAnchor.MiddleCenter, outline);
            return btn;
        }

        private static Text CreateTxt(string name, Transform parent, string text, Vector2 pos, Vector2 size, int fontSize, Color color, TextAnchor align, bool outline)
        {
            var go = new GameObject(name); go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = size;
            var t = go.AddComponent<Text>(); t.text = text; t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            t.fontSize = fontSize; t.fontStyle = FontStyle.Bold; t.alignment = align; t.color = color; t.raycastTarget = false;
            if (outline) { var o = go.AddComponent<Outline>(); o.effectColor = Color.black; o.effectDistance = new Vector2(1.4f, -1.4f); }
            return t;
        }

        private static Sprite LoadSprite(string path) => AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
}
#endif
