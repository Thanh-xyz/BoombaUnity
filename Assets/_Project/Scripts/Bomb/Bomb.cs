using System;
using System.Collections.Generic;
using BoomBa.Core;
using BoomBa.Data;
using BoomBa.Grid;
using BoomBa.Player;
using Spine.Unity;
using UnityEngine;

namespace BoomBa.Bomb
{
    public class Bomb : MonoBehaviour
    {
        private UnitStats _owner;
        private BombData _bombData;
        private Vector2Int _cell;
        private int _range;
        private float _fuseTime = 3.0f;
        private float _elapsed;
        private bool _exploded;
        private bool _chainScheduled;
        private bool _isSliding;
        private bool _isThrowing;
        private bool _isConveyorSlide;
        private float _conveyorCooldown;
        private float _currentSlideSpeed = SlideSpeed;
        private Vector2Int _slideDir;
        private const float SlideSpeed = 12f;

        private SpriteRenderer _sr;
        private SkeletonAnimation _spineAnim;
        private CircleCollider2D _col;
        private Vector3 _baseScale;
        private List<Vector2Int> _registeredDangerCells;
        private Action<Bomb> _onExplodedCallback;
        private readonly List<GameObject> _radarTiles = new List<GameObject>();
        private bool _radarShown;
        private Vector2Int _lastRadarCell;
        private static Sprite _radarTileSprite;

        public UnitStats Owner => _owner;
        public Vector2Int Cell => _cell;
        public int Range => _range;

        public void Initialize(UnitStats owner, BombData data, Vector2Int cell, int range, Action<Bomb> onExploded)
        {
            _owner = owner;
            _bombData = data;
            _cell = cell;
            _range = Mathf.Max(1, range);
            _fuseTime = (data != null && data.fuseTime > 0.2f) ? data.fuseTime : 3.0f;
            _onExplodedCallback = onExploded;

            _spineAnim = GetComponentInChildren<SkeletonAnimation>();
            if (_spineAnim != null)
            {
                _spineAnim.transform.localPosition = Vector3.zero;
                _spineAnim.transform.localScale = new Vector3(1.55f, 1.55f, 1f);
                _spineAnim.pmaVertexColors = false;
                _spineAnim.Initialize(false);
                var mr = _spineAnim.GetComponent<MeshRenderer>();
                if (mr != null) mr.sortingLayerName = "Characters";

                if (_spineAnim.state != null && _spineAnim.skeleton != null)
                {
                    var idleAnim = _spineAnim.skeleton.Data.FindAnimation("Idle");
                    if (idleAnim != null)
                        _spineAnim.state.SetAnimation(0, idleAnim, true);
                }

                var ySort = GetComponent<YSortRenderer>();
                if (ySort == null) ySort = gameObject.AddComponent<YSortRenderer>();
                ySort.genericRenderer = mr;
                ySort.referenceTransform = transform;
                ySort.orderOffset = -10;
            }
            else
            {
                _sr = GetComponent<SpriteRenderer>();
                if (_sr == null) _sr = gameObject.AddComponent<SpriteRenderer>();
                if (data != null && data.bombSprite != null)
                    _sr.sprite = data.bombSprite;
                _sr.sortingLayerName = "Characters";

                var ySort = GetComponent<YSortRenderer>();
                if (ySort == null) ySort = gameObject.AddComponent<YSortRenderer>();
                ySort.targetRenderer = _sr;
                ySort.referenceTransform = transform;
                ySort.orderOffset = -10;
            }

            _col = GetComponent<CircleCollider2D>();
            if (_col == null)
            {
                _col = gameObject.AddComponent<CircleCollider2D>();
                _col.radius = 0.40f;
            }
            // Start as trigger while owner is standing inside cell; solidify once owner exits
            _col.isTrigger = true;

            _baseScale = transform.localScale;

            if (GridManager.Instance != null)
            {
                transform.position = GridManager.Instance.GridToWorld(cell);
                GridManager.Instance.RegisterBomb(cell, this);
                _registeredDangerCells = GridManager.Instance.ComputeBlastCells(cell, _range);
                GridManager.Instance.AddDangerCells(_registeredDangerCells);
            }
        }

        private void Update()
        {
            if (_exploded) return;

            UpdateRadarPreview();

            // BATTLE_02: Conveyor belt pushes bombs 1 cell at a time (speed 2.6f)
            if (!_isSliding && !_isThrowing && GridManager.Instance != null)
            {
                Vector2 conv = GridManager.Instance.GetConveyorDirection(_cell);
                if (conv.sqrMagnitude > 0.1f)
                {
                    _conveyorCooldown -= Time.deltaTime;
                    if (_conveyorCooldown <= 0f)
                    {
                        Vector2Int pushDir = new Vector2Int(Mathf.RoundToInt(conv.x), Mathf.RoundToInt(conv.y));
                        Vector2Int nextCell = _cell + pushDir;
                        if (GridManager.Instance.IsWalkable(nextCell, ignoreBombs: false) && !IsOccupiedByUnitOrMonster(GridManager.Instance, nextCell))
                        {
                            _isSliding = true;
                            _isConveyorSlide = true;
                            _slideDir = pushDir;
                            _currentSlideSpeed = 2.6f;
                            _conveyorCooldown = 0.55f;
                        }
                    }
                }
            }

            // P10/LOGIC_01/BATTLE_02: Sliding bomb (PushBomb speed = 12f, Conveyor speed = 2.6f)
            if (_isSliding && GridManager.Instance != null)
            {
                var grid = GridManager.Instance;
                Vector2Int nextCell = _cell + _slideDir;
                if (!grid.IsWalkable(nextCell, ignoreBombs: false) || IsOccupiedByUnitOrMonster(grid, nextCell))
                {
                    transform.position = grid.GridToWorld(_cell);
                    _isSliding = false;
                    _isConveyorSlide = false;
                }
                else
                {
                    Vector3 targetWorld = grid.GridToWorld(nextCell);
                    transform.position = Vector3.MoveTowards(transform.position, targetWorld, _currentSlideSpeed * Time.deltaTime);
                    if (Vector2.Distance(transform.position, targetWorld) <= 0.1f)
                    {
                        grid.UnregisterBomb(_cell, this);
                        if (_registeredDangerCells != null) grid.RemoveDangerCells(_registeredDangerCells);
                        _cell = nextCell;
                        transform.position = targetWorld;
                        if (grid.GetCellType(_cell) == CellType.Caltrops)
                        {
                            DetonateNow();
                            return;
                        }
                        grid.RegisterBomb(_cell, this);
                        _registeredDangerCells = grid.ComputeBlastCells(_cell, _range);
                        grid.AddDangerCells(_registeredDangerCells);
                        if (_isConveyorSlide)
                        {
                            _isSliding = false;
                            _isConveyorSlide = false;
                        }
                    }
                }
            }

            // GAME_FEEL_01: Keep bomb trigger until ALL living units step clear (> 0.72f)
            if (_col != null && _col.isTrigger)
            {
                bool anyUnitInside = false;
                var units = UnitStats.AllUnits;
                for (int i = 0; i < units.Count; i++)
                {
                    var u = units[i];
                    if (u == null || (!u.IsAlive && !u.IsBurning)) continue;
                    if (Vector2.Distance(u.transform.position, transform.position) <= 0.72f)
                    {
                        anyUnitInside = true;
                        break;
                    }
                }
                if (!anyUnitInside)
                {
                    _col.isTrigger = false;
                }
            }

            _elapsed += Time.deltaTime;
            float remaining = Mathf.Max(0f, _fuseTime - _elapsed);
            float progress = Mathf.Clamp01(_elapsed / _fuseTime);

            // PVP_FIX_02: Keep bomb perfectly round (no X/Y oval distortion; Spine Idle handles breathing)
            transform.localScale = _baseScale;

            // Red tint warning during final 0.5s before explosion
            Color tint = Color.white;
            if (remaining <= 0.5f)
            {
                float flash = Mathf.PingPong(_elapsed * 20f, 1f);
                tint = Color.Lerp(Color.white, new Color(1f, 0.28f, 0.22f, 1f), 0.35f + flash * 0.65f);
            }

            if (_spineAnim != null && _spineAnim.skeleton != null)
            {
                _spineAnim.skeleton.R = tint.r;
                _spineAnim.skeleton.G = tint.g;
                _spineAnim.skeleton.B = tint.b;
                _spineAnim.skeleton.A = tint.a;
            }
            else if (_sr != null)
            {
                _sr.color = tint;
            }

            if (_elapsed >= _fuseTime)
            {
                Explode();
            }
        }

        public void DetonateNow()
        {
            if (!_exploded) Explode();
        }

        public bool PushInDirection(Vector2Int dir)
        {
            if (_exploded || _isSliding || _isThrowing || dir == Vector2Int.zero) return false;
            var grid = GridManager.Instance;
            if (grid == null || !grid.IsWalkable(_cell + dir, ignoreBombs: false)) return false;
            _slideDir = dir;
            _currentSlideSpeed = SlideSpeed;
            _isConveyorSlide = false;
            _isSliding = true;
            if (_col != null) _col.isTrigger = false;
            return true;
        }

        public bool ThrowInDirection(Vector2Int dir, int tiles = 2)
        {
            if (_exploded || _isSliding || _isThrowing || dir == Vector2Int.zero) return false;
            var grid = GridManager.Instance;
            if (grid == null) return false;

            Vector2Int landing = _cell;
            for (int step = tiles; step >= 1; step--)
            {
                Vector2Int c = _cell + dir * step;
                if (grid.IsInBounds(c) && grid.IsWalkable(c, ignoreBombs: false) && !IsOccupiedByUnitOrMonster(grid, c))
                {
                    landing = c;
                    break;
                }
            }
            if (landing == _cell) return false;
            StartCoroutine(ThrowParabolicRoutine(landing, Mathf.Max(1, Mathf.RoundToInt(Vector2Int.Distance(_cell, landing)))));
            return true;
        }

        private System.Collections.IEnumerator ThrowParabolicRoutine(Vector2Int landingCell, int distTiles)
        {
            _isThrowing = true;
            AudioManager.Instance?.PlayThrowBomb();
            var grid = GridManager.Instance;
            grid.UnregisterBomb(_cell, this);
            if (_registeredDangerCells != null) grid.RemoveDangerCells(_registeredDangerCells);
            ClearRadarPreview();

            Vector3 startPos = transform.position;
            Vector3 endPos = grid.GridToWorld(landingCell);
            float duration = Mathf.Max(0.18f, distTiles * 0.18f);
            float elapsed = 0f;

            while (elapsed < duration && !_exploded)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                Vector3 pos = Vector3.Lerp(startPos, endPos, t);
                pos.y += Mathf.Sin(t * Mathf.PI) * 0.5f;
                transform.position = pos;
                yield return null;
            }

            if (!_exploded)
            {
                _cell = landingCell;
                _lastRadarCell = new Vector2Int(-999, -999);
                transform.position = endPos;
                grid.RegisterBomb(_cell, this);
                _registeredDangerCells = grid.ComputeBlastCells(_cell, _range);
                grid.AddDangerCells(_registeredDangerCells);
                AudioManager.Instance?.PlayJumpBomb();
            }
            _isThrowing = false;
        }

        public void DisarmWithoutExploding()
        {
            if (_exploded) return;
            _exploded = true;

            var grid = GridManager.Instance;
            if (grid != null)
            {
                grid.UnregisterBomb(_cell, this);
                if (_registeredDangerCells != null)
                    grid.RemoveDangerCells(_registeredDangerCells);
            }

            BombManager.Instance?.NotifyBombDisarmed(this);
            ClearRadarPreview();
            if (_col != null) _col.enabled = false;
            Destroy(gameObject);
        }

        public void ScheduleChainDetonate(float delay = 0.06f)
        {
            if (_exploded || _chainScheduled) return;
            _chainScheduled = true;
            StartCoroutine(ChainDetonateRoutine(Mathf.Max(0.01f, delay)));
        }

        private System.Collections.IEnumerator ChainDetonateRoutine(float delay)
        {
            yield return new WaitForSeconds(delay);
            if (!_exploded) Explode();
        }

        private void Explode()
        {
            if (_exploded) return;
            _exploded = true;
            ClearRadarPreview();

            var grid = GridManager.Instance;
            if (grid != null)
            {
                grid.UnregisterBomb(_cell, this);
                if (_registeredDangerCells != null)
                    grid.RemoveDangerCells(_registeredDangerCells);
            }

            AudioManager.Instance?.PlayExplosion();
            CameraShake.Instance?.Shake(0.15f, 0.08f);

            int damage = ComputeDamage();
            int atkElem = 0;
            if (_owner != null && _owner.isPlayer)
            {
                var bDb = GameDatabaseLoader.GetBombById(GameSessionConfig.SelectedBombId);
                if (bDb != null) atkElem = bDb.type;
            }
            BombManager.Instance?.SpawnCrossExplosion(_cell, _range, damage, atkElem);

            _onExplodedCallback?.Invoke(this);

            if (_col != null) _col.enabled = false;
            if (_spineAnim != null && _spineAnim.state != null && _spineAnim.skeleton != null)
            {
                var dieAnim = _spineAnim.skeleton.Data.FindAnimation("Die");
                if (dieAnim != null)
                {
                    _spineAnim.skeleton.R = 1f;
                    _spineAnim.skeleton.G = 1f;
                    _spineAnim.skeleton.B = 1f;
                    _spineAnim.skeleton.A = 1f;
                    _spineAnim.state.SetAnimation(0, dieAnim, false);
                    float destroyDelay = Mathf.Clamp(dieAnim.Duration, 0.15f, 0.45f);
                    Destroy(gameObject, destroyDelay);
                    return;
                }
            }

            Destroy(gameObject);
        }

        private int ComputeDamage()
        {
            if (_owner != null)
            {
                int bombBonus = 0;
                if (_owner.isPlayer)
                {
                    int bId = GameSessionConfig.SelectedBombId;
                    int bLv = PlayerEconomy.GetBombLevel(bId);
                    var bDb = GameDatabaseLoader.GetBombById(bId);
                    if (bDb != null) bombBonus = Mathf.RoundToInt(bDb.GetTotalAtk(bLv) * 0.12f);
                }
                return Mathf.Max(15, Mathf.RoundToInt(_owner.AttackPower * 0.35f) + bombBonus);
            }
            return _bombData != null ? Mathf.Max(15, Mathf.RoundToInt(_bombData.baseAtk * 0.22f)) : 20;
        }

        private static bool IsOccupiedByUnitOrMonster(GridManager grid, Vector2Int cell)
        {
            for (int i = 0; i < UnitStats.AllUnits.Count; i++)
            {
                var u = UnitStats.AllUnits[i];
                if (u != null && u.IsAlive && grid.WorldToGrid(u.transform.position) == cell)
                    return true;
            }
            for (int i = 0; i < BoomBa.Monster.MonsterController.AllMonsters.Count; i++)
            {
                var m = BoomBa.Monster.MonsterController.AllMonsters[i];
                if (m != null && m.IsAlive && grid.WorldToGrid(m.transform.position) == cell)
                    return true;
            }
            return false;
        }

        private void UpdateRadarPreview()
        {
            if (_isThrowing)
            {
                if (_radarShown) ClearRadarPreview();
                return;
            }

            bool playerHasRadar = false;
            for (int i = 0; i < UnitStats.AllUnits.Count; i++)
            {
                var u = UnitStats.AllUnits[i];
                if (u != null && u.isPlayer && u.HasRadar)
                {
                    playerHasRadar = true;
                    break;
                }
            }

            if (playerHasRadar)
            {
                if (!_radarShown || _lastRadarCell != _cell)
                    RefreshRadarPreview();
            }
            else if (_radarShown)
            {
                ClearRadarPreview();
            }
        }

        private void RefreshRadarPreview()
        {
            ClearRadarPreview();
            var grid = GridManager.Instance;
            if (grid == null) return;

            var cells = grid.ComputeBlastCells(_cell, _range);
            Sprite sp = GetOrCreateRadarTileSprite();
            for (int i = 0; i < cells.Count; i++)
            {
                var go = new GameObject($"RadarCell_{cells[i].x}_{cells[i].y}");
                go.transform.SetParent(transform, false);
                go.transform.position = grid.GridToWorld(cells[i]);
                go.transform.localScale = Vector3.one * 0.92f;
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = sp;
                sr.color = new Color(1f, 0.25f, 0.15f, 0.35f);
                sr.sortingLayerName = "Ground";
                sr.sortingOrder = 6;
                _radarTiles.Add(go);
            }
            _radarShown = true;
            _lastRadarCell = _cell;
        }

        private void ClearRadarPreview()
        {
            for (int i = 0; i < _radarTiles.Count; i++)
            {
                if (_radarTiles[i] != null)
                    Destroy(_radarTiles[i]);
            }
            _radarTiles.Clear();
            _radarShown = false;
        }

        private static Sprite GetOrCreateRadarTileSprite()
        {
            if (_radarTileSprite != null) return _radarTileSprite;
            const int size = 16;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var cols = new Color[size * size];
            for (int i = 0; i < cols.Length; i++) cols[i] = Color.white;
            tex.SetPixels(cols);
            tex.Apply();
            _radarTileSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
            return _radarTileSprite;
        }

        private void OnDestroy()
        {
            ClearRadarPreview();
            if (!_exploded && GridManager.Instance != null)
            {
                GridManager.Instance.UnregisterBomb(_cell, this);
                if (_registeredDangerCells != null)
                    GridManager.Instance.RemoveDangerCells(_registeredDangerCells);
            }
        }
    }
}
