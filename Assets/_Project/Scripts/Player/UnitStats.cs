using System;
using System.Collections.Generic;
using BoomBa.Core;
using BoomBa.Data;
using BoomBa.UI;
using UnityEngine;

namespace BoomBa.Player
{
    public class UnitStats : MonoBehaviour
    {
        public static readonly List<UnitStats> AllUnits = new List<UnitStats>();

        [Header("Data")]
        public CharacterData characterData;
        public BombData equippedBomb;
        public int heroDbId = 1;
        public int heroLevel = 1;
        public bool isPlayer = true;
        public int teamId = 0; // 0 = Player Team, 1 = Enemy Team

        [Header("Visual References")]
        public SpineCharacterController spineAnimator;
        public SpriteRenderer visualRenderer;
        public SpriteRenderer[] rigRenderers;
        public YSortRenderer ySortRenderer;

        [Header("Runtime Stats")]
        public int MaxHp { get; private set; }
        public int CurrentHp { get; private set; }
        public int BaseAttackPower { get; private set; }
        public int AttackPower => Mathf.Max(1, Mathf.RoundToInt(BaseAttackPower * DamageMultiplier));
        public int MaxBombs { get; private set; }
        public int BombRange { get; private set; }
        public float MoveSpeed { get; private set; }
        public bool IsAlive => CurrentHp > 0;

        // Caps from character.txt
        public int MaxBombsCap { get; private set; } = 8;
        public int MaxRangeCap { get; private set; } = 7;
        public float MaxSpeedUnits { get; private set; } = 7.1f;

        public void ApplyLevelModeOverride(int baseHp, int baseBombs, int baseRange)
        {
            MaxHp = Mathf.Max(1, baseHp);
            CurrentHp = MaxHp;
            MaxBombs = Mathf.Clamp(baseBombs, 1, MaxBombsCap);
            BombRange = Mathf.Clamp(baseRange, 1, MaxRangeCap);
            OnStatsChanged?.Invoke(this);
        }

        [Header("Buffs & Statuses (P04)")]
        public bool isShielded;
        [Range(0f, 0.99f)] public float ShieldReduction = 0f; // Trẩu Tre skill = 0.95f
        public float DamageMultiplier = 1f;                   // Mốc Xoăn skill = 1.5f
        public bool IsChaotic;                                // Tiên cá skill = invert controls
        public bool IsAutoBomb;                               // Tiên cá / Bẫy tiên cá = auto place bombs
        public bool IsFrozen;                                 // Ngựa Bảnh skill = freeze movement
        public bool HasRadar;                                 // Cánh cụt skill = reveal traps & max range
        public bool IsInvisible;                              // Tinh Linh (Pet9) = stealth + max speed
        public bool CanSeeInvisible { get; private set; }     // ORIG_02: Thấu kính (item 43)
        public float SpeedMultiplier { get; private set; } = 1f; // Trâu Chọi (Pet7) / Caltrops = slow
        public bool CanPushBomb;                              // Item_9_PushBomb (P10)
        public bool CanThrowBomb;                             // Item_5_Gloves (P10)
        public bool IsSuperman;                               // Item_13_Superman (P10)
        public bool isZombie;                                 // P12 Zombie Survival (RoomModel.ZOMBIE = 10)

        [Header("Defense & Rescue (P05)")]
        public bool enableRescueState = true;
        public float rescueCountdown = 5.0f;
        public float invulnerableDuration = 0.6f;
        public float hitFlashDuration = 0.5f;

        public bool IsBurning { get; private set; }
        public float BurningTimer { get; private set; }
        public bool HasUsedRevival { get; private set; }
        public bool IsActiveInMatch => IsAlive || IsBurning;

        private bool _isJumping;
        public bool IsJumping
        {
            get => _isJumping;
            set
            {
                _isJumping = value;
                if (ySortRenderer != null)
                {
                    ySortRenderer.useOverrideOrder = value;
                    ySortRenderer.overrideOrder = 5000;
                }
            }
        }

        private float _invulnTimer;
        private float _hitFlashTimer;
        private float _chaoticTimer;
        private float _autoBombTimer;
        private float _frozenTimer;
        private float _shieldBuffTimer;
        private float _berserkTimer;
        private float _radarTimer;
        private float _savedRangeBeforeRadar = -1f;
        private float _tempMaxBombTimer;
        private float _invisTimer;
        private float _revealTimer;
        private float _slowTimer;
        private float _speedBoostTimer;
        private float _slowFactor = 1f;
        private float _boostFactor = 1f;
        private float _supermanTimer;
        private int _savedBombsBeforeBuff = -1;
        private float _savedSpeedBeforeInvis = -1f;

        public event Action<UnitStats> OnStatsChanged;
        public event Action<UnitStats> OnDied;
        public event Action<UnitStats, bool> OnBurningChanged;

        private static readonly Color DamageTextColor = new Color(0.67f, 0f, 0f, 1f);     // #AA0000
        private static readonly Color HealTextColor = new Color(0.20f, 0.80f, 0.20f, 1f); // #33CC33
        private static readonly Color BuffTextColor = new Color(1f, 0.88f, 0.2f, 1f);

        private void OnEnable()
        {
            if (!AllUnits.Contains(this))
                AllUnits.Add(this);

            // PVP_FIX_01: Players & Bots pass through each other smoothly (no pushing/blocking)
            var myCol = GetComponent<Collider2D>();
            if (myCol != null)
            {
                for (int i = 0; i < AllUnits.Count; i++)
                {
                    var other = AllUnits[i];
                    if (other == null || other == this) continue;
                    var otherCol = other.GetComponent<Collider2D>();
                    if (otherCol != null)
                        Physics2D.IgnoreCollision(myCol, otherCol, true);
                }
            }
        }

        private void OnDisable()
        {
            AllUnits.Remove(this);
            IsFocusRingActive = false;
        }

        private void Awake()
        {
            teamId = isPlayer ? 0 : 1;
            if (spineAnimator == null)
                spineAnimator = GetComponent<SpineCharacterController>();
            if (ySortRenderer == null)
                ySortRenderer = GetComponentInChildren<YSortRenderer>();
            if (spineAnimator == null && (rigRenderers == null || rigRenderers.Length == 0) && visualRenderer == null)
                visualRenderer = GetComponentInChildren<SpriteRenderer>();
            InitFromData();
        }

        public void ApplyHeroData(CharacterData data)
        {
            if (data == null) return;
            characterData = data;
            heroDbId = data.heroId > 0 ? data.heroId : heroDbId;
            InitFromData();

            if (spineAnimator != null && data.skeletonDataAsset != null)
            {
                spineAnimator.SwapSkeleton(data.skeletonDataAsset);
            }
        }

        public void InitFromData()
        {
            if (isPlayer)
                heroLevel = PlayerEconomy.GetHeroLevel(heroDbId);

            HeroDbEntry dbHero = GameDatabaseLoader.GetHeroById(heroDbId);

            if (dbHero != null)
            {
                int bonusHp = 0;
                int bonusAtk = 0;
                if (isPlayer)
                {
                    bonusHp += GadgetManager.GetTotalBonusHp() + CosmeticBonusManager.GetTotalCosmeticHp() + UfoManager.GetTotalBonusHp();
                    bonusAtk += GadgetManager.GetTotalBonusAtk() + CosmeticBonusManager.GetTotalCosmeticAtk() + UfoManager.GetTotalBonusAtk();

                    int petId = GameSessionConfig.SelectedPetId;
                    int petLv = PlayerEconomy.GetPetLevel(petId);
                    int petStar = Mathf.Max(1, PlayerPrefs.GetInt($"BoomBa_PetStar_{petId}", 1));
                    var petDb = HeroDatabaseLoader.GetPetById(petId);
                    ComputePetStats(petDb, petLv, petStar, out int petHp, out int petAtk);
                    bonusHp += petHp;
                    bonusAtk += petAtk;

                    int bombId = Mathf.Max(1, GameSessionConfig.SelectedBombId);
                    int bombLv = PlayerEconomy.GetBombLevel(bombId);
                    BombDbEntry bombDb = GameDatabaseLoader.GetBombById(bombId);
                    if (bombDb != null)
                    {
                        bonusAtk += bombDb.GetTotalAtk(bombLv);
                    }
                }
                MaxHp = Mathf.Max(1, dbHero.GetTotalHp(heroLevel) + bonusHp);
                BaseAttackPower = Mathf.Max(10, dbHero.GetTotalAtk(heroLevel) + bonusAtk);
                MaxBombs = Mathf.Max(1, dbHero.boom_min);
                BombRange = Mathf.Max(1, dbHero.length_min);
                int speedLv = dbHero.speed_min;
                int maxSpeedLv = Mathf.Max(speedLv, dbHero.speed_max);

                MaxBombsCap = Mathf.Max(MaxBombs, dbHero.boom_max);
                MaxRangeCap = Mathf.Max(BombRange, dbHero.length_max);

                // ORIG_04: Authentic Pet Lv.15 & Lv.30 passives from pet.txt
                if (isPlayer)
                {
                    int petId = GameSessionConfig.SelectedPetId;
                    int petLv = PlayerEconomy.GetPetLevel(petId);
                    if (petLv >= 15)
                    {
                        switch (petId)
                        {
                            case 1: speedLv += 1; MaxBombs += 1; break;
                            case 2: MaxBombsCap += 2; break;
                            case 3: BombRange += 2; break;
                            case 4: speedLv += 2; break;
                            case 5: speedLv += 1; MaxBombs += 1; break;
                            case 6:
                            case 8:
                            case 9: speedLv += 1; maxSpeedLv += 1; break;
                            case 7: MaxBombs += 1; maxSpeedLv += 1; break;
                            case 10: MaxBombs += 1; MaxBombsCap += 1; break;
                            case 11: MaxBombs += 2; break;
                        }
                    }
                    if (petLv >= 30)
                    {
                        switch (petId)
                        {
                            case 1:
                            case 4:
                            case 6:
                            case 9: BaseAttackPower = Mathf.RoundToInt(BaseAttackPower * 1.20f); break;
                            case 8: BaseAttackPower = Mathf.RoundToInt(BaseAttackPower * 1.25f); break;
                            case 2:
                            case 5: MaxHp = Mathf.RoundToInt(MaxHp * 1.20f); break;
                            case 3:
                                MaxHp = Mathf.RoundToInt(MaxHp * 1.10f);
                                BaseAttackPower = Mathf.RoundToInt(BaseAttackPower * 1.10f);
                                break;
                            case 7:
                            case 10:
                                MaxHp = Mathf.RoundToInt(MaxHp * 1.15f);
                                BaseAttackPower = Mathf.RoundToInt(BaseAttackPower * 1.05f);
                                break;
                            case 11:
                                MaxHp = Mathf.RoundToInt(MaxHp * 1.05f);
                                BaseAttackPower = Mathf.RoundToInt(BaseAttackPower * 1.15f);
                                break;
                        }
                    }
                }

                MaxBombs = Mathf.Clamp(MaxBombs, 1, MaxBombsCap);
                BombRange = Mathf.Clamp(BombRange, 1, MaxRangeCap);
                MaxSpeedUnits = GameDatabaseLoader.ConvertSpeedLevelToUnits(maxSpeedLv);
                MoveSpeed = Mathf.Min(GameDatabaseLoader.ConvertSpeedLevelToUnits(speedLv), MaxSpeedUnits);
                CurrentHp = MaxHp;
            }
            else if (characterData != null)
            {
                MaxHp = Mathf.Max(1, characterData.baseHp);
                CurrentHp = MaxHp;
                BaseAttackPower = Mathf.Max(10, characterData.baseAtk);
                MaxBombs = Mathf.Max(1, characterData.startBombCount);
                BombRange = Mathf.Max(1, characterData.startBombRange);
                MoveSpeed = Mathf.Max(2f, characterData.moveSpeed);
                MaxBombsCap = characterData.boomMax > 0 ? characterData.boomMax : 8;
                MaxRangeCap = characterData.lengthMax > 0 ? characterData.lengthMax : 7;
                MaxSpeedUnits = GameDatabaseLoader.ConvertSpeedLevelToUnits(characterData.speedMax > 0 ? characterData.speedMax : 9);
            }
            else
            {
                MaxHp = 65;
                CurrentHp = 65;
                BaseAttackPower = 55;
                MaxBombs = 1;
                BombRange = 2;
                MoveSpeed = 4.4f;
            }

            if (spineAnimator == null && (rigRenderers == null || rigRenderers.Length == 0) && visualRenderer != null && characterData != null && characterData.characterSprite != null)
            {
                visualRenderer.sprite = characterData.characterSprite;
            }

            OnStatsChanged?.Invoke(this);
        }

        public bool IsFocusRingActive { get; private set; }

        public void SetFocusRingActive(bool active)
        {
            IsFocusRingActive = active;
        }

        public static void ComputePetStats(PetDbEntry petDb, int petLv, int petStar, out int hp, out int atk)
        {
            if (petDb == null)
            {
                hp = 0;
                atk = 0;
                return;
            }

            int level = Mathf.Max(1, petLv);
            int star = Mathf.Max(1, petStar);
            hp = petDb.hp + (level - 1) * petDb.sHp * (star + 1);
            atk = petDb.atk + (level - 1) * petDb.sAtk * (star + 1);
        }

        public void ApplyShieldBuff(float reduction, float duration)
        {
            ShieldReduction = Mathf.Clamp(reduction, 0f, 0.99f);
            _shieldBuffTimer = Mathf.Max(_shieldBuffTimer, duration);
            OnStatsChanged?.Invoke(this);
        }

        public void ApplyBerserkBuff(float multiplier, float duration)
        {
            DamageMultiplier = Mathf.Max(1f, multiplier);
            _berserkTimer = Mathf.Max(_berserkTimer, duration);
            OnStatsChanged?.Invoke(this);
        }

        public void ApplyChaotic(float duration)
        {
            IsChaotic = true;
            _chaoticTimer = Mathf.Max(_chaoticTimer, duration);
            SetTint(new Color(0.82f, 0.55f, 1f, 1f));
            FloatingText.Spawn(transform.position, "THÔI MIÊN!", Color.cyan);
        }

        public void ApplyAutoBomb(float duration)
        {
            IsAutoBomb = true;
            _autoBombTimer = Mathf.Max(_autoBombTimer, duration);
            SetTint(new Color(0.82f, 0.55f, 1f, 1f));
            FloatingText.Spawn(transform.position, "TỰ ĐẶT BOM!", Color.cyan);
        }

        public void ApplyFreeze(float duration)
        {
            IsFrozen = true;
            _frozenTimer = Mathf.Max(_frozenTimer, duration);
            SetTint(new Color(0.55f, 0.85f, 1f, 1f));
            FloatingText.Spawn(transform.position, "ĐỨNG HÌNH!", Color.cyan);
        }

        public void ApplyRadarMaxRange(float duration)
        {
            if (_savedRangeBeforeRadar < 0f) _savedRangeBeforeRadar = BombRange;
            HasRadar = true;
            _radarTimer = Mathf.Max(_radarTimer, duration);
            BombRange = MaxRangeCap;
            FloatingText.Spawn(transform.position, "RADA 30s!", Color.cyan);
            OnStatsChanged?.Invoke(this);
        }

        public void ApplyRadarOnly(float duration)
        {
            HasRadar = true;
            _radarTimer = Mathf.Max(_radarTimer, duration);
            FloatingText.Spawn(transform.position, "RADA 30s!", Color.cyan);
            OnStatsChanged?.Invoke(this);
        }

        public void ApplyTempMaxBombs(float duration)
        {
            _tempMaxBombTimer = Mathf.Max(_tempMaxBombTimer, duration);
            if (_savedBombsBeforeBuff < 0) _savedBombsBeforeBuff = MaxBombs;
            MaxBombs = MaxBombsCap;
            OnStatsChanged?.Invoke(this);
        }

        public void ApplyInvisibilityMaxSpeed(float duration)
        {
            IsInvisible = true;
            _invisTimer = Mathf.Max(_invisTimer, duration);
            if (_savedSpeedBeforeInvis < 0f) _savedSpeedBeforeInvis = MoveSpeed;
            MoveSpeed = MaxSpeedUnits;
            SetTint(new Color(1f, 1f, 1f, 0.42f));
            OnStatsChanged?.Invoke(this);
        }

        public void ApplyRevealStealth(float duration)
        {
            CanSeeInvisible = true;
            _revealTimer = Mathf.Max(_revealTimer, duration);
            FloatingText.Spawn(transform.position, "THẤU KÍNH!", Color.cyan);
            OnStatsChanged?.Invoke(this);
        }

        public void CureDebuffs()
        {
            _chaoticTimer = 0f;
            IsChaotic = false;
            _autoBombTimer = 0f;
            IsAutoBomb = false;
            _frozenTimer = 0f;
            IsFrozen = false;
            _slowTimer = 0f;
            _slowFactor = 1f;
            RecalculateSpeedMultiplier();
            if (IsAlive && _hitFlashTimer <= 0f) SetTint(Color.white);
            FloatingText.Spawn(transform.position, "GIẢI HIỆU ỨNG!", new Color(0.35f, 1f, 0.45f, 1f));
            OnStatsChanged?.Invoke(this);
        }

        public void ApplySlow(float multiplier, float duration)
        {
            _slowFactor = Mathf.Clamp(multiplier, 0.3f, 1f);
            _slowTimer = Mathf.Max(_slowTimer, duration);
            RecalculateSpeedMultiplier();
            FloatingText.Spawn(transform.position, "LÀM CHẬM!", new Color(0.6f, 0.7f, 1f, 1f));
        }

        public void InfectAsZombie()
        {
            if (isZombie) return;
            isZombie = true;
            teamId = 1;
            enableRescueState = false;
            MaxHp = Mathf.RoundToInt(MaxHp * 2.5f);
            CurrentHp = MaxHp;
            MoveSpeed *= 1.20f;
            SetTint(new Color(0.35f, 1f, 0.35f, 1f));
            AudioManager.Instance?.PlayZombieSkill();
            FloatingText.Spawn(transform.position, "NHIỄM ZOMBIE!", new Color(0.25f, 1f, 0.25f, 1f));
            OnStatsChanged?.Invoke(this);
        }

        public void ApplySuperman(float duration = 6f)
        {
            IsSuperman = true;
            _supermanTimer = Mathf.Max(_supermanTimer, duration);
            SetTint(new Color(1f, 0.92f, 0.45f, 1f));
            FloatingText.Spawn(transform.position, "SUPERMAN 6s!", Color.yellow);
            OnStatsChanged?.Invoke(this);
        }

        public void Heal(int amount)
        {
            if (!IsAlive || amount <= 0) return;
            CurrentHp = Mathf.Min(MaxHp, CurrentHp + amount);
            FloatingText.Spawn(transform.position, $"+{amount}", HealTextColor);
            OnStatsChanged?.Invoke(this);
        }

        public void ApplySpeedBoost(float mult, float duration)
        {
            _boostFactor = Mathf.Max(_boostFactor, mult);
            _speedBoostTimer = Mathf.Max(_speedBoostTimer, duration);
            RecalculateSpeedMultiplier();
            OnStatsChanged?.Invoke(this);
        }

        private void RecalculateSpeedMultiplier()
        {
            SpeedMultiplier = _slowFactor * _boostFactor;
        }

        public void ScaleMaxHp(float mult)
        {
            if (mult <= 0f) return;
            MaxHp = Mathf.Max(1, Mathf.RoundToInt(MaxHp * mult));
            CurrentHp = MaxHp;
            OnStatsChanged?.Invoke(this);
        }

        public void ClearInvulnerability()
        {
            _invulnTimer = 0f;
        }

        private void SetTint(Color color)
        {
            if (spineAnimator != null)
            {
                spineAnimator.SetTint(color);
            }
            else if (rigRenderers != null && rigRenderers.Length > 0)
            {
                for (int i = 0; i < rigRenderers.Length; i++)
                {
                    if (rigRenderers[i] != null) rigRenderers[i].color = color;
                }
            }
            else if (visualRenderer != null)
            {
                visualRenderer.color = color;
            }
        }

        private void Update()
        {
            TickStatuses(Time.deltaTime);
        }

        private void TickStatuses(float dt)
        {
            if (_invulnTimer > 0f) _invulnTimer = Mathf.Max(0f, _invulnTimer - dt);

            if (IsBurning)
            {
                BurningTimer = Mathf.Max(0f, BurningTimer - dt);
                if (BurningTimer <= 0f)
                {
                    ExecuteFromBurning();
                }
                return;
            }

            if (_shieldBuffTimer > 0f)
            {
                _shieldBuffTimer -= dt;
                if (_shieldBuffTimer <= 0f) { ShieldReduction = 0f; OnStatsChanged?.Invoke(this); }
            }

            if (_berserkTimer > 0f)
            {
                _berserkTimer -= dt;
                if (_berserkTimer <= 0f) { DamageMultiplier = 1f; OnStatsChanged?.Invoke(this); }
            }

            if (_radarTimer > 0f)
            {
                _radarTimer -= dt;
                if (_radarTimer <= 0f)
                {
                    HasRadar = false;
                    if (_savedRangeBeforeRadar >= 0f)
                    {
                        BombRange = Mathf.RoundToInt(_savedRangeBeforeRadar);
                        _savedRangeBeforeRadar = -1f;
                    }
                    OnStatsChanged?.Invoke(this);
                }
            }

            if (_tempMaxBombTimer > 0f)
            {
                _tempMaxBombTimer -= dt;
                if (_tempMaxBombTimer <= 0f)
                {
                    if (_savedBombsBeforeBuff > 0) MaxBombs = _savedBombsBeforeBuff;
                    _savedBombsBeforeBuff = -1;
                    OnStatsChanged?.Invoke(this);
                }
            }

            if (_chaoticTimer > 0f)
            {
                _chaoticTimer -= dt;
                if (_chaoticTimer <= 0f)
                {
                    IsChaotic = false;
                    if (IsAlive && _hitFlashTimer <= 0f && !IsFrozen && !IsAutoBomb) SetTint(Color.white);
                }
            }

            if (_autoBombTimer > 0f)
            {
                _autoBombTimer -= dt;
                if (_autoBombTimer <= 0f)
                {
                    IsAutoBomb = false;
                    if (IsAlive && _hitFlashTimer <= 0f && !IsFrozen && !IsChaotic) SetTint(Color.white);
                }
            }

            if (_frozenTimer > 0f)
            {
                _frozenTimer -= dt;
                if (_frozenTimer <= 0f)
                {
                    IsFrozen = false;
                    if (IsAlive && _hitFlashTimer <= 0f && !IsChaotic) SetTint(Color.white);
                }
            }

            if (_invisTimer > 0f)
            {
                _invisTimer -= dt;
                if (_invisTimer <= 0f)
                {
                    IsInvisible = false;
                    if (_savedSpeedBeforeInvis > 0f) MoveSpeed = _savedSpeedBeforeInvis;
                    _savedSpeedBeforeInvis = -1f;
                    if (IsAlive && _hitFlashTimer <= 0f) SetTint(Color.white);
                    OnStatsChanged?.Invoke(this);
                }
            }

            if (_revealTimer > 0f)
            {
                _revealTimer -= dt;
                if (_revealTimer <= 0f)
                {
                    CanSeeInvisible = false;
                    OnStatsChanged?.Invoke(this);
                }
            }

            if (_slowTimer > 0f)
            {
                _slowTimer -= dt;
                if (_slowTimer <= 0f)
                {
                    _slowFactor = 1f;
                    RecalculateSpeedMultiplier();
                }
            }

            if (_speedBoostTimer > 0f)
            {
                _speedBoostTimer -= dt;
                if (_speedBoostTimer <= 0f)
                {
                    _boostFactor = 1f;
                    RecalculateSpeedMultiplier();
                    OnStatsChanged?.Invoke(this);
                }
            }

            if (_supermanTimer > 0f)
            {
                _supermanTimer -= dt;
                if (_supermanTimer <= 0f)
                {
                    IsSuperman = false;
                    if (IsAlive && _hitFlashTimer <= 0f) SetTint(Color.white);
                    OnStatsChanged?.Invoke(this);
                }
            }

            if (_hitFlashTimer > 0f)
            {
                _hitFlashTimer -= dt;
                float pulse = Mathf.PingPong(Time.time * 18f, 1f);
                SetTint(Color.Lerp(Color.red, new Color(1f, 0.55f, 0.55f, 1f), pulse));
                if (_hitFlashTimer <= 0f && IsAlive)
                {
                    if (IsChaotic || IsAutoBomb) SetTint(new Color(0.82f, 0.55f, 1f, 1f));
                    else if (IsFrozen) SetTint(new Color(0.55f, 0.85f, 1f, 1f));
                    else SetTint(Color.white);
                }
            }
        }

        public void TakeDamage(int amount)
        {
            if (!IsAlive || IsJumping || IsSuperman || _invulnTimer > 0f) return;
            if (GameManager.Instance != null && GameManager.Instance.State != MatchState.Playing) return;

            if (isShielded)
            {
                isShielded = false;
                _invulnTimer = invulnerableDuration;
                AudioManager.Instance?.PlayShield();
                FloatingText.Spawn(transform.position, "SHIELD!", Color.cyan);
                OnStatsChanged?.Invoke(this);
                return;
            }

            float reduced = amount * (1f - ShieldReduction);
            int dmg = Mathf.Max(1, Mathf.RoundToInt(reduced));
            CurrentHp = Mathf.Max(0, CurrentHp - dmg);
            _invulnTimer = invulnerableDuration;
            _hitFlashTimer = hitFlashDuration;
            FloatingText.Spawn(transform.position, $"-{dmg}", DamageTextColor);
            OnStatsChanged?.Invoke(this);

            if (CurrentHp <= 0)
            {
                _hitFlashTimer = 0f;
                bool hasAliveTeammate = false;
                for (int i = 0; i < AllUnits.Count; i++)
                {
                    var u = AllUnits[i];
                    if (u != null && u != this && u.teamId == teamId && u.IsAlive)
                    {
                        hasAliveTeammate = true;
                        break;
                    }
                }
                bool hasSelfRescue = isPlayer
                    && GetComponent<BoomBa.Battle.BattleConsumableController>()?.HasSelfRescueCharge() == true;
                if (enableRescueState && !HasUsedRevival && !IsBurning && (hasAliveTeammate || hasSelfRescue))
                {
                    EnterBurning();
                    return;
                }
                IsAutoBomb = false;
                _autoBombTimer = 0f;
                SetTint(new Color(0.55f, 0.55f, 0.55f, 0.85f));
                OnDied?.Invoke(this);
            }
        }

        public void EnterBurning()
        {
            if (IsBurning) return;
            IsBurning = true;
            BurningTimer = rescueCountdown;
            CurrentHp = 0;
            SetTint(new Color(0.75f, 0.9f, 1f, 1f));
            spineAnimator?.SetBurning(true);
            FloatingText.Spawn(transform.position, "HELP!!!", Color.yellow);
            OnBurningChanged?.Invoke(this, true);
            OnStatsChanged?.Invoke(this);
        }

        public bool Rescue()
        {
            if (!IsBurning) return false;
            IsBurning = false;
            HasUsedRevival = true;
            CurrentHp = Mathf.Max(1, Mathf.RoundToInt(MaxHp * 0.40f));
            _invulnTimer = 1.2f;
            SetTint(Color.white);
            spineAnimator?.SetBurning(false);
            AudioManager.Instance?.PlayRescue();
            FloatingText.Spawn(transform.position, "ĐÃ CỨU!", HealTextColor);
            OnBurningChanged?.Invoke(this, false);
            OnStatsChanged?.Invoke(this);
            return true;
        }

        public void ExecuteFromBurning()
        {
            if (!IsBurning) return;
            IsBurning = false;
            IsAutoBomb = false;
            _autoBombTimer = 0f;
            CurrentHp = 0;
            SetTint(new Color(0.55f, 0.55f, 0.55f, 0.85f));
            spineAnimator?.SetBurning(false);
            spineAnimator?.PlayDie();
            OnBurningChanged?.Invoke(this, false);
            OnStatsChanged?.Invoke(this);
            OnDied?.Invoke(this);
        }

        public void ApplyPowerUp(PowerUpData data)
        {
            if (data == null || !IsAlive) return;

            switch (data.type)
            {
                case PowerUpType.ExtraBomb:
                    if (_savedBombsBeforeBuff >= 0)
                        _savedBombsBeforeBuff = Mathf.Min(MaxBombsCap, _savedBombsBeforeBuff + Mathf.RoundToInt(Mathf.Max(1f, data.amount)));
                    else
                        MaxBombs = Mathf.Min(MaxBombsCap, MaxBombs + Mathf.RoundToInt(Mathf.Max(1f, data.amount)));
                    AudioManager.Instance?.PlayItemCollect();
                    FloatingText.Spawn(transform.position, "+1 Bom", BuffTextColor);
                    break;

                case PowerUpType.ExtraFire:
                    if (_savedRangeBeforeRadar >= 0f)
                        _savedRangeBeforeRadar = Mathf.Min(MaxRangeCap, _savedRangeBeforeRadar + Mathf.RoundToInt(Mathf.Max(1f, data.amount)));
                    else
                        BombRange = Mathf.Min(MaxRangeCap, BombRange + Mathf.RoundToInt(Mathf.Max(1f, data.amount)));
                    AudioManager.Instance?.PlayItemCollect();
                    FloatingText.Spawn(transform.position, "+1 Lửa", BuffTextColor);
                    break;

                case PowerUpType.ExtraSpeed:
                    if (_savedSpeedBeforeInvis >= 0f)
                        _savedSpeedBeforeInvis = Mathf.Min(MaxSpeedUnits, _savedSpeedBeforeInvis + GameDatabaseLoader.SpeedStepPerLevel);
                    else
                        MoveSpeed = Mathf.Min(MaxSpeedUnits, MoveSpeed + GameDatabaseLoader.SpeedStepPerLevel);
                    AudioManager.Instance?.PlayItemCollect();
                    FloatingText.Spawn(transform.position, "+1 Tốc độ", BuffTextColor);
                    break;

                case PowerUpType.MaxPower:
                    if (_savedRangeBeforeRadar >= 0f) _savedRangeBeforeRadar = MaxRangeCap;
                    BombRange = MaxRangeCap;
                    AudioManager.Instance?.PlayPowerUp();
                    FloatingText.Spawn(transform.position, "Power Max!", BuffTextColor);
                    break;

                case PowerUpType.MaxSpeed:
                    if (_savedSpeedBeforeInvis >= 0f) _savedSpeedBeforeInvis = MaxSpeedUnits;
                    MoveSpeed = MaxSpeedUnits;
                    AudioManager.Instance?.PlayPowerUp();
                    FloatingText.Spawn(transform.position, "Speed Max!", BuffTextColor);
                    break;

                case PowerUpType.MaxBomb:
                    if (_savedBombsBeforeBuff >= 0) _savedBombsBeforeBuff = MaxBombsCap;
                    MaxBombs = MaxBombsCap;
                    AudioManager.Instance?.PlayPowerUp();
                    FloatingText.Spawn(transform.position, "Bomb Max!", BuffTextColor);
                    break;

                case PowerUpType.Shield:
                    isShielded = true;
                    AudioManager.Instance?.PlayShield();
                    FloatingText.Spawn(transform.position, "Khiên!", Color.cyan);
                    break;

                case PowerUpType.VioletMonster:
                    ApplyChaotic(5f);
                    AudioManager.Instance?.PlayAlert();
                    FloatingText.Spawn(transform.position, "Yểm bùa (Đảo phím)!", new Color(0.82f, 0.42f, 1f, 1f));
                    break;

                case PowerUpType.BlueMonster:
                    ApplyAutoBomb(5f);
                    AudioManager.Instance?.PlayAlert();
                    FloatingText.Spawn(transform.position, "Yểm bùa (Tự đặt bom)!", new Color(0.35f, 0.72f, 1f, 1f));
                    break;

                case PowerUpType.RedMonster:
                    if (_savedSpeedBeforeInvis >= 0f) _savedSpeedBeforeInvis = MaxSpeedUnits;
                    MoveSpeed = MaxSpeedUnits;
                    CanPushBomb = true;
                    AudioManager.Instance?.PlayPowerUp();
                    FloatingText.Spawn(transform.position, "Spd Max + Đá bom!", new Color(1f, 0.42f, 0.25f, 1f));
                    break;

                case PowerUpType.ResetSkill:
                    GetComponent<HeroSkillController>()?.ResetCooldown();
                    GetComponent<PetSkillController>()?.ResetCooldown();
                    AudioManager.Instance?.PlayPowerUp();
                    FloatingText.Spawn(transform.position, "Hồi chiêu!", new Color(0.45f, 1f, 0.55f, 1f));
                    break;

                case PowerUpType.PushBomb:
                    CanPushBomb = true;
                    AudioManager.Instance?.PlayItemCollect();
                    FloatingText.Spawn(transform.position, "ĐÁ BOM!", Color.yellow);
                    break;

                case PowerUpType.Gloves:
                    CanThrowBomb = true;
                    AudioManager.Instance?.PlayItemCollect();
                    FloatingText.Spawn(transform.position, "NÉM BOM!", Color.yellow);
                    break;

                case PowerUpType.Superman:
                    AudioManager.Instance?.PlayPowerUp();
                    ApplySuperman(6f);
                    break;

                case PowerUpType.Heal:
                    int heal = Mathf.Max(1, Mathf.RoundToInt(data.amount));
                    AudioManager.Instance?.PlayHeal();
                    Heal(heal);
                    return;
            }
            OnStatsChanged?.Invoke(this);
        }
    }
}
