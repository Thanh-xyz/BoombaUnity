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
            string path = BoomBa.Core.BoomBaAssetPaths.ResolveAssetPath("Database", "vip_benefit.txt");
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

        public static bool TryClaimVipPackage(int vipLevel, out string summary)
        {
            summary = string.Empty;
            EnsureLoaded();
            if (vipLevel < 1 || _vipList == null || GetCurrentVipLevel() < vipLevel) return false;
            if (PlayerPrefs.GetInt(KeyVipClaimedPrefix + vipLevel, 0) == 1) return false;

            VipBenefitEntry entry = null;
            for (int i = 0; i < _vipList.Count; i++)
            {
                if (_vipList[i].vip == vipLevel) { entry = _vipList[i]; break; }
            }
            if (entry == null || entry.gift == null || entry.gift.Length == 0) return false;

            // Authentic APK RewardModel stream encoding:
            // 2-int currency/scalar types: 1=Gold, 2=Gem, 5=Trophy, 6=UserEXP -> [type, amount]
            // 3-int item/unit types: 3=Consume, 4=Skin, 7=Bomb, 8=Material, 9=Fruit, 10=PetFrag,
            //   11=CosmeticFrag, 12=Pet, 13=HeroExp, 17=Hero, 20=Gadget, 26=UFO -> [type, id, qty]
            var received = new List<string>();
            bool hasUnsupportedReward = false;
            int idx = 0;
            while (idx < entry.gift.Length)
            {
                int type = entry.gift[idx];
                if (type == 1 || type == 2 || type == 5 || type == 6)
                {
                    if (idx + 1 >= entry.gift.Length) break;
                    int amount = entry.gift[idx + 1];
                    idx += 2;
                    if (amount <= 0) continue;
                    if (type == 1)
                    {
                        PlayerEconomy.AddGold(amount);
                        received.Add($"{amount:N0} Vàng");
                    }
                    else if (type == 2)
                    {
                        PlayerEconomy.AddGem(amount);
                        received.Add($"{amount:N0} Gem");
                    }
                    else if (type == 5)
                    {
                        PlayerPrefs.SetInt("BoomBa_Trophies", Mathf.Max(0, PlayerPrefs.GetInt("BoomBa_Trophies", 0) + amount));
                        received.Add($"{amount:N0} Cúp");
                    }
                    else
                    {
                        PlayerEconomy.AddUserExp(amount);
                        received.Add($"{amount:N0} EXP");
                    }
                }
                else
                {
                    if (idx + 2 >= entry.gift.Length) break;
                    int id = entry.gift[idx + 1];
                    int qty = entry.gift[idx + 2];
                    idx += 3;
                    if (qty <= 0) continue;
                    switch (type)
                    {
                        case 3:
                            AddInventoryQuantity($"BoomBa_ConsumeQty_{id}", qty);
                            received.Add($"Vật phẩm #{id} x{qty:N0}");
                            break;
                        case 4:
                            PlayerPrefs.SetInt($"BoomBa_SkinOwned_{id}", 1);
                            received.Add($"Trang phục #{id}");
                            break;
                        case 7:
                            PlayerPrefs.SetInt($"BoomBa_BombOwned_{id}", 1);
                            received.Add($"Bom #{id}");
                            break;
                        case 8:
                            AddInventoryQuantity($"BoomBa_MatQty_{id}", qty);
                            received.Add($"Nguyên liệu #{id} x{qty:N0}");
                            break;
                        case 9:
                            AddInventoryQuantity($"BoomBa_FruitQty_{id}", qty);
                            received.Add($"Trái cây #{id} x{qty:N0}");
                            break;
                        case 10:
                            AddInventoryQuantity($"BoomBa_PetFrag_{id}", qty);
                            received.Add($"Mảnh Pet #{id} x{qty:N0}");
                            break;
                        case 11:
                            AddInventoryQuantity($"BoomBa_CosmeticFrag_{id}", qty);
                            received.Add($"Mảnh Trang phục #{id} x{qty:N0}");
                            break;
                        case 12:
                            PlayerPrefs.SetInt($"BoomBa_PetOwned_{id}", 1);
                            received.Add($"Thú cưng #{id}");
                            break;
                        case 13:
                            PlayerEconomy.AddHeroExp(id, qty);
                            received.Add($"EXP Tướng #{id} +{qty:N0}");
                            break;
                        case 17:
                            PlayerPrefs.SetInt($"BoomBa_HeroOwned_{id}", 1);
                            received.Add($"Tướng #{id}");
                            break;
                        case 20:
                            PlayerPrefs.SetInt($"BoomBa_GadgetOwned_{id}", 1);
                            if (GadgetManager.GetGadgetLevel(id) <= 0)
                                PlayerPrefs.SetInt($"BoomBa_GadgetLv_{id}", 1);
                            received.Add($"Thiết bị #{id}");
                            break;
                        case 26:
                            PlayerPrefs.SetInt($"BoomBa_UfoOwned_{id}", 1);
                            received.Add($"UFO #{id}");
                            break;
                        default:
                            hasUnsupportedReward = true;
                            break;
                    }
                }
            }

            if (hasUnsupportedReward && received.Count == 0)
            {
                summary = "Quà VIP chưa được hỗ trợ";
                return false;
            }

            summary = received.Count > 0 ? string.Join(", ", received) : "Không có quà";
            if (!hasUnsupportedReward)
            {
                PlayerPrefs.SetInt(KeyVipClaimedPrefix + vipLevel, 1);
            }
            PlayerPrefs.Save();
            return !hasUnsupportedReward;
        }

        private static void AddInventoryQuantity(string key, int amount)
        {
            int current = Mathf.Max(0, PlayerPrefs.GetInt(key, 0));
            PlayerPrefs.SetInt(key, (int)Math.Min(int.MaxValue, (long)current + Math.Max(0, amount)));
        }

        public bool ClaimVipGift(int vipLevel)
        {
            if (!TryClaimVipPackage(vipLevel, out string summary)) return false;

            if (statusText != null) statusText.text = $"Đã nhận quà VIP {vipLevel}: {summary}";
            _lobby?.PlaySfxClip(getGoldClip);
            _lobby?.RefreshAll();
            // Keep the reward summary visible as claim feedback.
            return true;
        }
    }
}
