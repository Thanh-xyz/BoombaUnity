using System.Collections;
using System.Collections.Generic;
using BoomBa.Bomb;
using BoomBa.Core;
using BoomBa.Grid;
using BoomBa.Player;
using BoomBa.UI;
using Spine.Unity;
using UnityEngine;

namespace BoomBa.Monster
{
    public class BossController : MonsterController
    {
        public static BossController ActiveBoss { get; private set; }

        [Header("Boss Phases (BossController.cs)")]
        public string bossDisplayName = "Boss";
        public float shieldInterval = 12f;
        public float shieldDuration = 3f;
        public float attackInterval = 5f;
        public SkeletonDataAsset shieldVfxAsset;

        private float _shieldCooldownTimer;
        private float _shieldActiveTimer;
        private float _attackCooldownTimer;
        private GameObject _shieldVfxInstance;

        private readonly List<GameObject> _telegraphObjects = new List<GameObject>();
        private List<Vector2Int> _telegraphCells;
        private static Sprite _telegraphSprite;

        public bool IsImmortalShielded => _shieldActiveTimer > 0f;
        public bool IsEnraged { get; private set; }
        public int ActiveTelegraphCount => _telegraphObjects.Count;

        private static readonly Color BlockColor = new Color(1f, 0.80f, 0.20f, 1f);  // #FFCC33
        private static readonly Color EnrageTint = new Color(1f, 0.55f, 0.45f, 1f);

        protected override void OnEnable()
        {
            base.OnEnable();
            ActiveBoss = this;
        }

        protected override void OnDisable()
        {
            ClearTelegraph();
            base.OnDisable();
            if (ActiveBoss == this) ActiveBoss = null;
        }

        public void InitializeBoss(int id, string displayName, SkeletonDataAsset skelData, Vector2Int spawnCell, int hp, int atk, SkeletonDataAsset shieldVfx)
        {
            bossDisplayName = string.IsNullOrEmpty(displayName) ? $"Boss #{id}" : displayName;
            shieldVfxAsset = shieldVfx;
            moveSpeed = 1.65f;
            _shieldCooldownTimer = 6f;
            _attackCooldownTimer = 4f;
            IsEnraged = false;

            base.Initialize(id, skelData, spawnCell, hp, atk);

            if (_spine != null)
                _spine.transform.localScale = new Vector3(1.35f, 1.35f, 1f);
        }

        protected override void Update()
        {
            base.Update();
            if (_isDead) return;

            // BATTLE_03: Persistent enrage tint (overrides MonsterController's white reset)
            if (IsEnraged && _redFlashTimer <= 0f && _freezeTimer <= 0f && _spine != null && _spine.skeleton != null)
            {
                _spine.skeleton.SetColor(EnrageTint);
            }

            // Pulse active telegraph red squares
            if (_telegraphObjects.Count > 0)
            {
                float alpha = 0.28f + Mathf.PingPong(Time.time * 4.5f, 0.34f);
                Color tc = new Color(1f, 0.165f, 0.165f, alpha); // #FF2A2A
                for (int i = 0; i < _telegraphObjects.Count; i++)
                {
                    if (_telegraphObjects[i] != null)
                    {
                        var sr = _telegraphObjects[i].GetComponent<SpriteRenderer>();
                        if (sr != null) sr.color = tc;
                    }
                }
            }

            if (GameManager.Instance != null && GameManager.Instance.State != MatchState.Playing) return;

            float dt = Time.deltaTime;

            // Phase 1: Periodic Immortal Shield
            if (_shieldActiveTimer > 0f)
            {
                _shieldActiveTimer -= dt;
                if (_shieldActiveTimer <= 0f)
                {
                    if (_shieldVfxInstance != null) Destroy(_shieldVfxInstance);
                    _shieldCooldownTimer = shieldInterval;
                }
            }
            else
            {
                _shieldCooldownTimer -= dt;
                if (_shieldCooldownTimer <= 0f)
                {
                    ActivateImmortalShield();
                }
            }

            // Phase 2: Periodic Boss Attack (lockMove until animation ends)
            if (!_lockMove)
            {
                _attackCooldownTimer -= dt;
                if (_attackCooldownTimer <= 0f)
                {
                    _attackCooldownTimer = attackInterval;
                    StartCoroutine(BossAttackRoutine());
                }
            }
        }

        public void TriggerAttackNow()
        {
            if (_isDead || _lockMove) return;
            _attackCooldownTimer = attackInterval;
            StartCoroutine(BossAttackRoutine());
        }

        public void ActivateImmortalShield()
        {
            _shieldActiveTimer = shieldDuration;
            if (_shieldVfxInstance != null) Destroy(_shieldVfxInstance);
            if (shieldVfxAsset != null)
            {
                _shieldVfxInstance = SpineCharacterController.SpawnSpineVfx(shieldVfxAsset, transform.position, "animation", transform, 1.3f, shieldDuration);
            }
            FloatingText.Spawn(transform.position + Vector3.up * 0.5f, "KHIÊN BẤT TỬ!", BlockColor);
        }

        private void EnterEnrage()
        {
            IsEnraged = true;
            attackInterval = Mathf.Max(2.5f, attackInterval * 0.65f);
            moveSpeed *= 1.25f;
            AudioManager.Instance?.PlayAlert();
            if (_spine != null && _spine.skeleton != null)
                _spine.skeleton.SetColor(EnrageTint);
            FloatingText.Spawn(transform.position + Vector3.up * 0.7f, "CUỒNG NỘ!", new Color(1f, 0.25f, 0.15f, 1f));
            BattleHUD.Instance?.PushKillFeed($"{bossDisplayName} ĐÃ CUỒNG NỘ!");
        }

        private static Sprite GetOrCreateTelegraphSprite()
        {
            if (_telegraphSprite != null) return _telegraphSprite;
            var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            var px = new Color[] { Color.white, Color.white, Color.white, Color.white };
            tex.SetPixels(px);
            tex.Apply();
            _telegraphSprite = Sprite.Create(tex, new Rect(0, 0, 2, 2), new Vector2(0.5f, 0.5f), 2f);
            return _telegraphSprite;
        }

        private void ShowTelegraph(List<Vector2Int> cells)
        {
            ClearTelegraph();
            if (cells == null || cells.Count == 0 || GridManager.Instance == null) return;
            _telegraphCells = new List<Vector2Int>(cells);
            GridManager.Instance.AddDangerCells(_telegraphCells);

            Sprite sp = GetOrCreateTelegraphSprite();
            for (int i = 0; i < _telegraphCells.Count; i++)
            {
                var go = new GameObject($"BossTelegraph_{i}");
                go.transform.position = GridManager.Instance.GridToWorld(_telegraphCells[i]);
                go.transform.localScale = Vector3.one * (GridManager.Instance.cellSize * 0.92f);
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = sp;
                sr.color = new Color(1f, 0.165f, 0.165f, 0.42f); // #FF2A2A
                sr.sortingLayerName = "Ground";
                sr.sortingOrder = 10;
                _telegraphObjects.Add(go);
            }
        }

        public void ClearTelegraph()
        {
            for (int i = 0; i < _telegraphObjects.Count; i++)
                if (_telegraphObjects[i] != null) Destroy(_telegraphObjects[i]);
            _telegraphObjects.Clear();

            if (_telegraphCells != null && _telegraphCells.Count > 0 && GridManager.Instance != null)
                GridManager.Instance.RemoveDangerCells(_telegraphCells);
            _telegraphCells = null;
        }

        private IEnumerator BossAttackRoutine()
        {
            _lockMove = true;
            if (_spine != null && _spine.skeleton != null)
            {
                string[] candidates = { "Attack", "Attack_Down", "Attack_Right", "Attack_Top" };
                Spine.Animation chosen = null;
                foreach (var c in candidates)
                {
                    chosen = _spine.skeleton.Data.FindAnimation(c);
                    if (chosen != null) break;
                }
                if (chosen != null)
                {
                    _currentAnim = chosen.Name;
                    _spine.state.SetAnimation(0, chosen, false);
                }
            }

            int range = IsEnraged ? 3 : 2;
            Vector2Int cell = GridManager.Instance != null ? GridManager.Instance.WorldToGrid(transform.position) : Vector2Int.zero;
            if (GridManager.Instance != null)
            {
                var cells = GridManager.Instance.ComputeBlastCells(cell, range);
                ShowTelegraph(cells);
            }

            float telegraphDur = IsEnraged ? 0.42f : 0.55f;
            yield return new WaitForSeconds(telegraphDur);

            ClearTelegraph();

            // Spawn warning radial blast around Boss (hitMonsters: false so Boss never hurts itself or fellow monsters)
            if (!_isDead && GridManager.Instance != null && BombManager.Instance != null)
            {
                int dmg = IsEnraged ? Mathf.RoundToInt(attackDamage * 1.25f) : attackDamage;
                BombManager.Instance.SpawnCrossExplosion(cell, range, dmg, hitMonsters: false);
            }

            yield return new WaitForSeconds(0.25f);
            _lockMove = false;
            _currentAnim = null;
        }

        public override void TakeDamage(int amount, int atkElement = 0)
        {
            if (_isDead || _hitCooldown > 0f) return;

            if (IsImmortalShielded)
            {
                _hitCooldown = 0.35f;
                _redFlashTimer = 0.5f;
                AudioManager.Instance?.PlayShield();
                FloatingText.Spawn(transform.position + Vector3.up * 0.4f, "Block", BlockColor);
                return;
            }

            int hpBefore = _currentHp;
            base.TakeDamage(amount, atkElement);
            int dealt = Mathf.Max(0, hpBefore - _currentHp);
            if (dealt > 0 && GameSessionConfig.UseSessionInBattle && GameSessionConfig.SelectedCampaignStageId == 200)
                WorldBossManager.AddSessionDamage(dealt);

            if (!_isDead && !IsEnraged && maxHp > 0 && _currentHp <= maxHp * 0.5f)
            {
                EnterEnrage();
            }

            if (_isDead)
            {
                ClearTelegraph();
                if (_shieldVfxInstance != null) Destroy(_shieldVfxInstance);
            }
        }
    }
}
