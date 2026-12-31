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

        [Serializable]
        private class SlotMachineData { public SlotSymbol[] data; public PayEntry[] payTable; }
        [Serializable]
        private class SlotSymbol { public int id; public string name; }
        [Serializable]
        private class PayEntry { public int[] groups; public int unitWin; }
        private static readonly Dictionary<int, int> PayMultipliers = new Dictionary<int, int>();
        private static bool _payTableLoaded;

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

        private void Awake()
        {
            LoadSlotMachineData();
        }

        private void LoadSlotMachineData()
        {
            try
            {
                string path = BoomBaAssetPaths.ResolveAssetPath("Database", "slot_machine.txt");
                if (!File.Exists(path)) return;
                SlotMachineData data = JsonUtility.FromJson<SlotMachineData>(File.ReadAllText(path).Replace("\"pay-table\"", "\"payTable\"").Replace("\"unit-win\"", "\"unitWin\""));
                if (data == null) return;
                if (data.data != null && data.data.Length > 0)
                {
                    var loadedSymbols = new List<string>();
                    Array.Sort(data.data, (a, b) => a.id.CompareTo(b.id));
                    foreach (SlotSymbol symbol in data.data)
                        if (symbol != null && !string.IsNullOrEmpty(symbol.name)) loadedSymbols.Add(symbol.name.Replace("\\n", "\n"));
                    if (loadedSymbols.Count > 0) { _symbols.Clear(); _symbols.AddRange(loadedSymbols); }
                }
                if (!_payTableLoaded && data.payTable != null)
                    foreach (PayEntry entry in data.payTable)
                        if (entry != null && entry.groups != null && entry.groups.Length >= 1 && entry.groups.Length <= 3)
                            PayMultipliers[EncodeGroups(entry.groups)] = Mathf.Max(0, entry.unitWin);
                _payTableLoaded = true;
            }
            catch (IOException) { }
            catch (ArgumentException) { }
        }

        private static int EncodeGroups(int[] groups)
        {
            int encoded = groups.Length;
            for (int i = 0; i < groups.Length; i++) encoded = encoded * 11 + groups[i];
            return encoded;
        }

        public static int EvaluatePayMultiplier(int s0, int s1, int s2)
        {
            if (! _payTableLoaded) LoadStaticPayTable();
            int[] spins = { s0, s1, s2 };
            int best = 0;
            EvaluateWildcards(spins, 0, ref best);
            return best;
        }

        private static void LoadStaticPayTable()
        {
            _payTableLoaded = true;
            try
            {
                string path = BoomBaAssetPaths.ResolveAssetPath("Database", "slot_machine.txt");
                if (!File.Exists(path)) return;
                SlotMachineData data = JsonUtility.FromJson<SlotMachineData>(File.ReadAllText(path).Replace("\"pay-table\"", "\"payTable\"").Replace("\"unit-win\"", "\"unitWin\""));
                if (data?.payTable == null) return;
                foreach (PayEntry entry in data.payTable)
                    if (entry?.groups != null && entry.groups.Length >= 1 && entry.groups.Length <= 3)
                        PayMultipliers[EncodeGroups(entry.groups)] = Mathf.Max(0, entry.unitWin);
            }
            catch (IOException) { }
            catch (ArgumentException) { }
        }

        private static void EvaluateWildcards(int[] spins, int index, ref int best)
        {
            if (index == spins.Length)
            {
                for (int count = 3; count >= 1; count--)
                {
                    int id = spins[0];
                    if (count == 3 && spins[1] == id && spins[2] == id && PayMultipliers.TryGetValue(EncodeGroups(new[] { id, id, id }), out int triple))
                { best = Math.Max(best, triple); return; }
                int tenCount = (spins[0] == 10 ? 1 : 0) + (spins[1] == 10 ? 1 : 0) + (spins[2] == 10 ? 1 : 0);
                if (count == 2 && tenCount >= 2 && PayMultipliers.TryGetValue(EncodeGroups(new[] { 10, 10 }), out int pair))
                { best = Math.Max(best, pair); return; }
                if (count == 1 && tenCount >= 1 && PayMultipliers.TryGetValue(EncodeGroups(new[] { 10 }), out int single))
                { best = Math.Max(best, single); return; }
                }
                return;
            }
            if (spins[index] != -1) { EvaluateWildcards(spins, index + 1, ref best); return; }
            for (int id = 1; id <= 10; id++)
            {
                spins[index] = id;
                EvaluateWildcards(spins, index + 1, ref best);
            }
            spins[index] = -1;
        }

        public int CurrentBet => _currentBet;
        public bool IsSpinning => _isSpinning;

        private AudioSource _spinLoopSource;

        private void StopSpinLoopAudio()
        {
            if (_spinLoopSource != null && _spinLoopSource.isPlaying)
                _spinLoopSource.Stop();
            _lobby?.StopSfx();
        }

        private void StartSpinLoopAudio()
        {
            if (spinClip == null) return;
            if (_spinLoopSource == null)
            {
                _spinLoopSource = gameObject.AddComponent<AudioSource>();
                _spinLoopSource.playOnAwake = false;
                _spinLoopSource.loop = true;
            }
            _spinLoopSource.clip = spinClip;
            _spinLoopSource.loop = true;
            _spinLoopSource.Play();
        }

        private void OnDisable()
        {
            StopAllCoroutines();
            _isSpinning = false;
            StopSpinLoopAudio();
        }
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
            StartSpinLoopAudio();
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

            StopSpinLoopAudio();

            int[] payIds = { finalIdx[0] + 1, finalIdx[1] + 1, finalIdx[2] + 1 };
            int multiplier = EvaluatePayMultiplier(payIds[0], payIds[1], payIds[2]);
            // Authentic APK slot_machine.txt: triple1 is jackpot sentinel (-1), triple2 pays bet * 500
            bool jackpot = payIds[0] == 1 && payIds[1] == 1 && payIds[2] == 1;
            int gemWin = jackpot ? JackpotPool : _currentBet * multiplier;
            if (jackpot) JackpotPool = 5000;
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
