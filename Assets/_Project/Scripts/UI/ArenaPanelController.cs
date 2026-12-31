using System.Collections.Generic;
using BoomBa.Core;
using BoomBa.Data;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.UI
{
    public class ArenaPanelController : MonoBehaviour
    {
        [Header("Core & Spine")]
        public Button backButton;
        public FullEquipRosterCatalog rosterCatalog;
        public Material spineUiMaterial;
        public SearchArenaOverlay searchOverlay;

        [Header("SlotMe")]
        public SkeletonGraphic meHeroSpine;
        public Text meNameText;
        public Image meRankSmallIcon;
        public Text meLevelText;

        [Header("PanelPoint (Group Stage - 16 Players)")]
        public GameObject panelPointRoot;
        public Transform standingsContent;
        public Text yourRankIndexText;
        public Text yourRankNameText;
        public Text yourRankPointsText;
        public Text groupTimerText;
        public Button infoRuleButton;
        public GameObject ruleTooltipGo;

        [Header("PanelKnockout (8 / 4 / 2 / End)")]
        public GameObject panelKnockoutRoot;
        public SkeletonGraphic enemyHeroSpine;
        public GameObject enemyWaitingIcon;
        public Text enemyNameText;
        public Image roundLabelImage;
        public Text roundStatusText;
        public Text knockoutTimerText;

        [Header("Stage Controls & Start")]
        public Button tabGroupButton;
        public Button tabKnockoutButton;
        public Button resetTournamentButton;
        public Button startArenaButton;

        [Header("Sprites")]
        public Sprite rowBg0;
        public Sprite rowBg1;
        public Sprite[] roundLabelSprites; // label_1..5
        public Sprite[] rankSmallSprites;  // 34

        private LobbySceneController _lobby;
        private Font _font;
        private float _timerTick;
        private bool _showKnockoutTab;

        public int LastStandingRowCount { get; private set; }

        public void Initialize(LobbySceneController lobby)
        {
            _lobby = lobby;
            _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (_font == null) _font = Resources.GetBuiltinResource<Font>("Arial.ttf");

            if (backButton != null)
                backButton.onClick.AddListener(() => { _lobby?.PlayClick(); _lobby?.CloseAllSubPanels(); });
            if (infoRuleButton != null)
                infoRuleButton.onClick.AddListener(() =>
                {
                    _lobby?.PlayClick();
                    if (ruleTooltipGo != null) ruleTooltipGo.SetActive(!ruleTooltipGo.activeSelf);
                });
            if (tabGroupButton != null)
                tabGroupButton.onClick.AddListener(() =>
                {
                    _lobby?.PlayClick();
                    _showKnockoutTab = false;
                    RefreshView();
                });
            if (tabKnockoutButton != null)
                tabKnockoutButton.onClick.AddListener(() =>
                {
                    _lobby?.PlayClick();
                    _showKnockoutTab = true;
                    RefreshView();
                });
            if (resetTournamentButton != null)
                resetTournamentButton.onClick.AddListener(() =>
                {
                    _lobby?.PlayClick();
                    ArenaTournamentManager.ResetTournament();
                    RefreshView();
                });
            if (startArenaButton != null)
                startArenaButton.onClick.AddListener(OnClickStartArena);

            if (ruleTooltipGo != null) ruleTooltipGo.SetActive(false);
            EnsureBracketHistoryButton();
        }

        private GameObject _historyModalGo;
        private Text _historyModalBodyText;

        private void EnsureBracketHistoryButton()
        {
            if (transform.Find("Button_BracketHistory") != null) return;
            var btnGo = new GameObject("Button_BracketHistory");
            btnGo.transform.SetParent(transform, false);
            var rt = btnGo.AddComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(1f, 1f);
            rt.anchoredPosition = new Vector2(-24f, -86f);
            rt.sizeDelta = new Vector2(148f, 42f);
            var img = btnGo.AddComponent<Image>();
            img.color = new Color(0.18f, 0.45f, 0.78f, 0.95f);
            var btn = btnGo.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(OpenBracketHistoryModal);

            var tGo = new GameObject("Label");
            tGo.transform.SetParent(btnGo.transform, false);
            var trt = tGo.AddComponent<RectTransform>();
            trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one;
            trt.offsetMin = Vector2.zero; trt.offsetMax = Vector2.zero;
            var txt = tGo.AddComponent<Text>();
            txt.font = _font; txt.fontSize = 15; txt.alignment = TextAnchor.MiddleCenter;
            txt.color = Color.white; txt.text = "Lịch sử (30 ô)";
        }

        public void OpenBracketHistoryModal()
        {
            _lobby?.PlayClick();
            if (_historyModalGo == null)
            {
                _historyModalGo = new GameObject("PopupHistoryArena_30Slots");
                _historyModalGo.transform.SetParent(transform, false);
                var rt = _historyModalGo.AddComponent<RectTransform>();
                rt.anchorMin = new Vector2(0.12f, 0.12f); rt.anchorMax = new Vector2(0.88f, 0.88f);
                rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
                var bg = _historyModalGo.AddComponent<Image>();
                bg.color = new Color(0.08f, 0.11f, 0.18f, 0.96f);

                var closeGo = new GameObject("CloseBtn");
                closeGo.transform.SetParent(_historyModalGo.transform, false);
                var crt = closeGo.AddComponent<RectTransform>();
                crt.anchorMin = crt.anchorMax = new Vector2(1f, 1f); crt.pivot = new Vector2(1f, 1f);
                crt.anchoredPosition = new Vector2(-10f, -10f); crt.sizeDelta = new Vector2(88f, 36f);
                var cImg = closeGo.AddComponent<Image>(); cImg.color = new Color(0.8f, 0.25f, 0.25f, 1f);
                var cBtn = closeGo.AddComponent<Button>(); cBtn.targetGraphic = cImg;
                cBtn.onClick.AddListener(() => { _lobby?.PlayClick(); _historyModalGo.SetActive(false); });
                var ctGo = new GameObject("Txt"); ctGo.transform.SetParent(closeGo.transform, false);
                var ctrt = ctGo.AddComponent<RectTransform>(); ctrt.anchorMin = Vector2.zero; ctrt.anchorMax = Vector2.one;
                ctrt.offsetMin = Vector2.zero; ctrt.offsetMax = Vector2.zero;
                var cTxt = ctGo.AddComponent<Text>(); cTxt.font = _font; cTxt.fontSize = 15; cTxt.alignment = TextAnchor.MiddleCenter;
                cTxt.color = Color.white; cTxt.text = "Đóng";

                var bodyGo = new GameObject("BodyText");
                bodyGo.transform.SetParent(_historyModalGo.transform, false);
                var brt = bodyGo.AddComponent<RectTransform>();
                brt.anchorMin = new Vector2(0.04f, 0.05f); brt.anchorMax = new Vector2(0.96f, 0.86f);
                brt.offsetMin = Vector2.zero; brt.offsetMax = Vector2.zero;
                _historyModalBodyText = bodyGo.AddComponent<Text>();
                _historyModalBodyText.font = _font; _historyModalBodyText.fontSize = 15;
                _historyModalBodyText.alignment = TextAnchor.UpperLeft; _historyModalBodyText.color = Color.white;
            }

            // Read-only view of persisted 30-slot bracket history — NEVER re-rolls current opponent
            string[] slots = ArenaTournamentManager.GetBracketHistorySlots();
            var sb = new System.Text.StringBuilder();
            sb.AppendLine("LỊCH SỬ CÂY ĐẤU ĐẤU TRƯỜNG (30 Ô):");
            for (int i = 0; i < slots.Length; i++)
            {
                string val = string.IsNullOrEmpty(slots[i]) ? "(Trống)" : slots[i];
                sb.Append($"[{i + 1:00}] {val}");
                sb.Append((i % 3 == 2) ? "\n" : "   |   ");
            }
            if (_historyModalBodyText != null) _historyModalBodyText.text = sb.ToString();
            _historyModalGo.SetActive(true);
            _historyModalGo.transform.SetAsLastSibling();
        }

        private void Update()
        {
            if (!gameObject.activeInHierarchy) return;
            _timerTick += Time.unscaledDeltaTime;
            if (_timerTick >= 0.5f)
            {
                _timerTick = 0f;
                UpdateTimerTexts();
            }
        }

        private void UpdateTimerTexts()
        {
            int sec = ArenaTournamentManager.RemainingSeconds;
            int hh = sec / 3600;
            int mm = (sec % 3600) / 60;
            int ss = sec % 60;
            string s = hh > 0 ? $"{hh:00}:{mm:00}:{ss:00}" : $"{mm:00}:{ss:00}";
            if (groupTimerText != null) groupTimerText.text = s;
            if (knockoutTimerText != null) knockoutTimerText.text = s;
        }

        public void OnClickStartArena()
        {
            _lobby?.PlayClick();
            if (ArenaTournamentManager.CurrentStatus == ArenaTournamentManager.STATUS_ARENA_END)
            {
                ArenaTournamentManager.ResetTournament();
                RefreshView();
                return;
            }
            if (searchOverlay != null)
                searchOverlay.StartSearch(_lobby, true, 1.8f);
        }

        public void RefreshView()
        {
            string pName = string.IsNullOrEmpty(GameSessionConfig.PlayerName) ? "BoomerVN" : GameSessionConfig.PlayerName;
            if (meNameText != null) meNameText.text = pName;
            if (meLevelText != null) meLevelText.text = $"Lv.{PlayerEconomy.UserLevel}";

            var curRank = RankSystem.GetCurrentRank();
            int rankIdx = Mathf.Clamp(curRank.id - 1, 0, 33);
            if (meRankSmallIcon != null && rankSmallSprites != null && rankIdx < rankSmallSprites.Length)
            {
                meRankSmallIcon.sprite = rankSmallSprites[rankIdx];
                meRankSmallIcon.preserveAspect = true;
            }

            ApplyHeroSpine(meHeroSpine, ResolvePlayerAvatarId());

            int status = ArenaTournamentManager.CurrentStatus;
            if (_showKnockoutTab && status == ArenaTournamentManager.STATUS_ARENA_GROUP)
                status = ArenaTournamentManager.STATUS_ARENA_GROUP_8;
            bool isGroup = (status == ArenaTournamentManager.STATUS_ARENA_GROUP);
            if (panelPointRoot != null) panelPointRoot.SetActive(isGroup);
            if (panelKnockoutRoot != null) panelKnockoutRoot.SetActive(!isGroup);

            // Always rebuild standings so data is fresh
            RebuildStandings();

            if (!isGroup)
            {
                RefreshKnockoutView(status);
            }

            UpdateTimerTexts();
        }

        private void RebuildStandings()
        {
            if (standingsContent == null) return;
            for (int i = standingsContent.childCount - 1; i >= 0; i--)
                Destroy(standingsContent.GetChild(i).gameObject);

            List<ArenaStandingEntry> list = ArenaTournamentManager.GetSortedStandings(out int myRank);
            LastStandingRowCount = list.Count;

            for (int i = 0; i < list.Count; i++)
            {
                var item = list[i];
                var rowGo = new GameObject($"ItemArenaRank_{i + 1}");
                rowGo.transform.SetParent(standingsContent, false);
                var rt = rowGo.AddComponent<RectTransform>();
                rt.sizeDelta = new Vector2(468f, 38f);
                var le = rowGo.AddComponent<LayoutElement>();
                le.preferredWidth = 468f;
                le.preferredHeight = 38f;

                var bg = rowGo.AddComponent<Image>();
                bg.sprite = (i % 2 == 0) ? rowBg0 : rowBg1;
                bg.type = bg.sprite != null ? Image.Type.Sliced : Image.Type.Simple;
                bg.color = item.isPlayer ? new Color(1f, 0.92f, 0.45f, 1f) : Color.white;

                Color txtCol = item.isPlayer ? new Color(1f, 0.96f, 0.35f, 1f) : Color.white;
                CreateText("STT", rowGo.transform, $"#{i + 1}", new Vector2(-190f, 0f), new Vector2(64f, 32f), 17, txtCol, TextAnchor.MiddleCenter);
                CreateText("Name", rowGo.transform, item.name, new Vector2(-15f, 0f), new Vector2(240f, 32f), 17, txtCol, TextAnchor.MiddleLeft);
                CreateText("Points", rowGo.transform, $"{item.points} đ", new Vector2(175f, 0f), new Vector2(100f, 32f), 17, new Color(0.42f, 0.98f, 0.55f, 1f), TextAnchor.MiddleRight);
            }

            string pName = string.IsNullOrEmpty(GameSessionConfig.PlayerName) ? "BoomerVN" : GameSessionConfig.PlayerName;
            if (yourRankIndexText != null) yourRankIndexText.text = $"#{myRank}";
            if (yourRankNameText != null) yourRankNameText.text = pName;
            if (yourRankPointsText != null) yourRankPointsText.text = $"{ArenaTournamentManager.PlayerArenaPoints} đ";
        }

        private void RefreshKnockoutView(int status)
        {
            int labelIdx = status switch
            {
                ArenaTournamentManager.STATUS_ARENA_GROUP_8 => 0,
                ArenaTournamentManager.STATUS_ARENA_GROUP_4 => 1,
                ArenaTournamentManager.STATUS_ARENA_GROUP_2 => 2,
                _ => 3
            };
            if (roundLabelImage != null && roundLabelSprites != null && labelIdx < roundLabelSprites.Length && roundLabelSprites[labelIdx] != null)
            {
                roundLabelImage.sprite = roundLabelSprites[labelIdx];
                roundLabelImage.preserveAspect = true;
            }

            if (roundStatusText != null)
            {
                roundStatusText.text = status switch
                {
                    ArenaTournamentManager.STATUS_ARENA_GROUP_8 => "VÒNG TỨ KẾT (TOP 8)",
                    ArenaTournamentManager.STATUS_ARENA_GROUP_4 => "VÒNG BÁN KẾT (TOP 4)",
                    ArenaTournamentManager.STATUS_ARENA_GROUP_2 => "TRẬN CHUNG KẾT",
                    _ => ArenaTournamentManager.IsPlayerEliminated ? "ĐÃ BỊ LOẠI — BẤM TÌM TRẬN ĐỂ MỞ GIẢI MỚI" : "VÔ ĐỊCH ĐẤU TRƯỜNG!"
                };
            }

            var opp = ArenaTournamentManager.RollMatchOpponent(true);
            bool showEnemy = status != ArenaTournamentManager.STATUS_ARENA_END;
            if (enemyWaitingIcon != null) enemyWaitingIcon.SetActive(!showEnemy);
            if (enemyHeroSpine != null) enemyHeroSpine.gameObject.SetActive(showEnemy);
            if (enemyNameText != null) enemyNameText.text = showEnemy ? opp.name : "Chờ giải mới";
            if (showEnemy) ApplyHeroSpine(enemyHeroSpine, ResolveDefaultHeroAvatarId(opp.heroId));
        }

        private int ResolvePlayerAvatarId()
        {
            var skin = CosmeticBonusManager.GetActiveSkin();
            if (skin != null && skin.id > 0) return skin.id;
            return ResolveDefaultHeroAvatarId(GameSessionConfig.SelectedHeroId);
        }

        private static int ResolveDefaultHeroAvatarId(int heroId)
        {
            return heroId switch { 1 => 1, 2 => 11, 3 => 21, 4 => 31, 5 => 41, 6 => 51, 7 => 84, _ => 1 };
        }

        private void ApplyHeroSpine(SkeletonGraphic sg, int avatarId)
        {
            if (sg == null) return;
            SkeletonDataAsset asset = rosterCatalog != null ? rosterCatalog.GetHeroSkeleton(avatarId) : null;
            if (asset == null && _lobby != null && _lobby.heroCatalog != null)
            {
                int idx = Mathf.Clamp(GameSessionConfig.SelectedHeroId - 1, 0, _lobby.heroCatalog.Length - 1);
                asset = _lobby.heroCatalog[idx] != null ? _lobby.heroCatalog[idx].skeletonDataAsset : null;
            }
            if (asset == null) return;

            sg.skeletonDataAsset = asset;
            if (spineUiMaterial != null) sg.material = spineUiMaterial;
            sg.Initialize(true);
            if (sg.AnimationState != null && sg.SkeletonData != null)
            {
                string anim = sg.SkeletonData.FindAnimation("Idle_Down") != null ? "Idle_Down" :
                    (sg.SkeletonData.Animations.Count > 0 ? sg.SkeletonData.Animations.Items[0].Name : "");
                if (!string.IsNullOrEmpty(anim)) sg.AnimationState.SetAnimation(0, anim, true);
            }
        }

        private Text CreateText(string name, Transform parent, string content, Vector2 pos, Vector2 size, int fontSize, Color color, TextAnchor align)
        {
            var g = new GameObject(name);
            g.transform.SetParent(parent, false);
            var rt = g.AddComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var t = g.AddComponent<Text>();
            t.font = _font;
            t.text = content;
            t.fontSize = fontSize;
            t.fontStyle = FontStyle.Bold;
            t.color = color;
            t.alignment = align;
            t.raycastTarget = false;
            var ol = g.AddComponent<Outline>();
            ol.effectColor = new Color(0f, 0f, 0f, 0.85f);
            ol.effectDistance = new Vector2(1.2f, -1.2f);
            return t;
        }
    }
}
