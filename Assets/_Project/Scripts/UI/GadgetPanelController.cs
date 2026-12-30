using BoomBa.Core;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.UI
{
    public class GadgetPanelController : MonoBehaviour
    {
        [Header("6 Slot UI")]
        public Button[] slotButtons;
        public Text[] slotLabels;
        public Image[] slotBgImages;
        public Sprite bgrUnlockedSprite;
        public Sprite bgrLockedSprite;

        [Header("Actions & Details")]
        public Text detailText;
        public Button equipToggleButton;
        public Button upgradeGadgetButton;
        public Button closeButton;

        [Header("SFX")]
        public AudioClip levelUpClip;

        private LobbySceneController _lobby;
        private int _selectedSlot = 0;

        public void Initialize(LobbySceneController lobby)
        {
            _lobby = lobby;
            if (closeButton != null)
                closeButton.onClick.AddListener(() => { _lobby?.PlayClick(); _lobby?.CloseAllSubPanels(); });

            if (slotButtons != null)
            {
                for (int i = 0; i < slotButtons.Length; i++)
                {
                    int idx = i;
                    if (slotButtons[idx] != null)
                        slotButtons[idx].onClick.AddListener(() => SelectSlot(idx));
                }
            }

            if (equipToggleButton != null)
                equipToggleButton.onClick.AddListener(() => ToggleEquipSelectedSlot());
            if (upgradeGadgetButton != null)
                upgradeGadgetButton.onClick.AddListener(() => UpgradeSelectedSlot());
        }

        public void SelectSlot(int slotIdx)
        {
            _lobby?.PlayClick();
            _selectedSlot = Mathf.Clamp(slotIdx, 0, 5);
            RefreshView();
        }

        public bool EquipGadgetInSlot(int slotIdx, int gadgetId)
        {
            bool ok = GadgetManager.EquipGadget(slotIdx, gadgetId);
            if (ok)
            {
                _selectedSlot = slotIdx;
                _lobby?.RefreshAll();
                RefreshView();
            }
            return ok;
        }

        public bool ToggleEquipSelectedSlot()
        {
            if (!GadgetManager.IsSlotUnlocked(_selectedSlot)) return false;
            int curId = GadgetManager.GetEquippedGadgetId(_selectedSlot);
            if (curId > 0)
            {
                GadgetManager.UnequipSlot(_selectedSlot);
            }
            else
            {
                // Equip gadget matching slot (Slot 0 -> id 1 Kính cận, etc.)
                int defaultId = _selectedSlot + 1;
                GadgetManager.EquipGadget(_selectedSlot, defaultId);
            }
            _lobby?.PlayClick();
            _lobby?.RefreshAll();
            RefreshView();
            return true;
        }

        public bool UpgradeSelectedSlot()
        {
            int curId = GadgetManager.GetEquippedGadgetId(_selectedSlot);
            if (curId <= 0) return false;
            if (GadgetManager.TryUpgradeGadget(curId, out int newLv, out int cost))
            {
                _lobby?.PlaySfxClip(levelUpClip);
                _lobby?.RefreshAll();
                RefreshView();
                if (detailText != null)
                    detailText.text += $"\nNâng cấp thành công lên Lv.{newLv}! (-{cost:N0} Gold)";
                return true;
            }
            return false;
        }

        public void RefreshView()
        {
            if (slotButtons != null)
            {
                for (int i = 0; i < slotButtons.Length && i < 6; i++)
                {
                    bool unlocked = GadgetManager.IsSlotUnlocked(i);
                    int unlockLv = GadgetManager.GetSlotUnlockLevel(i);
                    int eqId = GadgetManager.GetEquippedGadgetId(i);
                    var g = eqId > 0 ? GadgetManager.GetGadgetById(eqId) : null;

                    if (slotLabels != null && i < slotLabels.Length && slotLabels[i] != null)
                    {
                        if (!unlocked)
                            slotLabels[i].text = $"Ô {i + 1}\n[KHÓA Lv.{unlockLv}]";
                        else if (g != null)
                            slotLabels[i].text = $"Ô {i + 1}: {g.name}\nLv.{GadgetManager.GetGadgetLevel(eqId)}";
                        else
                            slotLabels[i].text = $"Ô {i + 1}\n[+ Gắn]";
                    }

                    if (slotBgImages != null && i < slotBgImages.Length && slotBgImages[i] != null)
                    {
                        if (bgrLockedSprite != null && bgrUnlockedSprite != null)
                            slotBgImages[i].sprite = unlocked ? bgrUnlockedSprite : bgrLockedSprite;
                        slotBgImages[i].color = (i == _selectedSlot) ? new Color(1f, 0.92f, 0.45f, 1f) : (unlocked ? Color.white : new Color(0.6f, 0.6f, 0.6f, 0.85f));
                    }
                }
            }

            bool selUnlocked = GadgetManager.IsSlotUnlocked(_selectedSlot);
            int selId = GadgetManager.GetEquippedGadgetId(_selectedSlot);
            var selG = selId > 0 ? GadgetManager.GetGadgetById(selId) : null;

            if (detailText != null)
            {
                if (!selUnlocked)
                {
                    detailText.text = $"Ô {_selectedSlot + 1} mở khóa ở cấp User Lv.{GadgetManager.GetSlotUnlockLevel(_selectedSlot)} (Hiện tại: Lv.{PlayerEconomy.UserLevel})";
                }
                else if (selG != null)
                {
                    int lv = GadgetManager.GetGadgetLevel(selId);
                    int cost = GadgetManager.GetUpgradeCost(selId);
                    detailText.text = $"{selG.name} (Rank {selG.rank}, Lv.{lv}) — HP +{selG.GetHp(lv)} | ATK +{selG.GetAtk(lv)}\nNâng Lv.{lv + 1}: {cost:N0} Gold  |  Tổng Phụ Kiện: +{GadgetManager.GetTotalBonusHp()} HP, +{GadgetManager.GetTotalBonusAtk()} ATK";
                }
                else
                {
                    detailText.text = $"Ô {_selectedSlot + 1} đang trống. Nhấn 'GẮN PHỤ KIỆN' để trang bị!\nTổng Phụ Kiện: +{GadgetManager.GetTotalBonusHp()} HP, +{GadgetManager.GetTotalBonusAtk()} ATK";
                }
            }

            if (equipToggleButton != null)
            {
                var t = equipToggleButton.GetComponentInChildren<Text>();
                if (t != null) t.text = selId > 0 ? "THÁO PHỤ KIỆN" : "GẮN PHỤ KIỆN";
            }
        }
    }
}
