using System.Collections.Generic;
using BoomBa.Core;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.UI
{
    public class GiftRankAndRankUpController : MonoBehaviour
    {
        [Header("PopupGiftRank")]
        public GameObject popupGiftRank;
        public Transform listContent;
        public Button giftCloseButton;
        public Text noteText;

        [Header("PopupRankUp")]
        public GameObject popupRankUp;
        public Image rankUpIcon;
        public Text rankUpNameText;
        public Button rankUpOkButton;

        [Header("Sprites")]
        public Sprite itemBgSprite;
        public Sprite medalIconSprite;
        public Sprite gemIconSprite;
        public Sprite claimBtnSprite;
        public Sprite[] rankLargeSprites; // rank_1..34 (index = id - 1)

        private LobbySceneController _lobby;
        private Font _font;

        public int LastRenderedRowCount { get; private set; }

        public void Initialize(LobbySceneController lobby)
        {
            _lobby = lobby;
            _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (_font == null) _font = Resources.GetBuiltinResource<Font>("Arial.ttf");

            if (giftCloseButton != null)
                giftCloseButton.onClick.AddListener(CloseGiftRank);
            if (rankUpOkButton != null)
                rankUpOkButton.onClick.AddListener(CloseRankUp);

            if (popupGiftRank != null) popupGiftRank.SetActive(false);
            if (popupRankUp != null) popupRankUp.SetActive(false);
        }

        public void OpenGiftRank()
        {
            _lobby?.PlayClick();
            if (popupGiftRank == null) return;
            transform.SetAsLastSibling();
            popupGiftRank.SetActive(true);
            popupGiftRank.transform.SetAsLastSibling();
            RefreshGiftRankList();
        }

        public void CloseGiftRank()
        {
            _lobby?.PlayClick();
            if (popupGiftRank != null) popupGiftRank.SetActive(false);
        }

        public void ShowRankUp(int rankId)
        {
            if (popupRankUp == null) return;
            var entry = RankSystem.GetRankById(rankId);
            if (rankUpIcon != null)
            {
                Sprite sp = GetRankSprite(rankId);
                if (sp != null)
                {
                    rankUpIcon.sprite = sp;
                    rankUpIcon.preserveAspect = true;
                }
            }
            if (rankUpNameText != null)
                rankUpNameText.text = entry != null ? $"{entry.name} ({entry.trophy} Cúp)" : $"Bậc #{rankId}";

            popupRankUp.SetActive(true);
            popupRankUp.transform.SetAsLastSibling();
        }

        public void CloseRankUp()
        {
            _lobby?.PlayClick();
            if (popupRankUp != null) popupRankUp.SetActive(false);
        }

        public Sprite GetRankSprite(int rankId)
        {
            if (rankLargeSprites == null || rankLargeSprites.Length == 0) return null;
            int idx = Mathf.Clamp(rankId - 1, 0, rankLargeSprites.Length - 1);
            return rankLargeSprites[idx];
        }

        public void RefreshGiftRankList()
        {
            if (listContent == null) return;
            for (int i = listContent.childCount - 1; i >= 0; i--)
                Destroy(listContent.GetChild(i).gameObject);

            IReadOnlyList<RankDbEntry> all = RankSystem.GetAllRanks();
            LastRenderedRowCount = 0;

            if (noteText != null)
                noteText.text = $"Cúp hiện tại: {RankSystem.Trophy:N0}  •  Huy hiệu: {RankSystem.Medals:N0}  •  Mỗi mốc chỉ nhận 1 lần";

            // Render descending from id=34 (Bá vương) down to id=1 (Chưa xếp hạng)
            for (int i = all.Count - 1; i >= 0; i--)
            {
                var r = all[i];
                BuildGiftRow(r);
                LastRenderedRowCount++;
            }
        }

        private void BuildGiftRow(RankDbEntry entry)
        {
            var rowGo = new GameObject($"ItemGiftRank_{entry.id}");
            rowGo.transform.SetParent(listContent, false);
            var rt = rowGo.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(630f, 128f);
            var le = rowGo.AddComponent<LayoutElement>();
            le.preferredWidth = 630f;
            le.preferredHeight = 128f;

            var bg = rowGo.AddComponent<Image>();
            bg.sprite = itemBgSprite;
            bg.type = itemBgSprite != null ? Image.Type.Sliced : Image.Type.Simple;
            bg.color = Color.white;

            // Rank Icon (100x100 on left)
            var iconGo = new GameObject("RankIcon");
            iconGo.transform.SetParent(rowGo.transform, false);
            var iconRt = iconGo.AddComponent<RectTransform>();
            iconRt.anchoredPosition = new Vector2(-245f, 0f);
            iconRt.sizeDelta = new Vector2(96f, 96f);
            var iconImg = iconGo.AddComponent<Image>();
            iconImg.sprite = GetRankSprite(entry.id);
            iconImg.preserveAspect = true;
            iconImg.raycastTarget = false;

            // Rank Name + Trophy Req
            CreateText("RankName", rowGo.transform, entry.name, new Vector2(-95f, 24f), new Vector2(180f, 34f), 22, new Color(1f, 0.87f, 0.25f, 1f), TextAnchor.MiddleLeft);
            CreateText("TrophyReq", rowGo.transform, $"{entry.trophy:N0} Cúp", new Vector2(-95f, -14f), new Vector2(180f, 28f), 17, new Color(0.85f, 0.96f, 1f, 1f), TextAnchor.MiddleLeft);

            // Rewards
            int medals = RankSystem.GetBonusMedals(entry);
            int gems = RankSystem.GetBonusGems(entry);
            if (medals <= 0 && gems <= 0)
            {
                CreateText("NoReward", rowGo.transform, "Không có thưởng.", new Vector2(75f, 0f), new Vector2(170f, 30f), 16, new Color(0.75f, 0.78f, 0.82f, 1f), TextAnchor.MiddleCenter);
            }
            else
            {
                float x = 26f;
                if (medals > 0)
                {
                    CreateRewardChip(rowGo.transform, medalIconSprite, $"x{medals}", new Vector2(x, 0f));
                    x += 92f;
                }
                if (gems > 0)
                {
                    CreateRewardChip(rowGo.transform, gemIconSprite, $"x{gems}", new Vector2(x, 0f));
                }
            }

            // Claim button
            bool claimed = RankSystem.IsRankMilestoneClaimed(entry.id);
            bool canClaim = RankSystem.CanClaimRankMilestone(entry.id);
            bool hasReward = (medals > 0 || gems > 0);

            var btnGo = new GameObject("BtnClaim");
            btnGo.transform.SetParent(rowGo.transform, false);
            var btnRt = btnGo.AddComponent<RectTransform>();
            btnRt.anchoredPosition = new Vector2(236f, 0f);
            btnRt.sizeDelta = new Vector2(126f, 48f);
            var btnImg = btnGo.AddComponent<Image>();
            btnImg.sprite = claimBtnSprite;
            btnImg.type = claimBtnSprite != null ? Image.Type.Sliced : Image.Type.Simple;

            var btn = btnGo.AddComponent<Button>();
            btn.targetGraphic = btnImg;

            string btnLabel;
            if (!hasReward)
            {
                btnLabel = "—";
                btnImg.color = new Color(0.45f, 0.45f, 0.48f, 0.8f);
                btn.interactable = false;
            }
            else if (claimed)
            {
                btnLabel = "Đã nhận";
                btnImg.color = new Color(0.5f, 0.52f, 0.55f, 1f);
                btn.interactable = false;
            }
            else if (canClaim)
            {
                btnLabel = "Nhận Mốc";
                btnImg.color = new Color(0.32f, 0.92f, 0.45f, 1f);
                btn.interactable = true;
                int capturedId = entry.id;
                btn.onClick.AddListener(() =>
                {
                    _lobby?.PlayClick();
                    if (RankSystem.TryClaimRankMilestone(capturedId, out _, out _))
                    {
                        RefreshGiftRankList();
                        _lobby?.RefreshAll();
                    }
                });
            }
            else
            {
                btnLabel = "Chưa đạt";
                btnImg.color = new Color(0.55f, 0.55f, 0.6f, 0.9f);
                btn.interactable = false;
            }

            CreateText("Label", btnGo.transform, btnLabel, Vector2.zero, new Vector2(118f, 38f), 17, Color.white, TextAnchor.MiddleCenter);
        }

        private void CreateRewardChip(Transform parent, Sprite icon, string amount, Vector2 pos)
        {
            var g = new GameObject("RewardChip");
            g.transform.SetParent(parent, false);
            var rt = g.AddComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(84f, 80f);

            var imgGo = new GameObject("Icon");
            imgGo.transform.SetParent(g.transform, false);
            var iRt = imgGo.AddComponent<RectTransform>();
            iRt.anchoredPosition = new Vector2(0f, 12f);
            iRt.sizeDelta = new Vector2(46f, 46f);
            var img = imgGo.AddComponent<Image>();
            img.sprite = icon;
            img.preserveAspect = true;
            img.raycastTarget = false;

            CreateText("Qty", g.transform, amount, new Vector2(0f, -24f), new Vector2(84f, 24f), 16, Color.white, TextAnchor.MiddleCenter);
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
