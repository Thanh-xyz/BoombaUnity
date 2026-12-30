using UnityEngine;

namespace BoomBa.Player
{
    public class CharacterVisualAnimator : MonoBehaviour
    {
        [Header("References")]
        public SpriteRenderer spriteRenderer;
        public Transform shadowTransform;
        public ParticleSystem dustParticles;

        [Header("Idle Breathing")]
        public float idleBreathSpeed = 3.5f;
        public float idleBreathAmount = 0.03f;

        [Header("Walk Procedural Motion")]
        public float walkCycleSpeed = 14f;
        public float walkBobHeight = 0.08f;
        public float walkTiltAngle = 5f;
        public float walkSquashAmount = 0.05f;

        [Header("Jump Arc")]
        public AnimationCurve jumpHeightCurve = new AnimationCurve(
            new Keyframe(0f, 0f, 0f, 4f),
            new Keyframe(0.5f, 1f, 0f, 0f),
            new Keyframe(1f, 0f, -4f, 0f)
        );
        public float jumpApexScaleBoost = 0.22f;

        private Vector3 _baseLocalPos;
        private Vector3 _baseLocalScale;
        private Vector3 _baseShadowScale;
        private float _walkTime;
        private bool _isWalking;
        private bool _isJumping;
        private float _jumpProgress;
        private float _jumpArcHeight = 0.85f;

        private void Awake()
        {
            if (spriteRenderer == null)
                spriteRenderer = GetComponent<SpriteRenderer>();

            _baseLocalPos = transform.localPosition;
            _baseLocalScale = transform.localScale;
            if (shadowTransform != null)
                _baseShadowScale = shadowTransform.localScale;
        }

        public void SetMovement(Vector2 velocity)
        {
            _isWalking = velocity.sqrMagnitude > 0.04f;

            if (Mathf.Abs(velocity.x) > 0.05f && spriteRenderer != null)
            {
                spriteRenderer.flipX = velocity.x < 0f;
            }

            UpdateDustEmission(_isWalking && !_isJumping);
        }

        public void SetJumpState(bool jumping, float normalizedProgress = 0f, float arcHeight = 0.85f)
        {
            _isJumping = jumping;
            _jumpProgress = Mathf.Clamp01(normalizedProgress);
            _jumpArcHeight = arcHeight;

            if (jumping)
            {
                UpdateDustEmission(false);
            }
        }

        private void UpdateDustEmission(bool active)
        {
            if (dustParticles == null) return;
            var emission = dustParticles.emission;
            emission.enabled = active;
        }

        private void LateUpdate()
        {
            if (_isJumping)
            {
                float arc = jumpHeightCurve.Evaluate(_jumpProgress);
                transform.localPosition = _baseLocalPos + new Vector3(0f, arc * _jumpArcHeight, 0f);
                transform.localRotation = Quaternion.identity;
                transform.localScale = _baseLocalScale * (1f + arc * jumpApexScaleBoost);

                if (shadowTransform != null)
                {
                    float shadowFactor = Mathf.Lerp(1f, 0.55f, arc);
                    shadowTransform.localScale = _baseShadowScale * shadowFactor;
                }
                return;
            }

            if (shadowTransform != null)
            {
                shadowTransform.localScale = _baseShadowScale;
            }

            if (_isWalking)
            {
                _walkTime += Time.deltaTime * walkCycleSpeed;
                float sinVal = Mathf.Sin(_walkTime);
                float bob = Mathf.Abs(sinVal) * walkBobHeight;
                float tilt = sinVal * walkTiltAngle;
                float squash = Mathf.Cos(_walkTime * 2f) * walkSquashAmount;

                transform.localPosition = _baseLocalPos + new Vector3(0f, bob, 0f);
                transform.localRotation = Quaternion.Euler(0f, 0f, tilt);
                transform.localScale = new Vector3(
                    _baseLocalScale.x * (1f - squash * 0.6f),
                    _baseLocalScale.y * (1f + squash),
                    _baseLocalScale.z
                );
            }
            else
            {
                _walkTime = 0f;
                float breath = Mathf.Sin(Time.time * idleBreathSpeed) * idleBreathAmount;
                transform.localPosition = Vector3.Lerp(transform.localPosition, _baseLocalPos, Time.deltaTime * 15f);
                transform.localRotation = Quaternion.Lerp(transform.localRotation, Quaternion.identity, Time.deltaTime * 15f);
                transform.localScale = new Vector3(
                    _baseLocalScale.x * (1f - breath * 0.4f),
                    _baseLocalScale.y * (1f + breath),
                    _baseLocalScale.z
                );
            }
        }
    }
}
