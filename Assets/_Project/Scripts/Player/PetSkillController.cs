using System;
using System.Collections.Generic;
using BoomBa.Bomb;
using BoomBa.Core;
using BoomBa.Data;
using BoomBa.Grid;
using BoomBa.UI;
using Spine.Unity;
using UnityEngine;

namespace BoomBa.Player
{
    public class PetSkillController : MonoBehaviour
    {
        [Header("Catalog (6 Starter Pets)")]
        public PetData[] petCatalog;
        public PetFollower petFollower;
        public int activePetId = 1;

        [Header("Pet Skill VFX")]
        public SkeletonDataAsset penguinVfx;
        public SkeletonDataAsset turtleVfx;
        public SkeletonDataAsset chickenVfx;
        public SkeletonDataAsset eggVfx;
        public SkeletonDataAsset pandaVfx;
        public SkeletonDataAsset pandaPopVfx;
        public SkeletonDataAsset bananaVfx;
        public SkeletonDataAsset freezeVfx;

        [Header("Evolution Catalog & Authentic Pet VFX (PET_VFX_EVO_01)")]
        public FullEquipRosterCatalog rosterCatalog;
        public SkeletonDataAsset vfxFirePet8;          // spine/effect/fire (Attack/Idle)
        public SkeletonDataAsset vfxBuffaloFeetAura;   // spine/effect/pet_trau/feetaura (Active)
        public SkeletonDataAsset vfxBuffaloHit;        // spine/effect/pet_trau/hit (Hit)
        public SkeletonDataAsset vfxDragonRefresh;     // spine/effect/pet_pikalong/refreshobs (Attack)
        public SkeletonDataAsset vfxUnicornAura;       // spine/effect/unicorn_aura (Idle)
        public SkeletonDataAsset vfxInvisible;         // spine/effect/invisible (Idle_Down)

        private UnitStats _ownerStats;
        private PetData _currentPet;
        private float _cooldownRemaining;
        private float _cooldownTotal = 30f;

        public PetData CurrentPet => _currentPet;
        public float CooldownRemaining => _cooldownRemaining;
        public void ResetCooldown() => _cooldownRemaining = 0f;

        public const float BuffaloSlowDuration = 2.0f;
        public const int BuffaloSlowRadius = 3;

        public static float GetBuffaloSlowFactor(int petStar)
        {
            int s = Mathf.Clamp(petStar, 1, 5);
            return s switch
            {
                >= 4 => 0.50f,
                3 => 0.60f,
                2 => 0.65f,
                _ => 0.70f
            };
        }

        public static bool IsWithinBuffaloSlowRange(int manhattanDistance)
        {
            return manhattanDistance >= 0 && manhattanDistance <= BuffaloSlowRadius;
        }

        public static string ResolvePetSkillSfxName(int petId)
        {
            return petId switch
            {
                3 => "shield",
                4 => "heal",
                5 => "jump",
                6 => "bomb_invisible",
                7 => "anti_radar",
                8 => "steal_shield",
                9 => "popsicle_breaker",
                10 => "radar",
                11 => "jump_bomb",
                _ => string.Empty
            };
        }
        public float CooldownTotal => _cooldownTotal;
        public bool IsReady => _cooldownRemaining <= 0f && _ownerStats != null && _ownerStats.IsAlive && !_ownerStats.IsFrozen;

        public event Action<PetData> OnPetChanged;

        private void Awake()
        {
            _ownerStats = GetComponent<UnitStats>();
            if (petFollower == null)
                petFollower = FindFirstObjectByType<PetFollower>();
        }

        private void Start()
        {
            if (GameSessionConfig.UseSessionInBattle)
                activePetId = GameSessionConfig.SelectedPetId;
            SwitchPetById(activePetId, showToast: false);
        }

        private void Update()
        {
            if (_cooldownRemaining > 0f)
                _cooldownRemaining = Mathf.Max(0f, _cooldownRemaining - Time.deltaTime);
        }

        public bool SwitchPetById(int petId, bool showToast = true)
        {
            if (petId <= 0)
            {
                activePetId = 0;
                _currentPet = null;
                _cooldownRemaining = 0f;
                _cooldownTotal = 30f;
                if (petFollower == null)
                    petFollower = FindFirstObjectByType<PetFollower>();
                if (petFollower != null)
                    petFollower.ApplyPetData(null, null, 0);
                OnPetChanged?.Invoke(null);
                return true;
            }
            if (petCatalog == null || petCatalog.Length == 0) return false;
            PetData found = null;
            for (int i = 0; i < petCatalog.Length; i++)
            {
                if (petCatalog[i] != null && petCatalog[i].id == petId)
                {
                    found = petCatalog[i];
                    break;
                }
            }
            if (found == null) return false;

            activePetId = found.id;
            _currentPet = found;
            _cooldownTotal = Mathf.Max(1f, found.skillCooldown);
            _cooldownRemaining = 0f;

            if (petFollower == null)
                petFollower = FindFirstObjectByType<PetFollower>();
            if (petFollower != null)
            {
                int petLv = (_ownerStats != null && _ownerStats.isPlayer) ? PlayerEconomy.GetPetLevel(found.id) : 1;
                int visualId = PetFollower.ResolveActivePetVisualId(found.id, petLv);
                SkeletonDataAsset evoSkel = (visualId != found.id && rosterCatalog != null)
                    ? rosterCatalog.GetPetSkeleton(visualId)
                    : null;
                petFollower.ApplyPetData(found, evoSkel, visualId);
            }

            if (showToast)
                FloatingText.Spawn(transform.position, $"Pet: {found.petName} ({found.skillName1})", Color.cyan);

            OnPetChanged?.Invoke(found);
            return true;
        }

        public bool TryActivateSkill()
        {
            if (_currentPet == null || _currentPet.id <= 0
                || (_ownerStats != null && _ownerStats.isPlayer && GameSessionConfig.SelectedPetId == 0))
                return false;
            if (_ownerStats != null && (_ownerStats.isZombie || (GameSessionConfig.SelectedMode == 3 && _ownerStats.teamId != 0))) return false;
            if (!IsReady) return false;
            if (!GameManager.CanRunGameplay) return false;

            Vector3 petPos = petFollower != null ? petFollower.transform.position : transform.position;
            int petLv = _ownerStats.isPlayer ? PlayerEconomy.GetPetLevel(_currentPet.id) : 1;
            int petAtk = _currentPet.GetTotalAtk(petLv);

            switch (_currentPet.id)
            {
                case 1: // Cánh cụt — Tinh mắt (Radar + Max Range 30s, CD 30s)
                    _ownerStats.ApplyRadarMaxRange(30f);
                    for (int i = 0; i < UnitStats.AllUnits.Count; i++)
                    {
                        UnitStats teammate = UnitStats.AllUnits[i];
                        if (teammate != null && teammate != _ownerStats && teammate.IsAlive && teammate.teamId == _ownerStats.teamId)
                            teammate.ApplyRadarOnly(30f);
                    }
                    AudioManager.Instance?.PlayRadar();
                    FloatingText.Spawn(transform.position, "TINH MẮT (MAX LỬA)!", Color.cyan);
                    SpineCharacterController.SpawnSpineVfx(penguinVfx, petPos, "Active", null, 1f, 1.5f);
                    StartCooldown(30f);
                    return true;

                case 2: // Rùa Ú Nu — Check Hàng (Max Bombs 10s, CD 30s)
                    _ownerStats.ApplyTempMaxBombs(10f);
                    for (int i = 0; i < UnitStats.AllUnits.Count; i++)
                    {
                        UnitStats teammate = UnitStats.AllUnits[i];
                        if (teammate != null && teammate.IsAlive && teammate.teamId == _ownerStats.teamId)
                            teammate.ApplyRevealStealth(10f);
                    }
                    AudioManager.Instance?.PlayPowerUp();
                    FloatingText.Spawn(transform.position, "CHECK HÀNG (MAX BOM)!", Color.green);
                    SpineCharacterController.SpawnSpineVfx(turtleVfx, petPos, "Active", null, 1f, 1.5f);
                    StartCooldown(30f);
                    return true;

                case 3: // Mái Mơ — Mưa trứng (10 quả trứng quanh sân, 30% ATK cap 30% HP, CD 40s)
                    AudioManager.Instance?.PlayPowerUp();
                    FloatingText.Spawn(transform.position, "MƯA TRỨNG!", Color.yellow);
                    SpineCharacterController.SpawnSpineVfx(chickenVfx, petPos, "Active", null, 1f, 1.2f);
                    var grid = GridManager.Instance;
                    if (grid != null)
                    {
                        for (int k = 0; k < 10; k++)
                        {
                            Vector2Int rc = new Vector2Int(UnityEngine.Random.Range(1, grid.width - 1), UnityEngine.Random.Range(1, grid.height - 1));
                            Vector3 wp = grid.GridToWorld(rc);
                            SpineCharacterController.SpawnSpineVfx(eggVfx, wp, "Active", null, 0.85f, 1.0f);
                            DamageEnemiesAtCell(rc, petAtk, 0.30f, 0.30f);
                        }
                    }
                    StartCooldown(40f);
                    return true;

                case 4: // Gấu Tồ — Bomb hóa lá (APK pet.txt: phạm vi 2 ô, hấp thụ 20% sát thương từ mỗi bom thành máu, CD 30s)
                    AudioManager.Instance?.PlayHeal();
                    FloatingText.Spawn(transform.position, "BOMB HÓA LÁ!", Color.green);
                    SpineCharacterController.SpawnSpineVfx(pandaVfx, petPos, "Active", null, 1f, 1.2f);
                    var allBombs = FindObjectsByType<Bomb.Bomb>(FindObjectsSortMode.None);
                    var g4 = GridManager.Instance;
                    Vector2Int origin4 = g4 != null ? g4.WorldToGrid(transform.position) : Vector2Int.zero;
                    int totalAbsorbedHeal = 0;
                    for (int i = 0; i < allBombs.Length; i++)
                    {
                        var b = allBombs[i];
                        if (b == null) continue;
                        bool inRange = g4 != null
                            ? (Mathf.Max(Mathf.Abs(b.Cell.x - origin4.x), Mathf.Abs(b.Cell.y - origin4.y)) <= 2)
                            : (Vector2.Distance(transform.position, b.transform.position) <= 2.1f);
                        if (inRange)
                        {
                            int bombDmg = (b.Owner != null && b.Owner.AttackPower > 0) ? b.Owner.AttackPower : _ownerStats.AttackPower;
                            totalAbsorbedHeal += Mathf.Max(1, Mathf.RoundToInt(bombDmg * 0.20f));
                            SpineCharacterController.SpawnSpineVfx(pandaPopVfx, b.transform.position, "Active", null, 0.9f, 0.8f);
                            b.DisarmWithoutExploding();
                        }
                    }
                    if (totalAbsorbedHeal > 0) _ownerStats.Heal(totalAbsorbedHeal);
                    StartExactCooldown(30f);
                    return true;

                case 5: // Khỉ Khờ — Chuối như ý (Skill_* + đập 3 ô phía trước, 40% ATK cap 40% HP, CD 40s)
                    AudioManager.Instance?.PlayExplosion();
                    FloatingText.Spawn(transform.position, "CHUỐI NHƯ Ý!", Color.yellow);
                    if (petFollower != null) petFollower.PlayPetSkillAnim();
                    var g5 = GridManager.Instance;
                    if (g5 != null)
                    {
                        Vector2Int origin = g5.WorldToGrid(transform.position);
                        Vector2Int dir = GetFacingVector();
                        for (int s = 1; s <= 3; s++)
                        {
                            Vector2Int c = origin + dir * s;
                            if (!g5.IsInBounds(c)) break;
                            SpineCharacterController.SpawnSpineVfx(bananaVfx, g5.GridToWorld(c), "Hit", null, 0.9f, 0.9f);
                            DamageEnemiesAtCell(c, petAtk, 0.40f, 0.40f);
                        }
                    }
                    StartCooldown(40f);
                    return true;

                case 6: // Ngựa Bảnh — Đứng Hình (APK pet.txt: kích hoạt 2s, bất động địch 2s, phạm vi 4 ô, CD 40s)
                    AudioManager.Instance?.PlayAmulet();
                    FloatingText.Spawn(transform.position, "ĐỨNG HÌNH (2s)!", Color.cyan);
                    if (vfxUnicornAura != null)
                        SpineCharacterController.SpawnSpineVfx(vfxUnicornAura, petPos, "Idle", transform, 0.9f, 2.0f);
                    StartCoroutine(Pet6FreezeRoutine(2.0f, 4, 2.0f));
                    StartExactCooldown(40f);
                    return true;

                case 7: // Trâu Chọi — Trâu húc (APK pet.txt: kích hoạt 2s, nổ 3 ô, 40% ATK cap 40% HP + giảm tốc, CD 35s)
                    AudioManager.Instance?.PlayAlert();
                    FloatingText.Spawn(transform.position, "TRÂU HÚC (2s)!", new Color(1f, 0.5f, 0.2f, 1f));
                    if (vfxBuffaloFeetAura != null)
                        SpineCharacterController.SpawnSpineVfx(vfxBuffaloFeetAura, transform.position, "Active", transform, 0.9f, 2.0f);
                    StartCoroutine(Pet7ChargeRoutine(2.0f, 3, petAtk));
                    StartExactCooldown(35f);
                    return true;

                case 8: // Lân Lửa — Xả Linh Tinh (CD 30s, rải lửa mặt đất 10s, 20% ATK cap 20% HP, miễn team mình)
                    AudioManager.Instance?.PlayExplosion();
                    FloatingText.Spawn(transform.position, "XẢ LINH TINH 10s!", new Color(1f, 0.35f, 0.1f, 1f));
                    StartCoroutine(FireTrailRoutine(10f, petAtk));
                    StartExactCooldown(30f);
                    return true;

                case 9: // Tinh Linh — Tàng hình (CD 20s, CẢ ĐỘI tàng hình + max tốc 8s)
                    AudioManager.Instance?.PlayBombInvisible();
                    AudioManager.Instance?.PlayPowerUp();
                    FloatingText.Spawn(transform.position, "TÀNG HÌNH CẢ ĐỘI!", Color.cyan);
                    for (int i = 0; i < UnitStats.AllUnits.Count; i++)
                    {
                        var u = UnitStats.AllUnits[i];
                        if (u != null && u.IsAlive && u.teamId == _ownerStats.teamId)
                        {
                            u.ApplyInvisibilityMaxSpeed(8f);
                            if (vfxInvisible != null)
                                SpineCharacterController.SpawnSpineVfx(vfxInvisible, u.transform.position, "Idle_Down", u.transform, 0.95f, 1.4f);
                        }
                    }
                    StartExactCooldown(20f);
                    return true;

                case 10: // Heo Hớn — Rải bomb (APK pet.txt: ném 5 quả bom + số bom đang có về trước, CD 45s)
                    AudioManager.Instance?.PlayDropBomb();
                    int totalBombs = 5 + Mathf.Max(0, _ownerStats.MaxBombs);
                    FloatingText.Spawn(transform.position, $"RẢI {totalBombs} BOMB!", Color.yellow);
                    if (GridManager.Instance != null && BombManager.Instance != null)
                    {
                        Vector2Int orig = GridManager.Instance.WorldToGrid(transform.position);
                        Vector2Int dir = GetFacingVector();
                        int placedCount = 0;
                        for (int s = 1; s <= totalBombs; s++)
                        {
                            Vector2Int c = orig + dir * s;
                            if (!GridManager.Instance.IsInBounds(c)) break;
                            if (GridManager.Instance.IsWalkable(c, false))
                            {
                                if (BombManager.Instance.TryPlaceBonusBomb(_ownerStats, c))
                                    placedCount++;
                            }
                        }
                        if (placedCount == 0 && GridManager.Instance.IsWalkable(orig, false))
                            BombManager.Instance.TryPlaceBonusBomb(_ownerStats, orig);
                    }
                    StartExactCooldown(45f);
                    return true;

                case 11: // Rồng HP — Thần tốc (CD 30s, CẢ ĐỘI hồi 100% CD kỹ năng Hero)
                    AudioManager.Instance?.PlayPowerUp();
                    FloatingText.Spawn(transform.position, "THẦN TỐC (RESET CD ĐỘI)!", Color.green);
                    for (int i = 0; i < UnitStats.AllUnits.Count; i++)
                    {
                        var u = UnitStats.AllUnits[i];
                        if (u != null && u.IsAlive && u.teamId == _ownerStats.teamId)
                        {
                            var hs = u.GetComponent<HeroSkillController>();
                            if (hs != null) hs.ResetCooldown();
                            if (vfxDragonRefresh != null)
                                SpineCharacterController.SpawnSpineVfx(vfxDragonRefresh, u.transform.position, "Attack", u.transform, 0.95f, 1.2f);
                        }
                    }
                    StartExactCooldown(30f);
                    return true;

                default:
                    return false;
            }
        }

        private Vector2Int GetFacingVector()
        {
            var sc = GetComponent<SpineCharacterController>();
            if (sc == null) return Vector2Int.down;
            switch (sc.Facing)
            {
                case SpineFacingDir.Up: return Vector2Int.up;
                case SpineFacingDir.Left: return Vector2Int.left;
                case SpineFacingDir.Right: return Vector2Int.right;
                default: return Vector2Int.down;
            }
        }

        private void DamageEnemiesAtCell(Vector2Int cell, int baseAtk, float atkRatio, float hpCapRatio)
        {
            var grid = GridManager.Instance;
            if (grid == null) return;
            for (int i = UnitStats.AllUnits.Count - 1; i >= 0; i--)
            {
                UnitStats u = UnitStats.AllUnits[i];
                if (u == null || u == _ownerStats || !u.IsAlive || u.teamId == _ownerStats.teamId) continue;
                if (grid.WorldToGrid(u.transform.position) == cell)
                {
                    int raw = Mathf.RoundToInt(baseAtk * atkRatio);
                    int cap = Mathf.Max(1, Mathf.RoundToInt(u.MaxHp * hpCapRatio));
                    u.TakeDamage(Mathf.Clamp(raw, 1, cap));
                }
            }
            for (int i = BoomBa.Monster.MonsterController.AllMonsters.Count - 1; i >= 0; i--)
            {
                var m = BoomBa.Monster.MonsterController.AllMonsters[i];
                if (m == null || !m.IsAlive) continue;
                if (grid.WorldToGrid(m.transform.position) == cell)
                {
                    int raw = Mathf.RoundToInt(baseAtk * atkRatio);
                    int cap = Mathf.Max(1, Mathf.RoundToInt(m.maxHp * hpCapRatio));
                    m.TakeDamage(Mathf.Clamp(raw, 1, cap));
                }
            }
        }

        private System.Collections.IEnumerator Pet6FreezeRoutine(float activationDelay, int tileRadius, float freezeDuration)
        {
            if (activationDelay > 0f) yield return new WaitForSeconds(activationDelay);
            if (_ownerStats == null || !_ownerStats.IsAlive) yield break;
            if (GameManager.Instance != null && GameManager.Instance.State != MatchState.Playing) yield break;

            var grid = GridManager.Instance;
            Vector2Int origin = grid != null ? grid.WorldToGrid(transform.position) : Vector2Int.zero;

            for (int i = UnitStats.AllUnits.Count - 1; i >= 0; i--)
            {
                UnitStats u = UnitStats.AllUnits[i];
                if (u == null || u == _ownerStats || !u.IsAlive || u.teamId == _ownerStats.teamId) continue;
                bool inRange = grid != null
                    ? (Mathf.Max(Mathf.Abs(grid.WorldToGrid(u.transform.position).x - origin.x), Mathf.Abs(grid.WorldToGrid(u.transform.position).y - origin.y)) <= tileRadius)
                    : (Vector2.Distance(transform.position, u.transform.position) <= tileRadius + 0.5f);
                if (inRange)
                {
                    u.ApplyFreeze(freezeDuration);
                    SpineCharacterController.SpawnSpineVfx(freezeVfx, u.transform.position, "Idle", u.transform, 1f, freezeDuration);
                }
            }
            for (int i = BoomBa.Monster.MonsterController.AllMonsters.Count - 1; i >= 0; i--)
            {
                var m = BoomBa.Monster.MonsterController.AllMonsters[i];
                if (m == null || !m.IsAlive) continue;
                bool inRange = grid != null
                    ? (Mathf.Max(Mathf.Abs(grid.WorldToGrid(m.transform.position).x - origin.x), Mathf.Abs(grid.WorldToGrid(m.transform.position).y - origin.y)) <= tileRadius)
                    : (Vector2.Distance(transform.position, m.transform.position) <= tileRadius + 0.5f);
                if (inRange)
                {
                    m.ApplyFreeze(freezeDuration);
                    SpineCharacterController.SpawnSpineVfx(freezeVfx, m.transform.position, "Idle", m.transform, 1f, freezeDuration);
                }
            }
        }

        private System.Collections.IEnumerator Pet7ChargeRoutine(float activationDelay, int tileRadius, int petAtk)
        {
            if (activationDelay > 0f) yield return new WaitForSeconds(activationDelay);
            if (_ownerStats == null || !_ownerStats.IsAlive) yield break;
            if (GameManager.Instance != null && GameManager.Instance.State != MatchState.Playing) yield break;

            AudioManager.Instance?.PlayExplosion();
            var grid = GridManager.Instance;
            Vector2Int origin = grid != null ? grid.WorldToGrid(transform.position) : Vector2Int.zero;

            int petStar = _currentPet != null ? BoomBa.UI.EquipPanelController.GetPetStar(_currentPet.id) : 1;
            float slowFactor = GetBuffaloSlowFactor(petStar);
            float slowDur = BuffaloSlowDuration;

            for (int i = UnitStats.AllUnits.Count - 1; i >= 0; i--)
            {
                UnitStats u = UnitStats.AllUnits[i];
                if (u == null || u == _ownerStats || !u.IsAlive || u.teamId == _ownerStats.teamId) continue;
                int dist = grid != null
                    ? Mathf.Max(Mathf.Abs(grid.WorldToGrid(u.transform.position).x - origin.x), Mathf.Abs(grid.WorldToGrid(u.transform.position).y - origin.y))
                    : Mathf.RoundToInt(Vector2.Distance(transform.position, u.transform.position));
                if (IsWithinBuffaloSlowRange(dist))
                {
                    int raw = Mathf.RoundToInt(petAtk * 0.40f);
                    int cap = Mathf.Max(1, Mathf.RoundToInt(u.MaxHp * 0.40f));
                    u.TakeDamage(Mathf.Clamp(raw, 1, cap));
                    u.ApplySlow(slowFactor, slowDur);
                    if (vfxBuffaloHit != null)
                        SpineCharacterController.SpawnSpineVfx(vfxBuffaloHit, u.transform.position, "Hit", null, 0.85f, 0.9f);
                }
            }
            for (int i = BoomBa.Monster.MonsterController.AllMonsters.Count - 1; i >= 0; i--)
            {
                var m = BoomBa.Monster.MonsterController.AllMonsters[i];
                if (m == null || !m.IsAlive) continue;
                int dist = grid != null
                    ? Mathf.Max(Mathf.Abs(grid.WorldToGrid(m.transform.position).x - origin.x), Mathf.Abs(grid.WorldToGrid(m.transform.position).y - origin.y))
                    : Mathf.RoundToInt(Vector2.Distance(transform.position, m.transform.position));
                if (IsWithinBuffaloSlowRange(dist))
                {
                    int raw = Mathf.RoundToInt(petAtk * 0.40f);
                    int cap = Mathf.Max(1, Mathf.RoundToInt(m.maxHp * 0.40f));
                    m.TakeDamage(Mathf.Clamp(raw, 1, cap));
                    m.ApplySlow(slowFactor, slowDur);
                    if (vfxBuffaloHit != null)
                        SpineCharacterController.SpawnSpineVfx(vfxBuffaloHit, m.transform.position, "Hit", null, 0.85f, 0.9f);
                }
            }
        }

        private System.Collections.IEnumerator FireTrailRoutine(float duration, int petAtk)
        {
            float elapsed = 0f;
            const float interval = 0.65f;
            while (elapsed < duration && _ownerStats != null && _ownerStats.IsAlive)
            {
                if (GameManager.Instance != null && GameManager.Instance.State != MatchState.Playing)
                    yield break;

                var grid = GridManager.Instance;
                if (grid != null)
                {
                    Vector2Int cell = grid.WorldToGrid(transform.position);
                    SpawnFireTrailPatch(cell, grid.GridToWorld(cell), petAtk, 10f);
                    DamageEnemiesAtCell(cell, petAtk, 0.20f, 0.20f);
                }
                yield return new WaitForSeconds(interval);
                elapsed += interval;
            }
        }

        private void SpawnFireTrailPatch(Vector2Int cell, Vector3 worldPos, int petAtk, float life)
        {
            if (FireTrailPatch.TryResetExisting(cell, life))
                return;

            var go = new GameObject($"LanLua_Fire_{cell.x}_{cell.y}");
            go.transform.position = worldPos;
            var patch = go.AddComponent<FireTrailPatch>();
            patch.Initialize(_ownerStats, cell, petAtk, life, vfxFirePet8);
        }

        private void StartCooldown(float fallbackCd)
        {
            _cooldownTotal = (_currentPet != null && _currentPet.skillCooldown > 0f) ? _currentPet.skillCooldown : fallbackCd;
            _cooldownRemaining = _cooldownTotal;
        }

        private void StartExactCooldown(float exactCd)
        {
            _cooldownTotal = Mathf.Max(1f, exactCd);
            _cooldownRemaining = _cooldownTotal;
        }
    }

    public class FireTrailPatch : MonoBehaviour
    {
        private static readonly Dictionary<Vector2Int, FireTrailPatch> _activePatches = new Dictionary<Vector2Int, FireTrailPatch>();
        private UnitStats _owner;
        private Vector2Int _cell;
        private int _petAtk;
        private float _remaining;
        private float _tickTimer;
        private static Sprite _fireSprite;

        public static bool TryResetExisting(Vector2Int cell, float duration)
        {
            if (!_activePatches.TryGetValue(cell, out var patch))
                return false;
            if (patch == null)
            {
                _activePatches.Remove(cell);
                return false;
            }

            patch.ResetDuration(duration);
            return true;
        }

        public void Initialize(UnitStats owner, Vector2Int cell, int petAtk, float duration, SkeletonDataAsset fireVfx = null)
        {
            _activePatches[cell] = this;
            _owner = owner;
            _cell = cell;
            _petAtk = petAtk;
            _remaining = duration;
            _tickTimer = 0.5f;

            if (fireVfx != null)
            {
                var vfxGo = new GameObject("SpineFire");
                vfxGo.transform.SetParent(transform, false);
                vfxGo.transform.localPosition = Vector3.zero;
                vfxGo.transform.localScale = Vector3.one * 0.85f;
                var sk = vfxGo.AddComponent<SkeletonAnimation>();
                sk.skeletonDataAsset = fireVfx;
                sk.pmaVertexColors = false;
                sk.Initialize(false);
                if (sk.state != null && sk.skeleton != null)
                {
                    var anim = sk.skeleton.Data.FindAnimation("Attack") ?? sk.skeleton.Data.FindAnimation("Idle");
                    if (anim != null) sk.state.SetAnimation(0, anim, true);
                }
                var mr = vfxGo.GetComponent<MeshRenderer>();
                if (mr != null)
                {
                    mr.sortingLayerName = "Ground";
                    mr.sortingOrder = 5;
                }
            }
            else
            {
                var sr = gameObject.AddComponent<SpriteRenderer>();
                sr.sprite = GetOrCreateFireSprite();
                sr.color = Color.white;
                sr.sortingLayerName = "Ground";
                sr.sortingOrder = 5;
                transform.localScale = new Vector3(0.88f, 0.88f, 1f);
            }
        }

        public void ResetDuration(float duration)
        {
            _remaining = duration;
        }

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.State != MatchState.Playing)
            {
                Destroy(gameObject);
                return;
            }

            _remaining -= Time.deltaTime;
            if (_remaining <= 0f) { Destroy(gameObject); return; }

            float s = 0.85f + 0.12f * Mathf.Sin(Time.time * 12f + _cell.x * 1.7f + _cell.y * 2.3f);
            transform.localScale = new Vector3(s, s, 1f);

            _tickTimer -= Time.deltaTime;
            if (_tickTimer > 0f) return;
            _tickTimer = 0.65f;

            var grid = GridManager.Instance;
            if (grid == null) return;
            int ownerTeam = _owner != null ? _owner.teamId : 0;

            for (int i = UnitStats.AllUnits.Count - 1; i >= 0; i--)
            {
                var u = UnitStats.AllUnits[i];
                if (u == null || !u.IsAlive || u.teamId == ownerTeam) continue;
                if (grid.WorldToGrid(u.transform.position) == _cell)
                {
                    int raw = Mathf.RoundToInt(_petAtk * 0.20f);
                    int cap = Mathf.Max(1, Mathf.RoundToInt(u.MaxHp * 0.20f));
                    u.TakeDamage(Mathf.Clamp(raw, 1, cap));
                }
            }
            for (int i = BoomBa.Monster.MonsterController.AllMonsters.Count - 1; i >= 0; i--)
            {
                var m = BoomBa.Monster.MonsterController.AllMonsters[i];
                if (m == null || !m.IsAlive) continue;
                if (grid.WorldToGrid(m.transform.position) == _cell)
                {
                    int raw = Mathf.RoundToInt(_petAtk * 0.20f);
                    int cap = Mathf.Max(1, Mathf.RoundToInt(m.maxHp * 0.20f));
                    m.TakeDamage(Mathf.Clamp(raw, 1, cap));
                }
            }
        }

        private void OnDestroy()
        {
            if (_activePatches.TryGetValue(_cell, out var patch) && patch == this)
                _activePatches.Remove(_cell);
        }

        private static Sprite GetOrCreateFireSprite()
        {
            if (_fireSprite != null) return _fireSprite;
            const int size = 48;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            float c = (size - 1) * 0.5f;
            float maxR = size * 0.49f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float r = Vector2.Distance(new Vector2(x, y), new Vector2(c, c)) / maxR;
                    if (r <= 0.35f)
                    {
                        float t = r / 0.35f;
                        Color col = Color.Lerp(new Color(1f, 0.96f, 0.52f, 0.90f), new Color(1f, 0.62f, 0.14f, 0.80f), t);
                        tex.SetPixel(x, y, col);
                    }
                    else if (r <= 0.72f)
                    {
                        float t = (r - 0.35f) / 0.37f;
                        Color col = Color.Lerp(new Color(1f, 0.62f, 0.14f, 0.75f), new Color(0.95f, 0.25f, 0.05f, 0.45f), t);
                        tex.SetPixel(x, y, col);
                    }
                    else if (r <= 1.0f)
                    {
                        float t = (r - 0.72f) / 0.28f;
                        Color col = new Color(0.90f, 0.18f, 0.02f, Mathf.Lerp(0.42f, 0f, t));
                        tex.SetPixel(x, y, col);
                    }
                    else
                    {
                        tex.SetPixel(x, y, Color.clear);
                    }
                }
            }
            tex.Apply();
            _fireSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
            return _fireSprite;
        }
    }
}
