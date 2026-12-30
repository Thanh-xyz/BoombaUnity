using System.Collections;
using BoomBa.Core;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.UI
{
    public class LuckySpinPanelController : MonoBehaviour
    {
        // Original PopupLuckySpin.cs physics constants
        public const int FeeGem = 10;
        private const float Accel = 15f;
        private const float SpeedMax = Mathf.PI * 8f; // 8π rad/s (~1440 deg/s)

        public static readonly (string label, int gold, int gem, int exp)[] Slices =
        {
            ("+15,000 Gold", 15000, 0, 0),
            ("+20 Gem",      0, 20, 0),
            ("+30,000 Gold", 30000, 0, 0),
            ("+150 EXP",     0, 0, 150),
            ("+50,000 Gold", 50000, 0, 0),
            ("+50 Gem",      0, 50, 0),
        };

        [Header("UI")]
        public RectTransform wheelTransform;
        public Button spinButton;
        public Button closeButton;
        public Text statusText;
        public Text topEnergyText;
        public Text topGoldText;
        public Text topGemText;

        [Header("SFX")]
        public AudioClip spinClip;
        public AudioClip resultClip;

        private LobbySceneController _lobby;
        private bool _isSpinning;
        private float _currentAngle;

        public bool IsSpinning => _isSpinning;

        public void Initialize(LobbySceneController lobby)
        {
            _lobby = lobby;
            if (spinButton != null) spinButton.onClick.AddListener(() => TryStartSpin());
            if (closeButton != null)
            {
                closeButton.onClick.AddListener(() =>
                {
                    if (_isSpinning) return; // Lock close while spinning!
                    _lobby?.PlayClick();
                    _lobby?.CloseAllSubPanels();
                });
            }
        }

        public void RefreshView()
        {
            if (topEnergyText != null) topEnergyText.text = $"{PlayerEconomy.Stamina}/{PlayerEconomy.MaxStamina}";
            if (topGoldText != null) topGoldText.text = PlayerEconomy.Gold.ToString("N0");
            if (topGemText != null) topGemText.text = PlayerEconomy.Gem.ToString("N0");
            if (statusText != null && !_isSpinning)
                statusText.text = $"Quay 1 lượt tốn {FeeGem} Gem (Hiện có: {PlayerEconomy.Gem} Gem)";
        }

        public bool TryStartSpin()
        {
            if (_isSpinning) return false;
            if (!PlayerEconomy.TrySpendGem(FeeGem))
            {
                if (statusText != null) statusText.text = $"Không đủ {FeeGem} Gem để quay!";
                return false;
            }

            _lobby?.RefreshAll();
            int targetIdx = Random.Range(0, Slices.Length);
            StartCoroutine(SpinRoutine(targetIdx));
            return true;
        }

        private IEnumerator SpinRoutine(int targetIdx)
        {
            _isSpinning = true;
            if (statusText != null) statusText.text = "Đang quay...";
            _lobby?.PlaySfxClip(spinClip);

            // Original PopupLuckySpin.cs: extra = 1800f + (360f - targetAngle) + 14.4f
            float sliceAngle = 360f / Slices.Length;
            float targetAngle = targetIdx * sliceAngle;
            float currentMod = ((_currentAngle % 360f) + 360f) % 360f;
            float totalRotation = 1800f + (360f - targetAngle) - currentMod + 14.4f;
            if (totalRotation < 1440f) totalRotation += 360f;

            float rotated = 0f;
            float speedDeg = 120f;
            float maxSpeedDeg = SpeedMax * Mathf.Rad2Deg; // ~1440 deg/s
            float accelDeg = Accel * Mathf.Rad2Deg * 0.8f;

            while (rotated < totalRotation)
            {
                float remaining = totalRotation - rotated;
                if (remaining > 900f)
                    speedDeg = Mathf.Min(maxSpeedDeg, speedDeg + accelDeg * Time.deltaTime);
                else
                    speedDeg = Mathf.Max(65f, maxSpeedDeg * (remaining / 900f));

                float step = Mathf.Min(remaining, speedDeg * Time.deltaTime);
                rotated += step;
                _currentAngle += step;
                if (wheelTransform != null)
                    wheelTransform.localEulerAngles = new Vector3(0f, 0f, -_currentAngle);
                yield return null;
            }

            var reward = Slices[targetIdx];
            if (reward.gold > 0) PlayerEconomy.AddGold(reward.gold);
            if (reward.gem > 0) PlayerEconomy.AddGem(reward.gem);
            if (reward.exp > 0) PlayerEconomy.AddUserExp(reward.exp);

            _lobby?.PlaySfxClip(resultClip);
            if (statusText != null) statusText.text = $"CHÚC MỪNG! Trúng ô #{targetIdx + 1}: {reward.label}!";
            _isSpinning = false;
            _lobby?.RefreshAll();
        }
    }
}
