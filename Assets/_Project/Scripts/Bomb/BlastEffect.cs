using System.Collections.Generic;
using BoomBa.Core;
using BoomBa.Grid;
using BoomBa.Player;
using Spine.Unity;
using UnityEngine;

namespace BoomBa.Bomb
{
    public class BlastEffect : MonoBehaviour
    {
        [Header("Smooth Pop & Fade Timing")]
        public float popInDuration = 0.08f;
        public float holdDuration = 0.09f;
        public float fadeOutDuration = 0.25f;
        public float activeDamageDuration = 0.28f;

        private Vector2Int _cell;
        private int _damage;
        private int _atkElement;
        private bool _hitMonsters = true;
        private bool _dealDamage = true;
        private UnitStats _immuneUnit;
        private int _immuneTeamId = -1;
        private float _elapsed;
        private float _totalLife = 0.42f;
        private SpriteRenderer _sr;
        private SkeletonAnimation _spineAnim;
        private Vector3 _targetScale;
        private bool _usingSpine;
        private HashSet<object> _sharedHitSet;
        private GridManager _dangerGrid;
        private readonly Vector2Int[] _dangerCell = new Vector2Int[1];

        public void Initialize(Vector2Int cell, Sprite sprite, int damage, SkeletonDataAsset spineVfx = null, int atkElement = 0, bool hitMonsters = true, UnitStats immuneUnit = null, int immuneTeamId = -1, float angleZ = 0f, HashSet<object> sharedHitSet = null, bool dealDamage = true)
        {
            _cell = cell;
            _damage = damage;
            _atkElement = atkElement;
            _hitMonsters = hitMonsters;
            _dealDamage = dealDamage;
            _immuneUnit = immuneUnit;
            _immuneTeamId = immuneTeamId;
            _sharedHitSet = sharedHitSet ?? new HashSet<object>();
            _totalLife = popInDuration + holdDuration + fadeOutDuration;

            // PVP_FIX_02: When Spine explosion VFX is present, render full-tile Spine (1.55x) and hide boxy fallback SpriteRenderer
            _sr = GetComponent<SpriteRenderer>();
            if (spineVfx != null)
            {
                _usingSpine = true;
                if (_sr != null) _sr.enabled = false;

                transform.rotation = Quaternion.identity;
                _targetScale = transform.localScale;

                var vfxGo = new GameObject("SpineExplosion");
                vfxGo.transform.SetParent(transform, false);
                vfxGo.transform.localPosition = Vector3.zero;
                vfxGo.transform.localRotation = Quaternion.identity;
                vfxGo.transform.localScale = new Vector3(1.55f, 1.55f, 1f);

                _spineAnim = vfxGo.AddComponent<SkeletonAnimation>();
                _spineAnim.skeletonDataAsset = spineVfx;
                _spineAnim.pmaVertexColors = false;
                _spineAnim.loop = false;
                _spineAnim.Initialize(true);

                var mr = vfxGo.GetComponent<MeshRenderer>();
                if (mr != null)
                {
                    mr.sortingLayerName = "VFX";
                    mr.sortingOrder = 105;
                }

                if (_spineAnim.state != null && _spineAnim.skeleton != null)
                {
                    var anim = _spineAnim.skeleton.Data.FindAnimation("animation");
                    if (anim == null && _spineAnim.skeleton.Data.Animations.Count > 0)
                        anim = _spineAnim.skeleton.Data.Animations.Items[0];

                    if (anim != null)
                    {
                        _spineAnim.state.SetAnimation(0, anim, false);
                        _totalLife = Mathf.Clamp(anim.Duration, 0.35f, 1.0f);
                    }
                }
            }
            else
            {
                _usingSpine = false;
                if (_sr == null) _sr = gameObject.AddComponent<SpriteRenderer>();
                _sr.enabled = true;
                if (sprite != null) _sr.sprite = sprite;
                _sr.sortingLayerName = "VFX";
                _sr.sortingOrder = 100;
                transform.rotation = Quaternion.Euler(0f, 0f, angleZ);

                _targetScale = transform.localScale;
                transform.localScale = _targetScale * 0.2f;
            }

            if (_dealDamage && GridManager.Instance != null)
            {
                _dangerGrid = GridManager.Instance;
                _dangerCell[0] = _cell;
                _dangerGrid.AddDangerCells(_dangerCell);
            }
            CheckUnitHits();
        }

        private void Update()
        {
            _elapsed += Time.deltaTime;

            if (_elapsed <= activeDamageDuration)
            {
                CheckUnitHits();
            }
            else
            {
                ReleaseDanger();
            }

            if (!_usingSpine)
            {
                if (_elapsed < popInDuration)
                {
                    float t = Mathf.Clamp01(_elapsed / popInDuration);
                    float eased = 1f - Mathf.Pow(1f - t, 3f);
                    transform.localScale = Vector3.Lerp(_targetScale * 0.2f, _targetScale, eased);
                }
                else
                {
                    transform.localScale = _targetScale;
                }

                if (_sr != null)
                {
                    float fadeStart = popInDuration + holdDuration;
                    if (_elapsed >= fadeStart)
                    {
                        float ft = Mathf.Clamp01((_elapsed - fadeStart) / fadeOutDuration);
                        _sr.color = new Color(1f, 1f, 1f, 1f - ft);
                    }
                    else
                    {
                        _sr.color = Color.white;
                    }
                }
            }

            if (_elapsed >= _totalLife)
            {
                Destroy(gameObject);
            }
        }

        private void CheckUnitHits()
        {
            if (!_dealDamage || !GameManager.CanResolveHazards) return;
            var grid = GridManager.Instance;
            if (grid == null) return;

            for (int i = UnitStats.AllUnits.Count - 1; i >= 0; i--)
            {
                UnitStats unit = UnitStats.AllUnits[i];
                if (unit == null || !unit.IsAlive || unit.IsJumping) continue;
                if (unit == _immuneUnit || (_immuneTeamId >= 0 && unit.teamId == _immuneTeamId)) continue;

                Vector2Int unitCell = grid.WorldToGrid(unit.transform.position);
                if (unitCell == _cell)
                {
                    if (_sharedHitSet != null && !_sharedHitSet.Add(unit)) continue;
                    unit.TakeDamage(_damage);
                }
            }

            // Also damage Spine monsters on this cell (P05) when hitMonsters == true
            if (_hitMonsters)
            {
                for (int i = BoomBa.Monster.MonsterController.AllMonsters.Count - 1; i >= 0; i--)
                {
                    var monster = BoomBa.Monster.MonsterController.AllMonsters[i];
                    if (monster == null || !monster.IsAlive) continue;
                    if (grid.WorldToGrid(monster.transform.position) == _cell)
                    {
                        if (_sharedHitSet != null && !_sharedHitSet.Add(monster)) continue;
                        monster.TakeDamage(_damage, _atkElement);
                    }
                }
            }
        }

        private void ReleaseDanger()
        {
            if (_dangerGrid != null) _dangerGrid.RemoveDangerCells(_dangerCell);
            _dangerGrid = null;
        }

        private void OnDestroy() => ReleaseDanger();
    }
}
