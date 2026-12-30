using System.Collections.Generic;
using System.IO;
using BoomBa.Core;
using BoomBa.Battle;
using BoomBa.Data;
using BoomBa.Monster;
using BoomBa.Player;
using BoomBa.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace BoomBa.Editor.Tests
{
    [TestFixture]
    public class BoomBaRegressionTests
    {
        [Test]
        public void Database_All294FilesExist_AndStreamingAssetsSynced()
        {
            string editorDbDir = Path.Combine(Application.dataPath, "BoomBaAssets", "Database");
            string streamingDbDir = Path.Combine(Application.streamingAssetsPath, "BoomBaAssets", "Database");

            Assert.IsTrue(Directory.Exists(editorDbDir), $"Missing editor DB dir: {editorDbDir}");
            Assert.IsTrue(Directory.Exists(streamingDbDir), $"Missing StreamingAssets DB dir: {streamingDbDir}");

            int editorCount = CountDbFiles(editorDbDir);
            int streamingCount = CountDbFiles(streamingDbDir);

            Assert.AreEqual(294, editorCount, "Expected 294 .txt/.json files in Assets/BoomBaAssets/Database/");
            Assert.AreEqual(294, streamingCount, "Expected 294 .txt/.json files in Assets/StreamingAssets/BoomBaAssets/Database/");
        }

        [Test]
        public void Roster_FullEquipCatalog_HasAllHeroesBombsPetsTitles()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<FullEquipRosterCatalog>("Assets/BoomBaAssets/FullEquipRosterCatalog.asset");
            Assert.IsNotNull(catalog, "FullEquipRosterCatalog.asset not found");
            Assert.GreaterOrEqual(catalog.heroSpines.Count, 117, "Expected >= 117 heroSpines");
            Assert.GreaterOrEqual(catalog.petSpines.Count, 16, "Expected >= 16 petSpines");

            var sk53 = catalog.GetBombSkeleton(53);
            var sk54 = catalog.GetBombSkeleton(54);
            Assert.IsNotNull(sk53, "Boom53 SkeletonDataAsset is null");
            Assert.IsNotNull(sk54, "Boom54 SkeletonDataAsset is null");
            StringAssert.Contains("Boom53", sk53.name, "Expected Boom53 skeleton, not fallback Boom1");
            StringAssert.Contains("Boom54", sk54.name, "Expected Boom54 skeleton, not fallback Boom1");
        }

        [Test]
        public void GameSessionConfig_SelectedBombId_AllowsFullRange1To69()
        {
            int oldId = GameSessionConfig.SelectedBombId;
            try
            {
                GameSessionConfig.SelectedBombId = 54;
                Assert.AreEqual(54, GameSessionConfig.SelectedBombId);

                GameSessionConfig.SelectedBombId = 69;
                Assert.AreEqual(69, GameSessionConfig.SelectedBombId);
            }
            finally
            {
                GameSessionConfig.SelectedBombId = oldId;
            }
        }

        [Test]
        public void PlayerEconomy_RejectsNegativeSpend_AndAllowsZero()
        {
            int oldGold = PlayerEconomy.Gold;
            int oldGem = PlayerEconomy.Gem;
            try
            {
                Assert.IsFalse(PlayerEconomy.TrySpendGold(-100), "TrySpendGold(-100) must return false");
                Assert.IsFalse(PlayerEconomy.TrySpendGem(-10), "TrySpendGem(-10) must return false");
                Assert.IsTrue(PlayerEconomy.TrySpendGold(0), "TrySpendGold(0) must return true");
                Assert.IsTrue(PlayerEconomy.TrySpendGem(0), "TrySpendGem(0) must return true");
                Assert.AreEqual(oldGold, PlayerEconomy.Gold, "Gold should remain unchanged");
                Assert.AreEqual(oldGem, PlayerEconomy.Gem, "Gem should remain unchanged");
            }
            finally
            {
                // No mutation occurred
            }
        }

        [Test]
        public void MapTxt_Stage1And1001_ParseAuthenticFields()
        {
            var s1 = MonsterSpawner.GetStageData(1);
            Assert.IsNotNull(s1, "Stage 1 data missing from map.txt");
            Assert.AreEqual(1, s1.energy, "Stage 1 energy should be 1");
            Assert.AreEqual(-1, s1.times_atk, "Stage 1 times_atk should be -1 (unlimited)");
            Assert.IsNotNull(s1.data_monster);
            Assert.GreaterOrEqual(s1.data_monster.Length, 1);
            Assert.AreEqual(80, s1.data_monster[0].hp, "Stage 1 monster[0].hp should be 80");
            Assert.AreEqual(13, s1.data_monster[0].atk, "Stage 1 monster[0].atk should be 13");

            var s1001 = MonsterSpawner.GetStageData(1001);
            Assert.IsNotNull(s1001, "Stage 1001 data missing from map.txt");
            Assert.AreEqual(5, s1001.energy, "Stage 1001 energy should be 5");
            Assert.AreEqual(3, s1001.times_atk, "Stage 1001 times_atk should be 3");
            Assert.IsNotNull(s1001.data_monster);
            Assert.GreaterOrEqual(s1001.data_monster.Length, 1);
            Assert.AreEqual(160, s1001.data_monster[0].hp, "Stage 1001 monster[0].hp should be 160");
            Assert.AreEqual(27, s1001.data_monster[0].atk, "Stage 1001 monster[0].atk should be 27");
        }

        [Test]
        public void MapArchiveCatalog_Loads267Maps_AndExcludesTestMapsFromPvP()
        {
            string mapDir = BoomBaAssetPaths.ResolveAssetDir("Database", "map");
            Assert.IsTrue(Directory.Exists(mapDir), $"Map dir missing: {mapDir}");
            string[] files = Directory.GetFiles(mapDir, "map_*.json");
            Assert.AreEqual(267, files.Length, "Expected 267 map_*.json files");

            var excluded = new HashSet<int> { 999, 9000, 9998, 9999, 10000, 10001 };
            foreach (string theme in MapArchiveCatalog.ThemeOrder)
            {
                for (int i = 0; i < 5; i++)
                {
                    int picked = MapArchiveCatalog.GetRandomPvpMapInTheme(theme);
                    Assert.IsFalse(excluded.Contains(picked), $"Excluded test map {picked} returned for theme {theme}");
                }
            }
        }

        [Test]
        public void AudioAssets_All43OriginalOggClipsExist()
        {
            string soundsDir = Path.Combine(Application.dataPath, "BoomBaAssets", "Sounds");
            Assert.IsTrue(Directory.Exists(soundsDir), $"Missing Sounds dir: {soundsDir}");
            string[] oggFiles = Directory.GetFiles(soundsDir, "*.ogg", SearchOption.TopDirectoryOnly);
            Assert.AreEqual(43, oggFiles.Length, "Expected 43 .ogg files in Assets/BoomBaAssets/Sounds/");

            string[] required =
            {
                "levelUp.ogg", "open_chest.ogg", "sm_bet.ogg", "sm_spinning.ogg",
                "sm_result.ogg", "sm_cashout.ogg", "alert.ogg"
            };
            foreach (string name in required)
            {
                var clip = AssetDatabase.LoadAssetAtPath<AudioClip>($"Assets/BoomBaAssets/Sounds/{name}");
                Assert.IsNotNull(clip, $"AudioClip failed to load: {name}");
            }
        }

        [Test]
        public void BattleConsumables_InventoryReadWriteConsume_Works()
        {
            const int testItemId = 47;
            string key = "BoomBa_ConsumeQty_" + testItemId;
            bool hadKey = PlayerPrefs.HasKey(key);
            int oldVal = PlayerPrefs.GetInt(key, 5);
            try
            {
                UfoManager.SetConsumeItemQty(testItemId, 5);
                Assert.AreEqual(5, UfoManager.GetConsumeItemQty(testItemId));
                Assert.IsTrue(UfoManager.TryConsumeItem(testItemId));
                Assert.AreEqual(4, UfoManager.GetConsumeItemQty(testItemId));

                UfoManager.SetConsumeItemQty(testItemId, 0);
                Assert.IsFalse(UfoManager.TryConsumeItem(testItemId));
            }
            finally
            {
                if (hadKey) PlayerPrefs.SetInt(key, oldVal);
                else PlayerPrefs.DeleteKey(key);
                PlayerPrefs.Save();
            }
        }

        [Test]
        public void UnitStats_SlowAndSpeedBoost_DoNotClobberEachOther()
        {
            var gameObject = new GameObject("UnitStatsRegressionTest");
            try
            {
                var stats = gameObject.AddComponent<UnitStats>();
                stats.ApplySlow(0.5f, 2f);
                stats.ApplySpeedBoost(1.5f, 1f);

                Assert.AreEqual(0.75f, stats.SpeedMultiplier, 0.0001f);
            }
            finally
            {
                Object.DestroyImmediate(gameObject);
            }
        }

        [Test]
        public void CampaignPanel_GetStageEnergyCost_MatchesMapTxt()
        {
            Assert.AreEqual(1, CampaignPanelController.GetStageEnergyCost(1));
            Assert.AreEqual(5, CampaignPanelController.GetStageEnergyCost(1001));
        }

        [Test]
        public void LobbyOnlineReward_EnforcesCooldownAfterClaim()
        {
            const string key = "BoomBa_OnlineRewardNextUtc";
            bool hadKey = PlayerPrefs.HasKey(key);
            string oldValue = PlayerPrefs.GetString(key, "0");
            try
            {
                PlayerPrefs.SetString(key, "0");
                Assert.IsTrue(LobbySceneController.CanClaimOnlineReward());

                PlayerPrefs.SetString(key, (System.DateTimeOffset.UtcNow.ToUnixTimeSeconds() + 300).ToString());
                Assert.IsFalse(LobbySceneController.CanClaimOnlineReward());
                Assert.Greater(LobbySceneController.GetOnlineRewardCooldownSeconds(), 0);
            }
            finally
            {
                if (hadKey) PlayerPrefs.SetString(key, oldValue);
                else PlayerPrefs.DeleteKey(key);
                PlayerPrefs.Save();
            }
        }

        [Test]
        public void GameManager_MaterialPoisonDamage_ScalesWithLevelAndMaxHp()
        {
            Assert.AreEqual(20, GameManager.ComputeMaterialPoisonDamage(1000, 1));
            Assert.AreEqual(70, GameManager.ComputeMaterialPoisonDamage(1000, 3));
            Assert.AreEqual(140, GameManager.ComputeMaterialPoisonDamage(1000, 5));
            for (int level = 1; level <= 5; level++)
                Assert.GreaterOrEqual(GameManager.ComputeMaterialPoisonDamage(10, level), 1);
        }

        [Test]
        public void ClanManager_RecordWarClanBattle_BlockedWhenNoClan()
        {
            const string hasClanKey = "BoomBa_Clan_Has";
            const string goldKey = "BoomBa_Gold";
            const int gateId = 7;
            string gatePointsKey = "BoomBa_Clan_WarGatePts_" + gateId;

            bool hadClanKey = PlayerPrefs.HasKey(hasClanKey);
            int oldHasClan = PlayerPrefs.GetInt(hasClanKey, 0);
            bool hadGoldKey = PlayerPrefs.HasKey(goldKey);
            int oldGold = PlayerPrefs.GetInt(goldKey, 100000);
            bool hadGatePointsKey = PlayerPrefs.HasKey(gatePointsKey);
            int oldGatePoints = PlayerPrefs.GetInt(gatePointsKey, 0);
            try
            {
                PlayerPrefs.SetInt(hasClanKey, 0);
                PlayerPrefs.SetInt(goldKey, 12345);
                PlayerPrefs.SetInt(gatePointsKey, 67);

                ClanManager.RecordWarClanBattle(gateId, true);

                Assert.IsFalse(ClanManager.HasClan);
                Assert.AreEqual(12345, PlayerEconomy.Gold, "Gold must not change without a clan");
                Assert.AreEqual(67, ClanManager.GetGatePoints(gateId), "War gate points must not change without a clan");
            }
            finally
            {
                if (hadClanKey) PlayerPrefs.SetInt(hasClanKey, oldHasClan);
                else PlayerPrefs.DeleteKey(hasClanKey);
                if (hadGoldKey) PlayerPrefs.SetInt(goldKey, oldGold);
                else PlayerPrefs.DeleteKey(goldKey);
                if (hadGatePointsKey) PlayerPrefs.SetInt(gatePointsKey, oldGatePoints);
                else PlayerPrefs.DeleteKey(gatePointsKey);
                PlayerPrefs.Save();
            }
        }

        [Test]
        public void ArenaTournament_PreventsDuplicateKnockoutRewardFarm()
        {
            const string statusKey = "BoomBa_Arena_Status";
            const string pointsKey = "BoomBa_Arena_PlayerPoints";
            const string eliminatedKey = "BoomBa_Arena_Eliminated";
            const string endTimestampKey = "BoomBa_Arena_EndUtcSec";
            const string rewardMaskKey = "BoomBa_Arena_KnockoutRewardsClaimed";
            const string goldKey = "BoomBa_Gold";
            const string medalsKey = "BoomBa_PlayerMedals";

            string[] intKeys = { statusKey, pointsKey, eliminatedKey, rewardMaskKey, goldKey, medalsKey };
            var hadIntKey = new bool[intKeys.Length];
            var oldIntValues = new int[intKeys.Length];
            for (int i = 0; i < intKeys.Length; i++)
            {
                hadIntKey[i] = PlayerPrefs.HasKey(intKeys[i]);
                oldIntValues[i] = PlayerPrefs.GetInt(intKeys[i], 0);
            }
            bool hadEndTimestamp = PlayerPrefs.HasKey(endTimestampKey);
            string oldEndTimestamp = PlayerPrefs.GetString(endTimestampKey, "");
            try
            {
                PlayerPrefs.SetInt(statusKey, ArenaTournamentManager.STATUS_ARENA_GROUP_8);
                PlayerPrefs.SetInt(rewardMaskKey, 0);
                PlayerPrefs.SetInt(goldKey, 0);
                PlayerPrefs.SetInt(medalsKey, 0);

                ArenaTournamentManager.RecordArenaMatchResult(true);
                Assert.AreEqual(ArenaTournamentManager.STATUS_ARENA_GROUP_4, ArenaTournamentManager.CurrentStatus);
                Assert.AreEqual(3000, PlayerEconomy.Gold);
                Assert.AreEqual(20, RankSystem.Medals);

                ArenaTournamentManager.SetTournamentStage(ArenaTournamentManager.STATUS_ARENA_GROUP_8);
                Assert.AreEqual(ArenaTournamentManager.STATUS_ARENA_GROUP_4, ArenaTournamentManager.CurrentStatus,
                    "Completed knockout stages cannot be replayed by setting an earlier stage");
                PlayerPrefs.SetInt(statusKey, ArenaTournamentManager.STATUS_ARENA_GROUP_8);
                ArenaTournamentManager.RecordArenaMatchResult(true);
                Assert.AreEqual(3000, PlayerEconomy.Gold, "The GROUP_8 reward must not be paid twice");
                Assert.AreEqual(20, RankSystem.Medals, "The GROUP_8 medal reward must not be paid twice");
                Assert.AreEqual(ArenaTournamentManager.STATUS_ARENA_GROUP_8, ArenaTournamentManager.CurrentStatus);
            }
            finally
            {
                for (int i = 0; i < intKeys.Length; i++)
                {
                    if (hadIntKey[i]) PlayerPrefs.SetInt(intKeys[i], oldIntValues[i]);
                    else PlayerPrefs.DeleteKey(intKeys[i]);
                }
                if (hadEndTimestamp) PlayerPrefs.SetString(endTimestampKey, oldEndTimestamp);
                else PlayerPrefs.DeleteKey(endTimestampKey);
                PlayerPrefs.Save();
            }
        }

        [Test]
        public void BattleConsumable_RejectsInvalidItemIds()
        {
            Assert.IsTrue(BattleConsumableController.IsValidBattleItemId(18));
            Assert.IsTrue(BattleConsumableController.IsValidBattleItemId(38));
            Assert.IsTrue(BattleConsumableController.IsValidBattleItemId(47));
            Assert.IsFalse(BattleConsumableController.IsValidBattleItemId(0));
            Assert.IsFalse(BattleConsumableController.IsValidBattleItemId(99));
            Assert.IsFalse(BattleConsumableController.IsValidBattleItemId(1));
        }

        [Test]
        public void RankSystem_RecordPvpDraw_DoesNotLoseTrophyOrStreak()
        {
            string[] keys = { "BoomBa_PlayerTrophy", "BoomBa_PvpLosses", "BoomBa_WinStreak" };
            bool[] hadKeys = new bool[keys.Length];
            int[] oldValues = new int[keys.Length];
            for (int i = 0; i < keys.Length; i++)
            {
                hadKeys[i] = PlayerPrefs.HasKey(keys[i]);
                oldValues[i] = PlayerPrefs.GetInt(keys[i], 0);
            }
            try
            {
                RankSystem.Trophy = 1234;
                RankSystem.PvpLosses = 7;
                RankSystem.WinStreak = 4;

                int delta = RankSystem.RecordPvpDraw();

                Assert.AreEqual(0, delta);
                Assert.AreEqual(1234, RankSystem.Trophy);
                Assert.AreEqual(7, RankSystem.PvpLosses);
                Assert.AreEqual(4, RankSystem.WinStreak);
            }
            finally
            {
                for (int i = 0; i < keys.Length; i++)
                {
                    if (hadKeys[i]) PlayerPrefs.SetInt(keys[i], oldValues[i]);
                    else PlayerPrefs.DeleteKey(keys[i]);
                }
                PlayerPrefs.Save();
            }
        }

        [Test]
        public void PetFollower_EvolutionRequires5Stars_NotLevel30()
        {
            const string key = "BoomBa_PetStar_4";
            bool hadKey = PlayerPrefs.HasKey(key);
            int oldValue = PlayerPrefs.GetInt(key, 0);
            try
            {
                PlayerPrefs.SetInt(key, 1);
                Assert.AreEqual(4, PetFollower.ResolveActivePetVisualId(4, 30));

                PlayerPrefs.SetInt(key, 5);
                Assert.AreEqual(400, PetFollower.ResolveActivePetVisualId(4, 1));
            }
            finally
            {
                if (hadKey) PlayerPrefs.SetInt(key, oldValue);
                else PlayerPrefs.DeleteKey(key);
                PlayerPrefs.Save();
            }
        }

        [Test]
        public void LuckyBox_And_Craft_RejectInvalidParameters()
        {
            var gameObject = new GameObject("LuckyBoxCraftRegressionTest");
            try
            {
                var luckyBox = gameObject.AddComponent<LuckyBoxPanelController>();
                var craft = gameObject.AddComponent<CraftPanelController>();

                Assert.IsFalse(luckyBox.OpenGoldBox(0));
                Assert.IsFalse(luckyBox.OpenGoldBox(2));
                Assert.IsFalse(luckyBox.OpenGemBox(-1));
                Assert.IsFalse(craft.CraftTier(0));
                Assert.IsFalse(craft.CraftTier(3));
            }
            finally
            {
                Object.DestroyImmediate(gameObject);
            }
        }

        private static int CountDbFiles(string root)
        {
            int count = 0;
            foreach (string f in Directory.GetFiles(root, "*", SearchOption.AllDirectories))
            {
                if (f.EndsWith(".txt", System.StringComparison.OrdinalIgnoreCase) ||
                    f.EndsWith(".json", System.StringComparison.OrdinalIgnoreCase))
                {
                    count++;
                }
            }
            return count;
        }
    }
}
