using System;
using System.Collections.Generic;
using BoomBa.Core;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.UI
{
    public class RankTopPanelController : MonoBehaviour
    {
        [Header("RankTop UI")]
        public Text[] rowRankTexts;
        public Text[] rowNameTexts;
        public Text[] rowTrophyTexts;
        public Text myRankText;
        public Text seasonTimerText;
        public Button helpDetailButton;
        public Button giftRankButton;
        public GameObject rankDetailPopupRoot;
        public Button rankDetailCloseButton;
        public Button closeButton;

        private LobbySceneController _lobby;

        public void Initialize(LobbySceneController lobby)
        {
            _lobby = lobby;
            if (closeButton != null) closeButton.onClick.AddListener(() => { _lobby?.PlayClick(); _lobby?.CloseAllSubPanels(); });
            if (giftRankButton != null)
                giftRankButton.onClick.AddListener(() => _lobby?.giftRankController?.OpenGiftRank());
            if (helpDetailButton != null)
                helpDetailButton.onClick.AddListener(() =>
                {
                    _lobby?.PlayClick();
                    if (rankDetailPopupRoot != null) { rankDetailPopupRoot.SetActive(true); rankDetailPopupRoot.transform.SetAsLastSibling(); }
                });
            if (rankDetailCloseButton != null)
                rankDetailCloseButton.onClick.AddListener(() =>
                {
                    _lobby?.PlayClick();
                    if (rankDetailPopupRoot != null) rankDetailPopupRoot.SetActive(false);
                });
            if (rankDetailPopupRoot != null) rankDetailPopupRoot.SetActive(false);
        }

        public void RefreshView()
        {
            string pName = string.IsNullOrEmpty(GameSessionConfig.PlayerName) ? "BoomerVN" : GameSessionConfig.PlayerName;
            var entries = new List<(string name, int trophy, bool isPlayer)>
            {
                ("VuaBom_VN", 4850, false),
                ("ThầnLửa99", 4120, false),
                ("SúnNgơPro", 3690, false),
                ("TíLùnMaster", 3150, false),
                ("TrẩuTreKing", 2740, false),
                ("PhệDôVIP", 2210, false),
                (pName, RankSystem.Trophy, true)
            };

            entries.Sort((a, b) =>
            {
                int cmp = b.trophy.CompareTo(a.trophy);
                if (cmp != 0) return cmp;
                if (a.isPlayer != b.isPlayer) return a.isPlayer ? -1 : 1;
                return string.Compare(a.name, b.name, StringComparison.Ordinal);
            });

            int myRank = entries.Count;
            for (int i = 0; i < entries.Count; i++)
            {
                if (entries[i].isPlayer) { myRank = i + 1; break; }
            }

            if (rowRankTexts != null)
            {
                for (int i = 0; i < rowRankTexts.Length && i < entries.Count; i++)
                {
                    if (rowRankTexts[i] != null) rowRankTexts[i].text = $"#{i + 1}";
                    if (rowNameTexts != null && i < rowNameTexts.Length && rowNameTexts[i] != null) rowNameTexts[i].text = entries[i].name;
                    if (rowTrophyTexts != null && i < rowTrophyTexts.Length && rowTrophyTexts[i] != null) rowTrophyTexts[i].text = entries[i].trophy.ToString("N0");
                }
            }

            if (myRankText != null)
                myRankText.text = $"Bạn: #{myRank}  •  {RankSystem.CurrentRankName}  •  {RankSystem.Trophy:N0} Cúp";
            if (seasonTimerText != null)
                seasonTimerText.text = "14 ngày 08:45:12";
        }
    }
}
