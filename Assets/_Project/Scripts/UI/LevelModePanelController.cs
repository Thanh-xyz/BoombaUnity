using System;
using BoomBa.Core;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.UI
{
    /// <summary>
    /// PACK_45..48: Authentic APK LevelScene.unity 100-Level Offline Mode (7 pages: 15x6 + 10)
    /// rendered with original APK sprites from Resources/LevelModeUI/ and independent Level Stamina (15 max, +1/900s, 1 Gem).
    /// </summary>
    public class LevelModePanelController : MonoBehaviour
    {
        private LobbySceneController _lobby;
        private Font _font;
        private int _currentPage = 1;
        private Text _staminaText;
        private Text _gemText;
        private Text _pageText;
        private Text _statusText;
        private Transform _gridRoot;
        private Button _prevBtn;
        private Button _nextBtn;
        private Image[] _pageDots;
        private bool _built;

        private Sprite _spBg;
        private Sprite _spShow;
        private Sprite _spHide;
        private Sprite _spLock;
        private Sprite _spTheLuc;
        private Sprite _spGem;
        private Sprite _spAdd;
        private Sprite _spBack;
        private Sprite _spLogo;
        private Sprite _spBar;
        private Sprite _spNext;
        private Sprite _spStarOn;
        private Sprite _spStarOff;

        public int CurrentPage => _currentPage;

        public void Initialize(LobbySceneController lobby)
        {
            _lobby = lobby;
            _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ?? Resources.GetBuiltinResource<Font>("Arial.ttf");
            LoadSprites();
            EnsureUiBuilt();
        }

        private void LoadSprites()
        {
            _spBg = Resources.Load<Sprite>("LevelModeUI/background");
            _spShow = Resources.Load<Sprite>("LevelModeUI/bgr_show");
            _spHide = Resources.Load<Sprite>("LevelModeUI/bgr_hide");
            _spLock = Resources.Load<Sprite>("LevelModeUI/lock");
            _spTheLuc = Resources.Load<Sprite>("LevelModeUI/icon_theluc");
            _spGem = Resources.Load<Sprite>("LevelModeUI/Icon_kc");
            _spAdd = Resources.Load<Sprite>("LevelModeUI/add_btn");
            _spBack = Resources.Load<Sprite>("LevelModeUI/back");
            _spLogo = Resources.Load<Sprite>("LevelModeUI/logo");
            _spBar = Resources.Load<Sprite>("LevelModeUI/round_type1");
            _spNext = Resources.Load<Sprite>("LevelModeUI/next_btn");
            _spStarOn = Resources.Load<Sprite>("LevelModeUI/star_on");
            _spStarOff = Resources.Load<Sprite>("LevelModeUI/star_off");
        }

        private void EnsureUiBuilt()
        {
            if (_built) return;
            _built = true;
            if (_spBg == null) LoadSprites();

            var rootRt = GetComponent<RectTransform>();
            if (rootRt == null) rootRt = gameObject.AddComponent<RectTransform>();
            rootRt.anchorMin = Vector2.zero;
            rootRt.anchorMax = Vector2.one;
            rootRt.offsetMin = Vector2.zero;
            rootRt.offsetMax = Vector2.zero;

            // Fullscreen authentic APK background
            var bg = GetComponent<Image>();
            if (bg == null) bg = gameObject.AddComponent<Image>();
            if (_spBg != null)
            {
                bg.sprite = _spBg;
                bg.color = Color.white;
                bg.preserveAspect = false;
            }
            else
            {
                bg.color = new Color(0.11f, 0.24f, 0.42f, 1f);
            }

            // Top-left Back button (back.png)
            var backBtn = MakeSpriteButton("BackBtn", transform, _spBack, new Vector2(56f, -48f), new Vector2(76f, 76f), new Vector2(0f, 1f), () =>
            {
                _lobby?.PlayClick();
                gameObject.SetActive(false);
                _lobby?.CloseAllSubPanels();
            });
            if (_spBack == null) MakeText("Lbl", backBtn.transform, "‹", Vector2.zero, new Vector2(60f, 60f), 28, Color.white, new Vector2(0.5f, 0.5f), true);

            // Top-center Logo (logo.png)
            if (_spLogo != null)
            {
                var logoGo = new GameObject("Logo", typeof(RectTransform));
                logoGo.transform.SetParent(transform, false);
                var lrt = logoGo.GetComponent<RectTransform>();
                lrt.anchorMin = lrt.anchorMax = new Vector2(0.5f, 1f);
                lrt.anchoredPosition = new Vector2(-20f, -52f);
                lrt.sizeDelta = new Vector2(260f, 84f);
                var lim = logoGo.AddComponent<Image>();
                lim.sprite = _spLogo;
                lim.preserveAspect = true;
                lim.raycastTarget = false;
            }

            // Top-right Stamina bar (round_type1 + icon_theluc + 15/15 + add_btn)
            var stBar = MakeBar("StaminaBar", transform, new Vector2(-280f, -48f), new Vector2(205f, 48f));
            MakeIcon("IconTheLuc", stBar.transform, _spTheLuc, new Vector2(-84f, 0f), new Vector2(46f, 46f));
            _staminaText = MakeText("StaminaTxt", stBar.transform, "15/15", new Vector2(-6f, 0f), new Vector2(110f, 34f), 20, Color.white, new Vector2(0.5f, 0.5f), true);
            MakeSpriteButton("AddStaminaBtn", stBar.transform, _spAdd, new Vector2(84f, 0f), new Vector2(42f, 42f), new Vector2(0.5f, 0.5f), () =>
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

            // Top-right Gem bar (round_type1 + Icon_kc + Gem count)
            var gemBar = MakeBar("GemBar", transform, new Vector2(-95f, -48f), new Vector2(150f, 48f));
            MakeIcon("IconGem", gemBar.transform, _spGem, new Vector2(-58f, 0f), new Vector2(40f, 40f));
            _gemText = MakeText("GemTxt", gemBar.transform, "0", new Vector2(14f, 0f), new Vector2(96f, 34f), 20, Color.white, new Vector2(0.5f, 0.5f), true);

            // Center 5x3 Level Grid matching APK GroupLevelControl (15 items per page)
            var gridGo = new GameObject("LevelGrid", typeof(RectTransform));
            gridGo.transform.SetParent(transform, false);
            var grt = gridGo.GetComponent<RectTransform>();
            grt.anchorMin = new Vector2(0.11f, 0.16f);
            grt.anchorMax = new Vector2(0.89f, 0.80f);
            grt.offsetMin = Vector2.zero;
            grt.offsetMax = Vector2.zero;
            var grid = gridGo.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(146f, 132f);
            grid.spacing = new Vector2(22f, 18f);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 5;
            grid.childAlignment = TextAnchor.MiddleCenter;
            _gridRoot = gridGo.transform;

            // Left / Right page arrows (next_btn.png naturally points LEFT '<', so flip right arrow to '>')
            _prevBtn = MakeSpriteButton("PrevPageBtn", transform, _spNext, new Vector2(54f, -12f), new Vector2(68f, 96f), new Vector2(0f, 0.5f), () =>
            {
                _lobby?.PlayClick();
                SetPage(_currentPage - 1);
            });
            _prevBtn.transform.localScale = Vector3.one;

            _nextBtn = MakeSpriteButton("NextPageBtn", transform, _spNext, new Vector2(-54f, -12f), new Vector2(68f, 96f), new Vector2(1f, 0.5f), () =>
            {
                _lobby?.PlayClick();
                SetPage(_currentPage + 1);
            });
            _nextBtn.transform.localScale = new Vector3(-1f, 1f, 1f);

            // Bottom page dots (7 pages) + status toast
            var dotsGo = new GameObject("PageDots", typeof(RectTransform));
            dotsGo.transform.SetParent(transform, false);
            var drt = dotsGo.GetComponent<RectTransform>();
            drt.anchorMin = drt.anchorMax = new Vector2(0.5f, 0f);
            drt.anchoredPosition = new Vector2(0f, 54f);
            drt.sizeDelta = new Vector2(280f, 24f);
            var hlg = dotsGo.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 12f;
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.childControlWidth = false;
            hlg.childControlHeight = false;
            _pageDots = new Image[LevelModeManager.TotalPages];
            for (int i = 0; i < _pageDots.Length; i++)
            {
                var d = new GameObject($"Dot_{i + 1}", typeof(RectTransform));
                d.transform.SetParent(dotsGo.transform, false);
                d.GetComponent<RectTransform>().sizeDelta = new Vector2(16f, 16f);
                var di = d.AddComponent<Image>();
                di.color = Color.white;
                _pageDots[i] = di;
            }

            _pageText = MakeText("PageText", transform, "Trang 1 / 7", new Vector2(0f, 84f), new Vector2(200f, 28f), 17, Color.white, new Vector2(0.5f, 0f), true);
            _statusText = MakeText("StatusText", transform, "", new Vector2(0f, 22f), new Vector2(720f, 28f), 16, new Color(1f, 0.95f, 0.55f, 1f), new Vector2(0.5f, 0f), true);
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

            if (_staminaText != null) _staminaText.text = $"{curStamina}/{LevelModeManager.MaxLevelStamina}";
            if (_gemText != null) _gemText.text = PlayerEconomy.Gem.ToString("N0");
            if (_pageText != null) _pageText.text = $"Trang {_currentPage} / {LevelModeManager.TotalPages}";
            if (_prevBtn != null) _prevBtn.gameObject.SetActive(_currentPage > 1);
            if (_nextBtn != null) _nextBtn.gameObject.SetActive(_currentPage < LevelModeManager.TotalPages);

            if (_pageDots != null)
            {
                for (int i = 0; i < _pageDots.Length; i++)
                    if (_pageDots[i] != null)
                        _pageDots[i].color = (i + 1 == _currentPage) ? new Color(1f, 0.88f, 0.2f, 1f) : new Color(1f, 1f, 1f, 0.35f);
            }

            if (_gridRoot == null) return;
            for (int i = _gridRoot.childCount - 1; i >= 0; i--)
                Destroy(_gridRoot.GetChild(i).gameObject);

            LevelModeManager.GetPageLevelRange(_currentPage, out int startLv, out int endLv);
            for (int lv = startLv; lv <= endLv; lv++)
            {
                int capLv = lv;
                bool unlocked = capLv <= highest;
                int stars = LevelModeManager.GetLevelBestStars(capLv);

                var cellGo = new GameObject($"LevelCell_{capLv}", typeof(RectTransform));
                cellGo.transform.SetParent(_gridRoot, false);
                var img = cellGo.AddComponent<Image>();
                img.sprite = unlocked ? _spShow : _spHide;
                img.preserveAspect = true;
                img.color = Color.white;

                var btn = cellGo.AddComponent<Button>();
                btn.targetGraphic = img;
                btn.interactable = unlocked;
                btn.onClick.AddListener(() => OnSelectLevel(capLv));

                // Level number (authentic APK ItemLevelControl: bright gold-white on unlocked, muted on locked)
                var numTxt = MakeText("Num", cellGo.transform, capLv.ToString(),
                    new Vector2(0f, unlocked ? 12f : 14f), new Vector2(110f, 52f), 34,
                    unlocked ? Color.white : new Color(0.68f, 0.72f, 0.78f, 0.9f),
                    new Vector2(0.5f, 0.5f), true);
                numTxt.fontStyle = FontStyle.Bold;
                numTxt.raycastTarget = false;

                if (unlocked)
                {
                    // 3 stars row at bottom of card (star_on / star_off)
                    for (int s = 0; s < 3; s++)
                    {
                        float sx = (s - 1) * 32f;
                        float sy = s == 1 ? -34f : -38f;
                        Sprite starSp = s < stars ? _spStarOn : _spStarOff;
                        var st = MakeIcon($"Star_{s}", cellGo.transform, starSp, new Vector2(sx, sy), new Vector2(28f, 28f));
                        if (st != null && starSp == null)
                            st.color = s < stars ? Color.yellow : new Color(0.3f, 0.3f, 0.3f, 0.6f);
                    }
                }
                else if (_spLock != null)
                {
                    MakeIcon("Lock", cellGo.transform, _spLock, new Vector2(0f, -26f), new Vector2(36f, 42f));
                }
            }
        }

        public bool OnSelectLevel(int levelId)
        {
            if (levelId < 1 || levelId > LevelModeManager.HighestUnlockedLevel) return false;
            LevelModeManager.RefreshLevelStaminaRegen(DateTimeOffset.UtcNow.ToUnixTimeSeconds());
            if (LevelModeManager.LevelStamina <= 0)
            {
                if (_statusText != null) _statusText.text = "Hết Thể lực Level (0/15)! Nhấn dấu + để mua thêm (1 Gem).";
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

        private GameObject MakeBar(string name, Transform parent, Vector2 pos, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(1f, 1f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var img = go.AddComponent<Image>();
            if (_spBar != null) { img.sprite = _spBar; img.type = Image.Type.Sliced; img.color = Color.white; }
            else { img.color = new Color(0f, 0f, 0f, 0.55f); }
            return go;
        }

        private Image MakeIcon(string name, Transform parent, Sprite sp, Vector2 pos, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var img = go.AddComponent<Image>();
            img.sprite = sp;
            img.preserveAspect = true;
            img.raycastTarget = false;
            return img;
        }

        private Text MakeText(string name, Transform parent, string text, Vector2 pos, Vector2 size, int fontSize, Color col, Vector2 anchor, bool withOutline)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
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
            if (withOutline)
            {
                var ol = go.AddComponent<Outline>();
                ol.effectColor = new Color(0f, 0f, 0f, 0.85f);
                ol.effectDistance = new Vector2(1.5f, -1.5f);
            }
            return t;
        }

        private Button MakeSpriteButton(string name, Transform parent, Sprite sp, Vector2 pos, Vector2 size, Vector2 anchor, Action onClick)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = anchor;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var img = go.AddComponent<Image>();
            if (sp != null) { img.sprite = sp; img.preserveAspect = true; img.color = Color.white; }
            else { img.color = new Color(0.2f, 0.45f, 0.75f, 0.9f); }
            var btn = go.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(() => onClick?.Invoke());
            return btn;
        }
    }
}
