using BoomBa.Core;
using BoomBa.Data;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.UI
{
    public class UpgradePanelController : MonoBehaviour
    {
        public enum UpgradeTarget { Hero = 0, Bomb = 1, Pet = 2, Gadget = 3 }

        public bool IsForgeEffectPlaying { get; private set; }

        public bool TryBeginForgeEffect()
        {
            if (IsForgeEffectPlaying) return false;
            IsForgeEffectPlaying = true;
            return true;
        }

        public void StopForgeEffect()
        {
            IsForgeEffectPlaying = false;
        }

        private void OnDisable()
        {
            ClearSelectedMaterials();
            StopForgeEffect();
        }

        [Header("Legacy / Shared Buttons")]
        public Button selectHeroTab;
        public Button selectBombTab;
        public Button selectPetTab;
        public Button upgradeButton;
        public Button closeButton;

        [Header("Info Texts")]
        public Text titleText;
        public Text statsCompareText;
        public Text costText;
        public Text feedbackText;

        [Header("UI_03 Exact PopupUpgradeBoom Layout")]
        public bool useExactYamlLayout;
        public Text topEnergyText;
        public Text topGoldText;
        public Text topGemText;
        public Button tabUpgradeBombBtn;
        public Button tabUpgradeGadgetBtn;
        public Sprite tabOnSprite;
        public Sprite tabOffSprite;
        public Image leftForgeBg;
        public Sprite forgeBombPanelSprite;
        public Sprite forgeGadgetPanelSprite;
        public SkeletonGraphic forgeBombSpine;
        public Image forgeGadgetIcon;
        public Text[] materialQtyTexts;
        public Button luckyCharmButton;
        public Text luckyCharmLabel;
        public Text currLvlValueText;
        public Text percentValueText;
        public Text goldCostValueText;
        public RectTransform rightListContent;
        public RectTransform rightMaterialContent;
        public Sprite itemSlotBgSprite;
        public Sprite levelBadgeSprite;
        public Sprite[] rankBorderSprites;
        public Sprite[] gadgetIconSprites;
        public Sprite[] materialIconSprites;

        [Header("VFX & SFX")]
        public SkeletonDataAsset levelUpVfx;
        public SkeletonDataAsset bombUpgradeVfx;
        public AudioClip levelUpClip;

        private LobbySceneController _lobby;
        private UpgradeTarget _target = UpgradeTarget.Bomb;
        private int _selectedGadgetId = 1;
        private bool _useLuckyCharm;

        public void Initialize(LobbySceneController lobby)
        {
            _lobby = lobby;
            if (closeButton != null) closeButton.onClick.AddListener(() => { _lobby?.PlayClick(); _lobby?.CloseAllSubPanels(); });
            if (upgradeButton != null) upgradeButton.onClick.AddListener(() => OnUpgradeClicked());

            if (useExactYamlLayout)
            {
                if (tabUpgradeBombBtn != null) tabUpgradeBombBtn.onClick.AddListener(() => SwitchTarget(UpgradeTarget.Bomb));
                if (tabUpgradeGadgetBtn != null) tabUpgradeGadgetBtn.onClick.AddListener(() => SwitchTarget(UpgradeTarget.Gadget));
                if (luckyCharmButton != null) luckyCharmButton.onClick.AddListener(() =>
                {
                    _lobby?.PlayClick();
                    if (!_useLuckyCharm && GetLuckyCharmQty() <= 0)
                    {
                        if (feedbackText != null) { feedbackText.color = new Color(1f, 0.4f, 0.4f, 1f); feedbackText.text = "Hết Bùa may mắn trong túi!"; }
                        return;
                    }
                    _useLuckyCharm = !_useLuckyCharm;
                    RefreshView();
                });
                return;
            }

            if (selectHeroTab != null) selectHeroTab.onClick.AddListener(() => SwitchTarget(UpgradeTarget.Hero));
            if (selectBombTab != null) selectBombTab.onClick.AddListener(() => SwitchTarget(UpgradeTarget.Bomb));
            if (selectPetTab != null) selectPetTab.onClick.AddListener(() => SwitchTarget(UpgradeTarget.Pet));
        }

        public void SwitchTarget(UpgradeTarget target)
        {
            _lobby?.PlayClick();
            _target = target;
            if (feedbackText != null) feedbackText.text = "";
            RefreshView();
        }

        public void RefreshView()
        {
            if (useExactYamlLayout)
            {
                if (_lobby != null)
                {
                    if (_lobby.heroPreviewSpine != null) _lobby.heroPreviewSpine.gameObject.SetActive(false);
                    if (_lobby.petPreviewSpine != null) _lobby.petPreviewSpine.gameObject.SetActive(false);
                    if (_lobby.bombPreviewSpine != null) _lobby.bombPreviewSpine.gameObject.SetActive(false);
                    if (_lobby.previewPedestalGo != null) _lobby.previewPedestalGo.SetActive(false);
                }
                RefreshExactForgeView();
                return;
            }
            RefreshLegacyView();
        }

        public static int CalculateForgeSuccessRate(int materialPoints, int requirePoint, bool useLuckyCharm)
        {
            int basePct = requirePoint > 0 ? Mathf.RoundToInt((float)materialPoints / requirePoint * 100f) : 100;
            return Mathf.Clamp(basePct + (useLuckyCharm ? 30 : 0), 0, 100);
        }

        private static void MigrateLuckyCharmInventory()
        {
            const string legacyKey = "BoomBa_LuckyCharmQty";
            const string sharedKey = "BoomBa_ConsumeQty_5";
            if (!PlayerPrefs.HasKey(sharedKey) && PlayerPrefs.HasKey(legacyKey))
            {
                int legacyQty = Mathf.Max(0, PlayerPrefs.GetInt(legacyKey, 0));
                if (legacyQty > 0) UfoManager.AddItem(5, legacyQty);
            }
            if (PlayerPrefs.HasKey(legacyKey))
            {
                PlayerPrefs.DeleteKey(legacyKey);
                PlayerPrefs.Save();
            }
        }

        public static int GetLuckyCharmQty()
        {
            MigrateLuckyCharmInventory();
            return UfoManager.GetItemQty(5);
        }

        public static void SetLuckyCharmQty(int qty)
        {
            MigrateLuckyCharmInventory();
            UfoManager.SetConsumeItemQty(5, Mathf.Max(0, qty));
        }

        private void RefreshExactForgeView()
        {
            int charms = GetLuckyCharmQty();
            if (charms <= 0) _useLuckyCharm = false;

            if (topEnergyText != null) topEnergyText.text = $"{PlayerEconomy.Stamina}/{PlayerEconomy.MaxStamina}";
            if (topGoldText != null) topGoldText.text = PlayerEconomy.Gold.ToString("N0");
            if (topGemText != null) topGemText.text = PlayerEconomy.Gem.ToString("N0");

            bool isGadget = (_target == UpgradeTarget.Gadget);
            if (tabUpgradeBombBtn != null) tabUpgradeBombBtn.GetComponent<Image>().sprite = !isGadget ? tabOnSprite : tabOffSprite;
            if (tabUpgradeGadgetBtn != null) tabUpgradeGadgetBtn.GetComponent<Image>().sprite = isGadget ? tabOnSprite : tabOffSprite;
            if (leftForgeBg != null) leftForgeBg.sprite = isGadget ? forgeGadgetPanelSprite : forgeBombPanelSprite;

            int curLv;
            int cost;
            int chance = CalculateForgeSuccessRate(85, 100, _useLuckyCharm);

            if (!isGadget)
            {
                int bId = GameSessionConfig.SelectedBombId;
                curLv = PlayerEconomy.GetBombLevel(bId);
                cost = PlayerEconomy.GetBombUpgradeCost(curLv + 1);
                if (forgeBombSpine != null)
                {
                    forgeBombSpine.gameObject.SetActive(true);
                    if (_lobby != null && _lobby.bombSkeletons != null && bId >= 1 && bId <= _lobby.bombSkeletons.Length)
                    {
                        var skel = _lobby.bombSkeletons[bId - 1];
                        if (skel != null && (forgeBombSpine.skeletonDataAsset != skel || forgeBombSpine.Skeleton == null))
                        {
                            forgeBombSpine.skeletonDataAsset = skel;
                            if (skel.atlasAssets != null && skel.atlasAssets.Length > 0 && skel.atlasAssets[0] != null &&
                                skel.atlasAssets[0].materials != null && skel.atlasAssets[0].materials.Length > 0)
                                forgeBombSpine.material = skel.atlasAssets[0].materials[0];
                            forgeBombSpine.startingAnimation = "Idle";
                            forgeBombSpine.startingLoop = true;
                            forgeBombSpine.Initialize(true);
                        }
                    }
                }
                if (forgeGadgetIcon != null) forgeGadgetIcon.gameObject.SetActive(false);
            }
            else
            {
                curLv = GadgetManager.GetGadgetLevel(_selectedGadgetId);
                cost = GadgetManager.GetUpgradeCost(_selectedGadgetId);
                if (forgeBombSpine != null) forgeBombSpine.gameObject.SetActive(false);
                if (forgeGadgetIcon != null)
                {
                    forgeGadgetIcon.gameObject.SetActive(true);
                    if (gadgetIconSprites != null && _selectedGadgetId - 1 >= 0 && _selectedGadgetId - 1 < gadgetIconSprites.Length)
                        forgeGadgetIcon.sprite = gadgetIconSprites[_selectedGadgetId - 1];
                    forgeGadgetIcon.preserveAspect = true;
                }
            }

            if (currLvlValueText != null) currLvlValueText.text = $"Lv.{curLv}";
            if (percentValueText != null) percentValueText.text = $"{chance}%";
            if (goldCostValueText != null)
            {
                goldCostValueText.text = cost.ToString("N0");
                goldCostValueText.color = PlayerEconomy.Gold >= cost ? Color.white : new Color(1f, 0.4f, 0.4f, 1f);
            }
            if (luckyCharmLabel != null)
                luckyCharmLabel.text = _useLuckyCharm ? $"Bùa (+30%) [{charms}]" : $"Bùa may mắn [{charms}]";
            if (materialQtyTexts != null)
            {
                for (int i = 0; i < materialQtyTexts.Length; i++)
                    if (materialQtyTexts[i] != null) materialQtyTexts[i].text = $"{curLv}/{curLv}";
            }

            PopulateRightItemGrid(isGadget);
            PopulateMaterialGrid();
        }

        private void PopulateRightItemGrid(bool isGadget)
        {
            if (rightListContent == null) return;
            for (int i = rightListContent.childCount - 1; i >= 0; i--)
                Destroy(rightListContent.GetChild(i).gameObject);

            if (!isGadget && _lobby != null && _lobby.bombIcons != null)
            {
                int count = Mathf.Min(_lobby.bombIcons.Length, 15);
                for (int i = 0; i < count; i++)
                {
                    int bId = i + 1;
                    var bDb = GameDatabaseLoader.GetBombById(bId);
                    bool sel = GameSessionConfig.SelectedBombId == bId;
                    int lv = PlayerEconomy.GetBombLevel(bId);
                    CreateForgeSlot(rightListContent, _lobby.bombIcons[i], bDb != null ? bDb.rank : 1, lv, sel, () =>
                    {
                        _lobby.PlayClick();
                        GameSessionConfig.SelectedBombId = bId;
                        _lobby.RefreshAll();
                        RefreshView();
                    });
                }
            }
            else if (isGadget)
            {
                var all = GadgetManager.GetAllGadgets();
                int count = Mathf.Min(all.Count, 15);
                for (int i = 0; i < count; i++)
                {
                    var g = all[i];
                    Sprite ico = (gadgetIconSprites != null && g.id - 1 >= 0 && g.id - 1 < gadgetIconSprites.Length) ? gadgetIconSprites[g.id - 1] : null;
                    bool sel = _selectedGadgetId == g.id;
                    int lv = GadgetManager.GetGadgetLevel(g.id);
                    CreateForgeSlot(rightListContent, ico, g.rank, lv, sel, () =>
                    {
                        _lobby?.PlayClick();
                        _selectedGadgetId = g.id;
                        RefreshView();
                    });
                }
            }
        }

        private readonly System.Collections.Generic.Dictionary<int, int> _selectedMaterials = new System.Collections.Generic.Dictionary<int, int>();

        private static int GetMaterialUnitPoints(int matId)
        {
            int rank = ((Mathf.Max(1, matId) - 1) % 5) + 1;
            return rank * 20;
        }

        public int GetSelectedMaterialTotalPoints()
        {
            int sum = 0;
            foreach (var kv in _selectedMaterials)
                if (kv.Value > 0) sum += kv.Value * GetMaterialUnitPoints(kv.Key);
            return sum;
        }

        public void ToggleSelectMaterial(int matId)
        {
            if (matId <= 0) return;
            int stock = PlayerPrefs.GetInt($"BoomBa_MatQty_{matId}", 0);
            _selectedMaterials.TryGetValue(matId, out int cur);
            if (cur < stock && cur < 5) _selectedMaterials[matId] = cur + 1;
            else _selectedMaterials.Remove(matId);
            RefreshView();
        }

        public void ClearSelectedMaterials()
        {
            _selectedMaterials.Clear();
        }

        private void PopulateMaterialGrid()
        {
            if (rightMaterialContent == null) return;
            for (int i = rightMaterialContent.childCount - 1; i >= 0; i--)
                Destroy(rightMaterialContent.GetChild(i).gameObject);

            for (int i = 0; i < 6; i++)
            {
                int matId = i + 1;
                int stock = PlayerPrefs.GetInt($"BoomBa_MatQty_{matId}", matId == 1 ? 9 : 0);
                _selectedMaterials.TryGetValue(matId, out int picked);
                int remaining = Mathf.Max(0, stock - picked);
                Sprite ico = (materialIconSprites != null && i < materialIconSprites.Length) ? materialIconSprites[i] : null;
                CreateForgeSlot(rightMaterialContent, ico, (i % 5) + 1, remaining, picked > 0, () =>
                {
                    _lobby?.PlayClick();
                    ToggleSelectMaterial(matId);
                });
            }
        }

        private void CreateForgeSlot(RectTransform parent, Sprite icon, int rank, int badgeNum, bool selected, System.Action onClick)
        {
            var go = new GameObject("ForgeSlot");
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.sprite = (rankBorderSprites != null && rankBorderSprites.Length > 0)
                ? rankBorderSprites[Mathf.Clamp(rank - 1, 0, rankBorderSprites.Length - 1)] : itemSlotBgSprite;
            img.color = selected ? new Color(1f, 0.92f, 0.45f, 1f) : Color.white;
            var btn = go.AddComponent<Button>(); btn.targetGraphic = img;
            if (onClick != null) btn.onClick.AddListener(() => onClick());

            var iGo = new GameObject("Ico"); iGo.transform.SetParent(go.transform, false);
            var iRt = iGo.AddComponent<RectTransform>(); iRt.sizeDelta = new Vector2(68f, 68f);
            var ii = iGo.AddComponent<Image>(); ii.sprite = icon; ii.preserveAspect = true; ii.raycastTarget = false;

            var bGo = new GameObject("Badge"); bGo.transform.SetParent(go.transform, false);
            var bRt = bGo.AddComponent<RectTransform>();
            bRt.anchorMin = bRt.anchorMax = new Vector2(1f, 0f);
            bRt.anchoredPosition = new Vector2(-10f, 10f); bRt.sizeDelta = new Vector2(34f, 34f);
            var bi = bGo.AddComponent<Image>(); bi.sprite = levelBadgeSprite; bi.preserveAspect = true; bi.raycastTarget = false;

            var tGo = new GameObject("Num"); tGo.transform.SetParent(bGo.transform, false);
            var tRt = tGo.AddComponent<RectTransform>(); tRt.sizeDelta = new Vector2(32f, 24f);
            var tt = tGo.AddComponent<Text>(); tt.text = badgeNum.ToString();
            tt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            tt.fontSize = 15; tt.fontStyle = FontStyle.Bold; tt.alignment = TextAnchor.MiddleCenter; tt.color = Color.white; tt.raycastTarget = false;
            tGo.AddComponent<Outline>().effectColor = Color.black;
        }

        private void RefreshLegacyView()
        {
            int curLv = 1, cost = 0;
            if (_target == UpgradeTarget.Bomb)
            {
                int id = GameSessionConfig.SelectedBombId;
                curLv = PlayerEconomy.GetBombLevel(id);
                cost = PlayerEconomy.GetBombUpgradeCost(curLv + 1);
            }
            if (costText != null) costText.text = $"Chi phí: {cost:N0} Gold";
        }

        public bool OnUpgradeClicked()
        {
            if (!TryBeginForgeEffect()) return false;
            try
            {
                bool paid = false;
                bool upgraded = false;
                int newLv = 1, cost = 0;

                if (_target == UpgradeTarget.Hero)
                {
                    paid = upgraded = PlayerEconomy.TryUpgradeHero(GameSessionConfig.SelectedHeroId, out newLv, out cost);
                }
                else if (_target == UpgradeTarget.Bomb)
                {
                    int bombId = GameSessionConfig.SelectedBombId;
                    int curLv = PlayerEconomy.GetBombLevel(bombId);
                    if (curLv >= PlayerEconomy.MaxBombLevel)
                    {
                        if (feedbackText != null) { feedbackText.color = Color.yellow; feedbackText.text = $"Bom đã đạt cấp tối đa (Lv.{PlayerEconomy.MaxBombLevel})!"; }
                        return false;
                    }
                    bool useCharm = _useLuckyCharm && GetLuckyCharmQty() > 0;
                    int matPoints = GetSelectedMaterialTotalPoints();
                    int reqPoints = Mathf.Max(20, 40 + curLv * 10);
                    int chance = matPoints > 0
                        ? CalculateForgeSuccessRate(matPoints, reqPoints, useCharm)
                        : CalculateForgeSuccessRate(0, reqPoints, useCharm);
                    paid = PlayerEconomy.TryUpgradeBombWithChance(bombId, chance, out upgraded, out newLv, out cost);
                    if (paid)
                    {
                        foreach (var kv in _selectedMaterials)
                        {
                            if (kv.Value <= 0) continue;
                            int stock = PlayerPrefs.GetInt($"BoomBa_MatQty_{kv.Key}", 0);
                            PlayerPrefs.SetInt($"BoomBa_MatQty_{kv.Key}", Mathf.Max(0, stock - kv.Value));
                        }
                        _selectedMaterials.Clear();
                        if (useCharm)
                        {
                            UfoManager.TryConsumeItem(5, 1);
                            if (GetLuckyCharmQty() <= 0) _useLuckyCharm = false;
                        }
                        PlayerPrefs.Save();
                    }
                }
                else if (_target == UpgradeTarget.Pet)
                {
                    paid = upgraded = PlayerEconomy.TryUpgradePet(GameSessionConfig.SelectedPetId, out newLv, out cost);
                }
                else if (_target == UpgradeTarget.Gadget)
                {
                    paid = upgraded = GadgetManager.TryUpgradeGadget(_selectedGadgetId, out newLv, out cost);
                }

                if (paid && upgraded)
                {
                    _lobby?.PlaySfxClip(levelUpClip);
                    if (feedbackText != null) { feedbackText.color = Color.green; feedbackText.text = $"Nâng cấp thành công lên Lv.{newLv}!"; }
                    _lobby?.RefreshAll();
                    RefreshView();
                    return true;
                }
                if (paid && !upgraded)
                {
                    if (feedbackText != null) { feedbackText.color = new Color(1f, 0.35f, 0.35f, 1f); feedbackText.text = $"Nâng cấp thất bại! (Đã dùng {cost:N0} Gold)"; }
                    _lobby?.RefreshAll();
                    RefreshView();
                    return false;
                }
                if (feedbackText != null) { feedbackText.color = new Color(1f, 0.4f, 0.4f, 1f); feedbackText.text = $"Không đủ Gold (cần {cost:N0})!"; }
                return false;
            }
            finally
            {
                StopForgeEffect();
            }
        }
    }
}
