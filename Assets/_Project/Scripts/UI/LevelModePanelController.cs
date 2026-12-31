using System;
using BoomBa.Core;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.UI
{
    /// <summary>
    /// PACK_45..48: Authentic 100-Level Offline Mode selector (7 pages: 15x6 + 10)
    /// with independent Level Stamina (15 max, +1/900s, buy +1 with 1 Gem).
    /// Self-builds its UI cleanly so it works without extra scene wiring.
    /// </summary>
    public class LevelModePanelController : MonoBehaviour
    {
        private LobbySceneController _lobby;
        private Font _font;
        private int _currentPage = 1;
        private Text _headerText;
        private Text _staminaText;
        private Text _pageText;
        private Text _statusText;
        private Transform _gridRoot;
        private bool _built;

        public int CurrentPage => _currentPage;

        public void Initialize(LobbySceneController lobby)
        {
            _lobby = lobby;
            _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ?? Resources.GetBuiltinResource<Font>("Arial.ttf");
            EnsureUiBuilt();
        }

        private void EnsureUiBuilt()
        {
            if (_built) return;
            _built = true;

            var rootRt = GetComponent<RectTransform>();
            if (rootRt == null) rootRt = gameObject.AddComponent<RectTransform>();
            rootRt.anchorMin = Vector2.zero;
            rootRt.anchorMax = Vector2.one;
            rootRt.offsetMin = Vector2.zero;
            rootRt.offsetMax = Vector2.zero;

            var bg = GetComponent<Image>();
            if (bg == null) bg = gameObject.AddComponent<Image>();
            bg.color = new Color(0.08f, 0.12f, 0.20f, 0.96f);

            _headerText = MakeText("Header", transform, "VƯỢT ẢI OFFLINE (100 MÀN)", new Vector2(0f, -26f), new Vector2(560f, 40f), 24, Color.yellow, new Vector2(0.5f, 1f));
            _staminaText = MakeText("Stamina", transform, "Thể lực Level: 15/15", new Vector2(-180f, -72f), new Vector2(360f, 32f), 18, Color.cyan, new Vector2(0.5f, 1f));
            _statusText = MakeText("Status", transform, "Chọn màn đã mở để chiến đấu!", new Vector2(0f, 28f), new Vector2(760f, 32f), 16, Color.white, new Vector2(0.5f, 0f));

            MakeButton("BuyStaminaBtn", transform, "+1 TL (1 Gem)", new Vector2(180f, -72f), new Vector2(160f, 36f), new Color(0.2f, 0.68f, 0.35f, 1f), new Vector2(0.5f, 1f), () =>
            {
                _lobby?.PlayClick();
                if (LevelModeManager.TryBuyLevelStaminaWithGem())
                {
                    if (_statusText != null) _statusText.text = "Đã mua +1 Thể lực Level (-1 Gem)!";
                    _lobby?.RefreshAll();
                }
                else
                {
                    if (_statusText != null) _statusText.text = "Thể lực đã đầy hoặc không đủ 1 Gem!";
                }
                RefreshView();
            });

            MakeButton("CloseBtn", transform, "Đóng", new Vector2(-24f, -24f), new Vector2(96f, 40f), new Color(0.82f, 0.26f, 0.26f, 1f), new Vector2(1f, 1f), () =>
            {
                _lobby?.PlayClick();
                gameObject.SetActive(false);
                _lobby?.CloseAllSubPanels();
            });

            var gridGo = new GameObject("LevelGrid");
            gridGo.transform.SetParent(transform, false);
            var grt = gridGo.AddComponent<RectTransform>();
            grt.anchorMin = new Vector2(0.08f, 0.16f);
            grt.anchorMax = new Vector2(0.92f, 0.78f);
            grt.offsetMin = Vector2.zero;
            grt.offsetMax = Vector2.zero;
            var grid = gridGo.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(140f, 86f);
            grid.spacing = new Vector2(14f, 14f);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 5;
            grid.childAlignment = TextAnchor.UpperCenter;
            _gridRoot = gridGo.transform;

            MakeButton("PrevPageBtn", transform, "‹ Trang trước", new Vector2(-200f, 76f), new Vector2(150f, 40f), new Color(0.24f, 0.44f, 0.74f, 1f), new Vector2(0.5f, 0f), () =>
            {
                _lobby?.PlayClick();
                SetPage(_currentPage - 1);
            });
            _pageText = MakeText("PageText", transform, "Trang 1 / 7", new Vector2(0f, 76f), new Vector2(180f, 36f), 18, Color.white, new Vector2(0.5f, 0f));
            MakeButton("NextPageBtn", transform, "Trang sau ›", new Vector2(200f, 76f), new Vector2(150f, 40f), new Color(0.24f, 0.44f, 0.74f, 1f), new Vector2(0.5f, 0f), () =>
            {
                _lobby?.PlayClick();
                SetPage(_currentPage + 1);
            });
        }

        public void SetPage(int page)
        {
            _currentPage = Mathf.Clamp(page, 1, LevelModeManager.TotalPages);
            RefreshView();
        }

        public void RefreshView()
        {
            EnsureUiBuilt();
            LevelModeManager.RefreshLevelStaminaRegen(DateTimeOffset.UtcNow.ToUnixTimeSeconds());
            int curStamina = LevelModeManager.LevelStamina;
            int highest = LevelModeManager.HighestUnlockedLevel;

            if (_staminaText != null)
                _staminaText.text = $"Thể lực Level: {curStamina}/{LevelModeManager.MaxLevelStamina}  •  Đã mở: {highest}/{LevelModeManager.TotalLevels}";
            if (_pageText != null)
                _pageText.text = $"Trang {_currentPage} / {LevelModeManager.TotalPages}";

            if (_gridRoot == null) return;
            for (int i = _gridRoot.childCount - 1; i >= 0; i--)
                Destroy(_gridRoot.GetChild(i).gameObject);

            LevelModeManager.GetPageLevelRange(_currentPage, out int startLv, out int endLv);
            for (int lv = startLv; lv <= endLv; lv++)
            {
                int capLv = lv;
                bool unlocked = capLv <= highest;
                int stars = LevelModeManager.GetLevelBestStars(capLv);
                string starStr = unlocked ? new string('★', stars) + new string('☆', 3 - stars) : "🔒 Khóa";

                var cellGo = new GameObject($"LevelCell_{capLv}");
                cellGo.transform.SetParent(_gridRoot, false);
                var img = cellGo.AddComponent<Image>();
                img.color = unlocked ? new Color(0.18f, 0.46f, 0.32f, 0.95f) : new Color(0.25f, 0.25f, 0.28f, 0.85f);
                var btn = cellGo.AddComponent<Button>();
                btn.targetGraphic = img;
                btn.interactable = unlocked;
                btn.onClick.AddListener(() => OnSelectLevel(capLv));

                var lbl = MakeText("Lbl", cellGo.transform, $"Màn {capLv}\n{starStr}", Vector2.zero, new Vector2(130f, 76f), 16, unlocked ? Color.white : Color.gray, new Vector2(0.5f, 0.5f));
                lbl.raycastTarget = false;
            }
        }

        public bool OnSelectLevel(int levelId)
        {
            if (levelId < 1 || levelId > LevelModeManager.HighestUnlockedLevel) return false;
            LevelModeManager.RefreshLevelStaminaRegen(DateTimeOffset.UtcNow.ToUnixTimeSeconds());
            if (LevelModeManager.LevelStamina <= 0)
            {
                if (_statusText != null) _statusText.text = "Hết Thể lực Level (0/15)! Mua thêm bằng 1 Gem hoặc chờ hồi.";
                return false;
            }
            _lobby?.PlayClick();
            GameSessionConfig.SelectedLevelModeId = levelId;
            GameSessionConfig.SelectedMapId = LevelModeManager.ResolveLevelMapId(levelId);
            GameSessionConfig.SelectedCampaignStageId = 0;
            GameSessionConfig.SelectedWarClanGateId = 0;
            GameSessionConfig.SelectedActivityType = 0;
            GameSessionConfig.IsArenaMatch = false;
            GameSessionConfig.SelectedMode = 1;
            GameSessionConfig.IsPracticeMode = false;
            GameSessionConfig.UseSessionInBattle = true;
            _lobby?.EnterBattle();
            return true;
        }

        private Text MakeText(string name, Transform parent, string text, Vector2 pos, Vector2 size, int fontSize, Color col, Vector2 anchor)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = anchor;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var t = go.AddComponent<Text>();
            t.font = _font;
            t.fontSize = fontSize;
            t.alignment = TextAnchor.MiddleCenter;
            t.color = col;
            t.text = text;
            return t;
        }

        private Button MakeButton(string name, Transform parent, string label, Vector2 pos, Vector2 size, Color bgCol, Vector2 anchor, Action onClick)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = anchor;
            rt.pivot = anchor;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var img = go.AddComponent<Image>();
            img.color = bgCol;
            var btn = go.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(() => onClick?.Invoke());
            var txt = MakeText("Label", go.transform, label, Vector2.zero, size, 15, Color.white, new Vector2(0.5f, 0.5f));
            txt.raycastTarget = false;
            return btn;
        }
    }
}
