using System.Collections.Generic;
using BoomBa.Core;
using BoomBa.Data;
using BoomBa.Grid;
using BoomBa.Player;
using BoomBa.UI;
using Spine.Unity;
using UnityEngine;

namespace BoomBa.Monster
{
    public class MonsterController : MonoBehaviour
    {
        public static readonly List<MonsterController> AllMonsters = new List<MonsterController>();

        [Header("Monster Stats")]
        public int monsterId = 1;
        public int maxHp = 40;
        public int attackDamage = 18;
        public float moveSpeed = 2.0f;

        [SerializeField] private float contactDamageCooldown = 1.0f;
        private float _contactDamageTimer;

        protected int _currentHp;
        protected SkeletonAnimation _spine;
        protected Vector2Int _moveDir = Vector2Int.right;
        protected Vector2Int _targetCell;
        protected bool _hasTargetCell;
        protected string _currentAnim;
        protected bool _isDead;
        protected float _hitCooldown;
        protected float _redFlashTimer;
        protected float _freezeTimer;
        protected float _slowTimer;
        protected float _slowMultiplier = 1f;
        protected bool _lockMove;

        private static readonly Vector2Int[] CardinalDirs = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };

        public int CurrentHp => _currentHp;
        public int ElementType { get; protected set; }
        public bool IsAlive => !_isDead && _currentHp > 0;
        public bool IsFrozen => _freezeTimer > 0f;

        protected virtual void OnEnable()
        {
            if (!AllMonsters.Contains(this))
                AllMonsters.Add(this);
        }

        protected virtual void OnDisable()
        {
            AllMonsters.Remove(this);
        }

        public virtual void Initialize(int id, SkeletonDataAsset skelData, Vector2Int spawnCell, int hp = 40, int atk = 18)
        {
            monsterId = id;
            maxHp = Mathf.Max(10, hp);
            attackDamage = Mathf.Max(5, atk);
            _currentHp = maxHp;
            ElementType = ElementSystem.GetMonsterElement(id);

            var grid = GridManager.Instance;
            if (grid != null)
            {
                transform.position = grid.GridToWorld(spawnCell);
                _targetCell = spawnCell;
                _hasTargetCell = true;
            }

            var visualGo = new GameObject("SpineVisual");
            visualGo.transform.SetParent(transform, false);
            visualGo.transform.localPosition = new Vector3(0f, -0.32f, 0f);
            visualGo.transform.localScale = new Vector3(0.95f, 0.95f, 1f);

            _spine = visualGo.AddComponent<SkeletonAnimation>();
            _spine.skeletonDataAsset = skelData;
            _spine.pmaVertexColors = false;
            _spine.loop = true;
            _spine.Initialize(true);

            var mr = visualGo.GetComponent<MeshRenderer>();
            if (mr != null)
            {
                mr.sortingLayerName = "Characters";
                mr.sortingOrder = 0;
            }

            var ySort = gameObject.AddComponent<YSortRenderer>();
            ySort.genericRenderer = mr;
            ySort.referenceTransform = transform;
            ySort.orderOffset = 4;

            PlayAnim("Run_Right", true);
        }

        protected virtual void Update()
        {
            if (_contactDamageTimer > 0f) _contactDamageTimer -= Time.deltaTime;
            if (_isDead) return;
            if (GameManager.Instance != null && GameManager.Instance.State != MatchState.Playing) return;

            float dt = Time.deltaTime;
            if (_hitCooldown > 0f) _hitCooldown -= dt;
            if (_freezeTimer > 0f) _freezeTimer -= dt;
            if (_slowTimer > 0f)
            {
                _slowTimer -= dt;
                if (_slowTimer <= 0f) _slowMultiplier = 1f;
            }

            if (_redFlashTimer > 0f)
            {
                _redFlashTimer -= dt;
                SetSpineTint(_redFlashTimer > 0f ? Color.red : (_freezeTimer > 0f ? new Color(0.55f, 0.85f, 1f, 1f) : Color.white));
            }
            else
            {
                SetSpineTint(_freezeTimer > 0f ? new Color(0.55f, 0.85f, 1f, 1f) : Color.white);
            }

            var grid = GridManager.Instance;
            if (grid == null) return;

            if (!_lockMove && _freezeTimer <= 0f)
            {
                float effSpeed = moveSpeed * (_slowTimer > 0f ? _slowMultiplier : 1f);
                Vector3 targetWorld = grid.GridToWorld(_targetCell);
                if (!_hasTargetCell || Vector2.Distance(transform.position, targetWorld) <= 0.06f)
                {
                    if (_hasTargetCell) transform.position = targetWorld;
                    Vector2Int curCell = grid.WorldToGrid(transform.position);
                    Vector2Int nextDir = ChooseNextDirection(grid, curCell);
                    if (nextDir != Vector2Int.zero)
                    {
                        _moveDir = nextDir;
                        _targetCell = curCell + _moveDir;
                        _hasTargetCell = true;
                    }
                    else
                    {
                        _targetCell = curCell;
                        _hasTargetCell = true;
                        PlayAnimWithFallback("Idle_Down", "Idle_Down", true);
                    }
                }
                else
                {
                    transform.position = Vector3.MoveTowards(transform.position, targetWorld, effSpeed * dt);
                    UpdateMoveAnimation();
                }
            }

            // Touching any teamId == 0 unit (Player or Ally_Bot) on same cell deals damage or executes BURNING
            Vector2Int myCell = grid.WorldToGrid(transform.position);
            for (int i = UnitStats.AllUnits.Count - 1; i >= 0; i--)
            {
                UnitStats u = UnitStats.AllUnits[i];
                if (u == null || u.teamId != 0) continue;
                if (grid.WorldToGrid(u.transform.position) == myCell)
                {
                    if (_contactDamageTimer <= 0f)
                    {
                        if (u.IsBurning)
                            u.ExecuteFromBurning();
                        else if (u.IsAlive)
                            u.TakeDamage(attackDamage);
                        _contactDamageTimer = contactDamageCooldown;
                    }
                    break;
                }
            }
        }

        public void ApplyFreeze(float duration)
        {
            if (_isDead || duration <= 0f) return;
            if (this is BossController boss && boss.IsImmortalShielded) return;
            _freezeTimer = Mathf.Max(_freezeTimer, duration);
            SetSpineTint(new Color(0.55f, 0.85f, 1f, 1f));
            FloatingText.Spawn(transform.position + Vector3.up * 0.4f, "ĐÓNG BĂNG!", new Color(0.5f, 0.9f, 1f, 1f));
        }

        public void ApplySlow(float multiplier, float duration)
        {
            if (_isDead || duration <= 0f) return;
            if (this is BossController boss && boss.IsImmortalShielded) return;
            _slowMultiplier = Mathf.Clamp(multiplier, 0.25f, 1f);
            _slowTimer = Mathf.Max(_slowTimer, duration);
            FloatingText.Spawn(transform.position + Vector3.up * 0.35f, "LÀM CHẬM!", new Color(0.8f, 0.6f, 1f, 1f));
        }

        private Vector2Int ChooseNextDirection(GridManager grid, Vector2Int curCell)
        {
            // Find closest alive teamId == 0 target
            Vector2Int targetPos = curCell;
            float bestTargetDist = float.MaxValue;
            for (int i = 0; i < UnitStats.AllUnits.Count; i++)
            {
                var u = UnitStats.AllUnits[i];
                if (u == null || !u.IsAlive || u.teamId != 0) continue;
                float d = Vector2.SqrMagnitude(u.transform.position - transform.position);
                if (d < bestTargetDist)
                {
                    bestTargetDist = d;
                    targetPos = grid.WorldToGrid(u.transform.position);
                }
            }

            Vector2Int reverseDir = -_moveDir;
            var candidates = new List<Vector2Int>(4);
            var safeCandidates = new List<Vector2Int>(4);

            for (int i = 0; i < CardinalDirs.Length; i++)
            {
                Vector2Int c = curCell + CardinalDirs[i];
                if (!grid.IsWalkable(c, ignoreBombs: false)) continue;
                candidates.Add(CardinalDirs[i]);
                if (!grid.IsCellDangerous(c)) safeCandidates.Add(CardinalDirs[i]);
            }

            var pool = safeCandidates.Count > 0 ? safeCandidates : candidates;
            if (pool.Count == 0) return Vector2Int.zero;

            // Avoid immediate 180-degree reversal unless dead-end
            if (pool.Count > 1 && pool.Contains(reverseDir))
                pool.Remove(reverseDir);

            // Prefer direction moving closer to closest alive teamId == 0 unit
            Vector2Int bestDir = pool[0];
            float bestScore = float.MaxValue;
            for (int i = 0; i < pool.Count; i++)
            {
                Vector2Int nextC = curCell + pool[i];
                float score = Vector2Int.Distance(nextC, targetPos) + (pool[i] == _moveDir ? -0.15f : 0f);
                if (score < bestScore)
                {
                    bestScore = score;
                    bestDir = pool[i];
                }
            }
            return bestDir;
        }

        private void UpdateMoveAnimation()
        {
            if (_spine != null && _spine.skeleton != null)
            {
                if (_moveDir.x != 0) _spine.skeleton.FlipX = (_moveDir.x < 0);
            }
            if (_moveDir.y > 0) PlayAnimWithFallback("Run_Top", "Idle_Down", true);
            else if (_moveDir.y < 0) PlayAnimWithFallback("Run_Down", "Idle_Down", true);
            else PlayAnimWithFallback("Run_Right", "Idle_Down", true);
        }

        protected void PlayAnimWithFallback(string primary, string fallback, bool loop)
        {
            if (_spine == null || _spine.state == null || _spine.skeleton == null) return;
            var anim = _spine.skeleton.Data.FindAnimation(primary)
                       ?? _spine.skeleton.Data.FindAnimation(fallback)
                       ?? (_spine.skeleton.Data.Animations.Count > 0 ? _spine.skeleton.Data.Animations.Items[0] : null);
            if (anim == null || _currentAnim == anim.Name) return;
            _currentAnim = anim.Name;
            _spine.state.SetAnimation(0, anim, loop);
        }

        protected void SetSpineTint(Color c)
        {
            if (_spine != null && _spine.skeleton != null)
            {
                _spine.skeleton.R = c.r;
                _spine.skeleton.G = c.g;
                _spine.skeleton.B = c.b;
                _spine.skeleton.A = c.a;
            }
        }

        public virtual void TakeDamage(int amount, int atkElement = 0)
        {
            if (_isDead || _hitCooldown > 0f) return;
            _hitCooldown = 0.4f;

            float mult = ElementSystem.GetElementMultiplier(atkElement, ElementType);
            int dmg = Mathf.Max(1, Mathf.RoundToInt(amount * mult));
            _currentHp = Mathf.Max(0, _currentHp - dmg);
            _redFlashTimer = 0.25f;

            if (mult > 1.05f)
                FloatingText.Spawn(transform.position + new Vector3(0f, 0.35f, 0f), $"Khắc chế! -{dmg}", new Color(1f, 0.85f, 0.1f, 1f));
            else
                FloatingText.Spawn(transform.position, $"-{dmg}", new Color(0.8f, 0.1f, 0.1f, 1f));

            if (_currentHp <= 0)
            {
                Die();
            }
        }

        protected virtual void Die()
        {
            if (_isDead) return;
            _isDead = true;
            PlayAnim("Die", false);
            float delay = 0.5f;
            if (_spine != null && _spine.skeleton != null)
            {
                var dieAnim = _spine.skeleton.Data.FindAnimation("Die");
                if (dieAnim != null) delay = Mathf.Clamp(dieAnim.Duration, 0.25f, 1.0f);
            }
            AllMonsters.Remove(this);
            MissionManager.ReportEvent(MissionEventType.KillMonsters, 1);
            GameManager.Instance?.NotifyMonsterDied();
            Destroy(gameObject, delay);
        }

        protected void PlayAnim(string animName, bool loop)
        {
            if (_spine == null || _spine.state == null || _spine.skeleton == null) return;
            if (_currentAnim == animName) return;

            var anim = _spine.skeleton.Data.FindAnimation(animName);
            if (anim == null && _spine.skeleton.Data.Animations.Count > 0)
                anim = _spine.skeleton.Data.Animations.Items[0];
            if (anim == null) return;

            _currentAnim = anim.Name;
            _spine.state.SetAnimation(0, anim, loop);
        }
    }
}
