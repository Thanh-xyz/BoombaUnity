using BoomBa.Core;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.UI
{
    public class MissionPanelController : MonoBehaviour
    {
        [Header("UI")]
        public Text[] missionTitleTexts;
        public Button[] claimButtons;
        public Sprite completeBtnSprite;   // btn_type1_1
        public Sprite incompleteBtnSprite; // btn_type1_2
        public Text statusText;
        public Button closeButton;

        [Header("SFX")]
        public AudioClip getGoldClip;

        private LobbySceneController _lobby;

        public void Initialize(LobbySceneController lobby)
        {
            _lobby = lobby;
            if (closeButton != null)
                closeButton.onClick.AddListener(() => { _lobby?.PlayClick(); _lobby?.CloseAllSubPanels(); });

            if (claimButtons != null)
            {
                for (int i = 0; i < claimButtons.Length; i++)
                {
                    int id = i;
                    if (claimButtons[id] != null)
                        claimButtons[id].onClick.AddListener(() => OnClaimClicked(id));
                }
            }
        }

        public void RefreshView()
        {
            for (int i = 0; i < MissionManager.Missions.Length; i++)
            {
                var def = MissionManager.Missions[i];
                int prog = MissionManager.GetProgress(i);
                int state = MissionManager.GetState(i);

                if (missionTitleTexts != null && i < missionTitleTexts.Length && missionTitleTexts[i] != null)
                    missionTitleTexts[i].text = $"{def.title}  (+{def.rewardGold:N0}G, +{def.rewardGem} Gem)";

                if (claimButtons != null && i < claimButtons.Length && claimButtons[i] != null)
                {
                    var btn = claimButtons[i];
                    if (state == MissionManager.StateReceived)
                    {
                        btn.gameObject.SetActive(false);
                    }
                    else
                    {
                        btn.gameObject.SetActive(true);
                        var img = btn.GetComponent<Image>();
                        if (img != null)
                            img.sprite = (state == MissionManager.StateComplete) ? completeBtnSprite : incompleteBtnSprite;
                        var t = btn.GetComponentInChildren<Text>();
                        if (t != null)
                            t.text = (state == MissionManager.StateComplete) ? "HOÀN THÀNH" : $"{prog}/{def.required}";
                    }
                }
            }
        }

        public bool OnClaimClicked(int id)
        {
            if (MissionManager.ClaimReward(id, out int gold, out int gem))
            {
                _lobby?.PlaySfxClip(getGoldClip);
                if (statusText != null)
                    statusText.text = $"Nhận thưởng thành công: +{gold:N0} Gold & +{gem} Gem!";
                _lobby?.RefreshAll();
                RefreshView();
                return true;
            }
            return false;
        }
    }
}
