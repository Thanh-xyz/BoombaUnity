using UnityEngine;

namespace BoomBa.Player
{
    public class CharacterRigAnimator : MonoBehaviour
    {
        [Header("Rig Hierarchy References")]
        public Transform shadowTransform;
        public Transform rigRoot;
        public Transform footL;
        public Transform footR;
        public Transform body;
        public Transform handL;
        public Transform handR;
        public Transform head;
        public ParticleSystem footstepDust;

        [Header("Idle Settings")]
        public float idleBreathHz = 2.4f;
        public float idleBreathScaleY = 0.025f;
        public float idleHandSwayAngle = 4f;

        [Header("Walk Settings (60 FPS Procedural Rig)")]
        public float walkCycleSpeed = 14f;
        public float footLiftHeight = 0.09f;
        public float footStrideHorizontal = 0.075f;
        public float footStrideVertical = 0.045f;
        public float handSwingAngle = 22f;
        public float handStridePush = 0.028f;
        public float bodyBobHeight = 0.05f;
        public float bodyLeanAngle = 4f;
        public float headPhaseLagRad = 0.35f;
        public float headTiltAngle = 3.5f;
        public float transitionLerpSpeed = 14f;

        [Header("Jump & Landing Squash")]
        public AnimationCurve jumpArcCurve = new AnimationCurve(
            new Keyframe(0f, 0f, 0f, 4f),
            new Keyframe(0.5f, 1f, 0f, 0f),
            new Keyframe(1f, 0f, -4f, 0f)
        );
        public float landingSquashDuration = 0.12f;

        // Rest local positions captured in Awake
        private Vector3 _rigRootRestPos;
        private Vector3 _shadowRestScale;
        private Vector3 _footLRestPos;
        private Vector3 _footRRestPos;
        private Vector3 _bodyRestPos;
        private Vector3 _handLRestPos;
        private Vector3 _handRRestPos;
        private Vector3 _headRestPos;

        private Vector2 _velocity;
        private float _facingSign = 1f;
        private float _currentScaleX = 1f;
        private float _walkBlend;
        private float _walkPhase;
        private float _prevSinCycle;
        private bool _isJumping;
        private float _jumpProgress;
        private float _jumpArcHeight = 0.9f;
        private float _landingSquashTimer;

        private void Awake()
        {
            if (rigRoot != null) _rigRootRestPos = rigRoot.localPosition;
            if (shadowTransform != null) _shadowRestScale = shadowTransform.localScale;
            if (footL != null) _footLRestPos = footL.localPosition;
            if (footR != null) _footRRestPos = footR.localPosition;
            if (body != null) _bodyRestPos = body.localPosition;
            if (handL != null) _handLRestPos = handL.localPosition;
            if (handR != null) _handRRestPos = handR.localPosition;
            if (head != null) _headRestPos = head.localPosition;
        }

        public void SetMovement(Vector2 velocity)
        {
            _velocity = velocity;
            if (Mathf.Abs(velocity.x) > 0.08f)
            {
                _facingSign = velocity.x < 0f ? -1f : 1f;
            }
        }

        public void SetJumpState(bool isJumping, float normalizedProgress = 0f, float arcHeight = 0.9f)
        {
            _isJumping = isJumping;
            _jumpProgress = Mathf.Clamp01(normalizedProgress);
            _jumpArcHeight = arcHeight;
        }

        public void TriggerLandingSquash()
        {
            _landingSquashTimer = landingSquashDuration;
            if (footstepDust != null)
            {
                footstepDust.Emit(6);
            }
        }

        private void LateUpdate()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f) return;

            bool isWalking = !_isJumping && _velocity.sqrMagnitude > 0.04f;
            _walkBlend = Mathf.Lerp(_walkBlend, isWalking ? 1f : 0f, dt * transitionLerpSpeed);

            // Smooth horizontal facing flip on RigRoot
            _currentScaleX = Mathf.Lerp(_currentScaleX, _facingSign, dt * 18f);
            float scaleSign = Mathf.Abs(_currentScaleX) < 0.05f ? _facingSign * 0.05f : _currentScaleX;

            // Landing squash recovery (1.18, 0.82) -> (1, 1) over 0.12s
            Vector2 squashScale = Vector2.one;
            if (_landingSquashTimer > 0f)
            {
                _landingSquashTimer = Mathf.Max(0f, _landingSquashTimer - dt);
                float t = 1f - (_landingSquashTimer / Mathf.Max(0.001f, landingSquashDuration));
                float eased = 1f - Mathf.Pow(1f - t, 2f);
                squashScale.x = Mathf.Lerp(1.18f, 1f, eased);
                squashScale.y = Mathf.Lerp(0.82f, 1f, eased);
            }

            if (_isJumping)
            {
                UpdateJumpPose(dt, scaleSign);
                return;
            }

            // Reset shadow & RigRoot height when grounded
            if (shadowTransform != null)
            {
                shadowTransform.localScale = Vector3.Lerp(shadowTransform.localScale, _shadowRestScale, dt * 16f);
            }
            if (rigRoot != null)
            {
                rigRoot.localPosition = Vector3.Lerp(rigRoot.localPosition, _rigRootRestPos, dt * 18f);
                rigRoot.localScale = new Vector3(scaleSign * squashScale.x, squashScale.y, 1f);
            }

            // Advance walk cycle
            if (isWalking)
            {
                float sinPrev = _prevSinCycle;
                _walkPhase += dt * walkCycleSpeed;
                float sinNow = Mathf.Sin(_walkPhase);

                // Emit 2-3 dust particles when each footstep touches ground (zero-crossing downward / upward)
                if ((sinPrev > 0f && sinNow <= 0f) || (sinPrev < 0f && sinNow >= 0f))
                {
                    if (footstepDust != null) footstepDust.Emit(Random.Range(2, 4));
                }
                _prevSinCycle = sinNow;
            }
            else
            {
                _prevSinCycle = 0f;
            }

            // --- Compute Idle & Walk blended transforms ---
            float idlePhase = Time.time * idleBreathHz * Mathf.PI * 2f;
            float idleBreath = Mathf.Sin(idlePhase) * idleBreathScaleY;
            float idleHandSway = Mathf.Sin(idlePhase * 0.5f) * idleHandSwayAngle;

            float sinCycle = Mathf.Sin(_walkPhase);
            float cosCycle = Mathf.Cos(_walkPhase);
            float sinOpp = Mathf.Sin(_walkPhase + Mathf.PI);
            float cosOpp = Mathf.Cos(_walkPhase + Mathf.PI);

            bool movingHoriz = Mathf.Abs(_velocity.x) >= Mathf.Abs(_velocity.y);
            float strideXScale = movingHoriz ? footStrideHorizontal : 0.015f;
            float strideYScale = movingHoriz ? 0.012f : footStrideVertical;

            // 1. Feet (opposite phase elliptical stride)
            Vector3 footLTarget = _footLRestPos + new Vector3(
                cosCycle * strideXScale,
                Mathf.Max(0f, sinCycle) * footLiftHeight + sinCycle * strideYScale,
                0f
            ) * _walkBlend;
            Vector3 footRTarget = _footRRestPos + new Vector3(
                cosOpp * strideXScale,
                Mathf.Max(0f, sinOpp) * footLiftHeight + sinOpp * strideYScale,
                0f
            ) * _walkBlend;

            if (footL != null)
            {
                footL.localPosition = Vector3.Lerp(footL.localPosition, footLTarget, dt * 22f);
                footL.localRotation = Quaternion.Lerp(footL.localRotation, Quaternion.Euler(0f, 0f, -cosCycle * 10f * _walkBlend), dt * 18f);
            }
            if (footR != null)
            {
                footR.localPosition = Vector3.Lerp(footR.localPosition, footRTarget, dt * 22f);
                footR.localRotation = Quaternion.Lerp(footR.localRotation, Quaternion.Euler(0f, 0f, -cosOpp * 10f * _walkBlend), dt * 18f);
            }

            // 2. Body (double-step bob + subtle forward lean + idle breath)
            float bodyBob = Mathf.Abs(sinCycle) * bodyBobHeight * _walkBlend;
            float leanDir = movingHoriz ? -1f : (Mathf.Sign(_velocity.y) * 0.35f);
            float bodyTilt = (leanDir * bodyLeanAngle + sinCycle * 1.5f) * _walkBlend;
            float bodyScaleY = 1f + idleBreath * (1f - _walkBlend) + (Mathf.Cos(_walkPhase * 2f) * 0.025f * _walkBlend);

            if (body != null)
            {
                body.localPosition = Vector3.Lerp(body.localPosition, _bodyRestPos + new Vector3(0f, bodyBob, 0f), dt * 20f);
                body.localRotation = Quaternion.Lerp(body.localRotation, Quaternion.Euler(0f, 0f, bodyTilt), dt * 16f);
                body.localScale = new Vector3(1f - (bodyScaleY - 1f) * 0.45f, bodyScaleY, 1f);
            }

            // 3. Hands (opposite phase to same-side foot -> Left hand swings with Right foot)
            float handLAngle = Mathf.Lerp(idleHandSway, sinOpp * handSwingAngle, _walkBlend);
            float handRAngle = Mathf.Lerp(-idleHandSway, sinCycle * handSwingAngle, _walkBlend);
            Vector3 handLPos = _handLRestPos + new Vector3(cosOpp * handStridePush, Mathf.Abs(sinOpp) * 0.015f, 0f) * _walkBlend;
            Vector3 handRPos = _handRRestPos + new Vector3(cosCycle * handStridePush, Mathf.Abs(sinCycle) * 0.015f, 0f) * _walkBlend;

            if (handL != null)
            {
                handL.localPosition = Vector3.Lerp(handL.localPosition, handLPos, dt * 20f);
                handL.localRotation = Quaternion.Lerp(handL.localRotation, Quaternion.Euler(0f, 0f, handLAngle), dt * 20f);
            }
            if (handR != null)
            {
                handR.localPosition = Vector3.Lerp(handR.localPosition, handRPos, dt * 20f);
                handR.localRotation = Quaternion.Lerp(handR.localRotation, Quaternion.Euler(0f, 0f, handRAngle), dt * 20f);
            }

            // 4. Head (secondary motion: 0.35 rad phase lag + gentle tilt + idle breath)
            float headLagSin = Mathf.Sin(_walkPhase - headPhaseLagRad);
            float headBob = Mathf.Abs(headLagSin) * (bodyBobHeight * 0.65f) * _walkBlend;
            float headTilt = headLagSin * headTiltAngle * _walkBlend;
            float headScaleY = 1f + idleBreath * 0.85f * (1f - _walkBlend);

            if (head != null)
            {
                head.localPosition = Vector3.Lerp(head.localPosition, _headRestPos + new Vector3(0f, headBob, 0f), dt * 18f);
                head.localRotation = Quaternion.Lerp(head.localRotation, Quaternion.Euler(0f, 0f, headTilt), dt * 16f);
                head.localScale = new Vector3(1f - (headScaleY - 1f) * 0.35f, headScaleY, 1f);
            }
        }

        private void UpdateJumpPose(float dt, float scaleSign)
        {
            float arc = jumpArcCurve.Evaluate(_jumpProgress);

            if (rigRoot != null)
            {
                rigRoot.localPosition = _rigRootRestPos + new Vector3(0f, arc * _jumpArcHeight, 0f);
                float airScale = 1f + arc * 0.18f;
                rigRoot.localScale = new Vector3(scaleSign * airScale, airScale, 1f);
            }

            // Shadow stays on ground and shrinks inversely with height
            if (shadowTransform != null)
            {
                float shadowFactor = Mathf.Lerp(1f, 0.45f, arc);
                shadowTransform.localScale = _shadowRestScale * shadowFactor;
            }

            // Mid-air pose: tuck both feet up slightly, raise both hands ±45°
            if (footL != null)
            {
                footL.localPosition = Vector3.Lerp(footL.localPosition, _footLRestPos + new Vector3(-0.02f, 0.08f, 0f), dt * 18f);
                footL.localRotation = Quaternion.Lerp(footL.localRotation, Quaternion.Euler(0f, 0f, 18f), dt * 18f);
            }
            if (footR != null)
            {
                footR.localPosition = Vector3.Lerp(footR.localPosition, _footRRestPos + new Vector3(0.02f, 0.08f, 0f), dt * 18f);
                footR.localRotation = Quaternion.Lerp(footR.localRotation, Quaternion.Euler(0f, 0f, -18f), dt * 18f);
            }
            if (handL != null)
            {
                handL.localRotation = Quaternion.Lerp(handL.localRotation, Quaternion.Euler(0f, 0f, -45f), dt * 18f);
            }
            if (handR != null)
            {
                handR.localRotation = Quaternion.Lerp(handR.localRotation, Quaternion.Euler(0f, 0f, 45f), dt * 18f);
            }
            if (body != null)
            {
                body.localPosition = Vector3.Lerp(body.localPosition, _bodyRestPos, dt * 16f);
                body.localRotation = Quaternion.Lerp(body.localRotation, Quaternion.identity, dt * 16f);
                body.localScale = Vector3.one;
            }
            if (head != null)
            {
                head.localPosition = Vector3.Lerp(head.localPosition, _headRestPos, dt * 16f);
                head.localRotation = Quaternion.Lerp(head.localRotation, Quaternion.identity, dt * 16f);
                head.localScale = Vector3.one;
            }
        }
    }
}
