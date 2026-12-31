using System;
using BoomBa.Core;
using BoomBa.Data;
using Spine.Unity;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace BoomBa.UI
{
    public class LobbySceneController : MonoBehaviour
    {
        [Header("Audio")]
        public AudioClip bgmClip;
        public AudioClip bgmClipAlt;
        public AudioClip clickClip;
        private AudioSource _bgmSource;
        private AudioSource _sfxSource;

        [Header("Catalogs")]
        public CharacterData[] heroCatalog;       // Hero 1..6
        public PetData[] petCatalog;              // Pet 1..6
        public SkeletonDataAsset[] bombSkeletons; // Boom 1..8
        public Sprite[] bombIcons;                // ico_bomb_1..8

        [Header("Top Info UI")]
        public Text playerNameText;
        public Text playerStatsText;
        public Text selectedSummaryText;

        [Header("Spine Preview Anchors (World Space)")]
        public SkeletonAnimation heroPreviewSpine;
        public SkeletonAnimation petPreviewSpine;
        public SkeletonAnimation bombPreviewSpine;

        [Header("Main Buttons & Sub-Panels")]
        public Button equipButton;
        public Button upgradeButton;
        public Button dailyRewardButton;
        public Button campaignButton;
        public Button luckyBoxButton;
        public Button luckySpinButton;
        public Button gadgetButton;
        public Button petFoodButton;
        public Button vipButton;
        public Button missionButton;
        public GameObject missionRedDot;
        public Button craftButton;
        public Button slotMachineButton;
        public Button shopButton;
        public Button cosmeticButton;
        public Button worldBossButton;
        public Button mailButton;
        public GameObject mailRedDot;
        public Button clanButton;
        public Button chatDockButton;
        public Button friendsButton;
        public Button profileAvatarButton;
        public Sprite[] userAvatarSprites;
        public Button eventButton;
        public GameObject eventRedDot;
        public Button firstRechargeButton;
        public Button quickMenuButton;
        public Button settingsButton;
        public Image rankBadgeImage;
        public Sprite[] rankBadgeSprites;
        public Button mapSelectButton;
        public Button enterBattleButton;
        public Button backToLoginButton;
        public Button musicToggleButton;
        public Button sfxToggleButton;
        public EquipPanelController equipPanel;
        public UpgradePanelController upgradePanel;
        public DailyRewardPanelController dailyRewardPanel;
        public CampaignPanelController campaignPanel;
        public LuckyBoxPanelController luckyBoxPanel;
        public LuckySpinPanelController luckySpinPanel;
        public GadgetPanelController gadgetPanel;
        public PetFoodPanelController petFoodPanel;
        public VipBenefitPanelController vipPanel;
        public MissionPanelController missionPanel;
        public CraftPanelController craftPanel;
        public SlotMachinePanelController slotMachinePanel;
        public ShopAndSellPanelController shopPanel;
        public SkinSymbolStonePanelController cosmeticPanel;
        public WorldBossPanelController worldBossPanel;
        public MailPanelController mailPanel;
        public SettingsPopupController settingsPanel;
        public MapSelectPanelController mapSelectPanel;
        public RankTopPanelController rankTopPanel;
        public RoomTeamPanelController roomTeamPanel;
        public ArenaPanelController arenaPanel;
        public GiftRankAndRankUpController giftRankController;
        public ClanPanelController clanPanel;
        public WarClanMapController warClanMapPanel;
        public ChatPopupController chatPopup;
        public FriendsAndMarryController friendsPanel;
        public PlayerProfileController profilePanel;
        public EventPopupController eventPanel;
        public FirstRechargePopupController firstRechargePanel;
        public QuickMenuPopupController quickMenuPanel;

        [Header("UI_01 Exact Hinh_1 Layout")]
        public GameObject hinh1HomeGroup;
        public GameObject previewPedestalGo;
        public Image avatarPortraitImage;
        public Text topLevelText;
        public Text topExpText;
        public Image topExpFillImage;
        public Text topTrophyText;
        public Text topEnergyText;
        public Text topGoldText;
        public Text topGemText;
        public Button onlineRewardButton;
        public Text onlineTimerText;
        public Button rankTopButton;
        public Button menuToggleButton;
        public GameObject extraMenuDrawer;

        [Header("LOBBY_FIX_01 Extra Drawer Buttons")]
        public Button drawerMailButton;
        public Button drawerSlotMachineButton;

        private void Awake()
        {
            Time.timeScale = 1f;
            _bgmSource = gameObject.AddComponent<AudioSource>();
            _bgmSource.loop = true;
            _bgmSource.volume = 0.35f;
            _sfxSource = gameObject.AddComponent<AudioSource>();
            _sfxSource.volume = 0.85f;
        }

        private void Start()
        {
            AudioClip chosenBgm = (bgmClipAlt != null && UnityEngine.Random.value > 0.5f) ? bgmClipAlt : bgmClip;
            if (chosenBgm != null)
            {
                _bgmSource.clip = chosenBgm;
                _bgmSource.mute = PlayerPrefs.GetInt("Music", 1) == 0;
                _bgmSource.Play();
            }

            if (equipButton != null)
                equipButton.onClick.AddListener(OpenEquipPanel);
            if (upgradeButton != null)
                upgradeButton.onClick.AddListener(OpenUpgradePanel);
            if (dailyRewardButton != null)
                dailyRewardButton.onClick.AddListener(OpenDailyRewardPanel);
            if (campaignButton != null)
                campaignButton.onClick.AddListener(OpenCampaignPanel);
            if (luckyBoxButton != null)
                luckyBoxButton.onClick.AddListener(OpenLuckyBoxPanel);
            if (luckySpinButton != null)
                luckySpinButton.onClick.AddListener(OpenLuckySpinPanel);
            if (gadgetButton != null)
                gadgetButton.onClick.AddListener(OpenGadgetPanel);
            if (petFoodButton != null)
                petFoodButton.onClick.AddListener(OpenPetFoodPanel);
            if (vipButton != null)
                vipButton.onClick.AddListener(OpenVipPanel);
            if (missionButton != null)
                missionButton.onClick.AddListener(OpenMissionPanel);
            if (craftButton != null)
                craftButton.onClick.AddListener(OpenCraftPanel);
            if (slotMachineButton != null)
                slotMachineButton.onClick.AddListener(() =>
                {
                    if (eventPanel != null) OpenEventPanel();
                    else OpenSlotMachinePanel();
                });
            if (shopButton != null)
                shopButton.onClick.AddListener(OpenShopPanel);
            if (cosmeticButton != null)
                cosmeticButton.onClick.AddListener(OpenCosmeticPanel);
            if (worldBossButton != null)
                worldBossButton.onClick.AddListener(OpenWorldBossPanel);
            if (mailButton != null)
                mailButton.onClick.AddListener(() =>
                {
                    if (clanPanel != null) OpenClanPanel();
                    else OpenMailPanel();
                });
            if (drawerMailButton != null)
                drawerMailButton.onClick.AddListener(OpenMailPanel);
            if (drawerSlotMachineButton != null)
                drawerSlotMachineButton.onClick.AddListener(OpenSlotMachinePanel);
            if (clanButton != null)
                clanButton.onClick.AddListener(OpenClanPanel);
            if (chatDockButton != null)
                chatDockButton.onClick.AddListener(OpenChatPopup);
            if (friendsButton != null)
                friendsButton.onClick.AddListener(OpenFriendsPanel);
            if (profileAvatarButton != null)
                profileAvatarButton.onClick.AddListener(OpenMyProfile);

            EnsureLevelModeLobbyButton();
            if (eventButton != null)
                eventButton.onClick.AddListener(OpenEventPanel);
            if (firstRechargeButton != null)
                firstRechargeButton.onClick.AddListener(OpenFirstRechargePanel);
            if (quickMenuButton != null)
                quickMenuButton.onClick.AddListener(OpenQuickMenuPanel);
            if (settingsButton != null)
                settingsButton.onClick.AddListener(OpenSettingsPanel);
            if (mapSelectButton != null)
                mapSelectButton.onClick.AddListener(() =>
                {
                    if (roomTeamPanel != null) OpenRoomTeamPanel(false);
                    else OpenMapSelectPanel();
                });
            if (enterBattleButton != null)
                enterBattleButton.onClick.AddListener(() =>
                {
                    if (roomTeamPanel != null) OpenRoomTeamPanel(true);
                    else { GameSessionConfig.SelectedCampaignStageId = 0; EnterBattle(); }
                });
            if (musicToggleButton != null)
                musicToggleButton.onClick.AddListener(ToggleMusic);
            if (sfxToggleButton != null)
                sfxToggleButton.onClick.AddListener(ToggleSfx);
            if (backToLoginButton != null)
                backToLoginButton.onClick.AddListener(() =>
                {
                    PlayClick();
                    SceneLoadingOverlay.LoadScene(GameSessionConfig.LoginSceneName);
                });
            if (onlineRewardButton != null)
                onlineRewardButton.onClick.AddListener(ClaimOnlineReward);
            if (rankTopButton != null)
                rankTopButton.onClick.AddListener(OpenRankTopPanel);
            if (menuToggleButton != null)
                menuToggleButton.onClick.AddListener(ToggleExtraMenu);

            if (equipPanel != null) equipPanel.Initialize(this);
            if (upgradePanel != null) upgradePanel.Initialize(this);
            if (dailyRewardPanel != null) dailyRewardPanel.Initialize(this);
            if (campaignPanel != null) campaignPanel.Initialize(this);
            if (luckyBoxPanel != null) luckyBoxPanel.Initialize(this);
            if (luckySpinPanel != null) luckySpinPanel.Initialize(this);
            if (gadgetPanel != null) gadgetPanel.Initialize(this);
            if (petFoodPanel != null) petFoodPanel.Initialize(this);
            if (vipPanel != null) vipPanel.Initialize(this);
            if (missionPanel != null) missionPanel.Initialize(this);
            if (craftPanel != null) craftPanel.Initialize(this);
            if (slotMachinePanel != null) slotMachinePanel.Initialize(this);
            if (shopPanel != null) shopPanel.Initialize(this);
            if (cosmeticPanel != null) cosmeticPanel.Initialize(this);
            if (worldBossPanel != null) worldBossPanel.Initialize(this);
            if (mailPanel != null) mailPanel.Initialize(this);
            if (settingsPanel != null) settingsPanel.Initialize(this);
            if (mapSelectPanel != null) mapSelectPanel.Initialize(this);
            if (rankTopPanel != null) rankTopPanel.Initialize(this);
            if (roomTeamPanel != null) roomTeamPanel.Initialize(this);
            if (arenaPanel != null) arenaPanel.Initialize(this);
            if (giftRankController != null) giftRankController.Initialize(this);
            if (clanPanel != null) clanPanel.Initialize(this);
            if (warClanMapPanel != null) warClanMapPanel.Initialize(this);
            if (chatPopup != null) chatPopup.Initialize(this);
            if (friendsPanel != null) friendsPanel.Initialize(this);
            if (profilePanel != null) profilePanel.Initialize(this);
            if (eventPanel != null) eventPanel.Initialize(this);
            if (firstRechargePanel != null) firstRechargePanel.Initialize(this);
            if (quickMenuPanel != null) quickMenuPanel.Initialize(this);

            CloseAllSubPanels();
            RefreshAudioButtons();
            RefreshAll();

            if (GameSessionConfig.ReturnToArenaOnLobbyLoad)
            {
                GameSessionConfig.ReturnToArenaOnLobbyLoad = false;
                OpenArenaPanel();
            }

            if (RankSystem.PendingRankUpId > 0 && giftRankController != null)
            {
                int upId = RankSystem.PendingRankUpId;
                RankSystem.PendingRankUpId = 0;
                giftRankController.ShowRankUp(upId);
            }
        }

        public void SetMainMenuVisible(bool visible)
        {
            if (hinh1HomeGroup != null)
            {
                hinh1HomeGroup.SetActive(visible);
                if (extraMenuDrawer != null) extraMenuDrawer.SetActive(false);
                SetBottomPrimaryButtonsActive(visible);
                return;
            }
            if (equipButton != null) equipButton.gameObject.SetActive(visible);
            if (upgradeButton != null) upgradeButton.gameObject.SetActive(visible);
            if (mapSelectButton != null) mapSelectButton.gameObject.SetActive(visible);
            if (campaignButton != null) campaignButton.gameObject.SetActive(visible);
            if (enterBattleButton != null) enterBattleButton.gameObject.SetActive(visible);
        }

        public void SetPreviewVisible(bool visible)
        {
            if (previewPedestalGo != null) previewPedestalGo.SetActive(visible);
            if (heroPreviewSpine != null) heroPreviewSpine.gameObject.SetActive(visible);
            if (petPreviewSpine != null) petPreviewSpine.gameObject.SetActive(visible);
            if (bombPreviewSpine != null) bombPreviewSpine.gameObject.SetActive(visible);
        }

        public void ToggleExtraMenu()
        {
            PlayClick();
            if (extraMenuDrawer != null)
            {
                bool showSubMenu = !extraMenuDrawer.activeSelf;
                extraMenuDrawer.SetActive(showSubMenu);
                SetBottomPrimaryButtonsActive(!showSubMenu);
                if (menuToggleButton != null) menuToggleButton.transform.SetAsLastSibling();
            }
        }

        private void SetBottomPrimaryButtonsActive(bool active)
        {
            if (hinh1HomeGroup == null) return;
            string[] primaryNames = { "ChestIconBtn", "SpinIconBtn", "BagIconBtn", "UpgradeIconBtn", "SlotMachineIconBtn" };
            for (int i = 0; i < primaryNames.Length; i++)
            {
                var tr = hinh1HomeGroup.transform.Find(primaryNames[i]);
                if (tr != null) tr.gameObject.SetActive(active);
            }
        }

        public void ClaimOnlineReward()
        {
            PlayClick();
            if (!CanClaimOnlineReward())
            {
                if (onlineTimerText != null)
                    onlineTimerText.text = $"Còn {GetOnlineRewardCooldownSeconds()} giây";
                return;
            }

            long nextUtc = DateTimeOffset.UtcNow.ToUnixTimeSeconds() + 300;
            PlayerPrefs.SetString("BoomBa_OnlineRewardNextUtc", nextUtc.ToString());
            PlayerPrefs.Save();
            PlayerEconomy.AddGold(2000);
            PlayerEconomy.AddGem(10);
            if (onlineTimerText != null) onlineTimerText.text = "+2kG +10G!";
            RefreshAll();
        }

        public static bool CanClaimOnlineReward()
        {
            long nextUtc = 0;
            long.TryParse(PlayerPrefs.GetString("BoomBa_OnlineRewardNextUtc", "0"), out nextUtc);
            return DateTimeOffset.UtcNow.ToUnixTimeSeconds() >= nextUtc;
        }

        public static int GetOnlineRewardCooldownSeconds()
        {
            long nextUtc = 0;
            long.TryParse(PlayerPrefs.GetString("BoomBa_OnlineRewardNextUtc", "0"), out nextUtc);
            long remaining = nextUtc - DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            return remaining > 0 ? (int)Math.Min(remaining, int.MaxValue) : 0;
        }

        public void CloseAllSubPanels()
        {
            if (equipPanel != null) equipPanel.gameObject.SetActive(false);
            if (upgradePanel != null) upgradePanel.gameObject.SetActive(false);
            if (dailyRewardPanel != null) dailyRewardPanel.gameObject.SetActive(false);
            if (campaignPanel != null) campaignPanel.gameObject.SetActive(false);
            if (luckyBoxPanel != null) luckyBoxPanel.gameObject.SetActive(false);
            if (luckySpinPanel != null) luckySpinPanel.gameObject.SetActive(false);
            if (gadgetPanel != null) gadgetPanel.gameObject.SetActive(false);
            if (petFoodPanel != null) petFoodPanel.gameObject.SetActive(false);
            if (vipPanel != null) vipPanel.gameObject.SetActive(false);
            if (missionPanel != null) missionPanel.gameObject.SetActive(false);
            if (craftPanel != null) craftPanel.gameObject.SetActive(false);
            if (slotMachinePanel != null) slotMachinePanel.gameObject.SetActive(false);
            if (shopPanel != null) shopPanel.gameObject.SetActive(false);
            if (cosmeticPanel != null) cosmeticPanel.gameObject.SetActive(false);
            if (worldBossPanel != null) worldBossPanel.gameObject.SetActive(false);
            if (mailPanel != null) mailPanel.gameObject.SetActive(false);
            if (settingsPanel != null) settingsPanel.gameObject.SetActive(false);
            if (mapSelectPanel != null) mapSelectPanel.gameObject.SetActive(false);
            if (rankTopPanel != null) rankTopPanel.gameObject.SetActive(false);
            if (roomTeamPanel != null) roomTeamPanel.gameObject.SetActive(false);
            if (arenaPanel != null) arenaPanel.gameObject.SetActive(false);
            if (clanPanel != null) clanPanel.gameObject.SetActive(false);
            if (warClanMapPanel != null) warClanMapPanel.gameObject.SetActive(false);
            if (chatPopup != null) chatPopup.gameObject.SetActive(false);
            if (friendsPanel != null) friendsPanel.gameObject.SetActive(false);
            if (profilePanel != null) profilePanel.gameObject.SetActive(false);
            if (eventPanel != null) eventPanel.gameObject.SetActive(false);
            if (firstRechargePanel != null) firstRechargePanel.gameObject.SetActive(false);
            if (quickMenuPanel != null) quickMenuPanel.gameObject.SetActive(false);
            if (_levelModePanel != null) _levelModePanel.gameObject.SetActive(false);
            if (extraMenuDrawer != null) extraMenuDrawer.SetActive(false);
            var actCtrl = FindFirstObjectByType<ExplorationActivitiesController>(FindObjectsInactive.Include);
            if (actCtrl != null)
            {
                if (actCtrl.activityHubRoot != null) actCtrl.activityHubRoot.SetActive(false);
                if (actCtrl.popupHunting != null) actCtrl.popupHunting.SetActive(false);
                if (actCtrl.popupMaterialAction != null) actCtrl.popupMaterialAction.SetActive(false);
                if (actCtrl.popupSysTable != null) actCtrl.popupSysTable.SetActive(false);
            }
            SetMainMenuVisible(true);
            if (hinh1HomeGroup != null) SetPreviewVisible(false);
        }

        public void OpenEventPanel()
        {
            PlayClick();
            CloseAllSubPanels();
            if (eventPanel != null)
            {
                SetMainMenuVisible(false);
                eventPanel.gameObject.SetActive(true);
                eventPanel.RefreshView();
            }
        }

        public void OpenFirstRechargePanel()
        {
            PlayClick();
            CloseAllSubPanels();
            if (firstRechargePanel != null)
            {
                SetMainMenuVisible(false);
                firstRechargePanel.gameObject.SetActive(true);
                firstRechargePanel.RefreshView();
            }
        }

        public void OpenQuickMenuPanel()
        {
            PlayClick();
            CloseAllSubPanels();
            if (quickMenuPanel != null)
            {
                SetMainMenuVisible(false);
                quickMenuPanel.gameObject.SetActive(true);
                quickMenuPanel.RefreshView();
            }
        }

        public void OpenChatPopup()
        {
            PlayClick();
            CloseAllSubPanels();
            if (chatPopup != null)
            {
                SetMainMenuVisible(false);
                chatPopup.gameObject.SetActive(true);
                chatPopup.RefreshView();
            }
        }

        public void OpenFriendsPanel()
        {
            PlayClick();
            CloseAllSubPanels();
            if (friendsPanel != null)
            {
                SetMainMenuVisible(false);
                friendsPanel.gameObject.SetActive(true);
                friendsPanel.RefreshView();
            }
        }

        public void OpenMyProfile()
        {
            PlayClick();
            CloseAllSubPanels();
            if (profilePanel != null)
            {
                SetMainMenuVisible(false);
                profilePanel.OpenMyProfile();
            }
        }

        public void OpenClanPanel()
        {
            PlayClick();
            CloseAllSubPanels();
            if (clanPanel != null)
            {
                SetMainMenuVisible(false);
                clanPanel.gameObject.SetActive(true);
                clanPanel.RefreshView();
            }
        }

        public void OpenWarClanMap()
        {
            PlayClick();
            CloseAllSubPanels();
            if (warClanMapPanel != null)
            {
                SetMainMenuVisible(false);
                warClanMapPanel.gameObject.SetActive(true);
                warClanMapPanel.RefreshView();
            }
        }

        public void OpenRoomTeamPanel(bool isPractice)
        {
            PlayClick();
            CloseAllSubPanels();
            if (roomTeamPanel != null)
            {
                SetMainMenuVisible(false);
                roomTeamPanel.OpenRoom(isPractice);
            }
        }

        public void OpenArenaPanel()
        {
            PlayClick();
            CloseAllSubPanels();
            if (arenaPanel != null)
            {
                SetMainMenuVisible(false);
                arenaPanel.gameObject.SetActive(true);
                arenaPanel.RefreshView();
            }
        }

        public void OpenRankTopPanel()
        {
            PlayClick();
            CloseAllSubPanels();
            if (rankTopPanel != null)
            {
                SetMainMenuVisible(false);
                rankTopPanel.gameObject.SetActive(true);
                rankTopPanel.RefreshView();
            }
            else OpenWorldBossPanel();
        }

        public void OpenWorldBossPanel()
        {
            PlayClick();
            CloseAllSubPanels();
            if (worldBossPanel != null)
            {
                SetMainMenuVisible(false);
                worldBossPanel.gameObject.SetActive(true);
                worldBossPanel.RefreshView();
            }
        }

        public void OpenMailPanel()
        {
            PlayClick();
            CloseAllSubPanels();
            if (mailPanel != null)
            {
                SetMainMenuVisible(false);
                mailPanel.gameObject.SetActive(true);
                mailPanel.RefreshView();
            }
        }

        public void OpenSettingsPanel()
        {
            PlayClick();
            CloseAllSubPanels();
            if (settingsPanel != null)
            {
                SetMainMenuVisible(false);
                settingsPanel.gameObject.SetActive(true);
                settingsPanel.RefreshView();
            }
        }

        public void OpenCosmeticPanel()
        {
            PlayClick();
            CloseAllSubPanels();
            if (cosmeticPanel != null)
            {
                SetMainMenuVisible(false);
                SetPreviewVisible(true);
                cosmeticPanel.gameObject.SetActive(true);
                cosmeticPanel.RefreshView();
            }
        }

        public void OpenSlotMachinePanel()
        {
            PlayClick();
            CloseAllSubPanels();
            if (slotMachinePanel != null)
            {
                SetMainMenuVisible(false);
                slotMachinePanel.gameObject.SetActive(true);
                slotMachinePanel.RefreshView();
            }
        }

        public void OpenShopPanel()
        {
            PlayClick();
            CloseAllSubPanels();
            if (shopPanel != null)
            {
                SetMainMenuVisible(false);
                shopPanel.gameObject.SetActive(true);
                shopPanel.RefreshView();
            }
        }

        public void OpenMissionPanel()
        {
            PlayClick();
            CloseAllSubPanels();
            if (missionPanel != null)
            {
                SetMainMenuVisible(false);
                missionPanel.gameObject.SetActive(true);
                missionPanel.RefreshView();
            }
        }

        public void OpenCraftPanel()
        {
            PlayClick();
            CloseAllSubPanels();
            if (craftPanel != null)
            {
                SetMainMenuVisible(false);
                craftPanel.gameObject.SetActive(true);
                craftPanel.RefreshView();
            }
        }

        public void OpenGadgetPanel()
        {
            PlayClick();
            CloseAllSubPanels();
            if (gadgetPanel != null)
            {
                SetMainMenuVisible(false);
                gadgetPanel.gameObject.SetActive(true);
                gadgetPanel.RefreshView();
            }
        }

        private LevelModePanelController _levelModePanel;

        private void EnsureLevelModeLobbyButton()
        {
            if (campaignButton == null) return;
            var parent = campaignButton.transform.parent;
            if (parent == null || parent.Find("Button_LevelMode100") != null) return;

            var btnGo = new GameObject("Button_LevelMode100", typeof(RectTransform));
            btnGo.transform.SetParent(parent, false);
            var rt = btnGo.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(18f, -148f);
            rt.sizeDelta = new Vector2(78f, 84f);
            var img = btnGo.AddComponent<Image>();
            var iconSp = Resources.Load<Sprite>("LevelModeUI/icon_game");
            if (iconSp != null)
            {
                img.sprite = iconSp;
                img.preserveAspect = true;
                img.color = Color.white;
            }
            else
            {
                img.color = new Color(0.16f, 0.56f, 0.36f, 0.96f);
            }
            var btn = btnGo.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(OpenLevelModePanel);

            var tGo = new GameObject("Label", typeof(RectTransform));
            tGo.transform.SetParent(btnGo.transform, false);
            var trt = tGo.GetComponent<RectTransform>();
            trt.anchorMin = new Vector2(0f, 0f); trt.anchorMax = new Vector2(1f, 0f);
            trt.pivot = new Vector2(0.5f, 0f);
            trt.anchoredPosition = new Vector2(0f, -6f);
            trt.sizeDelta = new Vector2(20f, 24f);
            var txt = tGo.AddComponent<Text>();
            txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ?? Resources.GetBuiltinResource<Font>("Arial.ttf");
            txt.fontSize = 14;
            txt.fontStyle = FontStyle.Bold;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.color = Color.white;
            txt.text = "100 Màn";
            txt.raycastTarget = false;
            var ol = tGo.AddComponent<Outline>();
            ol.effectColor = new Color(0f, 0f, 0f, 0.9f);
            ol.effectDistance = new Vector2(1.2f, -1.2f);
        }

        public void OpenLevelModePanel()
        {
            PlayClick();
            CloseAllSubPanels();
            if (_levelModePanel == null)
            {
                var canvas = GetComponentInParent<Canvas>() ?? FindFirstObjectByType<Canvas>();
                if (canvas == null) return;
                var go = new GameObject("LevelModePanel", typeof(RectTransform));
                go.transform.SetParent(canvas.transform, false);
                _levelModePanel = go.AddComponent<LevelModePanelController>();
                _levelModePanel.Initialize(this);
            }
            SetMainMenuVisible(false);
            _levelModePanel.gameObject.SetActive(true);
            _levelModePanel.transform.SetAsLastSibling();
            _levelModePanel.RefreshView();
        }

        public void OpenPetFoodPanel() => OpenPetFoodPanel(-1);

        public void OpenPetFoodPanel(int targetPetId)
        {
            PlayClick();
            CloseAllSubPanels();
            if (petFoodPanel != null)
            {
                SetMainMenuVisible(false);
                petFoodPanel.gameObject.SetActive(true);
                if (targetPetId >= 0) petFoodPanel.OpenForPet(targetPetId);
                else petFoodPanel.OpenForPet(-1);
            }
        }

        public void OpenVipPanel()
        {
            PlayClick();
            CloseAllSubPanels();
            if (vipPanel != null)
            {
                SetMainMenuVisible(false);
                SetPreviewVisible(false);
                vipPanel.gameObject.SetActive(true);
                vipPanel.RefreshView();
            }
        }

        public void OpenLuckyBoxPanel()
        {
            PlayClick();
            CloseAllSubPanels();
            if (luckyBoxPanel != null)
            {
                SetMainMenuVisible(false);
                luckyBoxPanel.gameObject.SetActive(true);
                luckyBoxPanel.RefreshView();
            }
        }

        public void OpenLuckySpinPanel()
        {
            PlayClick();
            CloseAllSubPanels();
            if (luckySpinPanel != null)
            {
                SetMainMenuVisible(false);
                luckySpinPanel.gameObject.SetActive(true);
                luckySpinPanel.RefreshView();
            }
        }

        public void OpenCampaignPanel()
        {
            PlayClick();
            CloseAllSubPanels();
            if (campaignPanel != null)
            {
                SetMainMenuVisible(false);
                campaignPanel.gameObject.SetActive(true);
                campaignPanel.RefreshView();
            }
        }

        public void ToggleMusic()
        {
            int next = PlayerPrefs.GetInt("Music", 1) == 1 ? 0 : 1;
            PlayerPrefs.SetInt("Music", next);
            PlayerPrefs.Save();
            if (_bgmSource != null) _bgmSource.mute = (next == 0);
            RefreshAudioButtons();
        }

        public void ToggleSfx()
        {
            int next = PlayerPrefs.GetInt("SFX", 1) == 1 ? 0 : 1;
            PlayerPrefs.SetInt("SFX", next);
            PlayerPrefs.Save();
            RefreshAudioButtons();
        }

        private void RefreshAudioButtons()
        {
            if (musicToggleButton != null)
            {
                var t = musicToggleButton.GetComponentInChildren<Text>();
                if (t != null) t.text = PlayerPrefs.GetInt("Music", 1) == 1 ? "Nhạc: BẬT" : "Nhạc: TẮT";
            }
            if (sfxToggleButton != null)
            {
                var t = sfxToggleButton.GetComponentInChildren<Text>();
                if (t != null) t.text = PlayerPrefs.GetInt("SFX", 1) == 1 ? "SFX: BẬT" : "SFX: TẮT";
            }
        }

        public void StopSfx()
        {
            if (_sfxSource != null) _sfxSource.Stop();
        }

        public static bool EvaluateAnyLobbyNotificationBadge(out bool hasMail, out bool hasMission, out bool hasEvent)
        {
            hasMail = MailManager.UnreadCount > 0;
            hasMission = MissionManager.HasClaimableMission;
            hasEvent = EventAndQuickMenuManager.HasAnyClaimableEvent;
            return hasMail || hasMission || hasEvent;
        }

        public void PlaySfxClip(AudioClip clip)
        {
            if (clip != null && _sfxSource != null && PlayerPrefs.GetInt("SFX", 1) == 1)
                _sfxSource.PlayOneShot(clip);
        }

        public void PlayClick()
        {
            PlaySfxClip(clickClip);
        }

        public void OpenEquipPanel()
        {
            PlayClick();
            CloseAllSubPanels();
            if (equipPanel != null)
            {
                SetMainMenuVisible(false);
                SetPreviewVisible(true);
                equipPanel.gameObject.SetActive(true);
                equipPanel.RefreshView();
            }
        }

        public void OpenUpgradePanel()
        {
            PlayClick();
            CloseAllSubPanels();
            if (upgradePanel != null)
            {
                SetMainMenuVisible(false);
                SetPreviewVisible(true);
                upgradePanel.gameObject.SetActive(true);
                upgradePanel.RefreshView();
            }
        }

        public void OpenDailyRewardPanel()
        {
            PlayClick();
            CloseAllSubPanels();
            if (dailyRewardPanel != null)
            {
                SetMainMenuVisible(false);
                dailyRewardPanel.gameObject.SetActive(true);
                dailyRewardPanel.RefreshView();
            }
        }

        public void OpenMapSelectPanel()
        {
            PlayClick();
            CloseAllSubPanels();
            if (mapSelectPanel != null)
            {
                SetMainMenuVisible(false);
                mapSelectPanel.gameObject.SetActive(true);
                mapSelectPanel.RefreshView();
            }
        }

        public void EnterBattle()
        {
            PlayClick();
            bool isFreeBattle = GameSessionConfig.SelectedCampaignStageId <= 0
                                && GameSessionConfig.SelectedActivityType == 0
                                && GameSessionConfig.SelectedWarClanGateId <= 0;
            if (isFreeBattle && !GameSessionConfig.UserManuallyPickedMap)
            {
                GameSessionConfig.SelectedMapId = SearchArenaOverlay.PickRandomPvpMapId(GameSessionConfig.SelectedMapId);
            }
            GameSessionConfig.UserManuallyPickedMap = false; // Always reset so the NEXT match rolls fresh
            GameSessionConfig.UseSessionInBattle = true;
            SceneLoadingOverlay.LoadScene(GameSessionConfig.BattleSceneName);
        }

        public void RefreshAll()
        {
            string pName = string.IsNullOrEmpty(GameSessionConfig.PlayerName) ? "Boomer" : GameSessionConfig.PlayerName;
            int heroId = GameSessionConfig.SelectedHeroId;
            int bombId = GameSessionConfig.SelectedBombId;
            int petId = GameSessionConfig.SelectedPetId;
            int mapId = GameSessionConfig.SelectedMapId;
            string modeLabel = GameSessionConfig.SelectedMode == 3 ? "Zombie" : (GameSessionConfig.SelectedMode == 2 ? "2v2 Team" : (GameSessionConfig.SelectedMode == 1 ? "PvE Quái" : "PvP Bot"));

            var heroDb = GameDatabaseLoader.GetHeroById(heroId);
            var bombDb = GameDatabaseLoader.GetBombById(bombId);
            var petDb = HeroDatabaseLoader.GetPetById(petId);

            int heroLv = PlayerEconomy.GetHeroLevel(heroId);
            int bombLv = PlayerEconomy.GetBombLevel(bombId);
            int petLv = PlayerEconomy.GetPetLevel(petId);

            if (playerNameText != null)
                playerNameText.text = topGoldText != null
                    ? pName
                    : $"{pName} | Lv.{PlayerEconomy.UserLevel} | {RankSystem.CurrentRankName} ({RankSystem.Trophy}★)";

            if (topLevelText != null) topLevelText.text = $"Lv.{PlayerEconomy.UserLevel}";
            int reqExp = Mathf.Max(1, PlayerEconomy.ExpUserUpLevel(PlayerEconomy.UserLevel));
            if (topExpText != null) topExpText.text = $"{PlayerEconomy.UserExp}/{reqExp}";
            if (topExpFillImage != null) topExpFillImage.fillAmount = Mathf.Clamp01((float)PlayerEconomy.UserExp / reqExp);
            if (topTrophyText != null) topTrophyText.text = RankSystem.Trophy.ToString();
            if (topEnergyText != null) topEnergyText.text = $"{PlayerEconomy.Stamina}/{PlayerEconomy.MaxStamina}";
            if (topGoldText != null) topGoldText.text = PlayerEconomy.Gold.ToString("N0");
            if (topGemText != null) topGemText.text = PlayerEconomy.Gem.ToString("N0");

            if (avatarPortraitImage != null)
            {
                if (userAvatarSprites != null && userAvatarSprites.Length > 0)
                {
                    int avaIdx = Mathf.Clamp(GameSessionConfig.SelectedAvatarIconId, 0, userAvatarSprites.Length - 1);
                    if (userAvatarSprites[avaIdx] != null)
                    {
                        avatarPortraitImage.sprite = userAvatarSprites[avaIdx];
                        avatarPortraitImage.preserveAspect = true;
                    }
                }
                else if (heroCatalog != null && heroId >= 1 && heroId <= heroCatalog.Length && heroCatalog[heroId - 1] != null && heroCatalog[heroId - 1].portraitSprite != null)
                {
                    avatarPortraitImage.sprite = heroCatalog[heroId - 1].portraitSprite;
                    avatarPortraitImage.preserveAspect = true;
                }
            }

            if (missionRedDot != null)
                missionRedDot.SetActive(MissionManager.HasClaimableMission);
            if (mailRedDot != null)
                mailRedDot.SetActive(MailManager.UnreadCount > 0);
            if (eventRedDot != null)
                eventRedDot.SetActive(EventAndQuickMenuManager.HasAnyClaimableEvent);

            if (rankBadgeImage != null && rankBadgeSprites != null && rankBadgeSprites.Length > 0)
            {
                int bIdx = Mathf.Clamp(RankSystem.CurrentRankBadgeIndex, 0, rankBadgeSprites.Length - 1);
                if (rankBadgeSprites[bIdx] != null)
                {
                    rankBadgeImage.sprite = rankBadgeSprites[bIdx];
                    rankBadgeImage.preserveAspect = true;
                }
            }

            if (playerStatsText != null && heroDb != null)
            {
                int totalAtk = heroDb.GetTotalAtk(heroLv) + (bombDb != null ? bombDb.GetTotalAtk(bombLv) : 0) + (petDb != null ? petDb.atk + (petLv - 1) * petDb.sAtk : 0) + GadgetManager.GetTotalBonusAtk() + CosmeticBonusManager.GetTotalCosmeticAtk();
                int totalHp = heroDb.GetTotalHp(heroLv) + (petDb != null ? petDb.hp + (petLv - 1) * petDb.sHp : 0) + GadgetManager.GetTotalBonusHp() + CosmeticBonusManager.GetTotalCosmeticHp();
                playerStatsText.text = $"Gold: {PlayerEconomy.Gold:N0}  |  Gem: {PlayerEconomy.Gem:N0}  |  HP: {totalHp}  |  ATK: {totalAtk}";
            }

            if (selectedSummaryText != null)
            {
                string hName = heroDb != null ? heroDb.name : $"Hero {heroId}";
                string bName = bombDb != null ? bombDb.name : $"Bom {bombId}";
                string peLabel = petId > 0
                    ? $"{(petDb != null ? petDb.name : $"Pet {petId}")} (Lv.{petLv})"
                    : "Không có";
                selectedSummaryText.text = $"Tướng: {hName} (Lv.{heroLv})  •  Bom: {bName} (Lv.{bombLv})  •  Pet: {peLabel}  •  Map #{mapId} ({modeLabel})";
            }

            RefreshSpinePreview(heroId, bombId, petId);
        }

        public void PreviewPetInLobby(int petId)
        {
            ApplyPetSpinePreview(petId);
        }

        private void ApplyPetSpinePreview(int petId)
        {
            if (petPreviewSpine == null) return;
            if (petId <= 0 || petCatalog == null || petId > petCatalog.Length)
            {
                petPreviewSpine.gameObject.SetActive(false);
                return;
            }

            int petLv = PlayerEconomy.GetPetLevel(petId);
            int targetPetId = BoomBa.Player.PetFollower.ResolveActivePetVisualId(petId, petLv);
            SkeletonDataAsset pSkel = (equipPanel != null && equipPanel.fullRoster != null)
                ? equipPanel.fullRoster.GetPetSkeleton(targetPetId)
                : null;
            if (pSkel == null && petCatalog[petId - 1] != null)
                pSkel = petCatalog[petId - 1].skeletonDataAsset;

            if (pSkel == null)
            {
                petPreviewSpine.gameObject.SetActive(false);
                return;
            }

            petPreviewSpine.gameObject.SetActive(true);
            petPreviewSpine.AnimationName = null; // Prevent Spine Initialize(true) from replaying stale anim name on new skeleton
            petPreviewSpine.skeletonDataAsset = pSkel;
            petPreviewSpine.pmaVertexColors = false;
            petPreviewSpine.loop = true;
            petPreviewSpine.Initialize(true);
            if (petPreviewSpine.skeleton != null && petPreviewSpine.skeleton.Data != null)
            {
                var data = petPreviewSpine.skeleton.Data;
                string pAnim = data.FindAnimation("Idle_Down_Pet") != null
                    ? "Idle_Down_Pet"
                    : (data.FindAnimation("Idle_Down") != null
                        ? "Idle_Down"
                        : (data.FindAnimation("Idle") != null
                            ? "Idle"
                            : (data.Animations.Count > 0 ? data.Animations.Items[0].Name : null)));
                if (!string.IsNullOrEmpty(pAnim))
                    petPreviewSpine.AnimationName = pAnim;
            }
        }

        private void RefreshSpinePreview(int heroId, int bombId, int petId)
        {
            // Hero preview — authentic APK: Hero always stands on its feet (Idle_Down) in Lobby
            if (heroPreviewSpine != null && heroCatalog != null && heroId >= 1 && heroId <= heroCatalog.Length)
            {
                var hData = heroCatalog[heroId - 1];
                if (hData != null && hData.skeletonDataAsset != null)
                {
                    heroPreviewSpine.AnimationName = null;
                    heroPreviewSpine.skeletonDataAsset = hData.skeletonDataAsset;
                    heroPreviewSpine.pmaVertexColors = false;
                    heroPreviewSpine.loop = true;
                    heroPreviewSpine.Initialize(true);
                    if (heroPreviewSpine.skeleton != null && heroPreviewSpine.skeleton.Data != null)
                    {
                        var data = heroPreviewSpine.skeleton.Data;
                        string hAnim = data.FindAnimation("Idle_Down") != null ? "Idle_Down" :
                            (data.FindAnimation("Idle") != null ? "Idle" : (data.Animations.Count > 0 ? data.Animations.Items[0].Name : null));
                        if (!string.IsNullOrEmpty(hAnim)) heroPreviewSpine.AnimationName = hAnim;
                    }
                }
            }

            // Pet preview — authentic APK: Pet stands beside Hero in its own slot (hidden when Pet 0)
            ApplyPetSpinePreview(petId);

            // Bomb preview
            if (bombPreviewSpine != null && bombSkeletons != null && bombId >= 1 && bombId <= bombSkeletons.Length)
            {
                var bSkel = bombSkeletons[bombId - 1];
                if (bSkel != null)
                {
                    bombPreviewSpine.AnimationName = null;
                    bombPreviewSpine.skeletonDataAsset = bSkel;
                    bombPreviewSpine.pmaVertexColors = false;
                    bombPreviewSpine.loop = true;
                    bombPreviewSpine.Initialize(true);
                    if (bombPreviewSpine.skeleton != null && bombPreviewSpine.skeleton.Data != null)
                    {
                        var data = bombPreviewSpine.skeleton.Data;
                        string bAnim = data.FindAnimation("Idle") != null ? "Idle" :
                            (data.Animations.Count > 0 ? data.Animations.Items[0].Name : null);
                        if (!string.IsNullOrEmpty(bAnim)) bombPreviewSpine.AnimationName = bAnim;
                    }
                }
            }
        }
    }
}
