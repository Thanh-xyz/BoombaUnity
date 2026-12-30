using BoomBa.Core;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.UI
{
    public class ChatPopupController : MonoBehaviour
    {
        [Header("PopupChat UI")]
        public Button closeButton;
        public Button[] channelTabButtons; // 0: Thế giới, 1: Bang hội, 2: Phòng, 3: Hệ thống
        public Transform messagesContent;
        public ScrollRect scrollRect;
        public Text speakerCountText;
        public InputField messageInput;
        public Button sendButton;
        public Button[] quickPhraseButtons;

        [Header("Sprites")]
        public Sprite bubbleMeSprite;
        public Sprite bubbleOtherSprite;
        public Sprite avatarBorderSprite;
        public Sprite tabOnSprite;
        public Sprite tabOffSprite;
        public Sprite[] userAvatarSprites; // 33

        private LobbySceneController _lobby;
        private Font _font;
        private ChatChannel _currentChannel = ChatChannel.World;
        private static readonly string[] QuickPhrases =
        {
            "Chào mọi người!",
            "Ai lập team 2v2 không?",
            "GG! Trận đấu quá hay!"
        };

        public void Initialize(LobbySceneController lobby)
        {
            _lobby = lobby;
            _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ?? Resources.GetBuiltinResource<Font>("Arial.ttf");

            if (closeButton != null) closeButton.onClick.AddListener(() => { _lobby?.PlayClick(); _lobby?.CloseAllSubPanels(); });
            if (sendButton != null) sendButton.onClick.AddListener(OnClickSend);

            if (channelTabButtons != null)
            {
                for (int i = 0; i < channelTabButtons.Length; i++)
                {
                    ChatChannel ch = (ChatChannel)i;
                    if (channelTabButtons[i] != null)
                        channelTabButtons[i].onClick.AddListener(() => SelectChannel(ch));
                }
            }

            if (quickPhraseButtons != null)
            {
                for (int i = 0; i < quickPhraseButtons.Length && i < QuickPhrases.Length; i++)
                {
                    string phrase = QuickPhrases[i];
                    if (quickPhraseButtons[i] != null)
                        quickPhraseButtons[i].onClick.AddListener(() =>
                        {
                            _lobby?.PlayClick();
                            if (SocialManager.SendChat(_currentChannel, phrase)) RefreshMessages();
                        });
                }
            }
        }

        private void OnEnable()
        {
            SocialManager.OnChatUpdated += OnChatUpdated;
        }

        private void OnDisable()
        {
            SocialManager.OnChatUpdated -= OnChatUpdated;
        }

        private void OnChatUpdated(ChatChannel ch)
        {
            if (ch == _currentChannel && gameObject.activeInHierarchy)
                RefreshMessages();
        }

        public void SelectChannel(ChatChannel ch)
        {
            _lobby?.PlayClick();
            _currentChannel = ch;
            RefreshView();
        }

        public void OnClickSend()
        {
            _lobby?.PlayClick();
            string txt = messageInput != null ? messageInput.text : "";
            if (SocialManager.SendChat(_currentChannel, txt))
            {
                if (messageInput != null) messageInput.text = "";
                RefreshMessages();
            }
        }

        public void RefreshView()
        {
            if (speakerCountText != null) speakerCountText.text = $"x{SocialManager.SpeakerCount}";

            if (channelTabButtons != null)
            {
                for (int i = 0; i < channelTabButtons.Length; i++)
                {
                    if (channelTabButtons[i] != null && channelTabButtons[i].image != null)
                    {
                        bool on = (i == (int)_currentChannel);
                        if (tabOnSprite != null && tabOffSprite != null)
                            channelTabButtons[i].image.sprite = on ? tabOnSprite : tabOffSprite;
                        channelTabButtons[i].image.color = on ? Color.white : new Color(0.76f, 0.8f, 0.86f, 1f);
                    }
                }
            }
            RefreshMessages();
        }

        public void RefreshMessages()
        {
            if (messagesContent == null) return;
            for (int i = messagesContent.childCount - 1; i >= 0; i--)
                Destroy(messagesContent.GetChild(i).gameObject);

            var list = SocialManager.GetMessages(_currentChannel);
            for (int i = 0; i < list.Count; i++)
            {
                var m = list[i];
                var row = new GameObject($"Msg_{i}");
                row.transform.SetParent(messagesContent, false);
                var rt = row.AddComponent<RectTransform>();
                rt.sizeDelta = new Vector2(920f, 76f);
                var le = row.AddComponent<LayoutElement>();
                le.preferredWidth = 920f; le.preferredHeight = 76f;

                float avaX = m.isMe ? 415f : -415f;
                float bubX = m.isMe ? 90f : -90f;

                // Avatar + border
                var avaGo = new GameObject("Avatar");
                avaGo.transform.SetParent(row.transform, false);
                var aRt = avaGo.AddComponent<RectTransform>();
                aRt.anchoredPosition = new Vector2(avaX, 0f);
                aRt.sizeDelta = new Vector2(58f, 58f);
                var aImg = avaGo.AddComponent<Image>();
                if (userAvatarSprites != null && userAvatarSprites.Length > 0)
                    aImg.sprite = userAvatarSprites[Mathf.Clamp(m.avatarId, 0, userAvatarSprites.Length - 1)];
                aImg.preserveAspect = true;

                if (avatarBorderSprite != null)
                {
                    var bGo = new GameObject("Border");
                    bGo.transform.SetParent(avaGo.transform, false);
                    var bRt = bGo.AddComponent<RectTransform>();
                    bRt.sizeDelta = new Vector2(64f, 64f);
                    var bImg = bGo.AddComponent<Image>();
                    bImg.sprite = avatarBorderSprite; bImg.preserveAspect = true;
                }

                // Bubble
                var bubGo = new GameObject("Bubble");
                bubGo.transform.SetParent(row.transform, false);
                var buRt = bubGo.AddComponent<RectTransform>();
                buRt.anchoredPosition = new Vector2(bubX, 0f);
                buRt.sizeDelta = new Vector2(570f, 66f);
                var buImg = bubGo.AddComponent<Image>();
                buImg.sprite = m.isMe ? bubbleMeSprite : bubbleOtherSprite;
                buImg.type = buImg.sprite != null ? Image.Type.Sliced : Image.Type.Simple;

                TextAnchor align = m.isMe ? TextAnchor.MiddleRight : TextAnchor.MiddleLeft;
                float padX = m.isMe ? -22f : 18f;
                Color senderCol = m.isMe ? new Color(0.45f, 0.24f, 0.05f, 1f) : new Color(1f, 0.88f, 0.35f, 1f);
                Color bodyCol = m.isMe ? new Color(0.227f, 0.141f, 0.063f, 1f) : Color.white; // #3A2410 for Me
                var sTxt = CreateText("Sender", bubGo.transform, $"{m.senderName}  [{m.timestamp}]", new Vector2(padX, 16f), new Vector2(505f, 24f), 14, senderCol, align);
                var bTxt = CreateText("Body", bubGo.transform, m.text, new Vector2(padX, -12f), new Vector2(505f, 30f), 17, bodyCol, align);
                if (m.isMe)
                {
                    var ol1 = sTxt.GetComponent<Outline>(); if (ol1 != null) ol1.enabled = false;
                    var ol2 = bTxt.GetComponent<Outline>(); if (ol2 != null) ol2.enabled = false;
                }
            }

            if (scrollRect != null) scrollRect.verticalNormalizedPosition = 0f;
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
