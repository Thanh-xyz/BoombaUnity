using BoomBa.Core;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.UI
{
    public class EventPopupController : MonoBehaviour
    {
        [Header("PopupEvent UI")]
        public Button closeButton;
        public Transform tabListContent;
        public Text eventTitleText;
        public Text eventTimeText;
        public Text eventDescText;
        public Text eventProgressText;
        public Transform milestoneListContent;
        public Text toastText;

        [Header("Sprites")]
        public Sprite tabFocusSprite;
        public Sprite tabDoingSprite;
        public Sprite itemBgSprite;
        public Sprite btnActiveSprite;
        public Sprite btnDisabledSprite;

        private LobbySceneController _lobby;
        private Font _font;
        private int _selectedEventId;

        public void Initialize(LobbySceneController lobby)
        {
            _lobby = lobby;
            _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ?? Resources.GetBuiltinResource<Font>("Arial.ttf");
            if (closeButton != null)
                closeButton.onClick.AddListener(() => { _lobby?.PlayClick(); _lobby?.CloseAllSubPanels(); });
        }

        public void SelectEvent(int eventId)
        {
            _selectedEventId = eventId;
            RefreshView();
        }

        public void RefreshView()
        {
            var events = EventAndQuickMenuManager.GetEvents();
            if (events.Count == 0) return;
            _selectedEventId = Mathf.Clamp(_selectedEventId, 0, events.Count - 1);

            // Rebuild left tabs
            if (tabListContent != null)
            {
                for (int i = tabListContent.childCount - 1; i >= 0; i--)
                    Destroy(tabListContent.GetChild(i).gameObject);

                for (int i = 0; i < events.Count; i++)
                {
                    var ev = events[i];
                    bool sel = (i == _selectedEventId);
                    var g = new GameObject($"TabEvt_{ev.id}");
                    g.transform.SetParent(tabListContent, false);
                    var rt = g.AddComponent<RectTransform>();
                    rt.sizeDelta = new Vector2(300f, 84f);
                    var le = g.AddComponent<LayoutElement>();
                    le.preferredWidth = 300f; le.preferredHeight = 84f;
                    var img = g.AddComponent<Image>();
                    bool useFocusDimmed = !sel && (tabDoingSprite == null || tabDoingSprite.name.Contains("event_doing"));
                    img.sprite = (sel || useFocusDimmed) ? tabFocusSprite : tabDoingSprite;
                    img.type = img.sprite != null ? Image.Type.Sliced : Image.Type.Simple;
                    img.color = sel ? Color.white : new Color(0.66f, 0.60f, 0.54f, 1f);
                    var btn = g.AddComponent<Button>();
                    btn.targetGraphic = img;
                    int capId = i;
                    btn.onClick.AddListener(() => { _lobby?.PlayClick(); SelectEvent(capId); });
                    CreateText("Title", g.transform, ev.title, Vector2.zero, new Vector2(270f, 64f), 17, sel ? new Color(1f, 0.92f, 0.3f, 1f) : Color.white, TextAnchor.MiddleCenter);
                }
            }

            // Right details & milestones
            var cur = events[_selectedEventId];
            int progress = cur.getProgress != null ? cur.getProgress() : 0;
            if (eventTitleText != null) eventTitleText.text = cur.title;
            if (eventTimeText != null) eventTimeText.text = cur.timeRange;
            if (eventDescText != null) eventDescText.text = cur.desc;
            if (eventProgressText != null) eventProgressText.text = $"Tiến độ hiện tại: {progress:N0}";

            if (milestoneListContent != null)
            {
                for (int i = milestoneListContent.childCount - 1; i >= 0; i--)
                    Destroy(milestoneListContent.GetChild(i).gameObject);

                for (int j = 0; j < cur.milestones.Length; j++)
                {
                    var m = cur.milestones[j];
                    bool claimed = EventAndQuickMenuManager.IsMilestoneClaimed(cur.id, j);
                    bool canClaim = EventAndQuickMenuManager.CanClaimMilestone(cur.id, j);

                    var row = new GameObject($"ItemEventReward_{j}");
                    row.transform.SetParent(milestoneListContent, false);
                    var rt = row.AddComponent<RectTransform>();
                    rt.sizeDelta = new Vector2(620f, 92f);
                    var le = row.AddComponent<LayoutElement>();
                    le.preferredWidth = 620f; le.preferredHeight = 92f;
                    var bg = row.AddComponent<Image>();
                    bg.sprite = itemBgSprite;
                    bg.type = itemBgSprite != null ? Image.Type.Sliced : Image.Type.Simple;

                    CreateText("Desc", row.transform, $"{m.desc}  ({Mathf.Min(progress, m.target):N0}/{m.target:N0})", new Vector2(-80f, 20f), new Vector2(420f, 30f), 16, new Color(1f, 0.88f, 0.35f, 1f), TextAnchor.MiddleLeft);
                    CreateText("Reward", row.transform, $"Thưởng: {m.gold:N0} Gold • {m.gem} Gem • {m.stamina} TL • {m.sweepTickets} Vé", new Vector2(-80f, -16f), new Vector2(420f, 28f), 14, new Color(0.82f, 0.96f, 1f, 1f), TextAnchor.MiddleLeft);

                    var bGo = new GameObject("BtnClaim");
                    bGo.transform.SetParent(row.transform, false);
                    var bRt = bGo.AddComponent<RectTransform>();
                    bRt.anchoredPosition = new Vector2(225f, 0f);
                    bRt.sizeDelta = new Vector2(130f, 48f);
                    var bImg = bGo.AddComponent<Image>();
                    bImg.sprite = canClaim ? btnActiveSprite : btnDisabledSprite;
                    bImg.type = bImg.sprite != null ? Image.Type.Sliced : Image.Type.Simple;
                    bImg.color = canClaim ? Color.white : new Color(0.6f, 0.62f, 0.68f, 1f);
                    var btn = bGo.AddComponent<Button>();
                    btn.targetGraphic = bImg;
                    btn.interactable = canClaim;

                    string lbl = claimed ? "Đã nhận" : (canClaim ? "Nhận" : "Chưa đạt");
                    CreateText("Lbl", bGo.transform, lbl, Vector2.zero, new Vector2(120f, 36f), 16, Color.white, TextAnchor.MiddleCenter);

                    int capEvt = cur.id;
                    int capIdx = j;
                    btn.onClick.AddListener(() =>
                    {
                        _lobby?.PlayClick();
                        if (EventAndQuickMenuManager.TryClaimMilestone(capEvt, capIdx, out string summary))
                        {
                            if (toastText != null) toastText.text = $"Nhận thưởng thành công: {summary}!";
                            RefreshView();
                            _lobby?.RefreshAll();
                        }
                    });
                }
            }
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
            ol.effectDistance = new Vector2(1.1f, -1.1f);
            return t;
        }
    }
}
