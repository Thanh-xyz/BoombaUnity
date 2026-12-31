using System.Collections.Generic;
using BoomBa.Core;
using BoomBa.Data;
using BoomBa.Grid;
using BoomBa.Player;
using Spine.Unity;
using UnityEngine;

namespace BoomBa.Bomb
{
    public class BombManager : MonoBehaviour
    {
        public static BombManager Instance { get; private set; }

        [Header("Prefabs & Visuals")]
        public Bomb bombPrefab;
        public BlastEffect blastPrefab;
        public BombData defaultBombData;

        [Header("Spine Bomb Skins & Explosion VFX (P03/P06/LOGIC_01)")]
        public FullEquipRosterCatalog fullRosterCatalog;
        public SkeletonDataAsset[] bombCatalog;
        public SkeletonDataAsset defaultExplosionVfx;
        public SkeletonDataAsset[] elementExplosionVfx;

        [Header("Fallback Blast Sprites")]
        public Sprite blastCenterSprite;
        public Sprite blastArmSprite;
        public Sprite blastEndSprite;

        [Header("Chain Detonation")]
        public float chainDetonateDelay = 0f;

        private readonly Dictionary<UnitStats, int> _activeCountByOwner = new Dictionary<UnitStats, int>();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public int GetActiveBombCount(UnitStats owner)
        {
            if (owner == null) return 0;
            return _activeCountByOwner.TryGetValue(owner, out int count) ? count : 0;
        }

        public float GetFuseTime(UnitStats owner)
        {
            BombData data = owner != null && owner.equippedBomb != null ? owner.equippedBomb : defaultBombData;
            return data != null && data.fuseTime > 0.2f ? data.fuseTime : 3f;
        }

        public bool TryPlaceBomb(UnitStats owner, Vector2Int cell)
        {
            return TryPlaceBombInternal(owner, cell, ignoreMaxBombsCap: false);
        }

        // ORIG_04: Pet 10 (Heo Hớn) bonus bombs bypass MaxBombs cap
        public bool TryPlaceBonusBomb(UnitStats owner, Vector2Int cell)
        {
            return TryPlaceBombInternal(owner, cell, ignoreMaxBombsCap: true);
        }

        private bool TryPlaceBombInternal(UnitStats owner, Vector2Int cell, bool ignoreMaxBombsCap)
        {
            if (owner == null || !owner.IsAlive || bombPrefab == null || !GameManager.CanRunGameplay) return false;
            if (owner.isZombie || (GameSessionConfig.SelectedMode == 3 && owner.teamId != 0)) return false;
            var grid = GridManager.Instance;
            if (grid == null || !grid.IsInBounds(cell)) return false;
            if (!grid.IsWalkable(cell, ignoreBombs: true)) return false;
            if (grid.HasBombAt(cell)) return false;

            int active = GetActiveBombCount(owner);
            if (!ignoreMaxBombsCap && active >= owner.MaxBombs) return false;

            _activeCountByOwner[owner] = active + 1;

            BombData data = owner.equippedBomb != null ? owner.equippedBomb : defaultBombData;
            Bomb bomb = Instantiate(bombPrefab, grid.GridToWorld(cell), Quaternion.identity);
            if (owner.isPlayer)
            {
                SkeletonDataAsset bSkel = fullRosterCatalog != null
                    ? fullRosterCatalog.GetBombSkeleton(GameSessionConfig.SelectedBombId)
                    : null;
                if (bSkel == null && bombCatalog != null && bombCatalog.Length > 0)
                {
                    int bIdx = Mathf.Clamp(GameSessionConfig.SelectedBombId - 1, 0, bombCatalog.Length - 1);
                    bSkel = bombCatalog[bIdx];
                }
                var skAnim = bomb.GetComponentInChildren<SkeletonAnimation>();
                if (bSkel != null && skAnim != null)
                {
                    skAnim.skeletonDataAsset = bSkel;
                    skAnim.pmaVertexColors = false;
                    skAnim.Initialize(true);
                }
            }
            bomb.Initialize(owner, data, cell, owner.BombRange, HandleBombExploded);
            if (grid.GetCellType(cell) == CellType.Caltrops)
                bomb.DetonateNow();

            if (owner.isPlayer) MissionManager.ReportEvent(MissionEventType.PlaceBombs, 1);
            AudioManager.Instance?.PlayDropBomb();
            return true;
        }

        public void NotifyBombDisarmed(Bomb bomb)
        {
            HandleBombExploded(bomb);
        }

        private void HandleBombExploded(Bomb bomb)
        {
            if (bomb != null && bomb.Owner != null && _activeCountByOwner.TryGetValue(bomb.Owner, out int count))
            {
                _activeCountByOwner[bomb.Owner] = Mathf.Max(0, count - 1);
            }
        }

        public static int ResolveExplosivePrefabId(int bombType)
        {
            switch (bombType)
            {
                case 0: return 1; // Classic / Water
                case 1: return 5; // Metal
                case 2: return 6; // Wood
                case 3: return 7; // Earth
                case 4: return 1; // Classic / Water
                case 5: return 8; // Special Water
                default: return 1;
            }
        }

        private SkeletonDataAsset PickExplosionVfx(int bombType)
        {
            if (elementExplosionVfx != null && elementExplosionVfx.Length > 0)
            {
                int prefabId = ResolveExplosivePrefabId(bombType);
                // Existing inspector/setup order is [Water, Metal, Wood, Earth].
                // New five-entry arrays may append the special Water prefab (ID 8).
                int idx;
                switch (prefabId)
                {
                    case 5: idx = 1; break;
                    case 6: idx = 2; break;
                    case 7: idx = 3; break;
                    case 8: idx = elementExplosionVfx.Length > 4 ? 4 : 0; break;
                    default: idx = 0; break;
                }
                if (idx < elementExplosionVfx.Length && elementExplosionVfx[idx] != null)
                    return elementExplosionVfx[idx];
            }
            if (defaultExplosionVfx != null) return defaultExplosionVfx;
            if (elementExplosionVfx != null && elementExplosionVfx.Length > 0)
            {
                for (int i = 0; i < elementExplosionVfx.Length; i++)
                {
                    if (elementExplosionVfx[i] != null) return elementExplosionVfx[i];
                }
            }
            return null;
        }

        public void SpawnCrossExplosion(Vector2Int origin, int range, int damage, int atkElement = 0, bool hitMonsters = true, UnitStats immuneUnit = null, int immuneTeamId = -1)
        {
            var grid = GridManager.Instance;
            if (grid == null || blastPrefab == null) return;

            SkeletonDataAsset vfx = PickExplosionVfx(atkElement);
            var sharedHitSet = new HashSet<object>();
            var blastSet = new HashSet<Vector2Int> { origin };

            // Center blast
            SpawnBlastSegment(origin, blastCenterSprite, 0f, damage, vfx, atkElement, hitMonsters, immuneUnit, immuneTeamId, sharedHitSet);

            // 4 cardinal directions
            Vector2Int[] dirs = { Vector2Int.right, Vector2Int.up, Vector2Int.left, Vector2Int.down };
            float[] angles = { 0f, 90f, 180f, 270f };

            for (int d = 0; d < dirs.Length; d++)
            {
                Vector2Int dir = dirs[d];
                float angle = angles[d];

                for (int step = 1; step <= range; step++)
                {
                    Vector2Int cell = origin + dir * step;
                    if (!grid.IsInBounds(cell)) break;

                    CellType ct = grid.GetCellType(cell);
                    if (GridManager.BlocksExplosion(ct)) break;

                    bool isSoft = (ct == CellType.SoftObstacle);
                    bool isEnd = (step == range) || isSoft;
                    Sprite segSprite = isEnd ? blastEndSprite : blastArmSprite;

                    blastSet.Add(cell);
                    SpawnBlastSegment(cell, segSprite, angle, damage, vfx, atkElement, hitMonsters, immuneUnit, immuneTeamId, sharedHitSet, dealDamage: !isSoft);

                    // PVP_FIX_01: Simultaneous chain detonation when chainDetonateDelay <= 0.001f
                    Bomb otherBomb = grid.GetBombAt(cell);
                    if (otherBomb != null)
                    {
                        if (chainDetonateDelay <= 0.001f) otherBomb.DetonateNow();
                        else otherBomb.ScheduleChainDetonate(chainDetonateDelay);
                    }

                    // Destroy soft obstacle & stop arm
                    if (isSoft)
                    {
                        grid.DestroySoftObstacle(cell);
                        break;
                    }
                }
            }

            // GAME_FEEL_01: Burn exposed PowerUpPickups past 0.6s grace window
            var pickups = grid.GetActivePickups();
            for (int i = pickups.Count - 1; i >= 0; i--)
            {
                var p = pickups[i];
                if (p != null && !p.IsProtectedFromBlast && blastSet.Contains(grid.WorldToGrid(p.transform.position)))
                {
                    p.BurnByExplosion();
                }
            }
        }

        private void SpawnBlastSegment(Vector2Int cell, Sprite sprite, float angleZ, int damage, SkeletonDataAsset spineVfx, int atkElement = 0, bool hitMonsters = true, UnitStats immuneUnit = null, int immuneTeamId = -1, HashSet<object> sharedHitSet = null, bool dealDamage = true)
        {
            var grid = GridManager.Instance;
            BlastEffect blast = Instantiate(blastPrefab, grid.GridToWorld(cell), Quaternion.identity);
            blast.Initialize(cell, sprite, damage, spineVfx, atkElement, hitMonsters, immuneUnit, immuneTeamId, angleZ, sharedHitSet, dealDamage);
        }
    }
}
