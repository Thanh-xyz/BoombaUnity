using System;
using BoomBa.Bomb;
using BoomBa.Core;
using BoomBa.Grid;
using BoomBa.Monster;
using BoomBa.Player;
using BoomBa.UI;
using Spine.Unity;
using UnityEngine;

namespace BoomBa.Battle
{
    public enum BattleConsumableEffect
    {
        SelfRescueNeedle = 0, // 18: Bình cứu hỏa
        MermaidTrap = 1,      // 38: Bẫy tiên cá
        ShieldScroll = 2,     // 39: Lá chắn
        JumpBoots = 3,        // 40: Giày nhảy
        DashBoots = 4,        // 41: Giày lướt
        FreezeBomb = 5,       // 42: Đóng băng
        RevealLens = 6,       // 43: Thấu kính
        EatBomb = 7,          // 44: Ăn bomb
        RadarScan = 8,        // 45: Rada
        StealthCloak = 9,     // 46: Tàng hình
        Antidote = 10         // 47: Thuốc giải
    }

    public class BattleConsumableController : MonoBehaviour
    {
        public const int SlotCount = 2;
        public const int DefaultChargesPerSlot = 2;
        public const float CooldownTotal = 6f;

        public static readonly int[] AuthenticBattleItemIds = { 18, 38, 39, 40, 41, 42, 43, 44, 45, 46, 47 };

        [Header("Authentic Consumable Spine VFX (PET_VFX_EVO_01)")]
        public SkeletonDataAsset vfxFireExtinguisher; // spine/effect/binhcuuhoa (animation)
        public SkeletonDataAsset vfxInvisible;        // spine/effect/invisible (Idle_Down)

        private UnitStats _stats;
        private PlayerController _playerController;
        private bool _usedRevivalThisMatch;
        private readonly int[] _itemIds = new int[SlotCount];
        private readonly int[] _charges = new int[SlotCount];
        private readonly float[] _cooldowns = new float[SlotCount];

        public event Action<int, BattleConsumableEffect> OnSlotUsed;

        private void Awake()
        {
            _stats = GetComponent<UnitStats>();
            _playerController = GetComponent<PlayerController>();
            ReloadFromSession();
        }

        public void ReloadFromSession()
        {
            for (int i = 0; i < SlotCount; i++)
            {
                int id = UfoManager.GetBattleItemSlot(i);
                _itemIds[i] = id;
                int ownedQty = id > 0 ? UfoManager.GetConsumeItemQty(id) : 0;
                _charges[i] = Mathf.Min(5, ownedQty);
                _cooldowns[i] = 0f;
            }
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            for (int i = 0; i < SlotCount; i++)
            {
                if (_cooldowns[i] > 0f)
                    _cooldowns[i] = Mathf.Max(0f, _cooldowns[i] - dt);
            }
        }

        public int GetItemId(int slotIdx) => (slotIdx >= 0 && slotIdx < SlotCount) ? _itemIds[slotIdx] : 0;
        public int GetCharges(int slotIdx) => (slotIdx >= 0 && slotIdx < SlotCount) ? _charges[slotIdx] : 0;
        public float GetCooldownRemaining(int slotIdx) => (slotIdx >= 0 && slotIdx < SlotCount) ? _cooldowns[slotIdx] : 0f;

        public bool HasSelfRescueCharge()
        {
            for (int i = 0; i < SlotCount; i++)
            {
                if (_itemIds[i] > 0 && _charges[i] > 0 && GetEffectForItem(_itemIds[i]) == BattleConsumableEffect.SelfRescueNeedle)
                    return true;
            }
            return false;
        }

        public bool CanUseSelfRescueNeedle()
        {
            if (_stats == null) _stats = GetComponent<UnitStats>();
            return _stats != null && _stats.IsBurning && !_usedRevivalThisMatch &&
                   GameSessionConfig.SelectedMode != 3 && UfoManager.GetItemQty(18) > 0;
        }

        public bool TryUseSelfRescueNeedle()
        {
            if (!GameManager.CanRunGameplay || !CanUseSelfRescueNeedle()) return false;
            if (!UfoManager.TryConsumeItem(18, 1)) return false;

            _usedRevivalThisMatch = true;
            _stats.Rescue();
            if (vfxFireExtinguisher != null)
                SpineCharacterController.SpawnSpineVfx(vfxFireExtinguisher, transform.position, "animation", transform, 1.0f, 1.2f);
            FloatingText.Spawn(transform.position, "BÌNH CỨU HỎA!", Color.cyan);
            BattleHUD.Instance?.PushKillFeed("Đã dùng Bình cứu hỏa!");
            return true;
        }

        public static bool IsValidBattleItemId(int itemId)
        {
            return itemId == 18 || (itemId >= 38 && itemId <= 47);
        }

        public BattleConsumableEffect GetEffectForItem(int itemId)
        {
            return itemId switch
            {
                18 => BattleConsumableEffect.SelfRescueNeedle,
                38 => BattleConsumableEffect.MermaidTrap,
                39 => BattleConsumableEffect.ShieldScroll,
                40 => BattleConsumableEffect.JumpBoots,
                41 => BattleConsumableEffect.DashBoots,
                42 => BattleConsumableEffect.FreezeBomb,
                43 => BattleConsumableEffect.RevealLens,
                44 => BattleConsumableEffect.EatBomb,
                45 => BattleConsumableEffect.RadarScan,
                46 => BattleConsumableEffect.StealthCloak,
                47 => BattleConsumableEffect.Antidote,
                _ => BattleConsumableEffect.SelfRescueNeedle
            };
        }

        public static string GetAuthenticItemName(int itemId)
        {
            return itemId switch
            {
                18 => "Bình cứu hỏa",
                38 => "Bẫy tiên cá",
                39 => "Lá chắn",
                40 => "Giày nhảy",
                41 => "Giày lướt",
                42 => "Đóng băng",
                43 => "Thấu kính",
                44 => "Ăn bomb",
                45 => "Rada",
                46 => "Tàng hình",
                47 => "Thuốc giải",
                _ => $"Vật phẩm #{itemId}"
            };
        }

        public string GetEffectName(BattleConsumableEffect effect)
        {
            return effect switch
            {
                BattleConsumableEffect.SelfRescueNeedle => "Bình cứu hỏa",
                BattleConsumableEffect.MermaidTrap => "Bẫy tiên cá",
                BattleConsumableEffect.ShieldScroll => "Lá chắn",
                BattleConsumableEffect.JumpBoots => "Giày nhảy",
                BattleConsumableEffect.DashBoots => "Giày lướt",
                BattleConsumableEffect.FreezeBomb => "Đóng băng",
                BattleConsumableEffect.RevealLens => "Thấu kính",
                BattleConsumableEffect.EatBomb => "Ăn bomb",
                BattleConsumableEffect.RadarScan => "Rada",
                BattleConsumableEffect.StealthCloak => "Tàng hình",
                BattleConsumableEffect.Antidote => "Thuốc giải",
                _ => "Vật phẩm"
            };
        }

        public bool TryUseSlot(int slotIdx)
        {
            if (_stats == null) _stats = GetComponent<UnitStats>();
            if (_playerController == null) _playerController = GetComponent<PlayerController>();
            if (_stats == null || slotIdx < 0 || slotIdx >= SlotCount) return false;

            if (!GameManager.CanRunGameplay) return false;
            if (_stats.isZombie) return false;

            int itemId = _itemIds[slotIdx];
            if (!IsValidBattleItemId(itemId) || _charges[slotIdx] <= 0 || _cooldowns[slotIdx] > 0f) return false;

            var effect = GetEffectForItem(itemId);
            if (effect == BattleConsumableEffect.SelfRescueNeedle)
            {
                // 18: Bình cứu hỏa — usable once per match while burning, disabled in Zombie mode
                if (!_stats.IsBurning || _usedRevivalThisMatch || GameSessionConfig.SelectedMode == 3) return false;
                _usedRevivalThisMatch = true;
                _stats.Rescue();
                if (vfxFireExtinguisher != null)
                    SpineCharacterController.SpawnSpineVfx(vfxFireExtinguisher, transform.position, "animation", transform, 1.0f, 1.2f);
                FloatingText.Spawn(transform.position, "BÌNH CỨU HỎA!", Color.cyan);
            }
            else if (effect == BattleConsumableEffect.Antidote)
            {
                // 47: Thuốc giải — usable even while frozen or chaotic
                if (!_stats.IsAlive || _stats.IsBurning) return false;
                _stats.CureDebuffs();
            }
            else
            {
                if (!_stats.IsAlive || _stats.IsBurning) return false;
                switch (effect)
                {
                    case BattleConsumableEffect.MermaidTrap:
                        PlaceMermaidTrap();
                        break;
                    case BattleConsumableEffect.ShieldScroll:
                        _stats.ApplyShieldBuff(0.95f, 3f);
                        _stats.isShielded = true;
                        FloatingText.Spawn(transform.position, "LÁ CHẮN 3s!", Color.cyan);
                        break;
                    case BattleConsumableEffect.JumpBoots:
                        if (_playerController == null || !_playerController.ExecuteJumpSkill())
                            return false;
                        FloatingText.Spawn(transform.position, "GIÀY NHẢY!", Color.yellow);
                        break;
                    case BattleConsumableEffect.DashBoots:
                        if (_playerController == null || !_playerController.ExecuteDashSkill(3, 0.3f))
                            return false;
                        FloatingText.Spawn(transform.position, "GIÀY LƯỚT!", Color.yellow);
                        break;
                    case BattleConsumableEffect.FreezeBomb:
                        ExecuteFreezeArea(4f);
                        break;
                    case BattleConsumableEffect.RevealLens:
                        _stats.ApplyRevealStealth(10f);
                        AudioManager.Instance?.PlayLens();
                        break;
                    case BattleConsumableEffect.EatBomb:
                        ExecuteEatBombs(2);
                        break;
                    case BattleConsumableEffect.RadarScan:
                        _stats.ApplyRadarMaxRange(30f);
                        FloatingText.Spawn(transform.position, "RADA 30s!", new Color(1f, 0.65f, 0.15f, 1f));
                        break;
                    case BattleConsumableEffect.StealthCloak:
                        _stats.ApplyInvisibilityMaxSpeed(8f);
                        AudioManager.Instance?.PlayBombInvisible();
                        if (vfxInvisible != null)
                            SpineCharacterController.SpawnSpineVfx(vfxInvisible, transform.position, "Idle_Down", transform, 0.95f, 1.4f);
                        FloatingText.Spawn(transform.position, "TÀNG HÌNH 8s!", new Color(0.75f, 0.85f, 1f, 1f));
                        break;
                }
            }

            _charges[slotIdx]--;
            UfoManager.TryConsumeItem(_itemIds[slotIdx]);
            _cooldowns[slotIdx] = CooldownTotal;

            string eName = GetEffectName(effect);
            BattleHUD.Instance?.PushKillFeed($"Đã dùng [{(slotIdx == 0 ? "Q" : "E")}] {eName}!");
            OnSlotUsed?.Invoke(slotIdx, effect);
            return true;
        }

        private void PlaceMermaidTrap()
        {
            var grid = GridManager.Instance;
            Vector2Int cell = grid != null ? grid.WorldToGrid(transform.position) : Vector2Int.zero;
            Vector3 worldPos = grid != null ? grid.GridToWorld(cell) : transform.position;
            var go = new GameObject("MermaidConsumeTrap");
            go.transform.position = worldPos;
            var trap = go.AddComponent<MermaidConsumeTrap>();
            trap.Initialize(_stats, cell);
            FloatingText.Spawn(worldPos, "BẪY TIÊN CÁ!", new Color(0.85f, 0.35f, 1f, 1f));
        }

        private void ExecuteFreezeArea(float radiusTiles)
        {
            int count = 0;
            for (int i = 0; i < UnitStats.AllUnits.Count; i++)
            {
                var u = UnitStats.AllUnits[i];
                if (u == null || !u.IsAlive || u.teamId == _stats.teamId) continue;
                if (Vector2.Distance(u.transform.position, transform.position) <= radiusTiles)
                {
                    u.ApplyFreeze(2f);
                    count++;
                }
            }
            for (int i = 0; i < MonsterController.AllMonsters.Count; i++)
            {
                var m = MonsterController.AllMonsters[i];
                if (m == null || !m.IsAlive) continue;
                if (Vector2.Distance(m.transform.position, transform.position) <= radiusTiles)
                {
                    m.ApplySlow(0.15f, 2f);
                    count++;
                }
            }
            FloatingText.Spawn(transform.position, count > 0 ? $"ĐÓNG BĂNG ({count})!" : "ĐÓNG BĂNG!", Color.cyan);
        }

        private void ExecuteEatBombs(int rangeCells)
        {
            var grid = GridManager.Instance;
            Vector2Int myCell = grid != null ? grid.WorldToGrid(transform.position) : Vector2Int.zero;
            var bombs = FindObjectsByType<BoomBa.Bomb.Bomb>(FindObjectsSortMode.None);
            int disarmed = 0;
            for (int i = 0; i < bombs.Length; i++)
            {
                var b = bombs[i];
                if (b == null) continue;
                int dx = Mathf.Abs(b.Cell.x - myCell.x);
                int dy = Mathf.Abs(b.Cell.y - myCell.y);
                if (Mathf.Max(dx, dy) <= rangeCells)
                {
                    b.DisarmWithoutExploding();
                    disarmed++;
                }
            }
            int healMult = Mathf.Max(1, disarmed);
            int healAmt = Mathf.Max(1, Mathf.RoundToInt(_stats.MaxHp * 0.20f * healMult));
            _stats.Heal(healAmt);
            FloatingText.Spawn(transform.position, disarmed > 0 ? $"ĂN {disarmed} BOM +{healAmt}HP" : $"ĂN BOM +{healAmt}HP", new Color(0.35f, 1f, 0.45f, 1f));
        }
    }

    public class MermaidConsumeTrap : MonoBehaviour
    {
        private UnitStats _owner;
        private Vector2Int _cell;
        private float _life = 20f;

        public void Initialize(UnitStats owner, Vector2Int cell)
        {
            _owner = owner;
            _cell = cell;
            var sr = gameObject.AddComponent<SpriteRenderer>();
            var tex = new Texture2D(2, 2);
            tex.SetPixels(new[] { Color.white, Color.white, Color.white, Color.white });
            tex.Apply();
            sr.sprite = Sprite.Create(tex, new Rect(0, 0, 2, 2), new Vector2(0.5f, 0.5f), 2f);
            sr.color = new Color(0.8f, 0.25f, 1f, 0.42f);
            sr.sortingLayerName = "Items";
            sr.sortingOrder = 5;
            transform.localScale = new Vector3(0.75f, 0.75f, 1f);
        }

        private void Update()
        {
            _life -= Time.deltaTime;
            if (_life <= 0f) { Destroy(gameObject); return; }

            var grid = GridManager.Instance;
            if (grid == null) return;

            for (int i = 0; i < UnitStats.AllUnits.Count; i++)
            {
                var u = UnitStats.AllUnits[i];
                if (u == null || !u.IsAlive) continue;
                if (_owner != null && u.teamId == _owner.teamId) continue;
                if (grid.WorldToGrid(u.transform.position) == _cell)
                {
                    if (UnityEngine.Random.value < 0.5f) u.ApplyChaotic(5f);
                    else u.ApplyAutoBomb(5f);
                    Destroy(gameObject);
                    return;
                }
            }

            for (int i = 0; i < MonsterController.AllMonsters.Count; i++)
            {
                var m = MonsterController.AllMonsters[i];
                if (m == null || !m.IsAlive) continue;
                if (grid.WorldToGrid(m.transform.position) == _cell)
                {
                    m.ApplySlow(0.5f, 5f);
                    Destroy(gameObject);
                    return;
                }
            }
        }
    }
}
