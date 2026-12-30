using System;
using BoomBa.Bomb;
using BoomBa.Core;
using BoomBa.Data;
using BoomBa.Grid;
using BoomBa.UI;
using Spine.Unity;
using UnityEngine;

namespace BoomBa.Player
{
    public class HeroSkillController : MonoBehaviour
    {
        [Header("Catalog (6 Starter Heroes)")]
        public CharacterData[] heroCatalog;
        public FullEquipRosterCatalog fullRosterCatalog;

        [Header("Skill VFX & Sprites")]
        public SkeletonDataAsset healVfx;
        public SkeletonDataAsset shieldVfx;
        public SkeletonDataAsset berserkVfx;
        public Sprite bearTrapSprite;

        private UnitStats _stats;
        private PlayerController _player;
        private float _cooldownRemaining;
        private float _cooldownTotal = 15f;

        public float CooldownRemaining => _cooldownRemaining;
        public float CooldownTotal => _cooldownTotal;
        public bool IsReady => _cooldownRemaining <= 0f && _stats != null && _stats.IsAlive && !_stats.IsJumping && !_stats.IsFrozen;

        public event Action<CharacterData> OnHeroChanged;

        private void Awake()
        {
            _stats = GetComponent<UnitStats>();
            _player = GetComponent<PlayerController>();
        }

        private void Start()
        {
            if (GameSessionConfig.UseSessionInBattle && _stats != null && _stats.isPlayer)
            {
                SwitchHeroById(GameSessionConfig.SelectedHeroId);
                return;
            }
            if (_stats != null && _stats.characterData != null)
            {
                _cooldownTotal = Mathf.Max(1f, _stats.characterData.cooldownSec);
                OnHeroChanged?.Invoke(_stats.characterData);
            }
        }

        private void Update()
        {
            if (_cooldownRemaining > 0f)
                _cooldownRemaining = Mathf.Max(0f, _cooldownRemaining - Time.deltaTime);
        }

        public bool SwitchHeroById(int heroId)
        {
            if (heroCatalog == null || heroCatalog.Length == 0) return false;
            CharacterData target = null;
            for (int i = 0; i < heroCatalog.Length; i++)
            {
                if (heroCatalog[i] != null && heroCatalog[i].heroId == heroId)
                {
                    target = heroCatalog[i];
                    break;
                }
            }
            if (target == null) return false;

            _stats.ApplyHeroData(target);
            if (_stats.isPlayer && fullRosterCatalog != null)
            {
                var activeSkin = CosmeticBonusManager.GetActiveSkin();
                if (activeSkin != null && activeSkin.characterId == target.heroId)
                {
                    var skinSkel = fullRosterCatalog.GetHeroSkeleton(activeSkin.id);
                    if (skinSkel != null && _stats.spineAnimator != null)
                        _stats.spineAnimator.SwapSkeleton(skinSkel);
                }
            }
            _cooldownTotal = Mathf.Max(1f, target.cooldownSec);
            _cooldownRemaining = 0f;
            FloatingText.Spawn(transform.position, $"{target.characterName} ({target.skillName})", Color.white);
            OnHeroChanged?.Invoke(target);
            return true;
        }

        public bool TryActivateSkill()
        {
            if (!IsReady) return false;
            if (GameManager.Instance != null && GameManager.Instance.State != MatchState.Playing) return false;

            int heroId = _stats.heroDbId;
            switch (heroId)
            {
                case 1: // Sún Ngơ — Hồi máu (50% MaxHP của BẢN THÂN cho CẢ ĐỘI theo teamId, CD 60s)
                    AudioManager.Instance?.PlayHeal();
                    int sunHealAmt = Mathf.Max(1, Mathf.RoundToInt(_stats.MaxHp * 0.50f));
                    for (int i = 0; i < UnitStats.AllUnits.Count; i++)
                    {
                        var u = UnitStats.AllUnits[i];
                        if (u != null && u.IsAlive && u.teamId == _stats.teamId)
                        {
                            u.Heal(sunHealAmt);
                            SpineCharacterController.SpawnSpineVfx(healVfx, u.transform.position, "Buff_Heal", u.transform, 1f, 1.5f);
                        }
                    }
                    StartCooldown(60f);
                    return true;

                case 2: // Trẩu Tre — Lá chắn (giảm 95% dmg trong 4s cho CẢ ĐỘI theo teamId, CD 60s)
                    AudioManager.Instance?.PlayShield();
                    for (int i = 0; i < UnitStats.AllUnits.Count; i++)
                    {
                        var u = UnitStats.AllUnits[i];
                        if (u != null && u.IsAlive && u.teamId == _stats.teamId)
                        {
                            u.ApplyShieldBuff(0.95f, 4f);
                            FloatingText.Spawn(u.transform.position, "LÁ CHẮN 95%!", Color.cyan);
                            SpineCharacterController.SpawnSpineVfx(shieldVfx, u.transform.position, "animation", u.transform, 1f, 4f);
                        }
                    }
                    StartCooldown(60f);
                    return true;

                case 3: // Mốc Xoăn — Cuồng bạo (+50% ATK trong 15s, CD 30s)
                    _stats.ApplyBerserkBuff(1.5f, 15f);
                    AudioManager.Instance?.PlayPowerUp();
                    FloatingText.Spawn(transform.position, "CUỒNG BẠO +50%!", new Color(1f, 0.35f, 0.1f, 1f));
                    SpineCharacterController.SpawnSpineVfx(berserkVfx, transform.position, "Buff_Atk", transform, 1f, 1.8f);
                    StartCooldown(30f);
                    return true;

                case 4: // Phệ Dô — Bẫy gấu (CD 10s)
                    if (GridManager.Instance != null)
                    {
                        Vector2Int cell = GridManager.Instance.WorldToGrid(transform.position);
                        BearTrap.Spawn(_stats, cell, bearTrapSprite);
                        AudioManager.Instance?.PlayBearTrap();
                        FloatingText.Spawn(transform.position, "ĐẶT BẪY GẤU!", new Color(1f, 0.7f, 0.2f, 1f));
                        StartCooldown(10f);
                        return true;
                    }
                    return false;

                case 5: // Tí Lùn — Bật nhảy (4 ô, CD 15s)
                    if (_player != null && _player.ExecuteJumpSkill())
                    {
                        StartCooldown(15f);
                        return true;
                    }
                    return false;

                case 6: // Tiên cá — Thôi miên (vùng ảnh hưởng tồn tại 5s, 35% ATK + CHAOTIC, CD 60s)
                    AudioManager.Instance?.PlayAmulet();
                    FloatingText.Spawn(transform.position, "THÔI MIÊN 5s!", Color.magenta);
                    MermaidHypnosisZone.Spawn(_stats, transform.position, 2.5f, 5f);
                    StartCooldown(60f);
                    return true;

                case 7: // Sóc — Tốc hành (lướt thẳng 2..3 ô trống trong 0.3f, CD 15s)
                    if (_player != null && _player.ExecuteDashSkill(3, 0.3f))
                    {
                        FloatingText.Spawn(transform.position, "TỐC HÀNH!", Color.yellow);
                        StartCooldown(15f);
                        return true;
                    }
                    return false;

                default:
                    if (_player != null && _player.ExecuteJumpSkill())
                    {
                        StartCooldown(15f);
                        return true;
                    }
                    return false;
            }
        }

        public void ResetCooldown()
        {
            _cooldownRemaining = 0f;
        }

        private void StartCooldown(float fallbackCd)
        {
            _cooldownTotal = (_stats.characterData != null && _stats.characterData.cooldownSec > 0f)
                ? _stats.characterData.cooldownSec
                : fallbackCd;
            _cooldownRemaining = _cooldownTotal;
        }
    }

    public class MermaidHypnosisZone : MonoBehaviour
    {
        private UnitStats _owner;
        private float _radius = 2.5f;
        private float _remaining = 5f;
        private int _damage;
        private readonly System.Collections.Generic.HashSet<object> _hitTargets = new System.Collections.Generic.HashSet<object>();
        private static Sprite _circleSprite;

        public float RemainingTime => _remaining;
        public float Radius => _radius;

        public static MermaidHypnosisZone Spawn(UnitStats owner, Vector3 position, float radius = 2.5f, float duration = 5f)
        {
            var go = new GameObject("MermaidHypnosisZone");
            go.transform.position = new Vector3(position.x, position.y, 0f);
            var zone = go.AddComponent<MermaidHypnosisZone>();
            zone.Initialize(owner, radius, duration);
            return zone;
        }

        private void Initialize(UnitStats owner, float radius, float duration)
        {
            _owner = owner;
            _radius = Mathf.Max(0.5f, radius);
            _remaining = Mathf.Max(0.5f, duration);
            _damage = owner != null ? Mathf.Max(1, Mathf.RoundToInt(owner.AttackPower * 0.35f)) : 20;

            var sr = gameObject.AddComponent<SpriteRenderer>();
            sr.sprite = GetOrCreateCircleSprite();
            sr.color = Color.white;
            sr.sortingLayerName = "Ground";
            sr.sortingOrder = 4;
            float diameter = _radius * 2f;
            transform.localScale = new Vector3(diameter, diameter, 1f);

            CheckHits();
        }

        private void Update()
        {
            _remaining -= Time.deltaTime;
            if (_remaining <= 0f)
            {
                Destroy(gameObject);
                return;
            }
            CheckHits();
        }

        private void CheckHits()
        {
            for (int i = UnitStats.AllUnits.Count - 1; i >= 0; i--)
            {
                UnitStats target = UnitStats.AllUnits[i];
                if (target == null || target == _owner || !target.IsAlive) continue;
                if (_owner != null && target.teamId == _owner.teamId) continue;
                if (_hitTargets.Contains(target)) continue;

                if (Vector2.Distance(transform.position, target.transform.position) <= _radius)
                {
                    _hitTargets.Add(target);
                    target.TakeDamage(_damage);
                    if (UnityEngine.Random.value < 0.5f) target.ApplyChaotic(5f);
                    else target.ApplyAutoBomb(5f);
                }
            }

            for (int i = BoomBa.Monster.MonsterController.AllMonsters.Count - 1; i >= 0; i--)
            {
                var m = BoomBa.Monster.MonsterController.AllMonsters[i];
                if (m == null || !m.IsAlive) continue;
                if (_hitTargets.Contains(m)) continue;

                if (Vector2.Distance(transform.position, m.transform.position) <= _radius)
                {
                    _hitTargets.Add(m);
                    m.TakeDamage(_damage);
                    m.ApplySlow(0.55f, 5f);
                }
            }
        }

        private static Sprite GetOrCreateCircleSprite()
        {
            if (_circleSprite != null) return _circleSprite;
            const int size = 96;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            float center = (size - 1) * 0.5f;
            float maxR = size * 0.49f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float r = Vector2.Distance(new Vector2(x, y), new Vector2(center, center)) / maxR;
                    if (r < 0.84f)
                    {
                        float wave = 0.04f * Mathf.Sin(r * 18f);
                        tex.SetPixel(x, y, new Color(0.75f, 0.28f, 1f, Mathf.Clamp01(0.14f + wave)));
                    }
                    else if (r <= 1.0f)
                    {
                        float edgeT = 1f - Mathf.Abs((r - 0.92f) / 0.08f);
                        float alpha = Mathf.Clamp01(edgeT) * 0.72f;
                        tex.SetPixel(x, y, new Color(0.90f, 0.45f, 1f, alpha));
                    }
                    else
                    {
                        tex.SetPixel(x, y, Color.clear);
                    }
                }
            }
            tex.Apply();
            _circleSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
            return _circleSprite;
        }
    }
}
