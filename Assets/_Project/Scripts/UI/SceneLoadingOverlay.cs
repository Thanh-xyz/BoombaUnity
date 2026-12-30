using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace BoomBa.UI
{
    public class SceneLoadingOverlay : MonoBehaviour
    {
        public static SceneLoadingOverlay Instance { get; private set; }

        public Sprite loadingBgSprite;

        private GameObject _overlayRoot;
        private Image _progressFill;
        private Text _percentText;
        private Sprite _logoSprite;
        private Image _bombAnimImage;
        private readonly List<Sprite> _bombFrames = new List<Sprite>();
        private float _bombFrameTimer;
        private int _bombFrameIndex;
        private Text _tipText;
        private readonly List<string> _tips = new List<string>();
        private bool _isLoading;

        public static void LoadScene(string sceneName)
        {
            if (Instance == null)
            {
                var go = new GameObject("SceneLoadingOverlay");
                Instance = go.AddComponent<SceneLoadingOverlay>();
                DontDestroyOnLoad(go);
                Instance.BuildOverlayUI();
            }
            Instance.StartLoad(sceneName);
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadTips();
        }

        private void LoadTips()
        {
            _tips.Clear();
            string path = Path.Combine(Application.dataPath, "BoomBaAssets", "Database", "tip.txt");
            if (File.Exists(path))
            {
                string raw = File.ReadAllText(path);
                var matches = Regex.Matches(raw, "\"desc\"\\s*:\\s*\"([^\"]+)\"");
                foreach (Match m in matches)
                {
                    string desc = m.Groups[1].Value.Trim();
                    if (desc.Length > 4)
                        _tips.Add(desc.StartsWith("Mẹo:") ? desc : "Mẹo: " + desc);
                }
            }
            if (_tips.Count == 0)
            {
                _tips.Add("Mẹo: Nhấn Z để dùng Kỹ năng Nhân vật, nhấn X để dùng Kỹ năng Thú cưng!");
                _tips.Add("Mẹo: Trong chế độ 2v2, chạm vào đồng đội đang HELP!!! để giải cứu!");
                _tips.Add("Mẹo: Dùng Bom khắc hệ Ngũ Hành để gây thêm +25% sát thương lên Boss!");
            }
        }

        private Sprite LoadLoadingBackgroundSprite()
        {
            if (loadingBgSprite != null) return loadingBgSprite;
            string[] candidates =
            {
                Path.Combine(Application.dataPath, "BoomBaAssets", "UI_Original", "scene", "background.png")
            };
            foreach (var p in candidates)
            {
                if (!File.Exists(p)) continue;
                try
                {
                    byte[] bytes = File.ReadAllBytes(p);
                    var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                    if (tex.LoadImage(bytes))
                    {
                        loadingBgSprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f));
                        return loadingBgSprite;
                    }
                }
                catch { }
            }
            return null;
        }

        private Sprite LoadLogoSprite()
        {
            if (_logoSprite != null) return _logoSprite;
            string p = Path.Combine(Application.dataPath, "BoomBaAssets", "UI_Original", "loginscene", "logo.png");
            if (!File.Exists(p)) return null;
            try
            {
                byte[] bytes = File.ReadAllBytes(p);
                var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                if (tex.LoadImage(bytes))
                {
                    _logoSprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f));
                    return _logoSprite;
                }
            }
            catch { }
            return null;
        }

        private void BuildOverlayUI()
        {
            LoadTips();
            var bgSp = LoadLoadingBackgroundSprite();
            _overlayRoot = new GameObject("LoadingCanvas");
            _overlayRoot.transform.SetParent(transform, false);
            var canvas = _overlayRoot.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 9999;
            var scaler = _overlayRoot.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);
            scaler.matchWidthOrHeight = 0.5f;

            var bgGo = new GameObject("Bg");
            bgGo.transform.SetParent(_overlayRoot.transform, false);
            var bgRt = bgGo.AddComponent<RectTransform>();
            bgRt.anchorMin = Vector2.zero; bgRt.anchorMax = Vector2.one;
            bgRt.offsetMin = Vector2.zero; bgRt.offsetMax = Vector2.zero;
            var bgImg = bgGo.AddComponent<Image>();
            bgImg.sprite = bgSp;
            bgImg.preserveAspect = false;
            bgImg.color = bgSp != null ? Color.white : new Color(0.08f, 0.14f, 0.22f, 1f);

            var logoSp = LoadLogoSprite();
            if (logoSp != null)
            {
                var logoGo = new GameObject("LoadingLogo");
                logoGo.transform.SetParent(_overlayRoot.transform, false);
                var lRt = logoGo.AddComponent<RectTransform>();
                lRt.anchoredPosition = new Vector2(0f, 145f);
                lRt.sizeDelta = new Vector2(420f, 180f);
                var lImg = logoGo.AddComponent<Image>();
                lImg.sprite = logoSp;
                lImg.preserveAspect = true;
            }

            var barBg = new GameObject("ProgressBg");
            barBg.transform.SetParent(_overlayRoot.transform, false);
            var barRt = barBg.AddComponent<RectTransform>();
            barRt.anchoredPosition = new Vector2(0, -230);
            barRt.sizeDelta = new Vector2(760, 28);
            var barBgImg = barBg.AddComponent<Image>();
            barBgImg.color = new Color(0.1f, 0.1f, 0.15f, 0.9f);

            var fillGo = new GameObject("Fill");
            fillGo.transform.SetParent(barBg.transform, false);
            var fRt = fillGo.AddComponent<RectTransform>();
            fRt.anchorMin = Vector2.zero; fRt.anchorMax = Vector2.one;
            fRt.offsetMin = new Vector2(3, 3); fRt.offsetMax = new Vector2(-3, -3);
            _progressFill = fillGo.AddComponent<Image>();
            _progressFill.color = new Color(0.25f, 0.85f, 0.35f, 1f);
            _progressFill.type = Image.Type.Filled;
            _progressFill.fillMethod = Image.FillMethod.Horizontal;

            var pctGo = new GameObject("PercentText");
            pctGo.transform.SetParent(barBg.transform, false);
            var pctRt = pctGo.AddComponent<RectTransform>();
            pctRt.anchoredPosition = Vector2.zero;
            pctRt.sizeDelta = new Vector2(120f, 28f);
            _percentText = pctGo.AddComponent<Text>();
            _percentText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            _percentText.fontSize = 18;
            _percentText.fontStyle = FontStyle.Bold;
            _percentText.alignment = TextAnchor.MiddleCenter;
            _percentText.color = Color.white;
            _percentText.text = "0%";
            pctGo.AddComponent<Outline>().effectColor = Color.black;

            var tipGo = new GameObject("TipText");
            tipGo.transform.SetParent(_overlayRoot.transform, false);
            var tRt = tipGo.AddComponent<RectTransform>();
            tRt.anchoredPosition = new Vector2(0, -280);
            tRt.sizeDelta = new Vector2(1060, 50);
            _tipText = tipGo.AddComponent<Text>();
            _tipText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            _tipText.fontSize = 22;
            _tipText.fontStyle = FontStyle.Bold;
            _tipText.alignment = TextAnchor.MiddleCenter;
            _tipText.color = Color.yellow;
            tipGo.AddComponent<Outline>().effectColor = Color.black;

            LoadBombFrames();
            if (_bombFrames.Count > 0)
            {
                var bGo = new GameObject("LoadingBombAnim");
                bGo.transform.SetParent(_overlayRoot.transform, false);
                var bRt = bGo.AddComponent<RectTransform>();
                bRt.anchoredPosition = new Vector2(0, -135);
                bRt.sizeDelta = new Vector2(120, 120);
                _bombAnimImage = bGo.AddComponent<Image>();
                _bombAnimImage.sprite = _bombFrames[0];
                _bombAnimImage.preserveAspect = true;
            }

            _overlayRoot.SetActive(false);
        }

        private void LoadBombFrames()
        {
            _bombFrames.Clear();
            string dir = Path.Combine(Application.dataPath, "BoomBaAssets", "UI_Original", "loading", "bomb");
            for (int i = 0; i <= 7; i++)
            {
                string p = Path.Combine(dir, $"Boom01-Idle_{i}.png");
                if (!File.Exists(p)) continue;
                try
                {
                    byte[] bytes = File.ReadAllBytes(p);
                    var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                    if (tex.LoadImage(bytes))
                        _bombFrames.Add(Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f)));
                }
                catch { }
            }
        }

        private void Update()
        {
            if (_overlayRoot == null || !_overlayRoot.activeSelf || _bombAnimImage == null || _bombFrames.Count == 0) return;
            _bombFrameTimer += Time.unscaledDeltaTime;
            if (_bombFrameTimer >= 0.1f)
            {
                _bombFrameTimer -= 0.1f;
                _bombFrameIndex = (_bombFrameIndex + 1) % _bombFrames.Count;
                _bombAnimImage.sprite = _bombFrames[_bombFrameIndex];
            }
        }

        private void StartLoad(string sceneName)
        {
            if (_isLoading) return;
            if (_overlayRoot == null) BuildOverlayUI();
            StartCoroutine(LoadRoutine(sceneName));
        }

        private IEnumerator LoadRoutine(string sceneName)
        {
            _isLoading = true;
            Time.timeScale = 1f;
            _overlayRoot.SetActive(true);
            if (_tipText != null && _tips.Count > 0)
                _tipText.text = _tips[Random.Range(0, _tips.Count)];

            float minDisplay = 0.45f;
            float elapsed = 0f;
            var op = SceneManager.LoadSceneAsync(sceneName);
            while ((op != null && !op.isDone) || elapsed < minDisplay)
            {
                elapsed += Time.unscaledDeltaTime;
                float loadP = op != null ? Mathf.Clamp01(op.progress / 0.9f) : 1f;
                float p = Mathf.Min(loadP, Mathf.Clamp01(elapsed / minDisplay));
                if (_progressFill != null) _progressFill.fillAmount = p;
                if (_percentText != null) _percentText.text = $"{Mathf.RoundToInt(p * 100f)}%";
                yield return null;
            }
            if (_progressFill != null) _progressFill.fillAmount = 1f;
            if (_percentText != null) _percentText.text = "100%";
            yield return new WaitForSecondsRealtime(0.12f);
            _overlayRoot.SetActive(false);
            _isLoading = false;
        }
    }
}
