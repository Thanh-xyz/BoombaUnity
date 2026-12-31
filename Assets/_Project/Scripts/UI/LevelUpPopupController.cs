using System.Collections;
using BoomBa.Core;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.UI
{
    public class LevelUpPopupController : MonoBehaviour
    {
        private static LevelUpPopupController _instance;

        private Canvas _canvas;
        private CanvasGroup _group;
        private RectTransform _bannerRect;
        private Text _titleText;
        private Text _detailText;
        private Coroutine _animRoutine;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureInstance()
        {
            if (_instance != null) return;
            var go = new GameObject("LevelUpPopupController");
            DontDestroyOnLoad(go);
            _instance = go.AddComponent<LevelUpPopupController>();
        }

        private void OnEnable()
        {
            PlayerEconomy.OnUserLevelUp += HandleUserLevelUp;
        }

        private void OnDisable()
        {
            PlayerEconomy.OnUserLevelUp -= HandleUserLevelUp;
        }

        private void HandleUserLevelUp(int oldLv, int newLv)
        {
            if (!Application.isPlaying) return;
            // Authentic APK UserLevelModel.cs:23-34 skips popup for Lv.1 -> Lv.2
            if (oldLv <= 1) return;
            AudioManager.Instance?.PlayLevelUp();
            EnsureUiBuilt();
            if (_titleText != null) _titleText.text = "CHÚC MỪNG LÊN CẤP!";
            if (_detailText != null) _detailText.text = $"Cấp nhân vật: Lv.{oldLv}  →  Lv.{newLv}";
            if (_animRoutine != null) StopCoroutine(_animRoutine);
            _animRoutine = StartCoroutine(PlayBannerAnimation());
        }

        private void EnsureUiBuilt()
        {
            if (_canvas != null) return;

            var canvasGo = new GameObject("LevelUpCanvas");
            canvasGo.transform.SetParent(transform, false);
            _canvas = canvasGo.AddComponent<Canvas>();
            _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            _canvas.sortingOrder = 999;

            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            scaler.matchWidthOrHeight = 0.5f;

            var bannerGo = new GameObject("Banner");
            bannerGo.transform.SetParent(canvasGo.transform, false);
            _bannerRect = bannerGo.AddComponent<RectTransform>();
            _bannerRect.anchorMin = _bannerRect.anchorMax = new Vector2(0.5f, 0.78f);
            _bannerRect.sizeDelta = new Vector2(520f, 112f);
            _bannerRect.anchoredPosition = Vector2.zero;

            var bg = bannerGo.AddComponent<Image>();
            bg.color = new Color(0.12f, 0.08f, 0.04f, 0.92f);
            bg.raycastTarget = false;

            var outline = bannerGo.AddComponent<Outline>();
            outline.effectColor = new Color(1f, 0.82f, 0.22f, 1f);
            outline.effectDistance = new Vector2(3f, -3f);

            _group = bannerGo.AddComponent<CanvasGroup>();
            _group.alpha = 0f;
            _group.blocksRaycasts = false;
            _group.interactable = false;

            _titleText = CreateBannerText("Title", bannerGo.transform, new Vector2(0f, 20f), new Vector2(480f, 44f), 28, new Color(1f, 0.88f, 0.25f, 1f));
            _detailText = CreateBannerText("Detail", bannerGo.transform, new Vector2(0f, -22f), new Vector2(480f, 38f), 22, Color.white);
            bannerGo.SetActive(false);
        }

        private static Text CreateBannerText(string name, Transform parent, Vector2 pos, Vector2 size, int fontSize, Color color)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var t = go.AddComponent<Text>();
            t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            t.fontSize = fontSize;
            t.fontStyle = FontStyle.Bold;
            t.alignment = TextAnchor.MiddleCenter;
            t.color = color;
            t.raycastTarget = false;
            var o = go.AddComponent<Outline>();
            o.effectColor = Color.black;
            o.effectDistance = new Vector2(1.5f, -1.5f);
            return t;
        }

        private IEnumerator PlayBannerAnimation()
        {
            if (_bannerRect == null || _group == null) yield break;
            _bannerRect.gameObject.SetActive(true);

            // 0.3s scale-in + fade-in
            float t = 0f;
            while (t < 0.3f)
            {
                t += Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(t / 0.3f);
                _group.alpha = k;
                float sc = Mathf.Lerp(0.75f, 1f, k);
                _bannerRect.localScale = new Vector3(sc, sc, 1f);
                yield return null;
            }
            _group.alpha = 1f;
            _bannerRect.localScale = Vector3.one;

            // 2.0s hold
            yield return new WaitForSecondsRealtime(2.0f);

            // 0.3s fade-out
            t = 0f;
            while (t < 0.3f)
            {
                t += Time.unscaledDeltaTime;
                _group.alpha = 1f - Mathf.Clamp01(t / 0.3f);
                yield return null;
            }
            _group.alpha = 0f;
            _bannerRect.gameObject.SetActive(false);
            _animRoutine = null;
        }
    }
}
