using Spine;
using Spine.Unity;
using UnityEngine;

namespace BoomBa.Player
{
    public enum SpineFacingDir
    {
        Down,
        Up,
        Right,
        Left
    }

    public class SpineCharacterController : MonoBehaviour
    {
        [Header("Spine Reference")]
        public SkeletonAnimation skeletonAnimation;
        public Transform visualRoot;

        [Header("Animation Names")]
        public string idleDownAnim = "Idle_Down";
        public string idleTopAnim = "Idle_Top";
        public string idleRightAnim = "Idle_Right";
        public string runDownAnim = "Run_Down";
        public string runTopAnim = "Run_Top";
        public string runRightAnim = "Run_Right";
        public string dieAnim = "Die";

        [Header("Visual Tuning")]
        public string sortingLayerName = "Characters";
        public float baseVisualYOffset = -0.35f;

        private UnitStats _stats;
        private MeshRenderer _meshRenderer;
        private SpineFacingDir _facing = SpineFacingDir.Down;
        private string _currentAnim;
        private bool _isDead;
        private bool _isBurning;
        private bool _isRidingPet;
        private bool _isJumping;
        private float _jumpOffsetY;
        private float _landingSquashTimer;
        private Vector3 _baseVisualScale = Vector3.one;

        public SpineFacingDir Facing => _facing;

        private void Awake()
        {
            _stats = GetComponent<UnitStats>();
            if (skeletonAnimation == null)
                skeletonAnimation = GetComponentInChildren<SkeletonAnimation>();

            if (skeletonAnimation != null)
            {
                if (visualRoot == null)
                    visualRoot = skeletonAnimation.transform;

                _baseVisualScale = visualRoot.localScale;
                baseVisualYOffset = visualRoot.localPosition.y;

                // Ensure URP 2D straight-alpha compatibility
                skeletonAnimation.pmaVertexColors = false;
                skeletonAnimation.Initialize(false);

                _meshRenderer = skeletonAnimation.GetComponent<MeshRenderer>();
                if (_meshRenderer != null && !string.IsNullOrEmpty(sortingLayerName))
                {
                    _meshRenderer.sortingLayerName = sortingLayerName;
                }
            }
        }

        private void OnEnable()
        {
            if (_stats != null)
                _stats.OnDied += HandleDied;
        }

        private void OnDisable()
        {
            if (_stats != null)
                _stats.OnDied -= HandleDied;
        }

        private void Start()
        {
            PlayAnimation(idleDownAnim, true);
        }

        private void LateUpdate()
        {
            if (visualRoot == null) return;

            Vector3 pos = visualRoot.localPosition;
            pos.y = baseVisualYOffset + _jumpOffsetY;
            visualRoot.localPosition = pos;

            if (_landingSquashTimer > 0f)
            {
                _landingSquashTimer = Mathf.Max(0f, _landingSquashTimer - Time.deltaTime);
                float t = _landingSquashTimer / 0.16f;
                float squash = Mathf.Sin(t * Mathf.PI) * 0.18f;
                visualRoot.localScale = new Vector3(
                    _baseVisualScale.x * (1f + squash),
                    _baseVisualScale.y * (1f - squash),
                    _baseVisualScale.z
                );
            }
            else if (!_isJumping)
            {
                visualRoot.localScale = _baseVisualScale;
            }
        }

        public void SwapSkeleton(SkeletonDataAsset newSkeletonData)
        {
            if (skeletonAnimation == null || newSkeletonData == null) return;
            skeletonAnimation.skeletonDataAsset = newSkeletonData;
            skeletonAnimation.pmaVertexColors = false;
            skeletonAnimation.Initialize(true);
            _currentAnim = null;

            _meshRenderer = skeletonAnimation.GetComponent<MeshRenderer>();
            if (_meshRenderer != null && !string.IsNullOrEmpty(sortingLayerName))
                _meshRenderer.sortingLayerName = sortingLayerName;

            PlayAnimation(ResolveAnimName(_facing, false), true);
        }

        public void SetRidingPet(bool riding)
        {
            if (_isRidingPet == riding) return;
            _isRidingPet = riding;
            _currentAnim = null;
            PlayAnimation(ResolveAnimName(_facing, false), true);
        }

        public static GameObject SpawnSpineVfx(SkeletonDataAsset vfxAsset, Vector3 worldPos, string animName, Transform parent = null, float scale = 1f, float fallbackLifetime = 1.2f)
        {
            if (vfxAsset == null) return null;
            var go = new GameObject($"SpineVFX_{vfxAsset.name}");
            if (parent != null)
            {
                go.transform.SetParent(parent, false);
                go.transform.localPosition = Vector3.zero;
            }
            else
            {
                go.transform.position = worldPos;
            }
            go.transform.localScale = new Vector3(scale, scale, 1f);

            var sk = go.AddComponent<SkeletonAnimation>();
            sk.skeletonDataAsset = vfxAsset;
            sk.pmaVertexColors = false;
            sk.loop = false;
            sk.Initialize(true);

            var mr = go.GetComponent<MeshRenderer>();
            if (mr != null)
            {
                mr.sortingLayerName = "VFX";
                mr.sortingOrder = 200;
            }

            float life = fallbackLifetime;
            if (sk.state != null && sk.skeleton != null)
            {
                var anim = !string.IsNullOrEmpty(animName) ? sk.skeleton.Data.FindAnimation(animName) : null;
                if (anim == null && sk.skeleton.Data.Animations.Count > 0)
                    anim = sk.skeleton.Data.Animations.Items[0];
                if (anim != null)
                {
                    sk.state.SetAnimation(0, anim, false);
                    life = Mathf.Clamp(anim.Duration, 0.35f, 4f);
                }
            }

            Destroy(go, life);
            return go;
        }

        private string ResolveAnimName(SpineFacingDir dir, bool moving)
        {
            string baseAnim;
            switch (dir)
            {
                case SpineFacingDir.Up:
                    baseAnim = moving ? runTopAnim : idleTopAnim;
                    break;
                case SpineFacingDir.Right:
                case SpineFacingDir.Left:
                    baseAnim = moving ? runRightAnim : idleRightAnim;
                    break;
                case SpineFacingDir.Down:
                default:
                    baseAnim = moving ? runDownAnim : idleDownAnim;
                    break;
            }

            if (_isRidingPet && skeletonAnimation != null && skeletonAnimation.skeleton != null)
            {
                string petAnim = baseAnim + "_Pet";
                if (skeletonAnimation.skeleton.Data.FindAnimation(petAnim) != null)
                    return petAnim;
            }
            return baseAnim;
        }

        public void SetBurning(bool burning)
        {
            _isBurning = burning;
            if (burning)
            {
                _currentAnim = null;
                PlayAnimation("Stunned", true);
            }
            else if (!_isDead)
            {
                _currentAnim = null;
                PlayAnimation(idleDownAnim, true);
            }
        }

        public void SetMovement(Vector2 moveDir)
        {
            if (_isDead || _isBurning || skeletonAnimation == null || !skeletonAnimation.valid)
                return;

            bool isMoving = moveDir.sqrMagnitude > 0.01f;

            if (isMoving)
            {
                if (Mathf.Abs(moveDir.x) >= Mathf.Abs(moveDir.y))
                    _facing = moveDir.x >= 0f ? SpineFacingDir.Right : SpineFacingDir.Left;
                else
                    _facing = moveDir.y >= 0f ? SpineFacingDir.Up : SpineFacingDir.Down;
            }

            ApplyFacingFlip();
            PlayAnimation(ResolveAnimName(_facing, isMoving), true);
        }

        public void SetJumpState(bool isJumping, float normalizedT, float arcHeight)
        {
            _isJumping = isJumping;
            if (isJumping)
            {
                _jumpOffsetY = Mathf.Sin(Mathf.Clamp01(normalizedT) * Mathf.PI) * arcHeight;
                if (visualRoot != null)
                {
                    float stretch = Mathf.Sin(Mathf.Clamp01(normalizedT) * Mathf.PI) * 0.12f;
                    visualRoot.localScale = new Vector3(
                        _baseVisualScale.x * (1f - stretch * 0.5f),
                        _baseVisualScale.y * (1f + stretch),
                        _baseVisualScale.z
                    );
                }
            }
            else
            {
                _jumpOffsetY = 0f;
            }
        }

        public void TriggerLandingSquash()
        {
            _landingSquashTimer = 0.16f;
        }

        public void SetTint(Color color)
        {
            if (skeletonAnimation != null && skeletonAnimation.skeleton != null)
            {
                skeletonAnimation.skeleton.R = color.r;
                skeletonAnimation.skeleton.G = color.g;
                skeletonAnimation.skeleton.B = color.b;
                skeletonAnimation.skeleton.A = color.a;
            }
        }

        public void PlayDie()
        {
            if (_isDead) return;
            _isDead = true;
            PlayAnimation(dieAnim, false);
        }

        private void HandleDied(UnitStats stats)
        {
            PlayDie();
        }

        private void ApplyFacingFlip()
        {
            if (skeletonAnimation == null || skeletonAnimation.skeleton == null) return;
            skeletonAnimation.skeleton.FlipX = (_facing == SpineFacingDir.Left);
        }

        private void PlayAnimation(string animName, bool loop)
        {
            if (skeletonAnimation == null || skeletonAnimation.state == null || skeletonAnimation.skeleton == null)
                return;
            if (_currentAnim == animName)
                return;

            Spine.Animation anim = skeletonAnimation.skeleton.Data.FindAnimation(animName);
            if (anim == null) return;

            _currentAnim = animName;
            skeletonAnimation.state.SetAnimation(0, anim, loop);
        }
    }
}
