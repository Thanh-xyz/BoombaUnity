using System.Collections.Generic;
using UnityEngine;

namespace DomDomNo
{
    public enum Screens { Title, Playing, Paused, Ended }

    // Vòng đời trận đấu + đồng bộ sprite theo Match. Scene chỉ cần Camera và component này.
    public class GameController : MonoBehaviour
    {
        public Screens Screen { get; private set; } = Screens.Title;
        public Match Match { get; private set; }
        public int LevelIndex { get; private set; }
        public Level Level => Levels.All[LevelIndex];

        private readonly Dictionary<string, Sprite> _sprites = new Dictionary<string, Sprite>();
        private readonly Dictionary<Vector2Int, SpriteRenderer> _crates = new Dictionary<Vector2Int, SpriteRenderer>();
        private readonly Dictionary<Bomb, SpriteRenderer> _bombs = new Dictionary<Bomb, SpriteRenderer>();
        private readonly Dictionary<Fire, SpriteRenderer> _fires = new Dictionary<Fire, SpriteRenderer>();
        private readonly Dictionary<Vector2Int, SpriteRenderer> _items = new Dictionary<Vector2Int, SpriteRenderer>();
        private readonly SpriteRenderer[] _units = new SpriteRenderer[2];
        private readonly SpriteRenderer[] _shadows = new SpriteRenderer[2];

        private Transform _board;
        private Camera _cam;
        private AudioSource _music, _sfx;
        private Hud _hud;
        private Bot _bot;
        private bool _wantBomb, _wantHop;
        private float _shake;

        private void Awake()
        {
            Application.targetFrameRate = 60;
            _cam = Camera.main;
            _music = gameObject.AddComponent<AudioSource>();
            _music.clip = Resources.Load<AudioClip>("DomDomNo/bgm");
            _music.loop = true;
            _music.volume = 0.45f;
            _sfx = gameObject.AddComponent<AudioSource>();
            _hud = gameObject.AddComponent<Hud>();
            _hud.Build(this);
        }

        private void Start()
        {
            Build(0);
            SetScreen(Screens.Title);
            _music.Play();
        }

        public Sprite Art(string name)
        {
            if (!_sprites.TryGetValue(name, out var s))
            {
                s = Resources.Load<Sprite>("DomDomNo/" + name);
                if (s == null) Debug.LogError("Thiếu sprite: " + name);
                _sprites[name] = s;
            }
            return s;
        }

        public void Play(string clip)
        {
            var c = Resources.Load<AudioClip>("DomDomNo/" + clip);
            if (c != null) _sfx.PlayOneShot(c, 0.8f);
        }

        // ---- điều khiển luồng ----
        public void StartLevel(int index)
        {
            Build(index);
            SetScreen(Screens.Playing);
        }

        public void TogglePause()
        {
            if (Screen == Screens.Playing) SetScreen(Screens.Paused);
            else if (Screen == Screens.Paused) SetScreen(Screens.Playing);
        }

        // Nút chính trên màn hình phụ: bắt đầu / tiếp tục / sang màn / chơi lại.
        public void Confirm()
        {
            Play("sfx_click");
            switch (Screen)
            {
                case Screens.Title: StartLevel(0); break;
                case Screens.Paused: TogglePause(); break;
                case Screens.Ended:
                    StartLevel(Match.Result == Outcome.Win ? (LevelIndex + 1) % Levels.All.Length : LevelIndex);
                    break;
            }
        }

        public void PressBomb() { if (Screen == Screens.Playing) _wantBomb = true; }
        public void PressHop() { if (Screen == Screens.Playing) _wantHop = true; }

        private void SetScreen(Screens s)
        {
            Screen = s;
            _wantBomb = _wantHop = false;
            _hud.Show(s);
        }

        // ---- vòng lặp ----
        private void Update()
        {
            ReadKeys();
            if (Screen == Screens.Playing) Step(Mathf.Min(Time.deltaTime, 0.05f));
            Draw();
            _hud.Refresh();
        }

        private void ReadKeys()
        {
            if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P)) TogglePause();
            if (Input.GetKeyDown(KeyCode.R) && Screen != Screens.Title) StartLevel(LevelIndex);
            bool confirm = Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space);
            if (Screen != Screens.Playing)
            {
                if (confirm) Confirm();
                return;
            }
            if (Input.GetKeyDown(KeyCode.Space)) _wantBomb = true;
            if (Input.GetKeyDown(KeyCode.Z) || Input.GetKeyDown(KeyCode.LeftShift)) _wantHop = true;
        }

        private Vector2Int MoveInput()
        {
            if (_hud.PadDirection != Vector2Int.zero) return _hud.PadDirection;
            int h = (int)Input.GetAxisRaw("Horizontal");
            int v = (int)Input.GetAxisRaw("Vertical");
            if (h != 0) return new Vector2Int(h, 0);
            return new Vector2Int(0, v);
        }

        private void Step(float dt)
        {
            var player = new UnitInput { Move = MoveInput(), Bomb = _wantBomb, Hop = _wantHop };
            _wantBomb = _wantHop = false;
            Match.Tick(dt, player, _bot.Think(Match, dt));

            foreach (var e in Match.Events)
            {
                switch (e.Kind)
                {
                    case EventKind.Place: Play("sfx_place"); break;
                    case EventKind.Boom: Play("sfx_boom"); _shake = 0.18f; break;
                    case EventKind.Pickup: Play("sfx_item"); break;
                    case EventKind.Hop: Play("sfx_hop"); break;
                    case EventKind.Hurt: Play("sfx_hurt"); break;
                    case EventKind.CrateBroken:
                        if (_crates.TryGetValue(e.Cell, out var crate)) Destroy(crate.gameObject);
                        _crates.Remove(e.Cell);
                        break;
                }
            }

            if (Match.Result != Outcome.None)
            {
                Play(Match.Result == Outcome.Win ? "sfx_win" : "sfx_lose");
                SetScreen(Screens.Ended);
            }
        }

        // ---- hiển thị ----
        private static Vector3 World(Vector2 cell) =>
            new Vector3(cell.x - (Match.Width - 1) * 0.5f, cell.y - (Match.Height - 1) * 0.5f, 0f);

        private static int Depth(float cellY) => 1000 - Mathf.RoundToInt(cellY * 10f);

        private SpriteRenderer Spawn(string sprite, Vector2 cell, int order)
        {
            var go = new GameObject(sprite);
            go.transform.SetParent(_board, false);
            go.transform.localPosition = World(cell);
            var r = go.AddComponent<SpriteRenderer>();
            r.sprite = Art(sprite);
            r.sortingOrder = order;
            return r;
        }

        private void Build(int index)
        {
            LevelIndex = index;
            if (_board != null) Destroy(_board.gameObject);
            _board = new GameObject("Board").transform;
            _crates.Clear();
            _bombs.Clear();
            _fires.Clear();
            _items.Clear();

            Match = new Match(Level.Layout, System.Environment.TickCount);
            Match.Units[1].Speed = Level.BotSpeed;
            _bot = new Bot(1, Level.BotBombDelay);

            var bg = Spawn("background", new Vector2((Match.Width - 1) * 0.5f, (Match.Height - 1) * 0.5f), -5000);
            bg.transform.localScale = Vector3.one * 1.6f;

            for (int x = 0; x < Match.Width; x++)
                for (int y = 0; y < Match.Height; y++)
                {
                    var c = new Vector2Int(x, y);
                    Spawn((x + y) % 2 == 0 ? "ground_a" : "ground_b", c, -1000).color = Level.Tint;
                    if (Match.Cells[x, y] == Cell.Rock) Spawn("rock", c, Depth(y));
                    else if (Match.Cells[x, y] == Cell.Crate) _crates[c] = Spawn(Level.Crate, c, Depth(y));
                }

            for (int i = 0; i < 2; i++)
            {
                _shadows[i] = Spawn("shadow", Match.Units[i].Pos, -500);
                _units[i] = Spawn(i == 0 ? "frog" : "crab", Match.Units[i].Pos, 0);
            }
        }

        private void Draw()
        {
            FitCamera();
            float t = Time.time;
            bool running = Screen == Screens.Playing || Screen == Screens.Ended;

            for (int i = 0; i < 2; i++)
            {
                var u = Match.Units[i];
                float arc = u.Hopping ? Mathf.Sin((1f - u.HopLeft / Match.HopTime) * Mathf.PI) : 0f;
                float bob = u.Moving && running ? Mathf.Abs(Mathf.Sin(t * 14f)) * 0.08f : 0f;
                var r = _units[i];
                r.transform.localPosition = World(u.Pos) + new Vector3(0f, 0.08f + bob + arc * 0.9f, 0f);
                float breathe = Mathf.Sin(t * 4f + i) * 0.025f;
                r.transform.localScale = new Vector3((1f - breathe) * 1.15f, (1f + breathe) * 1.15f, 1f);
                if (i == 0) r.sprite = Art(u.Hopping ? "frog_hop" : "frog");
                if (u.Facing.x != 0) r.flipX = u.Facing.x < 0;
                r.sortingOrder = u.Hopping ? 3000 : Depth(u.Pos.y) + 5;
                r.color = !u.Alive ? new Color(0.45f, 0.45f, 0.5f, 0.7f)
                    : u.Invuln > 0f && Mathf.Repeat(t * 10f, 1f) < 0.5f ? new Color(1f, 0.6f, 0.6f, 0.5f)
                    : Color.white;
                _shadows[i].transform.localPosition = World(u.Pos);
                _shadows[i].transform.localScale = Vector3.one * (1f - arc * 0.4f);
            }

            Sync(_bombs, Match.Bombs, b => Spawn("jar", b.Cell, Depth(b.Cell.y) + 2));
            foreach (var pair in _bombs)
            {
                float urgency = 1f - Mathf.Clamp01(pair.Key.Fuse / Match.FuseTime);
                float pulse = Mathf.Sin((Match.FuseTime - pair.Key.Fuse) * Mathf.Lerp(7f, 20f, urgency)) * 0.1f;
                pair.Value.transform.localScale = new Vector3(1f + pulse, 1f - pulse, 1f);
                pair.Value.color = Color.Lerp(Color.white, new Color(1f, 0.55f, 0.4f), urgency * urgency);
            }

            Sync(_fires, Match.Fires, f =>
            {
                string art = f.Dir == Vector2Int.zero ? "spark_center" : f.Tip ? "spark_tip" : "spark_beam";
                var r = Spawn(art, f.Cell, 2000);
                r.transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(f.Dir.y, f.Dir.x) * Mathf.Rad2Deg);
                return r;
            });
            foreach (var pair in _fires)
                pair.Value.color = new Color(1f, 1f, 1f, Mathf.Clamp01(pair.Key.Left / (Match.FireTime * 0.6f)));

            DrawItems(t);
        }

        private void Sync<T>(Dictionary<T, SpriteRenderer> views, List<T> model, System.Func<T, SpriteRenderer> create)
        {
            List<T> gone = null;
            foreach (var key in views.Keys)
                if (!model.Contains(key)) (gone ??= new List<T>()).Add(key);
            if (gone != null)
                foreach (var key in gone)
                {
                    Destroy(views[key].gameObject);
                    views.Remove(key);
                }
            foreach (var m in model)
                if (!views.ContainsKey(m)) views[m] = create(m);
        }

        private void DrawItems(float t)
        {
            string[] art = { null, "item_jar", "item_spark", "item_speed", "item_dew" };
            for (int x = 0; x < Match.Width; x++)
                for (int y = 0; y < Match.Height; y++)
                {
                    var c = new Vector2Int(x, y);
                    var kind = Match.Items[x, y];
                    bool shown = _items.TryGetValue(c, out var r);
                    if (kind == ItemKind.None)
                    {
                        if (!shown) continue;
                        Destroy(r.gameObject);
                        _items.Remove(c);
                        continue;
                    }
                    if (!shown) _items[c] = r = Spawn(art[(int)kind], c, -400);
                    r.transform.localPosition = World(c) + new Vector3(0f, Mathf.Sin(t * 4f + x + y) * 0.07f, 0f);
                    r.transform.localScale = Vector3.one * 0.86f;
                }
        }

        private void FitCamera()
        {
            // Chừa 1.6 ô phía trên cho thanh thông tin.
            float size = Mathf.Max((Match.Height + 1.6f) * 0.5f, (Match.Width + 0.6f) * 0.5f / _cam.aspect);
            _cam.orthographicSize = size;
            _shake = Mathf.Max(0f, _shake - Time.deltaTime);
            Vector2 jitter = Random.insideUnitCircle * (_shake * 0.35f);
            _cam.transform.position = new Vector3(jitter.x, 0.75f + jitter.y, -10f);
        }
    }
}
