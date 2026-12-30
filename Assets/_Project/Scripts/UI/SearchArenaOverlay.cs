using System.Collections;
using BoomBa.Core;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.UI
{
    public class SearchArenaOverlay : MonoBehaviour
    {
        [Header("PanelSearchArena UI")]
        public GameObject rootOverlay;
        public Image searchingBombIcon;
        public Text statusText;
        public Text timerText;
        public Button cancelButton;

        private Coroutine _searchCo;
        private bool _isSearching;
        private float _elapsed;

        public bool IsSearching => _isSearching;

        private void Awake()
        {
            if (cancelButton != null)
                cancelButton.onClick.AddListener(CancelSearch);
            if (rootOverlay != null)
                rootOverlay.SetActive(false);
        }

        private void Update()
        {
            if (!_isSearching) return;
            _elapsed += Time.unscaledDeltaTime;
            if (searchingBombIcon != null)
                searchingBombIcon.rectTransform.Rotate(0f, 0f, -240f * Time.unscaledDeltaTime);
            if (timerText != null)
            {
                int sec = Mathf.FloorToInt(_elapsed);
                timerText.text = $"{sec / 60:00}:{sec % 60:00}";
            }
        }

        public void StartSearch(LobbySceneController lobby, bool isArena, float delaySeconds = 1.8f)
        {
            CancelSearch();
            if (rootOverlay == null) return;

            _isSearching = true;
            _elapsed = 0f;
            transform.SetAsLastSibling();
            rootOverlay.SetActive(true);
            rootOverlay.transform.SetAsLastSibling();

            var opp = ArenaTournamentManager.RollMatchOpponent(isArena);
            if (statusText != null)
            {
                statusText.horizontalOverflow = HorizontalWrapMode.Wrap;
                statusText.verticalOverflow = VerticalWrapMode.Overflow;
                statusText.fontSize = 18;
                if (statusText.rectTransform.sizeDelta.x < 300f)
                    statusText.rectTransform.sizeDelta = new Vector2(310f, 54f);
                statusText.text = isArena ? "Đang tìm đối thủ Đấu Trường..." : "Đang tìm đối thủ...";
            }
            if (timerText != null)
                timerText.text = "00:00";

            float effectiveDelay = (!isArena && GameSessionConfig.IsPracticeMode) ? Mathf.Min(delaySeconds, 0.4f) : delaySeconds;
            _searchCo = StartCoroutine(SearchRoutine(lobby, isArena, opp, effectiveDelay));
        }

        private IEnumerator SearchRoutine(LobbySceneController lobby, bool isArena, MatchedOpponentInfo opp, float delaySeconds)
        {
            float half = Mathf.Max(0.15f, delaySeconds * 0.65f);
            yield return new WaitForSecondsRealtime(half);
            if (!_isSearching) yield break;

            if (statusText != null && opp != null)
                statusText.text = $"Đã gặp: {opp.name}!";

            yield return new WaitForSecondsRealtime(Mathf.Max(0.1f, delaySeconds - half));
            if (!_isSearching) yield break;

            _isSearching = false;
            _searchCo = null;
            if (rootOverlay != null) rootOverlay.SetActive(false);

            // PVP_FIX_01: Reset all PvE/Activity/WarClan/SuperBoss flags before entering PvP
            GameSessionConfig.SelectedCampaignStageId = 0;
            GameSessionConfig.SelectedActivityType = 0;
            GameSessionConfig.SelectedWarClanGateId = 0;
            GameSessionConfig.IsSuperBossMode = false;
            GameSessionConfig.IsArenaMatch = isArena;
            if (isArena)
            {
                GameSessionConfig.IsPracticeMode = false;
                GameSessionConfig.SelectedMode = 0;
                GameSessionConfig.ReturnToArenaOnLobbyLoad = true;
            }

            // BATTLE_LOGIC_01: Randomize across all 10 themes in BOTH Practice and Ranked/Arena unless user just picked a map
            if (!GameSessionConfig.UserManuallyPickedMap)
            {
                GameSessionConfig.SelectedMapId = PickRandomPvpMapId(GameSessionConfig.SelectedMapId);
                GameSessionConfig.UserManuallyPickedMap = true; // Prevent double-roll inside EnterBattle()
            }

            lobby?.EnterBattle();
        }

        public static int PickRandomPvpMapId(int previousMapId)
        {
            var themes = BoomBa.Data.MapArchiveCatalog.ThemeOrder;
            if (themes == null || themes.Count == 0) return previousMapId;

            int idx = Random.Range(0, themes.Count);
            string pickTheme = themes[idx];
            int pickMapId = BoomBa.Data.MapArchiveCatalog.GetRandomMapInTheme(pickTheme);

            if (pickMapId == previousMapId && themes.Count > 1)
            {
                string altTheme = themes[(idx + 1) % themes.Count];
                pickMapId = BoomBa.Data.MapArchiveCatalog.GetRandomMapInTheme(altTheme);
            }
            return pickMapId;
        }

        public void CancelSearch()
        {
            if (_searchCo != null)
            {
                StopCoroutine(_searchCo);
                _searchCo = null;
            }
            _isSearching = false;
            _elapsed = 0f;
            if (rootOverlay != null)
                rootOverlay.SetActive(false);
        }

        private void OnDisable()
        {
            CancelSearch();
        }
    }
}
