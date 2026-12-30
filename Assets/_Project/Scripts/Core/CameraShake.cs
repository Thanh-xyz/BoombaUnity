using UnityEngine;

namespace BoomBa.Core
{
    public class CameraShake : MonoBehaviour
    {
        public static CameraShake Instance { get; private set; }

        private Vector3 _basePosition;
        private float _shakeTimer;
        private float _shakeDuration;
        private float _shakeAmplitude;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }
            Instance = this;
            _basePosition = transform.localPosition;
        }

        public void Shake(float duration = 0.15f, float amplitude = 0.08f)
        {
            _shakeDuration = Mathf.Max(_shakeDuration, duration);
            _shakeTimer = Mathf.Max(_shakeTimer, duration);
            _shakeAmplitude = Mathf.Max(_shakeAmplitude, amplitude);
        }

        private void LateUpdate()
        {
            if (_shakeTimer > 0f)
            {
                _shakeTimer -= Time.deltaTime;
                float damper = _shakeDuration > 0f ? Mathf.Clamp01(_shakeTimer / _shakeDuration) : 0f;
                Vector2 offset = Random.insideUnitCircle * (_shakeAmplitude * damper);
                transform.localPosition = _basePosition + new Vector3(offset.x, offset.y, 0f);

                if (_shakeTimer <= 0f)
                {
                    _shakeTimer = 0f;
                    _shakeDuration = 0f;
                    _shakeAmplitude = 0f;
                    transform.localPosition = _basePosition;
                }
            }
        }
    }
}
