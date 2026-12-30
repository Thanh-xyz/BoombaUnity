#if UNITY_EDITOR
using System.IO;
using BoomBa.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.Editor
{
    public static class UI04MinigamesBuilder
    {
        private const string LobbyScenePath = "Assets/_Project/Scenes/LobbyScene.unity";
        private const string UiRoot = "Assets/BoomBaAssets/UI_Original";
        private const string LobbyIcons = "Assets/BoomBaAssets/UI_Original/lobby_icons";
        private const string SlotItemDir = "Assets/BoomBaAssets/UI_Original/slotmachine_items";
        private const string GadgetDir = "Assets/BoomBaAssets/UI_Original/gadget_icons";

        [MenuItem("BoomBa/UI_04/Build LuckyBox, LuckySpin & SlotMachine")]
        public static void BuildAll()
        {
            PrepareSprites();

            var scene = EditorSceneManager.OpenScene(LobbyScenePath, OpenSceneMode.Single);
            var lobby = Object.FindFirstObjectByType<LobbySceneController>();
            var canvas = Object.FindFirstObjectByType<Canvas>();
            if (lobby == null || canvas == null) return;

            BuildPopupLuckyBox(canvas.transform, lobby);
            BuildPopupLuckySpin(canvas.transform, lobby);
            BuildPopupSlotMachine(canvas.transform, lobby);

            EditorUtility.SetDirty(lobby);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, LobbyScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[UI_04] Built PopupLuckyBox, PopupLuckySpin & SlotMachine (+SMPayTable) exact YAML layouts!");
        }

        private static void PrepareSprites()
        {
            EnsureNineSlice($"{UiRoot}/common/background/bgr_round_1.png", new Vector4(24, 24, 24, 24));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_content_1.png", new Vector4(20, 20, 20, 20));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_content_2.png", new Vector4(20, 20, 20, 20));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_content_3.png", new Vector4(16, 16, 16, 16));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_content_4.png", new Vector4(24, 24, 24, 24));
            EnsureNineSlice($"{UiRoot}/luckyspin/bgr_lucky2.png", new Vector4(24, 24, 24, 24));
            EnsureNineSlice($"{UiRoot}/slotmachine/bgr_round_sm.png", new Vector4(24, 24, 24, 24));
            EnsureNineSlice($"{UiRoot}/slotmachine/bgr_digital.png", new Vector4(10, 10, 10, 10));
            EnsureNineSlice($"{UiRoot}/slotmachine/bgr_item_sm1.png", new Vector4(12, 12, 12, 12));

            string[] singles =
            {
                $"{UiRoot}/luckybox/title_chest_gold.png", $"{UiRoot}/luckybox/title_chest_gem.png",
                $"{UiRoot}/common/button/btn_type1_4.png", $"{UiRoot}/common/button/btn_type1_5.png",
                $"{UiRoot}/luckyspin/Ellipse-11.png", $"{UiRoot}/luckyspin/Ellipse.png",
                $"{UiRoot}/luckyspin/spin_1.png", $"{UiRoot}/luckyspin/spin_2.png",
                $"{UiRoot}/luckyspin/spin_hanger.png", $"{UiRoot}/luckyspin/star.png",
                $"{UiRoot}/slotmachine/bgr_slot_machine.png", $"{UiRoot}/slotmachine/title_slot_machine.png",
                $"{UiRoot}/slotmachine/title_slot_machine1.png", $"{UiRoot}/slotmachine/bgr_slot.png",
                $"{UiRoot}/slotmachine/jackpot.png", $"{UiRoot}/slotmachine/bound_slot.png",
                $"{UiRoot}/slotmachine/bound_slot1.png", $"{UiRoot}/slotmachine/info.png",
                $"{UiRoot}/slotmachine/bet_max.png", $"{UiRoot}/slotmachine/bet-.png",
                $"{UiRoot}/slotmachine/bet+.png", $"{UiRoot}/slotmachine/spin.png",
                $"{UiRoot}/slotmachine/spin2.png", $"{UiRoot}/slotmachine/extend_sm.png",
                $"{UiRoot}/slotmachine/line_sm.png", $"{UiRoot}/actionscene/next_btn.png"
            };
            foreach (var p in singles) EnsureSingleSprite(p);
            if (Directory.Exists(SlotItemDir))
                foreach (var f in Directory.GetFiles(SlotItemDir, "item_sm_*.png"))
                    EnsureSingleSprite(f.Replace("\\", "/"));
        }

        // ==================== 1. POPUP LUCKY BOX (2 PARALLEL CHESTS) ====================
        private static void BuildPopupLuckyBox(Transform canvas, LobbySceneController lobby)
        {
            if (lobby.luckyBoxPanel != null) Object.DestroyImmediate(lobby.luckyBoxPanel.gameObject);
            var old = canvas.Find("PopupLuckyBox");
            if (old != null) Object.DestroyImmediate(old.gameObject);

            var root = CreateFullscreenRoot("PopupLuckyBox", canvas, new Color(0f, 0f, 0f, 0.72f));
            var ctrl = root.AddComponent<LuckyBoxPanelController>();
            ctrl.openChestClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/GetGold.ogg");

            var holder = CreateScaledHolder(root.transform, 1.06f, 1.04f);

            // BoxLeft (Rương Vàng): pos=(-265, -35), size=(475, 540)
            var leftBox = CreateSliced("BoxLeft", holder.transform, LoadSprite($"{UiRoot}/common/background/bgr_round_1.png"), Color.white, new Vector2(-265f, -35f), new Vector2(475f, 540f));
            var leftContent = CreateSliced("bgr_content", leftBox.transform, LoadSprite($"{UiRoot}/common/background/bgr_content_1.png"), Color.white, new Vector2(0f, -6f), new Vector2(438f, 494f));
            CreateSliced("bgr_content_inner", leftContent.transform, LoadSprite($"{UiRoot}/common/background/bgr_content_2.png"), Color.white, new Vector2(0f, -12f), new Vector2(420f, 452f));

            var leftTitle = CreateImg("BroadTitle", leftBox.transform, LoadSprite($"{UiRoot}/luckybox/title_chest_gold.png"), new Vector2(0f, 250f), new Vector2(510f, 158f), true);
            CreateTxt("Title", leftTitle.transform, "Rương Vàng", new Vector2(0f, 36f), new Vector2(300f, 40f), 25, new Color(0.976f, 0.839f, 0.071f, 1f), TextAnchor.MiddleCenter, true);

            CreateTxt("Note", leftBox.transform, "Có thể nhận:", new Vector2(-115f, 175f), new Vector2(180f, 28f), 19, new Color(0.34f, 0.34f, 0.34f, 1f), TextAnchor.MiddleLeft, false);
            BuildChestPreviewIcons(leftBox.transform, new[] { $"{UiRoot}/common/icon/gold.png", $"{GadgetDir}/gadget_1.png", $"{GadgetDir}/gadget_2.png", $"{UiRoot}/consume/consume_1.png" });

            ctrl.goldFreeText = CreateTxt("TimeFreeOpen", leftBox.transform, "Miễn phí • Lượt: 5/5", new Vector2(0f, -68f), new Vector2(380f, 28f), 18, new Color(0.60f, 0f, 0.65f, 1f), TextAnchor.MiddleCenter, false);

            CreatePriceBox(leftBox.transform, "Price_1_Gold", new Vector2(-108f, -132f), $"{UiRoot}/common/icon/gold.png", "10,000");
            CreatePriceBox(leftBox.transform, "Price_10_Gold", new Vector2(108f, -132f), $"{UiRoot}/common/icon/gold.png", "90,000");

            ctrl.goldBox1Button = CreateBtn("Spin_1_Gold", leftBox.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_4.png"), "Mở 1 lần", new Vector2(-108f, -200f), new Vector2(166f, 60f), 19, Color.white, true);
            ctrl.goldBox10Button = CreateBtn("Spin_10_Gold", leftBox.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_1.png"), "Mở 10 lần", new Vector2(108f, -200f), new Vector2(168f, 62f), 19, Color.white, true);

            // BoxRight (Rương Kim Cương): pos=(265, -35), size=(475, 540), bgr_content_4.png
            var rightBox = CreateSliced("BoxRight", holder.transform, LoadSprite($"{UiRoot}/common/background/bgr_content_4.png"), Color.white, new Vector2(265f, -35f), new Vector2(475f, 540f));
            var rightContent = CreateSliced("bgr_content", rightBox.transform, LoadSprite($"{UiRoot}/common/background/bgr_content_1.png"), Color.white, new Vector2(0f, -6f), new Vector2(438f, 494f));
            CreateSliced("bgr_content_inner", rightContent.transform, LoadSprite($"{UiRoot}/common/background/bgr_content_2.png"), Color.white, new Vector2(0f, -12f), new Vector2(420f, 452f));

            var rightTitle = CreateImg("BroadTitle", rightBox.transform, LoadSprite($"{UiRoot}/luckybox/title_chest_gem.png"), new Vector2(0f, 250f), new Vector2(510f, 158f), true);
            CreateTxt("Title", rightTitle.transform, "Rương Kim Cương", new Vector2(0f, 36f), new Vector2(320f, 40f), 25, new Color(0.80f, 0.60f, 1f, 1f), TextAnchor.MiddleCenter, true);

            CreateTxt("Note", rightBox.transform, "Có thể nhận:", new Vector2(-115f, 175f), new Vector2(180f, 28f), 19, new Color(0.34f, 0.34f, 0.34f, 1f), TextAnchor.MiddleLeft, false);
            BuildChestPreviewIcons(rightBox.transform, new[] { $"{UiRoot}/common/icon/gem.png", $"{GadgetDir}/gadget_5.png", $"{GadgetDir}/gadget_8.png", $"{UiRoot}/consume/consume_5.png" });

            CreateTxt("Guarantee", rightBox.transform, "Mở 10 lần chắc chắn nhận thú cưng", new Vector2(0f, -54f), new Vector2(400f, 26f), 17, new Color(0f, 0.30f, 1f, 1f), TextAnchor.MiddleCenter, false);
            ctrl.gemFreeText = CreateTxt("GemFree", rightBox.transform, "Miễn phí mỗi 24h", new Vector2(0f, -84f), new Vector2(360f, 24f), 16, new Color(0.60f, 0f, 0.65f, 1f), TextAnchor.MiddleCenter, false);

            CreatePriceBox(rightBox.transform, "Price_1_Gem", new Vector2(-108f, -132f), $"{UiRoot}/common/icon/gem.png", "30");
            CreatePriceBox(rightBox.transform, "Price_10_Gem", new Vector2(108f, -132f), $"{UiRoot}/common/icon/gem.png", "270");

            ctrl.gemBox1Button = CreateBtn("Spin_1_Gem", rightBox.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_5.png"), "Mở 1 lần", new Vector2(-108f, -200f), new Vector2(166f, 60f), 19, Color.white, true);
            ctrl.gemBox10Button = CreateBtn("Spin_10_Gem", rightBox.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_1.png"), "Mở 10 lần", new Vector2(108f, -200f), new Vector2(168f, 62f), 19, Color.white, true);

            ctrl.resultText = CreateTxt("ResultBanner", holder.transform, "", new Vector2(0f, -315f), new Vector2(960f, 36f), 20, Color.yellow, TextAnchor.MiddleCenter, true);
            ctrl.closeButton = CreateBtn("Button_Close", holder.transform, LoadSprite($"{UiRoot}/common/button/btn_close_1.png"), "", new Vector2(510f, 250f), new Vector2(64f, 66f), 18, Color.white, false);

            root.transform.SetAsLastSibling();
            root.SetActive(false);
            lobby.luckyBoxPanel = ctrl;
        }

        private static void BuildChestPreviewIcons(Transform parent, string[] iconPaths)
        {
            Sprite border = LoadSprite($"{UiRoot}/common/border/round_border5.png");
            for (int i = 0; i < iconPaths.Length; i++)
            {
                float x = -142f + i * 95f;
                var slot = CreateImg($"Preview_{i}", parent, border, new Vector2(x, 76f), new Vector2(84f, 84f), true);
                CreateImg("Ico", slot.transform, LoadSprite(iconPaths[i]), Vector2.zero, new Vector2(64f, 64f), true);
            }
        }

        private static void CreatePriceBox(Transform parent, string name, Vector2 pos, string iconPath, string price)
        {
            var bg = CreateSliced(name, parent, LoadSprite($"{UiRoot}/common/background/bgr_content_3.png"), Color.white, pos, new Vector2(168f, 48f));
            CreateImg("Ico", bg.transform, LoadSprite(iconPath), new Vector2(-56f, 0f), new Vector2(34f, 34f), true);
            CreateTxt("Val", bg.transform, price, new Vector2(18f, 0f), new Vector2(110f, 32f), 20, Color.white, TextAnchor.MiddleCenter, true);
        }

        // ==================== 2. POPUP LUCKY SPIN (6-SLICE WHEEL + REWARDS LIST) ====================
        private static void BuildPopupLuckySpin(Transform canvas, LobbySceneController lobby)
        {
            if (lobby.luckySpinPanel != null) Object.DestroyImmediate(lobby.luckySpinPanel.gameObject);
            var old = canvas.Find("PopupLuckySpin");
            if (old != null) Object.DestroyImmediate(old.gameObject);

            var root = CreateFullscreenRoot("PopupLuckySpin", canvas, new Color(0f, 0f, 0f, 0.92f));
            var ctrl = root.AddComponent<LuckySpinPanelController>();
            ctrl.spinClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/sm_spinning.ogg");
            ctrl.resultClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/sm_result.ogg");

            var holder = CreateScaledHolder(root.transform, 1.08f, 1.06f);

            // Top_Bar
            ctrl.topEnergyText = CreateCurrencyPill(holder.transform, "Stamina", new Vector2(-210f, 290f), $"{UiRoot}/common/icon/energy.png", "30/30");
            ctrl.topGoldText = CreateCurrencyPill(holder.transform, "Gold", new Vector2(0f, 290f), $"{UiRoot}/common/icon/gold.png", "180,000");
            ctrl.topGemText = CreateCurrencyPill(holder.transform, "Diamond", new Vector2(210f, 290f), $"{UiRoot}/common/icon/gem.png", "765");

            // Main Bgr: pos=(0, -27), size=(960, 552), bgr_lucky2.png
            var bgr = CreateSliced("Bgr", holder.transform, LoadSprite($"{UiRoot}/luckyspin/bgr_lucky2.png"), Color.white, new Vector2(0f, -27f), new Vector2(960f, 552f));
            CreateTxt("Title", bgr.transform, "VÒNG QUAY MAY MẮN", new Vector2(0f, 232f), new Vector2(520f, 44f), 28, new Color(1f, 0.753f, 0.235f, 1f), TextAnchor.MiddleCenter, true);

            // Right Content Panel (bgrcontent)
            var rightBox = CreateSliced("bgrcontent", bgr.transform, LoadSprite($"{UiRoot}/luckyspin/bgr_lucky2.png"), new Color(0.95f, 0.92f, 1f, 0.96f), new Vector2(180f, -14f), new Vector2(540f, 415f));
            var starRow = CreateImg("StarIco", rightBox.transform, LoadSprite($"{UiRoot}/luckyspin/star.png"), new Vector2(-145f, 174f), new Vector2(32f, 32f), true);
            CreateTxt("StarDesc", rightBox.transform, "Tăng +1 Điểm May Mắn mỗi lượt quay!", new Vector2(22f, 174f), new Vector2(380f, 30f), 19, new Color(1f, 0.565f, 0f, 1f), TextAnchor.MiddleLeft, true);

            string[] rewardRows =
            {
                "• 100,000 Gold (Siêu thưởng!)",
                "• +50 Kim Cương & +150 EXP",
                "• 50,000 Gold • 30,000 Gold",
                "• +20 Kim Cương • 15,000 Gold",
                "• Phụ kiện hiếm & Đá cường hóa"
            };
            for (int r = 0; r < rewardRows.Length; r++)
                CreateTxt($"Row_{r}", rightBox.transform, rewardRows[r], new Vector2(0f, 108f - r * 48f), new Vector2(480f, 36f), 19, Color.white, TextAnchor.MiddleLeft, true);

            ctrl.statusText = CreateTxt("Status", rightBox.transform, "Quay 1 lượt tốn 10 Gem", new Vector2(0f, -162f), new Vector2(490f, 34f), 19, Color.yellow, TextAnchor.MiddleCenter, true);

            // Left Wheel: bgrspin (-265, -14, 447x447, Ellipse-11.png)
            var wheelBg = CreateImg("bgrspin", bgr.transform, LoadSprite($"{UiRoot}/luckyspin/Ellipse-11.png"), new Vector2(-265f, -14f), new Vector2(440f, 440f), true);
            var wheelPivot = new GameObject("LuckySpinWheel");
            wheelPivot.transform.SetParent(wheelBg.transform, false);
            var wpRt = wheelPivot.AddComponent<RectTransform>();
            wpRt.sizeDelta = new Vector2(400f, 400f);
            ctrl.wheelTransform = wpRt;

            Sprite sp1 = LoadSprite($"{UiRoot}/luckyspin/spin_1.png");
            Sprite sp2 = LoadSprite($"{UiRoot}/luckyspin/spin_2.png");
            Sprite r5 = LoadSprite($"{UiRoot}/common/border/round_border5.png");
            string[] sliceIcons =
            {
                $"{UiRoot}/common/icon/gold.png", $"{UiRoot}/common/icon/gem.png",
                $"{GadgetDir}/gadget_1.png", $"{UiRoot}/common/icon/gold.png",
                $"{UiRoot}/common/icon/gem.png", $"{GadgetDir}/gadget_3.png"
            };
            string[] sliceLabels = { "100k", "50G", "PK", "30k", "20G", "15k" };
            for (int i = 0; i < 6; i++)
            {
                var slot = new GameObject($"Slot_{i}");
                slot.transform.SetParent(wheelPivot.transform, false);
                var slRt = slot.AddComponent<RectTransform>();
                slRt.localRotation = Quaternion.Euler(0f, 0f, -i * 60f);

                var wedge = CreateImg("Wedge", slot.transform, (i % 2 == 0) ? sp1 : sp2, new Vector2(0f, 96f), new Vector2(182f, 182f), true);
                var icoBox = CreateImg("ItemBox", wedge.transform, r5, new Vector2(0f, 18f), new Vector2(62f, 62f), true);
                CreateImg("Ico", icoBox.transform, LoadSprite(sliceIcons[i]), Vector2.zero, new Vector2(48f, 48f), true);
                CreateTxt("Lbl", wedge.transform, sliceLabels[i], new Vector2(0f, -32f), new Vector2(90f, 26f), 18, new Color(0.463f, 0.282f, 0.165f, 1f), TextAnchor.MiddleCenter, false);
            }

            // Outer ring Ellipse.png (412x412)
            CreateImg("OuterEllipse", wheelBg.transform, LoadSprite($"{UiRoot}/luckyspin/Ellipse.png"), Vector2.zero, new Vector2(412f, 412f), true);

            // Center SpinBtn: spin_hanger.png (pointer pointing UP!)
            ctrl.spinButton = CreateBtn("SpinBtn", wheelBg.transform, LoadSprite($"{UiRoot}/luckyspin/spin_hanger.png"), "", Vector2.zero, new Vector2(130f, 158f), 20, Color.white, false);
            CreateTxt("QuayTxt", ctrl.spinButton.transform, "QUAY", new Vector2(0f, -2f), new Vector2(110f, 34f), 24, Color.white, TextAnchor.MiddleCenter, true);
            CreateImg("GemIco", ctrl.spinButton.transform, LoadSprite($"{UiRoot}/common/icon/gem.png"), new Vector2(-22f, -32f), new Vector2(24f, 24f), true);
            CreateTxt("FeeTxt", ctrl.spinButton.transform, "10", new Vector2(14f, -32f), new Vector2(44f, 24f), 19, Color.white, TextAnchor.MiddleLeft, true);

            CreateTxt("RefreshBottom", wheelBg.transform, "Tự động làm mới: 02:59:50", new Vector2(0f, -238f), new Vector2(360f, 28f), 18, Color.white, TextAnchor.MiddleCenter, true);

            ctrl.closeButton = CreateBtn("Close", bgr.transform, LoadSprite($"{UiRoot}/common/button/btn_close_1.png"), "", new Vector2(460f, 256f), new Vector2(64f, 66f), 18, Color.white, false);

            root.transform.SetAsLastSibling();
            root.SetActive(false);
            lobby.luckySpinPanel = ctrl;
        }

        // ==================== 3. SLOT MACHINE (3 REELS + LED RED + SMPayTable) ====================
        private static void BuildPopupSlotMachine(Transform canvas, LobbySceneController lobby)
        {
            if (lobby.slotMachinePanel != null) Object.DestroyImmediate(lobby.slotMachinePanel.gameObject);
            var old = canvas.Find("SlotMachine");
            if (old != null) Object.DestroyImmediate(old.gameObject);

            var root = CreateFullscreenRoot("SlotMachine", canvas, new Color(0f, 0f, 0f, 0.85f));
            var ctrl = root.AddComponent<SlotMachinePanelController>();
            ctrl.betClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/sm_bet.ogg");
            ctrl.spinClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/sm_spinning.ogg");
            ctrl.resultClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/sm_result.ogg");
            ctrl.cashoutClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/sm_cashout.ogg");
            ctrl.stopReelClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/button_click.ogg");

            var holder = CreateScaledHolder(root.transform, 1.12f, 1.10f);

            // Top Drawer (Extendable Leaderboard on Left)
            var topDrawer = CreateSliced("TopDrawer", holder.transform, LoadSprite($"{UiRoot}/slotmachine/bgr_round_sm.png"), Color.white, new Vector2(-430f, -25f), new Vector2(260f, 410f));
            CreateTxt("TopTitle", topDrawer.transform, "TOP JACKPOT", new Vector2(0f, 174f), new Vector2(230f, 32f), 22, new Color(0.102f, 0.984f, 0.863f, 1f), TextAnchor.MiddleCenter, true);
            CreateImg("Line", topDrawer.transform, LoadSprite($"{UiRoot}/slotmachine/line_sm.png"), new Vector2(0f, 146f), new Vector2(220f, 4f), false);
            for (int t = 0; t < 5; t++)
            {
                var row = CreateSliced($"TopRow_{t}", topDrawer.transform, LoadSprite($"{UiRoot}/slotmachine/bgr_item_sm1.png"), Color.white, new Vector2(0f, 100f - t * 58f), new Vector2(230f, 48f));
                CreateTxt("Txt", row.transform, $"#{t + 1}. Boomer{t + 1}  +{(5 - t) * 500}G", Vector2.zero, new Vector2(215f, 34f), 15, Color.white, TextAnchor.MiddleCenter, true);
            }
            topDrawer.SetActive(false);
            ctrl.topDrawerRoot = topDrawer;

            // Main Machine Body: Rounds (720x448, pos=(0, -25), bgr_slot_machine.png)
            var machine = CreateImg("Rounds", holder.transform, LoadSprite($"{UiRoot}/slotmachine/bgr_slot_machine.png"), new Vector2(0f, -25f), new Vector2(720f, 448f), false);

            // Flashing Title on top: pos=(0, 228), size=(392, 116)
            CreateImg("Title", machine.transform, LoadSprite($"{UiRoot}/slotmachine/title_slot_machine.png"), new Vector2(0f, 224f), new Vector2(392f, 116f), true);

            // Extend Left Button
            ctrl.extendTopButton = CreateBtn("Extend", machine.transform, LoadSprite($"{UiRoot}/slotmachine/extend_sm.png"), "", new Vector2(-366f, 0f), new Vector2(36f, 40f), 14, Color.white, false);

            // Main 3-Reel Window: pos=(-100, 12), size=(372, 236), bgr_slot.png
            var mainWin = CreateImg("Main", machine.transform, LoadSprite($"{UiRoot}/slotmachine/bgr_slot.png"), new Vector2(-94f, 14f), new Vector2(372f, 236f), false);

            // JackPot Red LED Box: top-right of Main
            var jpBox = CreateSliced("JackPot", mainWin.transform, LoadSprite($"{UiRoot}/slotmachine/bgr_digital.png"), Color.white, new Vector2(56f, 134f), new Vector2(276f, 46f));
            CreateImg("JpLbl", jpBox.transform, LoadSprite($"{UiRoot}/slotmachine/jackpot.png"), new Vector2(-180f, 0f), new Vector2(130f, 32f), true);
            CreateImg("JpGem", jpBox.transform, LoadSprite($"{UiRoot}/common/icon/gem.png"), new Vector2(-106f, 0f), new Vector2(36f, 36f), true);
            ctrl.jackpotText = CreateTxt("JpVal", jpBox.transform, "5,000", new Vector2(22f, 0f), new Vector2(190f, 40f), 32, new Color(1f, 0.067f, 0.067f, 1f), TextAnchor.MiddleCenter, true);

            // 3 Reels x 3 Rows of Real item_sm_*.png sprites
            Sprite[] smSprites = new Sprite[10];
            for (int s = 1; s <= 10; s++) smSprites[s - 1] = LoadSprite($"{SlotItemDir}/item_sm_{s}.png");
            ctrl.slotItemSprites = smSprites;
            ctrl.reelIconImages = new Image[9];
            ctrl.reelTexts = new Text[3];
            float[] reelX = { -115f, 0f, 115f };
            float[] rowY = { 72f, 0f, -72f };
            for (int col = 0; col < 3; col++)
            {
                for (int row = 0; row < 3; row++)
                {
                    int idx = col * 3 + row;
                    var ico = CreateImg($"Reel_{col}_{row}", mainWin.transform, smSprites[(col * 3 + row) % 10], new Vector2(reelX[col], rowY[row]), new Vector2(78f, 68f), true);
                    ctrl.reelIconImages[idx] = ico;
                }
                // Hidden compatibility Text so existing animation logic updates cleanly
                ctrl.reelTexts[col] = CreateTxt($"ReelTxt_{col}", mainWin.transform, "", new Vector2(reelX[col], -110f), new Vector2(96f, 20f), 11, new Color(1f, 1f, 1f, 0f), TextAnchor.MiddleCenter, false);
            }
            CreateImg("Bound", mainWin.transform, LoadSprite($"{UiRoot}/slotmachine/bound_slot.png"), Vector2.zero, new Vector2(376f, 240f), false);

            // Bottom Pay LED Boxes (WIN left, BET right)
            var winBox = CreateSliced("WinBox", machine.transform, LoadSprite($"{UiRoot}/slotmachine/bgr_digital.png"), Color.white, new Vector2(-200f, -158f), new Vector2(196f, 46f));
            CreateTxt("WinLbl", winBox.transform, "WIN", new Vector2(-68f, 34f), new Vector2(70f, 24f), 18, new Color(0.941f, 0.890f, 0.043f, 1f), TextAnchor.MiddleLeft, true);
            CreateImg("WinGem", winBox.transform, LoadSprite($"{UiRoot}/common/icon/gem.png"), new Vector2(-72f, 0f), new Vector2(32f, 32f), true);
            ctrl.winText = CreateTxt("WinVal", winBox.transform, "0", new Vector2(18f, 0f), new Vector2(130f, 36f), 28, new Color(1f, 0.067f, 0.067f, 1f), TextAnchor.MiddleCenter, true);

            var betBox = CreateSliced("BetBox", machine.transform, LoadSprite($"{UiRoot}/slotmachine/bgr_digital.png"), Color.white, new Vector2(12f, -158f), new Vector2(196f, 46f));
            CreateTxt("BetLbl", betBox.transform, "BET", new Vector2(-68f, 34f), new Vector2(70f, 24f), 18, Color.white, TextAnchor.MiddleLeft, true);
            CreateImg("BetGem", betBox.transform, LoadSprite($"{UiRoot}/common/icon/gem.png"), new Vector2(-72f, 0f), new Vector2(32f, 32f), true);
            ctrl.betText = CreateTxt("BetVal", betBox.transform, "10", new Vector2(18f, 0f), new Vector2(130f, 36f), 28, new Color(1f, 0.067f, 0.067f, 1f), TextAnchor.MiddleCenter, true);

            // Right Action Column (5 original buttons: Info, BetMax, Bet-, Bet+, Spin)
            ctrl.infoButton = CreateBtn("Info", machine.transform, LoadSprite($"{UiRoot}/slotmachine/info.png"), "", new Vector2(238f, 146f), new Vector2(124f, 58f), 16, Color.white, false);
            ctrl.maxBetButton = CreateBtn("BetMax", machine.transform, LoadSprite($"{UiRoot}/slotmachine/bet_max.png"), "", new Vector2(238f, 78f), new Vector2(124f, 58f), 16, Color.white, false);
            ctrl.minusBetButton = CreateBtn("BetMinus", machine.transform, LoadSprite($"{UiRoot}/slotmachine/bet-.png"), "", new Vector2(238f, 10f), new Vector2(124f, 58f), 16, Color.white, false);
            ctrl.plusBetButton = CreateBtn("BetPlus", machine.transform, LoadSprite($"{UiRoot}/slotmachine/bet+.png"), "", new Vector2(238f, -58f), new Vector2(124f, 58f), 16, Color.white, false);
            ctrl.spinReadySprite = LoadSprite($"{UiRoot}/slotmachine/spin.png");
            ctrl.spinBusySprite = LoadSprite($"{UiRoot}/slotmachine/spin2.png");
            ctrl.spinButton = CreateBtn("Spin", machine.transform, ctrl.spinReadySprite, "", new Vector2(238f, -138f), new Vector2(148f, 72f), 16, Color.white, false);

            ctrl.resultText = CreateTxt("ResultTxt", machine.transform, "", new Vector2(-94f, -206f), new Vector2(440f, 28f), 17, Color.yellow, TextAnchor.MiddleCenter, true);
            ctrl.closeButton = CreateBtn("Close", machine.transform, LoadSprite($"{UiRoot}/common/button/btn_close_1.png"), "", new Vector2(342f, 206f), new Vector2(64f, 66f), 18, Color.white, false);

            // Build SMPayTable Popup (716x550, bgr_round_sm.png)
            var payRoot = CreateSliced("SMPayTable", holder.transform, LoadSprite($"{UiRoot}/slotmachine/bgr_round_sm.png"), Color.white, Vector2.zero, new Vector2(716f, 550f));
            CreateTxt("PayTitle", payRoot.transform, "BẢNG THƯỞNG", new Vector2(0f, 232f), new Vector2(360f, 38f), 27, new Color(0.102f, 0.984f, 0.863f, 1f), TextAnchor.MiddleCenter, true);
            CreateTxt("PayNote", payRoot.transform, "Thưởng nhân theo mức cược", new Vector2(0f, 192f), new Vector2(420f, 28f), 20, new Color(0.961f, 0.804f, 0.082f, 1f), TextAnchor.MiddleCenter, true);
            string[] mults = { "JACKPOT", "x50", "x25", "x15", "x8", "x5" };
            for (int r = 0; r < mults.Length; r++)
            {
                var cell = CreateSliced($"PayCell_{r}", payRoot.transform, LoadSprite($"{UiRoot}/slotmachine/bgr_item_sm1.png"), Color.white, new Vector2(0f, 130f - r * 72f), new Vector2(660f, 62f));
                for (int k = 0; k < 3; k++)
                    CreateImg($"Sym_{k}", cell.transform, smSprites[r % 10], new Vector2(-240f + k * 74f, 0f), new Vector2(54f, 54f), true);
                var arr = CreateImg("Arrow", cell.transform, LoadSprite($"{UiRoot}/actionscene/next_btn.png"), new Vector2(40f, 0f), new Vector2(30f, 42f), true);
                arr.rectTransform.localScale = new Vector3(-1f, 1f, 1f);
                CreateTxt("Mult", cell.transform, mults[r], new Vector2(185f, 0f), new Vector2(210f, 38f), 28, r == 0 ? Color.yellow : Color.white, TextAnchor.MiddleCenter, true);
            }
            ctrl.payTableCloseButton = CreateBtn("ClosePay", payRoot.transform, LoadSprite($"{UiRoot}/common/button/btn_close_1.png"), "", new Vector2(342f, 260f), new Vector2(66f, 66f), 18, Color.white, false);
            payRoot.SetActive(false);
            ctrl.payTableRoot = payRoot;

            root.transform.SetAsLastSibling();
            root.SetActive(false);
            lobby.slotMachinePanel = ctrl;
        }

        private static GameObject CreateFullscreenRoot(string name, Transform canvas, Color dimColor)
        {
            var go = new GameObject(name);
            go.transform.SetParent(canvas, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            go.AddComponent<Image>().color = dimColor;
            return go;
        }

        private static GameObject CreateScaledHolder(Transform parent, float sx, float sy)
        {
            var go = new GameObject("Holder");
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(1136f, 640f);
            rt.localScale = new Vector3(sx, sy, 1f);
            return go;
        }

        private static Text CreateCurrencyPill(Transform parent, string name, Vector2 pos, string iconPath, string val)
        {
            var bg = CreateSliced(name, parent, LoadSprite($"{LobbyIcons}/PlayerBGR.png"), Color.white, pos, new Vector2(186f, 42f));
            CreateImg("Ico", bg.transform, LoadSprite(iconPath), new Vector2(-80f, 0f), new Vector2(44f, 44f), true);
            var txt = CreateTxt("Val", bg.transform, val, Vector2.zero, new Vector2(115f, 30f), 19, Color.white, TextAnchor.MiddleCenter, true);
            CreateImg("Add", bg.transform, LoadSprite($"{LobbyIcons}/Add_Btn.png"), new Vector2(80f, 0f), new Vector2(40f, 40f), true);
            return txt;
        }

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
