using System.Collections.Generic;
using BoomBa.Core;
using BoomBa.Data;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.UI
{
    public class UfoAndChooseEquipController : MonoBehaviour
    {
        public EquipPanelController equipPanel;
        public SkeletonGraphic leftUfoSpine;

        [Header("UFO Assets (5 UFOs)")]
        public Sprite[] ufoIcons;                 // ico_ufo_1..5
        public SkeletonDataAsset[] ufoSkeletons;  // UFO1..5

        [Header("1. PopupUFO (740x520.8)")]
        public GameObject popupUfo;
        public Button ufoBackdropBtn;
        public Button ufoCloseBtn;
        public Button ufoAcceptBtn;
        public SkeletonGraphic popupUfoSpine;
        public Text popupUfoNameTxt;
        public Image popupUfoExpFill;
        public Text popupUfoExpTxt;
        public Text popupUfoExpDeltaTxt;
        public Text popupUfoHpTxt;
        public Text popupUfoAtkTxt;
        public RectTransform popupUfoMaterialGrid;

        [Header("2. PopupChooseEquip (725x500)")]
        public GameObject popupChooseEquip;
        public Button chooseBackdropBtn;
        public Button chooseCloseBtn;
        public Button slot1Btn;
        public Image slot1Icon;
        public Button slot2Btn;
        public Image slot2Icon;
        public Text chooseToastTxt;
        public RectTransform chooseGridContent;

        [Header("3. PopupBoomAll (780x460)")]
        public GameObject popupBoomAll;
        public Button boomAllBackdropBtn;
        public Button boomAllCloseBtn;
        public RectTransform boomAllGridContent;

        [Header("Shared Sprites")]
        public Sprite[] consumeItemSprites;
        [Header("Authentic Battle Item Icons (18, 38..47)")]
        public Sprite[] authenticBattleItemSprites;
        public Sprite bgrItemLabelSprite;
        public Sprite labelSymbolSprite;
        public Sprite btnJoinSprite;
        public Sprite gemSprite;
        public Sprite hpIconSprite;
        public Sprite atkIconSprite;
        public Sprite infoSymbolSprite;
        public Sprite focusItem2Sprite;
        public Sprite maskRoundSprite;
        public Sprite roundBorder1Sprite;
        public Sprite bgrContent6Sprite;
        public Sprite bgrRound4Sprite;
        public Sprite bgrLabelSprite;
        public Sprite bgrLvl1Sprite;

        private int _editingUfoId = 1;
        private int _pendingExp;
        private bool _initialized;

        private void Awake()
        {
            if (equipPanel == null) equipPanel = GetComponent<EquipPanelController>();
            HookCallbacks();
            EnsureInitialized();
        }

        private void OnEnable()
        {
            HookCallbacks();
            RefreshLeftUfoSpine();
        }

        private void HookCallbacks()
        {
            if (equipPanel != null)
                equipPanel.OnCustomUfoTabRender = RenderUfoTab;
        }

        private void WireButtons()
        {
            if (ufoBackdropBtn != null) ufoBackdropBtn.onClick.AddListener(CloseAll);
            if (ufoCloseBtn != null) ufoCloseBtn.onClick.AddListener(CloseAll);
            if (ufoAcceptBtn != null) ufoAcceptBtn.onClick.AddListener(OnUfoAcceptUpgrade);

            if (chooseBackdropBtn != null) chooseBackdropBtn.onClick.AddListener(CloseAll);
            if (chooseCloseBtn != null) chooseCloseBtn.onClick.AddListener(CloseAll);
            if (slot1Btn != null) slot1Btn.onClick.AddListener(() => OnBattleSlotClicked(0));
            if (slot2Btn != null) slot2Btn.onClick.AddListener(() => OnBattleSlotClicked(1));

            if (boomAllBackdropBtn != null) boomAllBackdropBtn.onClick.AddListener(CloseAll);
            if (boomAllCloseBtn != null) boomAllCloseBtn.onClick.AddListener(CloseAll);
        }

        private void EnsureInitialized()
        {
            if (_initialized) return;
            WireButtons();
            _initialized = true;
        }

        public void CloseAll()
        {
            equipPanel?.Lobby?.PlayClick();
            if (popupUfo != null) popupUfo.SetActive(false);
            if (popupChooseEquip != null) popupChooseEquip.SetActive(false);
            if (popupBoomAll != null) popupBoomAll.SetActive(false);
        }

        public void RefreshLeftUfoSpine()
        {
            if (leftUfoSpine == null || ufoSkeletons == null) return;
            int id = UfoManager.SelectedUfoId;
            if (id >= 1 && id <= ufoSkeletons.Length && ufoSkeletons[id - 1] != null && UfoManager.IsUfoOwned(id))
            {
                leftUfoSpine.gameObject.SetActive(true);
                ApplySpine(leftUfoSpine, ufoSkeletons[id - 1], "Idle");
            }
            else
            {
                leftUfoSpine.gameObject.SetActive(false);
            }
        }

        // ==================== TAB 7: ItemUFOGroup (638x184, 2x ItemUFO 312x184) ====================
        private void RenderUfoTab(RectTransform contentRoot)
        {
            RefreshLeftUfoSpine();
            var ufos = UfoManager.GetAllUfos();
            float cardW = 312f, cardH = 184f, gapX = 14f, gapY = 12f;
            int rows = Mathf.CeilToInt(ufos.Count / 2f);
            contentRoot.sizeDelta = new Vector2(666f, rows * (cardH + gapY) + 16f);

            for (int i = 0; i < ufos.Count; i++)
            {
                var u = ufos[i];
                int col = i % 2, row = i / 2;
                float x = -163f + col * (cardW + gapX);
                float y = -10f - cardH * 0.5f - row * (cardH + gapY);

                bool owned = UfoManager.IsUfoOwned(u.id);
                bool selected = owned && (UfoManager.SelectedUfoId == u.id);
                int lv = UfoManager.GetUfoLevel(u.id);

                var cardGo = new GameObject($"ItemUFO_{u.id}");
                cardGo.transform.SetParent(contentRoot, false);
                var rt = cardGo.AddComponent<RectTransform>();
                rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 1f);
                rt.anchoredPosition = new Vector2(x, y);
                rt.sizeDelta = new Vector2(cardW, cardH);

                var bg = cardGo.AddComponent<Image>();
                bg.sprite = bgrItemLabelSprite;
                bg.type = Image.Type.Sliced;
                bg.color = owned ? Color.white : new Color(0.65f, 0.65f, 0.68f, 1f);
                var btn = cardGo.AddComponent<Button>();
                btn.targetGraphic = bg;

                int capturedId = u.id;
                btn.onClick.AddListener(() =>
                {
                    equipPanel?.Lobby?.PlayClick();
                    if (owned)
                    {
                        UfoManager.SelectedUfoId = capturedId;
                        RefreshLeftUfoSpine();
                        equipPanel?.RefreshView();
                        OpenPopupUfo(capturedId);
                    }
                });

                // IconUFO (224x120)
                Sprite ico = (ufoIcons != null && u.id >= 1 && u.id <= ufoIcons.Length) ? ufoIcons[u.id - 1] : null;
                CreateImg("IconUFO", cardGo.transform, ico, new Vector2(0f, 22f), new Vector2(210f, 106f), owned ? Color.white : new Color(0.55f, 0.55f, 0.55f, 0.9f), true);
                CreateTxt("UfoName", cardGo.transform, $"{u.name} (Lv.{lv})", new Vector2(-56f, 68f), new Vector2(180f, 24f), 15, new Color(1f, 0.90f, 0.35f, 1f), TextAnchor.MiddleLeft, true);

                if (owned)
                {
                    var hpBar = CreateSliced("Hp", cardGo.transform, labelSymbolSprite, new Vector2(-72f, -58f), new Vector2(123f, 29f), Color.white);
                    CreateImg("HpIco", hpBar.transform, hpIconSprite, new Vector2(-54f, 0f), new Vector2(40f, 39f), Color.white, true);
                    int hp = u.EffectiveHp(lv) + UfoManager.GetUfoBonusHpPoints(u.id);
                    CreateTxt("HpVal", hpBar.transform, hp.ToString(), new Vector2(12f, 0f), new Vector2(82f, 24f), 17, Color.white, TextAnchor.MiddleCenter, true);

                    var atkBar = CreateSliced("Atk", cardGo.transform, labelSymbolSprite, new Vector2(72f, -58f), new Vector2(123f, 29f), Color.white);
                    CreateImg("AtkIco", atkBar.transform, atkIconSprite, new Vector2(-54f, 0f), new Vector2(40f, 39f), Color.white, true);
                    int atk = u.EffectiveAtk(lv) + UfoManager.GetUfoBonusAtkPoints(u.id);
                    CreateTxt("AtkVal", atkBar.transform, atk.ToString(), new Vector2(12f, 0f), new Vector2(82f, 24f), 17, Color.white, TextAnchor.MiddleCenter, true);

                    var infoGo = CreateBtn("Button_Info", cardGo.transform, infoSymbolSprite, "", new Vector2(122f, -14f), new Vector2(36f, 37f), 14, Color.white, false);
                    string uName = u.name;
                    string uDesc = $"{u.des}\nHiệu ứng: {u.effect} (+{hp} HP, +{atk} ATK)";
                    infoGo.onClick.AddListener(() => equipPanel?.OnSkillInfoRequested?.Invoke(uName, uDesc, ico));
                }
                else
                {
                    int price = u.price > 0 ? u.price : 500;
                    var buyBtn = CreateBtn("PriceBtn", cardGo.transform, btnJoinSprite, "", new Vector2(0f, -58f), new Vector2(156f, 40f), 17, Color.white, true);
                    CreateImg("GemIco", buyBtn.transform, gemSprite, new Vector2(-46f, 0f), new Vector2(28f, 29f), Color.white, true);
                    CreateTxt("PriceVal", buyBtn.transform, price.ToString(), new Vector2(14f, 0f), new Vector2(96f, 26f), 18, Color.white, TextAnchor.MiddleCenter, true);
                    buyBtn.onClick.AddListener(() =>
                    {
                        if (PlayerEconomy.TrySpendGem(price))
                        {
                            UfoManager.SetUfoOwned(capturedId, true);
                            // Buying unlocks the UFO; equipping remains an explicit player action.
                            equipPanel?.Lobby?.RefreshAll();
                            equipPanel?.RefreshView();
                        }
                    });
                }

                if (selected && focusItem2Sprite != null)
                {
                    var tick = CreateImg("UsedTick", cardGo.transform, focusItem2Sprite, new Vector2(96f, 62f), new Vector2(116f, 58f), Color.white, true);
                    CreateTxt("TickTxt", tick.transform, "Đang dùng", new Vector2(12f, 8f), new Vector2(80f, 20f), 12, new Color(1f, 0.957f, 0.957f, 1f), TextAnchor.MiddleCenter, true);
                }
            }
        }

        // ==================== 1. PopupUFO (740x520.8) ====================
        public void OpenPopupUfo(int ufoId)
        {
            _editingUfoId = ufoId;
            _pendingExp = 0;
            CloseAll();
            if (popupUfo == null) return;
            popupUfo.SetActive(true);
            popupUfo.transform.SetAsLastSibling();
            RefreshPopupUfoView();
        }

        private void RefreshPopupUfoView()
        {
            var u = UfoManager.GetUfoById(_editingUfoId);
            if (u == null) return;
            int lv = UfoManager.GetUfoLevel(_editingUfoId);
            bool isMax = lv >= UfoManager.MaxUfoLevel;
            if (isMax) _pendingExp = 0;
            int exp = UfoManager.GetUfoExp(_editingUfoId) + _pendingExp;
            int req = UfoManager.GetUfoExpRequired(lv);
            int goldCost = _pendingExp * 40;

            if (popupUfoNameTxt != null) popupUfoNameTxt.text = $"{u.name} (Lv.{lv})";
            if (popupUfoExpTxt != null) popupUfoExpTxt.text = isMax ? "MAX LV.30" : $"{exp}/{req}";
            if (popupUfoExpDeltaTxt != null) popupUfoExpDeltaTxt.text = (!isMax && _pendingExp > 0) ? $"+{_pendingExp} (-{goldCost:N0} Vàng)" : "";
            if (popupUfoExpFill != null)
            {
                var rt = popupUfoExpFill.rectTransform;
                rt.anchorMax = new Vector2(isMax ? 1f : Mathf.Clamp01((float)exp / Mathf.Max(1, req)), 1f);
            }
            if (popupUfoHpTxt != null) popupUfoHpTxt.text = (u.EffectiveHp(lv) + UfoManager.GetUfoBonusHpPoints(_editingUfoId)).ToString();
            if (popupUfoAtkTxt != null) popupUfoAtkTxt.text = (u.EffectiveAtk(lv) + UfoManager.GetUfoBonusAtkPoints(_editingUfoId)).ToString();

            if (popupUfoSpine != null && ufoSkeletons != null && _editingUfoId >= 1 && _editingUfoId <= ufoSkeletons.Length)
                ApplySpine(popupUfoSpine, ufoSkeletons[_editingUfoId - 1], "Idle");

            if (popupUfoMaterialGrid != null)
            {
                for (int i = popupUfoMaterialGrid.childCount - 1; i >= 0; i--)
                    Destroy(popupUfoMaterialGrid.GetChild(i).gameObject);

                int matCount = consumeItemSprites != null ? Mathf.Min(5, consumeItemSprites.Length) : 0;
                for (int i = 0; i < matCount; i++)
                {
                    int expGain = 50 + i * 25;
                    var slotBtn = CreateBtn($"Mat_{i}", popupUfoMaterialGrid, maskRoundSprite, "", Vector2.zero, new Vector2(96f, 96f), 14, Color.white, false);
                    CreateImg("Ico", slotBtn.transform, consumeItemSprites[i], Vector2.zero, new Vector2(74f, 74f), Color.white, true);
                    CreateImg("Border", slotBtn.transform, roundBorder1Sprite, Vector2.zero, new Vector2(96f, 96f), Color.white, true);
                    CreateTxt("ExpLbl", slotBtn.transform, $"+{expGain}", new Vector2(0f, -32f), new Vector2(80f, 22f), 15, new Color(0.467f, 0.882f, 0.486f, 1f), TextAnchor.MiddleCenter, true);
                    slotBtn.onClick.AddListener(() =>
                    {
                        equipPanel?.Lobby?.PlayClick();
                        _pendingExp += expGain;
                        RefreshPopupUfoView();
                    });
                }
            }
        }

        private void OnUfoAcceptUpgrade()
        {
            equipPanel?.Lobby?.PlayClick();
            if (_pendingExp > 0)
            {
                int hpAdd = _pendingExp / 2;
                int atkAdd = _pendingExp - hpAdd;
                int curTotal = UfoManager.GetUfoBonusHpPoints(_editingUfoId) + UfoManager.GetUfoBonusAtkPoints(_editingUfoId);
                if (curTotal >= UfoManager.MaxUfoStatPoints)
                {
                    if (popupUfoExpDeltaTxt != null)
                        popupUfoExpDeltaTxt.text = $"Đã đạt trần {UfoManager.MaxUfoStatPoints:N0} điểm UFO!";
                    _pendingExp = 0;
                    RefreshPopupUfoView();
                    return;
                }
                int allowed = Mathf.Min(_pendingExp, UfoManager.MaxUfoStatPoints - curTotal);
                int goldCost = allowed * 40;
                if (!PlayerEconomy.TrySpendGold(goldCost))
                {
                    if (popupUfoExpDeltaTxt != null)
                        popupUfoExpDeltaTxt.text = $"Thiếu Vàng! Cần {goldCost:N0}";
                    return;
                }
                int hpPart = allowed / 2;
                int atkPart = allowed - hpPart;
                if (hpPart > 0) UfoManager.TryAddUfoStatPoints(_editingUfoId, true, hpPart);
                if (atkPart > 0) UfoManager.TryAddUfoStatPoints(_editingUfoId, false, atkPart);
                UfoManager.AddUfoExp(_editingUfoId, allowed);
                _pendingExp = 0;
            }
            CloseAll();
            RefreshLeftUfoSpine();
            equipPanel?.Lobby?.RefreshAll();
            equipPanel?.RefreshView();
        }

        // ==================== 2. PopupChooseEquip (725x500) ====================
        public void OpenChooseEquip()
        {
            EnsureInitialized();
            CloseAll();
            if (popupChooseEquip == null) return;
            if (popupChooseEquip.transform.parent != null && !popupChooseEquip.transform.parent.gameObject.activeInHierarchy)
            {
                var canvas = GetComponentInParent<Canvas>(true);
                if (canvas != null)
                    popupChooseEquip.transform.SetParent(canvas.transform, false);
            }
            popupChooseEquip.SetActive(true);
            popupChooseEquip.transform.SetAsLastSibling();
            if (chooseToastTxt != null) chooseToastTxt.text = "Chọn tối đa 2 vật phẩm tiêu hao mang vào trận";
            RefreshChooseEquipView();
        }

        public Sprite GetAuthenticBattleItemSprite(int itemId)
        {
            var ids = BoomBa.Battle.BattleConsumableController.AuthenticBattleItemIds;
            int idx = System.Array.IndexOf(ids, itemId);
            if (idx >= 0 && authenticBattleItemSprites != null && idx < authenticBattleItemSprites.Length && authenticBattleItemSprites[idx] != null)
                return authenticBattleItemSprites[idx];
            if (consumeItemSprites != null && consumeItemSprites.Length > 0)
                return consumeItemSprites[Mathf.Abs(idx >= 0 ? idx : itemId - 1) % consumeItemSprites.Length];
            return null;
        }

        private void RefreshChooseEquipView()
        {
            int s0 = UfoManager.GetBattleItemSlot(0);
            int s1 = UfoManager.GetBattleItemSlot(1);

            if (!IsChooseEquipItemId(s0))
            {
                s0 = 0;
                UfoManager.SetBattleItemSlot(0, 0);
            }
            if (!IsChooseEquipItemId(s1) || s1 == s0)
            {
                s1 = 0;
                UfoManager.SetBattleItemSlot(1, 0);
            }

            UpdateSlotIcon(slot1Icon, s0);
            UpdateSlotIcon(slot2Icon, s1);

            if (chooseGridContent == null) return;
            for (int i = chooseGridContent.childCount - 1; i >= 0; i--)
                Destroy(chooseGridContent.GetChild(i).gameObject);

            var grid = chooseGridContent.GetComponent<GridLayoutGroup>();
            if (grid != null)
            {
                grid.cellSize = new Vector2(88f, 92f);
                grid.spacing = new Vector2(8f, 8f);
                grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
                grid.constraintCount = 6;
            }

            var ids = BoomBa.Battle.BattleConsumableController.AuthenticBattleItemIds;
            for (int i = 0; i < ids.Length; i++)
            {
                int itemId = ids[i];
                if (!IsChooseEquipItemId(itemId)) continue;
                int qty = UfoManager.GetConsumeItemQty(itemId);
                Sprite ico = GetAuthenticBattleItemSprite(itemId);
                string itemName = BoomBa.Battle.BattleConsumableController.GetAuthenticItemName(itemId);
                var cell = CreateBtn($"ItemEquip_{itemId}", chooseGridContent, maskRoundSprite, "", Vector2.zero, new Vector2(88f, 92f), 14, Color.white, false);
                CreateImg("Icon", cell.transform, ico, new Vector2(0f, 12f), new Vector2(56f, 56f), Color.white, true);
                CreateImg("Border", cell.transform, roundBorder1Sprite, Vector2.zero, new Vector2(86f, 86f), Color.white, true);
                CreateTxt("NameLbl", cell.transform, itemName, new Vector2(0f, -22f), new Vector2(84f, 18f), 11, new Color(1f, 0.94f, 0.65f, 1f), TextAnchor.MiddleCenter, true);
                CreateTxt("Number", cell.transform, $"x{qty}", new Vector2(0f, -36f), new Vector2(80f, 16f), 13, Color.white, TextAnchor.MiddleCenter, true);
                cell.onClick.AddListener(() => OnChooseConsumeItem(itemId));
            }
        }

        private void UpdateSlotIcon(Image img, int itemId)
        {
            if (img == null) return;
            Sprite sp = itemId > 0 ? GetAuthenticBattleItemSprite(itemId) : null;
            if (sp != null)
            {
                img.enabled = true;
                img.sprite = sp;
                img.preserveAspect = true;
            }
            else
            {
                img.enabled = false;
            }
        }

        private void OnBattleSlotClicked(int slotIdx)
        {
            equipPanel?.Lobby?.PlayClick();
            if (UfoManager.GetBattleItemSlot(slotIdx) > 0)
            {
                UfoManager.SetBattleItemSlot(slotIdx, 0);
                if (chooseToastTxt != null) chooseToastTxt.text = $"Đã tháo vật phẩm ở Ô {slotIdx + 1}";
                RefreshChooseEquipView();
            }
        }

        private void OnChooseConsumeItem(int itemId)
        {
            equipPanel?.Lobby?.PlayClick();
            if (!IsChooseEquipItemId(itemId)) return;
            int qty = UfoManager.GetConsumeItemQty(itemId);
            if (qty <= 0)
            {
                if (chooseToastTxt != null) chooseToastTxt.text = "Vật phẩm đã hết! Hãy mua thêm ở Cửa hàng.";
                return;
            }
            int s0 = UfoManager.GetBattleItemSlot(0);
            int s1 = UfoManager.GetBattleItemSlot(1);
            if (s0 == itemId || s1 == itemId)
            {
                if (chooseToastTxt != null) chooseToastTxt.text = "Vật phẩm đã được trang bị!";
                return;
            }
            if (s0 == 0)
            {
                UfoManager.SetBattleItemSlot(0, itemId);
                if (chooseToastTxt != null) chooseToastTxt.text = $"Đã gắn {BoomBa.Battle.BattleConsumableController.GetAuthenticItemName(itemId)} vào Ô 1";
            }
            else if (s1 == 0)
            {
                UfoManager.SetBattleItemSlot(1, itemId);
                if (chooseToastTxt != null) chooseToastTxt.text = $"Đã gắn {BoomBa.Battle.BattleConsumableController.GetAuthenticItemName(itemId)} vào Ô 2";
            }
            else
            {
                if (chooseToastTxt != null) chooseToastTxt.text = "Đã đủ 2 ô vật phẩm trận! Bấm vào ô để tháo.";
            }
            RefreshChooseEquipView();
        }

        private static bool IsChooseEquipItemId(int itemId)
        {
            return itemId >= 38 && itemId <= 47;
        }

        // ==================== 3. PopupBoomAll (780x460, 2-col 340x130) ====================
        public void OpenBoomAll()
        {
            CloseAll();
            if (popupBoomAll == null || boomAllGridContent == null || equipPanel?.Lobby?.bombIcons == null) return;
            popupBoomAll.SetActive(true);
            popupBoomAll.transform.SetAsLastSibling();

            for (int i = boomAllGridContent.childCount - 1; i >= 0; i--)
                Destroy(boomAllGridContent.GetChild(i).gameObject);

            var icons = equipPanel.Lobby.bombIcons;
            for (int i = 0; i < icons.Length; i++)
            {
                int bId = i + 1;
                var bDb = GameDatabaseLoader.GetBombById(bId);
                int lv = PlayerEconomy.GetBombLevel(bId);
                int atk = bDb != null ? bDb.GetTotalAtk(lv) : 100;
                bool selected = (GameSessionConfig.SelectedBombId == bId);

                var card = new GameObject($"BoomQuick_{bId}");
                card.transform.SetParent(boomAllGridContent, false);
                var bg = card.AddComponent<Image>();
                bg.sprite = bgrContent6Sprite;
                bg.type = Image.Type.Sliced;
                var btn = card.AddComponent<Button>();
                btn.targetGraphic = bg;
                int capId = bId;
                btn.onClick.AddListener(() =>
                {
                    equipPanel?.Lobby?.PlayClick();
                    GameSessionConfig.SelectedBombId = capId;
                    equipPanel?.Lobby?.RefreshAll();
                    equipPanel?.RefreshView();
                    CloseAll();
                });

                CreateSliced("Inner", card.transform, bgrRound4Sprite, Vector2.zero, new Vector2(332f, 122f), Color.white);
                var icoBox = CreateImg("IconBoom", card.transform, maskRoundSprite, new Vector2(-108f, 0f), new Vector2(92f, 92f), Color.white, true);
                CreateImg("BombIco", icoBox.transform, icons[i], Vector2.zero, new Vector2(72f, 72f), Color.white, true);
                CreateImg("Border", icoBox.transform, roundBorder1Sprite, Vector2.zero, new Vector2(94f, 94f), Color.white, true);
                var lvB = CreateImg("Lvl", icoBox.transform, bgrLvl1Sprite, new Vector2(34f, -30f), new Vector2(40f, 39f), Color.white, true);
                CreateTxt("Lv", lvB.transform, lv.ToString(), Vector2.zero, new Vector2(32f, 22f), 17, Color.white, TextAnchor.MiddleCenter, true);

                CreateTxt("Name", card.transform, bDb != null ? bDb.name : $"Bom {bId}", new Vector2(46f, 28f), new Vector2(190f, 26f), 17, new Color(0.25f, 0.24f, 0.23f, 1f), TextAnchor.MiddleLeft, false);
                var atkBar = CreateSliced("Atk", card.transform, bgrLabelSprite, new Vector2(34f, -22f), new Vector2(156f, 28f), Color.white);
                CreateImg("AtkIco", atkBar.transform, atkIconSprite, new Vector2(-66f, 0f), new Vector2(34f, 33f), Color.white, true);
                CreateTxt("AtkVal", atkBar.transform, atk.ToString(), new Vector2(8f, 0f), new Vector2(104f, 24f), 17, Color.white, TextAnchor.MiddleCenter, true);
                if (selected && focusItem2Sprite != null)
                    CreateImg("Used", card.transform, focusItem2Sprite, new Vector2(118f, 40f), new Vector2(86f, 43f), Color.white, true);
            }
        }

        private static void ApplySpine(SkeletonGraphic sg, SkeletonDataAsset data, string animName)
        {
            if (sg == null || data == null) return;
            if (sg.skeletonDataAsset != data || sg.Skeleton == null)
            {
                sg.skeletonDataAsset = data;
                if (data.atlasAssets != null && data.atlasAssets.Length > 0 && data.atlasAssets[0] != null &&
                    data.atlasAssets[0].materials != null && data.atlasAssets[0].materials.Length > 0)
                    sg.material = data.atlasAssets[0].materials[0];
                sg.startingAnimation = animName;
                sg.startingLoop = true;
                sg.Initialize(true);
            }
            if (sg.AnimationState != null && sg.SkeletonData != null)
            {
                var anim = sg.SkeletonData.FindAnimation(animName)
                           ?? (sg.SkeletonData.Animations.Count > 0 ? sg.SkeletonData.Animations.Items[0] : null);
                if (anim != null) sg.AnimationState.SetAnimation(0, anim, true);
            }
        }

        private static Image CreateSliced(string name, Transform parent, Sprite sp, Vector2 pos, Vector2 size, Color col)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = pos; rt.sizeDelta = size;
            var im = go.AddComponent<Image>();
            im.sprite = sp; im.type = sp != null ? Image.Type.Sliced : Image.Type.Simple;
            im.color = col; im.raycastTarget = false;
            return im;
        }

        private static Image CreateImg(string name, Transform parent, Sprite sp, Vector2 pos, Vector2 size, Color col, bool aspect)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = pos; rt.sizeDelta = size;
            var im = go.AddComponent<Image>();
            im.sprite = sp; im.color = col; im.preserveAspect = aspect; im.raycastTarget = false;
            return im;
        }

        private static Text CreateTxt(string name, Transform parent, string text, Vector2 pos, Vector2 size, int fs, Color col, TextAnchor align, bool outline)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = pos; rt.sizeDelta = size;
            var t = go.AddComponent<Text>();
            t.text = text;
            t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            t.fontSize = fs; t.fontStyle = FontStyle.Bold;
            t.alignment = align; t.color = col; t.raycastTarget = false;
            if (outline)
            {
                var o = go.AddComponent<Outline>();
                o.effectColor = Color.black; o.effectDistance = new Vector2(1.4f, -1.4f);
            }
            return t;
        }

        private static Button CreateBtn(string name, Transform parent, Sprite sp, string label, Vector2 pos, Vector2 size, int fs, Color col, bool outline)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = pos; rt.sizeDelta = size;
            var im = go.AddComponent<Image>();
            im.sprite = sp; im.type = (sp != null && sp.border != Vector4.zero) ? Image.Type.Sliced : Image.Type.Simple;
            im.preserveAspect = (sp != null && sp.border == Vector4.zero);
            var btn = go.AddComponent<Button>();
            btn.targetGraphic = im;
            if (!string.IsNullOrEmpty(label))
                CreateTxt("Lbl", go.transform, label, Vector2.zero, size - new Vector2(8f, 4f), fs, col, TextAnchor.MiddleCenter, outline);
            return btn;
        }
    }
}
