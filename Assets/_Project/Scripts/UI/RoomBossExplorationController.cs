using System;
using System.Collections.Generic;
using System.IO;
using BoomBa.Core;
using BoomBa.Monster;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.UI
{
    public class RoomBossExplorationController : MonoBehaviour
    {
        public CampaignPanelController campaignPanel;
        public LobbySceneController lobby;

        [Header("Mode Toggle (Normal vs Super / RISKY)")]
        public Image middleBackdropImage;
        public Sprite normalBackdropSprite;
        public Sprite superBackdropSprite;
        public Image[] islandImages;        // 7 island buttons' Images
        public Sprite[] normalIslandSprites; // 7 slices from map_boss.png
        public Sprite[] superIslandSprites;  // 7 slices from map_boss_super.png
        public SkeletonGraphic[] islandBossSpines; // 7 real Boss Spines on the 7 islands
        public Button normalModeBtn;
        public Button superModeBtn;
        public Text modeHeaderTitleTxt;

        [Header("Bottom Bar Actions")]
        public Button equipItemsBtn;
        public Button rankBossBtn;
        public Button chatBtn;

        [Header("ItemAvaMonster Row inside PopupGateBoss")]
        public RectTransform monsterAvatarRow;
        public Sprite[] monsterAvatarSprites; // ava_monster_1..28 (indexed by id or lookup)

        [Header("RankBoss Popup (993.8x597)")]
        public GameObject rankBossPopup;
        public Button rankBossBackdropBtn;
        public Button rankBossCloseBtn;
        public Button tabThisWeekBtn;
        public Button tabLastWeekBtn;
        public Button bossDropdownBtn;
        public Text bossDropdownLabel;
        public GameObject bossDropdownListRoot;
        public RectTransform rankBossListContent;
        public Text bestScoreWeekTxt;
        public Text bestScoreAllTxt;

        [Header("ToolTopBoss (190x60)")]
        public GameObject toolTopBossRoot;
        public Text toolTopBossTxt;
        public Button toolTopBossBackdropBtn;

        // Hook for UI_14 PopupSysTable
        public Action OnElementTableRequested;

        [Serializable] private class ElemMonsterEntry { public int id; public int type; }
        [Serializable] private class ElemMonsterWrapper { public ElemMonsterEntry[] dataElementMonster; }

        private bool _isSuperMode;
        private int _rankTab; // 0 = Tuần này, 1 = Tuần trước
        private int _rankFilterIsland; // 0..6
        private readonly Dictionary<int, int> _monsterElements = new Dictionary<int, int>();
        private readonly Dictionary<int, Sprite> _monsterAvatarLookup = new Dictionary<int, Sprite>();
        private bool _loadedDb;

        private static readonly string[] IslandNames =
        {
            "Đảo 1: Khu Rừng", "Đảo 2: Băng Tuyết", "Đảo 3: Sa Mạc",
            "Đảo 4: Bánh Kẹo", "Đảo 5: Nham Thạch", "Đảo 6: Thuyền Chiến", "Đảo 7: Đại Dương"
        };

        private static readonly int[][] IslandMonsterIds =
        {
            new[] { 1, 2, 3 },
            new[] { 4, 5, 6 },
            new[] { 13, 14, 15 },
            new[] { 10, 11, 12 },
            new[] { 7, 8, 9 },
            new[] { 23, 24, 25 },
            new[] { 26, 27, 28 },
        };

        private void Awake()
        {
            if (campaignPanel == null) campaignPanel = GetComponent<CampaignPanelController>();
            if (lobby == null) lobby = FindFirstObjectByType<LobbySceneController>();
            EnsureLoaded();
            WireButtons();
        }

        private void OnEnable()
        {
            EnsureLoaded();
            _isSuperMode = GameSessionConfig.IsSuperBossMode;
            ApplyModeVisuals();
            RefreshMonsterAvatars(0);
        }

        private void EnsureLoaded()
        {
            if (_loadedDb) return;
            _loadedDb = true;
            _monsterElements.Clear();
            _monsterAvatarLookup.Clear();

            string path = BoomBa.Core.BoomBaAssetPaths.ResolveAssetPath("Database", "element_monster.json");
            if (File.Exists(path))
            {
                try
                {
                    string raw = File.ReadAllText(path);
                    if (!string.IsNullOrEmpty(raw) && raw[0] == '\uFEFF') raw = raw.Substring(1);
                    var w = JsonUtility.FromJson<ElemMonsterWrapper>(raw);
                    if (w?.dataElementMonster != null)
                        foreach (var e in w.dataElementMonster) _monsterElements[e.id] = e.type;
                }
                catch { }
            }

            if (monsterAvatarSprites != null)
            {
                foreach (var sp in monsterAvatarSprites)
                {
                    if (sp == null) continue;
                    string n = sp.name; // ava_monster_X
                    int idx = n.LastIndexOf('_');
                    if (idx >= 0 && int.TryParse(n.Substring(idx + 1), out int mid))
                        _monsterAvatarLookup[mid] = sp;
                }
            }
        }

        private void WireButtons()
        {
            if (normalModeBtn != null) normalModeBtn.onClick.AddListener(() => SetSuperMode(false));
            if (superModeBtn != null) superModeBtn.onClick.AddListener(() => SetSuperMode(true));

            if (equipItemsBtn != null)
            {
                equipItemsBtn.onClick.AddListener(() =>
                {
                    lobby?.PlayClick();
                    if (lobby != null && lobby.equipPanel != null)
                    {
                        var ufo = lobby.equipPanel.GetComponent<UfoAndChooseEquipController>();
                        if (ufo != null)
                        {
                            lobby.equipPanel.gameObject.SetActive(true);
                            ufo.OpenChooseEquip();
                        }
                    }
                });
            }

            if (rankBossBtn != null) rankBossBtn.onClick.AddListener(OpenRankBoss);
            if (rankBossCloseBtn != null) rankBossCloseBtn.onClick.AddListener(CloseRankBoss);
            if (rankBossBackdropBtn != null) rankBossBackdropBtn.onClick.AddListener(CloseRankBoss);

            if (tabThisWeekBtn != null) tabThisWeekBtn.onClick.AddListener(() => { _rankTab = 0; RefreshRankBossList(); });
            if (tabLastWeekBtn != null) tabLastWeekBtn.onClick.AddListener(() => { _rankTab = 1; RefreshRankBossList(); });
            if (bossDropdownBtn != null) bossDropdownBtn.onClick.AddListener(ToggleBossDropdown);
            if (toolTopBossBackdropBtn != null) toolTopBossBackdropBtn.onClick.AddListener(() => { if (toolTopBossRoot != null) toolTopBossRoot.SetActive(false); });

            // Hook island buttons so clicking an island also updates ItemAvaMonster row for that island
            if (campaignPanel != null && campaignPanel.islandButtons != null)
            {
                for (int i = 0; i < campaignPanel.islandButtons.Length; i++)
                {
                    int islIdx = i;
                    if (campaignPanel.islandButtons[islIdx] != null)
                        campaignPanel.islandButtons[islIdx].onClick.AddListener(() => RefreshMonsterAvatars(islIdx));
                }
            }
        }

        public void SetSuperMode(bool super)
        {
            lobby?.PlayClick();
            _isSuperMode = super;
            GameSessionConfig.IsSuperBossMode = super;
            ApplyModeVisuals();
            RefreshGatePopup(GetSelectedStageId());
        }

        /// <summary>Refreshes the selected gate details from the stage database.</summary>
        public void RefreshGatePopup(int stageId)
        {
            if (campaignPanel == null) return;
            var data = MonsterSpawner.GetStageData(stageId);
            string stageName = data != null && !string.IsNullOrEmpty(data.name) ? data.name : $"Ải {stageId}";
            if (campaignPanel.selectedStageInfoText != null)
                campaignPanel.selectedStageInfoText.text = $"{stageName} ({(stageId >= 1001 ? "Siêu Khó" : "Thường")})\nThưởng: {data?.gold ?? 0} Vàng, {data?.exp ?? 0} EXP";

            if (campaignPanel.opponentInfoText != null)
            {
                var monsters = data != null ? data.data_monster : null;
                var lines = new List<string>();
                if (monsters != null)
                    for (int i = 0; i < monsters.Length; i++)
                        lines.Add($"#{monsters[i].id}");
                string detail = lines.Count > 0 ? string.Join(", ", lines) : "Chưa có dữ liệu quái";
                if (data != null && data.drop_item != null && data.drop_item.Length > 0)
                {
                    var drops = new List<string>();
                    foreach (var drop in data.drop_item)
                        if (drop != null) drops.Add($"#{drop.id} ({drop.percent}%)");
                    if (drops.Count > 0) detail += $"\nQuà rơi: {string.Join(", ", drops)}";
                }
                campaignPanel.opponentInfoText.text = $"Quái ({(monsters != null ? monsters.Length : 0)}): {detail}";
            }
            RefreshMonsterAvatars(Mathf.Clamp(((stageId >= 1000 ? stageId - 1000 : stageId) - 1) / 10, 0, 6));
        }

        private int GetSelectedStageId()
        {
            // CampaignPanel's selected stage is reflected in its stage highlight; use the current island's first gate as fallback.
            int island = 0;
            if (campaignPanel != null && campaignPanel.selectedStageInfoText != null)
            {
                string text = campaignPanel.selectedStageInfoText.text;
                int marker = text.IndexOf("Ải ", StringComparison.OrdinalIgnoreCase);
                if (marker >= 0)
                {
                    int start = marker + 3;
                    int end = start;
                    while (end < text.Length && char.IsDigit(text[end])) end++;
                    if (int.TryParse(text.Substring(start, end - start), out int parsed)) return parsed;
                }
            }
            return (GameSessionConfig.IsSuperBossMode ? 1000 : 0) + island + 1;
        }

        private void ApplyModeVisuals()
        {
            _isSuperMode = GameSessionConfig.IsSuperBossMode;
            if (middleBackdropImage != null)
                middleBackdropImage.sprite = _isSuperMode ? (superBackdropSprite ?? normalBackdropSprite) : normalBackdropSprite;

            if (islandImages != null)
            {
                var set = _isSuperMode ? superIslandSprites : normalIslandSprites;
                for (int i = 0; i < islandImages.Length; i++)
                {
                    if (islandImages[i] != null && set != null && i < set.Length && set[i] != null)
                        islandImages[i].sprite = set[i];
                }
            }

            if (normalModeBtn != null)
                normalModeBtn.transform.localScale = _isSuperMode ? Vector3.one * 0.92f : Vector3.one * 1.06f;
            if (superModeBtn != null)
                superModeBtn.transform.localScale = _isSuperMode ? Vector3.one * 1.06f : Vector3.one * 0.92f;

            if (modeHeaderTitleTxt != null)
                modeHeaderTitleTxt.text = _isSuperMode ? "THÁM HIỂM BOSS — SIÊU KHÓ (RISKY)" : "THÁM HIỂM BOSS — CHẾ ĐỘ THƯỜNG";

            // Ensure all 7 Boss Spines are initialized & playing Idle_Down
            if (islandBossSpines != null)
            {
                foreach (var sg in islandBossSpines)
                {
                    if (sg == null || sg.skeletonDataAsset == null) continue;
                    if (sg.Skeleton == null) sg.Initialize(true);
                    if (sg.AnimationState != null && sg.SkeletonData != null)
                    {
                        var anim = sg.SkeletonData.FindAnimation("Idle_Down")
                                   ?? sg.SkeletonData.FindAnimation("Idle")
                                   ?? (sg.SkeletonData.Animations.Count > 0 ? sg.SkeletonData.Animations.Items[0] : null);
                        if (anim != null) sg.AnimationState.SetAnimation(0, anim, true);
                    }
                }
            }
        }

        public void RefreshMonsterAvatars(int islandIndex)
        {
            EnsureLoaded();
            if (monsterAvatarRow == null) return;
            for (int i = monsterAvatarRow.childCount - 1; i >= 0; i--)
                Destroy(monsterAvatarRow.GetChild(i).gameObject);

            int idx = Mathf.Clamp(islandIndex, 0, IslandMonsterIds.Length - 1);
            int[] mids = IslandMonsterIds[idx];
            for (int i = 0; i < mids.Length; i++)
            {
                int mid = mids[i];
                int elem = _monsterElements.TryGetValue(mid, out int e) ? e : ((mid % 5) + 1);
                string elemName = GetMonsterElementName(elem);
                Sprite avaSp = _monsterAvatarLookup.TryGetValue(mid, out var s) ? s : null;
                if (avaSp == null && monsterAvatarSprites != null && monsterAvatarSprites.Length > 0)
                    avaSp = monsterAvatarSprites[Mathf.Abs(mid - 1) % monsterAvatarSprites.Length];

                var go = new GameObject($"ItemAvaMonster_{mid}");
                go.transform.SetParent(monsterAvatarRow, false);
                var rt = go.AddComponent<RectTransform>();
                rt.sizeDelta = new Vector2(88f, 88f);
                var im = go.AddComponent<Image>();
                im.sprite = avaSp;
                im.preserveAspect = true;
                var btn = go.AddComponent<Button>();
                btn.targetGraphic = im;

                // Element badge (dark alpha 0.78, white 15pt)
                var badge = new GameObject("Element");
                badge.transform.SetParent(go.transform, false);
                var brt = badge.AddComponent<RectTransform>();
                brt.anchorMin = new Vector2(0f, 0f); brt.anchorMax = new Vector2(1f, 0f);
                brt.pivot = new Vector2(0.5f, 0f);
                brt.anchoredPosition = new Vector2(0f, 2f);
                brt.sizeDelta = new Vector2(0f, 24f);
                badge.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.78f);
                CreateTxt("ElemTxt", badge.transform, elemName, Vector2.zero, new Vector2(84f, 22f), 15, Color.white, TextAnchor.MiddleCenter, true);

                int capId = mid;
                string capElem = elemName;
                btn.onClick.AddListener(() =>
                {
                    lobby?.PlayClick();
                    ShowToolTopBoss($"Quái #{capId} — Hệ {capElem}\nTương khắc: Kim › Mộc › Thổ › Thủy › Hỏa › Kim (+25% sát thương)");
                    OnElementTableRequested?.Invoke();
                });
            }
        }

        public void ShowToolTopBoss(string msg)
        {
            if (toolTopBossRoot == null) return;
            toolTopBossRoot.SetActive(true);
            toolTopBossRoot.transform.SetAsLastSibling();
            if (toolTopBossTxt != null) toolTopBossTxt.text = msg;
        }

        // ==================== RankBoss (993.8x597) ====================
        public void OpenRankBoss()
        {
            lobby?.PlayClick();
            if (rankBossPopup == null) return;
            rankBossPopup.SetActive(true);
            rankBossPopup.transform.SetAsLastSibling();
            if (bossDropdownListRoot != null) bossDropdownListRoot.SetActive(false);
            RefreshRankBossList();
        }

        public void CloseRankBoss()
        {
            lobby?.PlayClick();
            if (rankBossPopup != null) rankBossPopup.SetActive(false);
        }

        private void ToggleBossDropdown()
        {
            lobby?.PlayClick();
            if (bossDropdownListRoot != null)
                bossDropdownListRoot.SetActive(!bossDropdownListRoot.activeSelf);
        }

        public void SelectRankBossFilter(int islandIdx)
        {
            lobby?.PlayClick();
            _rankFilterIsland = Mathf.Clamp(islandIdx, 0, IslandNames.Length - 1);
            if (bossDropdownListRoot != null) bossDropdownListRoot.SetActive(false);
            RefreshRankBossList();
        }

        private void RefreshRankBossList()
        {
            if (bossDropdownLabel != null) bossDropdownLabel.text = IslandNames[_rankFilterIsland];
            if (tabThisWeekBtn != null) tabThisWeekBtn.GetComponent<Image>().color = _rankTab == 0 ? new Color(1f, 0.78f, 0.1f, 1f) : new Color(0.75f, 0.65f, 0.55f, 1f);
            if (tabLastWeekBtn != null) tabLastWeekBtn.GetComponent<Image>().color = _rankTab == 1 ? new Color(1f, 0.78f, 0.1f, 1f) : new Color(0.75f, 0.65f, 0.55f, 1f);

            if (rankBossListContent == null) return;
            for (int i = rankBossListContent.childCount - 1; i >= 0; i--)
                Destroy(rankBossListContent.GetChild(i).gameObject);

            string[] leaders = { "BoomerVN", "SátThủBom", "RồngLửa99", "TiênCáPro", "GấuTồVIP" };
            int baseSec = 28 + _rankFilterIsland * 9 + _rankTab * 4;
            for (int i = 0; i < leaders.Length; i++)
            {
                var row = new GameObject($"ItemRankBoss_{i + 1}");
                row.transform.SetParent(rankBossListContent, false);
                var rt = row.AddComponent<RectTransform>();
                rt.sizeDelta = new Vector2(830f, 64f);
                var bg = row.AddComponent<Image>();
                bg.color = i % 2 == 0 ? new Color(0.32f, 0.24f, 0.17f, 0.85f) : new Color(0.26f, 0.19f, 0.14f, 0.85f);

                int sec = baseSec + i * 7;
                string timeStr = FormatClearTime(sec);
                CreateTxt("Rank", row.transform, $"#{i + 1}", new Vector2(-360f, 0f), new Vector2(70f, 40f), 22, Color.yellow, TextAnchor.MiddleCenter, true);
                CreateTxt("Leader", row.transform, leaders[i], new Vector2(-170f, 0f), new Vector2(260f, 40f), 22, Color.white, TextAnchor.MiddleLeft, true);
                CreateTxt("Time", row.transform, timeStr, new Vector2(113f, 0f), new Vector2(150f, 40f), 22, new Color(0.42f, 0.95f, 1f, 1f), TextAnchor.MiddleCenter, true);
                CreateTxt("Team", row.transform, $"{2 - (i % 2)} người", new Vector2(313f, 0f), new Vector2(140f, 40f), 21, Color.white, TextAnchor.MiddleCenter, true);
            }

            if (bestScoreWeekTxt != null) bestScoreWeekTxt.text = $"Thành tích tốt nhất tuần này ({IslandNames[_rankFilterIsland]}): {FormatClearTime(baseSec)}";
            if (bestScoreAllTxt != null) bestScoreAllTxt.text = $"Kỷ lục mọi thời đại: {FormatClearTime(Mathf.Max(18, baseSec - 6))}";
        }

        public static string FormatClearTime(float totalSeconds)
        {
            int seconds = Mathf.Max(0, Mathf.FloorToInt(totalSeconds));
            return $"{seconds / 60:00}:{seconds % 60:00}";
        }

        public static string GetMonsterElementName(int type)
        {
            return BoomBa.Data.ElementSystem.GetElementName(type);
        }

        private static Text CreateTxt(string name, Transform parent, string text, Vector2 pos, Vector2 size, int fs, Color col, TextAnchor align, bool outline)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = pos; rt.sizeDelta = size;
            var t = go.AddComponent<Text>();
            t.text = text;
            t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            t.fontSize = fs; t.fontStyle = FontStyle.Bold;
            t.alignment = align; t.color = col; t.raycastTarget = false;
            if (outline)
            {
                var o = go.AddComponent<Outline>();
                o.effectColor = Color.black; o.effectDistance = new Vector2(1.4f, -1.4f);
            }
            return t;
        }
    }
}
