using BoomBa.Core;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.UI
{
    public class WorldBossPanelController : MonoBehaviour
    {
        [Header("UI")]
        public Text infoText;
        public Text attemptsLabelText;
        public Text timerText;
        public Text leaderboardText;
        public Button startBossButton;
        public Button addAttemptButton;
        public Button infoRewardButton;
        public GameObject rewardPopupRoot;
        public Button rewardCloseButton;
        public Button closeButton;

        private LobbySceneController _lobby;
        private float _countdownSeconds = -1f;
        private int _lastDisplayedSec = -1;

        public void Initialize(LobbySceneController lobby)
        {
            _lobby = lobby;
            if (startBossButton != null) startBossButton.onClick.AddListener(OnStartWorldBoss);
            if (closeButton != null) closeButton.onClick.AddListener(() => { _lobby?.PlayClick(); _lobby?.CloseAllSubPanels(); });
            if (infoRewardButton != null)
                infoRewardButton.onClick.AddListener(() =>
                {
                    _lobby?.PlayClick();
                    if (rewardPopupRoot != null) { rewardPopupRoot.SetActive(true); rewardPopupRoot.transform.SetAsLastSibling(); }
                });
            if (rewardCloseButton != null)
                rewardCloseButton.onClick.AddListener(() =>
                {
                    _lobby?.PlayClick();
                    if (rewardPopupRoot != null) rewardPopupRoot.SetActive(false);
                });
            if (addAttemptButton != null)
                addAttemptButton.onClick.AddListener(OnBuyAttempt);
            if (rewardPopupRoot != null) rewardPopupRoot.SetActive(false);
        }

        private void EnsureCountdownInitialized()
        {
            if (_countdownSeconds > 0f) return;
            var now = System.DateTime.Now;
            int rem = (59 - now.Minute) * 60 + (59 - now.Second);
            _countdownSeconds = Mathf.Max(60f, rem);
            _lastDisplayedSec = -1;
        }

        private void Update()
        {
            if (!gameObject.activeInHierarchy) return;
            EnsureCountdownInitialized();
            _countdownSeconds -= Time.unscaledDeltaTime;
            if (_countdownSeconds <= 0f)
                _countdownSeconds = 3600f;
            UpdateTimerDisplay();
        }

        private void UpdateTimerDisplay()
        {
            if (timerText == null) return;
            int total = Mathf.Max(0, Mathf.FloorToInt(_countdownSeconds));
            if (total == _lastDisplayedSec) return;
            _lastDisplayedSec = total;
            int h = total / 3600;
            int m = (total % 3600) / 60;
            int s = total % 60;
            timerText.text = $"{h:00}:{m:00}:{s:00}";
        }

        public void OnBuyAttempt()
        {
            _lobby?.PlayClick();
            if (PlayerEconomy.TrySpendGem(WorldBossManager.BuyAttemptGemCost))
            {
                WorldBossManager.AddAttempts(1);
                RefreshView();
                _lobby?.RefreshAll();
                if (infoText != null)
                    infoText.text = $"Đã mua +1 lượt Boss Thế Giới (-{WorldBossManager.BuyAttemptGemCost} Gem)!";
            }
            else
            {
                if (infoText != null)
                    infoText.text = $"Không đủ {WorldBossManager.BuyAttemptGemCost} Kim Cương để mua thêm lượt!";
            }
        }

        public void RefreshView()
        {
            EnsureCountdownInitialized();
            _lastDisplayedSec = -1;
            UpdateTimerDisplay();

            if (attemptsLabelText != null)
                attemptsLabelText.text = $"Lượt: {WorldBossManager.AttemptsLeft}/3";
            if (infoText != null)
            {
                infoText.text = $"Đua sát thương 60s • Boss HP: 50,000 • Kỷ lục: {WorldBossManager.BestDamage:N0} DMG";
            }

            if (leaderboardText != null)
            {
                var top5 = WorldBossManager.GetTop5();
                var sb = new System.Text.StringBuilder();
                for (int i = 0; i < top5.Count; i++)
                    sb.AppendLine($"   #{i + 1}   {top5[i].playerName,-16}   {top5[i].damage:N0} DMG");
                leaderboardText.text = sb.ToString();
            }
        }

        public void OnStartWorldBoss()
        {
            if (!WorldBossManager.ConsumeAttempt())
            {
                if (infoText != null) infoText.text = "Bạn đã hết lượt đánh Boss Thế Giới hôm nay!";
                return;
            }
            WorldBossManager.ResetSessionDamage();
            GameSessionConfig.SelectedCampaignStageId = 200; // World Boss mode
            GameSessionConfig.SelectedMode = 1;
            GameSessionConfig.SelectedMapId = 1041; // Volcano arena
            _lobby?.EnterBattle();
        }
    }
}
