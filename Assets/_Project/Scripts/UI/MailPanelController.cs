using BoomBa.Core;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.UI
{
    public class MailPanelController : MonoBehaviour
    {
        [Header("UI")]
        public Button[] mailRowButtons;
        public Text[] mailRowTexts;
        public Text selectedMailBodyText;
        public Button claimSelectedButton;
        public Button closeButton;

        [Header("SFX")]
        public AudioClip getGoldClip;

        private LobbySceneController _lobby;
        private string _selectedMailId;

        public void Initialize(LobbySceneController lobby)
        {
            _lobby = lobby;
            if (closeButton != null) closeButton.onClick.AddListener(() => { _lobby?.PlayClick(); _lobby?.CloseAllSubPanels(); });
            if (claimSelectedButton != null) claimSelectedButton.onClick.AddListener(() => ClaimSelected());

            if (mailRowButtons != null)
            {
                for (int i = 0; i < mailRowButtons.Length; i++)
                {
                    int idx = i;
                    if (mailRowButtons[idx] != null)
                        mailRowButtons[idx].onClick.AddListener(() => SelectMailIndex(idx));
                }
            }
        }

        public void RefreshView()
        {
            var mails = MailManager.GetMails();
            if (mailRowButtons != null)
            {
                for (int i = 0; i < mailRowButtons.Length; i++)
                {
                    bool active = i < mails.Count;
                    if (mailRowButtons[i] != null) mailRowButtons[i].gameObject.SetActive(active);
                    if (!active) continue;

                    var m = mails[i];
                    string shortTitle = MailManager.TruncateTitle(m.title);
                    string badge = !m.isClaimed ? "[QUÀ] " : "[ĐÃ NHẬN] ";
                    if (mailRowTexts != null && i < mailRowTexts.Length && mailRowTexts[i] != null)
                        mailRowTexts[i].text = $"{badge}{shortTitle}";
                }
            }

            if (string.IsNullOrEmpty(_selectedMailId) && mails.Count > 0)
                SelectMailIndex(0);
            else
                RefreshSelectedBody();
        }

        public void SelectMailIndex(int idx)
        {
            var mails = MailManager.GetMails();
            if (idx < 0 || idx >= mails.Count) return;
            _selectedMailId = mails[idx].id;
            _lobby?.PlayClick();
            RefreshSelectedBody();
        }

        private void RefreshSelectedBody()
        {
            var mails = MailManager.GetMails();
            MailItem found = null;
            for (int i = 0; i < mails.Count; i++)
                if (mails[i].id == _selectedMailId) { found = mails[i]; break; }

            if (found == null)
                _selectedMailId = null;

            if (claimSelectedButton != null)
                claimSelectedButton.interactable = (found != null && !found.isClaimed);

            if (selectedMailBodyText != null)
            {
                if (found != null)
                {
                    string giftLine = (found.gold > 0 || found.gem > 0)
                        ? $"\nĐính kèm: +{found.gold:N0} Gold, +{found.gem} Gem ({(found.isClaimed ? "Đã nhận" : "Chưa nhận")})"
                        : "";
                    selectedMailBodyText.text = $"{found.title}\n\n{found.body}{giftLine}";
                }
                else
                {
                    selectedMailBodyText.text = "Hộp thư trống.";
                }
            }
        }

        public bool ClaimSelected()
        {
            if (string.IsNullOrEmpty(_selectedMailId)) return false;
            if (MailManager.ReadAndClaimMail(_selectedMailId, out int gold, out int gem))
            {
                _lobby?.PlaySfxClip(getGoldClip);
                _lobby?.RefreshAll();
                RefreshView();
                if (selectedMailBodyText != null)
                    selectedMailBodyText.text += $"\n\nĐã nhận thành công: +{gold:N0} Gold & +{gem} Gem!";
                return true;
            }
            return false;
        }
    }
}
