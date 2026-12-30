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
        private const int MaxPetLevel = 30;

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

        public int PendingExp => _pendingExp;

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
            int req = PlayerEconomy.ExpPetUpLevel(simLv + 1);
            if (petInfoText != null)
                petInfoText.text = $"THÚ CƯNG: {pName}  |  Lv.{curLv} → Lv.{simLv} (Max {MaxPetLevel})  |  EXP: {simExp}/{req}";
            if (petNameBadgeText != null) petNameBadgeText.text = pName;
            if (petLevelBadgeText != null) petLevelBadgeText.text = simLv.ToString();
            if (expFillImage != null) expFillImage.fillAmount = Mathf.Clamp01((float)simExp / Mathf.Max(1, req));
            if (expValueText != null) expValueText.text = _pendingExp > 0 ? $"{simExp}/{req} (+{_pendingExp})" : $"{simExp}/{req}";
            float starMult = 1f + (EquipPanelController.GetPetStar(petId) - 1) * 0.15f;
            if (hpValueText != null) hpValueText.text = Mathf.RoundToInt((petDb != null ? petDb.hp + (simLv - 1) * petDb.sHp : 45) * starMult).ToString();
            if (atkValueText != null) atkValueText.text = Mathf.RoundToInt((petDb != null ? petDb.atk + (simLv - 1) * petDb.sAtk : 55) * starMult).ToString();
            if (petPortraitImage != null && _lobby != null && _lobby.petCatalog != null && petId >= 1 && petId <= _lobby.petCatalog.Length && _lobby.petCatalog[petId - 1] != null)
            {
                petPortraitImage.sprite = _lobby.petCatalog[petId - 1].icon;
                petPortraitImage.preserveAspect = true;
            }

            if (fruitButtons != null)
            {
                for (int i = 0; i < fruitButtons.Length; i++)
                {
                    if (fruitButtons[i] == null) continue;
                    bool active = i < _whitelisted.Count;
                    fruitButtons[i].gameObject.SetActive(active);
                    if (!active) continue;

                    var f = _whitelisted[i];
                    _pendingUsed.TryGetValue(f.id, out int used);
                    int remaining = Mathf.Max(0, GetFruitQty(f.id) - used);
                    if (fruitLabels != null && i < fruitLabels.Length && fruitLabels[i] != null)
                        fruitLabels[i].text = $"{f.name.Trim()}\n+{f.exp} EXP\nCòn: {remaining}";
                }
            }

            if (pendingSummaryText != null)
                pendingSummaryText.text = _pendingExp > 0
                    ? $"Đang cho ăn: +{_pendingExp:N0} EXP (Nhấn XÁC NHẬN để lưu, HỦY để hoàn trả trái cây)"
                    : "Chọn trái cây hợp khẩu vị (pet.food) để cho Pet ăn!";
        }

        private int _pendingPetId;

        public bool QueueFeedFruitAtSlot(int slotIdx)
        {
            if (slotIdx < 0 || slotIdx >= _whitelisted.Count) return false;
            int petId = GameSessionConfig.SelectedPetId;
            if (_pendingExp > 0 && _pendingPetId != petId)
            {
                _pendingUsed.Clear();
                _pendingExp = 0;
            }
            var f = _whitelisted[slotIdx];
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

        public void CancelFeed()
        {
            _pendingUsed.Clear();
            _pendingExp = 0;
            RefreshView();
        }

        public static void SimulateLevelAfterFeed(int startLv, int startExp, int addExp, out int outLv, out int outExp)
        {
            outLv = Mathf.Clamp(startLv, 1, MaxPetLevel);
            outExp = Mathf.Max(0, startExp + addExp);
            // Strictly cap level < 30 inside while loop per spec!
            while (outLv < MaxPetLevel && outExp >= PlayerEconomy.ExpPetUpLevel(outLv + 1))
            {
                outExp -= PlayerEconomy.ExpPetUpLevel(outLv + 1);
                outLv++;
            }
            if (outLv >= MaxPetLevel) outExp = 0;
        }
    }
}
