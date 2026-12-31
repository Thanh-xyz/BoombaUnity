using System;
using System.Collections.Generic;
using UnityEngine;

namespace BoomBa.Core
{
    [Serializable]
    public class WorldBossRankRow
    {
        public string playerName;
        public int damage;
    }

    public static class WorldBossManager
    {
        // Fix original bug: dedicated key for WorldBossAttempts (not actionGoldHunting)
        private const string KeyAttemptsDate = "BoomBa_WbAttemptsDate";
        private const string KeyAttemptsLeft = "BoomBa_WorldBossAttempts";
        private const string KeyBoardJson = "BoomBa_WbTop5Json";
        private const string KeyBestDamage = "BoomBa_WbBestDamage";

        [Serializable] private class BoardWrapper { public List<WorldBossRankRow> rows = new List<WorldBossRankRow>(); }

        public static int CurrentSessionDamage { get; private set; }

        public static void ResetSessionDamage() => CurrentSessionDamage = 0;
        public static void ResetCurrentMatchDamage() => CurrentSessionDamage = 0;
        public static void AddSessionDamage(int dmg)
        {
            if (dmg > 0) CurrentSessionDamage += dmg;
        }

        private static void EnsureDailyAttempts()
        {
            string today = DateTime.Now.ToString("yyyy-MM-dd");
            if (PlayerPrefs.GetString(KeyAttemptsDate, "") != today)
            {
                PlayerPrefs.SetString(KeyAttemptsDate, today);
                PlayerPrefs.SetInt(KeyAttemptsLeft, 3);
                PlayerPrefs.Save();
            }
        }

        public static int AttemptsLeft
        {
            get { EnsureDailyAttempts(); return Mathf.Max(0, PlayerPrefs.GetInt(KeyAttemptsLeft, 3)); }
        }

        public static int BestDamage => PlayerPrefs.GetInt(KeyBestDamage, 0);

        public const int BuyAttemptGemCost = 20;

        public static bool ConsumeAttempt()
        {
            EnsureDailyAttempts();
            int left = AttemptsLeft;
            if (left <= 0) return false;
            PlayerPrefs.SetInt(KeyAttemptsLeft, left - 1);
            PlayerPrefs.Save();
            return true;
        }

        public static bool TryConsumeAttempt() => ConsumeAttempt();

        public static void AddAttempts(int amount)
        {
            EnsureDailyAttempts();
            if (amount <= 0) return;
            int next = AttemptsLeft + amount;
            PlayerPrefs.SetInt(KeyAttemptsLeft, next);
            PlayerPrefs.Save();
        }

        public static List<WorldBossRankRow> GetTop5()
        {
            string json = PlayerPrefs.GetString(KeyBoardJson, "");
            if (!string.IsNullOrEmpty(json))
            {
                try
                {
                    var w = JsonUtility.FromJson<BoardWrapper>(json);
                    if (w != null && w.rows != null && w.rows.Count > 0) return w.rows;
                }
                catch { }
            }
            return new List<WorldBossRankRow>
            {
                new WorldBossRankRow { playerName = "VuaBom", damage = 3500 },
                new WorldBossRankRow { playerName = "ThầnLửa", damage = 2400 },
                new WorldBossRankRow { playerName = "TíLùnPro", damage = 1600 },
                new WorldBossRankRow { playerName = "TrẩuTre99", damage = 900 },
                new WorldBossRankRow { playerName = "SúnNgơ", damage = 400 },
            };
        }

        public static void GetRewardForDamage(int totalDamage, out int rewardGold, out int rewardGem)
        {
            rewardGold = 5000;
            rewardGem = 0;
            if (totalDamage >= 3000) { rewardGold = 100000; rewardGem = 50; }
            else if (totalDamage >= 1500) { rewardGold = 40000; rewardGem = 20; }
            else if (totalDamage >= 500) { rewardGold = 15000; rewardGem = 5; }
        }

        public static string[] GetRewardTierDescriptions()
        {
            return new[]
            {
                "Mốc 3,000+ DMG: 100,000 Gold + 50 Gem",
                "Mốc 1,500+ DMG: 40,000 Gold + 20 Gem",
                "Mốc 500+ DMG: 15,000 Gold + 5 Gem",
                "Mốc tham gia (<500 DMG): 5,000 Gold"
            };
        }

        public static void RecordBattleDamage(int totalDamage, out int rewardGold, out int rewardGem)
        {
            GetRewardForDamage(totalDamage, out rewardGold, out rewardGem);

            if (totalDamage > BestDamage)
            {
                PlayerPrefs.SetInt(KeyBestDamage, totalDamage);
            }

            var board = GetTop5();
            string pName = string.IsNullOrEmpty(GameSessionConfig.PlayerName) ? "BoomerVN" : GameSessionConfig.PlayerName;
            board.Add(new WorldBossRankRow { playerName = pName, damage = totalDamage });
            board.Sort((a, b) => b.damage.CompareTo(a.damage));
            if (board.Count > 5) board.RemoveRange(5, board.Count - 5);

            var w = new BoardWrapper { rows = board };
            PlayerPrefs.SetString(KeyBoardJson, JsonUtility.ToJson(w));
            PlayerPrefs.Save();

            // Send World Boss reward via MailManager!
            MailManager.AddMail(
                "Thưởng Boss Thế Giới",
                $"Bạn đã gây {totalDamage:N0} sát thương lên Boss Thế Giới! Nhận quà mốc sát thương ngay.",
                rewardGold,
                rewardGem
            );
        }
    }
}
