using BoomBa.Core;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.UI
{
    public class WarClanMapController : MonoBehaviour
    {
        public bool IsSuperDecorActive { get; private set; }

        public void SetSuperDecorTheme(bool isSuper)
        {
            IsSuperDecorActive = isSuper;
            if (mapBackgroundImage != null)
                mapBackgroundImage.sprite = isSuper && superMapSprite != null ? superMapSprite : normalMapSprite;
            if (gateButtons != null)
            {
                for (int i = 0; i < gateButtons.Length; i++)
                    if (gateButtons[i] != null) gateButtons[i].interactable = true;
            }
        }
        [Header("Map UI")]
        public Image mapBackgroundImage;
        public Button backButton;
        public Button normalTabButton;
        public Button superTabButton;
        public Button rankButton;
        public Button statisticalButton;
        public Text toastText;
        public Button[] gateButtons; // 11 gates (index 0..10 => gateId 1..11)
        public Text[] gatePointLabels;

        [Header("PopupInfoGateWarClan")]
        public GameObject popupGateInfoRoot;
        public Text gateInfoTitleText;
        public Transform gateRankListContent;
        public Text yourClanGateText;
        public Text gateDetailDescText;
        public Button enterGateBattleButton;
        public Button gateInfoCloseButton;

        [Header("Sprites")]
        public Sprite normalMapSprite;
        public Sprite superMapSprite;
        public Sprite[] normalGateSprites; // 11
        public Sprite[] superGateSprites;  // 11
        public Sprite rowBg0;
        public Sprite rowBg1;

        private LobbySceneController _lobby;
        private Font _font;
        private bool _isSuperMode;
        private int _selectedGateId = 1;

        public bool IsSuperMode => _isSuperMode;

        public void Initialize(LobbySceneController lobby)
        {
            _lobby = lobby;
            _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ?? Resources.GetBuiltinResource<Font>("Arial.ttf");

            if (backButton != null) backButton.onClick.AddListener(() => { _lobby?.PlayClick(); _lobby?.OpenClanPanel(); });
            if (normalTabButton != null) normalTabButton.onClick.AddListener(() => SetSuperMode(false));
            if (superTabButton != null) superTabButton.onClick.AddListener(() => SetSuperMode(true));
            if (rankButton != null) rankButton.onClick.AddListener(() => _lobby?.clanPanel?.OpenTopClanPopup());
            if (statisticalButton != null) statisticalButton.onClick.AddListener(() =>
            {
                _lobby?.PlayClick();
                ClanManager.GetWarClanPersonalStats(out int battles, out int wins, out int pts);
                var hist = ClanManager.GetWarClanHistory();
                string recent = hist.Count > 0
                    ? $" | Gần nhất: Cổng #{hist[hist.Count - 1].gateId} ({(hist[hist.Count - 1].won ? "Thắng" : "Thua")} +{hist[hist.Count - 1].points}đ)"
                    : " | Chưa có trận bang chiến";
                if (toastText != null)
                    toastText.text = $"Cá nhân: {wins}/{battles} thắng ({pts:N0}đ) • Tổng Bang: {ClanManager.GetTotalWarClanPoints():N0}đ • Huy hiệu: {ClanManager.ClanMedals:N0}{recent}";
            });

            if (gateButtons != null)
            {
                for (int i = 0; i < gateButtons.Length; i++)
                {
                    int gateId = i + 1;
                    if (gateButtons[i] != null) gateButtons[i].onClick.AddListener(() => OpenGateInfo(gateId));
                }
            }

            if (gateInfoCloseButton != null) gateInfoCloseButton.onClick.AddListener(() => { if (popupGateInfoRoot != null) popupGateInfoRoot.SetActive(false); });
            if (enterGateBattleButton != null) enterGateBattleButton.onClick.AddListener(OnEnterGateBattle);

            if (popupGateInfoRoot != null) popupGateInfoRoot.SetActive(false);
        }

        public void SetSuperMode(bool super)
        {
            _lobby?.PlayClick();
            _isSuperMode = super;
            SetSuperDecorTheme(super);
            RefreshView();
        }

        public void RefreshView()
        {
            if (mapBackgroundImage != null)
                mapBackgroundImage.sprite = _isSuperMode ? superMapSprite : normalMapSprite;

            if (normalTabButton != null && normalTabButton.image != null)
                normalTabButton.image.color = !_isSuperMode ? Color.white : new Color(0.68f, 0.72f, 0.78f, 1f);
            if (superTabButton != null && superTabButton.image != null)
                superTabButton.image.color = _isSuperMode ? Color.white : new Color(0.68f, 0.72f, 0.78f, 1f);

            var sprites = _isSuperMode ? superGateSprites : normalGateSprites;
            if (gateButtons != null)
            {
                for (int i = 0; i < gateButtons.Length; i++)
                {
                    if (gateButtons[i] != null && gateButtons[i].image != null && sprites != null && i < sprites.Length && sprites[i] != null)
                        gateButtons[i].image.sprite = sprites[i];
                    if (gatePointLabels != null && i < gatePointLabels.Length && gatePointLabels[i] != null)
                        gatePointLabels[i].text = $"Cổng {i + 1}\n{ClanManager.GetGatePoints(i + 1)} đ";
                }
            }

            if (popupGateInfoRoot != null && popupGateInfoRoot.activeSelf)
                RefreshGateInfoPopup();
        }

        public void OpenGateInfo(int gateId)
        {
            _lobby?.PlayClick();
            _selectedGateId = Mathf.Clamp(gateId, 1, ClanManager.TotalWarGates);
            if (popupGateInfoRoot == null) return;
            popupGateInfoRoot.SetActive(true);
            popupGateInfoRoot.transform.SetAsLastSibling();
            RefreshGateInfoPopup();
        }

        public void RefreshGateInfoPopup()
        {
            if (gateInfoTitleText != null)
                gateInfoTitleText.text = $"LÃNH THỔ BANG CHIẾN #{_selectedGateId} ({(_isSuperMode ? "CAO CẤP" : "THƯỜNG")})";

            if (gateDetailDescText != null)
                gateDetailDescText.text = _isSuperMode
                    ? $"Chiếm giữ Lãnh thổ #{_selectedGateId} (Cao Cấp) để tích lũy +50 điểm lãnh thổ, +150 EXP Bang & +3,000 Gold khi thắng!"
                    : $"Chiến đấu bảo vệ Lãnh thổ #{_selectedGateId} để tích lũy +50 điểm lãnh thổ, +150 EXP Bang & +3,000 Gold khi thắng!";

            var standings = ClanManager.GetGateStandings(_selectedGateId, out int myRank);
            if (gateRankListContent != null)
            {
                for (int i = gateRankListContent.childCount - 1; i >= 0; i--)
                    Destroy(gateRankListContent.GetChild(i).gameObject);

                for (int i = 0; i < standings.Count; i++)
                {
                    var s = standings[i];
                    var row = new GameObject($"GateRank_{i + 1}");
                    row.transform.SetParent(gateRankListContent, false);
                    var rt = row.AddComponent<RectTransform>();
                    rt.sizeDelta = new Vector2(410f, 40f);
                    var le = row.AddComponent<LayoutElement>();
                    le.preferredWidth = 410f; le.preferredHeight = 40f;
                    var img = row.AddComponent<Image>();
                    img.sprite = (i % 2 == 0) ? rowBg0 : rowBg1;
                    img.type = img.sprite != null ? Image.Type.Sliced : Image.Type.Simple;
                    img.color = s.isPlayerClan ? new Color(1f, 0.92f, 0.45f, 1f) : Color.white;

                    Color txtCol = s.isPlayerClan ? new Color(1f, 0.95f, 0.3f, 1f) : Color.white;
                    CreateText("Idx", row.transform, $"#{i + 1}", new Vector2(-165f, 0f), new Vector2(56f, 30f), 16, txtCol, TextAnchor.MiddleCenter);
                    CreateText("Name", row.transform, s.clanName, new Vector2(-10f, 0f), new Vector2(210f, 30f), 16, txtCol, TextAnchor.MiddleLeft);
                    CreateText("Pts", row.transform, $"{s.points} đ", new Vector2(145f, 0f), new Vector2(96f, 30f), 16, new Color(0.45f, 1f, 0.55f, 1f), TextAnchor.MiddleRight);
                }
            }

            if (yourClanGateText != null)
                yourClanGateText.text = ClanManager.HasClan
                    ? $"Bang của bạn: #{myRank}  •  {ClanManager.ClanName}  •  {ClanManager.GetGatePoints(_selectedGateId)} đ"
                    : "Bạn chưa gia nhập Bang hội";
        }

        private void OnEnterGateBattle()
        {
            _lobby?.PlayClick();
            GameSessionConfig.SelectedWarClanGateId = _selectedGateId;
            GameSessionConfig.IsWarClanSuperMode = _isSuperMode;
            GameSessionConfig.SelectedCampaignStageId = 0;
            GameSessionConfig.SelectedMode = 1; // PvE Monsters / Boss
            GameSessionConfig.IsPracticeMode = false;
            GameSessionConfig.UseSessionInBattle = true;
            _lobby?.EnterBattle();
        }

        private Text CreateText(string name, Transform parent, string txt, Vector2 pos, Vector2 size, int fontSize, Color col, TextAnchor align)
        {
            var g = new GameObject(name);
            g.transform.SetParent(parent, false);
            var rt = g.AddComponent<RectTransform>();
            rt.anchoredPosition = pos; rt.sizeDelta = size;
            var t = g.AddComponent<Text>();
            t.font = _font; t.text = txt; t.fontSize = fontSize; t.fontStyle = FontStyle.Bold;
            t.color = col; t.alignment = align; t.raycastTarget = false;
            var ol = g.AddComponent<Outline>();
            ol.effectColor = new Color(0f, 0f, 0f, 0.85f);
            ol.effectDistance = new Vector2(1.2f, -1.2f);
            return t;
        }
    }
}
