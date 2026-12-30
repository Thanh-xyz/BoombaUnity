using System.Collections.Generic;
using BoomBa.Bomb;
using BoomBa.Core;
using BoomBa.Grid;
using BoomBa.Player;
using BoomBa.UI;
using UnityEngine;

namespace BoomBa.AI
{
    public enum BotGoalType
    {
        Hide,
        Wait,
        Kill,
        Item,
        Explore
    }

    [RequireComponent(typeof(UnitStats))]
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(CircleCollider2D))]
    public class BotController : MonoBehaviour
    {
        [Header("AI Tuning (Goal_Think 5 Evaluators)")]
        public float decisionInterval = 0.22f;
        public float bombCooldown = 2.6f;
        public int spawnSlotIndex = 1;

        [Header("References")]
        public SpineCharacterController spineAnimator;
        public CharacterVisualAnimator visualAnimator;

        private UnitStats _stats;
        private Rigidbody2D _rb;
        private HeroSkillController _heroSkill;
        private Vector2Int? _standingOnBombCell;
        private readonly Queue<Vector2Int> _currentPath = new Queue<Vector2Int>();
        private float _decisionTimer;
        private float _bombCooldownTimer;
        private float _waitTimer;
        private float _lastHideTime;
        private float _autoBombPlaceTimer;
        private float _caltropsCooldownTimer;
        private float _pitTrapTimer;
        private float _pitCooldownTimer;
        private bool _inGrass;

        public BotGoalType ActiveGoal { get; private set; } = BotGoalType.Explore;

        private static readonly Vector2Int[] Dirs = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };

        private void Awake()
        {
            _stats = GetComponent<UnitStats>();
            _rb = GetComponent<Rigidbody2D>();
            var col = GetComponent<CircleCollider2D>();
            if (col != null) col.radius = 0.28f;
            _heroSkill = GetComponent<HeroSkillController>();
            if (spineAnimator == null)
                spineAnimator = GetComponent<SpineCharacterController>();
            if (visualAnimator == null)
                visualAnimator = GetComponentInChildren<CharacterVisualAnimator>();

            _rb.bodyType = RigidbodyType2D.Dynamic;
            _rb.gravityScale = 0f;
            _rb.freezeRotation = true;
            _rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            _rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            _rb.linearDamping = 0f;
        }

        private void Start()
        {
            if (GameSessionConfig.UseSessionInBattle &&
                (GameSessionConfig.IsArenaMatch || (GameSessionConfig.SelectedWarClanGateId > 0 && GameSessionConfig.IsWarClanSuperMode)))
            {
                decisionInterval = 0.14f;
                bombCooldown = 1.9f;
            }

            if (GridManager.Instance != null)
            {
                Vector2Int spawnCell = GridManager.Instance.GetSpawnCell(spawnSlotIndex);
                Vector3 pos = GridManager.Instance.GridToWorld(spawnCell);
                transform.position = pos;
                _rb.position = pos;
            }
        }

        private void Update()
        {
            if (!_stats.IsAlive || _stats.IsFrozen || _stats.IsBurning || (GameManager.Instance != null && (GameManager.Instance.State != MatchState.Playing || GameManager.Instance.IsCountdownActive)))
            {
                PushMovement(Vector2.zero);
                return;
            }

            var grid = GridManager.Instance;
            if (grid == null) return;

            if (_bombCooldownTimer > 0f) _bombCooldownTimer -= Time.deltaTime;
            if (_waitTimer > 0f) _waitTimer -= Time.deltaTime;

            Vector2Int currentCell = grid.WorldToGrid(_rb.position);
            if (_standingOnBombCell.HasValue && _standingOnBombCell.Value != currentCell)
            {
                _standingOnBombCell = null;
            }

            // BATTLE_LOGIC_01: AUTO_BOOMB status periodically forces bomb placement on Bot
            if (_stats.IsAutoBomb)
            {
                _autoBombPlaceTimer -= Time.deltaTime;
                if (_autoBombPlaceTimer <= 0f)
                {
                    _autoBombPlaceTimer = 0.55f;
                    if (BombManager.Instance != null)
                        BombManager.Instance.TryPlaceBomb(_stats, currentCell);
                }
            }
            else
            {
                _autoBombPlaceTimer = 0f;
            }

            // BATTLE_03: Proactively use HeroSkillController for Bot-compatible heroes {1, 2, 3, 4, 6}
            if (_heroSkill != null && _heroSkill.IsReady && !_stats.isZombie)
            {
                int hid = _stats.heroDbId;
                bool botCompatible = (hid == 1 || hid == 2 || hid == 3 || hid == 4 || hid == 6);
                if (botCompatible)
                {
                    bool inDangerNow = grid.IsCellDangerous(currentCell);
                    var nearestEnemy = FindNearestEnemy(grid);
                    bool nearTarget = nearestEnemy != null && Vector2.Distance(transform.position, nearestEnemy.transform.position) <= 3.2f && !_stats.IsBurning;
                    if (inDangerNow || nearTarget)
                        _heroSkill.TryActivateSkill();
                }
            }

            _decisionTimer -= Time.deltaTime;
            if (_decisionTimer <= 0f || _currentPath.Count == 0 || grid.IsCellDangerous(currentCell))
            {
                _decisionTimer = decisionInterval;
                ArbitrateGoals(currentCell, grid);
            }
        }

        private void FixedUpdate()
        {
            if (!_stats.IsAlive || _stats.IsFrozen || _stats.IsBurning || (GameManager.Instance != null && (GameManager.Instance.State != MatchState.Playing || GameManager.Instance.IsCountdownActive)))
            {
                _rb.linearVelocity = Vector2.zero;
                return;
            }

            var grid = GridManager.Instance;
            if (grid == null)
            {
                _rb.linearVelocity = Vector2.zero;
                PushMovement(Vector2.zero);
                return;
            }

            // BATTLE_LOGIC_02: Apply special terrains (Caltrops, Pits, Grass, Conveyor) to Bots too!
            if (_pitCooldownTimer > 0f) _pitCooldownTimer -= Time.fixedDeltaTime;
            if (_caltropsCooldownTimer > 0f) _caltropsCooldownTimer -= Time.fixedDeltaTime;
            if (_pitTrapTimer > 0f)
            {
                _pitTrapTimer -= Time.fixedDeltaTime;
                if (_pitTrapTimer <= 0f)
                {
                    if (_stats.IsAlive && !_stats.IsFrozen && !_stats.IsChaotic && !_stats.IsAutoBomb && !_stats.IsInvisible && !_inGrass)
                        spineAnimator?.SetTint(Color.white);
                }
                else
                {
                    _rb.linearVelocity = Vector2.zero;
                    PushMovement(Vector2.zero);
                    return;
                }
            }

            Vector2Int curCell = grid.WorldToGrid(_rb.position);
            CellType cellType = grid.GetCellType(curCell);
            bool nowInGrass = (cellType == CellType.Grass);
            if (nowInGrass != _inGrass)
            {
                _inGrass = nowInGrass;
                if (spineAnimator != null && !_stats.IsInvisible)
                    spineAnimator.SetTint(_inGrass ? new Color(1f, 1f, 1f, 0.45f) : Color.white);
            }

            float terrainSpeedMult = 1f;
            if (cellType == CellType.Caltrops)
            {
                terrainSpeedMult = 0.65f;
                if (_caltropsCooldownTimer <= 0f)
                {
                    _caltropsCooldownTimer = 0.9f;
                    int dmg = Mathf.Max(10, Mathf.RoundToInt(_stats.MaxHp * 0.08f));
                    _stats.ApplySlow(0.55f, 1.5f);
                    AudioManager.Instance?.PlayCaltrops();
                    FloatingText.Spawn(transform.position, "DÍNH CHÔNG!", new Color(1f, 0.35f, 0.25f, 1f));
                    _stats.TakeDamage(dmg);
                }
            }

            if (cellType == CellType.Pits && _pitCooldownTimer <= 0f)
            {
                _pitTrapTimer = 1.5f;
                _pitCooldownTimer = 3.5f;
                int dmg = Mathf.Max(12, Mathf.RoundToInt(_stats.MaxHp * 0.10f));
                AudioManager.Instance?.PlayDust();
                spineAnimator?.SetTint(new Color(0.65f, 0.65f, 0.72f, 1f));
                FloatingText.Spawn(transform.position, "SẬP HỐ! (1.5s)", new Color(1f, 0.65f, 0.2f, 1f));
                _rb.linearVelocity = Vector2.zero;
                _stats.TakeDamage(dmg);
                return;
            }

            Vector2 conveyorVel = grid.GetConveyorDirection(curCell) * 2.4f;
            if (_currentPath.Count == 0)
            {
                _rb.linearVelocity = conveyorVel;
                PushMovement(Vector2.zero);
                return;
            }

            Vector2Int nextCell = _currentPath.Peek();
            if (!grid.IsWalkable(nextCell, false, _standingOnBombCell))
            {
                _currentPath.Clear();
                _rb.linearVelocity = conveyorVel;
                PushMovement(Vector2.zero);
                return;
            }

            Vector2 targetPos = grid.GridToWorld(nextCell);
            Vector2 diff = targetPos - _rb.position;
            float dist = diff.magnitude;
            float speed = _stats.MoveSpeed * _stats.SpeedMultiplier * terrainSpeedMult * 0.85f;

            if (dist <= 0.08f)
            {
                _rb.MovePosition(targetPos);
                _currentPath.Dequeue();
                _rb.linearVelocity = conveyorVel;
                PushMovement(Vector2.zero);
            }
            else
            {
                Vector2 vel = (diff / dist) * speed;
                if (_stats.IsChaotic) vel = -vel;
                _rb.linearVelocity = vel + conveyorVel;
                PushMovement(vel);
            }
        }

        private void PushMovement(Vector2 vel)
        {
            if (spineAnimator != null) spineAnimator.SetMovement(vel);
            else visualAnimator?.SetMovement(vel);
        }

        private UnitStats FindNearestEnemy(GridManager grid)
        {
            UnitStats best = null;
            float bestDist = float.MaxValue;
            for (int i = 0; i < UnitStats.AllUnits.Count; i++)
            {
                var u = UnitStats.AllUnits[i];
                if (u == null || u == _stats || u.teamId == _stats.teamId || (!u.IsAlive && !u.IsBurning)) continue;
                float d = Vector2.Distance(transform.position, u.transform.position);
                if (d < bestDist) { bestDist = d; best = u; }
            }
            return best;
        }

        private UnitStats FindBurningAlly()
        {
            for (int i = 0; i < UnitStats.AllUnits.Count; i++)
            {
                var u = UnitStats.AllUnits[i];
                if (u != null && u != _stats && u.teamId == _stats.teamId && u.IsBurning)
                    return u;
            }
            return null;
        }

        /// <summary>
        /// Goal_Think.cs 5 Evaluators: Hide > Wait > Rescue/Kill > Item > Explore
        /// </summary>
        private void ArbitrateGoals(Vector2Int currentCell, GridManager grid)
        {
            bool inDanger = grid.IsCellDangerous(currentCell);

            // P09 2v2: Ally bot prioritizes rescuing burning teammate!
            UnitStats burningAlly = FindBurningAlly();
            if (burningAlly != null && !inDanger)
            {
                Vector2Int allyCell = grid.WorldToGrid(burningAlly.transform.position);
                if (Vector2.Distance(transform.position, burningAlly.transform.position) <= 0.85f)
                {
                    burningAlly.Rescue();
                    return;
                }
                var rescuePath = FindPathToCondition(currentCell, grid, c => c == allyCell, maxSteps: 14, allowDangerStep: false);
                if (rescuePath != null && rescuePath.Count > 0) { ActiveGoal = BotGoalType.Kill; SetPath(rescuePath); return; }
            }

            // BATTLE_03: Move into 3x3 center safe zone during Sudden Death (after Hide)
            if (!inDanger && GameManager.Instance != null && GameManager.Instance.IsSuddenDeathActive)
            {
                Vector2Int center = new Vector2Int(grid.width / 2, grid.height / 2);
                if (Mathf.Abs(currentCell.x - center.x) > 1 || Mathf.Abs(currentCell.y - center.y) > 1)
                {
                    var centerPath = FindPathToCondition(
                        currentCell,
                        grid,
                        c => Mathf.Abs(c.x - center.x) <= 1 && Mathf.Abs(c.y - center.y) <= 1 && !grid.IsCellDangerous(c),
                        maxSteps: 16,
                        allowDangerStep: false
                    );
                    if (centerPath != null && centerPath.Count > 0)
                    {
                        ActiveGoal = BotGoalType.Hide;
                        SetPath(centerPath);
                        return;
                    }
                }
            }

            UnitStats targetPlayer = FindNearestEnemy(grid);
            bool playerBurning = targetPlayer != null && targetPlayer.IsBurning;

            // 1. Hide Evaluator (1.0 when in danger)
            float scoreHide = inDanger ? 1.0f : (Time.time - _lastHideTime > 0.5f ? 0.2f : 0.1f);

            // 2. Wait Evaluator (1.0 right after dropping bomb safely)
            float scoreWait = (!inDanger && _waitTimer > 0f) ? 1.0f : 0.0f;

            // 3. Kill Evaluator (0.95 if player BURNING, 0.9 if no soft obstacles or close, 0.6 if near player)
            float scoreKill = 0.0f;
            if (playerBurning)
                scoreKill = 0.95f;
            else if (targetPlayer != null && targetPlayer.IsAlive && IsNearPlayer(currentCell, grid, 5))
                scoreKill = 0.65f;

            // 4. Item Evaluator (0.5 if safe pickup within 2..10 steps)
            float scoreItem = 0.0f;
            List<Vector2Int> itemPath = null;
            var pickups = grid.GetActivePickups();
            for (int i = 0; i < pickups.Count; i++)
            {
                if (pickups[i] == null) continue;
                Vector2Int pCell = pickups[i].Cell;
                if (!grid.IsCellDangerous(pCell))
                {
                    var path = FindPathToCondition(currentCell, grid, c => c == pCell, maxSteps: 10, allowDangerStep: false);
                    if (path != null && path.Count >= 1 && path.Count <= 10)
                    {
                        itemPath = path;
                        scoreItem = 0.5f;
                        break;
                    }
                }
            }

            // 5. Explore Evaluator (0.3 default)
            float scoreExplore = 0.3f;

            // Select highest desirability (Hide > Wait > Kill > Item > Explore)
            if (scoreHide >= scoreWait && scoreHide >= scoreKill && scoreHide >= scoreItem && scoreHide >= scoreExplore)
            {
                ActiveGoal = BotGoalType.Hide;
                _lastHideTime = Time.time;
                var safePath = FindPathToCondition(currentCell, grid, c => !grid.IsCellDangerous(c), maxSteps: 10, allowDangerStep: true);
                if (safePath != null && safePath.Count > 0) SetPath(safePath);
                return;
            }

            if (scoreWait >= scoreKill && scoreWait >= scoreItem && scoreWait >= scoreExplore)
            {
                ActiveGoal = BotGoalType.Wait;
                _currentPath.Clear();
                return;
            }

            if (scoreKill >= scoreItem && scoreKill >= scoreExplore && targetPlayer != null)
            {
                ActiveGoal = BotGoalType.Kill;
                Vector2Int pCell = grid.WorldToGrid(targetPlayer.transform.position);

                // If player is BURNING, run straight to execute them!
                if (playerBurning)
                {
                    var execPath = FindPathToCondition(currentCell, grid, c => c == pCell, maxSteps: 14, allowDangerStep: false);
                    if (execPath != null && execPath.Count > 0) { SetPath(execPath); return; }
                }

                // Goal_PutBomb safety check before placing bomb near player
                if (IsNearPlayer(currentCell, grid, 2) && TrySafePlaceBomb(currentCell, grid))
                    return;

                var chasePath = FindPathToCondition(currentCell, grid, c => !grid.IsCellDangerous(c) && Vector2Int.Distance(c, pCell) <= 1.5f, maxSteps: 10, allowDangerStep: false);
                if (chasePath != null && chasePath.Count > 0) { SetPath(chasePath); return; }
            }

            if (scoreItem >= scoreExplore && itemPath != null)
            {
                ActiveGoal = BotGoalType.Item;
                SetPath(itemPath);
                return;
            }

            // Explore: break adjacent soft obstacle safely, or advance toward one
            ActiveGoal = BotGoalType.Explore;
            if (HasAdjacentSoftObstacle(currentCell, grid) && TrySafePlaceBomb(currentCell, grid))
                return;

            var explorePath = FindPathToCondition(
                currentCell,
                grid,
                c => !grid.IsCellDangerous(c) && (HasAdjacentSoftObstacle(c, grid) || IsNearPlayer(c, grid, 1)),
                maxSteps: 14,
                allowDangerStep: false
            );
            if (explorePath != null && explorePath.Count > 0)
            {
                SetPath(explorePath);
                return;
            }

            // Safe neighbor fallback
            var safeNeighbors = new List<Vector2Int>();
            foreach (var d in Dirs)
            {
                Vector2Int n = currentCell + d;
                if (grid.IsWalkable(n, false, _standingOnBombCell) && !grid.IsCellDangerous(n))
                    safeNeighbors.Add(n);
            }
            if (safeNeighbors.Count > 0)
            {
                _currentPath.Clear();
                _currentPath.Enqueue(safeNeighbors[Random.Range(0, safeNeighbors.Count)]);
            }
        }

        private bool TrySafePlaceBomb(Vector2Int currentCell, GridManager grid)
        {
            if (_bombCooldownTimer > 0f || grid.HasBombAt(currentCell) || grid.IsCellDangerous(currentCell) || BombManager.Instance == null)
                return false;

            var hypotheticalBlast = new HashSet<Vector2Int>(grid.ComputeBlastCells(currentCell, _stats.BombRange));
            var escapePath = FindPathToCondition(
                currentCell,
                grid,
                c => c != currentCell && !hypotheticalBlast.Contains(c) && !grid.IsCellDangerous(c),
                maxSteps: 6,
                allowDangerStep: true,
                forbiddenMidCells: hypotheticalBlast
            );

            if (escapePath != null && escapePath.Count > 0)
            {
                if (BombManager.Instance.TryPlaceBomb(_stats, currentCell))
                {
                    _standingOnBombCell = currentCell;
                    _bombCooldownTimer = bombCooldown;
                    _waitTimer = 1.1f;
                    SetPath(escapePath);
                    return true;
                }
            }
            return false;
        }

        private void SetPath(List<Vector2Int> path)
        {
            _currentPath.Clear();
            foreach (var c in path) _currentPath.Enqueue(c);
        }

        private bool HasAdjacentSoftObstacle(Vector2Int cell, GridManager grid)
        {
            foreach (var d in Dirs)
            {
                if (grid.GetCellType(cell + d) == CellType.SoftObstacle) return true;
            }
            return false;
        }

        private bool IsNearPlayer(Vector2Int cell, GridManager grid, int manhattanRange)
        {
            if (GameManager.Instance == null || GameManager.Instance.playerStats == null) return false;
            Vector2Int pCell = grid.WorldToGrid(GameManager.Instance.playerStats.transform.position);
            return Mathf.Abs(pCell.x - cell.x) + Mathf.Abs(pCell.y - cell.y) <= manhattanRange;
        }

        public List<Vector2Int> FindPathToCondition(
            Vector2Int start,
            GridManager grid,
            System.Func<Vector2Int, bool> goalPredicate,
            int maxSteps,
            bool allowDangerStep,
            bool avoidTraps = true,
            HashSet<Vector2Int> forbiddenMidCells = null)
        {
            var path = RunBfs(start, grid, goalPredicate, maxSteps, allowDangerStep, avoidTraps, forbiddenMidCells);
            if (path == null && avoidTraps)
                path = RunBfs(start, grid, goalPredicate, maxSteps, allowDangerStep, false, forbiddenMidCells);
            return path;
        }

        private List<Vector2Int> RunBfs(
            Vector2Int start,
            GridManager grid,
            System.Func<Vector2Int, bool> goalPredicate,
            int maxSteps,
            bool allowDangerStep,
            bool avoidTraps,
            HashSet<Vector2Int> forbiddenMidCells)
        {
            var queue = new Queue<(Vector2Int cell, int depth)>();
            var cameFrom = new Dictionary<Vector2Int, Vector2Int>();
            var visited = new HashSet<Vector2Int> { start };
            queue.Enqueue((start, 0));

            while (queue.Count > 0)
            {
                var (curr, depth) = queue.Dequeue();
                if (curr != start && goalPredicate(curr))
                    return ReconstructPath(start, curr, cameFrom);
                if (depth >= maxSteps) continue;

                foreach (var d in Dirs)
                {
                    Vector2Int next = curr + d;
                    if (visited.Contains(next)) continue;
                    if (forbiddenMidCells != null && forbiddenMidCells.Contains(next)) continue;
                    if (!grid.IsWalkable(next, false, _standingOnBombCell)) continue;
                    if (!allowDangerStep && grid.IsCellDangerous(next)) continue;
                    if (avoidTraps && !goalPredicate(next))
                    {
                        var ct = grid.GetCellType(next);
                        if (ct == CellType.Caltrops || ct == CellType.Pits) continue;
                    }

                    visited.Add(next);
                    cameFrom[next] = curr;
                    queue.Enqueue((next, depth + 1));
                }
            }
            return null;
        }

        private List<Vector2Int> ReconstructPath(Vector2Int start, Vector2Int goal, Dictionary<Vector2Int, Vector2Int> cameFrom)
        {
            var list = new List<Vector2Int>();
            Vector2Int curr = goal;
            while (curr != start)
            {
                list.Add(curr);
                curr = cameFrom[curr];
            }
            list.Reverse();
            return list;
        }
    }
}
