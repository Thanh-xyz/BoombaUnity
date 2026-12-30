using BoomBa.Core;
using BoomBa.Player;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.UI
{
    public class DailyRewardPanelController : MonoBehaviour
    {
        [Header("UI")]
        public Button[] dayButtons;
        public Text[] dayLabels;
        public Text statusText;
        public Button closeButton;

        [Header("VFX & SFX")]
        public SkeletonDataAsset openCardVfx;
        public AudioClip getGoldClip;
        public AudioClip openChestClip;

        private LobbySceneController _lobby;

        public void Initialize(LobbySceneController lobby)
        {
            _lobby = lobby;
            if (closeButton != null)
                closeButton.onClick.AddListener(() => { _lobby?.PlayClick(); _lobby?.CloseAllSubPanels(); });

            if (dayButtons != null)
            {
                for (int i = 0; i < dayButtons.Length; i++)
                {
                    int dayIdx = i;
                    if (dayButtons[dayIdx] != null)
                        dayButtons[dayIdx].onClick.AddListener(() => ClaimDay(dayIdx));
                }
            }
        }

        public void RefreshView()
        {
            var rewards = PlayerEconomy.GetDailyRewards();
            int claimed = PlayerEconomy.DailyClaimedCount;
            bool canClaim = PlayerEconomy.CanClaimDailyReward();

            if (dayButtons != null)
            {
                for (int i = 0; i < dayButtons.Length; i++)
                {
                    if (dayButtons[i] == null) continue;
                    int gold = (i < rewards.Count && rewards[i].bonus != null && rewards[i].bonus.Length >= 2) ? rewards[i].bonus[1] : 50000;
                    bool isDone = i < claimed;
                    bool isNext = (i == claimed && canClaim);

                    if (dayLabels != null && i < dayLabels.Length && dayLabels[i] != null)
                    {
                        string tag = isDone ? "[ĐÃ NHẬN]" : (isNext ? "[NHẬN NGAY]" : "");
                        dayLabels[i].text = $"Ngày {i + 1}\n+{gold:N0}G\n{tag}";
                    }

                    var img = dayButtons[i].GetComponent<Image>();
                    if (img != null)
                    {
                        if (isDone) img.color = new Color(0.55f, 0.55f, 0.55f, 0.85f);
                        else if (isNext) img.color = new Color(1f, 0.92f, 0.4f, 1f);
                        else img.color = Color.white;
                    }
                }
            }

            if (statusText != null)
            {
                statusText.text = canClaim
                    ? $"Nhấn vào Ngày {claimed + 1} để nhận quà điểm danh!"
                    : (claimed >= 7 ? "Bạn đã nhận đủ toàn bộ Quà 7 Ngày!" : "Hôm nay bạn đã điểm danh rồi. Hẹn gặp lại ngày mai!");
            }
        }

        public bool ClaimDay(int dayIndex)
        {
            if (PlayerEconomy.ClaimDailyReward(dayIndex, out int gold, out int gem, out string desc))
            {
                _lobby?.PlaySfxClip(getGoldClip != null ? getGoldClip : openChestClip);
                SpineCharacterController.SpawnSpineVfx(openCardVfx, new Vector3(-2.6f, -0.5f, 0f), "Start", null, 1.5f, 1.4f);
                if (statusText != null)
                    statusText.text = $"Đã nhận {desc}: +{gold:N0} Gold" + (gem > 0 ? $" & +{gem} Gem!" : "!");
                _lobby?.RefreshAll();
                RefreshView();
                return true;
            }
            return false;
        }
    }
}
