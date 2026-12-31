using BoomBa.Core;
using Spine.Unity;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace BoomBa.UI
{
    public class LoginSceneController : MonoBehaviour
    {
        [Header("Audio")]
        public AudioClip bgmClip;
        public AudioClip clickClip;
        private AudioSource _bgmSource;
        private AudioSource _sfxSource;

        [Header("Main Login")]
        public Button playNowButton;
        public Text welcomeStatusText;

        [Header("PopupSelectCharacter (First-Time)")]
        public GameObject selectCharPopup;
        public Button girlSunNgoButton;     // id = 1 (Sún Ngơ)
        public Button boyMocXoanButton;     // id = 3 (Mốc Xoăn)
        public Image girlSelectionBorder;
        public Image boySelectionBorder;
        public InputField nameInputField;
        public Text errorText;
        public Button confirmCharButton;
        public Button closePopupButton;
        public SkeletonGraphic previewHeroSpine;
        public SkeletonDataAsset girlSkeletonAsset;
        public SkeletonDataAsset boySkeletonAsset;

        private int _chosenStarterHeroId = 0;

        private const string KeyTutorialCompleted = "BoomBa_TutorialCompleted";
        private const string KeyTutorialStep = "BoomBa_TutorialStep";
        public const int TotalTutorialSteps = 5;

        public static bool IsTutorialCompleted
        {
            get => PlayerPrefs.GetInt(KeyTutorialCompleted, 0) == 1;
            private set { PlayerPrefs.SetInt(KeyTutorialCompleted, value ? 1 : 0); PlayerPrefs.Save(); }
        }

        public static int TutorialStep
        {
            get => Mathf.Clamp(PlayerPrefs.GetInt(KeyTutorialStep, 0), 0, TotalTutorialSteps);
            private set { PlayerPrefs.SetInt(KeyTutorialStep, Mathf.Clamp(value, 0, TotalTutorialSteps)); PlayerPrefs.Save(); }
        }

        public static void AdvanceTutorialStep()
        {
            int next = Mathf.Min(TotalTutorialSteps, TutorialStep + 1);
            TutorialStep = next;
            if (next >= TotalTutorialSteps) IsTutorialCompleted = true;
        }

        public static void CompleteTutorial()
        {
            TutorialStep = TotalTutorialSteps;
            IsTutorialCompleted = true;
        }

        public static bool ValidateCharacterCreation(int selectedHeroId, string rawName, out string sanitizedName, out string error)
        {
            sanitizedName = "";
            if (selectedHeroId != 1 && selectedHeroId != 3)
            {
                error = "Vui lòng chọn nhân vật khởi đầu!";
                return false;
            }
            string raw = rawName ?? "";
            var sb = new System.Text.StringBuilder(raw.Length);
            for (int i = 0; i < raw.Length; i++)
                if (!char.IsControl(raw[i])) sb.Append(raw[i]);
            string entered = sb.ToString().Trim();
            if (entered.Length > 20) entered = entered.Substring(0, 20);
            if (string.IsNullOrEmpty(entered))
            {
                error = "Vui lòng nhập tên nhân vật!";
                return false;
            }
            sanitizedName = entered;
            error = "";
            return true;
        }

        private void Awake()
        {
            Time.timeScale = 1f;
            _bgmSource = gameObject.AddComponent<AudioSource>();
            _bgmSource.loop = true;
            _bgmSource.volume = 0.35f;
            _sfxSource = gameObject.AddComponent<AudioSource>();
            _sfxSource.volume = 0.85f;
        }

        private void Start()
        {
            if (bgmClip != null)
            {
                _bgmSource.clip = bgmClip;
                _bgmSource.Play();
            }

            if (playNowButton != null)
                playNowButton.onClick.AddListener(OnPlayNowClicked);
            if (girlSunNgoButton != null)
                girlSunNgoButton.onClick.AddListener(() => SelectStarter(1));
            if (boyMocXoanButton != null)
                boyMocXoanButton.onClick.AddListener(() => SelectStarter(3));
            if (confirmCharButton != null)
                confirmCharButton.onClick.AddListener(OnConfirmCharacter);
            if (closePopupButton != null)
                closePopupButton.onClick.AddListener(() => { PlayClick(); if (selectCharPopup != null) selectCharPopup.SetActive(false); });

            if (selectCharPopup != null)
                selectCharPopup.SetActive(false);
            if (errorText != null)
                errorText.text = "";

            if (welcomeStatusText != null)
            {
                string saved = GameSessionConfig.PlayerName;
                welcomeStatusText.text = string.IsNullOrEmpty(saved)
                    ? "Chào mừng tới BoomBa! Nhấn 'CHƠI NGAY' để tạo nhân vật."
                    : $"Xin chào, {saved}! Nhấn 'CHƠI NGAY' để vào Sảnh.";
            }

            SelectStarter(1);
        }

        private void PlayClick()
        {
            if (clickClip != null && _sfxSource != null)
                _sfxSource.PlayOneShot(clickClip);
        }

        public void OnPlayNowClicked()
        {
            PlayClick();
            if (string.IsNullOrWhiteSpace(GameSessionConfig.PlayerName))
            {
                if (selectCharPopup != null)
                {
                    selectCharPopup.SetActive(true);
                    if (errorText != null) errorText.text = "";
                }
                else
                {
                    GameSessionConfig.PlayerName = "Boomer";
                    SceneLoadingOverlay.LoadScene(GameSessionConfig.LobbySceneName);
                }
            }
            else
            {
                SceneLoadingOverlay.LoadScene(GameSessionConfig.LobbySceneName);
            }
        }

        public void SelectStarter(int heroId)
        {
            PlayClick();
            _chosenStarterHeroId = heroId;
            if (girlSelectionBorder != null)
                girlSelectionBorder.color = (heroId == 1) ? Color.yellow : new Color(1f, 1f, 1f, 0.35f);
            if (boySelectionBorder != null)
                boySelectionBorder.color = (heroId == 3) ? Color.yellow : new Color(1f, 1f, 1f, 0.35f);
            if (previewHeroSpine != null)
            {
                var skel = (heroId == 3 && boySkeletonAsset != null) ? boySkeletonAsset : girlSkeletonAsset;
                if (skel != null)
                {
                    previewHeroSpine.skeletonDataAsset = skel;
                    if (skel.atlasAssets != null && skel.atlasAssets.Length > 0 && skel.atlasAssets[0] != null &&
                        skel.atlasAssets[0].materials != null && skel.atlasAssets[0].materials.Length > 0)
                        previewHeroSpine.material = skel.atlasAssets[0].materials[0];
                    previewHeroSpine.startingAnimation = "Idle_Down";
                    previewHeroSpine.startingLoop = true;
                    previewHeroSpine.Initialize(true);
                }
            }
        }

        public void OnConfirmCharacter()
        {
            PlayClick();
            string raw = nameInputField != null ? nameInputField.text : "";
            if (!ValidateCharacterCreation(_chosenStarterHeroId, raw, out string entered, out string err))
            {
                if (errorText != null) errorText.text = err;
                return;
            }

            GameSessionConfig.PlayerName = entered;
            GameSessionConfig.SelectedHeroId = _chosenStarterHeroId;
            SceneLoadingOverlay.LoadScene(GameSessionConfig.LobbySceneName);
        }
    }
}
