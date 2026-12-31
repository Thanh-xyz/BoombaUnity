using System.Collections.Generic;
using BoomBa.Core;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.UI
{
    public class EquipSubPopupsController : MonoBehaviour
    {
        public EquipPanelController equipPanel;

        [Header("1. PopupGadgetAll")]
        public GameObject popupGadgetAll;
        public RectTransform gadgetGridContent;
        public Button gadgetAllCloseBtn;
        public Button gadgetAllBackdropBtn;

        [Header("2. PopupUpgradeAvatar")]
        public GameObject popupUpgradeAvatar;
        public Button avatarCloseBtn;
        public Button avatarBackdropBtn;
        public Image avatarIconImg;
        public Image avatarBorderImg;
        public Text avatarNameTxt;
        public Text avatarCurrLvlTxt;
        public Text avatarNextLvlTxt;
        public Text avatarPriceTxt;
        public Text avatarPercentTxt;
        public Button avatarUpgradeBtn;

        [Header("3. ToolTipInfoSkill")]
        public GameObject tooltipInfoSkill;
        public Button tooltipSkillBackdropBtn;
        public Text tooltipSkillNameTxt;
        public Text tooltipSkillDescTxt;

        [Header("4. ToolTipUpgradePet")]
        public GameObject tooltipUpgradePet;
        public Button tooltipPetBackdropBtn;
        public Image petLv1Icon;
        public Image petLv1Border;
        public Image petLv2Icon;
        public Image petLv2Border;
        public SkeletonGraphic effUppetSpine;
        public SkeletonGraphic levelUpVfxSpine;
        public Image gemMegaIconImg;
        public Text petStarReqTxt;
        public Text petMegaReqTxt;
        public Text petBonusStatTxt;
        public Button petEvolveBtn;

        [Header("Shared Sprites & Textures")]
        public Sprite bgrContent10Sprite;
        public Sprite bgrLabelSprite;
        public Sprite maskRoundSprite;
        public Sprite bgrLvl1Sprite;
        public Sprite shapeLineSprite;
        public Sprite hpIconSprite;
        public Sprite atkIconSprite;
        public Sprite infoSymbolSprite;
        public Sprite focusItem0Sprite;
        public Sprite focusItem2Sprite;
        public Sprite[] rankBorderSprites;
        public Sprite[] avatarBodySprites; // ico_body_*.png
        public Texture2D gameOfflineTexture;

        private int _activeGadgetSlot;
        private int _activeAvatarSkinId;
        private int _activePetId;
        private Sprite _gemMegaSprite;
        private readonly Dictionary<string, Sprite> _avatarBodyLookup = new Dictionary<string, Sprite>(System.StringComparer.OrdinalIgnoreCase);

        private void Awake()
        {
            if (equipPanel == null) equipPanel = GetComponent<EquipPanelController>();
            BuildLookups();
            WireButtons();
            HookEquipPanel();
        }

        private void OnEnable()
        {
            HookEquipPanel();
        }

        private void HookEquipPanel()
        {
            if (equipPanel == null) return;
            equipPanel.OnGadgetSlotRequested = OpenGadgetAll;
            equipPanel.OnAvatarUpgradeRequested = OpenUpgradeAvatar;
            equipPanel.OnSkillInfoRequested = OpenSkillTooltip;
            equipPanel.OnPetStarUpgradeRequested = OpenUpgradePetTooltip;
        }

        private void BuildLookups()
        {
            _avatarBodyLookup.Clear();
            if (avatarBodySprites != null)
            {
                foreach (var sp in avatarBodySprites)
                    if (sp != null) _avatarBodyLookup[sp.name] = sp;
            }
            if (gameOfflineTexture != null && _gemMegaSprite == null)
            {
                try
                {
                    Rect r = new Rect(159f, 264f, 100f, 100f);
                    if (r.x + r.width <= gameOfflineTexture.width && r.y + r.height <= gameOfflineTexture.height)
                        _gemMegaSprite = Sprite.Create(gameOfflineTexture, r, new Vector2(0.5f, 0.5f), 100f);
                }
                catch { }
            }
            if (gemMegaIconImg != null && _gemMegaSprite != null)
            {
                gemMegaIconImg.sprite = _gemMegaSprite;
                gemMegaIconImg.preserveAspect = true;
            }
        }

        private void WireButtons()
        {
            if (gadgetAllCloseBtn != null) gadgetAllCloseBtn.onClick.AddListener(CloseAllSubPopups);
            if (gadgetAllBackdropBtn != null) gadgetAllBackdropBtn.onClick.AddListener(CloseAllSubPopups);
            if (avatarCloseBtn != null) avatarCloseBtn.onClick.AddListener(CloseAllSubPopups);
            if (avatarBackdropBtn != null) avatarBackdropBtn.onClick.AddListener(CloseAllSubPopups);
            if (tooltipSkillBackdropBtn != null) tooltipSkillBackdropBtn.onClick.AddListener(CloseAllSubPopups);
            if (tooltipPetBackdropBtn != null) tooltipPetBackdropBtn.onClick.AddListener(CloseAllSubPopups);

            if (avatarUpgradeBtn != null) avatarUpgradeBtn.onClick.AddListener(OnUpgradeAvatarConfirmed);
            if (petEvolveBtn != null) petEvolveBtn.onClick.AddListener(OnEvolvePetConfirmed);
        }

        public void CloseAllSubPopups()
        {
            equipPanel?.Lobby?.PlayClick();
            if (popupGadgetAll != null) popupGadgetAll.SetActive(false);
            if (popupUpgradeAvatar != null) popupUpgradeAvatar.SetActive(false);
            if (tooltipInfoSkill != null) tooltipInfoSkill.SetActive(false);
            if (tooltipUpgradePet != null) tooltipUpgradePet.SetActive(false);
        }

        // ==================== 1. PopupGadgetAll ====================
        public void OpenGadgetAll(int slotIndex)
        {
            _activeGadgetSlot = slotIndex;
            CloseAllSubPopups();
            if (popupGadgetAll == null || gadgetGridContent == null) return;
            popupGadgetAll.SetActive(true);
            popupGadgetAll.transform.SetAsLastSibling();

            for (int i = gadgetGridContent.childCount - 1; i >= 0; i--)
                Destroy(gadgetGridContent.GetChild(i).gameObject);

            var allGadgets = GadgetManager.GetAllGadgets();
            int currentSlotGadget = GadgetManager.GetEquippedGadgetId(slotIndex);

            // Track which gadgets are equipped in any slot
            var equippedSet = new HashSet<int>();
            for (int s = 0; s < 6; s++)
            {
                int eid = GadgetManager.GetEquippedGadgetId(s);
                if (eid > 0) equippedSet.Add(eid);
            }

            foreach (var g in allGadgets)
            {
                int gid = g.id;
                int gLv = GadgetManager.GetGadgetLevel(gid);
                bool isCurrent = (gid == currentSlotGadget);
                bool isUsedAnywhere = equippedSet.Contains(gid);

                var itemGo = new GameObject($"GadgetItem_{gid}");
                itemGo.transform.SetParent(gadgetGridContent, false);
                var bg = itemGo.AddComponent<Image>();
                bg.sprite = bgrContent10Sprite;
                bg.type = Image.Type.Sliced;
                bg.color = Color.white;
                var btn = itemGo.AddComponent<Button>();
                btn.targetGraphic = bg;
                btn.onClick.AddListener(() =>
                {
                    equipPanel?.Lobby?.PlayClick();
                    GadgetManager.EquipGadget(_activeGadgetSlot, gid);
                    equipPanel?.Lobby?.RefreshAll();
                    equipPanel?.RefreshView();
                    CloseAllSubPopups();
                });

                // ItemUI (90x90 left)
                Sprite gIcon = (equipPanel != null && equipPanel.gadgetIconSprites != null && gid - 1 >= 0 && gid - 1 < equipPanel.gadgetIconSprites.Length)
                    ? equipPanel.gadgetIconSprites[gid - 1] : atkIconSprite;
                Sprite border = (rankBorderSprites != null && rankBorderSprites.Length > 0)
                    ? rankBorderSprites[Mathf.Clamp(g.rank - 1, 0, rankBorderSprites.Length - 1)] : null;

                var iconRoot = CreateImg("ItemUI", itemGo.transform, maskRoundSprite, new Vector2(-95f, 0f), new Vector2(90f, 90f), Color.white, true);
                CreateImg("GadgetIcon", iconRoot.transform, gIcon, Vector2.zero, new Vector2(72f, 72f), Color.white, true);
                if (border != null) CreateImg("Border", iconRoot.transform, border, Vector2.zero, new Vector2(92f, 92f), Color.white, true);
                var lvBadge = CreateImg("Level", iconRoot.transform, bgrLvl1Sprite, new Vector2(32f, -30f), new Vector2(44f, 43f), Color.white, true);
                CreateTxt("LvTxt", lvBadge.transform, gLv.ToString(), Vector2.zero, new Vector2(34f, 24f), 19, Color.white, TextAnchor.MiddleCenter, true);

                // Info right
                CreateTxt("Name", itemGo.transform, g.name, new Vector2(46f, 44f), new Vector2(180f, 28f), 18, new Color(0.412f, 0.302f, 0.184f, 1f), TextAnchor.MiddleLeft, false);
                CreateImg("line", itemGo.transform, shapeLineSprite, new Vector2(46f, 24f), new Vector2(176f, 2f), new Color(0.55f, 0.45f, 0.35f, 0.7f), false);

                var hpBar = CreateSliced("Hp", itemGo.transform, bgrLabelSprite, new Vector2(28f, -2f), new Vector2(138f, 28f), Color.white);
                CreateImg("HpIco", hpBar.transform, hpIconSprite, new Vector2(-60f, 0f), new Vector2(34f, 34f), Color.white, true);
                CreateTxt("HpVal", hpBar.transform, g.GetHp(gLv).ToString(), new Vector2(10f, 0f), new Vector2(92f, 24f), 17, Color.white, TextAnchor.MiddleCenter, true);

                var atkBar = CreateSliced("Atk", itemGo.transform, bgrLabelSprite, new Vector2(28f, -38f), new Vector2(138f, 28f), Color.white);
                CreateImg("AtkIco", atkBar.transform, atkIconSprite, new Vector2(-60f, 0f), new Vector2(34f, 34f), Color.white, true);
                CreateTxt("AtkVal", atkBar.transform, g.GetAtk(gLv).ToString(), new Vector2(10f, 0f), new Vector2(92f, 24f), 17, Color.white, TextAnchor.MiddleCenter, true);

                // Info button
                var infoGo = new GameObject("Info");
                infoGo.transform.SetParent(itemGo.transform, false);
                var irt = infoGo.AddComponent<RectTransform>();
                irt.anchoredPosition = new Vector2(124f, -20f);
                irt.sizeDelta = new Vector2(34f, 34f);
                var iImg = infoGo.AddComponent<Image>();
                iImg.sprite = infoSymbolSprite;
                iImg.preserveAspect = true;
                var iBtn = infoGo.AddComponent<Button>();
                iBtn.targetGraphic = iImg;
                string gName = g.name;
                string gDesc = $"Phụ kiện {g.name} (Bậc {g.rank}, Cấp {gLv})\n+{g.GetHp(gLv)} HP, +{g.GetAtk(gLv)} ATK";
                iBtn.onClick.AddListener(() => OpenSkillTooltip(gName, gDesc, gIcon));

                if (isCurrent && focusItem0Sprite != null)
                    CreateSliced("Focus", itemGo.transform, focusItem0Sprite, Vector2.zero, new Vector2(304f, 144f), Color.white);
                if (isUsedAnywhere && focusItem2Sprite != null)
                    CreateImg("Used", itemGo.transform, focusItem2Sprite, new Vector2(108f, 48f), new Vector2(84f, 42f), Color.white, true);
            }
        }

        // ==================== 2. PopupUpgradeAvatar ====================
        public void OpenUpgradeAvatar(int skinId)
        {
            _activeAvatarSkinId = skinId;
            CloseAllSubPopups();
            if (popupUpgradeAvatar == null) return;
            popupUpgradeAvatar.SetActive(true);
            popupUpgradeAvatar.transform.SetAsLastSibling();
            RefreshUpgradeAvatarView();
        }

        public const int MaxSkinLevel = CosmeticBonusManager.MaxCosmeticLevel;

        private SetAvatarEntry FindAvatarEntry(int skinId)
        {
            var skins = CosmeticBonusManager.GetAllSkins();
            for (int i = 0; i < skins.Count; i++)
                if (skins[i].id == skinId) return skins[i];
            return skins.Count > 0 ? skins[0] : null;
        }

        private void RefreshUpgradeAvatarView()
        {
            var entry = FindAvatarEntry(_activeAvatarSkinId);
            if (entry == null) return;

            int lv = CosmeticBonusManager.GetCosmeticLevel(entry.id);
            bool isMax = lv >= MaxSkinLevel;
            int rank = Mathf.Clamp(entry.rank > 0 ? entry.rank : 1, 1, 5);
            int fragCost = CosmeticBonusManager.GetCosmeticUpgradeFragmentCost(rank, lv);
            int fragHave = CosmeticBonusManager.GetCosmeticFragments(entry.id);
            int pct = 100; // Matches BombConstant.PercentAvatarUpLevel (100%)

            if (avatarNameTxt != null) avatarNameTxt.text = entry.name;
            if (avatarCurrLvlTxt != null) avatarCurrLvlTxt.text = lv.ToString();
            if (avatarNextLvlTxt != null) avatarNextLvlTxt.text = isMax ? "MAX" : (lv + 1).ToString();
            if (avatarPriceTxt != null) avatarPriceTxt.text = isMax ? "MAX" : $"{fragHave}/{fragCost} Mảnh";
            if (avatarPercentTxt != null) avatarPercentTxt.text = $"{pct} %";

            if (avatarIconImg != null)
            {
                Sprite bodySp = null;
                if (_avatarBodyLookup.TryGetValue($"ico_body_{entry.id}", out var s1)) bodySp = s1;
                else if (_avatarBodyLookup.TryGetValue($"ico_body_{entry.imageId}", out var s2)) bodySp = s2;
                else if (avatarBodySprites != null && avatarBodySprites.Length > 0) bodySp = avatarBodySprites[Mathf.Abs(entry.id - 1) % avatarBodySprites.Length];
                avatarIconImg.sprite = bodySp;
                avatarIconImg.preserveAspect = true;
            }
            if (avatarBorderImg != null && rankBorderSprites != null && rankBorderSprites.Length > 0)
                avatarBorderImg.sprite = rankBorderSprites[Mathf.Clamp((lv - 1) % rankBorderSprites.Length, 0, rankBorderSprites.Length - 1)];
        }

        private void OnUpgradeAvatarConfirmed()
        {
            var entry = FindAvatarEntry(_activeAvatarSkinId);
            if (entry == null) return;
            int rank = Mathf.Clamp(entry.rank > 0 ? entry.rank : 1, 1, 5);
            if (CosmeticBonusManager.TryUpgradeCosmeticWithFragments(entry.id, rank, out int newLv, out _))
            {
                equipPanel?.Lobby?.PlayClick();
                EquipPanelController.SetSkinLevel(entry.id, newLv);
                RefreshUpgradeAvatarView();
                equipPanel?.Lobby?.RefreshAll();
                equipPanel?.RefreshView();
            }
        }

        // ==================== 3. ToolTipInfoSkill ====================
        public void OpenSkillTooltip(string title, string desc, Sprite icon)
        {
            CloseAllSubPopups();
            if (tooltipInfoSkill == null) return;
            tooltipInfoSkill.SetActive(true);
            tooltipInfoSkill.transform.SetAsLastSibling();
            if (tooltipSkillNameTxt != null) tooltipSkillNameTxt.text = string.IsNullOrEmpty(title) ? "Thông tin kỹ năng" : title;
            if (tooltipSkillDescTxt != null) tooltipSkillDescTxt.text = string.IsNullOrEmpty(desc) ? "Kỹ năng đặc trưng của nhân vật." : desc;
        }

        // ==================== 4. ToolTipUpgradePet ====================
        public void OpenUpgradePetTooltip(int petId)
        {
            _activePetId = petId;
            CloseAllSubPopups();
            if (tooltipUpgradePet == null) return;
            tooltipUpgradePet.SetActive(true);
            tooltipUpgradePet.transform.SetAsLastSibling();
            if (gemMegaIconImg != null && _gemMegaSprite == null) BuildLookups();
            RefreshUpgradePetView();
        }

        private void RefreshUpgradePetView()
        {
            int star = EquipPanelController.GetPetStar(_activePetId);
            var petDb = BoomBa.Data.HeroDatabaseLoader.GetPetById(_activePetId);
            bool hasEvolution = petDb != null && petDb.evolutionAvatar != null && petDb.evolutionAvatar.Length > 0;
            bool isEvolved = EquipPanelController.IsPetEvolved(_activePetId);
            bool canEvolve = star >= 5 && hasEvolution && !isEvolved;

            Sprite petIcon = null;
            if (equipPanel?.Lobby?.petCatalog != null)
            {
                foreach (var p in equipPanel.Lobby.petCatalog)
                    if (p != null && p.id == _activePetId) { petIcon = p.icon; break; }
            }

            Sprite evolvedIcon = petIcon;
            if (hasEvolution && equipPanel?.fullRoster != null)
            {
                var evoSp = equipPanel.fullRoster.GetPetIcon(petDb.evolutionAvatar[0]);
                if (evoSp != null) evolvedIcon = evoSp;
            }

            if (petLv1Icon != null) { petLv1Icon.sprite = petIcon; petLv1Icon.preserveAspect = true; }
            if (petLv2Icon != null) { petLv2Icon.sprite = evolvedIcon; petLv2Icon.preserveAspect = true; }
            if (petLv1Border != null && rankBorderSprites != null && rankBorderSprites.Length > 0)
                petLv1Border.sprite = rankBorderSprites[Mathf.Clamp(star - 1, 0, rankBorderSprites.Length - 1)];
            if (petLv2Border != null && rankBorderSprites != null && rankBorderSprites.Length > 0)
                petLv2Border.sprite = rankBorderSprites[Mathf.Clamp(star - 1, 0, rankBorderSprites.Length - 1)];

            if (star < 5)
            {
                int fragments = EquipPanelController.GetPetFragments(_activePetId);
                int required = EquipPanelController.GetRequiredFragmentsForNextStar(star);
                if (petStarReqTxt != null) petStarReqTxt.text = $"Nâng Sao: {fragments} / {required} Mảnh Pet";
                if (petMegaReqTxt != null) petMegaReqTxt.text = string.Empty;
                if (petBonusStatTxt != null) petBonusStatTxt.text = $"{star}★ → {star + 1}★";
                if (petEvolveBtn != null) petEvolveBtn.interactable = fragments >= required;
            }
            else if (canEvolve)
            {
                int ownedOmega = PlayerPrefs.GetInt("BoomBa_ConsumeQty_28", 0);
                if (petStarReqTxt != null) petStarReqTxt.text = "Tiến Hóa";
                if (petMegaReqTxt != null) petMegaReqTxt.text = $"Đá Omega: {ownedOmega} / 200";
                if (petBonusStatTxt != null) petBonusStatTxt.text = "Tiến hóa thú cưng";
                if (petEvolveBtn != null) petEvolveBtn.interactable = ownedOmega >= 200;
            }
            else
            {
                if (petStarReqTxt != null) petStarReqTxt.text = "Đã đạt cấp tối đa";
                if (petMegaReqTxt != null) petMegaReqTxt.text = string.Empty;
                if (petBonusStatTxt != null) petBonusStatTxt.text = string.Empty;
                if (petEvolveBtn != null) petEvolveBtn.interactable = false;
            }

            PlaySpineAnim(effUppetSpine, "Idle", true);
            if (levelUpVfxSpine != null) levelUpVfxSpine.gameObject.SetActive(false);
        }

        private void OnEvolvePetConfirmed()
        {
            equipPanel?.Lobby?.PlayClick();
            if (EquipPanelController.GetPetStar(_activePetId) < 5)
            {
                if (!EquipPanelController.TryUpgradePetStar(_activePetId)) return;
            }
            else if (!TryEvolvePet(_activePetId)) return;

            RefreshUpgradePetView();
            if (levelUpVfxSpine != null)
            {
                levelUpVfxSpine.gameObject.SetActive(true);
                PlaySpineAnim(levelUpVfxSpine, null, false);
            }
            equipPanel?.Lobby?.RefreshAll();
            equipPanel?.RefreshView();
        }

        public static bool TryEvolvePet(int petId)
        {
            if (EquipPanelController.GetPetStar(petId) < 5 || EquipPanelController.IsPetEvolved(petId)) return false;
            var petDb = BoomBa.Data.HeroDatabaseLoader.GetPetById(petId);
            if (petDb == null || petDb.evolutionAvatar == null || petDb.evolutionAvatar.Length == 0) return false;
            int ownedOmega = PlayerPrefs.GetInt("BoomBa_ConsumeQty_28", 0);
            if (ownedOmega < 200) return false;
            PlayerPrefs.SetInt("BoomBa_ConsumeQty_28", ownedOmega - 200);
            EquipPanelController.SetPetEvolved(petId, true);
            PlayerPrefs.Save();
            return true;
        }

        private static void PlaySpineAnim(SkeletonGraphic sg, string preferred, bool loop)
        {
            if (sg == null || sg.skeletonDataAsset == null) return;
            if (sg.Skeleton == null) sg.Initialize(true);
            if (sg.AnimationState == null || sg.SkeletonData == null) return;
            var anim = (!string.IsNullOrEmpty(preferred) ? sg.SkeletonData.FindAnimation(preferred) : null)
                       ?? (sg.SkeletonData.Animations.Count > 0 ? sg.SkeletonData.Animations.Items[0] : null);
            if (anim != null) sg.AnimationState.SetAnimation(0, anim, loop);
        }

        // ==================== UI HELPERS ====================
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
    }
}
