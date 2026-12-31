using BoomBa.Core;
using BoomBa.Player;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.UI
{
    public class BattleHUD : MonoBehaviour
    {
        public static BattleHUD Instance { get; private set; }

        [Header("References")]
        public PlayerController playerController;
        public UnitStats playerStats;
        public UnitStats botStats;
        public BoomBa.Battle.BattleConsumableController consumables;

        [Header("Top-Left Timer & Player Info")]
        public Text timerText;
        public Image playerPortraitImage;
        public Image playerHpFill;
        public Text playerHpText;
        public Text playerStatsSummaryText;

        [Header("Top-Right Bot Info & Utility Buttons")]
        public Image botPortraitImage;
        public Image botHpFill;
        public Text botHpText;
        public Text botNameText;
        public Button pauseButton;
        public Button chatButton;
        public GameObject chatToastPanel;
        public Text chatToastText;

        [Header("BATTLE_01: Consumables, Countdown & Kill Feed")]
        public Button[] itemButtons;
        public Image[] itemIcons;
        public Image[] itemCooldownOverlays;
        public Text[] itemChargeTexts;
        [Header("Authentic Battle Item Icons (18, 38..47)")]
        public Sprite[] authenticBattleItemSprites;
        public Text countdownBannerText;
        public GameObject killFeedPanel;
        public Text killFeedText;

        [Header("Bottom-Right Action Buttons")]
        public Button bombButton;
        public Button skillButton;
        public Image skillIconImage;
        public Image skillCooldownOverlay;
        public Text skillCooldownText;
        public Text skillLabelText;
        public Button petSkillButton;
        public Image petSkillIconImage;
        public Image petSkillCooldownOverlay;
        public Text petSkillCooldownText;

        [Header("Pause Overlay")]
        public GameObject pausePanel;
        public Button resumeButton;
        public Button pauseRestartButton;
        public Button pauseLobbyButton;
        public Button pauseMusicButton;
        public Button pauseSfxButton;

        [Header("Boss HP Bar (P08)")]
        public GameObject bossHpPanel;
        public Image bossHpFill;
        public Text bossHpText;

        [Header("End Game Panel (P05 3 Stars & Spine VFX)")]
        public GameObject endGamePanel;
        public Image endGameTitleImage;
        public Sprite winTitleSprite;
        public Sprite loseTitleSprite;
        public Text endGameSubtitleText;
        public Button restartButton;
        public Button endLobbyButton;
        public Button nextStageButton;
        public Image[] starIcons;
        public Sprite starOnSprite;
        public Sprite starOffSprite;
        public Text endExpText;
        public Text endGoldText;
        public Text endTrophyText;
        public Text endGemText;
        public GameObject endLoseActionPanel;
        public SkeletonDataAsset winVfx;
        public SkeletonDataAsset loseVfx;
        public SkeletonDataAsset drawVfx;
        public SkeletonDataAsset stageClearVfx;

        private GameObject _activeEndVfx;

        private bool _isPaused;
        private Text _bombButtonLabel;
        private string _bombButtonOriginalText;
        private Color _bombButtonOriginalColor;
        private Color _bombLabelOriginalColor;
        private bool _bombButtonOriginalsCaptured;
        private float _chatToastTimer;
        private float _killFeedTimer;
        private static readonly string[] QuickChats =
        {
            "Tí Lùn: Đặt bom nào!",
            "Tí Lùn: Coi chừng tia lửa!",
            "Tí Lùn: Bật nhảy vượt tường!",
            "Tí Lùn: GG! Đấu hay lắm!"
        };
        private int _chatIndex;

        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            if (bombButton != null && playerController != null)
            {
                _bombButtonLabel = bombButton.GetComponentInChildren<Text>();
                if (_bombButtonLabel != null) _bombButtonOriginalText = _bombButtonLabel.text;
                if (bombButton.targetGraphic != null) _bombButtonOriginalColor = bombButton.targetGraphic.color;
                if (_bombButtonLabel != null) _bombLabelOriginalColor = _bombButtonLabel.color;
                _bombButtonOriginalsCaptured = true;
                bombButton.onClick.AddListener(OnClickBomb);
            }

            if (skillButton != null && playerController != null)
            {
                skillButton.onClick.AddListener(() =>
                {
                    AudioManager.Instance?.PlayButtonClick();
                    playerController.TryActivateJumpSkill();
                });
            }

            if (petSkillButton != null && playerController != null)
            {
                petSkillButton.onClick.AddListener(() =>
                {
                    AudioManager.Instance?.PlayButtonClick();
                    playerController.TryActivatePetSkill();
                });
            }

            if (playerController != null)
            {
                if (playerController.heroSkill != null)
                {
                    playerController.heroSkill.OnHeroChanged += HandleHeroChanged;
                    if (playerStats != null && playerStats.characterData != null)
                        HandleHeroChanged(playerStats.characterData);
                }
                if (playerController.petSkill != null)
                {
                    playerController.petSkill.OnPetChanged += HandlePetChanged;
                    if (playerController.petSkill.CurrentPet != null)
                        HandlePetChanged(playerController.petSkill.CurrentPet);
                }
            }

            if (pauseButton != null)
            {
                pauseButton.onClick.AddListener(() =>
                {
                    AudioManager.Instance?.PlayButtonClick();
                    SetPaused(!_isPaused);
                });
            }

            if (resumeButton != null)
            {
                resumeButton.onClick.AddListener(() =>
                {
                    AudioManager.Instance?.PlayButtonClick();
                    SetPaused(false);
                });
            }

            if (pauseRestartButton != null)
            {
                pauseRestartButton.onClick.AddListener(() =>
                {
                    AudioManager.Instance?.PlayButtonClick();
                    TryRestartMatch();
                });
            }

            if (chatButton != null)
            {
                chatButton.onClick.AddListener(() =>
                {
                    AudioManager.Instance?.PlayButtonClick();
                    ShowQuickChat();
                });
            }

            if (restartButton != null)
            {
                restartButton.onClick.AddListener(() =>
                {
                    AudioManager.Instance?.PlayButtonClick();
                    TryRestartMatch();
                });
            }

            if (pauseLobbyButton != null)
                pauseLobbyButton.onClick.AddListener(ReturnToLobby);
            if (pauseMusicButton != null)
                pauseMusicButton.onClick.AddListener(() => { AudioManager.Instance?.ToggleMusic(); RefreshPauseAudioLabels(); });
            if (pauseSfxButton != null)
                pauseSfxButton.onClick.AddListener(() => { AudioManager.Instance?.ToggleSfx(); RefreshPauseAudioLabels(); });
            if (endLobbyButton != null)
                endLobbyButton.onClick.AddListener(ReturnToLobby);

            RefreshPauseAudioLabels();
            if (bossHpPanel != null) bossHpPanel.SetActive(false);

            if (playerStats != null)
            {
                playerStats.OnStatsChanged += RefreshPlayerStats;
                RefreshPlayerStats(playerStats);
            }

            if (botStats != null)
            {
                botStats.OnStatsChanged += RefreshBotStats;
                RefreshBotStats(botStats);
                if (botPortraitImage != null && botStats.characterData != null && botStats.characterData.portraitSprite != null)
                {
                    botPortraitImage.sprite = botStats.characterData.portraitSprite;
                    botPortraitImage.preserveAspect = true;
                    botPortraitImage.color = Color.white;
                }
            }

            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnMatchEnded += HandleMatchEnded;
                GameManager.Instance.OnCountdownTick += HandleCountdownTick;
                GameManager.Instance.OnSuddenDeathStarted += HandleSuddenDeathStarted;
            }

            if (consumables == null && playerController != null)
                consumables = playerController.GetComponent<BoomBa.Battle.BattleConsumableController>();

            if (itemButtons != null)
            {
                for (int i = 0; i < itemButtons.Length; i++)
                {
                    int slotIdx = i;
                    if (itemButtons[i] != null)
                        itemButtons[i].onClick.AddListener(() => consumables?.TryUseSlot(slotIdx));
                }
            }

            if (botNameText != null)
            {
                string oppName = (GameSessionConfig.UseSessionInBattle && !string.IsNullOrEmpty(GameSessionConfig.MatchedOpponentName))
                    ? GameSessionConfig.MatchedOpponentName
                    : "Đối thủ AI";
                botNameText.text = oppName;
            }

            if (countdownBannerText != null) countdownBannerText.gameObject.SetActive(false);
            if (killFeedPanel != null) killFeedPanel.SetActive(false);

            if (endGamePanel != null) endGamePanel.SetActive(false);
            if (pausePanel != null) pausePanel.SetActive(false);
            if (chatToastPanel != null) chatToastPanel.SetActive(false);
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
            Time.timeScale = 1f;
            if (playerStats != null) playerStats.OnStatsChanged -= RefreshPlayerStats;
            if (botStats != null) botStats.OnStatsChanged -= RefreshBotStats;
            if (playerController != null && playerController.heroSkill != null)
                playerController.heroSkill.OnHeroChanged -= HandleHeroChanged;
            if (playerController != null && playerController.petSkill != null)
                playerController.petSkill.OnPetChanged -= HandlePetChanged;
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnMatchEnded -= HandleMatchEnded;
                GameManager.Instance.OnCountdownTick -= HandleCountdownTick;
                GameManager.Instance.OnSuddenDeathStarted -= HandleSuddenDeathStarted;
            }
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape) && GameManager.Instance != null && GameManager.Instance.State == MatchState.Playing)
            {
                AudioManager.Instance?.PlayButtonClick();
                SetPaused(!_isPaused);
            }

            UpdateTimer();
            UpdateSkillCooldown();
            UpdateBossHpBar();
            UpdateConsumableSlots();
            UpdateBombButtonRescueState();

            if (_chatToastTimer > 0f)
            {
                _chatToastTimer -= Time.unscaledDeltaTime;
                if (_chatToastTimer <= 0f && chatToastPanel != null)
                    chatToastPanel.SetActive(false);
            }

            if (_killFeedTimer > 0f)
            {
                _killFeedTimer -= Time.unscaledDeltaTime;
                if (_killFeedTimer <= 0f && killFeedPanel != null)
                    killFeedPanel.SetActive(false);
                else
                    UpdateKillFeedPosition();
            }
        }

        private void OnClickBomb()
        {
            AudioManager.Instance?.PlayButtonClick();
            UnitStats localPlayer = playerStats != null ? playerStats : playerController != null ? playerController.GetComponent<UnitStats>() : null;
            if (localPlayer != null && localPlayer.IsBurning && consumables != null && consumables.CanUseSelfRescueNeedle())
            {
                consumables.TryUseSelfRescueNeedle();
                return;
            }
            playerController?.TryPlaceBomb();
        }

        private void UpdateBombButtonRescueState()
        {
            if (bombButton == null || !_bombButtonOriginalsCaptured) return;
            UnitStats localPlayer = playerStats != null ? playerStats : playerController != null ? playerController.GetComponent<UnitStats>() : null;
            bool rescueAvailable = localPlayer != null && localPlayer.IsBurning &&
                                   consumables != null && consumables.CanUseSelfRescueNeedle();
            if (_bombButtonLabel != null)
            {
                _bombButtonLabel.text = rescueAvailable ? "CỨU HỎA" : _bombButtonOriginalText;
                _bombButtonLabel.color = rescueAvailable ? new Color(0.35f, 1f, 0.85f, 1f) : _bombLabelOriginalColor;
            }
            if (bombButton.targetGraphic != null)
                bombButton.targetGraphic.color = rescueAvailable ? new Color(0.1f, 0.72f, 0.62f, 1f) : _bombButtonOriginalColor;
        }

        private float _killFeedBaseY = -72f;
        private bool _killFeedBaseYCaptured;

        private void UpdateKillFeedPosition()
        {
            if (killFeedPanel == null) return;
            var rt = killFeedPanel.GetComponent<RectTransform>();
            if (rt == null) return;
            if (!_killFeedBaseYCaptured)
            {
                _killFeedBaseY = rt.anchoredPosition.y;
                _killFeedBaseYCaptured = true;
            }
            bool bossVisible = bossHpPanel != null && bossHpPanel.activeSelf;
            float targetY = bossVisible ? (_killFeedBaseY - 54f) : _killFeedBaseY;
            var pos = rt.anchoredPosition;
            pos.y = targetY;
            rt.anchoredPosition = pos;
        }

        private void HandleCountdownTick(string label)
        {
            if (countdownBannerText == null) return;
            bool show = !string.IsNullOrEmpty(label);
            countdownBannerText.gameObject.SetActive(show);
            if (show) countdownBannerText.text = label;
        }

        private void HandleSuddenDeathStarted()
        {
            PushKillFeed("SUDDEN DEATH! Đá rơi thu hẹp bản đồ!");
        }

        public void PushKillFeed(string message)
        {
            if (killFeedPanel == null || killFeedText == null || string.IsNullOrEmpty(message)) return;
            killFeedText.text = message;
            killFeedPanel.SetActive(true);
            UpdateKillFeedPosition();
            _killFeedTimer = 2.6f;
        }

        public void RefreshBotNameFromSession()
        {
            if (botNameText == null) return;
            botNameText.text = (GameSessionConfig.UseSessionInBattle && !string.IsNullOrEmpty(GameSessionConfig.MatchedOpponentName))
                ? GameSessionConfig.MatchedOpponentName
                : "Đối thủ AI";
        }

        private void UpdateConsumableSlots()
        {
            if (consumables == null || itemChargeTexts == null) return;
            bool endOpen = endGamePanel != null && endGamePanel.activeSelf;
            for (int i = 0; i < BoomBa.Battle.BattleConsumableController.SlotCount; i++)
            {
                int itemId = consumables.GetItemId(i);
                bool hasItem = itemId > 0;
                if (itemButtons != null && i < itemButtons.Length && itemButtons[i] != null)
                {
                    itemButtons[i].gameObject.SetActive(!endOpen && hasItem);
                    if (hasItem)
                    {
                        var iconImg = itemButtons[i].transform.Find("Icon")?.GetComponent<Image>();
                        if (iconImg != null && authenticBattleItemSprites != null)
                        {
                            int idx = System.Array.IndexOf(BoomBa.Battle.BattleConsumableController.AuthenticBattleItemIds, itemId);
                            if (idx >= 0 && idx < authenticBattleItemSprites.Length && authenticBattleItemSprites[idx] != null)
                            {
                                iconImg.sprite = authenticBattleItemSprites[idx];
                                iconImg.preserveAspect = true;
                                iconImg.color = Color.white;
                            }
                        }

                        var keyBadge = itemButtons[i].transform.Find("KeyBadge")?.GetComponent<Text>();
                        if (keyBadge != null)
                        {
                            var eff = consumables.GetEffectForItem(itemId);
                            string shortName = eff switch
                            {
                                BoomBa.Battle.BattleConsumableEffect.SelfRescueNeedle => "Cứu hỏa",
                                BoomBa.Battle.BattleConsumableEffect.MermaidTrap => "Bẫy",
                                BoomBa.Battle.BattleConsumableEffect.ShieldScroll => "Khiên",
                                BoomBa.Battle.BattleConsumableEffect.JumpBoots => "Nhảy",
                                BoomBa.Battle.BattleConsumableEffect.DashBoots => "Lướt",
                                BoomBa.Battle.BattleConsumableEffect.FreezeBomb => "Băng",
                                BoomBa.Battle.BattleConsumableEffect.RevealLens => "Kính",
                                BoomBa.Battle.BattleConsumableEffect.EatBomb => "Ăn bom",
                                BoomBa.Battle.BattleConsumableEffect.RadarScan => "Rada",
                                BoomBa.Battle.BattleConsumableEffect.StealthCloak => "Ẩn",
                                BoomBa.Battle.BattleConsumableEffect.Antidote => "Giải",
                                _ => consumables.GetEffectName(eff)
                            };
                            keyBadge.horizontalOverflow = HorizontalWrapMode.Overflow;
                            keyBadge.verticalOverflow = VerticalWrapMode.Overflow;
                            var badgeRt = keyBadge.rectTransform;
                            if (badgeRt.sizeDelta.x < 88f)
                            {
                                badgeRt.sizeDelta = new Vector2(88f, 20f);
                                badgeRt.anchoredPosition = new Vector2(0f, 26f);
                            }
                            keyBadge.text = $"{shortName} [{(i == 0 ? "Q" : "E")}]";
                        }
                    }
                }
                int charges = consumables.GetCharges(i);
                float cd = consumables.GetCooldownRemaining(i);
                if (i < itemChargeTexts.Length && itemChargeTexts[i] != null)
                    itemChargeTexts[i].text = charges > 0 ? $"x{charges}" : "0";
                if (itemCooldownOverlays != null && i < itemCooldownOverlays.Length && itemCooldownOverlays[i] != null)
                    itemCooldownOverlays[i].fillAmount = cd > 0f ? Mathf.Clamp01(cd / BoomBa.Battle.BattleConsumableController.CooldownTotal) : 0f;
            }
        }

        public void ReturnToLobby()
        {
            AudioManager.Instance?.PlayButtonClick();
            GameSessionConfig.SelectedWarClanGateId = 0;
            GameSessionConfig.IsWarClanSuperMode = false;
            GameSessionConfig.SelectedActivityType = 0;
            GameSessionConfig.IsArenaMatch = false;
            GameSessionConfig.SelectedCampaignStageId = 0;
            GameSessionConfig.SelectedLevelModeId = 0;
            GameSessionConfig.MatchedOpponentHeroId = 0;
            Time.timeScale = 1f;
            SceneLoadingOverlay.LoadScene(GameSessionConfig.LobbySceneName);
        }

        private void SetPaused(bool paused)
        {
            _isPaused = paused;
            Time.timeScale = paused ? 0f : 1f;
            if (pausePanel != null) pausePanel.SetActive(paused);
        }

        private void TryRestartMatch()
        {
            var manager = GameManager.Instance;
            if (manager == null || manager.RestartMatch()) return;
            if (_isPaused && pauseRestartButton != null)
            {
                var label = pauseRestartButton.GetComponentInChildren<Text>();
                if (label != null) label.text = manager.RestartFailureReason;
            }
            else if (endGameSubtitleText != null)
                endGameSubtitleText.text = manager.RestartFailureReason;
        }

        private void ShowQuickChat()
        {
            if (chatToastPanel == null || chatToastText == null) return;
            chatToastText.text = QuickChats[_chatIndex % QuickChats.Length];
            _chatIndex++;
            chatToastPanel.SetActive(true);
            _chatToastTimer = 2.4f;
        }

        private void RefreshPauseAudioLabels()
        {
            if (pauseMusicButton != null)
            {
                var t = pauseMusicButton.GetComponentInChildren<Text>();
                if (t != null) t.text = AudioManager.IsMusicEnabled ? "Nhạc: BẬT" : "Nhạc: TẮT";
            }
            if (pauseSfxButton != null)
            {
                var t = pauseSfxButton.GetComponentInChildren<Text>();
                if (t != null) t.text = AudioManager.IsSfxEnabled ? "SFX: BẬT" : "SFX: TẮT";
            }
        }

        private void UpdateBossHpBar()
        {
            if (bossHpPanel == null) return;
            var boss = BoomBa.Monster.BossController.ActiveBoss;
            bool show = (boss != null && boss.IsAlive);
            if (bossHpPanel.activeSelf != show) bossHpPanel.SetActive(show);
            if (!show) return;

            if (bossHpFill != null)
                bossHpFill.fillAmount = boss.maxHp > 0 ? (float)boss.CurrentHp / boss.maxHp : 0f;
            if (bossHpText != null)
            {
                string elem = BoomBa.Data.ElementSystem.GetElementName(boss.ElementType);
                bossHpText.text = $"{boss.bossDisplayName} [{elem}] — HP: {boss.CurrentHp}/{boss.maxHp}";
            }
        }

        private void UpdateTimer()
        {
            if (timerText == null || GameManager.Instance == null) return;
            float t = Mathf.Max(0f, GameManager.Instance.TimeRemaining);
            int mins = Mathf.FloorToInt(t / 60f);
            int secs = Mathf.FloorToInt(t % 60f);
            timerText.text = $"{mins:00}:{secs:00}";
        }

        private void UpdateSkillCooldown()
        {
            if (playerController == null) return;

            float rem = playerController.SkillCooldownRemaining;
            float total = Mathf.Max(0.01f, playerController.SkillCooldownTotal);

            if (skillCooldownOverlay != null)
                skillCooldownOverlay.fillAmount = Mathf.Clamp01(rem / total);

            if (skillCooldownText != null)
            {
                if (rem > 0.05f)
                {
                    skillCooldownText.gameObject.SetActive(true);
                    skillCooldownText.text = $"{Mathf.CeilToInt(rem)}s";
                }
                else
                {
                    skillCooldownText.gameObject.SetActive(false);
                }
            }

            if (playerController.petSkill != null)
            {
                bool hasPet = playerController.petSkill.CurrentPet != null;
                float pRem = hasPet ? playerController.petSkill.CooldownRemaining : 0f;
                float pTot = Mathf.Max(0.01f, playerController.petSkill.CooldownTotal);
                if (petSkillButton != null)
                    petSkillButton.interactable = hasPet && pRem <= 0.05f;
                if (petSkillCooldownOverlay != null)
                    petSkillCooldownOverlay.fillAmount = hasPet ? Mathf.Clamp01(pRem / pTot) : 1f;
                if (petSkillCooldownText != null)
                {
                    if (hasPet && pRem > 0.05f)
                    {
                        petSkillCooldownText.gameObject.SetActive(true);
                        petSkillCooldownText.text = $"{Mathf.CeilToInt(pRem)}s";
                    }
                    else
                    {
                        petSkillCooldownText.gameObject.SetActive(false);
                    }
                }
            }
            else if (petSkillButton != null)
            {
                petSkillButton.interactable = false;
            }
        }

        private void HandleHeroChanged(BoomBa.Data.CharacterData data)
        {
            if (data == null) return;
            if (skillIconImage != null && data.skillIcon != null)
                skillIconImage.sprite = data.skillIcon;
            else if (skillButton != null && data.skillIcon != null && skillButton.image != null)
                skillButton.image.sprite = data.skillIcon;

            if (playerPortraitImage != null && data.portraitSprite != null)
            {
                playerPortraitImage.sprite = data.portraitSprite;
                playerPortraitImage.preserveAspect = true;
                playerPortraitImage.color = Color.white;
            }

            if (skillLabelText != null && !string.IsNullOrEmpty(data.skillName))
                skillLabelText.text = $"Z - {data.skillName}";
        }

        private void HandlePetChanged(BoomBa.Data.PetData data)
        {
            if (data == null) return;
            if (petSkillIconImage != null && data.skillIcon != null)
                petSkillIconImage.sprite = data.skillIcon;
            else if (petSkillButton != null && data.skillIcon != null && petSkillButton.image != null)
                petSkillButton.image.sprite = data.skillIcon;
        }

        private int _lastObservedPlayerHp = -1;
        private float _lastLowHpAlertTime = -10f;
        public int LowHpAlertTriggerCount { get; private set; }

        public static bool ShouldTriggerLowHpAlert(int previousHp, int currentHp, int maxHp)
        {
            if (previousHp <= 0 || currentHp <= 0 || maxHp <= 0) return false;
            if (currentHp >= previousHp) return false;
            return ((float)currentHp / maxHp) <= 0.30f;
        }

        private void RefreshPlayerStats(UnitStats stats)
        {
            if (stats == null) return;
            if (ShouldTriggerLowHpAlert(_lastObservedPlayerHp, stats.CurrentHp, stats.MaxHp) &&
                Time.unscaledTime - _lastLowHpAlertTime >= 1.5f)
            {
                _lastLowHpAlertTime = Time.unscaledTime;
                LowHpAlertTriggerCount++;
                AudioManager.Instance?.PlayAlert();
            }
            _lastObservedPlayerHp = stats.CurrentHp;

            if (playerHpFill != null)
                playerHpFill.fillAmount = stats.MaxHp > 0 ? (float)stats.CurrentHp / stats.MaxHp : 0f;
            if (playerHpText != null)
                playerHpText.text = $"HP: {stats.CurrentHp}/{stats.MaxHp}";
            if (playerStatsSummaryText != null)
                playerStatsSummaryText.text = $"Bom: {stats.MaxBombs}  |  Lửa: {stats.BombRange}  |  Tốc: {stats.MoveSpeed:0.0}";
        }

        private void RefreshBotStats(UnitStats stats)
        {
            if (stats == null) return;
            if (botHpFill != null)
                botHpFill.fillAmount = stats.MaxHp > 0 ? (float)stats.CurrentHp / stats.MaxHp : 0f;
            if (botHpText != null)
                botHpText.text = $"HP: {stats.CurrentHp}/{stats.MaxHp}";
        }

        private void HandleMatchEnded(MatchState state)
        {
            SetPaused(false);
            if (endGamePanel == null) return;
            endGamePanel.SetActive(true);
            endGamePanel.transform.SetAsLastSibling();

            // PARITY_01: Hide battle action buttons so they never overlap PopupEndGame
            if (bombButton != null) bombButton.gameObject.SetActive(false);
            if (skillButton != null) skillButton.gameObject.SetActive(false);
            if (petSkillButton != null) petSkillButton.gameObject.SetActive(false);
            if (itemButtons != null)
            {
                for (int i = 0; i < itemButtons.Length; i++)
                    if (itemButtons[i] != null) itemButtons[i].gameObject.SetActive(false);
            }

            bool isWin = (state == MatchState.Win);
            bool isDraw = (state == MatchState.Draw);
            int stars = GameManager.Instance != null ? GameManager.Instance.StarCount : (isWin ? 3 : 0);
            if (isWin && stars <= 0)
                stars = GameManager.Instance != null ? GameManager.ComputeStars(MatchState.Win, GameManager.Instance.TimeRemaining) : 3;

            // AUDIT_FIX_02: Match mode classification (authentic PopupEndGame.cs parity)
            int campStage = GameSessionConfig.UseSessionInBattle ? GameSessionConfig.SelectedCampaignStageId : 0;
            bool isWorldBoss = (campStage == 200);
            bool isHunting = (GameSessionConfig.SelectedActivityType == 1);
            bool isMaterial = (GameSessionConfig.SelectedActivityType == 2);
            bool isWarClan = (GameSessionConfig.SelectedWarClanGateId > 0);
            bool isCampaignStage = !isHunting && !isMaterial && !isWarClan && ((campStage >= 1 && campStage <= 70) || (campStage >= 1001 && campStage <= 1070));
            bool showStars = isCampaignStage;

            if (endGameTitleImage != null)
            {
                if (isDraw)
                {
                    if (drawVfx != null)
                    {
                        endGameTitleImage.gameObject.SetActive(false);
                    }
                    else
                    {
                        endGameTitleImage.gameObject.SetActive(true);
                        endGameTitleImage.sprite = null;
                        endGameTitleImage.color = new Color(0.85f, 0.85f, 0.85f, 0.25f);
                    }
                }
                else
                {
                    endGameTitleImage.gameObject.SetActive(true);
                    endGameTitleImage.sprite = isWin ? winTitleSprite : loseTitleSprite;
                    endGameTitleImage.color = Color.white;
                    endGameTitleImage.preserveAspect = true;
                }
            }
            if (endGameSubtitleText != null)
            {
                int rGold = GameManager.Instance != null ? GameManager.Instance.LastRewardGold : (isWin ? 1000 : 200);
                int rExp = GameManager.Instance != null ? GameManager.Instance.LastRewardExp : (isWin ? 100 : 30);
                int trophyDelta = GameManager.Instance != null ? GameManager.Instance.LastTrophyDelta : 0;
                int rGem = GameManager.Instance != null ? GameManager.Instance.LastRewardGem : 0;
                string rItems = GameManager.Instance != null ? GameManager.Instance.LastRewardItemsSummary : "";
                string itemLine = !string.IsNullOrEmpty(rItems) ? $"\nVật phẩm: {rItems}" : "";

                string rewardLine = $"\n+{rGold:N0} Gold  |  +{rExp} EXP{itemLine}";
                if (isWorldBoss)
                {
                    string gemPart = rGem > 0 ? $"  |  +{rGem} Gem" : "";
                    endGameSubtitleText.text = $"BOSS THẾ GIỚI: {WorldBossManager.CurrentSessionDamage:N0} DMG!\n+{rGold:N0} Gold{gemPart}{itemLine}";
                }
                else if (isCampaignStage && isWin)
                {
                    endGameSubtitleText.text = $"CHÚC MỪNG! CHIẾN THẮNG ({stars} SAO)!{rewardLine}";
                }
                else
                {
                    string trophyPart = trophyDelta != 0 ? $"  |  {(trophyDelta > 0 ? "+" : "")}{trophyDelta} Cúp" : "";
                    if (isWin) endGameSubtitleText.text = $"CHIẾN THẮNG!{rewardLine}{trophyPart}";
                    else if (isDraw) endGameSubtitleText.text = $"HÒA TRẬN!{rewardLine}{trophyPart}";
                    else endGameSubtitleText.text = $"BẠN ĐÃ THẤT BẠI! THỬ LẠI NHÉ!{rewardLine}{trophyPart}";
                }

                if (endExpText != null) endExpText.text = $"+{rExp}";
                if (endGoldText != null) endGoldText.text = $"+{rGold:N0}";
                if (endTrophyText != null)
                    endTrophyText.text = trophyDelta >= 0 ? $"+{trophyDelta}" : trophyDelta.ToString();
                if (endGemText != null)
                    endGemText.text = $"+{rGem}";
            }
            if (endLoseActionPanel != null) endLoseActionPanel.SetActive(!isWin && !isDraw);

            // Update 3 Star icons using real sprites (star_1 / star_0) — Campaign only
            if (starIcons != null)
            {
                for (int i = 0; i < starIcons.Length; i++)
                {
                    if (starIcons[i] == null) continue;
                    starIcons[i].gameObject.SetActive(showStars);
                    if (!showStars) continue;

                    bool earned = i < stars;
                    if (starOnSprite != null && starOffSprite != null)
                    {
                        starIcons[i].sprite = earned ? starOnSprite : starOffSprite;
                        starIcons[i].preserveAspect = true;
                        starIcons[i].color = Color.white;
                    }
                    else
                    {
                        starIcons[i].color = earned ? new Color(1f, 0.85f, 0.1f, 1f) : new Color(0.35f, 0.35f, 0.35f, 0.65f);
                    }
                }
            }

            // Spawn Spine Endgame VFX (StageClear for PvE Campaign Win, else Start -> Loop)
            bool isCampaignWin = isWin && isCampaignStage && stageClearVfx != null;
            SkeletonDataAsset vfxAsset = isCampaignWin ? stageClearVfx : (isWin ? winVfx : (isDraw ? drawVfx : loseVfx));
            SpawnEndgameSpineVfx(vfxAsset, isCampaignWin ? "StageClear" : null);

            // DUNGEON_01 / PARITY_01: Next Stage button horizontally aligned on EndGame bottom row
            bool hasNextStage = isCampaignStage && isWin && ((campStage >= 1 && campStage < 70) || (campStage >= 1001 && campStage < 1070));
            if (nextStageButton == null && hasNextStage && restartButton != null)
            {
                var cloneGo = Instantiate(restartButton.gameObject, restartButton.transform.parent);
                cloneGo.name = "BtnNextStage";
                nextStageButton = cloneGo.GetComponent<Button>();
                var lbl = cloneGo.GetComponentInChildren<Text>();
                if (lbl != null) lbl.text = "Ải Tiếp Theo";
            }

            float rowY = restartButton != null ? restartButton.GetComponent<RectTransform>().anchoredPosition.y : -190f;
            if (hasNextStage)
            {
                if (restartButton != null)
                {
                    var rt = restartButton.GetComponent<RectTransform>();
                    rt.anchoredPosition = new Vector2(-210f, rowY);
                    rt.sizeDelta = new Vector2(180f, rt.sizeDelta.y);
                }
                if (nextStageButton != null)
                {
                    var rt = nextStageButton.GetComponent<RectTransform>();
                    rt.anchoredPosition = new Vector2(0f, rowY);
                    rt.sizeDelta = new Vector2(190f, restartButton != null ? restartButton.GetComponent<RectTransform>().sizeDelta.y : 56f);
                }
                if (endLobbyButton != null)
                {
                    var rt = endLobbyButton.GetComponent<RectTransform>();
                    rt.anchoredPosition = new Vector2(210f, rowY);
                    rt.sizeDelta = new Vector2(180f, rt.sizeDelta.y);
                }
            }

            if (nextStageButton != null)
            {
                nextStageButton.gameObject.SetActive(hasNextStage);
                if (hasNextStage)
                {
                    int nextId = campStage + 1;
                    nextStageButton.onClick.RemoveAllListeners();
                    nextStageButton.onClick.AddListener(() => GoToNextCampaignStage(nextId));
                }
            }
        }

        public void GoToNextCampaignStage(int nextStageId)
        {
            AudioManager.Instance?.PlayButtonClick();
            if (!CampaignPanelController.TryPayStageEntry(nextStageId, out string failure))
            {
                if (endGameSubtitleText != null)
                    endGameSubtitleText.text = failure;
                return;
            }
            GameSessionConfig.SelectedCampaignStageId = nextStageId;
            GameSessionConfig.SelectedMapId = nextStageId;
            GameSessionConfig.SelectedActivityType = 0;
            GameSessionConfig.UseSessionInBattle = true;
            Time.timeScale = 1f;
            SceneLoadingOverlay.LoadScene(GameSessionConfig.BattleSceneName);
        }

        private void SpawnEndgameSpineVfx(SkeletonDataAsset vfxAsset, string overrideAnim = null)
        {
            if (_activeEndVfx != null) Destroy(_activeEndVfx);
            if (vfxAsset == null) return;

            _activeEndVfx = new GameObject($"EndgameSpineVFX_{vfxAsset.name}");
            _activeEndVfx.transform.position = new Vector3(0f, 1.8f, 0f);
            _activeEndVfx.transform.localScale = new Vector3(1.1f, 1.1f, 1f);

            var sk = _activeEndVfx.AddComponent<SkeletonAnimation>();
            sk.skeletonDataAsset = vfxAsset;
            sk.pmaVertexColors = false;
            sk.Initialize(true);

            var mr = _activeEndVfx.GetComponent<MeshRenderer>();
            if (mr != null)
            {
                mr.sortingLayerName = "UI";
                mr.sortingOrder = 500;
            }

            if (sk.state != null && sk.skeleton != null)
            {
                if (!string.IsNullOrEmpty(overrideAnim))
                {
                    var oa = sk.skeleton.Data.FindAnimation(overrideAnim);
                    if (oa != null) { sk.state.SetAnimation(0, oa, false); return; }
                }
                var startAnim = sk.skeleton.Data.FindAnimation("Start");
                var loopAnim = sk.skeleton.Data.FindAnimation("Loop");
                if (startAnim != null)
                {
                    sk.state.SetAnimation(0, startAnim, false);
                    if (loopAnim != null)
                        sk.state.AddAnimation(0, loopAnim, true, 0f);
                }
                else if (loopAnim != null)
                {
                    sk.state.SetAnimation(0, loopAnim, true);
                }
            }
        }
    }
}
