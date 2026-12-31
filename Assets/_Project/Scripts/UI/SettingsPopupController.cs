using BoomBa.Core;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace BoomBa.UI
{
    public class SettingsPopupController : MonoBehaviour
    {
        private const string KeyGiftcodePrefix = "BoomBa_Giftcode_";

        [Header("Toggles")]
        public Button musicToggleButton;
        public Button sfxToggleButton;
        public Button joystickModeButton;
        public Button[] controlModeButtons; // 4 control styles (0..3)
        public Button displayNameButton;
        public RectTransform displayNameKnob;
        public Button openGiftcodeButton;
        public GameObject giftcodePopupRoot;
        public Button giftcodeCloseButton;

        [Header("Giftcode & Logout")]
        public InputField giftcodeInput;
        public Button redeemCodeButton;
        public Text feedbackText;
        public Button logoutButton;
        public Button closeButton;

        [Header("SFX")]
        public AudioClip getGoldClip;

        private LobbySceneController _lobby;

        public void Initialize(LobbySceneController lobby)
        {
            _lobby = lobby;
            if (musicToggleButton != null) musicToggleButton.onClick.AddListener(() => { _lobby?.ToggleMusic(); RefreshView(); });
            if (sfxToggleButton != null) sfxToggleButton.onClick.AddListener(() => { _lobby?.ToggleSfx(); RefreshView(); });
            if (joystickModeButton != null) joystickModeButton.onClick.AddListener(CycleJoystickMode);
            if (controlModeButtons != null)
            {
                for (int i = 0; i < controlModeButtons.Length; i++)
                {
                    int mode = i;
                    if (controlModeButtons[mode] != null)
                        controlModeButtons[mode].onClick.AddListener(() => SetControlMode(mode));
                }
            }
            if (openGiftcodeButton != null)
                openGiftcodeButton.onClick.AddListener(() => { _lobby?.PlayClick(); if (giftcodePopupRoot != null) { giftcodePopupRoot.SetActive(true); giftcodePopupRoot.transform.SetAsLastSibling(); } });
            if (giftcodeCloseButton != null)
                giftcodeCloseButton.onClick.AddListener(() => { _lobby?.PlayClick(); if (giftcodePopupRoot != null) giftcodePopupRoot.SetActive(false); });
            if (giftcodePopupRoot != null) giftcodePopupRoot.SetActive(false);
            if (displayNameButton != null) displayNameButton.onClick.AddListener(ToggleDisplayName);
            if (redeemCodeButton != null) redeemCodeButton.onClick.AddListener(() => RedeemGiftcode(giftcodeInput != null ? giftcodeInput.text : ""));
            if (logoutButton != null) logoutButton.onClick.AddListener(Logout);
            if (closeButton != null) closeButton.onClick.AddListener(() => { _lobby?.PlayClick(); _lobby?.CloseAllSubPanels(); });
        }

        public void RefreshView()
        {
            bool musicOn = PlayerPrefs.GetInt("Music", 1) == 1;
            bool sfxOn = PlayerPrefs.GetInt("SFX", 1) == 1;
            bool nameOn = PlayerPrefs.GetInt("DisplayName", 1) == 1;
            int joy = Mathf.Clamp(PlayerPrefs.GetInt("JoyStick3", 1), 0, 3);

            if (musicToggleButton != null)
            {
                if (musicToggleButton.GetComponentInChildren<Text>() != null && musicToggleButton.GetComponentInChildren<Text>().text.Contains(":"))
                    SetLabel(musicToggleButton, musicOn ? "Nhạc nền: BẬT" : "Nhạc nền: TẮT");
                musicToggleButton.GetComponent<Image>().color = musicOn ? Color.white : new Color(0.45f, 0.45f, 0.45f, 1f);
            }
            if (sfxToggleButton != null)
            {
                if (sfxToggleButton.GetComponentInChildren<Text>() != null && sfxToggleButton.GetComponentInChildren<Text>().text.Contains(":"))
                    SetLabel(sfxToggleButton, sfxOn ? "Âm thanh SFX: BẬT" : "Âm thanh SFX: TẮT");
                sfxToggleButton.GetComponent<Image>().color = sfxOn ? Color.white : new Color(0.45f, 0.45f, 0.45f, 1f);
            }
            if (controlModeButtons != null)
            {
                for (int i = 0; i < controlModeButtons.Length; i++)
                    if (controlModeButtons[i] != null)
                        controlModeButtons[i].GetComponent<Image>().color = (i == joy) ? Color.white : new Color(0.55f, 0.55f, 0.55f, 0.85f);
            }
            if (displayNameKnob != null)
                displayNameKnob.anchoredPosition = new Vector2(nameOn ? -56f : 56f, 0f);
            else
                SetLabel(displayNameButton, nameOn ? "Hiện tên: BẬT" : "Hiện tên: TẮT");
        }

        private void SetControlMode(int mode)
        {
            PlayerPrefs.SetInt("JoyStick3", mode);
            PlayerPrefs.Save();
            _lobby?.PlayClick();
            RefreshView();
        }

        private void CycleJoystickMode()
        {
            int next = (PlayerPrefs.GetInt("JoyStick3", 1) + 1) % 4;
            PlayerPrefs.SetInt("JoyStick3", next);
            PlayerPrefs.Save();
            _lobby?.PlayClick();
            RefreshView();
        }

        public void ToggleDisplayName()
        {
            int next = PlayerPrefs.GetInt("DisplayName", 1) == 1 ? 0 : 1;
            PlayerPrefs.SetInt("DisplayName", next);
            PlayerPrefs.Save();
            _lobby?.PlayClick();
            RefreshView();
        }

        public bool RedeemGiftcode(string rawCode)
        {
            string code = (rawCode ?? "").Trim().ToUpperInvariant();
            if (string.IsNullOrEmpty(code))
            {
                SetFeedback("Vui lòng nhập mã quà tặng!", new Color(1f, 0.7f, 0.25f, 1f));
                return false;
            }
            if (code == "BOOMBA2026")
            {
                string key = KeyGiftcodePrefix + code;
                if (PlayerPrefs.GetInt(key, 0) == 1)
                {
                    SetFeedback("Bạn đã sử dụng mã quà tặng này rồi!", new Color(1f, 0.45f, 0.35f, 1f));
                    return false;
                }
                PlayerEconomy.AddGold(50000);
                PlayerEconomy.AddGem(200);
                PlayerPrefs.SetInt(key, 1);
                PlayerPrefs.Save();
                _lobby?.PlaySfxClip(getGoldClip);
                _lobby?.RefreshAll();
                SetFeedback("Đổi mã thành công! +50,000 Gold & +200 Gem!", Color.green);
                return true;
            }
            SetFeedback("Mã quà tặng không hợp lệ!", new Color(1f, 0.45f, 0.35f, 1f));
            return false;
        }

        public void Logout()
        {
            _lobby?.PlayClick();
            Time.timeScale = 1f;
            SceneLoadingOverlay.LoadScene(GameSessionConfig.LoginSceneName);
        }

        private void SetFeedback(string msg, Color c)
        {
            if (feedbackText != null) { feedbackText.text = msg; feedbackText.color = c; }
        }

        private static void SetLabel(Button b, string t)
        {
            if (b != null && b.GetComponentInChildren<Text>() != null) b.GetComponentInChildren<Text>().text = t;
        }
    }
}
