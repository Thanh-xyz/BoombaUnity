using System.Collections.Generic;
using UnityEngine;

namespace BoomBa.UI
{
    public class FloatingText : MonoBehaviour
    {
        private struct RecentSpawn
        {
            public Vector3 pos;
            public float time;
        }

        private static readonly List<RecentSpawn> _recentSpawns = new List<RecentSpawn>();

        private TextMesh _textMesh;
        private TextMesh _shadowTextMesh;
        private Color _baseColor;
        private float _elapsed;
        private float _duration = 0.85f;
        private float _riseSpeed = 0.9f;

        public static FloatingText Spawn(Vector3 worldPos, string message, Color color)
        {
            float now = Time.unscaledTime;
            for (int i = _recentSpawns.Count - 1; i >= 0; i--)
            {
                if (now - _recentSpawns[i].time > 0.5f)
                    _recentSpawns.RemoveAt(i);
            }

            int count = 0;
            for (int i = 0; i < _recentSpawns.Count; i++)
            {
                if (Vector3.Distance(_recentSpawns[i].pos, worldPos) < 1.2f)
                    count++;
            }
            int overlap = Mathf.Min(4, count);
            _recentSpawns.Add(new RecentSpawn { pos = worldPos, time = now });

            var go = new GameObject($"FloatingText_{message}");
            go.transform.position = worldPos + new Vector3(0f, 0.45f + overlap * 0.42f, 0f);

            var ft = go.AddComponent<FloatingText>();
            ft.Initialize(message, color);
            return ft;
        }

        private void Initialize(string message, Color color)
        {
            _baseColor = color;
            _textMesh = gameObject.AddComponent<TextMesh>();
            _textMesh.text = message;
            _textMesh.color = color;
            _textMesh.fontSize = 44;
            _textMesh.characterSize = 0.066f;
            _textMesh.anchor = TextAnchor.MiddleCenter;
            _textMesh.alignment = TextAlignment.Center;
            _textMesh.fontStyle = FontStyle.Bold;

            var mr = GetComponent<MeshRenderer>();
            if (mr != null)
            {
                mr.sortingLayerName = "VFX";
                mr.sortingOrder = 500;
            }

            var shadowGo = new GameObject("Shadow");
            shadowGo.transform.SetParent(transform, false);
            shadowGo.transform.localPosition = new Vector3(0.03f, -0.03f, 0.01f);
            _shadowTextMesh = shadowGo.AddComponent<TextMesh>();
            _shadowTextMesh.text = message;
            _shadowTextMesh.font = _textMesh.font;
            _shadowTextMesh.color = new Color(0f, 0f, 0f, 0.85f);
            _shadowTextMesh.fontSize = _textMesh.fontSize;
            _shadowTextMesh.characterSize = _textMesh.characterSize;
            _shadowTextMesh.anchor = _textMesh.anchor;
            _shadowTextMesh.alignment = _textMesh.alignment;
            _shadowTextMesh.fontStyle = _textMesh.fontStyle;

            var smr = shadowGo.GetComponent<MeshRenderer>();
            if (smr != null)
            {
                smr.sortingLayerName = "VFX";
                smr.sortingOrder = 499;
            }
        }

        private void Update()
        {
            _elapsed += Time.deltaTime;
            transform.position += Vector3.up * (_riseSpeed * Time.deltaTime);

            float t = Mathf.Clamp01(_elapsed / _duration);
            float alpha = 1f - t * t;
            if (_textMesh != null)
            {
                Color c = _baseColor;
                c.a = alpha;
                _textMesh.color = c;
            }
            if (_shadowTextMesh != null)
            {
                _shadowTextMesh.color = new Color(0f, 0f, 0f, 0.85f * alpha);
            }

            if (_elapsed >= _duration)
            {
                Destroy(gameObject);
            }
        }
    }
}
