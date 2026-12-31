using System;
using BoomBa.Core;
using BoomBa.Player;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.UI
{
    public class LuckyBoxPanelController : MonoBehaviour
    {
        private const string KeyFreeGoldTime = "BoomBa_FreeGoldBoxUtc";
        private const string KeyFreeGemTime = "BoomBa_FreeGemBoxUtc";
        private const double FreeGoldCooldownHours = 4.0;
        private const double FreeGemCooldownHours = 24.0;
        public const float CardRevealStaggerSeconds = 0.5f;

        public static float ComputeTotalRevealDuration(int cardCount)
        {
            return Mathf.Max(0, cardCount - 1) * CardRevealStaggerSeconds;
        }

        [Header("Buttons")]
        public Button goldBox1Button;
        public Button goldBox10Button;
        public Button gemBox1Button;
        public Button gemBox10Button;
        public Button closeButton;

        [Header("Texts")]
        public Text goldFreeText;
        public Text gemFreeText;
        public Text resultText;

        [Header("VFX & SFX")]
        public SkeletonDataAsset openGiftVfx;
        public AudioClip openChestClip;

        private LobbySceneController _lobby;

        public void Initialize(LobbySceneController lobby)
        {
            _lobby = lobby;
            if (goldBox1Button != null) goldBox1Button.onClick.AddListener(() => OpenGoldBox(1));
            if (goldBox10Button != null) goldBox10Button.onClick.AddListener(() => OpenGoldBox(10));
            if (gemBox1Button != null) gemBox1Button.onClick.AddListener(() => OpenGemBox(1));
            if (gemBox10Button != null) gemBox10Button.onClick.AddListener(() => OpenGemBox(10));
            if (closeButton != null) closeButton.onClick.AddListener(() => { _lobby?.PlayClick(); _lobby?.CloseAllSubPanels(); });
        }

        private void Update()
        {
            RefreshTimers();
        }

        public void RefreshView()
        {
            RefreshTimers();
            if (resultText != null && string.IsNullOrEmpty(resultText.text))
                resultText.text = "Chọn Rương Vàng hoặc Rương Kim Cương để nhận thưởng!";
        }

        private void RefreshTimers()
        {
            if (goldFreeText != null)
            {
                double rem = GetRemainingSeconds(KeyFreeGoldTime, FreeGoldCooldownHours);
                goldFreeText.text = rem <= 0 ? "Miễn phí" : $"Miễn phí sau: {FormatTime(rem)}";
            }
            if (gemFreeText != null)
            {
                double rem = GetRemainingSeconds(KeyFreeGemTime, FreeGemCooldownHours);
                gemFreeText.text = rem <= 0 ? "Miễn phí" : $"Miễn phí sau: {FormatTime(rem)}";
            }
        }

        public bool OpenGoldBox(int count)
        {
            if (count != 1 && count != 10) return false;
            bool isFree = (count == 1 && GetRemainingSeconds(KeyFreeGoldTime, FreeGoldCooldownHours) <= 0);
            int cost = isFree ? 0 : (count == 10 ? 90000 : 10000);
            if (!isFree && !PlayerEconomy.TrySpendGold(cost))
            {
                SetResult($"Không đủ {cost:N0} Gold!", new Color(1f, 0.35f, 0.35f, 1f));
                return false;
            }
            if (isFree) MarkFreeUsed(KeyFreeGoldTime);

            int wonGold = 0;
            int wonExp = 0;
            for (int i = 0; i < count; i++)
            {
                wonGold += UnityEngine.Random.Range(4000, 18000);
                wonExp += UnityEngine.Random.Range(25, 80);
            }
            PlayerEconomy.AddGold(wonGold);
            PlayerEconomy.AddUserExp(wonExp);

            PlayOpenFeedback();
            string finalMsg = $"Mở Rương Vàng x{count} ({(isFree ? "Miễn phí" : $"-{cost:N0}G")}): +{wonGold:N0} Gold & +{wonExp} EXP!";
            SetResult(finalMsg, Color.yellow);
            if (count > 1 && isActiveAndEnabled)
                StartCoroutine(StaggerRevealRoutine(count, finalMsg, Color.yellow));
            _lobby?.RefreshAll();
            return true;
        }

        private System.Collections.IEnumerator StaggerRevealRoutine(int count, string finalMsg, Color c)
        {
            for (int i = 1; i <= count; i++)
            {
                SetResult($"Đang mở thẻ {i}/{count}...", c);
                yield return new WaitForSeconds(CardRevealStaggerSeconds);
            }
            SetResult(finalMsg, c);
        }

        public bool OpenGemBox(int count)
        {
            if (count != 1 && count != 10) return false;
            bool isFree = (count == 1 && GetRemainingSeconds(KeyFreeGemTime, FreeGemCooldownHours) <= 0);
            int cost = isFree ? 0 : (count == 10 ? 450 : 50);
            if (!isFree && !PlayerEconomy.TrySpendGem(cost))
            {
                SetResult($"Không đủ {cost} Gem!", new Color(1f, 0.35f, 0.35f, 1f));
                return false;
            }
            if (isFree) MarkFreeUsed(KeyFreeGemTime);

            int wonGold = 0;
            int wonGem = 0;
            for (int i = 0; i < count; i++)
            {
                wonGold += UnityEngine.Random.Range(15000, 45000);
                if (UnityEngine.Random.value < 0.35f) wonGem += UnityEngine.Random.Range(10, 35);
            }
            PlayerEconomy.AddGold(wonGold);
            if (wonGem > 0) PlayerEconomy.AddGem(wonGem);

            PlayOpenFeedback();
            string gemPart = wonGem > 0 ? $" & +{wonGem} Gem" : "";
            SetResult($"Mở Rương Kim Cương x{count} ({(isFree ? "Miễn phí" : $"-{cost} Gem")}): +{wonGold:N0} Gold{gemPart}!", Color.cyan);
            _lobby?.RefreshAll();
            return true;
        }

        private void PlayOpenFeedback()
        {
            _lobby?.PlaySfxClip(openChestClip);
            SpineCharacterController.SpawnSpineVfx(openGiftVfx, new Vector3(-4.0f, -0.6f, 0f), "Start", null, 1.4f, 1.4f);
        }

        private void SetResult(string msg, Color c)
        {
            if (resultText != null) { resultText.text = msg; resultText.color = c; }
        }

        private static double GetRemainingSeconds(string key, double cooldownHours)
        {
            string saved = PlayerPrefs.GetString(key, "");
            if (string.IsNullOrEmpty(saved)) return 0;
            if (!long.TryParse(saved, out long ticks)) return 0;
            var elapsed = DateTime.UtcNow - new DateTime(ticks, DateTimeKind.Utc);
            return Math.Max(0, cooldownHours * 3600.0 - elapsed.TotalSeconds);
        }

        private static void MarkFreeUsed(string key)
        {
            PlayerPrefs.SetString(key, DateTime.UtcNow.Ticks.ToString());
            PlayerPrefs.Save();
        }

        private static string FormatTime(double sec)
        {
            TimeSpan ts = TimeSpan.FromSeconds(sec);
            return $"{(int)ts.TotalHours:00}:{ts.Minutes:00}:{ts.Seconds:00}";
        }
    }
}
