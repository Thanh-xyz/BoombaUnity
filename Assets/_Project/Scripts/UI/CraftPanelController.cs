using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using BoomBa.Core;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.UI
{
    [Serializable]
    public class MaterialDbEntry
    {
        public int id;
        public string name;
        public int point;
        public int rank;
        public int type;
    }

    public class CraftPanelController : MonoBehaviour
    {
        private const string KeyMatPrefix = "BoomBa_MatQty_";

        [Serializable] private class MatWrapper { public MaterialDbEntry[] items; }

        [Header("UI")]
        public Text inventoryText;
        public Text feedbackText;
        public Button craftTier1To2Button;
        public Button craftTier2To3Button;
        public Button buyTier1Button;
        public Button closeButton;

        [Header("SFX")]
        public AudioClip openChestClip;

        private static List<MaterialDbEntry> _materials;
        private LobbySceneController _lobby;

        private static void EnsureLoaded()
        {
            if (_materials != null) return;
            _materials = new List<MaterialDbEntry>();
            string path = BoomBa.Core.BoomBaAssetPaths.ResolveAssetPath("Database", "material.json");
            if (!File.Exists(path)) return;
            try
            {
                string raw = File.ReadAllText(path);
                if (raw.Length > 0 && raw[0] == '\uFEFF') raw = raw.Substring(1);
                raw = Regex.Replace(raw.Trim(), @"(:\s*)""(-?\d+)""", "$1$2");
                var w = JsonUtility.FromJson<MatWrapper>("{\"items\":" + raw + "}");
                if (w != null && w.items != null) _materials.AddRange(w.items);
            }
            catch (Exception ex) { Debug.LogWarning($"[CraftPanel] material.json error: {ex.Message}"); }
        }

        public static int GetMatQty(int tier) => PlayerPrefs.GetInt(KeyMatPrefix + tier, tier == 1 ? 9 : 0);
        private static void SetMatQty(int tier, int qty) { PlayerPrefs.SetInt(KeyMatPrefix + tier, Mathf.Max(0, qty)); PlayerPrefs.Save(); }

        public static void AddMatQty(int tier, int delta)
        {
            long sum = (long)GetMatQty(tier) + delta;
            int next = sum > int.MaxValue ? int.MaxValue : sum < int.MinValue ? int.MinValue : (int)sum;
            SetMatQty(tier, next);
        }

        public void Initialize(LobbySceneController lobby)
        {
            _lobby = lobby;
            if (craftTier1To2Button != null) craftTier1To2Button.onClick.AddListener(() => CraftTier(1));
            if (craftTier2To3Button != null) craftTier2To3Button.onClick.AddListener(() => CraftTier(2));
            if (buyTier1Button != null) buyTier1Button.onClick.AddListener(() => BuyTier1());
            if (closeButton != null) closeButton.onClick.AddListener(() => { _lobby?.PlayClick(); _lobby?.CloseAllSubPanels(); });
        }

        public void RefreshView()
        {
            EnsureLoaded();
            string n1 = _materials.Count > 0 ? _materials[0].name.Trim() : "Tinh thiết 1";
            string n2 = _materials.Count > 1 ? _materials[1].name.Trim() : "Tinh thiết 2";
            string n3 = _materials.Count > 2 ? _materials[2].name.Trim() : "Tinh thiết 3";

            if (inventoryText != null)
            {
                inventoryText.text =
                    $"KHO NGUYÊN LIỆU CHẾ TẠO:\n" +
                    $"• {n1} (Bậc 1): {GetMatQty(1)} cái\n" +
                    $"• {n2} (Bậc 2): {GetMatQty(2)} cái\n" +
                    $"• {n3} (Bậc 3): {GetMatQty(3)} cái";
            }
        }

        public bool CraftTier(int fromTier)
        {
            if (fromTier < 1 || fromTier > 2) return false;
            int have = GetMatQty(fromTier);
            if (have < 3)
            {
                if (feedbackText != null) { feedbackText.text = $"Cần ít nhất 3 nguyên liệu Bậc {fromTier}!"; feedbackText.color = new Color(1f, 0.35f, 0.35f, 1f); }
                return false;
            }
            SetMatQty(fromTier, have - 3);
            SetMatQty(fromTier + 1, GetMatQty(fromTier + 1) + 1);
            _lobby?.PlaySfxClip(openChestClip);
            if (feedbackText != null) { feedbackText.text = $"Chế tạo thành công! (3× Bậc {fromTier} → 1× Bậc {fromTier + 1})"; feedbackText.color = Color.green; }
            RefreshView();
            return true;
        }

        public bool BuyTier1()
        {
            if (!PlayerEconomy.TrySpendGold(3000))
            {
                if (feedbackText != null) { feedbackText.text = "Không đủ 3,000 Gold!"; feedbackText.color = new Color(1f, 0.35f, 0.35f, 1f); }
                return false;
            }
            SetMatQty(1, GetMatQty(1) + 3);
            _lobby?.PlayClick();
            if (feedbackText != null) { feedbackText.text = "Đã mua 3× Tinh thiết Bậc 1 (-3,000 Gold)!"; feedbackText.color = Color.yellow; }
            _lobby?.RefreshAll();
            RefreshView();
            return true;
        }
    }
}
