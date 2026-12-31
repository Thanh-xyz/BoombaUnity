using System.Collections;
using BoomBa.Bomb;
using BoomBa.Core;
using BoomBa.Grid;
using BoomBa.UI;
using UnityEngine;

namespace BoomBa.Player
{
    [RequireComponent(typeof(UnitStats))]
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(CircleCollider2D))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement & Corner-Sliding (60 FPS Physics)")]
        public float cornerSlideThreshold = 0.45f;
        public float cornerSlideStrength = 1.25f;

        [Header("Jump Skill (Key Z)")]
        public int maxJumpDistance = 4;
        public float jumpDuration = 0.40f;
        public float jumpArcHeight = 0.95f;

        [Header("Animators & Skills (P04)")]
        public SpineCharacterController spineAnimator;
        public CharacterRigAnimator rigAnimator;
        public CharacterVisualAnimator visualAnimator;
        public HeroSkillController heroSkill;
        public PetSkillController petSkill;
        public BoomBa.Battle.BattleConsumableController consumables;

        private UnitStats _stats;
        private Rigidbody2D _rb;
        private CircleCollider2D _col;
        private Vector2 _rawInput;
        public Vector2 ExternalMoveInput;
        private Vector2Int _facingDir = Vector2Int.down;
        private Vector2Int? _standingOnBombCell;
        private float _caltropsCooldownTimer;
        private float _pitTrapTimer;
        private float _pitCooldownTimer;
        private float _autoBombPlaceTimer;
        private float _lastHorizPressTime;
        private float _lastVertPressTime;
        private Vector2 _secondaryInput;
        private float _bombBufferTimer;
        private const float BombBufferWindow = 0.12f;
        private bool _inGrass;
        private float _skillCooldownRemaining;
        private float _skillCooldownTotal = 15f;
        private TextMesh _helpLabel;

        public float SkillCooldownRemaining => heroSkill != null ? heroSkill.CooldownRemaining : _skillCooldownRemaining;
        public float SkillCooldownTotal => heroSkill != null ? heroSkill.CooldownTotal : _skillCooldownTotal;
        public bool IsSkillReady => heroSkill != null ? heroSkill.IsReady : (_skillCooldownRemaining <= 0f && !_stats.IsJumping && _stats.IsAlive);

        private void Awake()
        {
            _stats = GetComponent<UnitStats>();
            _rb = GetComponent<Rigidbody2D>();
            _col = GetComponent<CircleCollider2D>();
            if (_col != null) _col.radius = 0.28f;
            if (spineAnimator == null)
                spineAnimator = GetComponent<SpineCharacterController>();
            if (heroSkill == null)
                heroSkill = GetComponent<HeroSkillController>();
            if (petSkill == null)
                petSkill = GetComponent<PetSkillController>();
            if (consumables == null)
                consumables = GetComponent<BoomBa.Battle.BattleConsumableController>();
            if (rigAnimator == null)
                rigAnimator = GetComponent<CharacterRigAnimator>();
            if (visualAnimator == null)
                visualAnimator = GetComponentInChildren<CharacterVisualAnimator>();

            _rb.bodyType = RigidbodyType2D.Kinematic;
            _rb.useFullKinematicContacts = true;
            _rb.gravityScale = 0f;
            _rb.freezeRotation = true;
            _rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            _rb.linearDamping = 0f;
        }

        private void Start()
        {
            if (_stats.characterData != null)
            {
                _skillCooldownTotal = Mathf.Max(1f, _stats.characterData.cooldownSec);
            }

            if (GridManager.Instance != null)
            {
                Vector2Int startCell = GridManager.Instance.GetSpawnCell(0);
                Vector3 pos = GridManager.Instance.GridToWorld(startCell);
                transform.position = pos;
                _rb.position = pos;
            }
        }

        private void PushAnimatorVelocity(Vector2 vel)
        {
            if (spineAnimator != null) spineAnimator.SetMovement(vel);
            else if (rigAnimator != null) rigAnimator.SetMovement(vel);
            else if (visualAnimator != null) visualAnimator.SetMovement(vel);
        }

        private void Update()
        {
            if (_skillCooldownRemaining > 0f)
            {
                _skillCooldownRemaining = Mathf.Max(0f, _skillCooldownRemaining - Time.deltaTime);
            }

            if (!GameManager.CanRunGameplay)
            {
                _rawInput = Vector2.zero;
                _secondaryInput = Vector2.zero;
                _bombBufferTimer = 0f;
                PushAnimatorVelocity(Vector2.zero);
                return;
            }

#if UNITY_EDITOR && BOOMBA_DEBUG_HOTKEYS
            // Debug-only: F1..F7 switch Hero, Shift+1..6 switch Pet.
            HandleQuickSwitchHotkeys();
#endif

            if (consumables != null)
            {
                if (Input.GetKeyDown(KeyCode.Q)) consumables.TryUseSlot(0);
                if (Input.GetKeyDown(KeyCode.E)) consumables.TryUseSlot(1);
            }

            // P05: BURNING / HELP!!! state
            if (_stats.IsBurning)
            {
                _rawInput = Vector2.zero;
                UpdateHelpLabel(true);
                if (petSkill != null && petSkill.petFollower != null)
                    petSkill.petFollower.gameObject.SetActive(false);

#if UNITY_EDITOR
                if (Input.GetKey(KeyCode.LeftControl) && Input.GetKeyDown(KeyCode.R))
                {
                    _stats.Rescue();
                }
                else
#endif
                {
                    // Teammate touching burning player rescues; enemy touching executes
                    for (int i = 0; i < UnitStats.AllUnits.Count; i++)
                    {
                        UnitStats u = UnitStats.AllUnits[i];
                        if (u != null && u != _stats && u.IsAlive)
                        {
                            if (Vector2.Distance(transform.position, u.transform.position) <= 0.85f)
                            {
                                if (u.teamId == _stats.teamId) _stats.Rescue();
                                else _stats.ExecuteFromBurning();
                                break;
                            }
                        }
                    }
                }
                return;
            }
            else
            {
                UpdateHelpLabel(false);
                if (petSkill != null && petSkill.petFollower != null && !petSkill.petFollower.gameObject.activeSelf && _stats.IsAlive)
                    petSkill.petFollower.gameObject.SetActive(true);
            }

            if (!_stats.IsAlive || _stats.IsFrozen || (GameManager.Instance != null && GameManager.Instance.State != MatchState.Playing))
            {
                _rawInput = Vector2.zero;
                PushAnimatorVelocity(Vector2.zero);
                return;
            }

            if (_stats.IsJumping)
            {
                _rawInput = Vector2.zero;
                return;
            }

            if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.D)
                || Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.RightArrow))
                _lastHorizPressTime = Time.unscaledTime;
            if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.S)
                || Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.DownArrow))
                _lastVertPressTime = Time.unscaledTime;

            float h = Input.GetAxisRaw("Horizontal");
            float v = Input.GetAxisRaw("Vertical");
            if (Mathf.Abs(h) < 0.01f && Mathf.Abs(v) < 0.01f && ExternalMoveInput.sqrMagnitude > 0.04f)
            {
                h = ExternalMoveInput.x;
                v = ExternalMoveInput.y;
            }

            if (_stats.IsChaotic)
            {
                h = -h;
                v = -v;
            }

            // GAME_FEEL_01: 2-key cornering — prioritize most recently pressed axis, keep other as secondary fallback
            if (Mathf.Abs(h) > 0.01f && Mathf.Abs(v) > 0.01f)
            {
                if (_lastVertPressTime >= _lastHorizPressTime)
                {
                    _rawInput = new Vector2(0f, Mathf.Sign(v));
                    _secondaryInput = new Vector2(Mathf.Sign(h), 0f);
                }
                else
                {
                    _rawInput = new Vector2(Mathf.Sign(h), 0f);
                    _secondaryInput = new Vector2(0f, Mathf.Sign(v));
                }
            }
            else
            {
                _rawInput = new Vector2(h, v);
                _secondaryInput = Vector2.zero;
            }

            if (Mathf.Abs(_rawInput.x) > 0.01f)
                _facingDir = _rawInput.x > 0 ? Vector2Int.right : Vector2Int.left;
            else if (Mathf.Abs(_rawInput.y) > 0.01f)
                _facingDir = _rawInput.y > 0 ? Vector2Int.up : Vector2Int.down;

            // GAME_FEEL_01: 0.12s Bomb Input Buffer
            if (Input.GetKeyDown(KeyCode.Space))
                _bombBufferTimer = BombBufferWindow;
            if (_bombBufferTimer > 0f)
            {
                _bombBufferTimer = Mathf.Max(0f, _bombBufferTimer - Time.deltaTime);
                if (TryPlaceBombInternal())
                    _bombBufferTimer = 0f;
            }

            // BATTLE_LOGIC_01: AUTO_BOOMB status periodically forces bomb placement
            if (_stats.IsAutoBomb)
            {
                _autoBombPlaceTimer -= Time.deltaTime;
                if (_autoBombPlaceTimer <= 0f)
                {
                    _autoBombPlaceTimer = 0.55f;
                    TryPlaceBomb();
                }
            }
            else
            {
                _autoBombPlaceTimer = 0f;
            }

            if (Input.GetKeyDown(KeyCode.Z))
                TryActivateJumpSkill();

            if (Input.GetKeyDown(KeyCode.X))
                TryActivatePetSkill();

            // P09 2v2: Living player touching a burning teammate rescues them!
            for (int i = 0; i < UnitStats.AllUnits.Count; i++)
            {
                UnitStats u = UnitStats.AllUnits[i];
                if (u != null && u != _stats && u.IsBurning && u.teamId == _stats.teamId)
                {
                    if (Vector2.Distance(transform.position, u.transform.position) <= 0.85f)
                    {
                        u.Rescue();
                        break;
                    }
                }
            }
        }

        private void HandleQuickSwitchHotkeys()
        {
#if UNITY_EDITOR && BOOMBA_DEBUG_HOTKEYS
            if (heroSkill != null)
            {
                for (int i = 0; i < 7; i++)
                {
                    if (Input.GetKeyDown(KeyCode.F1 + i))
                        heroSkill.SwitchHeroById(i + 1);
                }
            }
            if (petSkill != null && (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)))
            {
                for (int i = 0; i < 6; i++)
                {
                    if (Input.GetKeyDown(KeyCode.Alpha1 + i))
                        petSkill.SwitchPetById(i + 1);
                }
            }
#endif
        }

        private void UpdateHelpLabel(bool show)
        {
            if (show)
            {
                if (_helpLabel == null)
                {
                    var go = new GameObject("HelpLabel");
                    go.transform.SetParent(transform, false);
                    go.transform.localPosition = new Vector3(0f, 0.95f, 0f);
                    _helpLabel = go.AddComponent<TextMesh>();
                    _helpLabel.fontSize = 44;
                    _helpLabel.characterSize = 0.08f;
                    _helpLabel.anchor = TextAnchor.MiddleCenter;
                    _helpLabel.alignment = TextAlignment.Center;
                    _helpLabel.fontStyle = FontStyle.Bold;
                    _helpLabel.color = Color.yellow;
                    var mr = go.GetComponent<MeshRenderer>();
                    if (mr != null) { mr.sortingLayerName = "VFX"; mr.sortingOrder = 550; }
                }
                _helpLabel.gameObject.SetActive(true);
                _helpLabel.text = $"HELP!!! ({Mathf.CeilToInt(_stats.BurningTimer)}s)";
            }
            else if (_helpLabel != null)
            {
                _helpLabel.gameObject.SetActive(false);
            }
        }

        private void FixedUpdate()
        {
            if (!_stats.IsAlive || _stats.IsBurning || _stats.IsJumping || _stats.IsFrozen || !GameManager.CanRunGameplay)
            {
                _rb.linearVelocity = Vector2.zero;
                return;
            }

            var grid = GridManager.Instance;
            if (grid == null)
            {
                _rb.linearVelocity = _rawInput * _stats.MoveSpeed;
                PushAnimatorVelocity(_rb.linearVelocity);
                return;
            }

            Vector2 pos = _rb.position;
            Vector2Int currentCell = grid.WorldToGrid(pos);
            if (_standingOnBombCell.HasValue && _standingOnBombCell.Value != currentCell)
            {
                _standingOnBombCell = null;
            }

            // P10 / BATTLE_LOGIC_02 Special Terrains: Grass, Caltrops, Pits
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
                    PushAnimatorVelocity(Vector2.zero);
                    return;
                }
            }

            CellType cellType = grid.GetCellType(currentCell);
            bool nowInGrass = (cellType == CellType.Grass);
            if (nowInGrass != _inGrass)
            {
                _inGrass = nowInGrass;
                if (_inGrass)
                    FloatingText.Spawn(transform.position, "ẨN THÂN", new Color(0.45f, 1f, 0.55f, 1f));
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

            // P10 PushBomb: walking into adjacent bomb kicks it!
            if (_stats.CanPushBomb && _rawInput.sqrMagnitude > 0.01f)
            {
                Vector2Int pushDir = Mathf.Abs(_rawInput.x) >= Mathf.Abs(_rawInput.y)
                    ? (_rawInput.x > 0 ? Vector2Int.right : Vector2Int.left)
                    : (_rawInput.y > 0 ? Vector2Int.up : Vector2Int.down);
                var frontBomb = grid.GetBombAt(currentCell + pushDir);
                if (frontBomb != null) frontBomb.PushInDirection(pushDir);
            }

            Vector2 conveyorDirection = grid.GetConveyorDirection(currentCell);
            if (BombManager.Instance != null && grid.HasBombAt(currentCell))
                conveyorDirection = Vector2.zero;

            // A perpendicular input should not inherit the belt's sideways force.
            if (_rawInput.sqrMagnitude > 0.001f
                && conveyorDirection.sqrMagnitude > 0.001f
                && Mathf.Abs(Vector2.Dot(_rawInput, conveyorDirection)) < 0.001f)
            {
                conveyorDirection = Vector2.zero;
            }

            Vector2 conveyorVel = conveyorDirection * 2.4f;

            if (_rawInput.sqrMagnitude < 0.001f)
            {
                if (conveyorVel.sqrMagnitude < 0.001f)
                {
                    // Authentic BoomBa idle alignment: settle cleanly onto current tile center (never stop straddling 2 tiles)
                    Vector2 target = grid.GridToWorld(currentCell);
                    Vector2 diff = target - pos;
                    float dist = diff.magnitude;
                    float snapStep = Mathf.Max(2.5f, _stats.MoveSpeed * 1.15f) * Time.fixedDeltaTime;
                    if (dist > 0.005f && dist < 0.65f * grid.cellSize)
                    {
                        Vector2 nextPos = dist <= snapStep ? target : pos + (diff / dist) * snapStep;
                        _rb.MovePosition(nextPos);
                        PushAnimatorVelocity(diff.normalized * _stats.MoveSpeed);
                        return;
                    }
                    else if (dist <= 0.005f && dist > 0f)
                    {
                        _rb.MovePosition(target);
                    }
                    PushAnimatorVelocity(Vector2.zero);
                    return;
                }
                else
                {
                    Vector2Int convDir = new Vector2Int(
                        Mathf.Abs(conveyorDirection.x) >= Mathf.Abs(conveyorDirection.y) ? (conveyorDirection.x > 0 ? 1 : -1) : 0,
                        Mathf.Abs(conveyorDirection.y) > Mathf.Abs(conveyorDirection.x) ? (conveyorDirection.y > 0 ? 1 : -1) : 0);
                    Vector2 nextPos = pos;
                    ApkGridMove(grid, ref nextPos, convDir, 2.4f * Time.fixedDeltaTime);
                    _rb.MovePosition(nextPos);
                    PushAnimatorVelocity(Vector2.zero);
                    return;
                }
            }

            float effectiveSpeed = _stats.MoveSpeed * _stats.SpeedMultiplier * terrainSpeedMult;
            float moveDist = effectiveSpeed * Time.fixedDeltaTime;
            Vector2Int primaryDir = ToCardinalDir(_rawInput);

            Vector2 newPos = pos;
            float moved = ApkGridMove(grid, ref newPos, primaryDir, moveDist);
            Vector2 animDir = new Vector2(primaryDir.x, primaryDir.y);

            if (moved < 0.0005f && _secondaryInput.sqrMagnitude > 0.01f)
            {
                Vector2Int secDir = ToCardinalDir(_secondaryInput);
                float movedSec = ApkGridMove(grid, ref newPos, secDir, moveDist);
                if (movedSec >= 0.0005f)
                {
                    moved = movedSec;
                    animDir = new Vector2(secDir.x, secDir.y);
                    _facingDir = secDir;
                }
            }

            if (conveyorVel.sqrMagnitude > 0.001f)
            {
                Vector2Int convDir = ToCardinalDir(conveyorDirection);
                ApkGridMove(grid, ref newPos, convDir, 2.4f * Time.fixedDeltaTime);
            }

            _rb.MovePosition(newPos);
            PushAnimatorVelocity(animDir * effectiveSpeed);
        }

        private Vector2 ComputeCardinalVelocity(
            GridManager grid, Vector2 pos, Vector2Int currentCell,
            Vector2 inputDir, float effectiveSpeed, out bool canAdvance)
        {
            float dt = Mathf.Max(0.001f, Time.fixedDeltaTime);
            Vector2 nextPos = pos;
            float moved = ApkGridMove(grid, ref nextPos, ToCardinalDir(inputDir), effectiveSpeed * dt);
            canAdvance = moved > 0.0001f;
            return (nextPos - pos) / dt;
        }

        private static Vector2Int ToCardinalDir(Vector2 v)
        {
            if (Mathf.Abs(v.x) >= Mathf.Abs(v.y))
                return v.x >= 0f ? Vector2Int.right : Vector2Int.left;
            return v.y >= 0f ? Vector2Int.up : Vector2Int.down;
        }

        /// <summary>
        /// 1:1 port of authentic APK GameState.move() + moveToSquare() (BoomConfig.squareEdge=0.55, DistanceToMove=0.40).
        /// Keeps player strictly on grid rails, consumes leftover distance across corners in the same frame,
        /// and slides smoothly around wall/bomb corners without Physics2D collider snagging.
        /// </summary>
        private float ApkGridMove(GridManager grid, ref Vector2 pos, Vector2Int dir, float distance)
        {
            if (distance <= 0f || dir == Vector2Int.zero) return 0f;

            Vector2 startPos = pos;
            float cellEdge = Mathf.Max(0.01f, grid.cellSize);
            // Authentic APK ratio: BoomConfig.DistanceToMove (0.40) / BoomConfig.squareEdge (0.55) ~= 0.7273
            float cornerAssistMaxDist = cellEdge * (0.40f / 0.55f);

            Vector2Int curCell = grid.WorldToGrid(pos);
            Vector2 curCenter = grid.GridToWorld(curCell);
            Vector2Int frontCell = curCell + dir;

            // Nearest diagonal square ahead (APK getOppSquare)
            Vector2Int diagA = curCell + new Vector2Int(dir.x == 0 ? 1 : dir.x, dir.y == 0 ? 1 : dir.y);
            Vector2Int diagB = curCell + new Vector2Int(dir.x == 0 ? -1 : dir.x, dir.y == 0 ? -1 : dir.y);
            Vector2Int oppCell = Vector2.Distance(pos, grid.GridToWorld(diagA)) < Vector2.Distance(pos, grid.GridToWorld(diagB)) ? diagA : diagB;

            bool frontWalkable = grid.IsWalkable(frontCell, false, _standingOnBombCell);
            bool oppWalkable = grid.IsWalkable(oppCell, false, _standingOnBombCell);

            // Case 1: Open lane ahead — advance directly and gently pull onto rail center
            if (frontWalkable && oppWalkable)
            {
                if (dir.x != 0)
                {
                    pos.x += dir.x * distance;
                    float offY = curCenter.y - pos.y;
                    if (Mathf.Abs(offY) > 0.001f)
                        pos.y += Mathf.Sign(offY) * Mathf.Min(Mathf.Abs(offY), distance * 0.85f);
                }
                else
                {
                    pos.y += dir.y * distance;
                    float offX = curCenter.x - pos.x;
                    if (Mathf.Abs(offX) > 0.001f)
                        pos.x += Mathf.Sign(offX) * Mathf.Min(Mathf.Abs(offX), distance * 0.85f);
                }
                return Vector2.Distance(startPos, pos);
            }

            // Case 2: Front cell is walkable, but player is off-rail (diagonal blocked) -> align to rail first, then advance with leftover distance!
            if (frontWalkable)
            {
                float rem = distance;
                if (dir.x != 0)
                {
                    float offY = curCenter.y - pos.y;
                    if (Mathf.Abs(offY) > 0.001f)
                    {
                        float stepY = Mathf.Min(Mathf.Abs(offY), rem);
                        pos.y += Mathf.Sign(offY) * stepY;
                        rem -= stepY;
                    }
                    if (rem > 0f) pos.x += dir.x * rem;
                }
                else
                {
                    float offX = curCenter.x - pos.x;
                    if (Mathf.Abs(offX) > 0.001f)
                    {
                        float stepX = Mathf.Min(Mathf.Abs(offX), rem);
                        pos.x += Mathf.Sign(offX) * stepX;
                        rem -= stepX;
                    }
                    if (rem > 0f) pos.y += dir.y * rem;
                }
                return Vector2.Distance(startPos, pos);
            }

            // Case 3: Front cell is blocked -> check authentic APK corner-slide into nearest open side lane
            Vector2Int sideA = curCell + (dir.x == 0 ? Vector2Int.right : Vector2Int.up);
            Vector2Int sideB = curCell + (dir.x == 0 ? Vector2Int.left : Vector2Int.down);
            Vector2 sideACenter = grid.GridToWorld(sideA);
            Vector2 sideBCenter = grid.GridToWorld(sideB);
            float distA = Vector2.Distance(pos, sideACenter);
            float distB = Vector2.Distance(pos, sideBCenter);

            Vector2Int nearSide = distA < distB ? sideA : sideB;
            Vector2 nearSideCenter = distA < distB ? sideACenter : sideBCenter;
            float distToNearSide = Mathf.Min(distA, distB);
            Vector2Int nextAfterSide = nearSide + dir;

            bool canCornerSlide = distToNearSide <= cornerAssistMaxDist
                && grid.IsWalkable(nearSide, false, _standingOnBombCell)
                && grid.IsWalkable(nextAfterSide, false, _standingOnBombCell);

            if (canCornerSlide)
            {
                float rem = distance;
                if (dir.x != 0)
                {
                    float offY = nearSideCenter.y - pos.y;
                    float stepY = Mathf.Min(Mathf.Abs(offY), rem);
                    pos.y += Mathf.Sign(offY) * stepY;
                    rem -= stepY;
                    if (rem > 0f) pos.x += dir.x * rem;
                }
                else
                {
                    float offX = nearSideCenter.x - pos.x;
                    float stepX = Mathf.Min(Mathf.Abs(offX), rem);
                    pos.x += Mathf.Sign(offX) * stepX;
                    rem -= stepX;
                    if (rem > 0f) pos.y += dir.y * rem;
                }
                return Vector2.Distance(startPos, pos);
            }

            // Blocked straight ahead: advance cleanly up to current tile center (never clip into wall/bomb)
            if (dir.x != 0)
            {
                float toCenter = curCenter.x - pos.x;
                if (toCenter * dir.x > 0.001f)
                    pos.x += dir.x * Mathf.Min(Mathf.Abs(toCenter), distance);
            }
            else
            {
                float toCenter = curCenter.y - pos.y;
                if (toCenter * dir.y > 0.001f)
                    pos.y += dir.y * Mathf.Min(Mathf.Abs(toCenter), distance);
            }
            return Vector2.Distance(startPos, pos);
        }

        public void TryPlaceBomb() => TryPlaceBombInternal();

        private bool TryPlaceBombInternal()
        {
            if (!_stats.IsAlive || _stats.IsJumping || _stats.IsFrozen || !GameManager.CanRunGameplay) return false;
            if (GridManager.Instance == null || BombManager.Instance == null) return false;

            Vector2Int cell = GridManager.Instance.WorldToGrid(_rb.position);
            // P10 Gloves: pressing Space while standing on own bomb throws it!
            if (_stats.CanThrowBomb)
            {
                var ownBomb = GridManager.Instance.GetBombAt(cell);
                if (ownBomb != null && ownBomb.Owner == _stats && ownBomb.ThrowInDirection(_facingDir, 2))
                {
                    _standingOnBombCell = null;
                    return true;
                }
            }
            if (BombManager.Instance.TryPlaceBomb(_stats, cell))
            {
                _standingOnBombCell = cell;
                return true;
            }
            return false;
        }

        public void TryActivateJumpSkill()
        {
            if (!GameManager.CanRunGameplay) return;
            if (heroSkill != null)
            {
                heroSkill.TryActivateSkill();
                return;
            }
            if (_skillCooldownRemaining <= 0f && ExecuteJumpSkill())
                _skillCooldownRemaining = _skillCooldownTotal;
        }

        public void TryActivatePetSkill()
        {
            petSkill?.TryActivateSkill();
        }

        public bool ExecuteDashSkill(int maxTiles, float duration)
        {
            if (_stats.IsJumping || !_stats.IsAlive || _stats.IsFrozen || !GameManager.CanRunGameplay) return false;
            var grid = GridManager.Instance;
            if (grid == null) return false;

            Vector2Int origin = grid.WorldToGrid(_rb.position);
            Vector2Int? targetCell = null;
            for (int step = 1; step <= maxTiles; step++)
            {
                Vector2Int c = origin + _facingDir * step;
                if (grid.IsInBounds(c) && grid.IsWalkable(c, ignoreBombs: false))
                    targetCell = c;
                else
                    break;
            }
            if (!targetCell.HasValue) return false;
            StartCoroutine(PerformDashRoutine(targetCell.Value, duration));
            return true;
        }

        private IEnumerator PerformDashRoutine(Vector2Int targetCell, float duration)
        {
            _stats.IsJumping = true;
            _rb.linearVelocity = Vector2.zero;
            AudioManager.Instance?.PlayJump();
            Vector2 startPos = _rb.position;
            Vector2 endPos = GridManager.Instance.GridToWorld(targetCell);
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                Vector2 p = Vector2.Lerp(startPos, endPos, t);
                _rb.position = p;
                transform.position = new Vector3(p.x, p.y, 0f);
                yield return null;
            }
            _rb.position = endPos;
            transform.position = new Vector3(endPos.x, endPos.y, 0f);
            _stats.IsJumping = false;
        }

        public bool ExecuteJumpSkill()
        {
            if (_stats.IsJumping || !_stats.IsAlive || _stats.IsFrozen || !GameManager.CanRunGameplay) return false;
            var grid = GridManager.Instance;
            if (grid == null) return false;

            Vector2Int origin = grid.WorldToGrid(_rb.position);
            Vector2Int? landingCell = null;

            for (int dist = maxJumpDistance; dist >= 1; dist--)
            {
                Vector2Int candidate = origin + _facingDir * dist;
                if (grid.IsInBounds(candidate) && grid.IsWalkable(candidate, ignoreBombs: false))
                {
                    landingCell = candidate;
                    break;
                }
            }

            if (!landingCell.HasValue) return false;

            StartCoroutine(PerformJumpRoutine(landingCell.Value));
            if (petSkill != null && petSkill.petFollower != null)
                petSkill.petFollower.TriggerDelayedJump(grid.GridToWorld(landingCell.Value), jumpDuration, jumpArcHeight);
            return true;
        }

        private IEnumerator PerformJumpRoutine(Vector2Int targetCell)
        {
            _stats.IsJumping = true;
            _standingOnBombCell = null;
            _rb.linearVelocity = Vector2.zero;
            if (_col != null) _col.enabled = false;
            AudioManager.Instance?.PlayJump();

            Vector2 startPos = _rb.position;
            Vector2 endPos = GridManager.Instance.GridToWorld(targetCell);

            float elapsed = 0f;
            while (elapsed < jumpDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / jumpDuration);
                Vector2 groundPos = Vector2.Lerp(startPos, endPos, t);
                _rb.position = groundPos;
                transform.position = new Vector3(groundPos.x, groundPos.y, 0f);

                if (spineAnimator != null) spineAnimator.SetJumpState(true, t, jumpArcHeight);
                else if (rigAnimator != null) rigAnimator.SetJumpState(true, t, jumpArcHeight);
                else if (visualAnimator != null) visualAnimator.SetJumpState(true, t, jumpArcHeight);

                yield return null;
            }

            _rb.position = endPos;
            transform.position = new Vector3(endPos.x, endPos.y, 0f);

            if (spineAnimator != null)
            {
                spineAnimator.SetJumpState(false, 0f, jumpArcHeight);
                spineAnimator.TriggerLandingSquash();
            }
            else if (rigAnimator != null)
            {
                rigAnimator.SetJumpState(false, 0f, jumpArcHeight);
                rigAnimator.TriggerLandingSquash();
            }
            else if (visualAnimator != null)
            {
                visualAnimator.SetJumpState(false, 0f, jumpArcHeight);
            }

            if (_col != null) _col.enabled = true;
            _stats.IsJumping = false;
        }
    }
}
