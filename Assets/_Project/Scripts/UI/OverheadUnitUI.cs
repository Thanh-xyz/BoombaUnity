using BoomBa.Core;
using BoomBa.Player;
using UnityEngine;

namespace BoomBa.UI
{
    public class OverheadUnitUI : MonoBehaviour
    {
        public Sprite footCircleSprite;
        public float yOffset = 0.92f;
        public float barWidth = 0.86f;
        public float barHeight = 0.11f;

        private UnitStats _stats;
        private GameObject _rootGo;
        private TextMesh _nameText;
        private Transform _hpFillTransform;
        private SpriteRenderer _hpFillSr;
        private GameObject _footRingGo;

        private static Sprite _whitePixelSprite;

        private static Sprite GetWhitePixelSprite()
        {
            if (_whitePixelSprite != null) return _whitePixelSprite;
            var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            tex.SetPixels(new[] { Color.white, Color.white, Color.white, Color.white });
            tex.Apply();
            _whitePixelSprite = Sprite.Create(tex, new Rect(0, 0, 2, 2), new Vector2(0.5f, 0.5f), 2f);
            return _whitePixelSprite;
        }

        private void Start()
        {
            _stats = GetComponent<UnitStats>();
            if (_stats == null) return;

            BuildOverheadBar();
            if (_stats.isPlayer)
                BuildFootRing();

            _stats.OnStatsChanged += RefreshUI;
            RefreshUI(_stats);
        }

        private void OnDestroy()
        {
            if (_stats != null) _stats.OnStatsChanged -= RefreshUI;
        }

        private void BuildOverheadBar()
        {
            _rootGo = new GameObject("OverheadUI");
            _rootGo.transform.SetParent(transform, false);
            _rootGo.transform.localPosition = new Vector3(0f, yOffset, 0f);

            // Name text (white bold with dark shadow copy behind + [Symbol] prefix for Player)
            string baseName = _stats.isPlayer
                ? (!string.IsNullOrEmpty(GameSessionConfig.PlayerName) ? GameSessionConfig.PlayerName : "BoomerVN")
                : (_stats.characterData != null && !string.IsNullOrEmpty(_stats.characterData.characterName) ? _stats.characterData.characterName : "Trẩu Tre");
            string sym = _stats.isPlayer ? CosmeticBonusManager.ActiveSymbolName : "";
            string displayName = !string.IsNullOrEmpty(sym) ? $"[{sym}] {baseName}" : baseName;

            bool showName = PlayerPrefs.GetInt("DisplayName", 1) == 1;
            var shadowGo = new GameObject("NameShadow");
            shadowGo.transform.SetParent(_rootGo.transform, false);
            shadowGo.transform.localPosition = new Vector3(0.02f, 0.17f, 0f);
            var shadowTm = shadowGo.AddComponent<TextMesh>();
            ConfigureTextMesh(shadowTm, displayName, Color.black, 48);
            shadowGo.SetActive(showName);

            var nameGo = new GameObject("NameText");
            nameGo.transform.SetParent(_rootGo.transform, false);
            nameGo.transform.localPosition = new Vector3(0f, 0.19f, 0f);
            _nameText = nameGo.AddComponent<TextMesh>();
            ConfigureTextMesh(_nameText, displayName, Color.white, 50);
            nameGo.SetActive(showName);

            // HP Bar background
            var bgGo = new GameObject("HpBg");
            bgGo.transform.SetParent(_rootGo.transform, false);
            bgGo.transform.localPosition = Vector3.zero;
            bgGo.transform.localScale = new Vector3(barWidth + 0.05f, barHeight + 0.04f, 1f);
            var bgSr = bgGo.AddComponent<SpriteRenderer>();
            bgSr.sprite = GetWhitePixelSprite();
            bgSr.color = new Color(0.08f, 0.08f, 0.10f, 0.88f);
            bgSr.sortingLayerName = "VFX";
            bgSr.sortingOrder = 49;

            // HP Bar fill (left-anchored pivot)
            var fillPivot = new GameObject("HpFillPivot");
            fillPivot.transform.SetParent(_rootGo.transform, false);
            fillPivot.transform.localPosition = new Vector3(-barWidth * 0.5f, 0f, 0f);

            var fillGo = new GameObject("HpFill");
            fillGo.transform.SetParent(fillPivot.transform, false);
            fillGo.transform.localPosition = new Vector3(barWidth * 0.5f, 0f, 0f);
            fillGo.transform.localScale = new Vector3(barWidth, barHeight, 1f);
            _hpFillSr = fillGo.AddComponent<SpriteRenderer>();
            _hpFillSr.sprite = GetWhitePixelSprite();
            _hpFillSr.color = _stats.teamId == 0 ? new Color(0.22f, 0.92f, 0.30f, 1f) : new Color(0.95f, 0.22f, 0.20f, 1f);
            _hpFillSr.sortingLayerName = "VFX";
            _hpFillSr.sortingOrder = 50;

            _hpFillTransform = fillPivot.transform;
        }

        private void BuildFootRing()
        {
            if (footCircleSprite == null) return;
            _footRingGo = new GameObject("PlayerFootRing");
            _footRingGo.transform.SetParent(transform, false);
            _footRingGo.transform.localPosition = new Vector3(0f, -0.34f, 0f);
            _footRingGo.transform.localScale = new Vector3(0.85f, 0.42f, 1f);

            var sr = _footRingGo.AddComponent<SpriteRenderer>();
            sr.sprite = footCircleSprite;
            ColorUtility.TryParseHtmlString("#4CFF4CE6", out Color ringColor);
            sr.color = ringColor;
            sr.sortingLayerName = "Characters";
            sr.sortingOrder = -1;
        }

        private static void ConfigureTextMesh(TextMesh tm, string text, Color color, int sortingOrder)
        {
            tm.text = text;
            tm.color = color;
            tm.fontSize = 36;
            tm.characterSize = 0.055f;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.alignment = TextAlignment.Center;
            tm.fontStyle = FontStyle.Bold;
            var mr = tm.GetComponent<MeshRenderer>();
            if (mr != null)
            {
                mr.sortingLayerName = "VFX";
                mr.sortingOrder = sortingOrder;
            }
        }

        private void RefreshUI(UnitStats stats)
        {
            if (stats == null) return;
            bool show = stats.IsAlive && !stats.IsBurning;
            if (_rootGo != null) _rootGo.SetActive(show);
            if (_footRingGo != null) _footRingGo.SetActive(stats.IsAlive);

            if (_hpFillTransform != null && stats.MaxHp > 0)
            {
                float ratio = Mathf.Clamp01((float)stats.CurrentHp / stats.MaxHp);
                _hpFillTransform.localScale = new Vector3(ratio, 1f, 1f);
            }
        }
    }
}
