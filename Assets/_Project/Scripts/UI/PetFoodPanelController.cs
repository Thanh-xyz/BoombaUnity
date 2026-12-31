using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using BoomBa.Core;
using BoomBa.Data;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.UI
{
    [Serializable]
    public class PetFruitEntry
    {
        public int id;
        public string name;
        public int exp;
        public int rank;
    }

    public class PetFoodPanelController : MonoBehaviour
    {
        private const string KeyFruitQtyPrefix = "BoomBa_FruitQty_";
        private const string KeyPetExpPrefix = "BoomBa_PetExp_";
        public const int MaxPetLevel = 50;

        [Serializable] private class FruitWrapper { public PetFruitEntry[] items; }

        [Header("UI")]
        public Text petInfoText;
        public Image petPortraitImage;
        public Text petNameBadgeText;
        public Text petLevelBadgeText;
        public Image expFillImage;
        public Text expValueText;
        public Text hpValueText;
        public Text atkValueText;
        public Button[] fruitButtons;
        public Text[] fruitLabels;
        public Text pendingSummaryText;
        public Button confirmButton;
        public Button cancelButton;
        public Button closeButton;

        [Header("SFX")]
        public AudioClip levelUpClip;

        private static List<PetFruitEntry> _allFruits;
        private LobbySceneController _lobby;
        private readonly List<PetFruitEntry> _whitelisted = new List<PetFruitEntry>();
        private readonly Dictionary<int, int> _pendingUsed = new Dictionary<int, int>();
        private int _pendingExp;
        private int _fruitPage;

        public int PendingExp => _pendingExp;
        public int FruitPage => _fruitPage;

        public void NextFruitPage()
        {
            int slots = (fruitButtons != null && fruitButtons.Length > 0) ? fruitButtons.Length : 4;
            int totalPages = Mathf.Max(1, Mathf.CeilToInt((float)_whitelisted.Count / slots));
            _fruitPage = (_fruitPage + 1) % totalPages;
            RefreshView();
        }

        private static void EnsureFruitsLoaded()
        {
            if (_allFruits != null) return;
            _allFruits = new List<PetFruitEntry>();
            string path = BoomBa.Core.BoomBaAssetPaths.ResolveAssetPath("Database", "pet_fruit.txt");
            if (!File.Exists(path)) return;
            try
            {
                string raw = File.ReadAllText(path);
                if (raw.Length > 0 && raw[0] == '\uFEFF') raw = raw.Substring(1);
                raw = Regex.Replace(raw.Trim(), @"(:\s*)""(-?\d+)""", "$1$2");
                var w = JsonUtility.FromJson<FruitWrapper>("{\"items\":" + raw + "}");
                if (w != null && w.items != null) _allFruits.AddRange(w.items);
            }
            catch (Exception ex) { Debug.LogWarning($"[PetFood] pet_fruit.txt error: {ex.Message}"); }
        }

        public static int GetFruitQty(int fruitId) => PlayerPrefs.GetInt(KeyFruitQtyPrefix + fruitId, 10);
        private static void SetFruitQty(int fruitId, int qty) { PlayerPrefs.SetInt(KeyFruitQtyPrefix + fruitId, Mathf.Max(0, qty)); PlayerPrefs.Save(); }

        public void Initialize(LobbySceneController lobby)
        {
            _lobby = lobby;
            if (confirmButton != null) confirmButton.onClick.AddListener(() => ConfirmFeed());
            if (cancelButton != null) cancelButton.onClick.AddListener(() => CancelFeed());
            if (closeButton != null) closeButton.onClick.AddListener(() => { CancelFeed(); _lobby?.PlayClick(); _lobby?.CloseAllSubPanels(); });

            if (fruitButtons != null)
            {
                for (int i = 0; i < fruitButtons.Length; i++)
                {
                    int idx = i;
                    if (fruitButtons[idx] != null)
                        fruitButtons[idx].onClick.AddListener(() => QueueFeedFruitAtSlot(idx));
                }
            }
        }

        public void RefreshView()
        {
            EnsureFruitsLoaded();
            int petId = GameSessionConfig.SelectedPetId;
            if (petId <= 0)
            {
                _whitelisted.Clear();
                if (petInfoText != null) petInfoText.text = "Chưa trang bị thú cưng";
                if (petNameBadgeText != null) petNameBadgeText.text = "Không có";
                if (petLevelBadgeText != null) petLevelBadgeText.text = "0";
                if (expFillImage != null) expFillImage.fillAmount = 0f;
                if (expValueText != null) expValueText.text = "0/0";
                if (hpValueText != null) hpValueText.text = "0";
                if (atkValueText != null) atkValueText.text = "0";
                if (fruitButtons != null)
                {
                    for (int i = 0; i < fruitButtons.Length; i++)
                        if (fruitButtons[i] != null) fruitButtons[i].gameObject.SetActive(false);
                }
                if (pendingSummaryText != null) pendingSummaryText.text = "Hãy trang bị thú cưng trước khi cho ăn!";
                return;
            }
            var petDb = HeroDatabaseLoader.GetPetById(petId);

            _whitelisted.Clear();
            var allowedIds = new HashSet<int>();
            if (petDb != null && petDb.food != null && petDb.food.Length > 0)
            {
                foreach (int fid in petDb.food) allowedIds.Add(fid);
            }

            foreach (var f in _allFruits)
            {
                if (allowedIds.Count == 0 || allowedIds.Contains(f.id))
                    _whitelisted.Add(f);
            }

            int curLv = PlayerEconomy.GetPetLevel(petId);
            int curExp = PlayerPrefs.GetInt(KeyPetExpPrefix + petId, 0);
            SimulateLevelAfterFeed(curLv, curExp, _pendingExp, out int simLv, out int simExp);

            string pName = petDb != null ? petDb.name : $"Pet {petId}";
            long req = ExpPetUpLevelLong(simLv + 1);
            if (petInfoText != null)
                petInfoText.text = $"THÚ CƯNG: {pName}  |  Lv.{curLv} → Lv.{simLv} (Max {MaxPetLevel})  |  EXP: {simExp:N0}/{req:N0}";
            if (petNameBadgeText != null) petNameBadgeText.text = pName;
            if (petLevelBadgeText != null) petLevelBadgeText.text = simLv.ToString();
            if (expFillImage != null) expFillImage.fillAmount = Mathf.Clamp01((float)((double)simExp / Math.Max(1L, req)));
            if (expValueText != null) expValueText.text = _pendingExp > 0 ? $"{simExp:N0}/{req:N0} (+{_pendingExp:N0})" : $"{simExp:N0}/{req:N0}";
            BoomBa.Player.UnitStats.ComputePetStats(petDb, simLv, EquipPanelController.GetPetStar(petId), out int hpVal, out int atkVal);
            if (hpValueText != null) hpValueText.text = hpVal.ToString();
            if (atkValueText != null) atkValueText.text = atkVal.ToString();
            if (petPortraitImage != null && _lobby != null && _lobby.petCatalog != null && petId >= 1 && petId <= _lobby.petCatalog.Length && _lobby.petCatalog[petId - 1] != null)
            {
                petPortraitImage.sprite = _lobby.petCatalog[petId - 1].icon;
                petPortraitImage.preserveAspect = true;
            }

            if (fruitButtons != null)
            {
                int slots = fruitButtons.Length;
                int totalPages = Mathf.Max(1, Mathf.CeilToInt((float)_whitelisted.Count / Mathf.Max(1, slots)));
                _fruitPage = Mathf.Clamp(_fruitPage, 0, totalPages - 1);
                int startIdx = _fruitPage * slots;
                for (int i = 0; i < slots; i++)
                {
                    if (fruitButtons[i] == null) continue;
                    int listIdx = startIdx + i;
                    bool active = listIdx < _whitelisted.Count;
                    fruitButtons[i].gameObject.SetActive(active);
                    if (!active) continue;

                    var f = _whitelisted[listIdx];
                    _pendingUsed.TryGetValue(f.id, out int used);
                    int remaining = Mathf.Max(0, GetFruitQty(f.id) - used);
                    if (fruitLabels != null && i < fruitLabels.Length && fruitLabels[i] != null)
                        fruitLabels[i].text = $"{f.name.Trim()}\n+{f.exp:N0} EXP\nCòn: {remaining}";
                }
            }

            if (pendingSummaryText != null)
                pendingSummaryText.text = _pendingExp > 0
                    ? $"Đang cho ăn: +{_pendingExp:N0} EXP (Nhấn XÁC NHẬN để lưu, đóng cửa sổ để hủy)"
                    : "Chọn trái cây yêu thích để cho Pet ăn!";
        }

        private int _pendingPetId;

        public bool QueueFeedFruitAtSlot(int slotIdx)
        {
            int slots = (fruitButtons != null && fruitButtons.Length > 0) ? fruitButtons.Length : 4;
            int listIdx = _fruitPage * slots + slotIdx;
            if (slotIdx < 0 || listIdx < 0 || listIdx >= _whitelisted.Count) return false;
            int petId = GameSessionConfig.SelectedPetId;
            if (petId <= 0) return false;
            if (_pendingExp > 0 && _pendingPetId != petId)
            {
                _pendingUsed.Clear();
                _pendingExp = 0;
            }
            var f = _whitelisted[listIdx];
            _pendingUsed.TryGetValue(f.id, out int used);
            if (GetFruitQty(f.id) - used <= 0) return false;

            int curLv = PlayerEconomy.GetPetLevel(petId);
            int curExp = PlayerPrefs.GetInt(KeyPetExpPrefix + petId, 0);
            SimulateLevelAfterFeed(curLv, curExp, _pendingExp, out int simLv, out _);
            if (simLv >= MaxPetLevel) return false;

            _pendingPetId = petId;
            _pendingUsed[f.id] = used + 1;
            _pendingExp += f.exp;
            _lobby?.PlayClick();
            RefreshView();
            return true;
        }

        public bool ConfirmFeed()
        {
            if (_pendingExp <= 0) return false;
            int petId = GameSessionConfig.SelectedPetId;
            if (petId <= 0) { CancelFeed(); return false; }
            if (_pendingPetId != 0 && _pendingPetId != petId)
            {
                CancelFeed();
                return false;
            }
            int curLv = PlayerEconomy.GetPetLevel(petId);
            int curExp = PlayerPrefs.GetInt(KeyPetExpPrefix + petId, 0);

            SimulateLevelAfterFeed(curLv, curExp, _pendingExp, out int newLv, out int newExp);

            // Deduct committed fruits
            foreach (var kv in _pendingUsed)
                SetFruitQty(kv.Key, GetFruitQty(kv.Key) - kv.Value);

            PlayerPrefs.SetInt("BoomBa_PetLv_" + petId, newLv);
            PlayerPrefs.SetInt(KeyPetExpPrefix + petId, newExp);
            PlayerPrefs.Save();

            if (newLv > curLv) _lobby?.PlaySfxClip(levelUpClip);
            else _lobby?.PlayClick();

            _pendingUsed.Clear();
            _pendingExp = 0;
            _lobby?.RefreshAll();
            RefreshView();
            return true;
        }

        private void OnDisable()
        {
            CancelFeed();
        }

        public void CancelFeed()
        {
            _pendingUsed.Clear();
            _pendingExp = 0;
            RefreshView();
        }

        public static string GetFruitName(int fruitId)
        {
            EnsureFruitsLoaded();
            for (int i = 0; i < _allFruits.Count; i++)
            {
                if (_allFruits[i].id == fruitId && !string.IsNullOrWhiteSpace(_allFruits[i].name))
                    return _allFruits[i].name.Trim();
            }
            return $"Trái cây #{fruitId}";
        }

        public static long ExpPetUpLevelLong(int nextLvl)
        {
            int exp = Mathf.Clamp(nextLvl - 1, 0, 60);
            double val = 500.0 * Math.Pow(1.4, exp);
            return val >= long.MaxValue ? long.MaxValue : (long)Math.Round(val);
        }

        public static void SimulateLevelAfterFeed(int startLv, int startExp, int addExp, out int outLv, out int outExp)
        {
            outLv = Mathf.Clamp(startLv, 1, MaxPetLevel);
            long curExp = Math.Max(0L, (long)startExp + Math.Max(0, addExp));
            while (outLv < MaxPetLevel)
            {
                long req = ExpPetUpLevelLong(outLv + 1);
                if (req <= 0 || curExp < req) break;
                curExp -= req;
                outLv++;
            }
            if (outLv >= MaxPetLevel) curExp = 0;
            outExp = (int)Math.Min(int.MaxValue, Math.Max(0L, curExp));
        }
    }
}
