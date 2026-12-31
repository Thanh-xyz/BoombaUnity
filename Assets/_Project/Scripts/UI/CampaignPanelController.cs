using BoomBa.Core;
using BoomBa.Monster;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.UI
{
    public class CampaignPanelController : MonoBehaviour
    {
        public static readonly (int bossId, int mapId, string label)[] FiveBossChallenges =
        {
            (3,  1,    "Ch0: Boss01"),
            (6,  1011, "Ch1: Boss Beast"),
            (15, 1021, "Ch2: Boss Dark"),
            (12, 1031, "Ch3: Boss04 Jelly"),
            (9,  1041, "Ch4: 03 Golem"),
        };

        [Header("Legacy / Shared")]
        public Text headerStarsText;
        public Button[] stageButtons;
        public Text[] stageLabels;
        public Button[] bossButtons;
        public Button closeButton;

        [Header("UI_05 Exact Island Map & PopupGateBoss")]
        public bool useExactYamlLayout;
        public GameObject islandMapRoot;
        public Button[] islandButtons;
        public Button islandCloseButton;
        public GameObject gateBossPopupRoot;
        public Button gateBackToMapButton;
        public Image[] gateStarImages; // 15 x 3 = 45 star images
        public Sprite starOffSprite;
        public Sprite starOnSprite;
        public Text selectedStageInfoText;
        public Text opponentInfoText;
        public Text selectedStageAttemptsText;
        public Text quickSweepTicketText;
        public Text staminaCostText;
        public Button quickSweep10Button;
        public Button quickSweep1Button;
        public Button attackStageButton;
        public Text gateFeedbackText;

        private LobbySceneController _lobby;
        private int _currentIslandIndex = 0;
        private int _selectedStageId = 1;
        private bool _isSuperMode;

        private void OnEnable()
        {
            SyncSuperModeFromSession();
        }

        private void SyncSuperModeFromSession()
        {
            bool isSuper = GameSessionConfig.IsSuperBossMode;
            if (_isSuperMode != isSuper)
            {
                int stageOffset = ((_selectedStageId - 1) % 10) + 1;
                _isSuperMode = isSuper;
                _selectedStageId = GetBaseStageId(_currentIslandIndex, _isSuperMode) + stageOffset;
            }
            else
            {
                _isSuperMode = isSuper;
            }
        }

        public static int GetBaseStageId(int islandIdx, bool isSuper)
        {
            return (isSuper ? 1000 : 0) + Mathf.Clamp(islandIdx, 0, 6) * 10;
        }

        public static bool IsStageUnlocked(int stageId)
        {
            return (stageId >= 1001)
                ? (stageId <= GameSessionConfig.SuperCampaignUnlockedStage)
                : (stageId <= GameSessionConfig.CampaignUnlockedStage);
        }

        public void Initialize(LobbySceneController lobby)
        {
            _lobby = lobby;
            if (closeButton != null)
                closeButton.onClick.AddListener(() => { _lobby?.PlayClick(); _lobby?.CloseAllSubPanels(); });
            if (islandCloseButton != null)
                islandCloseButton.onClick.AddListener(() => { _lobby?.PlayClick(); _lobby?.CloseAllSubPanels(); });
            if (gateBackToMapButton != null)
                gateBackToMapButton.onClick.AddListener(ShowIslandMap);

            if (islandButtons != null)
            {
                for (int i = 0; i < islandButtons.Length; i++)
                {
                    int islandIdx = i;
                    if (islandButtons[islandIdx] != null)
                        islandButtons[islandIdx].onClick.AddListener(() => OpenGatePopupForIsland(islandIdx));
                }
            }

            if (stageButtons != null)
            {
                for (int i = 0; i < stageButtons.Length; i++)
                {
                    int slotIdx = i;
                    if (stageButtons[i] != null)
                    {
                        stageButtons[i].onClick.AddListener(() =>
                        {
                            int stageId = GetBaseStageId(_currentIslandIndex, GameSessionConfig.IsSuperBossMode) + slotIdx + 1;
                            if (useExactYamlLayout) SelectStage(stageId);
                            else StartCampaignStage(stageId);
                        });
                    }
                }
            }

            if (quickSweep1Button != null) quickSweep1Button.onClick.AddListener(() => QuickSweep(1));
            if (quickSweep10Button != null) quickSweep10Button.onClick.AddListener(() => QuickSweep(10));
            if (attackStageButton != null) attackStageButton.onClick.AddListener(() => StartCampaignStage(_selectedStageId));

            if (bossButtons != null)
            {
                for (int i = 0; i < bossButtons.Length && i < FiveBossChallenges.Length; i++)
                {
                    int idx = i;
                    if (bossButtons[idx] != null)
                        bossButtons[idx].onClick.AddListener(() => StartBossChallenge(idx));
                }
            }
        }

        public void ShowIslandMap()
        {
            _lobby?.PlayClick();
            if (islandMapRoot != null) islandMapRoot.SetActive(true);
            if (gateBossPopupRoot != null) gateBossPopupRoot.SetActive(false);
        }

        public void OpenGatePopupForIsland(int islandIdx)
        {
            _lobby?.PlayClick();
            SyncSuperModeFromSession();
            _currentIslandIndex = Mathf.Clamp(islandIdx, 0, 6);
            if (islandMapRoot != null) islandMapRoot.SetActive(false);
            if (gateBossPopupRoot != null) gateBossPopupRoot.SetActive(true);
            _selectedStageId = GetBaseStageId(_currentIslandIndex, GameSessionConfig.IsSuperBossMode) + 1;
            RefreshView();
        }

        public void SelectStage(int stageId)
        {
            _lobby?.PlayClick();
            if ((stageId >= 1 && stageId <= 70) || (stageId >= 1001 && stageId <= 1070))
                _selectedStageId = stageId;
            RefreshView();
        }

        public static int GetStageAttemptsToday(int stageId)
        {
            string key = $"BoomBa_StageAttempts_{System.DateTime.Now:yyyyMMdd}_{stageId}";
            return PlayerPrefs.GetInt(key, 0);
        }

        private static void IncrementStageAttemptsToday(int stageId)
        {
            string key = $"BoomBa_StageAttempts_{System.DateTime.Now:yyyyMMdd}_{stageId}";
            PlayerPrefs.SetInt(key, PlayerPrefs.GetInt(key, 0) + 1);
            PlayerPrefs.Save();
        }

        public static int GetStageEnergyCost(int stageId)
        {
            var st = MonsterSpawner.GetStageData(stageId);
            if (st != null && st.energy > 0) return st.energy;
            return stageId >= 1001 ? 5 : 1;
        }

        public static int GetStageMaxAttempts(int stageId)
        {
            var st = MonsterSpawner.GetStageData(stageId);
            if (st != null) return st.times_atk; // -1 = unlimited
            return stageId >= 1001 ? 3 : -1;
        }

        public static bool TryPayStageEntry(int stageId, out string failure)
        {
            int maxAttempts = GetStageMaxAttempts(stageId);
            if (maxAttempts > 0 && GetStageAttemptsToday(stageId) >= maxAttempts)
            {
                failure = "Ải đã hết lượt đánh hôm nay!";
                return false;
            }
            if (!PlayerEconomy.TrySpendStamina(GetStageEnergyCost(stageId)))
            {
                failure = "Không đủ Thể lực để vào ải!";
                return false;
            }
            IncrementStageAttemptsToday(stageId);
            failure = null;
            return true;
        }

        public bool QuickSweep(int times)
        {
            _lobby?.PlayClick();
            if (times <= 0) return false;
            if (!IsStageUnlocked(_selectedStageId))
            {
                if (gateFeedbackText != null)
                    gateFeedbackText.text = $"Ải {_selectedStageId} chưa mở khóa!";
                return false;
            }
            if (GameSessionConfig.GetStageStars(_selectedStageId) < 3)
            {
                if (gateFeedbackText != null)
                    gateFeedbackText.text = $"Cần đạt 3 sao Ải {_selectedStageId} mới được Càn quét!";
                return false;
            }
            int maxAtt = GetStageMaxAttempts(_selectedStageId);
            if (maxAtt > 0)
            {
                int remAtt = Mathf.Max(0, maxAtt - GetStageAttemptsToday(_selectedStageId));
                if (remAtt < times)
                {
                    if (gateFeedbackText != null)
                        gateFeedbackText.text = $"Ải {_selectedStageId} chỉ còn {remAtt}/{maxAtt} lượt hôm nay!";
                    return false;
                }
            }
            int staminaNeed = times * GetStageEnergyCost(_selectedStageId);
            if (PlayerEconomy.SweepTickets < times)
            {
                if (gateFeedbackText != null)
                    gateFeedbackText.text = $"Không đủ Vé càn quét (cần {times}, hiện có {PlayerEconomy.SweepTickets})!";
                return false;
            }
            if (PlayerEconomy.Stamina < staminaNeed)
            {
                if (gateFeedbackText != null)
                    gateFeedbackText.text = $"Không đủ Thể lực (cần {staminaNeed}, hiện có {PlayerEconomy.Stamina})!";
                return false;
            }

            PlayerEconomy.TrySpendSweepTickets(times);
            PlayerEconomy.TrySpendStamina(staminaNeed);
            for (int t = 0; t < times; t++) IncrementStageAttemptsToday(_selectedStageId);
            var stData = MonsterSpawner.GetStageData(_selectedStageId);
            int perGold = (stData != null && stData.gold > 0) ? stData.gold : 1200;
            int perExp = (stData != null && stData.exp > 0) ? stData.exp : 60;
            int rewardGold = times * perGold;
            int rewardExp = times * perExp;
            PlayerEconomy.AddGold(rewardGold);
            PlayerEconomy.AddUserExp(rewardExp);

            // PACK_26: QuickSweep rolls & grants real stage drop_item fruits identical to manual clears
            var allDroppedFruits = new System.Collections.Generic.List<int>();
            for (int t = 0; t < times; t++)
            {
                var dropped = GameManager.RollStageFruitDrops(stData, UnityEngine.Random.value);
                if (dropped == null) continue;
                for (int d = 0; d < dropped.Count; d++)
                {
                    int fid = dropped[d];
                    string fruitKey = "BoomBa_FruitQty_" + fid;
                    PlayerPrefs.SetInt(fruitKey, PlayerPrefs.GetInt(fruitKey, 10) + 1);
                    allDroppedFruits.Add(fid);
                }
            }
            if (allDroppedFruits.Count > 0) PlayerPrefs.Save();
            string fruitSummary = GameManager.FormatFruitDropSummary(allDroppedFruits);

            _lobby?.RefreshAll();
            RefreshView();
            if (gateFeedbackText != null)
            {
                string extra = !string.IsNullOrEmpty(fruitSummary) ? $"  •  Rơi: {fruitSummary}" : "";
                gateFeedbackText.text = $"Càn quét x{times} Ải {_selectedStageId} thành công! +{rewardGold:N0} Gold, +{rewardExp} EXP{extra}";
            }
            return true;
        }

        public void RefreshView()
        {
            SyncSuperModeFromSession();
            bool isSuper = _isSuperMode;
            int baseId = GetBaseStageId(_currentIslandIndex, isSuper);
            if (headerStarsText != null)
            {
                bool showGateHeader = (gateBossPopupRoot != null && gateBossPopupRoot.activeSelf);
                headerStarsText.gameObject.SetActive(showGateHeader);
                if (showGateHeader)
                    headerStarsText.text = $"CHIẾN DỊCH PvE ({GameSessionConfig.GetIslandTotalStars(_currentIslandIndex, isSuper)}/30 ★)";
            }

            if (useExactYamlLayout && islandMapRoot != null && gateBossPopupRoot != null && !islandMapRoot.activeSelf && !gateBossPopupRoot.activeSelf)
            {
                islandMapRoot.SetActive(true);
                gateBossPopupRoot.SetActive(false);
            }

            if (stageButtons != null)
            {
                for (int i = 0; i < stageButtons.Length; i++)
                {
                    if (stageButtons[i] == null) continue;
                    if (useExactYamlLayout && i >= 10)
                    {
                        stageButtons[i].gameObject.SetActive(false);
                        continue;
                    }
                    stageButtons[i].gameObject.SetActive(true);

                    int st = baseId + i + 1;
                    bool isUnlocked = IsStageUnlocked(st);
                    int stars = GameSessionConfig.GetStageStars(st);
                    bool isBoss = (st % 10 == 0);
                    var stData = MonsterSpawner.GetStageData(st);
                    string stName = (stData != null && !string.IsNullOrEmpty(stData.name)) ? stData.name : $"Ải {st}";

                    if (stageLabels != null && i < stageLabels.Length && stageLabels[i] != null)
                    {
                        string prefix = isBoss ? $"BOSS {stName}" : stName;
                        stageLabels[i].text = isUnlocked ? prefix : $"{prefix} (Khóa)";
                    }

                    if (gateStarImages != null && gateStarImages.Length >= (i + 1) * 3)
                    {
                        for (int s = 0; s < 3; s++)
                        {
                            var si = gateStarImages[i * 3 + s];
                            if (si != null)
                            {
                                si.sprite = (s < stars && starOnSprite != null) ? starOnSprite : starOffSprite;
                                si.preserveAspect = true;
                            }
                        }
                    }

                    var img = stageButtons[i].GetComponent<Image>();
                    if (img != null)
                        img.color = (_selectedStageId == st && useExactYamlLayout)
                            ? new Color(1f, 0.92f, 0.55f, 1f)
                            : (!isUnlocked ? new Color(0.62f, 0.62f, 0.62f, 0.85f) : Color.white);
                }
            }

            var selData = MonsterSpawner.GetStageData(_selectedStageId);
            if (selectedStageInfoText != null)
                selectedStageInfoText.text = $"{(selData != null && !string.IsNullOrEmpty(selData.name) ? selData.name : $"Ải {_selectedStageId}")} ({(isSuper ? "Siêu Khó" : "Thường")})";
            if (opponentInfoText != null)
            {
                string stName = (selData != null && !string.IsNullOrEmpty(selData.name)) ? selData.name : $"Ải {_selectedStageId}";
                int mCount = (selData != null && selData.data_monster != null) ? selData.data_monster.Length : 2;
                bool isBossSt = (_selectedStageId % 10 == 0);
                opponentInfoText.text = isBossSt
                    ? $"BOSS {stName} ({mCount} quái)\nCẩn thận đòn Cuồng Nộ!"
                    : $"Đội hình {stName} ({mCount} quái)\nTận dụng khắc hệ +25% DMG";
            }
            int maxAttempts = GetStageMaxAttempts(_selectedStageId);
            if (quickSweep10Button != null)
                quickSweep10Button.gameObject.SetActive(maxAttempts <= 0 || maxAttempts >= 10);
            if (selectedStageAttemptsText != null)
                selectedStageAttemptsText.text = maxAttempts < 0
                    ? $"Đã đánh {GetStageAttemptsToday(_selectedStageId)} lần (Không giới hạn)"
                    : $"Đã đánh {GetStageAttemptsToday(_selectedStageId)}/{maxAttempts} lần";
            if (quickSweepTicketText != null)
                quickSweepTicketText.text = PlayerEconomy.SweepTickets.ToString();
            if (staminaCostText != null)
                staminaCostText.text = GetStageEnergyCost(_selectedStageId).ToString();
        }

        public void StartCampaignStage(int stageId)
        {
            if (!IsStageUnlocked(stageId))
            {
                if (gateFeedbackText != null)
                    gateFeedbackText.text = $"Ải {stageId} chưa mở khóa! Hãy hoàn thành ải trước đó.";
                return;
            }
            if (!TryPayStageEntry(stageId, out string failure))
            {
                if (gateFeedbackText != null)
                    gateFeedbackText.text = failure;
                return;
            }
            GameSessionConfig.SelectedActivityType = 0;
            GameSessionConfig.SelectedCampaignStageId = stageId;
            GameSessionConfig.SelectedMode = 1;
            GameSessionConfig.SelectedMapId = stageId;
            _lobby?.EnterBattle();
        }

        public void StartBossChallenge(int bossIndex)
        {
            if (bossIndex < 0 || bossIndex >= FiveBossChallenges.Length) return;
            var (bossId, mapId, _) = FiveBossChallenges[bossIndex];
            GameSessionConfig.SelectedCampaignStageId = 100 + bossId;
            GameSessionConfig.SelectedMode = 1;
            GameSessionConfig.SelectedMapId = mapId;
            _lobby?.EnterBattle();
        }
    }
}
