using System;
using System.Collections.Generic;
using BoomBa.Core;
using BoomBa.Data;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.UI
{
    public class EquipPanelController : MonoBehaviour
    {
        public enum EquipTab { Hero = 0, Bomb = 1, Pet = 2, Skin = 3, Gadget = 4, Symbol = 5, Ufo = 6 }

        [Header("Legacy 3-Tab References (kept for backwards compatibility)")]
        public Button tabHeroButton;
        public Button tabBombButton;
        public Button tabPetButton;
        public Button prevPageButton;
        public Button nextPageButton;
        public Button closeButton;
        public Button[] itemButtons;
        public Image[] itemIcons;
        public Text[] itemLabels;
        public Text detailTitleText;
        public Text detailStatsText;
        public Text detailSkillText;

        [Header("UI_02 Exact 6-Tab (or 7-Tab) PopupEquip Layout")]
        public bool useSixTabExactLayout;
        public Button[] sixTabButtons;
        public Sprite tabOnSprite;
        public Sprite tabOffSprite;

        [Header("Left Preview & 3x10-Segment Stats")]
        public SkeletonGraphic leftHeroSpine;
        public SkeletonGraphic leftPetSpine;
        public SkeletonGraphic leftBombSpine;
        public SkeletonGraphic leftSymbolSpine;
        public FullEquipRosterCatalog fullRoster;
        public Image leftHeroPreviewImage;
        public Image leftPetPreviewImage;
        public Image leftBombPreviewImage;
        public Text leftSymbolText;
        public Text leftHpText;
        public Text leftAtkText;
        public Image[] lengthSegments;
        public Image[] speedSegments;
        public Image[] countSegments;

        [Header("Right Scroll Content & Gadget Hexagon")]
        public GameObject scrollViewportRoot;
        public RectTransform scrollContentRoot;
        public ScrollRect scrollRect;
        public GameObject gadgetHexRoot;
        public Button[] gadgetHexButtons;
        public Image[] gadgetHexIcons;
        public Text[] gadgetHexLabels;
        public GameObject[] gadgetHexLevelBadges;
        public Text[] gadgetHexLevelTexts;
        public Text gadgetHexStatusText;

        [Header("Card Art Assets (UI_Original — UI_02 + UI_09)")]
        public Sprite cardCreamSprite;
        public Sprite cardNeonSprite;
        public Sprite labelBannerSprite;
        public Sprite levelStarBadgeSprite;
        public Sprite hpIconSprite;
        public Sprite atkIconSprite;
        public Sprite infoIconSprite;
        public Sprite lockIconSprite;
        public Sprite gadgetLockSprite;
        public Sprite gadgetAddSprite;
        public Sprite[] gadgetIconSprites;
        public Sprite[] rankBorderSprites;
        public SkeletonDataAsset[] hero1SkinSkeletons;

        [Header("UI_09 Exact YAML Card Sprites (Owned vs Unowned)")]
        public Sprite bgrContent6Sprite;
        public Sprite bgrContent6HideSprite;
        public Sprite bgrRound4Sprite;
        public Sprite bgrRound6Sprite;
        public Sprite roundedSprite;
        public Sprite roundedHideSprite;
        public Sprite bgrLabelSprite;
        public Sprite labelHideSprite;
        public Sprite bgrItemLabelHideSprite;
        public Sprite labelSymbolSprite;
        public Sprite hpIconHideSprite;
        public Sprite atkIconHideSprite;
        public Sprite starIconSprite;
        public Sprite gemIconSprite;
        public Sprite bgrLvl2Sprite;
        public Sprite shapeLineSprite;
        public Sprite ellipseSprite;
        public Sprite progressBarBgSprite;
        public Sprite progressBarFillSprite;
        public Sprite focusItem0Sprite;
        public Sprite focusItem2Sprite;
        public Sprite maskRoundSprite;
        public Sprite btnJoinSprite;
        public Sprite btnUpgradeSprite;
        public Sprite iconInfoHideSprite;
        public Sprite infoSymbolSprite;
        public Sprite[] rankPetSprites;       // rank_pet_1..5
        public Sprite btnCbOnSprite;          // btn_cb1
        public Sprite btnCbOffSprite;         // btn_cb
        public Sprite btnDbOnSprite;          // bnt_db1
        public Sprite btnDbOffSprite;         // bnt_db
        public Sprite[] symbolBannerSprites;  // ico_danh_hieu_1..18 (indexed by id-1)
        public Sprite[] petSkillSprites;      // skill_pet{id}_{1..3}

        // Hooks for UI_10 / UI_11 sub-popups
        public Action<string, string, Sprite> OnSkillInfoRequested;
        public Action<int> OnPetStarUpgradeRequested;
        public Action<int> OnAvatarUpgradeRequested;
        public Action<int> OnGadgetSlotRequested;
        public Action<RectTransform> OnCustomUfoTabRender;

        private static readonly Color ColBlue = new Color(0f, 0.66f, 1f, 1f);
        private static readonly Color ColGold = new Color(1f, 0.72f, 0f, 1f);
        private static readonly Color ColOff = new Color(0.067f, 0.094f, 0.125f, 1f);
        private static readonly Color ColDarkBrown = new Color(0.28f, 0.14f, 0.04f, 1f);
        private static readonly Color ColHeroName = new Color(0.278f, 0.235f, 0.235f, 1f);   // #473C3C
        private static readonly Color ColSkillName = new Color(0.345f, 0.298f, 0.298f, 1f);  // #584C4C
        private static readonly Color ColLockRed = new Color(0.655f, 0.145f, 0.145f, 1f);    // #A72525

        private LobbySceneController _lobby;
        private EquipTab _activeTab = EquipTab.Hero;
        private int _pageIndex;
        private int _previewPetSpineOverride;
        private int _previewBombSpineOverride;
        private int _previewSkinIdOverride;
        private readonly Dictionary<int, bool> _petSpecialMode = new Dictionary<int, bool>();
        private readonly Dictionary<string, Sprite> _petSkillLookup = new Dictionary<string, Sprite>(StringComparer.OrdinalIgnoreCase);

        public LobbySceneController Lobby => _lobby;
        public EquipTab ActiveTab => _activeTab;

        public void Initialize(LobbySceneController lobby)
        {
            _lobby = lobby;
            BuildPetSkillLookup();

            if (closeButton != null)
                closeButton.onClick.AddListener(() => { _lobby?.PlayClick(); _lobby?.CloseAllSubPanels(); });

            if (useSixTabExactLayout && sixTabButtons != null && sixTabButtons.Length >= 6)
            {
                for (int i = 0; i < sixTabButtons.Length; i++)
                {
                    int tabIdx = i;
                    if (sixTabButtons[tabIdx] != null)
                        sixTabButtons[tabIdx].onClick.AddListener(() => SwitchTab((EquipTab)tabIdx));
                }
                if (gadgetHexButtons != null)
                {
                    for (int i = 0; i < gadgetHexButtons.Length; i++)
                    {
                        int slotIdx = i;
                        if (gadgetHexButtons[slotIdx] != null)
                            gadgetHexButtons[slotIdx].onClick.AddListener(() => OnGadgetHexClicked(slotIdx));
                    }
                }
                return;
            }

            if (tabHeroButton != null) tabHeroButton.onClick.AddListener(() => SwitchTab(EquipTab.Hero));
            if (tabBombButton != null) tabBombButton.onClick.AddListener(() => SwitchTab(EquipTab.Bomb));
            if (tabPetButton != null) tabPetButton.onClick.AddListener(() => SwitchTab(EquipTab.Pet));
            if (prevPageButton != null) prevPageButton.onClick.AddListener(() => ChangePage(-1));
            if (nextPageButton != null) nextPageButton.onClick.AddListener(() => ChangePage(1));
            if (itemButtons != null)
            {
                for (int i = 0; i < itemButtons.Length; i++)
                {
                    int idx = i;
                    if (itemButtons[idx] != null)
                        itemButtons[idx].onClick.AddListener(() => OnItemClicked(idx));
                }
            }
        }

        private void BuildPetSkillLookup()
        {
            _petSkillLookup.Clear();
            if (petSkillSprites == null) return;
            for (int i = 0; i < petSkillSprites.Length; i++)
            {
                if (petSkillSprites[i] != null)
                    _petSkillLookup[petSkillSprites[i].name] = petSkillSprites[i];
            }
        }

        public void SetPetCardSpecialMode(int petId, bool special)
        {
            _petSpecialMode[petId] = special;
            if (_activeTab == EquipTab.Pet) RefreshView();
        }

        public void PreviewEvolvedPet(int evolvedPetId)
        {
            _previewPetSpineOverride = evolvedPetId;
            RefreshLeftPreviewStats();
        }

        public void SwitchTab(EquipTab tab)
        {
            _lobby?.PlayClick();
            _activeTab = tab;
            _pageIndex = 0;
            RefreshView();
        }

        public void ChangePage(int delta)
        {
            _lobby?.PlayClick();
            int total = GetCurrentTabCount();
            int maxPage = Mathf.Max(0, (total - 1) / 8);
            _pageIndex = Mathf.Clamp(_pageIndex + delta, 0, maxPage);
            RefreshView();
        }

        private int GetCurrentTabCount()
        {
            if (_lobby == null) return 0;
            if (_activeTab == EquipTab.Hero) return _lobby.heroCatalog != null ? _lobby.heroCatalog.Length : 0;
            if (_activeTab == EquipTab.Bomb) return _lobby.bombIcons != null ? _lobby.bombIcons.Length : 0;
            return _lobby.petCatalog != null ? _lobby.petCatalog.Length : 0;
        }

        public void RefreshView()
        {
            if (_lobby == null) return;
            if (_petSkillLookup.Count == 0 && petSkillSprites != null && petSkillSprites.Length > 0)
                BuildPetSkillLookup();

            if (useSixTabExactLayout)
            {
                RefreshSixTabView();
                return;
            }
            RefreshLegacyView();
        }

        private void RefreshSixTabView()
        {
            if (_lobby.heroPreviewSpine != null) _lobby.heroPreviewSpine.gameObject.SetActive(false);
            if (_lobby.petPreviewSpine != null) _lobby.petPreviewSpine.gameObject.SetActive(false);
            if (_lobby.bombPreviewSpine != null) _lobby.bombPreviewSpine.gameObject.SetActive(false);
            if (_lobby.previewPedestalGo != null) _lobby.previewPedestalGo.SetActive(false);

            if (sixTabButtons != null)
            {
                for (int i = 0; i < sixTabButtons.Length; i++)
                {
                    if (sixTabButtons[i] == null) continue;
                    bool on = ((int)_activeTab == i);
                    var im = sixTabButtons[i].GetComponent<Image>();
                    if (im != null)
                    {
                        im.sprite = on ? tabOnSprite : tabOffSprite;
                        im.color = on ? new Color(1f, 0.78f, 0.08f, 1f) : new Color(0.86f, 0.76f, 0.64f, 1f);
                    }
                    var t = sixTabButtons[i].GetComponentInChildren<Text>(true);
                    if (t != null) t.color = on ? new Color(0.28f, 0.14f, 0.04f, 1f) : new Color(1f, 0.95f, 0.85f, 0.92f);
                }
            }

            RefreshLeftPreviewStats();

            bool isGadget = (_activeTab == EquipTab.Gadget);
            if (scrollViewportRoot != null) scrollViewportRoot.SetActive(!isGadget);
            if (gadgetHexRoot != null) gadgetHexRoot.SetActive(isGadget);

            if (isGadget)
            {
                RefreshGadgetHexTab();
            }
            else if (scrollContentRoot != null)
            {
                bool tabChanged = (_activeTab != _lastScrollTab);
                float savedScroll = (scrollRect != null) ? scrollRect.verticalNormalizedPosition : 1f;
                _lastScrollTab = _activeTab;

                for (int i = scrollContentRoot.childCount - 1; i >= 0; i--)
                    Destroy(scrollContentRoot.GetChild(i).gameObject);

                switch (_activeTab)
                {
                    case EquipTab.Hero: BuildHeroCards(); break;
                    case EquipTab.Bomb: BuildBombCards(); break;
                    case EquipTab.Pet: BuildPetCards(); break;
                    case EquipTab.Skin: BuildSkinCards(); break;
                    case EquipTab.Symbol: BuildSymbolCards(); break;
                    case EquipTab.Ufo: OnCustomUfoTabRender?.Invoke(scrollContentRoot); break;
                }
                if (scrollRect != null)
                {
                    Canvas.ForceUpdateCanvases();
                    scrollRect.verticalNormalizedPosition = tabChanged ? 1f : Mathf.Clamp01(savedScroll);
                }
            }
        }

        private EquipTab _lastScrollTab = (EquipTab)(-1);
        private bool _leftPreviewDefaultsCaptured;
        private Vector2 _leftPetDefaultPos;
        private Vector3 _leftPetDefaultScale = Vector3.one;
        private Vector2 _leftHeroDefaultPos;
        private Vector3 _leftHeroDefaultScale = Vector3.one;

        private void RefreshLeftPreviewStats()
        {
            int heroId = GameSessionConfig.SelectedHeroId;
            int bombId = GameSessionConfig.SelectedBombId;
            int petId = GameSessionConfig.SelectedPetId;
            var heroDb = GameDatabaseLoader.GetHeroById(heroId);
            var bombDb = GameDatabaseLoader.GetBombById(bombId);
            var petDb = HeroDatabaseLoader.GetPetById(petId);

            int heroLv = PlayerEconomy.GetHeroLevel(heroId);
            int bombLv = PlayerEconomy.GetBombLevel(bombId);
            int petLv = PlayerEconomy.GetPetLevel(petId);

            float petStarMult = 1f + (GetPetStar(petId) - 1) * 0.15f;
            int totalHp = (heroDb != null ? heroDb.GetTotalHp(heroLv) : 100)
                + (petDb != null ? Mathf.RoundToInt((petDb.hp + (petLv - 1) * petDb.sHp) * petStarMult) : 0)
                + GadgetManager.GetTotalBonusHp()
                + CosmeticBonusManager.GetTotalCosmeticHp()
                + UfoManager.GetTotalBonusHp();
            int totalAtk = (heroDb != null ? heroDb.GetTotalAtk(heroLv) : 100)
                + (bombDb != null ? bombDb.GetTotalAtk(bombLv) : 0)
                + (petDb != null ? Mathf.RoundToInt((petDb.atk + (petLv - 1) * petDb.sAtk) * petStarMult) : 0)
                + GadgetManager.GetTotalBonusAtk()
                + CosmeticBonusManager.GetTotalCosmeticAtk()
                + UfoManager.GetTotalBonusAtk();

            if (leftHpText != null) leftHpText.text = totalHp.ToString();
            if (leftAtkText != null) leftAtkText.text = totalAtk.ToString();

            int targetPetId = _previewPetSpineOverride > 0
                ? _previewPetSpineOverride
                : BoomBa.Player.PetFollower.ResolveActivePetVisualId(petId, petLv);
            bool heroRiding = BoomBa.Player.PetFollower.IsBikeVisualId(targetPetId);

            if (leftHeroSpine != null && _lobby.heroCatalog != null && heroId >= 1 && heroId <= _lobby.heroCatalog.Length && _lobby.heroCatalog[heroId - 1] != null)
            {
                SkeletonDataAsset hSkel = _lobby.heroCatalog[heroId - 1].skeletonDataAsset;
                var activeSkin = CosmeticBonusManager.GetActiveSkin();
                int targetSkinId = _previewSkinIdOverride > 0
                    ? _previewSkinIdOverride
                    : (activeSkin != null && activeSkin.characterId == heroId ? activeSkin.id : 0);
                if (targetSkinId > 0 && fullRoster != null)
                {
                    var skinSkel = fullRoster.GetHeroSkeleton(targetSkinId);
                    if (skinSkel != null) hSkel = skinSkel;
                }
                else if (heroId == 1 && hero1SkinSkeletons != null && activeSkin != null && activeSkin.characterId == heroId)
                {
                    var skins = CosmeticBonusManager.GetAllSkins();
                    int selSkin = activeSkin.id;
                    for (int i = 0; i < Mathf.Min(4, skins.Count); i++)
                        if (skins[i].id == selSkin && i < hero1SkinSkeletons.Length && hero1SkinSkeletons[i] != null)
                            hSkel = hero1SkinSkeletons[i];
                }
                if (heroRiding) ApplySpineGraphic(leftHeroSpine, hSkel, "Idle_Down_Pet", "Idle_Down");
                else ApplySpineGraphic(leftHeroSpine, hSkel, "Idle_Down");
            }
            if (leftPetSpine != null)
            {
                SkeletonDataAsset pSkel = fullRoster != null ? fullRoster.GetPetSkeleton(targetPetId) : null;
                if (pSkel == null && _lobby.petCatalog != null && petId >= 1 && petId <= _lobby.petCatalog.Length && _lobby.petCatalog[petId - 1] != null)
                    pSkel = _lobby.petCatalog[petId - 1].skeletonDataAsset;
                // Evolved/mount pets (100, 300, 400, 600, 1100) MUST prefer Idle_Down_Pet so they are never invisible!
                ApplySpineGraphic(leftPetSpine, pSkel, "Idle_Down_Pet", "Idle_Down", "Idle");

                // Align mount pet directly under hero so hero sits ON TOP of the mount (zero floating gap)
                var petRt = leftPetSpine.GetComponent<RectTransform>();
                var heroRt = leftHeroSpine != null ? leftHeroSpine.GetComponent<RectTransform>() : null;
                if (petRt != null && heroRt != null)
                {
                    if (!_leftPreviewDefaultsCaptured)
                    {
                        _leftPetDefaultPos = petRt.anchoredPosition;
                        _leftPetDefaultScale = petRt.localScale;
                        _leftHeroDefaultPos = heroRt.anchoredPosition;
                        _leftHeroDefaultScale = heroRt.localScale;
                        _leftPreviewDefaultsCaptured = true;
                    }

                    if (heroRiding)
                    {
                        petRt.anchoredPosition = _leftHeroDefaultPos;
                        petRt.localScale = _leftHeroDefaultScale;
                        if (leftPetSpine.transform.parent == leftHeroSpine.transform.parent &&
                            leftPetSpine.transform.GetSiblingIndex() > leftHeroSpine.transform.GetSiblingIndex())
                        {
                            leftPetSpine.transform.SetSiblingIndex(leftHeroSpine.transform.GetSiblingIndex());
                        }
                    }
                    else
                    {
                        petRt.anchoredPosition = _leftPetDefaultPos;
                        petRt.localScale = _leftPetDefaultScale;
                    }
                }
            }
            if (leftBombSpine != null)
            {
                int targetBombId = _previewBombSpineOverride > 0 ? _previewBombSpineOverride : bombId;
                SkeletonDataAsset bSkel = fullRoster != null ? fullRoster.GetBombSkeleton(targetBombId) : null;
                if (bSkel == null && _lobby.bombSkeletons != null && bombId >= 1 && bombId <= _lobby.bombSkeletons.Length)
                    bSkel = _lobby.bombSkeletons[bombId - 1];
                ApplySpineGraphic(leftBombSpine, bSkel, "Idle", "Idle_shop");
            }
            int activeSymId = CosmeticBonusManager.SelectedSymbolId > 0 ? CosmeticBonusManager.SelectedSymbolId : 1;
            SkeletonDataAsset symSkel = fullRoster != null ? fullRoster.GetSymbolSkeleton(activeSymId) : null;
            if (leftSymbolSpine != null && symSkel != null)
            {
                leftSymbolSpine.gameObject.SetActive(true);
                ApplySpineGraphic(leftSymbolSpine, symSkel, "animation", "Idle");
                if (leftSymbolText != null) leftSymbolText.gameObject.SetActive(false);
            }
            else
            {
                if (leftSymbolSpine != null) leftSymbolSpine.gameObject.SetActive(false);
                if (leftSymbolText != null)
                {
                    leftSymbolText.gameObject.SetActive(true);
                    string sym = CosmeticBonusManager.ActiveSymbolName;
                    leftSymbolText.text = string.IsNullOrEmpty(sym) ? "BOMBER" : sym.ToUpperInvariant();
                }
            }

            int lenMin = heroDb != null ? heroDb.length_min : 2;
            int lenMax = heroDb != null ? heroDb.length_max : 7;
            int spdMin = heroDb != null ? heroDb.speed_min : 3;
            int spdMax = heroDb != null ? heroDb.speed_max : 7;
            int bomMin = heroDb != null ? heroDb.boom_min : 2;
            int bomMax = heroDb != null ? heroDb.boom_max : 7;

            PaintSegments(lengthSegments, lenMin, lenMax);
            PaintSegments(speedSegments, spdMin, spdMax);
            PaintSegments(countSegments, bomMin, bomMax);
        }

        private static void ApplySpineGraphic(SkeletonGraphic sg, SkeletonDataAsset data, params string[] preferredAnims)
        {
            if (sg == null || data == null) return;
            if (sg.skeletonDataAsset != data || sg.Skeleton == null)
            {
                sg.skeletonDataAsset = data;
                if (data.atlasAssets != null && data.atlasAssets.Length > 0 && data.atlasAssets[0] != null &&
                    data.atlasAssets[0].materials != null && data.atlasAssets[0].materials.Length > 0)
                {
                    sg.material = data.atlasAssets[0].materials[0];
                }
                sg.startingLoop = true;
                sg.Initialize(true);
            }
            if (sg.AnimationState != null && sg.SkeletonData != null)
            {
                Spine.Animation anim = null;
                if (preferredAnims != null)
                {
                    foreach (var name in preferredAnims)
                    {
                        if (string.IsNullOrEmpty(name)) continue;
                        anim = sg.SkeletonData.FindAnimation(name);
                        if (anim != null) break;
                    }
                }
                if (anim == null && sg.SkeletonData.Animations.Count > 0)
                    anim = sg.SkeletonData.Animations.Items[0];
                if (anim != null) sg.AnimationState.SetAnimation(0, anim, true);
            }
        }

        private static void PaintSegments(Image[] segs, int minVal, int maxVal)
        {
            if (segs == null) return;
            for (int i = 0; i < segs.Length; i++)
            {
                if (segs[i] == null) continue;
                if (i < minVal) segs[i].color = ColBlue;
                else if (i < maxVal) segs[i].color = ColGold;
                else segs[i].color = ColOff;
            }
        }

        // ==================== OWNERSHIP & PROGRESSION HELPERS ====================
        public static bool UnlockAllForTesting = true;
        public static bool IsHeroOwned(int heroId) => UnlockAllForTesting || PlayerPrefs.GetInt($"BoomBa_HeroOwned_{heroId}", heroId <= 4 ? 1 : 0) == 1;
        public static void SetHeroOwned(int heroId, bool owned) { PlayerPrefs.SetInt($"BoomBa_HeroOwned_{heroId}", owned ? 1 : 0); PlayerPrefs.Save(); }

        public static bool IsPetOwned(int petId) => UnlockAllForTesting || PlayerPrefs.GetInt($"BoomBa_PetOwned_{petId}", petId <= 6 ? 1 : 0) == 1;
        public static void SetPetOwned(int petId, bool owned) { PlayerPrefs.SetInt($"BoomBa_PetOwned_{petId}", owned ? 1 : 0); PlayerPrefs.Save(); }
        public static int GetPetStar(int petId) => Mathf.Max(1, PlayerPrefs.GetInt($"BoomBa_PetStar_{petId}", 1));
        public static void SetPetStar(int petId, int star) { PlayerPrefs.SetInt($"BoomBa_PetStar_{petId}", Mathf.Clamp(star, 1, 5)); PlayerPrefs.Save(); }
        public static int GetPetFragments(int petId) => PlayerPrefs.GetInt($"BoomBa_PetFrag_{petId}", IsPetOwned(petId) ? 35 : 20);
        public static void SetPetFragments(int petId, int frag) { PlayerPrefs.SetInt($"BoomBa_PetFrag_{petId}", Mathf.Max(0, frag)); PlayerPrefs.Save(); }

        public static bool IsSkinOwned(int skinId) => UnlockAllForTesting || PlayerPrefs.GetInt($"BoomBa_SkinOwned_{skinId}", skinId <= 2 ? 1 : 0) == 1;
        public static void SetSkinOwned(int skinId, bool owned) { PlayerPrefs.SetInt($"BoomBa_SkinOwned_{skinId}", owned ? 1 : 0); PlayerPrefs.Save(); }
        public static int GetSkinLevel(int skinId) => Mathf.Max(1, PlayerPrefs.GetInt($"BoomBa_SkinLv_{skinId}", 1));
        public static void SetSkinLevel(int skinId, int lv) { PlayerPrefs.SetInt($"BoomBa_SkinLv_{skinId}", Mathf.Max(1, lv)); PlayerPrefs.Save(); }

        public static bool IsSymbolOwned(int symId) => UnlockAllForTesting || PlayerPrefs.GetInt($"BoomBa_SymbolOwned_{symId}", symId <= 6 ? 1 : 0) == 1;
        public static void SetSymbolOwned(int symId, bool owned) { PlayerPrefs.SetInt($"BoomBa_SymbolOwned_{symId}", owned ? 1 : 0); PlayerPrefs.Save(); }

        // ==================== TAB 1: ItemHero (YAML 340x250 → 326x240 2-col) ====================
        private void BuildHeroCards()
        {
            if (_lobby.heroCatalog == null) return;
            int count = Mathf.Min(_lobby.heroCatalog.Length, 7);
            var ownedList = new List<CharacterData>();
            var unownedList = new List<CharacterData>();
            for (int i = 0; i < count; i++)
            {
                var h = _lobby.heroCatalog[i];
                if (h == null) continue;
                if (IsHeroOwned(h.heroId)) ownedList.Add(h);
                else unownedList.Add(h);
            }

            float cardW = 326f, cardH = 240f, gapX = 10f, gapY = 10f;
            float cursorY = -10f;

            cursorY = RenderHeroGroup(ownedList, true, cursorY, cardW, cardH, gapX, gapY);
            if (unownedList.Count > 0)
            {
                cursorY = CreateEquipBarrier("Chưa sở hữu", cursorY);
                cursorY = RenderHeroGroup(unownedList, false, cursorY, cardW, cardH, gapX, gapY);
            }
            scrollContentRoot.sizeDelta = new Vector2(666f, Mathf.Abs(cursorY) + 16f);
        }

        private float RenderHeroGroup(List<CharacterData> list, bool owned, float startY, float cardW, float cardH, float gapX, float gapY)
        {
            for (int i = 0; i < list.Count; i++)
            {
                var h = list[i];
                int col = i % 2, row = i / 2;
                float x = -168f + col * (cardW + gapX);
                float y = startY - cardH * 0.5f - row * (cardH + gapY);

                bool selected = owned && (GameSessionConfig.SelectedHeroId == h.heroId);
                var hDb = GameDatabaseLoader.GetHeroById(h.heroId);
                int lv = PlayerEconomy.GetHeroLevel(h.heroId);
                int hp = hDb != null ? hDb.GetTotalHp(lv) : h.baseHp;
                int atk = hDb != null ? hDb.GetTotalAtk(lv) : h.baseAtk;
                int expMax = PlayerEconomy.ExpHeroUpLevel(lv);
                int expCur = Mathf.Clamp(PlayerPrefs.GetInt($"BoomBa_HeroExp_{h.heroId}", 0), 0, expMax);

                Sprite outerSp = owned ? (bgrContent6Sprite ?? cardCreamSprite) : (bgrContent6HideSprite ?? cardCreamSprite);
                Sprite innerSp = owned ? (bgrRound4Sprite ?? cardCreamSprite) : (bgrRound6Sprite ?? cardCreamSprite);
                Sprite portBgSp = owned ? roundedSprite : roundedHideSprite;
                Sprite barSp = owned ? (bgrLabelSprite ?? labelBannerSprite) : (labelHideSprite ?? labelBannerSprite);
                Sprite hpSp = owned ? hpIconSprite : (hpIconHideSprite ?? hpIconSprite);
                Sprite atkSp = owned ? atkIconSprite : (atkIconHideSprite ?? atkIconSprite);
                Sprite infoSp = owned ? infoIconSprite : (iconInfoHideSprite ?? infoIconSprite);

                var card = CreateCardRoot($"ItemHero_{h.heroId}", new Vector2(x, y), new Vector2(cardW, cardH), outerSp, Color.white);
                var inner = CreateSlicedImg("Inner", card.transform, innerSp, Vector2.zero, new Vector2(cardW - 10f, cardH - 10f), Color.white);
                inner.raycastTarget = false;

                int capturedId = h.heroId;
                if (owned)
                {
                    card.GetComponent<Button>().onClick.AddListener(() =>
                    {
                        _lobby.PlayClick();
                        _previewSkinIdOverride = 0;
                        GameSessionConfig.SelectedHeroId = capturedId;
                        _lobby.RefreshAll();
                        RefreshView();
                    });
                }

                // Portrait box without dashed rectangle border
                var portBox = CreateSlicedImg("PortraitBg", card.transform, null, new Vector2(-95f, 16f), new Vector2(106f, 152f), Color.clear);
                CreateImg("IconHero", portBox.transform, h.portraitSprite, Vector2.zero, new Vector2(96f, 142f), owned ? Color.white : new Color(0.55f, 0.55f, 0.55f, 0.9f), true);
                CreateTxt("NameHero", card.transform, h.characterName, new Vector2(-95f, -84f), new Vector2(124f, 26f), 16, ColHeroName, TextAnchor.MiddleCenter, false);

                // Top-Right: LevelPanel (Owned) vs CostPanel (Unowned)
                if (owned)
                {
                    var lvBar = CreateSlicedImg("LevelPanel", card.transform, barSp, new Vector2(68f, 70f), new Vector2(166f, 28f), Color.white);
                    CreateProgressBar(lvBar.transform, new Vector2(14f, 0f), new Vector2(124f, 12f), (float)expCur / Mathf.Max(1, expMax), $"{expCur}/{expMax}", 12);
                    var lvBadge = CreateImg("LvlBadge", lvBar.transform, bgrLvl2Sprite ?? levelStarBadgeSprite, new Vector2(-78f, 0f), new Vector2(44f, 43f), Color.white, true);
                    CreateTxt("LvTxt", lvBadge.transform, lv.ToString(), Vector2.zero, new Vector2(36f, 24f), 17, Color.white, TextAnchor.MiddleCenter, true);
                }
                else
                {
                    int gemCost = (hDb != null && hDb.price > 0) ? hDb.price : (150 + capturedId * 50);
                    var buyBtn = CreateSpriteButton("PriceBtn", card.transform, btnJoinSprite ?? cardCreamSprite, new Vector2(64f, 70f), new Vector2(154f, 40f), Color.white);
                    CreateImg("GemIco", buyBtn.transform, gemIconSprite, new Vector2(-46f, 0f), new Vector2(28f, 29f), Color.white, true);
                    CreateTxt("PriceTxt", buyBtn.transform, gemCost.ToString(), new Vector2(14f, 0f), new Vector2(94f, 26f), 18, Color.white, TextAnchor.MiddleCenter, true);
                    buyBtn.onClick.AddListener(() =>
                    {
                        if (PlayerEconomy.TrySpendGem(gemCost))
                        {
                            SetHeroOwned(capturedId, true);
                            _lobby.PlayClick();
                            _lobby.RefreshAll();
                            RefreshView();
                        }
                    });
                }

                // HP & ATK bars
                var hpBar = CreateSlicedImg("Hp", card.transform, barSp, new Vector2(64f, 14f), new Vector2(150f, 28f), Color.white);
                CreateImg("HpIco", hpBar.transform, hpSp, new Vector2(-68f, 0f), new Vector2(36f, 35f), Color.white, true);
                CreateTxt("HpVal", hpBar.transform, owned ? hp.ToString() : "?", new Vector2(10f, 0f), new Vector2(106f, 24f), 16, Color.white, TextAnchor.MiddleCenter, true);

                var atkBar = CreateSlicedImg("Atk", card.transform, barSp, new Vector2(64f, -24f), new Vector2(150f, 28f), Color.white);
                CreateImg("AtkIco", atkBar.transform, atkSp, new Vector2(-68f, 0f), new Vector2(36f, 35f), Color.white, true);
                CreateTxt("AtkVal", atkBar.transform, owned ? atk.ToString() : "?", new Vector2(10f, 0f), new Vector2(106f, 24f), 16, Color.white, TextAnchor.MiddleCenter, true);

                // Skill icon + name + Button_Info
                CreateImg("Skill", card.transform, h.skillIcon, new Vector2(-2f, -78f), new Vector2(46f, 46f), owned ? Color.white : new Color(0.6f, 0.6f, 0.6f, 1f), true);
                string skName = string.IsNullOrEmpty(h.skillName) ? "Kỹ năng" : h.skillName;
                CreateTxt("name_skill_txt", card.transform, skName, new Vector2(72f, -78f), new Vector2(96f, 28f), 14, ColSkillName, TextAnchor.MiddleLeft, false);
                var infoBtn = CreateSpriteButton("Button_Info", card.transform, infoSp, new Vector2(138f, -78f), new Vector2(33f, 33f), Color.white);
                string skDesc = $"{skName}: Kỹ năng đặc trưng của {h.characterName}.";
                Sprite skSprite = h.skillIcon;
                infoBtn.onClick.AddListener(() => { _lobby.PlayClick(); OnSkillInfoRequested?.Invoke(skName, skDesc, skSprite); });

                if (selected) CreateUsedTick(card.transform, new Vector2(96f, 84f), new Vector2(132f, 66f));
            }
            int rows = Mathf.CeilToInt(list.Count / 2f);
            return startY - rows * (cardH + gapY);
        }

        // ==================== TAB 2: ItemBoom (All 67 Bombs from bomb.txt, Owned/Unowned + Live Spine) ====================
        public static bool IsBombOwned(int bombId) => UnlockAllForTesting || PlayerPrefs.GetInt($"BoomBa_BombOwned_{bombId}", bombId <= 25 ? 1 : 0) == 1;

        private void BuildBombCards()
        {
            var allBombs = GameDatabaseLoader.GetAllBombs();
            var ownedList = new List<BombDbEntry>();
            var unownedList = new List<BombDbEntry>();
            if (allBombs != null && allBombs.Count > 0)
            {
                for (int i = 0; i < allBombs.Count; i++)
                {
                    if (IsBombOwned(allBombs[i].id)) ownedList.Add(allBombs[i]);
                    else unownedList.Add(allBombs[i]);
                }
            }

            float cardW = 326f, cardH = 126f, gapX = 10f, gapY = 10f;
            float cursorY = -10f;
            cursorY = RenderBombGroup(ownedList, true, cursorY, cardW, cardH, gapX, gapY);
            if (unownedList.Count > 0)
            {
                cursorY = CreateEquipBarrier("Chưa sở hữu", cursorY);
                cursorY = RenderBombGroup(unownedList, false, cursorY, cardW, cardH, gapX, gapY);
            }
            scrollContentRoot.sizeDelta = new Vector2(666f, Mathf.Abs(cursorY) + 16f);
        }

        private float RenderBombGroup(List<BombDbEntry> list, bool owned, float startY, float cardW, float cardH, float gapX, float gapY)
        {
            for (int i = 0; i < list.Count; i++)
            {
                var bDb = list[i];
                int bId = bDb.id;
                int lv = PlayerEconomy.GetBombLevel(bId);
                int atk = bDb.GetTotalAtk(lv);
                bool selected = owned && (GameSessionConfig.SelectedBombId == bId);

                int col = i % 2, row = i / 2;
                Vector2 pos = new Vector2(-168f + col * (cardW + gapX), startY - cardH * 0.5f - row * (cardH + gapY));

                Sprite outerSp = owned ? (bgrContent6Sprite ?? cardCreamSprite) : (bgrContent6HideSprite ?? cardCreamSprite);
                Sprite innerSp = owned ? (bgrRound4Sprite ?? cardCreamSprite) : (bgrRound6Sprite ?? cardCreamSprite);
                Sprite barSp = owned ? (bgrLabelSprite ?? labelBannerSprite) : (labelHideSprite ?? labelBannerSprite);

                var card = CreateCardRoot($"ItemBoom_{bId}", pos, new Vector2(cardW, cardH), outerSp, Color.white);
                CreateSlicedImg("BgrContent", card.transform, innerSp, Vector2.zero, new Vector2(cardW - 8f, cardH - 8f), Color.white).raycastTarget = false;

                int capturedId = bId;
                bool capOwned = owned;
                card.GetComponent<Button>().onClick.AddListener(() =>
                {
                    _lobby.PlayClick();
                    _previewBombSpineOverride = capturedId;
                    if (capOwned)
                    {
                        GameSessionConfig.SelectedBombId = capturedId;
                        _lobby.RefreshAll();
                    }
                    RefreshView();
                });

                Sprite bIcon = fullRoster != null ? fullRoster.GetBombIcon(bId) : null;
                if (bIcon == null && _lobby.bombIcons != null && bId >= 1 && bId <= _lobby.bombIcons.Length)
                    bIcon = _lobby.bombIcons[bId - 1];

                Sprite border = (rankBorderSprites != null && rankBorderSprites.Length > 0)
                    ? rankBorderSprites[Mathf.Clamp(bDb.rank - 1, 0, rankBorderSprites.Length - 1)]
                    : null;
                var iconRoot = CreateImg("IconBoom", card.transform, maskRoundSprite, new Vector2(-104f, 0f), new Vector2(94f, 94f), Color.white, true);
                CreateImg("BombIco", iconRoot.transform, bIcon, Vector2.zero, new Vector2(72f, 72f), owned ? Color.white : new Color(0.55f, 0.55f, 0.55f, 0.9f), true);
                if (border != null) CreateImg("Border", iconRoot.transform, border, Vector2.zero, new Vector2(96f, 96f), Color.white, true);
                var lvBadge = CreateImg("IconLvl", iconRoot.transform, levelStarBadgeSprite, new Vector2(34f, -32f), new Vector2(42f, 41f), Color.white, true);
                CreateTxt("Lv", lvBadge.transform, lv.ToString(), Vector2.zero, new Vector2(32f, 24f), 18, Color.white, TextAnchor.MiddleCenter, true);

                string bName = !string.IsNullOrEmpty(bDb.name) ? bDb.name : $"Bom {bId}";
                int elem = bDb.type > 0 ? bDb.type : (bId % 5) + 1;
                string elemName = ElementSystem.GetElementName(elem);

                CreateTxt("name_txt", card.transform, bName, new Vector2(44f, 34f), new Vector2(182f, 26f), 17, new Color(0.251f, 0.243f, 0.235f, 1f), TextAnchor.MiddleLeft, false);
                CreateTxt("type", card.transform, $"Hệ: {elemName}", new Vector2(44f, 10f), new Vector2(182f, 22f), 15, GetElementColor(elem), TextAnchor.MiddleLeft, true);
                CreateImg("line", card.transform, shapeLineSprite, new Vector2(42f, -4f), new Vector2(184f, 2f), new Color(0.6f, 0.5f, 0.4f, 0.7f), false);

                var atkBar = CreateSlicedImg("Atk", card.transform, barSp, new Vector2(28f, -28f), new Vector2(146f, 28f), Color.white);
                CreateImg("AtkIco", atkBar.transform, owned ? atkIconSprite : (atkIconHideSprite ?? atkIconSprite), new Vector2(-64f, 0f), new Vector2(36f, 35f), Color.white, true);
                CreateTxt("AtkVal", atkBar.transform, owned ? atk.ToString() : "?", new Vector2(8f, 0f), new Vector2(100f, 24f), 17, Color.white, TextAnchor.MiddleCenter, true);
                var infoBtn = CreateSpriteButton("info", card.transform, infoSymbolSprite ?? infoIconSprite, new Vector2(126f, -28f), new Vector2(32f, 32f), Color.white);
                infoBtn.onClick.AddListener(() => { _lobby.PlayClick(); OnSkillInfoRequested?.Invoke(bName, $"Bom Hệ {elemName} • Cấp {lv} • Sát thương {atk}", bIcon); });

                if (selected)
                {
                    if (focusItem0Sprite != null)
                        CreateSlicedImg("Focus", card.transform, focusItem0Sprite, Vector2.zero, new Vector2(cardW + 4f, cardH + 4f), Color.white).raycastTarget = false;
                    CreateUsedTick(card.transform, new Vector2(114f, 40f), new Vector2(86f, 43f));
                }
            }
            int rows = Mathf.CeilToInt(list.Count / 2f);
            return startY - rows * (cardH + gapY);
        }

        // ==================== TAB 3: ItemPet (YAML 630x255, Cơ bản / Đặc biệt + Owned/Unowned) ====================
        private void BuildPetCards()
        {
            if (_lobby.petCatalog == null) return;
            var ownedList = new List<PetData>();
            var unownedList = new List<PetData>();
            for (int i = 0; i < _lobby.petCatalog.Length; i++)
            {
                var p = _lobby.petCatalog[i];
                if (p == null) continue;
                if (IsPetOwned(p.id)) ownedList.Add(p);
                else unownedList.Add(p);
            }

            float cardW = 640f, cardH = 248f, gapY = 12f;
            float cursorY = -10f;

            cursorY = RenderPetGroup(ownedList, true, cursorY, cardW, cardH, gapY);
            if (unownedList.Count > 0)
            {
                cursorY = CreateEquipBarrier("Chưa sở hữu", cursorY);
                cursorY = RenderPetGroup(unownedList, false, cursorY, cardW, cardH, gapY);
            }
            scrollContentRoot.sizeDelta = new Vector2(666f, Mathf.Abs(cursorY) + 16f);
        }

        private float RenderPetGroup(List<PetData> list, bool owned, float startY, float cardW, float cardH, float gapY)
        {
            for (int i = 0; i < list.Count; i++)
            {
                var p = list[i];
                int petId = p.id;
                int lv = PlayerEconomy.GetPetLevel(petId);
                int star = GetPetStar(petId);
                int frags = GetPetFragments(petId);
                int fragNeed = owned ? (star + 1) * 50 : 50;
                int expMax = PlayerEconomy.ExpPetUpLevel(lv + 1);
                int expCur = Mathf.Clamp(PlayerPrefs.GetInt($"BoomBa_PetExp_{petId}", 0), 0, expMax);
                bool selected = owned && (GameSessionConfig.SelectedPetId == petId);
                bool isSpecial = _petSpecialMode.TryGetValue(petId, out bool spMode) && spMode;

                float y = startY - cardH * 0.5f - i * (cardH + gapY);

                Sprite outerSp = owned ? (bgrContent6Sprite ?? cardCreamSprite) : (bgrContent6HideSprite ?? cardCreamSprite);
                Sprite innerSp = owned ? (bgrRound4Sprite ?? cardCreamSprite) : (bgrRound6Sprite ?? cardCreamSprite);
                Sprite barSp = owned ? (bgrLabelSprite ?? labelBannerSprite) : (labelHideSprite ?? labelBannerSprite);
                Sprite hpSp = owned ? hpIconSprite : (hpIconHideSprite ?? hpIconSprite);
                Sprite atkSp = owned ? atkIconSprite : (atkIconHideSprite ?? atkIconSprite);

                var card = CreateCardRoot($"ItemPet_{petId}", new Vector2(0f, y), new Vector2(cardW, cardH), outerSp, Color.white);
                CreateSlicedImg("Inner", card.transform, innerSp, Vector2.zero, new Vector2(cardW - 10f, cardH - 10f), Color.white).raycastTarget = false;

                if (owned)
                {
                    card.GetComponent<Button>().onClick.AddListener(() =>
                    {
                        _lobby.PlayClick();
                        GameSessionConfig.SelectedPetId = petId;
                        _lobby.RefreshAll();
                        RefreshView();
                    });
                }

                // Rank Banner (rank_pet_1..5) + NamePet (17pt white)
                int evoId = BoomBa.Player.PetFollower.ResolveActivePetVisualId(petId, 30);
                bool hasEvolution = evoId != petId;
                bool isEvolved = hasEvolution && lv >= 30;
                string displayPetName = p.petName;
                if (isEvolved)
                {
                    displayPetName = evoId switch
                    {
                        300 => "Phượng Hoàng",
                        400 => "Gấu Bắc Cực",
                        600 => "Kỳ Lân Cánh",
                        1100 => "Thần Long",
                        _ => p.petName
                    };
                }
                int rankIdx = Mathf.Clamp((petId - 1) % 5, 0, (rankPetSprites != null && rankPetSprites.Length > 0) ? rankPetSprites.Length - 1 : 0);
                Sprite rankSp = (rankPetSprites != null && rankPetSprites.Length > 0) ? rankPetSprites[rankIdx] : labelBannerSprite;
                var banner = CreateImg("Boder", card.transform, rankSp, new Vector2(-224f, 102f), new Vector2(181f, 38f), Color.white, false);
                CreateTxt("NamePet", banner.transform, displayPetName, Vector2.zero, new Vector2(168f, 28f), 17, Color.white, TextAnchor.MiddleCenter, true);

                // Left Pet Portrait (144x144) — show evolved icon (e.g. Gấu Bắc Cực ico_pet_400) when evolved
                Sprite petIconSp = p.icon;
                if (isEvolved && fullRoster != null)
                {
                    var evoSp = fullRoster.GetPetIcon(evoId);
                    if (evoSp != null) petIconSp = evoSp;
                }
                CreateImg("IconPet", card.transform, petIconSp, new Vector2(-232f, -14f), new Vector2(144f, 144f), owned ? Color.white : new Color(0.52f, 0.52f, 0.52f, 0.92f), true);

                // Mode Toggle Buttons: Cơ bản (btn_cb/btn_cb1) & Đặc biệt (bnt_db/bnt_db1)
                var btnCb = CreateSpriteButton("BtnCoBan", card.transform, !isSpecial ? (btnCbOnSprite ?? cardCreamSprite) : (btnCbOffSprite ?? cardCreamSprite), new Vector2(-58f, 96f), new Vector2(106f, 34f), Color.white);
                CreateTxt("Lbl", btnCb.transform, "Cơ bản", Vector2.zero, new Vector2(96f, 24f), 14, !isSpecial ? Color.white : ColDarkBrown, TextAnchor.MiddleCenter, !isSpecial);
                btnCb.onClick.AddListener(() => { _lobby.PlayClick(); _petSpecialMode[petId] = false; RefreshView(); });

                var btnDb = CreateSpriteButton("BtnDacBiet", card.transform, isSpecial ? (btnDbOnSprite ?? cardCreamSprite) : (btnDbOffSprite ?? cardCreamSprite), new Vector2(56f, 96f), new Vector2(106f, 34f), Color.white);
                CreateTxt("Lbl", btnDb.transform, "Đặc biệt", Vector2.zero, new Vector2(96f, 24f), 14, isSpecial ? Color.white : ColDarkBrown, TextAnchor.MiddleCenter, isSpecial);
                btnDb.onClick.AddListener(() => { _lobby.PlayClick(); _petSpecialMode[petId] = true; RefreshView(); });

                // Evolution quick toggle for evolvable pets (3->300, 4->400 Gấu Bắc Cực, 6->600, 11->1100)
                if (hasEvolution && owned)
                {
                    var btnEvo = CreateSpriteButton("BtnTienHoa", card.transform, isEvolved ? (btnDbOnSprite ?? cardCreamSprite) : (btnCbOffSprite ?? cardCreamSprite), new Vector2(174f, 96f), new Vector2(114f, 34f), isEvolved ? new Color(0.55f, 0.92f, 1f, 1f) : Color.white);
                    CreateTxt("Lbl", btnEvo.transform, isEvolved ? "Dạng gốc" : "Tiến hóa", Vector2.zero, new Vector2(104f, 24f), 14, isEvolved ? Color.white : ColDarkBrown, TextAnchor.MiddleCenter, isEvolved);
                    int capPetId = petId;
                    bool capIsEvolved = isEvolved;
                    int capEvoId = evoId;
                    btnEvo.onClick.AddListener(() =>
                    {
                        _lobby.PlayClick();
                        GameSessionConfig.SelectedPetId = capPetId;
                        if (UnlockAllForTesting)
                        {
                            PlayerEconomy.SetPetLevel(capPetId, capIsEvolved ? 1 : 30);
                            _previewPetSpineOverride = 0;
                        }
                        else
                        {
                            _previewPetSpineOverride = (_previewPetSpineOverride == capEvoId) ? 0 : capEvoId;
                        }
                        _lobby.RefreshAll();
                        RefreshView();
                    });
                }

                if (!isSpecial)
                {
                    // ===== CHẾ ĐỘ 1: Infobase =====
                    if (owned)
                    {
                        // Level bar + bgr_lvl_2 + ExpBgr (progress_bar4/5) + Button_Upgrade (→ PopupPetFood)
                        var lvBar = CreateSlicedImg("LevelBar", card.transform, barSp, new Vector2(46f, 44f), new Vector2(336f, 30f), Color.white);
                        var lvBadge = CreateImg("LvlIco", lvBar.transform, bgrLvl2Sprite ?? levelStarBadgeSprite, new Vector2(-156f, 0f), new Vector2(45f, 44f), Color.white, true);
                        CreateTxt("LvTxt", lvBadge.transform, lv.ToString(), Vector2.zero, new Vector2(36f, 24f), 18, new Color(0.192f, 0.184f, 0.184f, 1f), TextAnchor.MiddleCenter, false);
                        CreateProgressBar(lvBar.transform, new Vector2(-8f, 0f), new Vector2(228f, 16f), (float)expCur / Mathf.Max(1, expMax), $"{expCur}/{expMax}", 13);
                        var upLvBtn = CreateSpriteButton("Button_UpgradeLv", card.transform, btnUpgradeSprite ?? cardCreamSprite, new Vector2(246f, 44f), new Vector2(48f, 48f), Color.white);
                        upLvBtn.onClick.AddListener(() =>
                        {
                            GameSessionConfig.SelectedPetId = petId;
                            _lobby.OpenPetFoodPanel();
                        });

                        // Star bar + icon_star + FragBgr + Button_Upgrade (→ ToolTipUpgradePet)
                        var stBar = CreateSlicedImg("StarBar", card.transform, barSp, new Vector2(46f, -6f), new Vector2(336f, 30f), Color.white);
                        var stBadge = CreateImg("StarIco", stBar.transform, starIconSprite ?? levelStarBadgeSprite, new Vector2(-156f, 0f), new Vector2(45f, 44f), Color.white, true);
                        CreateTxt("StTxt", stBadge.transform, star.ToString(), Vector2.zero, new Vector2(36f, 24f), 18, new Color(0.435f, 0.212f, 0.125f, 1f), TextAnchor.MiddleCenter, false);
                        CreateProgressBar(stBar.transform, new Vector2(-8f, 0f), new Vector2(228f, 16f), (float)frags / Mathf.Max(1, fragNeed), $"{frags}/{fragNeed}", 13);
                        var upStBtn = CreateSpriteButton("Button_UpgradeStar", card.transform, btnUpgradeSprite ?? cardCreamSprite, new Vector2(246f, -6f), new Vector2(48f, 48f), Color.white);
                        upStBtn.onClick.AddListener(() =>
                        {
                            _lobby.PlayClick();
                            if (OnPetStarUpgradeRequested != null) OnPetStarUpgradeRequested.Invoke(petId);
                            else
                            {
                                SetPetStar(petId, star + 1);
                                _lobby.RefreshAll();
                                RefreshView();
                            }
                        });
                    }
                    else
                    {
                        // Unowned: Frage ("Mảnh ghép:") + Button_Join ("Hợp thành" — requires frags >= fragNeed!)
                        bool canJoin = frags >= fragNeed;
                        CreateTxt("Frage", card.transform, $"Mảnh ghép: {frags}/{fragNeed}", new Vector2(8f, 20f), new Vector2(240f, 32f), 18, new Color(0.208f, 0.204f, 0.204f, 1f), TextAnchor.MiddleLeft, false);
                        var joinBtn = CreateSpriteButton("Button_Join", card.transform, btnJoinSprite ?? cardCreamSprite, new Vector2(210f, 20f), new Vector2(116f, 44f), canJoin ? Color.white : new Color(0.6f, 0.6f, 0.6f, 0.85f));
                        joinBtn.interactable = canJoin;
                        CreateTxt("JoinTxt", joinBtn.transform, "Hợp thành", Vector2.zero, new Vector2(106f, 28f), 15, Color.white, TextAnchor.MiddleCenter, true);
                        joinBtn.onClick.AddListener(() =>
                        {
                            int curFrags = GetPetFragments(petId);
                            if (curFrags < fragNeed) return;
                            SetPetFragments(petId, curFrags - fragNeed);
                            SetPetOwned(petId, true);
                            _lobby.PlayClick();
                            _lobby.RefreshAll();
                            RefreshView();
                        });
                    }

                    // Bottom HP & ATK bars (with +15%/star bonus!)
                    var petDb = HeroDatabaseLoader.GetPetById(petId);
                    float starMult = 1f + (star - 1) * 0.15f;
                    int hpVal = Mathf.RoundToInt((petDb != null ? petDb.hp + (lv - 1) * petDb.sHp : 120) * starMult);
                    int atkVal = Mathf.RoundToInt((petDb != null ? petDb.atk + (lv - 1) * petDb.sAtk : 80) * starMult);

                    var hpBar = CreateSlicedImg("Hp", card.transform, barSp, new Vector2(-28f, -72f), new Vector2(160f, 30f), Color.white);
                    CreateImg("HpIco", hpBar.transform, hpSp, new Vector2(-72f, 0f), new Vector2(36f, 35f), Color.white, true);
                    CreateTxt("HpVal", hpBar.transform, owned ? hpVal.ToString() : "?", new Vector2(10f, 0f), new Vector2(110f, 24f), 17, Color.white, TextAnchor.MiddleCenter, true);

                    var atkBar = CreateSlicedImg("Atk", card.transform, barSp, new Vector2(174f, -72f), new Vector2(160f, 30f), Color.white);
                    CreateImg("AtkIco", atkBar.transform, atkSp, new Vector2(-72f, 0f), new Vector2(36f, 35f), Color.white, true);
                    CreateTxt("AtkVal", atkBar.transform, owned ? atkVal.ToString() : "?", new Vector2(10f, 0f), new Vector2(110f, 24f), 17, Color.white, TextAnchor.MiddleCenter, true);
                }
                else
                {
                    // ===== CHẾ ĐỘ 2: Infospecial (real skill_name_1/15/30 & skill_1/15/30 from pet.txt!) =====
                    var petDb = HeroDatabaseLoader.GetPetById(petId);
                    string[] skillTitles =
                    {
                        !string.IsNullOrEmpty(petDb?.skill_name_1) ? petDb.skill_name_1 : (!string.IsNullOrEmpty(p.skillName1) ? p.skillName1 : "Kỹ năng 1"),
                        !string.IsNullOrEmpty(petDb?.skill_name_15) ? petDb.skill_name_15 : "Kỹ năng Lv.15",
                        !string.IsNullOrEmpty(petDb?.skill_name_30) ? petDb.skill_name_30 : "Kỹ năng Lv.30",
                    };
                    string[] skillDescs =
                    {
                        !string.IsNullOrEmpty(petDb?.skill_1) ? petDb.skill_1 : $"Kỹ năng cơ bản của {p.petName}.",
                        !string.IsNullOrEmpty(petDb?.skill_15) ? petDb.skill_15 : $"Mở khóa ở Cấp độ 15.",
                        !string.IsNullOrEmpty(petDb?.skill_30) ? petDb.skill_30 : $"Mở khóa ở Cấp độ 30.",
                    };
                    int[] unlockLvs = { 1, 15, 30 };
                    float[] slotXs = { -78f, 66f, 206f };

                    for (int s = 0; s < 3; s++)
                    {
                        float sx = slotXs[s];
                        CreateTxt($"SkTitle_{s}", card.transform, skillTitles[s], new Vector2(sx, 42f), new Vector2(130f, 26f), 17, new Color(0.169f, 0.169f, 0.169f, 1f), TextAnchor.MiddleCenter, false);

                        Sprite skSp = FindPetSkillSprite(petId, s + 1) ?? p.skillIcon ?? p.icon;
                        var skBtn = CreateSpriteButton($"SkSlot_{s}", card.transform, ellipseSprite, new Vector2(sx, -24f), new Vector2(94f, 94f), Color.white);
                        CreateImg("SkIco", skBtn.transform, skSp, Vector2.zero, new Vector2(82f, 82f), (owned && lv >= unlockLvs[s]) ? Color.white : new Color(0.45f, 0.45f, 0.45f, 0.9f), true);

                        bool unlocked = owned && lv >= unlockLvs[s];
                        if (!unlocked)
                        {
                            CreateImg("Lock", skBtn.transform, lockIconSprite, Vector2.zero, new Vector2(46f, 52f), Color.white, true);
                            CreateTxt("ReqLv", card.transform, $"Cấp độ {unlockLvs[s]}", new Vector2(sx, -84f), new Vector2(124f, 24f), 15, ColLockRed, TextAnchor.MiddleCenter, false);
                        }

                        string capTitle = skillTitles[s];
                        string capDesc = $"{skillDescs[s]}\n(Mở khóa ở Cấp độ {unlockLvs[s]})";
                        skBtn.onClick.AddListener(() =>
                        {
                            _lobby.PlayClick();
                            OnSkillInfoRequested?.Invoke(capTitle, capDesc, skSp);
                        });
                    }
                }

                if (selected) CreateUsedTick(card.transform, new Vector2(246f, 88f), new Vector2(136f, 68f));
            }
            return startY - list.Count * (cardH + gapY);
        }

        private Sprite FindPetSkillSprite(int petId, int skillIndex)
        {
            string key = $"skill_pet{petId}_{skillIndex}";
            if (_petSkillLookup.TryGetValue(key, out var sp)) return sp;
            return null;
        }

        // ==================== TAB 4: ItemAvatar (All 114 Skins filtered by characterId, ALWAYS using set_avatar.id!) ====================
        private void BuildSkinCards()
        {
            var allSkins = CosmeticBonusManager.GetAllSkins();
            int heroId = GameSessionConfig.SelectedHeroId;
            var ownedList = new List<SetAvatarEntry>();
            var unownedList = new List<SetAvatarEntry>();
            for (int i = 0; i < allSkins.Count; i++)
            {
                if (allSkins[i].characterId != heroId) continue;
                if (IsSkinOwned(allSkins[i].id)) ownedList.Add(allSkins[i]);
                else unownedList.Add(allSkins[i]);
            }
            // Fallback if hero has no matching entries
            if (ownedList.Count == 0 && unownedList.Count == 0)
            {
                for (int i = 0; i < Mathf.Min(20, allSkins.Count); i++)
                    if (IsSkinOwned(allSkins[i].id)) ownedList.Add(allSkins[i]);
                    else unownedList.Add(allSkins[i]);
            }

            float cardW = 326f, cardH = 204f, gapX = 10f, gapY = 10f;
            float cursorY = -10f;
            cursorY = RenderSkinGroup(ownedList, true, cursorY, cardW, cardH, gapX, gapY);
            if (unownedList.Count > 0)
            {
                cursorY = CreateEquipBarrier("Chưa sở hữu", cursorY);
                cursorY = RenderSkinGroup(unownedList, false, cursorY, cardW, cardH, gapX, gapY);
            }
            scrollContentRoot.sizeDelta = new Vector2(666f, Mathf.Abs(cursorY) + 16f);
        }

        private float RenderSkinGroup(List<SetAvatarEntry> list, bool owned, float startY, float cardW, float cardH, float gapX, float gapY)
        {
            for (int i = 0; i < list.Count; i++)
            {
                var sk = list[i];
                int col = i % 2, row = i / 2;
                float x = -168f + col * (cardW + gapX);
                float y = startY - cardH * 0.5f - row * (cardH + gapY);

                bool selected = owned && (CosmeticBonusManager.SelectedSkinId == sk.id);
                int lv = GetSkinLevel(sk.id);
                int expNeed = (lv + 1) * 50;
                int expCur = Mathf.Clamp(PlayerPrefs.GetInt($"BoomBa_SkinExp_{sk.id}", 0), 0, expNeed);

                Sprite outerSp = owned ? (bgrContent6Sprite ?? cardCreamSprite) : (bgrContent6HideSprite ?? cardCreamSprite);
                Sprite innerSp = owned ? (bgrRound4Sprite ?? cardCreamSprite) : (bgrRound6Sprite ?? cardCreamSprite);
                Sprite barSp = owned ? (bgrLabelSprite ?? labelBannerSprite) : (labelHideSprite ?? labelBannerSprite);

                var card = CreateCardRoot($"ItemAvatar_{sk.id}", new Vector2(x, y), new Vector2(cardW, cardH), outerSp, Color.white);
                CreateSlicedImg("Inner", card.transform, innerSp, Vector2.zero, new Vector2(cardW - 8f, cardH - 8f), Color.white).raycastTarget = false;

                int capturedId = sk.id;
                bool capOwned = owned;
                card.GetComponent<Button>().onClick.AddListener(() =>
                {
                    _lobby.PlayClick();
                    if (capOwned)
                    {
                        _previewSkinIdOverride = 0;
                        CosmeticBonusManager.SelectedSkinId = capturedId;
                        _lobby.RefreshAll();
                        RefreshView();
                    }
                    else
                    {
                        // Unowned skin: preview only (never unlock for free!)
                        _previewSkinIdOverride = capturedId;
                        RefreshLeftPreviewStats();
                    }
                });

                // Top-left rank_pet_1 banner
                Sprite rankSp = (rankPetSprites != null && rankPetSprites.Length > 0) ? rankPetSprites[0] : labelBannerSprite;
                var banner = CreateImg("Banner", card.transform, rankSp, new Vector2(-68f, 78f), new Vector2(174f, 34f), Color.white, false);
                CreateTxt("Name", banner.transform, sk.name, Vector2.zero, new Vector2(160f, 26f), 15, Color.white, TextAnchor.MiddleCenter, true);

                // Left Portrait — try set_avatar.id first, then imageId, then hero portrait
                Sprite heroPort = fullRoster != null ? (fullRoster.GetHeroIcon(sk.id) ?? (sk.imageId > 0 ? fullRoster.GetHeroIcon(sk.imageId) : null)) : null;
                if (heroPort == null && _lobby.heroCatalog != null && sk.characterId >= 1 && sk.characterId <= _lobby.heroCatalog.Length && _lobby.heroCatalog[sk.characterId - 1] != null)
                    heroPort = _lobby.heroCatalog[sk.characterId - 1].portraitSprite;
                CreateImg("IconAvatar", card.transform, heroPort, new Vector2(-100f, -14f), new Vector2(96f, 134f), owned ? Color.white : new Color(0.55f, 0.55f, 0.55f, 0.9f), true);

                // Right Level bar + Button_Upgrade (→ PopupUpgradeAvatar)
                var lvBar = CreateSlicedImg("Level", card.transform, barSp, new Vector2(46f, 36f), new Vector2(160f, 28f), Color.white);
                var lvBadge = CreateImg("LvlIco", lvBar.transform, bgrLvl2Sprite ?? levelStarBadgeSprite, new Vector2(-72f, 0f), new Vector2(40f, 39f), Color.white, true);
                CreateTxt("LvTxt", lvBadge.transform, lv.ToString(), Vector2.zero, new Vector2(32f, 22f), 16, Color.white, TextAnchor.MiddleCenter, true);
                CreateProgressBar(lvBar.transform, new Vector2(12f, 0f), new Vector2(114f, 12f), (float)expCur / expNeed, $"{expCur}/{expNeed}", 11);

                var upBtn = CreateSpriteButton("Button_Upgrade", card.transform, btnUpgradeSprite ?? cardCreamSprite, new Vector2(138f, 36f), new Vector2(38f, 39f), Color.white);
                upBtn.gameObject.SetActive(owned);
                upBtn.onClick.AddListener(() =>
                {
                    if (!capOwned) return;
                    _lobby.PlayClick();
                    if (OnAvatarUpgradeRequested != null) OnAvatarUpgradeRequested.Invoke(capturedId);
                    else { SetSkinLevel(capturedId, lv + 1); _lobby.RefreshAll(); RefreshView(); }
                });

                // HP & ATK
                var hpBar = CreateSlicedImg("Hp", card.transform, barSp, new Vector2(54f, -12f), new Vector2(142f, 26f), Color.white);
                CreateImg("HpIco", hpBar.transform, owned ? hpIconSprite : (hpIconHideSprite ?? hpIconSprite), new Vector2(-62f, 0f), new Vector2(32f, 31f), Color.white, true);
                CreateTxt("HpVal", hpBar.transform, owned ? sk.GetTotalHp(lv).ToString() : "?", new Vector2(8f, 0f), new Vector2(96f, 22f), 15, Color.white, TextAnchor.MiddleCenter, true);

                var atkBar = CreateSlicedImg("Atk", card.transform, barSp, new Vector2(54f, -48f), new Vector2(142f, 26f), Color.white);
                CreateImg("AtkIco", atkBar.transform, owned ? atkIconSprite : (atkIconHideSprite ?? atkIconSprite), new Vector2(-62f, 0f), new Vector2(32f, 31f), Color.white, true);
                CreateTxt("AtkVal", atkBar.transform, owned ? sk.GetTotalAtk(lv).ToString() : "?", new Vector2(8f, 0f), new Vector2(96f, 22f), 15, Color.white, TextAnchor.MiddleCenter, true);

                if (selected) CreateUsedTick(card.transform, new Vector2(106f, 70f), new Vector2(112f, 56f));
            }
            int rows = Mathf.CeilToInt(list.Count / 2f);
            return startY - rows * (cardH + gapY);
        }

        // ==================== TAB 5: PHỤ KIỆN 6 Ô LỤC GIÁC ====================
        private void RefreshGadgetHexTab()
        {
            if (gadgetHexButtons == null) return;
            for (int i = 0; i < gadgetHexButtons.Length && i < 6; i++)
            {
                bool unlocked = GadgetManager.IsSlotUnlocked(i);
                int reqLv = GadgetManager.GetSlotUnlockLevel(i);
                int gId = GadgetManager.GetEquippedGadgetId(i);
                int gLv = gId > 0 ? GadgetManager.GetGadgetLevel(gId) : 1;

                bool hasEquipped = unlocked && gId > 0;
                if (gadgetHexIcons != null && i < gadgetHexIcons.Length && gadgetHexIcons[i] != null)
                {
                    if (!unlocked)
                    {
                        gadgetHexIcons[i].sprite = gadgetLockSprite;
                        gadgetHexIcons[i].rectTransform.anchoredPosition = new Vector2(0f, 10f);
                        gadgetHexIcons[i].rectTransform.sizeDelta = new Vector2(46f, 52f);
                    }
                    else if (!hasEquipped)
                    {
                        gadgetHexIcons[i].sprite = gadgetAddSprite;
                        gadgetHexIcons[i].rectTransform.anchoredPosition = Vector2.zero;
                        gadgetHexIcons[i].rectTransform.sizeDelta = new Vector2(48f, 48f);
                    }
                    else
                    {
                        Sprite realIco = (gadgetIconSprites != null && gId - 1 >= 0 && gId - 1 < gadgetIconSprites.Length)
                            ? gadgetIconSprites[gId - 1] : atkIconSprite;
                        gadgetHexIcons[i].sprite = realIco != null ? realIco : atkIconSprite;
                        gadgetHexIcons[i].rectTransform.anchoredPosition = Vector2.zero;
                        gadgetHexIcons[i].rectTransform.sizeDelta = new Vector2(82f, 82f);
                    }
                    gadgetHexIcons[i].color = Color.white;
                    gadgetHexIcons[i].preserveAspect = true;
                }

                if (gadgetHexLabels != null && i < gadgetHexLabels.Length && gadgetHexLabels[i] != null)
                {
                    gadgetHexLabels[i].gameObject.SetActive(!unlocked);
                    if (!unlocked)
                    {
                        gadgetHexLabels[i].text = $"Lv. {reqLv}";
                        gadgetHexLabels[i].color = Color.yellow;
                    }
                }

                if (gadgetHexLevelBadges != null && i < gadgetHexLevelBadges.Length && gadgetHexLevelBadges[i] != null)
                    gadgetHexLevelBadges[i].SetActive(hasEquipped);
                if (gadgetHexLevelTexts != null && i < gadgetHexLevelTexts.Length && gadgetHexLevelTexts[i] != null)
                    gadgetHexLevelTexts[i].text = gLv.ToString();
            }

            if (gadgetHexStatusText != null)
            {
                if (!_gadgetStatusLifted)
                {
                    _gadgetStatusLifted = true;
                    gadgetHexStatusText.rectTransform.anchoredPosition += new Vector2(0f, 14f);
                    if (gadgetHexStatusText.GetComponent<Outline>() == null)
                    {
                        var ol = gadgetHexStatusText.gameObject.AddComponent<Outline>();
                        ol.effectColor = new Color(0.15f, 0.08f, 0.02f, 0.85f);
                        ol.effectDistance = new Vector2(1f, -1f);
                    }
                }
                gadgetHexStatusText.text = $"Phụ kiện 6 ô — Tổng cộng: +{GadgetManager.GetTotalBonusHp()} HP  |  +{GadgetManager.GetTotalBonusAtk()} ATK";
            }
        }

        private bool _gadgetStatusLifted;

        private void OnGadgetHexClicked(int slotIdx)
        {
            _lobby?.PlayClick();
            if (!GadgetManager.IsSlotUnlocked(slotIdx))
            {
                if (gadgetHexStatusText != null)
                    gadgetHexStatusText.text = $"Ô Phụ Kiện #{slotIdx + 1} mở khóa ở Cấp {GadgetManager.GetSlotUnlockLevel(slotIdx)}!";
                return;
            }
            if (OnGadgetSlotRequested != null)
            {
                OnGadgetSlotRequested.Invoke(slotIdx);
                return;
            }
            int curId = GadgetManager.GetEquippedGadgetId(slotIdx);
            var all = GadgetManager.GetAllGadgets();
            if (curId <= 0 && all.Count > 0)
                GadgetManager.EquipGadget(slotIdx, all[slotIdx % all.Count].id);
            else if (curId > 0)
                GadgetManager.TryUpgradeGadget(curId, out _, out _);
            _lobby.RefreshAll();
            RefreshView();
        }

        // ==================== TAB 6: ItemSymbol (YAML 312x184, 18 REAL ico_danh_hieu_*.png + ItemEquipBarrier) ====================
        private void BuildSymbolCards()
        {
            var symbols = CosmeticBonusManager.GetAllSymbols();
            var ownedList = new List<SymbolEntry>();
            var unownedList = new List<SymbolEntry>();
            for (int i = 0; i < symbols.Count; i++)
            {
                if (IsSymbolOwned(symbols[i].id)) ownedList.Add(symbols[i]);
                else unownedList.Add(symbols[i]);
            }

            float cardW = 312f, cardH = 184f, gapX = 16f, gapY = 12f;
            float cursorY = -10f;

            cursorY = RenderSymbolGroup(ownedList, true, cursorY, cardW, cardH, gapX, gapY);
            if (unownedList.Count > 0)
            {
                cursorY = CreateEquipBarrier("Chưa sở hữu", cursorY);
                cursorY = RenderSymbolGroup(unownedList, false, cursorY, cardW, cardH, gapX, gapY);
            }
            scrollContentRoot.sizeDelta = new Vector2(666f, Mathf.Abs(cursorY) + 16f);
        }

        private float RenderSymbolGroup(List<SymbolEntry> list, bool owned, float startY, float cardW, float cardH, float gapX, float gapY)
        {
            for (int i = 0; i < list.Count; i++)
            {
                var sy = list[i];
                int col = i % 2, row = i / 2;
                float x = -164f + col * (cardW + gapX);
                float y = startY - cardH * 0.5f - row * (cardH + gapY);
                bool selected = owned && (CosmeticBonusManager.SelectedSymbolId == sy.id);

                Sprite bgSp = owned ? cardNeonSprite : (bgrItemLabelHideSprite ?? cardNeonSprite);
                Sprite statBarSp = owned ? (labelSymbolSprite ?? labelBannerSprite) : (labelHideSprite ?? labelBannerSprite);
                Sprite hpSp = owned ? hpIconSprite : (hpIconHideSprite ?? hpIconSprite);
                Sprite atkSp = owned ? atkIconSprite : (atkIconHideSprite ?? atkIconSprite);

                var card = CreateCardRoot($"ItemSymbol_{sy.id}", new Vector2(x, y), new Vector2(cardW, cardH), bgSp, Color.white);
                int capturedId = sy.id;
                card.GetComponent<Button>().onClick.AddListener(() =>
                {
                    _lobby.PlayClick();
                    if (owned)
                    {
                        CosmeticBonusManager.SelectedSymbolId = capturedId;
                        _lobby.RefreshAll();
                        RefreshView();
                    }
                });

                // Real illustrated Symbol Banner: ico_danh_hieu_{id}.png (262x92)
                Sprite bannerSp = (symbolBannerSprites != null && sy.id >= 1 && sy.id <= symbolBannerSprites.Length)
                    ? symbolBannerSprites[sy.id - 1] : null;
                if (bannerSp != null)
                {
                    CreateImg("IconSymbol", card.transform, bannerSp, new Vector2(0f, 26f), new Vector2(262f, 92f), owned ? Color.white : new Color(0.55f, 0.55f, 0.55f, 0.88f), true);
                }
                else
                {
                    CreateTxt("SymName", card.transform, $"[{sy.name}]", new Vector2(0f, 26f), new Vector2(262f, 44f), 22, new Color(1f, 0.88f, 0.25f, 1f), TextAnchor.MiddleCenter, true);
                }

                // HP bar (-74, -56) & ATK bar (72, -56) using label_symbol / lable_hide
                var hpBar = CreateSlicedImg("Hp", card.transform, statBarSp, new Vector2(-72f, -56f), new Vector2(123f, 29f), Color.white);
                CreateImg("HpIco", hpBar.transform, hpSp, new Vector2(-54f, 0f), new Vector2(40f, 39f), Color.white, true);
                CreateTxt("HpVal", hpBar.transform, owned ? sy.hp.ToString() : "?", new Vector2(12f, 0f), new Vector2(82f, 24f), 17, Color.white, TextAnchor.MiddleCenter, true);

                var atkBar = CreateSlicedImg("Atk", card.transform, statBarSp, new Vector2(72f, -56f), new Vector2(123f, 29f), Color.white);
                CreateImg("AtkIco", atkBar.transform, atkSp, new Vector2(-54f, 0f), new Vector2(40f, 39f), Color.white, true);
                CreateTxt("AtkVal", atkBar.transform, owned ? sy.atk.ToString() : "?", new Vector2(12f, 0f), new Vector2(82f, 24f), 17, Color.white, TextAnchor.MiddleCenter, true);

                // Button_Info (info_symbol.png)
                var infoBtn = CreateSpriteButton("Button_Info", card.transform, infoSymbolSprite ?? infoIconSprite, new Vector2(126f, -14f), new Vector2(36f, 37f), Color.white);
                string syName = sy.name;
                string syDesc = string.IsNullOrEmpty(sy.des) ? $"Danh hiệu {sy.name}: +{sy.hp} HP, +{sy.atk} ATK" : $"{sy.des}\n(+{sy.hp} HP, +{sy.atk} ATK)";
                infoBtn.onClick.AddListener(() => { _lobby.PlayClick(); OnSkillInfoRequested?.Invoke(syName, syDesc, bannerSp); });

                if (selected) CreateUsedTick(card.transform, new Vector2(96f, 62f), new Vector2(116f, 58f));
            }
            int rows = Mathf.CeilToInt(list.Count / 2f);
            return startY - rows * (cardH + gapY);
        }

        // ==================== ItemEquipBarrier (YAML 685x110 → 650x58) ====================
        private float CreateEquipBarrier(string title, float startY)
        {
            float h = 58f;
            var go = new GameObject("ItemEquipBarrier");
            go.transform.SetParent(scrollContentRoot, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, startY - h * 0.5f);
            rt.sizeDelta = new Vector2(650f, h);

            CreateImg("LineL", go.transform, shapeLineSprite, new Vector2(-210f, 0f), new Vector2(200f, 3f), new Color(0.35f, 0.25f, 0.18f, 0.55f), false);
            CreateImg("LineR", go.transform, shapeLineSprite, new Vector2(210f, 0f), new Vector2(200f, 3f), new Color(0.35f, 0.25f, 0.18f, 0.55f), false);
            CreateTxt("BarrierTitle", go.transform, title, Vector2.zero, new Vector2(240f, 38f), 25, Color.black, TextAnchor.MiddleCenter, false);
            return startY - h - 6f;
        }

        // ==================== UI FACTORY HELPERS ====================
        private GameObject CreateCardRoot(string name, Vector2 pos, Vector2 size, Sprite bgSprite, Color bgColor)
        {
            var go = new GameObject(name);
            go.transform.SetParent(scrollContentRoot, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var img = go.AddComponent<Image>();
            img.sprite = bgSprite;
            img.type = Image.Type.Sliced;
            img.color = bgColor;
            var cardOutline = go.AddComponent<Outline>();
            cardOutline.effectColor = new Color(0.55f, 0.35f, 0.14f, 0.90f);
            cardOutline.effectDistance = new Vector2(2f, -2f);
            var btn = go.AddComponent<Button>();
            btn.targetGraphic = img;
            return go;
        }

        private void CreateUsedTick(Transform parent, Vector2 pos, Vector2 size)
        {
            if (focusItem2Sprite != null)
            {
                var rib = CreateImg("UsedTick", parent, focusItem2Sprite, pos, size, Color.white, true);
                var txt = CreateTxt("RibTxt", rib.transform, "Đang dùng", new Vector2(10f, 6f), new Vector2(88f, 20f), 11, Color.white, TextAnchor.MiddleCenter, true);
                txt.horizontalOverflow = HorizontalWrapMode.Overflow;
                var ol = txt.gameObject.AddComponent<Outline>();
                ol.effectColor = new Color(0.25f, 0f, 0f, 0.9f);
                ol.effectDistance = new Vector2(1f, -1f);
            }
            else
            {
                var rib = CreateImg("UsedTick", parent, null, pos, new Vector2(104f, 24f), new Color(0.86f, 0.14f, 0.12f, 1f), false);
                var txt = CreateTxt("RibTxt", rib.transform, "Đang dùng", Vector2.zero, new Vector2(100f, 22f), 11, Color.white, TextAnchor.MiddleCenter, true);
                txt.horizontalOverflow = HorizontalWrapMode.Overflow;
                var ol = txt.gameObject.AddComponent<Outline>();
                ol.effectColor = new Color(0.25f, 0f, 0f, 0.9f);
                ol.effectDistance = new Vector2(1f, -1f);
            }
        }

        private void CreateProgressBar(Transform parent, Vector2 pos, Vector2 size, float ratio, string label, int fontSize)
        {
            var bg = CreateSlicedImg("ProgBg", parent, progressBarBgSprite, pos, size, progressBarBgSprite != null ? Color.white : new Color(0.18f, 0.12f, 0.08f, 0.9f));
            var fillGo = new GameObject("ProgFill");
            fillGo.transform.SetParent(bg.transform, false);
            var frt = fillGo.AddComponent<RectTransform>();
            frt.anchorMin = Vector2.zero;
            frt.anchorMax = new Vector2(Mathf.Clamp01(ratio), 1f);
            frt.offsetMin = new Vector2(1f, 1f);
            frt.offsetMax = new Vector2(-1f, -1f);
            var fImg = fillGo.AddComponent<Image>();
            fImg.sprite = progressBarFillSprite;
            fImg.type = progressBarFillSprite != null ? Image.Type.Sliced : Image.Type.Simple;
            fImg.color = progressBarFillSprite != null ? Color.white : new Color(0.28f, 0.85f, 0.25f, 1f);
            fImg.raycastTarget = false;
            CreateTxt("ProgTxt", bg.transform, label, Vector2.zero, size + new Vector2(0f, 6f), fontSize, Color.white, TextAnchor.MiddleCenter, true);
        }

        private static Button CreateSpriteButton(string name, Transform parent, Sprite sp, Vector2 pos, Vector2 size, Color color)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var img = go.AddComponent<Image>();
            img.sprite = sp;
            img.type = (sp != null && sp.border != Vector4.zero) ? Image.Type.Sliced : Image.Type.Simple;
            img.preserveAspect = (sp != null && sp.border == Vector4.zero);
            img.color = color;
            var btn = go.AddComponent<Button>();
            btn.targetGraphic = img;
            return btn;
        }

        private static Image CreateSlicedImg(string name, Transform parent, Sprite sp, Vector2 pos, Vector2 size, Color color)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var img = go.AddComponent<Image>();
            img.sprite = sp;
            img.type = sp != null ? Image.Type.Sliced : Image.Type.Simple;
            img.color = color;
            img.raycastTarget = false;
            return img;
        }

        private static Image CreateImg(string name, Transform parent, Sprite sp, Vector2 pos, Vector2 size, Color color, bool preserveAspect)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var img = go.AddComponent<Image>();
            img.sprite = sp;
            img.color = color;
            img.preserveAspect = preserveAspect;
            img.raycastTarget = false;
            return img;
        }

        private static Text CreateTxt(string name, Transform parent, string text, Vector2 pos, Vector2 size, int fontSize, Color color, TextAnchor align, bool outline)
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
            t.alignment = align;
            t.color = color;
            t.raycastTarget = false;
            if (outline)
            {
                var o = go.AddComponent<Outline>();
                o.effectColor = Color.black;
                o.effectDistance = new Vector2(1.4f, -1.4f);
            }
            return t;
        }

        private static Color GetElementColor(int element)
        {
            switch (element)
            {
                case 1: return new Color(0.15f, 0.72f, 1f, 1f);
                case 2: return new Color(0.95f, 0.65f, 0.25f, 1f);
                case 3: return new Color(1f, 0.30f, 0.22f, 1f);
                case 4: return new Color(0.95f, 0.85f, 0.15f, 1f);
                case 5: return new Color(0.25f, 0.85f, 0.30f, 1f);
                default: return Color.white;
            }
        }

        // ==================== LEGACY 3-TAB FALLBACK ====================
        private void RefreshLegacyView()
        {
            if (itemButtons == null) return;
            int offset = _pageIndex * 8;
            int total = GetCurrentTabCount();
            if (prevPageButton != null) prevPageButton.gameObject.SetActive(_pageIndex > 0);
            if (nextPageButton != null) nextPageButton.gameObject.SetActive(offset + 8 < total);

            for (int i = 0; i < itemButtons.Length; i++)
            {
                if (itemButtons[i] == null) continue;
                int dataIdx = offset + i;
                bool active = false;
                Sprite icon = null;
                string label = "";

                if (_activeTab == EquipTab.Hero && _lobby.heroCatalog != null && dataIdx < _lobby.heroCatalog.Length)
                {
                    var h = _lobby.heroCatalog[dataIdx];
                    if (h != null) { active = true; icon = h.portraitSprite; label = h.characterName; }
                }
                else if (_activeTab == EquipTab.Bomb && _lobby.bombIcons != null && dataIdx < _lobby.bombIcons.Length)
                {
                    int bId = dataIdx + 1;
                    var bDb = GameDatabaseLoader.GetBombById(bId);
                    active = true; icon = _lobby.bombIcons[dataIdx]; label = bDb != null ? bDb.name : $"Bom {bId}";
                }
                else if (_activeTab == EquipTab.Pet && _lobby.petCatalog != null && dataIdx < _lobby.petCatalog.Length)
                {
                    var p = _lobby.petCatalog[dataIdx];
                    if (p != null) { active = true; icon = p.icon; label = p.petName; }
                }

                itemButtons[i].gameObject.SetActive(active);
                if (itemIcons != null && i < itemIcons.Length && itemIcons[i] != null) { itemIcons[i].sprite = icon; itemIcons[i].preserveAspect = true; }
                if (itemLabels != null && i < itemLabels.Length && itemLabels[i] != null) itemLabels[i].text = label;
            }
        }

        public void OnItemClicked(int slotIdx)
        {
            if (_lobby == null) return;
            int dataIdx = _pageIndex * 8 + slotIdx;
            _lobby.PlayClick();
            if (_activeTab == EquipTab.Hero && _lobby.heroCatalog != null && dataIdx < _lobby.heroCatalog.Length)
            {
                int hid = _lobby.heroCatalog[dataIdx].heroId;
                if (IsHeroOwned(hid)) GameSessionConfig.SelectedHeroId = hid;
            }
            else if (_activeTab == EquipTab.Bomb && _lobby.bombIcons != null && dataIdx < _lobby.bombIcons.Length)
            {
                int bid = dataIdx + 1;
                if (IsBombOwned(bid)) GameSessionConfig.SelectedBombId = bid;
            }
            else if (_activeTab == EquipTab.Pet && _lobby.petCatalog != null && dataIdx < _lobby.petCatalog.Length)
            {
                int pid = _lobby.petCatalog[dataIdx].id;
                if (IsPetOwned(pid)) GameSessionConfig.SelectedPetId = pid;
            }

            _lobby.RefreshAll();
            RefreshView();
        }
    }
}
