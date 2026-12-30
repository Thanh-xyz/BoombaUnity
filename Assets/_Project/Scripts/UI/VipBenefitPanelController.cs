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
    public class VipBenefitEntry
    {
        public int vip;
        public int gem;
        public int numBuyGold;
        public int numBuyEnergy;
        public int bonusEnergyMax;
        public int numMaxFriends;
        public int numRevivalBoss;
        public int numJoinMapGold;
        public int numJoinMapMaterial;
        public int resetMapAdventure;
        public int[] gift;
    }

    public class VipBenefitPanelController : MonoBehaviour
    {
        private const string KeyVipClaimedPrefix = "BoomBa_VipClaimed_";

        [Serializable] private class VipWrapper { public VipBenefitEntry[] items; }

        [Header("UI")]
        public Text headerText;
        public Text benefitsText;
        public Text statusText;
        public Button prevVipButton;
        public Button nextVipButton;
        public Button claimGiftButton;
        public Button closeButton;

        [Header("SFX")]
        public AudioClip getGoldClip;

        private static List<VipBenefitEntry> _vipList;
        private LobbySceneController _lobby;
        private int _viewingVip = 1;

        private static readonly Color VipGoldColor = new Color(0.992f, 0.898f, 0.286f, 1f); // #FDE549

        private static void EnsureLoaded()
        {
            if (_vipList != null) return;
            _vipList = new List<VipBenefitEntry>();
            string path = Path.Combine(Application.dataPath, "BoomBaAssets", "Database", "vip_benefit.txt");
            if (!File.Exists(path)) return;
            try
            {
                string raw = File.ReadAllText(path);
                if (raw.Length > 0 && raw[0] == '\uFEFF') raw = raw.Substring(1);
                raw = Regex.Replace(raw.Trim(), @"(:\s*)""(-?\d+)""", "$1$2");
                var w = JsonUtility.FromJson<VipWrapper>("{\"items\":" + raw + "}");
                if (w != null && w.items != null) _vipList.AddRange(w.items);
            }
            catch (Exception ex) { Debug.LogWarning($"[VipBenefit] vip_benefit.txt error: {ex.Message}"); }
        }

        public static int GetCurrentVipLevel()
        {
            EnsureLoaded();
            int spent = PlayerEconomy.TotalGemSpent;
            int vip = 0;
            for (int i = 0; i < _vipList.Count; i++)
            {
                if (spent >= _vipList[i].gem) vip = _vipList[i].vip;
            }
            return vip;
        }

        public void Initialize(LobbySceneController lobby)
        {
            _lobby = lobby;
            if (prevVipButton != null) prevVipButton.onClick.AddListener(() => { _lobby?.PlayClick(); _viewingVip = Mathf.Max(1, _viewingVip - 1); RefreshView(); });
            if (nextVipButton != null) nextVipButton.onClick.AddListener(() => { _lobby?.PlayClick(); _viewingVip = Mathf.Min(Mathf.Max(1, _vipList != null ? _vipList.Count - 1 : 10), _viewingVip + 1); RefreshView(); });
            if (claimGiftButton != null) claimGiftButton.onClick.AddListener(() => ClaimVipGift(_viewingVip));
            if (closeButton != null) closeButton.onClick.AddListener(() => { _lobby?.PlayClick(); _lobby?.CloseAllSubPanels(); });
        }

        public void RefreshView()
        {
            EnsureLoaded();
            int curVip = GetCurrentVipLevel();
            if (_viewingVip < 1) _viewingVip = 1;

            VipBenefitEntry entry = null;
            for (int i = 0; i < _vipList.Count; i++)
                if (_vipList[i].vip == _viewingVip) { entry = _vipList[i]; break; }

            if (headerText != null)
            {
                headerText.color = VipGoldColor;
                headerText.text = $"QUYỀN LỢI VIP {_viewingVip}  (VIP hiện tại: VIP {curVip} — Đã tiêu: {PlayerEconomy.TotalGemSpent:N0} Gem)";
            }

            if (benefitsText != null && entry != null)
            {
                benefitsText.color = VipGoldColor;
                benefitsText.text =
                    $"1. Yêu cầu tiêu Gem: {entry.gem:N0} Gem\n" +
                    $"2. Số lần mua Vàng/ngày: {entry.numBuyGold}\n" +
                    $"3. Số lần mua Thể lực/ngày: {entry.numBuyEnergy}\n" +
                    $"4. Tăng Thể lực tối đa: +{entry.bonusEnergyMax}\n" +
                    $"5. Bạn bè tối đa: {entry.numMaxFriends}\n" +
                    $"6. Hồi sinh Boss: {entry.numRevivalBoss} lần\n" +
                    $"7. Lượt Phó bản Vàng / Nguyên liệu: {entry.numJoinMapGold} / {entry.numJoinMapMaterial}\n" +
                    $"8. Reset ải Thám hiểm: {entry.resetMapAdventure} lần";
            }

            bool claimed = PlayerPrefs.GetInt(KeyVipClaimedPrefix + _viewingVip, 0) == 1;
            if (statusText != null)
            {
                if (claimed) statusText.text = $"Bạn đã nhận quà VIP {_viewingVip} rồi!";
                else if (curVip >= _viewingVip) statusText.text = $"Đủ điều kiện! Nhấn NHẬN QUÀ VIP {_viewingVip} (1 lần/cấp).";
                else statusText.text = $"Tiêu thêm {(entry != null ? Mathf.Max(0, entry.gem - PlayerEconomy.TotalGemSpent) : 100)} Gem để mở khóa quà VIP {_viewingVip}.";
            }
        }

        public bool ClaimVipGift(int vipLevel)
        {
            EnsureLoaded();
            if (vipLevel < 1) return false;
            if (GetCurrentVipLevel() < vipLevel) return false;
            if (PlayerPrefs.GetInt(KeyVipClaimedPrefix + vipLevel, 0) == 1) return false;

            int goldGift = 50000 * vipLevel;
            for (int i = 0; i < _vipList.Count; i++)
            {
                if (_vipList[i].vip == vipLevel && _vipList[i].gift != null && _vipList[i].gift.Length >= 2 && _vipList[i].gift[0] == 1)
                    goldGift = _vipList[i].gift[1];
            }

            PlayerEconomy.AddGold(goldGift);
            PlayerPrefs.SetInt(KeyVipClaimedPrefix + vipLevel, 1);
            PlayerPrefs.Save();

            _lobby?.PlaySfxClip(getGoldClip);
            _lobby?.RefreshAll();
            RefreshView();
            return true;
        }
    }
}
