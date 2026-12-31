# PACK_71 (M5-01) — Bomb element explosion mapping

- Added `BombManager.ResolveExplosivePrefabId(int)` with the APK mapping: `0..5 → [1, 5, 6, 7, 1, 8]`; unknown types resolve to `1`.
- Explosion VFX selection now resolves the bomb type to its prefab ID before selecting the skeleton. It preserves the established `elementExplosionVfx` order `[Water, Metal, Wood, Earth]` and supports an optional fifth slot for special Water (ID 8), falling back to the Water slot when that slot is absent.
- `BlastEffect` continues to initialize the already-selected `SkeletonDataAsset`; its rendering and animation behavior do not depend on the prefab ID.
