using BoomBa.Core;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.UI
{
    public class FirstRechargePopupController : MonoBehaviour
    {
        [Header("PopupFirstRecharge UI")]
        public Button closeButton;
        public Toggle hideTodayToggle;
        public Button actionButton;
        public Text actionButtonText;
        public Text feedbackText;

        private LobbySceneController _lobby;

        public void Initialize(LobbySceneController lobby)
        {
            _lobby = lobby;
            if (closeButton != null)
                closeButton.onClick.AddListener(() => { _lobby?.PlayClick(); _lobby?.CloseAllSubPanels(); });
            if (hideTodayToggle != null)
            {
                hideTodayToggle.isOn = EventAndQuickMenuManager.HideFirstRechargeToday;
                hideTodayToggle.onValueChanged.AddListener(val => EventAndQuickMenuManager.HideFirstRechargeToday = val);
            }
            if (actionButton != null)
                actionButton.onClick.AddListener(OnClickAction);
        }

        public void RefreshView()
        {
            if (hideTodayToggle != null)
                hideTodayToggle.isOn = EventAndQuickMenuManager.HideFirstRechargeToday;

            if (EventAndQuickMenuManager.HasClaimedFirstRecharge)
            {
                if (actionButtonText != null) actionButtonText.text = "Đã nhận";
                if (actionButton != null) actionButton.interactable = false;
            }
            else if (EventAndQuickMenuManager.HasFirstRecharged)
            {
                if (actionButtonText != null) actionButtonText.text = "Nhận Quà Nạp Đầu";
                if (actionButton != null) actionButton.interactable = true;
            }
            else
            {
                if (actionButtonText != null) actionButtonText.text = "Nạp ngay (+100 Gem)";
                if (actionButton != null) actionButton.interactable = true;
            }
        }

        private void OnClickAction()
        {
            _lobby?.PlayClick();
            if (!EventAndQuickMenuManager.HasFirstRecharged)
            {
                EventAndQuickMenuManager.SimulateRechargePack(100);
                if (feedbackText != null) feedbackText.text = "Nạp thành công +100 Gem! Bấm lại để nhận Quà Nạp Đầu (+50k Gold & +200 Gem)!";
                _lobby?.RefreshAll();
                RefreshView();
            }
            else if (!EventAndQuickMenuManager.HasClaimedFirstRecharge)
            {
                if (EventAndQuickMenuManager.TryClaimFirstRechargeReward(out string msg))
                {
                    if (feedbackText != null) feedbackText.text = msg;
                    _lobby?.RefreshAll();
                    RefreshView();
                }
            }
        }
    }
}
