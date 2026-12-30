using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DomDomNo
{
    // Giao diện dựng bằng code: thanh trên, nút cảm ứng, màn tiêu đề / tạm dừng / kết thúc.
    public class Hud : MonoBehaviour
    {
        public Vector2Int PadDirection { get; private set; }

        private GameController _game;
        private Font _font;
        private readonly Image[] _playerHearts = new Image[Match.MaxHearts];
        private readonly Image[] _botHearts = new Image[Match.MaxHearts];
        private Text _timer, _level, _stats, _title, _body, _button, _hopText;
        private Image _hopShade;
        private GameObject _overlay, _controls;

        private static readonly Color Ink = new Color(0.13f, 0.12f, 0.22f);
        private static readonly Color Night = new Color(0.09f, 0.11f, 0.24f, 0.88f);
        private static readonly Color Gold = new Color(1f, 0.9f, 0.52f);

        public void Build(GameController game)
        {
            _game = game;
            _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            if (FindFirstObjectByType<EventSystem>() == null)
            {
                var es = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
                // Phím Space/Enter do GameController xử lý, không để UI "bấm" nút đang chọn.
                es.GetComponent<EventSystem>().sendNavigationEvents = false;
            }

            var canvasGo = new GameObject("Hud", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);
            scaler.matchWidthOrHeight = 0.5f;
            var root = canvasGo.transform;

            var top = new Vector2(0.5f, 1f);
            var bar = Panel(root, "TopBar", top, new Vector2(0, -6), new Vector2(760, 66), Night);
            Label(bar, "Cốm", 22, Gold, new Vector2(-330, 10), new Vector2(90, 30));
            Label(bar, "Gạch", 22, new Color(1f, 0.62f, 0.55f), new Vector2(330, 10), new Vector2(90, 30));
            for (int i = 0; i < Match.MaxHearts; i++)
            {
                _playerHearts[i] = Picture(bar, "heart", new Vector2(-260 + i * 38, 10), 36);
                _botHearts[i] = Picture(bar, "heart", new Vector2(260 - i * 38, 10), 36);
            }
            _stats = Label(bar, "", 17, Color.white, new Vector2(-240, -18), new Vector2(270, 24));
            _timer = Label(bar, "", 34, Color.white, new Vector2(0, 8), new Vector2(160, 40));
            _level = Label(bar, "", 16, Gold, new Vector2(0, -20), new Vector2(240, 22));

            var pause = Button(root, "Pause", new Vector2(1f, 1f), new Vector2(-14, -10), 58, () => game.TogglePause());
            Label(pause, "II", 24, Ink, Vector2.zero, new Vector2(58, 58));

            BuildControls(root);
            BuildOverlay(root);
        }

        private void BuildControls(Transform root)
        {
            _controls = new GameObject("Controls", typeof(RectTransform));
            var area = (RectTransform)_controls.transform;
            area.SetParent(root, false);
            area.anchorMin = Vector2.zero;
            area.anchorMax = Vector2.one;
            area.offsetMin = area.offsetMax = Vector2.zero;

            var corner = Vector2.zero;
            Arrow(area, corner, new Vector2(78, 146), Vector2Int.up, -90);
            Arrow(area, corner, new Vector2(78, 14), Vector2Int.down, 90);
            Arrow(area, corner, new Vector2(12, 80), Vector2Int.left, 0);
            Arrow(area, corner, new Vector2(144, 80), Vector2Int.right, 180);

            var br = new Vector2(1f, 0f);
            var bomb = Button(area, "Bomb", br, new Vector2(-20, 24), 110, null);
            Picture(bomb, "jar", Vector2.zero, 90);
            Hold(bomb, game => game.PressBomb());
            Label(bomb, "SPACE", 15, Color.white, new Vector2(0, -64), new Vector2(110, 20));

            var hop = Button(area, "Hop", br, new Vector2(-142, 24), 88, null);
            Picture(hop, "icon_hop", Vector2.zero, 62);
            Hold(hop, game => game.PressHop());
            _hopShade = Picture(hop, "circle", Vector2.zero, 88);
            _hopShade.color = new Color(0f, 0f, 0f, 0.6f);
            _hopShade.type = Image.Type.Filled;
            _hopShade.fillMethod = Image.FillMethod.Radial360;
            _hopShade.fillOrigin = (int)Image.Origin360.Top;
            _hopText = Label(hop, "", 30, Color.white, Vector2.zero, new Vector2(88, 40));
            Label(hop, "Z  NHẢY", 15, Color.white, new Vector2(0, -53), new Vector2(110, 20));
        }

        private void BuildOverlay(Transform root)
        {
            var dim = new GameObject("Overlay", typeof(Image));
            _overlay = dim;
            var rt = (RectTransform)dim.transform;
            rt.SetParent(root, false);
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            dim.GetComponent<Image>().color = new Color(0.02f, 0.03f, 0.09f, 0.66f);

            var box = Panel(rt, "Box", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(620, 420), Night);
            _title = Label(box, "", 52, Gold, new Vector2(0, 140), new Vector2(600, 70));
            _body = Label(box, "", 21, Color.white, new Vector2(0, 14), new Vector2(560, 170));

            var go = Panel(box, "Confirm", new Vector2(0.5f, 0.5f), new Vector2(0, -144), new Vector2(280, 72), Gold);
            go.GetComponent<Image>().raycastTarget = true;
            var button = go.gameObject.AddComponent<Button>();
            button.onClick.AddListener(() => _game.Confirm());
            _button = Label(go, "", 27, Ink, Vector2.zero, new Vector2(270, 60));
        }

        public void Show(Screens screen)
        {
            PadDirection = Vector2Int.zero;
            _overlay.SetActive(screen != Screens.Playing);
            _controls.SetActive(screen == Screens.Playing);
            switch (screen)
            {
                case Screens.Title:
                    _title.text = "ĐOM ĐÓM NỔ";
                    _body.text = "Đêm hội trong vườn: ếch Cốm đấu cua Gạch!\n\n" +
                                 "Di chuyển: phím mũi tên / WASD\nĐặt lọ đom đóm: Space\n" +
                                 "Nhảy qua vật cản: Z hoặc Shift\nTạm dừng: Esc    Chơi lại: R";
                    _button.text = "CHƠI";
                    break;
                case Screens.Paused:
                    _title.text = "TẠM DỪNG";
                    _body.text = "Nhấn Esc để tiếp tục, R để chơi lại màn này.";
                    _button.text = "TIẾP TỤC";
                    break;
                case Screens.Ended:
                    var result = _game.Match.Result;
                    bool won = result == Outcome.Win;
                    bool last = _game.LevelIndex == Levels.All.Length - 1;
                    _title.text = won ? "THẮNG RỒI!" : result == Outcome.Draw ? "HOÀ!" : "THUA RỒI";
                    _body.text = won
                        ? (last ? "Cốm đã thắng cả ba khu vườn!" : "Tiếp theo: " + Levels.All[_game.LevelIndex + 1].Name)
                        : "Thử lại khu " + _game.Level.Name + " nhé.";
                    _button.text = won ? (last ? "CHƠI LẠI TỪ ĐẦU" : "MÀN TIẾP") : "THỬ LẠI";
                    break;
            }
        }

        public void Refresh()
        {
            var match = _game.Match;
            var p = match.Units[0];
            for (int i = 0; i < Match.MaxHearts; i++)
            {
                _playerHearts[i].sprite = _game.Art(i < p.Hearts ? "heart" : "heart_empty");
                _botHearts[i].sprite = _game.Art(i < match.Units[1].Hearts ? "heart" : "heart_empty");
            }
            int t = Mathf.CeilToInt(match.TimeLeft);
            _timer.text = $"{t / 60}:{t % 60:00}";
            _level.text = $"Màn {_game.LevelIndex + 1}: {_game.Level.Name}";
            _stats.text = $"Lọ {p.Jars}   Tia {p.Range}   Tốc {p.Speed:0.0}";
            _hopShade.fillAmount = p.HopCooldown / Match.HopRecharge;
            _hopText.text = p.HopCooldown > 0f ? Mathf.CeilToInt(p.HopCooldown).ToString() : "";
        }

        // ---- tiện ích dựng UI ----
        private static RectTransform Place(GameObject go, Transform parent, Vector2 anchor, Vector2 pos, Vector2 size)
        {
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.anchorMin = rt.anchorMax = rt.pivot = anchor;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            return rt;
        }

        private RectTransform Panel(Transform parent, string name, Vector2 anchor, Vector2 pos, Vector2 size, Color color)
        {
            var go = new GameObject(name, typeof(Image));
            var img = go.GetComponent<Image>();
            img.sprite = _game.Art("panel");
            img.type = Image.Type.Sliced;
            img.pixelsPerUnitMultiplier = 2.5f;
            img.color = color;
            img.raycastTarget = false;
            return Place(go, parent, anchor, pos, size);
        }

        private Image Picture(Transform parent, string sprite, Vector2 pos, float size)
        {
            var go = new GameObject(sprite, typeof(Image));
            var img = go.GetComponent<Image>();
            img.sprite = _game.Art(sprite);
            img.raycastTarget = false;
            Place(go, parent, new Vector2(0.5f, 0.5f), pos, new Vector2(size, size));
            return img;
        }

        private Text Label(Transform parent, string content, int size, Color color, Vector2 pos, Vector2 box)
        {
            var go = new GameObject("Text", typeof(Text));
            var text = go.GetComponent<Text>();
            text.font = _font;
            text.text = content;
            text.fontSize = size;
            text.fontStyle = FontStyle.Bold;
            text.color = color;
            text.alignment = TextAnchor.MiddleCenter;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.raycastTarget = false;
            Place(go, parent, new Vector2(0.5f, 0.5f), pos, box);
            return text;
        }

        private RectTransform Button(Transform parent, string name, Vector2 anchor, Vector2 pos, float size,
            UnityEngine.Events.UnityAction onClick)
        {
            var go = new GameObject(name, typeof(Image));
            var img = go.GetComponent<Image>();
            img.sprite = _game.Art("circle");
            img.color = new Color(1f, 1f, 1f, 0.82f);
            if (onClick != null) go.AddComponent<Button>().onClick.AddListener(onClick);
            return Place(go, parent, anchor, pos, new Vector2(size, size));
        }

        // Kích hoạt ngay khi chạm xuống, không đợi nhả tay.
        private void Hold(RectTransform target, System.Action<GameController> action)
        {
            AddTrigger(target.gameObject, EventTriggerType.PointerDown, () => action(_game));
        }

        private void Arrow(Transform parent, Vector2 anchor, Vector2 pos, Vector2Int dir, float angle)
        {
            var button = Button(parent, "Arrow", anchor, pos, 66, null);
            var arrow = Picture(button, "arrow", Vector2.zero, 46);
            arrow.rectTransform.localRotation = Quaternion.Euler(0, 0, angle);
            AddTrigger(button.gameObject, EventTriggerType.PointerDown, () => PadDirection = dir);
            AddTrigger(button.gameObject, EventTriggerType.PointerUp, () => { if (PadDirection == dir) PadDirection = Vector2Int.zero; });
        }

        private static void AddTrigger(GameObject go, EventTriggerType type, System.Action action)
        {
            var trigger = go.GetComponent<EventTrigger>();
            if (trigger == null) trigger = go.AddComponent<EventTrigger>();
            if (trigger.triggers == null) trigger.triggers = new List<EventTrigger.Entry>();
            var entry = new EventTrigger.Entry { eventID = type };
            entry.callback.AddListener(_ => action());
            trigger.triggers.Add(entry);
        }
    }
}
