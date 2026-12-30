using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using BoomBa.Core;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.UI
{
    public class SlotMachinePanelController : MonoBehaviour
    {
        private const string KeyJackpot = "BoomBa_SlotJackpot";
        private const int MinBet = 10;
        private const int OffsetBet = 10;
        private const int MaxBet = 100;

        // Original 3-reel physics constants
        private const float InitSpeed = 3000f;
        private static readonly float[] Decels = { -789f, -639f, -489f };
        private const float SpeedFloor = 400f;
        private static readonly string[] DefaultSymbols =
        {
            "Pika Long", "UFO", "Số 7", "Chanh vàng", "BAR x3", "BAR x2", "BAR", "Pha lê", "Dưa xanh", "Kim cương"
        };

        [Header("UI")]
        public Text jackpotText;
        public Text[] reelTexts; // 3 reels
        public Text betText;
        public Text winText;
        public Text resultText;
        public Button minusBetButton;
        public Button plusBetButton;
        public Button maxBetButton;
        public Button spinButton;
        public Button closeButton;
        public Button infoButton;
        public GameObject payTableRoot;
        public Button payTableCloseButton;
        public Button extendTopButton;
        public GameObject topDrawerRoot;
        public Image[] reelIconImages; // 9 images (3 reels x 3 rows)
        public Sprite[] slotItemSprites;
        public Sprite spinReadySprite;
        public Sprite spinBusySprite;

        [Header("5 Original SFX")]
        public AudioClip betClip;
        public AudioClip spinClip;
        public AudioClip resultClip;
        public AudioClip cashoutClip;
        public AudioClip stopReelClip;

        private LobbySceneController _lobby;
        private int _currentBet = MinBet;
        private bool _isSpinning;
        private readonly List<string> _symbols = new List<string>(DefaultSymbols);

        public int CurrentBet => _currentBet;
        public bool IsSpinning => _isSpinning;
        public int JackpotPool
        {
            get => PlayerPrefs.GetInt(KeyJackpot, 5000);
            private set { PlayerPrefs.SetInt(KeyJackpot, Mathf.Max(5000, value)); PlayerPrefs.Save(); }
        }

        public void Initialize(LobbySceneController lobby)
        {
            _lobby = lobby;
            if (minusBetButton != null) minusBetButton.onClick.AddListener(() => ChangeBet(-OffsetBet));
            if (plusBetButton != null) plusBetButton.onClick.AddListener(() => ChangeBet(OffsetBet));
            if (maxBetButton != null) maxBetButton.onClick.AddListener(SetMaxBet);
            if (spinButton != null) spinButton.onClick.AddListener(() => TrySpin());
            if (infoButton != null) infoButton.onClick.AddListener(() => { _lobby?.PlayClick(); if (payTableRoot != null) { payTableRoot.SetActive(true); payTableRoot.transform.SetAsLastSibling(); } });
            if (payTableCloseButton != null) payTableCloseButton.onClick.AddListener(() => { _lobby?.PlayClick(); if (payTableRoot != null) payTableRoot.SetActive(false); });
            if (extendTopButton != null) extendTopButton.onClick.AddListener(() => { _lobby?.PlayClick(); if (topDrawerRoot != null) topDrawerRoot.SetActive(!topDrawerRoot.activeSelf); });
            if (payTableRoot != null) payTableRoot.SetActive(false);
            if (topDrawerRoot != null) topDrawerRoot.SetActive(false);
            if (closeButton != null)
            {
                closeButton.onClick.AddListener(() =>
                {
                    if (_isSpinning) return;
                    _lobby?.PlayClick();
                    _lobby?.CloseAllSubPanels();
                });
            }
        }

        public void ChangeBet(int delta)
        {
            if (_isSpinning) return;
            _currentBet = Mathf.Clamp(_currentBet + delta, MinBet, MaxBet);
            _lobby?.PlaySfxClip(betClip);
            RefreshView();
        }

        public void SetMaxBet()
        {
            if (_isSpinning) return;
            _currentBet = MaxBet;
            _lobby?.PlaySfxClip(betClip);
            RefreshView();
        }

        public void RefreshView()
        {
            if (jackpotText != null) jackpotText.text = JackpotPool.ToString("N0");
            if (betText != null) betText.text = _currentBet.ToString();
            if (winText != null && string.IsNullOrEmpty(winText.text)) winText.text = "0";
            if (spinButton != null && spinReadySprite != null)
            {
                var im = spinButton.GetComponent<Image>();
                if (im != null) im.sprite = _isSpinning && spinBusySprite != null ? spinBusySprite : spinReadySprite;
            }
            if (reelIconImages != null && slotItemSprites != null && slotItemSprites.Length > 0)
            {
                for (int i = 0; i < reelIconImages.Length; i++)
                {
                    if (reelIconImages[i] != null && reelIconImages[i].sprite == null)
                    {
                        reelIconImages[i].sprite = slotItemSprites[i % slotItemSprites.Length];
                        reelIconImages[i].preserveAspect = true;
                    }
                }
            }
        }

        public bool TrySpin()
        {
            if (_isSpinning) return false;
            if (!PlayerEconomy.TrySpendGem(_currentBet))
            {
                if (resultText != null) resultText.text = $"Không đủ {_currentBet} Gem!";
                return false;
            }
            JackpotPool += Mathf.Max(1, _currentBet / 2);
            _lobby?.RefreshAll();
            StartCoroutine(SpinReelsRoutine());
            return true;
        }

        private IEnumerator SpinReelsRoutine()
        {
            _isSpinning = true;
            _lobby?.PlaySfxClip(spinClip);
            if (resultText != null) resultText.text = "Đang quay 3 cuộn...";

            int[] finalIdx =
            {
                UnityEngine.Random.Range(0, _symbols.Count),
                UnityEngine.Random.Range(0, _symbols.Count),
                UnityEngine.Random.Range(0, _symbols.Count)
            };

            float[] speeds = { InitSpeed, InitSpeed, InitSpeed };
            float[] offsets = { 0f, 0f, 0f };
            bool[] stopped = { false, false, false };

            while (!stopped[0] || !stopped[1] || !stopped[2])
            {
                float dt = Time.deltaTime;
                for (int r = 0; r < 3; r++)
                {
                    if (stopped[r]) continue;
                    speeds[r] = Mathf.Max(SpeedFloor, speeds[r] + Decels[r] * dt);
                    offsets[r] += speeds[r] * dt;
                    int sym = Mathf.FloorToInt(offsets[r] / 120f) % _symbols.Count;
                    if (reelTexts != null && r < reelTexts.Length && reelTexts[r] != null)
                        reelTexts[r].text = _symbols[sym];
                    UpdateReelColumnIcons(r, sym);

                    if (speeds[r] <= SpeedFloor + 1f)
                    {
                        stopped[r] = true;
                        if (reelTexts != null && r < reelTexts.Length && reelTexts[r] != null)
                            reelTexts[r].text = _symbols[finalIdx[r]];
                        UpdateReelColumnIcons(r, finalIdx[r]);
                        _lobby?.PlaySfxClip(stopReelClip);
                    }
                }
                yield return null;
            }

            // Evaluate win using float counter (avoids RoundToInt == 0 bug)
            float gemWinFloat = 0f;
            if (finalIdx[0] == finalIdx[1] && finalIdx[1] == finalIdx[2])
            {
                gemWinFloat = (finalIdx[0] == 0) ? JackpotPool : (_currentBet * 5f);
                if (finalIdx[0] == 0) JackpotPool = 5000;
            }
            else if (finalIdx[0] == finalIdx[1] || finalIdx[1] == finalIdx[2] || finalIdx[0] == finalIdx[2])
            {
                gemWinFloat = _currentBet * 1.5f;
            }

            int gemWin = Mathf.CeilToInt(gemWinFloat);
            if (winText != null) winText.text = gemWin.ToString("N0");
            if (gemWin > 0)
            {
                PlayerEconomy.AddGem(gemWin);
                _lobby?.PlaySfxClip(cashoutClip != null ? cashoutClip : resultClip);
                if (resultText != null) resultText.text = $"THẮNG LỚN! +{gemWin:N0} Gem!";
            }
            else
            {
                _lobby?.PlaySfxClip(resultClip);
                if (resultText != null) resultText.text = "Chúc bạn may mắn lần sau!";
            }

            _isSpinning = false;
            _lobby?.RefreshAll();
            RefreshView();
        }

        public void UpdateReelColumnIcons(int reelIndex, int centerSymbolIdx)
        {
            if (reelIconImages == null || slotItemSprites == null || slotItemSprites.Length == 0) return;
            int n = slotItemSprites.Length;
            for (int row = 0; row < 3; row++)
            {
                int idx = reelIndex * 3 + row;
                if (idx >= 0 && idx < reelIconImages.Length && reelIconImages[idx] != null)
                {
                    int spIdx = ((centerSymbolIdx + row - 1) % n + n) % n;
                    reelIconImages[idx].sprite = slotItemSprites[spIdx];
                    reelIconImages[idx].preserveAspect = true;
                }
            }
        }
    }
}
