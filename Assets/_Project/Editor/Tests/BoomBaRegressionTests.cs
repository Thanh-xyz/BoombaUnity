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
            const string starKey = "BoomBa_PetStar_4";
            const string evoKey = "BoomBa_PetEvolved_4";
            bool hadStar = PlayerPrefs.HasKey(starKey);
            int oldStar = PlayerPrefs.GetInt(starKey, 0);
            bool hadEvo = PlayerPrefs.HasKey(evoKey);
            int oldEvo = PlayerPrefs.GetInt(evoKey, 0);
            try
            {
                PlayerPrefs.SetInt(starKey, 1);
                PlayerPrefs.SetInt(evoKey, 0);
                Assert.AreEqual(4, PetFollower.ResolveActivePetVisualId(4, 30));

                // 5 stars alone does NOT transform until evolved with Omega stones
                PlayerPrefs.SetInt(starKey, 5);
                Assert.AreEqual(4, PetFollower.ResolveActivePetVisualId(4, 1));

                PlayerPrefs.SetInt(evoKey, 1);
                Assert.AreEqual(400, PetFollower.ResolveActivePetVisualId(4, 1));
            }
            finally
            {
                if (hadStar) PlayerPrefs.SetInt(starKey, oldStar);
                else PlayerPrefs.DeleteKey(starKey);
                if (hadEvo) PlayerPrefs.SetInt(evoKey, oldEvo);
                else PlayerPrefs.DeleteKey(evoKey);
                PlayerPrefs.Save();
            }
        }

        [Test]
        public void PlayerEconomy_StaminaRegen900s_And_StaminaPotion8()
        {
            string[] intKeys = { "BoomBa_Stamina", "BoomBa_ConsumeQty_8" };
            bool[] hadInt = new bool[intKeys.Length];
            int[] oldInt = new int[intKeys.Length];
            for (int i = 0; i < intKeys.Length; i++) { hadInt[i] = PlayerPrefs.HasKey(intKeys[i]); oldInt[i] = PlayerPrefs.GetInt(intKeys[i], 0); }
            const string tsKey = "BoomBa_StaminaLastRegenUtc";
            bool hadTs = PlayerPrefs.HasKey(tsKey);
            string oldTs = PlayerPrefs.GetString(tsKey, "");
            try
            {
                long t0 = 1_700_000_000L;
                PlayerPrefs.SetInt("BoomBa_Stamina", 28);
                PlayerPrefs.SetString(tsKey, t0.ToString());
                PlayerPrefs.Save();

                PlayerEconomy.RefreshStaminaRegen(t0 + 899);
                Assert.AreEqual(28, PlayerPrefs.GetInt("BoomBa_Stamina"));

                PlayerEconomy.RefreshStaminaRegen(t0 + 900);
                Assert.AreEqual(29, PlayerPrefs.GetInt("BoomBa_Stamina"));

                // Reload at same timestamp must NOT double-grant
                PlayerEconomy.RefreshStaminaRegen(t0 + 900);
                Assert.AreEqual(29, PlayerPrefs.GetInt("BoomBa_Stamina"));

                // Stamina Potion (id 8): +20 stamina, consumes 1 potion (reset regen timestamp to now so real clock doesn't refill first)
                long nowUtc = System.DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                PlayerPrefs.SetInt("BoomBa_Stamina", 5);
                PlayerPrefs.SetString(tsKey, nowUtc.ToString());
                PlayerPrefs.SetInt("BoomBa_ConsumeQty_8", 1);
                PlayerPrefs.Save();
                Assert.IsTrue(PlayerEconomy.TryUseStaminaPotion(1));
                Assert.AreEqual(25, PlayerPrefs.GetInt("BoomBa_Stamina"));
                Assert.AreEqual(0, UfoManager.GetItemQty(8));
                Assert.IsFalse(PlayerEconomy.TryUseStaminaPotion(1)); // out of potions
            }
            finally
            {
                for (int i = 0; i < intKeys.Length; i++)
                {
                    if (hadInt[i]) PlayerPrefs.SetInt(intKeys[i], oldInt[i]);
                    else PlayerPrefs.DeleteKey(intKeys[i]);
                }
                if (hadTs) PlayerPrefs.SetString(tsKey, oldTs);
                else PlayerPrefs.DeleteKey(tsKey);
                PlayerPrefs.Save();
            }
        }

        [Test]
        public void PetStar_UsesFragments_And_EvolutionUses200Omega()
        {
            string[] keys = { "BoomBa_PetStar_4", "BoomBa_PetFrag_4", "BoomBa_PetEvolved_4", "BoomBa_ConsumeQty_28" };
            bool[] had = new bool[keys.Length];
            int[] old = new int[keys.Length];
            for (int i = 0; i < keys.Length; i++) { had[i] = PlayerPrefs.HasKey(keys[i]); old[i] = PlayerPrefs.GetInt(keys[i], 0); }
            try
            {
                PlayerPrefs.SetInt("BoomBa_PetStar_4", 1);
                PlayerPrefs.SetInt("BoomBa_PetFrag_4", 99);
                PlayerPrefs.SetInt("BoomBa_PetEvolved_4", 0);
                PlayerPrefs.SetInt("BoomBa_ConsumeQty_28", 200);
                PlayerPrefs.Save();

                Assert.IsFalse(EquipPanelController.TryUpgradePetStar(4)); // 99 < 100
                PlayerPrefs.SetInt("BoomBa_PetFrag_4", 100);
                Assert.IsTrue(EquipPanelController.TryUpgradePetStar(4));
                Assert.AreEqual(2, EquipPanelController.GetPetStar(4));
                Assert.AreEqual(0, EquipPanelController.GetPetFragments(4));
                Assert.AreEqual(200, PlayerPrefs.GetInt("BoomBa_ConsumeQty_28")); // star-up did NOT touch Omega

                // Cannot evolve at 4 stars
                PlayerPrefs.SetInt("BoomBa_PetStar_4", 4);
                Assert.IsFalse(EquipSubPopupsController.TryEvolvePet(4));

                // Cannot evolve at 5 stars with 199 Omega
                PlayerPrefs.SetInt("BoomBa_PetStar_4", 5);
                PlayerPrefs.SetInt("BoomBa_ConsumeQty_28", 199);
                Assert.IsFalse(EquipSubPopupsController.TryEvolvePet(4));

                // Evolves cleanly at 5 stars with 200 Omega
                PlayerPrefs.SetInt("BoomBa_ConsumeQty_28", 200);
                Assert.IsTrue(EquipSubPopupsController.TryEvolvePet(4));
                Assert.IsTrue(EquipPanelController.IsPetEvolved(4));
                Assert.AreEqual(0, PlayerPrefs.GetInt("BoomBa_ConsumeQty_28"));
            }
            finally
            {
                for (int i = 0; i < keys.Length; i++)
                {
                    if (had[i]) PlayerPrefs.SetInt(keys[i], old[i]);
                    else PlayerPrefs.DeleteKey(keys[i]);
                }
                PlayerPrefs.Save();
            }
        }

        [Test]
        public void VipBenefit_ClaimVip2_GrantsFullGoldPetFragAndBomb()
        {
            string[] keys = { "BoomBa_TotalGemSpent", "BoomBa_VipClaimed_2", "BoomBa_Gold", "BoomBa_PetFrag_5", "BoomBa_BombOwned_28", "BoomBa_ConsumeQty_8" };
            bool[] had = new bool[keys.Length];
            int[] old = new int[keys.Length];
            for (int i = 0; i < keys.Length; i++) { had[i] = PlayerPrefs.HasKey(keys[i]); old[i] = PlayerPrefs.GetInt(keys[i], 0); }
            try
            {
                PlayerPrefs.SetInt("BoomBa_TotalGemSpent", 10000);
                PlayerPrefs.SetInt("BoomBa_VipClaimed_2", 0);
                PlayerPrefs.SetInt("BoomBa_Gold", 1000);
                PlayerPrefs.SetInt("BoomBa_PetFrag_5", 10);
                PlayerPrefs.SetInt("BoomBa_BombOwned_28", 0);
                PlayerPrefs.Save();

                Assert.IsTrue(VipBenefitPanelController.TryClaimVipPackage(2, out string summary));
                Assert.IsFalse(string.IsNullOrEmpty(summary));
                Assert.AreEqual(151000, PlayerEconomy.Gold); // +150,000 Gold from vip_benefit.txt VIP 2
                Assert.AreEqual(30, EquipPanelController.GetPetFragments(5)); // +20 Pet 5 fragments
                Assert.AreEqual(1, PlayerPrefs.GetInt("BoomBa_BombOwned_28", 0)); // Bomb 28 unlocked
                Assert.IsFalse(VipBenefitPanelController.TryClaimVipPackage(2, out _)); // idempotent
            }
            finally
            {
                for (int i = 0; i < keys.Length; i++)
                {
                    if (had[i]) PlayerPrefs.SetInt(keys[i], old[i]);
                    else PlayerPrefs.DeleteKey(keys[i]);
                }
                PlayerPrefs.Save();
            }
        }

        [Test]
        public void GameManager_ResolveMatchDuration_MatchesApkRules()
        {
            Assert.AreEqual(60f, GameManager.ResolveMatchDuration(60, 0, 0));   // map_3002..3004 time=60
            Assert.AreEqual(60f, GameManager.ResolveMatchDuration(0, 200, 0));  // World Boss stage 200
            Assert.AreEqual(120f, GameManager.ResolveMatchDuration(0, 0, 3));   // Zombie mode default 120s
            Assert.AreEqual(180f, GameManager.ResolveMatchDuration(0, 1, 1));   // Normal Campaign / PvP default 180s
        }

        [Test]
        public void EconomyCaps_And_MaterialDefault_And_ClanRequirements()
        {
            string[] intKeys = { "BoomBa_Gold", "BoomBa_Gem", "BoomBa_UserLevel", "BoomBa_BombLv_1", "BoomBa_HeroLv_1", "BoomBa_MatQty_1", "BoomBa_Clan_Has" };
            bool[] had = new bool[intKeys.Length];
            int[] old = new int[intKeys.Length];
            for (int i = 0; i < intKeys.Length; i++) { had[i] = PlayerPrefs.HasKey(intKeys[i]); old[i] = PlayerPrefs.GetInt(intKeys[i], 0); }
            try
            {
                // PACK_22: Caps at Hero 70 & Bomb 150 must reject without spending Gold
                PlayerPrefs.SetInt("BoomBa_Gold", 5_000_000);
                PlayerPrefs.SetInt("BoomBa_HeroLv_1", PlayerEconomy.MaxHeroLevel);
                PlayerPrefs.SetInt("BoomBa_BombLv_1", PlayerEconomy.MaxBombLevel);
                PlayerPrefs.Save();
                Assert.IsFalse(PlayerEconomy.TryUpgradeHero(1, out _, out _));
                Assert.IsFalse(PlayerEconomy.TryUpgradeBomb(1, out _, out _));
                Assert.AreEqual(5_000_000, PlayerEconomy.Gold);

                // PACK_30: MatQty_1 uninitialized starts at 9, +3 must be 12 (never 3!)
                PlayerPrefs.DeleteKey("BoomBa_MatQty_1");
                CraftPanelController.AddMatQty(1, 3);
                Assert.AreEqual(12, CraftPanelController.GetMatQty(1));

                // PACK_37: Clan creation requires Lv.10 and 2,000 Gem
                PlayerPrefs.SetInt("BoomBa_Clan_Has", 0);
                PlayerPrefs.SetInt("BoomBa_UserLevel", 9);
                PlayerPrefs.SetInt("BoomBa_Gem", 2500);
                PlayerPrefs.Save();
                Assert.IsFalse(ClanManager.TryCreateClan("TestClan", "Slogan", 0, out _));
                Assert.AreEqual(2500, PlayerEconomy.Gem);

                PlayerPrefs.SetInt("BoomBa_UserLevel", 10);
                PlayerPrefs.SetInt("BoomBa_Gem", 1999);
                PlayerPrefs.Save();
                Assert.IsFalse(ClanManager.TryCreateClan("TestClan", "Slogan", 0, out _));
                Assert.AreEqual(1999, PlayerEconomy.Gem);
            }
            finally
            {
                for (int i = 0; i < intKeys.Length; i++)
                {
                    if (had[i]) PlayerPrefs.SetInt(intKeys[i], old[i]);
                    else PlayerPrefs.DeleteKey(intKeys[i]);
                }
                PlayerPrefs.Save();
            }
        }

        [Test]
        public void SlotMachine_Paytable_And_BombElement_And_PetFoodLv50()
        {
            // PACK_43: slot_machine.txt authentic paytable
            Assert.AreEqual(500, SlotMachinePanelController.EvaluatePayMultiplier(2, 2, 2));
            Assert.AreEqual(10, SlotMachinePanelController.EvaluatePayMultiplier(10, 10, 10));
            Assert.AreEqual(5, SlotMachinePanelController.EvaluatePayMultiplier(10, 10, 1));
            Assert.AreEqual(2, SlotMachinePanelController.EvaluatePayMultiplier(10, 1, 3));

            // PACK_71: Bomb explosion element table [1, 5, 6, 7, 1, 8]
            Assert.AreEqual(1, BoomBa.Bomb.BombManager.ResolveExplosivePrefabId(0));
            Assert.AreEqual(5, BoomBa.Bomb.BombManager.ResolveExplosivePrefabId(1));
            Assert.AreEqual(6, BoomBa.Bomb.BombManager.ResolveExplosivePrefabId(2));
            Assert.AreEqual(7, BoomBa.Bomb.BombManager.ResolveExplosivePrefabId(3));
            Assert.AreEqual(1, BoomBa.Bomb.BombManager.ResolveExplosivePrefabId(4));
            Assert.AreEqual(8, BoomBa.Bomb.BombManager.ResolveExplosivePrefabId(5));

            // PACK_23: Pet Lv.50 long EXP prevents Int32 overflow at Lv.47+
            Assert.Greater(PetFoodPanelController.ExpPetUpLevelLong(47), (long)int.MaxValue);
            PetFoodPanelController.SimulateLevelAfterFeed(50, 0, 50000, out int outLv, out int outExp);
            Assert.AreEqual(50, outLv);
            Assert.AreEqual(0, outExp);
        }

        [Test]
        public void SuperCampaignDrops_And_ForgeSuccessRate_MatchApk()
        {
            // PACK_26: Super stage 1003 has type=9 fruit drop (percent=70)
            var st1003 = BoomBa.Monster.MonsterSpawner.GetStageData(1003);
            Assert.IsNotNull(st1003);
            Assert.IsNotNull(st1003.drop_item);
            Assert.Greater(st1003.drop_item.Length, 0);
            var hitDrops = GameManager.RollStageFruitDrops(st1003, 0.50f);
            Assert.Greater(hitDrops.Count, 0);
            var missDrops = GameManager.RollStageFruitDrops(st1003, 0.95f);
            Assert.AreEqual(0, missDrops.Count);

            // PACK_31+32: Forge success rate formula round(pts/req*100) + 30 if Lucky Charm
            Assert.AreEqual(50, UpgradePanelController.CalculateForgeSuccessRate(5, 10, false));
            Assert.AreEqual(80, UpgradePanelController.CalculateForgeSuccessRate(5, 10, true));
            Assert.AreEqual(100, UpgradePanelController.CalculateForgeSuccessRate(10, 10, true));
        }

        [Test]
        public void Sweep15Unification_SellTable_And_BossTimerFormat()
        {
            // PACK_29: SweepTickets unified with BoomBa_ConsumeQty_15
            string[] keys = { "BoomBa_ConsumeQty_15", "BoomBa_SweepTickets" };
            bool[] had = new bool[keys.Length];
            int[] old = new int[keys.Length];
            for (int i = 0; i < keys.Length; i++) { had[i] = PlayerPrefs.HasKey(keys[i]); old[i] = PlayerPrefs.GetInt(keys[i], 0); }
            try
            {
                PlayerPrefs.SetInt("BoomBa_ConsumeQty_15", 10);
                PlayerPrefs.Save();
                Assert.AreEqual(10, PlayerEconomy.SweepTickets);
                UfoManager.AddItem(15, 5);
                Assert.AreEqual(15, PlayerEconomy.SweepTickets);
                Assert.IsTrue(PlayerEconomy.TrySpendSweepTickets(3));
                Assert.AreEqual(12, UfoManager.GetItemQty(15));
            }
            finally
            {
                for (int i = 0; i < keys.Length; i++)
                {
                    if (had[i]) PlayerPrefs.SetInt(keys[i], old[i]);
                    else PlayerPrefs.DeleteKey(keys[i]);
                }
                PlayerPrefs.Save();
            }

            // PACK_36: thanhly.json lookup by exact (type, rank)
            Assert.Greater(ShopAndSellPanelController.LookupSellGold(7, 1), 0);
            Assert.AreEqual(0, ShopAndSellPanelController.LookupSellGold(999, 1));

            // PACK_67: MM:SS timer format (82s -> 01:22, never 00:82)
            Assert.AreEqual("01:22", RoomBossExplorationController.FormatClearTime(82f));
            Assert.AreEqual("00:05", RoomBossExplorationController.FormatClearTime(5f));
        }

        [Test]
        public void UfoStatPoints_Cap200k_And_ActivityTipLoaded()
        {
            string[] keys = { "BoomBa_UfoHpPts_1", "BoomBa_UfoAtkPts_1" };
            bool[] had = new bool[keys.Length];
            int[] old = new int[keys.Length];
            for (int i = 0; i < keys.Length; i++) { had[i] = PlayerPrefs.HasKey(keys[i]); old[i] = PlayerPrefs.GetInt(keys[i], 0); }
            try
            {
                PlayerPrefs.SetInt("BoomBa_UfoHpPts_1", 199990);
                PlayerPrefs.SetInt("BoomBa_UfoAtkPts_1", 0);
                PlayerPrefs.Save();
                Assert.IsTrue(UfoManager.TryAddUfoStatPoints(1, true, 50));
                Assert.AreEqual(UfoManager.MaxUfoStatPoints, UfoManager.GetUfoBonusHpPoints(1));
                Assert.IsFalse(UfoManager.TryAddUfoStatPoints(1, true, 10)); // already at cap
                Assert.IsTrue(UfoManager.TryAddUfoStatPoints(1, false, 100));
                Assert.AreEqual(100, UfoManager.GetUfoBonusAtkPoints(1));
            }
            finally
            {
                for (int i = 0; i < keys.Length; i++)
                {
                    if (had[i]) PlayerPrefs.SetInt(keys[i], old[i]);
                    else PlayerPrefs.DeleteKey(keys[i]);
                }
                PlayerPrefs.Save();
            }

            // PACK_61: tip_action.txt loaded for activity IDs
            Assert.IsFalse(string.IsNullOrEmpty(ExplorationActivitiesController.GetActivityTip(1)));
        }

        [Test]
        public void MicroBatch9_PetFormula_PetUnequip_And_EndGameDropSummary()
        {
            // PACK_24: Unified APK Pet stat formula: base + (lv-1) * growth * (star+1)
            var mockPet = new PetDbEntry { id = 4, hp = 55, sHp = 9, atk = 60, sAtk = 8 };
            UnitStats.ComputePetStats(mockPet, 2, 1, out int hpLv2S1, out int atkLv2S1);
            Assert.AreEqual(55 + 1 * 9 * 2, hpLv2S1);  // 73
            Assert.AreEqual(60 + 1 * 8 * 2, atkLv2S1); // 76
            UnitStats.ComputePetStats(mockPet, 10, 5, out int hpLv10S5, out int atkLv10S5);
            Assert.AreEqual(55 + 9 * 9 * 6, hpLv10S5);  // 541
            Assert.AreEqual(60 + 9 * 8 * 6, atkLv10S5); // 492
            UnitStats.ComputePetStats(null, 5, 3, out int nullHp, out int nullAtk);
            Assert.AreEqual(0, nullHp);
            Assert.AreEqual(0, nullAtk);

            // PACK_53+54: SelectedPetId = 0 persists safely and PetFollower resolves visual 0
            int oldPet = GameSessionConfig.SelectedPetId;
            try
            {
                GameSessionConfig.SelectedPetId = 0;
                Assert.AreEqual(0, GameSessionConfig.SelectedPetId);
                Assert.AreEqual(0, PetFollower.ResolveActivePetVisualId(0, 50));
            }
            finally
            {
                GameSessionConfig.SelectedPetId = oldPet;
            }

            // PACK_55: EndGame reward drop summaries format cleanly
            Assert.AreEqual("+3 Khoáng sản Vàng", GameManager.FormatMaterialDropSummary(2, 3));
            Assert.AreEqual("", GameManager.FormatMaterialDropSummary(1, 0));
            var fruitSummary = GameManager.FormatFruitDropSummary(new System.Collections.Generic.List<int> { 1, 1, 2 });
            Assert.IsTrue(fruitSummary.Contains("+2 ") && fruitSummary.Contains("+1 "), $"Unexpected fruit summary: {fruitSummary}");
        }

        [Test]
        public void MicroBatch10_Inventory_LevelUpEvent_AvatarLock_And_ActivityGate()
        {
            // PACK_50: Inventory filters + Stamina Potion (id 8) direct use
            string keyPotion = "BoomBa_ConsumeQty_8";
            string keyStamina = "BoomBa_Stamina";
            string keyRegen = "BoomBa_StaminaLastRegenUtc";
            bool hadPotion = PlayerPrefs.HasKey(keyPotion); int oldPotion = PlayerPrefs.GetInt(keyPotion, 0);
            bool hadStamina = PlayerPrefs.HasKey(keyStamina); int oldStamina = PlayerPrefs.GetInt(keyStamina, 100);
            bool hadRegen = PlayerPrefs.HasKey(keyRegen); string oldRegen = PlayerPrefs.GetString(keyRegen, "");
            try
            {
                PlayerPrefs.SetInt(keyPotion, 2);
                PlayerPrefs.SetInt(keyStamina, 5);
                PlayerPrefs.SetString(keyRegen, System.DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString());
                PlayerPrefs.Save();

                var consumables = ShopAndSellPanelController.CollectInventoryEntries(ShopAndSellPanelController.InventoryFilterTab.Consumable);
                Assert.IsTrue(consumables.Exists(e => e.id == 8 && e.usable && e.quantity == 2));

                bool used = ShopAndSellPanelController.TryUseInventoryItem(ShopAndSellPanelController.InventoryFilterTab.Consumable, 8, 1, out string msg);
                Assert.IsTrue(used, msg);
                Assert.AreEqual(25, PlayerEconomy.Stamina);
                Assert.AreEqual(1, PlayerPrefs.GetInt(keyPotion, 0));
            }
            finally
            {
                if (hadPotion) PlayerPrefs.SetInt(keyPotion, oldPotion); else PlayerPrefs.DeleteKey(keyPotion);
                if (hadStamina) PlayerPrefs.SetInt(keyStamina, oldStamina); else PlayerPrefs.DeleteKey(keyStamina);
                if (hadRegen) PlayerPrefs.SetString(keyRegen, oldRegen); else PlayerPrefs.DeleteKey(keyRegen);
                PlayerPrefs.Save();
            }

            // PACK_59: PlayerEconomy.OnUserLevelUp fires cleanly once on AddUserExp level up
            string keyLv = "BoomBa_UserLevel";
            string keyExp = "BoomBa_UserExp";
            bool hadLv = PlayerPrefs.HasKey(keyLv); int oldLv = PlayerPrefs.GetInt(keyLv, 1);
            bool hadExp = PlayerPrefs.HasKey(keyExp); int oldExp = PlayerPrefs.GetInt(keyExp, 0);
            int firedCount = 0;
            int firedOld = 0, firedNew = 0;
            System.Action<int, int> handler = (o, n) => { firedCount++; firedOld = o; firedNew = n; };
            PlayerEconomy.OnUserLevelUp += handler;
            try
            {
                PlayerPrefs.SetInt(keyLv, 1);
                PlayerPrefs.SetInt(keyExp, 0);
                PlayerPrefs.Save();
                int req = PlayerEconomy.ExpUserUpLevel(1);
                Assert.IsTrue(PlayerEconomy.AddUserExp(req + 5));
                Assert.AreEqual(1, firedCount);
                Assert.AreEqual(1, firedOld);
                Assert.AreEqual(2, firedNew);
            }
            finally
            {
                PlayerEconomy.OnUserLevelUp -= handler;
                if (hadLv) PlayerPrefs.SetInt(keyLv, oldLv); else PlayerPrefs.DeleteKey(keyLv);
                if (hadExp) PlayerPrefs.SetInt(keyExp, oldExp); else PlayerPrefs.DeleteKey(keyExp);
                PlayerPrefs.Save();
            }

            // PACK_40: Avatar unlock check blocks locked avatar without mutating selection
            int oldAva = GameSessionConfig.SelectedAvatarIconId;
            string keyLockAva = "BoomBa_AvatarUnlocked_25";
            bool hadLockAva = PlayerPrefs.HasKey(keyLockAva); int oldLockAva = PlayerPrefs.GetInt(keyLockAva, 0);
            try
            {
                PlayerPrefs.DeleteKey(keyLockAva);
                Assert.IsTrue(PlayerProfileController.IsAvatarUnlocked(0));
                Assert.IsTrue(PlayerProfileController.IsAvatarUnlocked(1));
                Assert.IsFalse(PlayerProfileController.IsAvatarUnlocked(25));
                Assert.IsFalse(PlayerProfileController.TrySelectAvatar(25, out _));
                Assert.AreEqual(oldAva, GameSessionConfig.SelectedAvatarIconId);
            }
            finally
            {
                if (hadLockAva) PlayerPrefs.SetInt(keyLockAva, oldLockAva); else PlayerPrefs.DeleteKey(keyLockAva);
                SocialManager.SetAvatarIcon(oldAva);
                PlayerPrefs.Save();
            }

            // PACK_42: Activity floor level gate blocks locked floor BEFORE deducting attempts
            string huntKey = $"BoomBa_HuntAttempts_{System.DateTime.Now:yyyyMMdd}";
            bool hadHunt = PlayerPrefs.HasKey(huntKey); int oldHunt = PlayerPrefs.GetInt(huntKey, 3);
            try
            {
                PlayerPrefs.SetInt(huntKey, 3);
                PlayerPrefs.Save();
                Assert.IsFalse(ExplorationActivitiesController.CanEnterActivityFloor(1, 3, 5, out string reason));
                Assert.IsTrue(reason.Contains("Lv.20"), reason);
                Assert.AreEqual(3, ExplorationActivitiesController.GetRemainingActivityAttempts(1));
                Assert.IsTrue(ExplorationActivitiesController.CanEnterActivityFloor(1, 1, 1, out _));
            }
            finally
            {
                if (hadHunt) PlayerPrefs.SetInt(huntKey, oldHunt); else PlayerPrefs.DeleteKey(huntKey);
                PlayerPrefs.Save();
            }
        }

        [Test]
        public void MicroBatch11_PetPreviewUnequip_ArenaBracket30_And_IntroLowHpAlert()
        {
            // PACK_52: Pet preview does not overwrite equipped pet; UnequipPet sets SelectedPetId = 0
            int oldPet = GameSessionConfig.SelectedPetId;
            var go = new GameObject("MB11_EquipPreviewTest");
            try
            {
                var eq = go.AddComponent<EquipPanelController>();
                GameSessionConfig.SelectedPetId = 3;
                eq.SelectPetForPreview(7);
                Assert.AreEqual(7, eq.PreviewedPetId);
                Assert.AreEqual(3, GameSessionConfig.SelectedPetId);
                EquipPanelController.UnequipPet();
                Assert.AreEqual(0, GameSessionConfig.SelectedPetId);
            }
            finally
            {
                Object.DestroyImmediate(go);
                GameSessionConfig.SelectedPetId = oldPet;
            }

            // PACK_60: Arena 30-slot bracket history persists & reading never alters CurrentStatus
            string keyHist = "BoomBa_Arena_BracketHistory30";
            bool hadHist = PlayerPrefs.HasKey(keyHist);
            string oldHist = PlayerPrefs.GetString(keyHist, "");
            int statusBefore = ArenaTournamentManager.CurrentStatus;
            try
            {
                ArenaTournamentManager.RecordBracketSlot(29, "ChampionVN");
                string[] slots = ArenaTournamentManager.GetBracketHistorySlots();
                Assert.AreEqual(30, slots.Length);
                Assert.AreEqual("ChampionVN", slots[29]);
                Assert.AreEqual(statusBefore, ArenaTournamentManager.CurrentStatus);
            }
            finally
            {
                if (hadHist) PlayerPrefs.SetString(keyHist, oldHist); else PlayerPrefs.DeleteKey(keyHist);
                PlayerPrefs.Save();
            }

            // PACK_62: Intro countdown 5s for Team (mode 2), 3s otherwise (APK GameScene.cs:170-176); low-HP alert only on real damage drop
            Assert.AreEqual(5f, GameManager.ResolveIntroCountdownDuration(2, 0), 0.01f);
            Assert.AreEqual(3f, GameManager.ResolveIntroCountdownDuration(3, 0), 0.01f);
            Assert.AreEqual(3f, GameManager.ResolveIntroCountdownDuration(0, 0), 0.01f);
            Assert.AreEqual(3f, GameManager.ResolveIntroCountdownDuration(2, 10), 0.01f);
            Assert.IsFalse(BattleHUD.ShouldTriggerLowHpAlert(-1, 20, 100)); // initial sync must NOT trigger
            Assert.IsFalse(BattleHUD.ShouldTriggerLowHpAlert(20, 20, 100)); // unchanged HP must NOT trigger
            Assert.IsFalse(BattleHUD.ShouldTriggerLowHpAlert(20, 25, 100)); // heal must NOT trigger
            Assert.IsFalse(BattleHUD.ShouldTriggerLowHpAlert(100, 50, 100)); // >30% must NOT trigger
            Assert.IsTrue(BattleHUD.ShouldTriggerLowHpAlert(50, 25, 100));   // real drop to <=30% triggers!
        }

        [Test]
        public void MicroBatch12_WarClanHistory_WorldBossTiers_And_ShopValidation()
        {
            // PACK_56+58: WarClan history & personal stats sum accurately from local storage
            string keyHas = "BoomBa_Clan_Has";
            string keyHist = "BoomBa_WarClanHistoryJson";
            string keyGate1 = "BoomBa_Clan_WarGatePts_1";
            string keyClanExp = "BoomBa_Clan_Exp";
            string keyClanLv = "BoomBa_Clan_Level";
            string keyClanMedals = "BoomBa_Clan_Medals";
            string keyGold = "BoomBa_Gold";
            bool hadHas = PlayerPrefs.HasKey(keyHas); int oldHas = PlayerPrefs.GetInt(keyHas, 0);
            bool hadHist = PlayerPrefs.HasKey(keyHist); string oldHist = PlayerPrefs.GetString(keyHist, "");
            bool hadGate1 = PlayerPrefs.HasKey(keyGate1); int oldGate1 = PlayerPrefs.GetInt(keyGate1, 0);
            bool hadClanExp = PlayerPrefs.HasKey(keyClanExp); int oldClanExp = PlayerPrefs.GetInt(keyClanExp, 0);
            bool hadClanLv = PlayerPrefs.HasKey(keyClanLv); int oldClanLv = PlayerPrefs.GetInt(keyClanLv, 1);
            bool hadClanMedals = PlayerPrefs.HasKey(keyClanMedals); int oldClanMedals = PlayerPrefs.GetInt(keyClanMedals, 0);
            bool hadGold = PlayerPrefs.HasKey(keyGold); int oldGold = PlayerPrefs.GetInt(keyGold, 100000);
            try
            {
                PlayerPrefs.SetInt(keyHas, 1);
                PlayerPrefs.DeleteKey(keyHist);
                PlayerPrefs.Save();

                ClanManager.GetWarClanPersonalStats(out int b0, out int w0, out int p0);
                Assert.AreEqual(0, b0);
                Assert.AreEqual(0, w0);
                Assert.AreEqual(0, p0);

                ClanManager.RecordWarClanBattle(1, true);
                ClanManager.RecordWarClanBattle(1, false);
                ClanManager.GetWarClanPersonalStats(out int b2, out int w2, out int p2);
                Assert.AreEqual(2, b2);
                Assert.AreEqual(1, w2);
                Assert.AreEqual(65, p2); // 50 + 15
            }
            finally
            {
                if (hadHas) PlayerPrefs.SetInt(keyHas, oldHas); else PlayerPrefs.DeleteKey(keyHas);
                if (hadHist) PlayerPrefs.SetString(keyHist, oldHist); else PlayerPrefs.DeleteKey(keyHist);
                if (hadGate1) PlayerPrefs.SetInt(keyGate1, oldGate1); else PlayerPrefs.DeleteKey(keyGate1);
                if (hadClanExp) PlayerPrefs.SetInt(keyClanExp, oldClanExp); else PlayerPrefs.DeleteKey(keyClanExp);
                if (hadClanLv) PlayerPrefs.SetInt(keyClanLv, oldClanLv); else PlayerPrefs.DeleteKey(keyClanLv);
                if (hadClanMedals) PlayerPrefs.SetInt(keyClanMedals, oldClanMedals); else PlayerPrefs.DeleteKey(keyClanMedals);
                if (hadGold) PlayerPrefs.SetInt(keyGold, oldGold); else PlayerPrefs.DeleteKey(keyGold);
                PlayerPrefs.Save();
            }

            // PACK_70: WorldBoss reward tier labels match actual payouts
            WorldBossManager.GetRewardForDamage(3200, out int g3k, out int gem3k);
            Assert.AreEqual(100000, g3k);
            Assert.AreEqual(50, gem3k);
            var tiers = WorldBossManager.GetRewardTierDescriptions();
            Assert.AreEqual(4, tiers.Length);
            Assert.IsTrue(tiers[0].Contains("100,000") && tiers[0].Contains("50"));

            // PACK_83: Shop validation rejects owned / full / not-for-sale / insufficient funds with reasons
            Assert.IsFalse(ShopAndSellPanelController.ValidateShopPurchase(true, false, false, 100, 1000, true, out string rOwned));
            Assert.IsFalse(string.IsNullOrEmpty(rOwned));
            Assert.IsFalse(ShopAndSellPanelController.ValidateShopPurchase(false, true, false, 100, 1000, true, out string rFull));
            Assert.IsFalse(string.IsNullOrEmpty(rFull));
            Assert.IsFalse(ShopAndSellPanelController.ValidateShopPurchase(false, false, true, 100, 1000, true, out string rNotSale));
            Assert.IsFalse(string.IsNullOrEmpty(rNotSale));
            Assert.IsFalse(ShopAndSellPanelController.ValidateShopPurchase(false, false, false, 500, 100, false, out string rPoor));
            Assert.IsTrue(rPoor.Contains("Kim cương"));
            Assert.IsTrue(ShopAndSellPanelController.ValidateShopPurchase(false, false, false, 500, 500, true, out _));
        }

        [Test]
        public void MicroBatch13_LevelMode100_Stamina_Rules_And_Stars()
        {
            // PACK_45: 7 pages (15x6 + 10 = 100)
            Assert.AreEqual(15, LevelModeManager.GetPageLevelCount(1));
            Assert.AreEqual(10, LevelModeManager.GetPageLevelCount(7));
            LevelModeManager.GetPageLevelRange(7, out int s7, out int e7);
            Assert.AreEqual(91, s7);
            Assert.AreEqual(100, e7);

            // PACK_47: Maps 61..69, starter monsters 26/27, base stats 500 HP / 1 bomb / range 1
            Assert.AreEqual(61, LevelModeManager.ResolveLevelMapId(1));
            Assert.AreEqual(69, LevelModeManager.ResolveLevelMapId(9));
            Assert.AreEqual(500, LevelModeManager.LevelPlayerBaseHp);
            Assert.AreEqual(1, LevelModeManager.LevelPlayerBaseBombs);
            Assert.AreEqual(1, LevelModeManager.LevelPlayerBaseRange);
            CollectionAssert.AreEqual(new[] { 26, 27 }, LevelModeManager.GetStarterMonsterIds(1));

            // PACK_48: Star thresholds 59/60/119/120s
            Assert.AreEqual(1, LevelModeManager.ComputeLevelStars(true, 59f));
            Assert.AreEqual(2, LevelModeManager.ComputeLevelStars(true, 60f));
            Assert.AreEqual(2, LevelModeManager.ComputeLevelStars(true, 119f));
            Assert.AreEqual(3, LevelModeManager.ComputeLevelStars(true, 120f));
            Assert.AreEqual(0, LevelModeManager.ComputeLevelStars(false, 180f));

            // PACK_46+48: Independent stamina (15 max, +1/900s, 1 Gem), win-only deduction, cap at 100
            string[] keys = {
                "BoomBa_LevelMode_Stamina", "BoomBa_LevelMode_StaminaUtc",
                "BoomBa_LevelMode_HighestUnlocked", "BoomBa_LevelMode_Stars_1",
                "BoomBa_LevelMode_Score_1", "BoomBa_LevelMode_Stars_100",
                "BoomBa_LevelMode_Score_100", "BoomBa_Gem", "BoomBa_TotalGemSpent"
            };
            bool[] had = new bool[keys.Length];
            string[] oldStr = new string[keys.Length];
            int[] oldInt = new int[keys.Length];
            for (int i = 0; i < keys.Length; i++)
            {
                had[i] = PlayerPrefs.HasKey(keys[i]);
                if (keys[i].EndsWith("Utc")) oldStr[i] = PlayerPrefs.GetString(keys[i], "");
                else oldInt[i] = PlayerPrefs.GetInt(keys[i], 0);
            }
            try
            {
                int campaignStaminaBefore = PlayerEconomy.Stamina;
                long nowUtc = System.DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                PlayerPrefs.SetInt("BoomBa_LevelMode_Stamina", 10);
                PlayerPrefs.SetString("BoomBa_LevelMode_StaminaUtc", (nowUtc - 1800).ToString());
                PlayerPrefs.SetInt("BoomBa_LevelMode_HighestUnlocked", 1);
                PlayerPrefs.SetInt("BoomBa_Gem", 10);
                PlayerPrefs.Save();

                LevelModeManager.RefreshLevelStaminaRegen(nowUtc);
                Assert.AreEqual(12, PlayerPrefs.GetInt("BoomBa_LevelMode_Stamina", 0)); // +2 ticks

                Assert.IsTrue(LevelModeManager.TryBuyLevelStaminaWithGem());
                Assert.AreEqual(13, PlayerPrefs.GetInt("BoomBa_LevelMode_Stamina", 0));
                Assert.AreEqual(9, PlayerEconomy.Gem);

                // Lose does NOT deduct stamina
                LevelModeManager.RecordLevelResult(1, false, 90f, 100, out int loseStars, out int loseNext);
                Assert.AreEqual(0, loseStars);
                Assert.AreEqual(1, loseNext);
                Assert.AreEqual(13, PlayerPrefs.GetInt("BoomBa_LevelMode_Stamina", 0));

                // Win deducts 1 Level stamina & unlocks level 2, without touching Campaign stamina
                LevelModeManager.RecordLevelResult(1, true, 125f, 12500, out int winStars, out int winNext);
                Assert.AreEqual(3, winStars);
                Assert.AreEqual(2, winNext);
                Assert.AreEqual(2, LevelModeManager.HighestUnlockedLevel);
                Assert.AreEqual(12, PlayerPrefs.GetInt("BoomBa_LevelMode_Stamina", 0));
                Assert.AreEqual(campaignStaminaBefore, PlayerEconomy.Stamina);

                // Level 100 never exceeds 100
                LevelModeManager.RecordLevelResult(100, true, 130f, 13000, out _, out int next100);
                Assert.AreEqual(100, next100);
            }
            finally
            {
                for (int i = 0; i < keys.Length; i++)
                {
                    if (!had[i]) PlayerPrefs.DeleteKey(keys[i]);
                    else if (keys[i].EndsWith("Utc")) PlayerPrefs.SetString(keys[i], oldStr[i]);
                    else PlayerPrefs.SetInt(keys[i], oldInt[i]);
                }
                PlayerPrefs.Save();
            }
        }

        [Test]
        public void MicroBatch14_Tutorial_GiftBoxes_LevelTransfer_And_LoginValidation()
        {
            // PACK_65: Login character creation rejects unselected hero (0) or empty name
            Assert.IsFalse(LoginSceneController.ValidateCharacterCreation(0, "Boomer", out _, out string errHero));
            Assert.IsFalse(string.IsNullOrEmpty(errHero));
            Assert.IsFalse(LoginSceneController.ValidateCharacterCreation(1, "   ", out _, out string errName));
            Assert.IsFalse(string.IsNullOrEmpty(errName));
            Assert.IsTrue(LoginSceneController.ValidateCharacterCreation(3, "MocXoanVN", out string clean, out _));
            Assert.AreEqual("MocXoanVN", clean);

            // PACK_49: Tutorial progression persists & completes cleanly
            string keyTutDone = "BoomBa_TutorialCompleted";
            string keyTutStep = "BoomBa_TutorialStep";
            bool hadDone = PlayerPrefs.HasKey(keyTutDone); int oldDone = PlayerPrefs.GetInt(keyTutDone, 0);
            bool hadStep = PlayerPrefs.HasKey(keyTutStep); int oldStep = PlayerPrefs.GetInt(keyTutStep, 0);
            try
            {
                PlayerPrefs.SetInt(keyTutDone, 0);
                PlayerPrefs.SetInt(keyTutStep, 0);
                PlayerPrefs.Save();
                Assert.IsFalse(LoginSceneController.IsTutorialCompleted);
                LoginSceneController.AdvanceTutorialStep();
                Assert.AreEqual(1, LoginSceneController.TutorialStep);
                LoginSceneController.CompleteTutorial();
                Assert.IsTrue(LoginSceneController.IsTutorialCompleted);
                Assert.AreEqual(LoginSceneController.TotalTutorialSteps, LoginSceneController.TutorialStep);
            }
            finally
            {
                if (hadDone) PlayerPrefs.SetInt(keyTutDone, oldDone); else PlayerPrefs.DeleteKey(keyTutDone);
                if (hadStep) PlayerPrefs.SetInt(keyTutStep, oldStep); else PlayerPrefs.DeleteKey(keyTutStep);
                PlayerPrefs.Save();
            }

            // PACK_51: Authentic APK ItemConsumeModel — item 19 transfers Bomb level, item 20 transfers Gadget level; Gift box (7/25/26/27/37)
            string[] keys = { "BoomBa_ConsumeQty_19", "BoomBa_ConsumeQty_20", "BoomBa_ConsumeQty_7", "BoomBa_BombLv_1", "BoomBa_BombLv_2", "BoomBa_GadgetLv_1", "BoomBa_GadgetLv_2", "BoomBa_PetFrag_1" };
            bool[] had = new bool[keys.Length];
            int[] old = new int[keys.Length];
            for (int i = 0; i < keys.Length; i++) { had[i] = PlayerPrefs.HasKey(keys[i]); old[i] = PlayerPrefs.GetInt(keys[i], 0); }
            try
            {
                PlayerPrefs.SetInt("BoomBa_ConsumeQty_19", 1);
                PlayerPrefs.SetInt("BoomBa_ConsumeQty_20", 1);
                PlayerPrefs.SetInt("BoomBa_ConsumeQty_7", 1);
                PlayerPrefs.SetInt("BoomBa_BombLv_1", 12);
                PlayerPrefs.SetInt("BoomBa_BombLv_2", 1);
                PlayerPrefs.SetInt("BoomBa_GadgetLv_1", 15);
                PlayerPrefs.SetInt("BoomBa_GadgetLv_2", 1);
                PlayerPrefs.Save();

                // Invalid / cancelled gift box preserves inventory
                Assert.IsFalse(ShopAndSellPanelController.TryOpenGiftBox(7, 0, out _));
                Assert.AreEqual(1, PlayerPrefs.GetInt("BoomBa_ConsumeQty_7", 0));

                // Valid egg 7 consumes 1 & grants +10 pet fragments
                int fragBefore = PlayerPrefs.GetInt("BoomBa_PetFrag_1", 0);
                Assert.IsTrue(ShopAndSellPanelController.TryOpenGiftBox(7, 1, out _));
                Assert.AreEqual(0, PlayerPrefs.GetInt("BoomBa_ConsumeQty_7", 0));
                Assert.AreEqual(fragBefore + 10, PlayerPrefs.GetInt("BoomBa_PetFrag_1", 0));

                // Item 19 transfers Bomb level 1 -> 2
                Assert.IsTrue(ShopAndSellPanelController.TryTransferBombLevel(1, 2, out _));
                Assert.AreEqual(0, PlayerPrefs.GetInt("BoomBa_ConsumeQty_19", 0));
                Assert.AreEqual(12, PlayerEconomy.GetBombLevel(2));
                Assert.AreEqual(1, PlayerEconomy.GetBombLevel(1));

                // Item 20 transfers Gadget level 1 -> 2
                Assert.IsTrue(ShopAndSellPanelController.TryTransferGadgetLevel(1, 2, out _));
                Assert.AreEqual(0, PlayerPrefs.GetInt("BoomBa_ConsumeQty_20", 0));
                Assert.AreEqual(15, GadgetManager.GetGadgetLevel(2));
                Assert.AreEqual(1, GadgetManager.GetGadgetLevel(1));
            }
            finally
            {
                for (int i = 0; i < keys.Length; i++)
                {
                    if (had[i]) PlayerPrefs.SetInt(keys[i], old[i]);
                    else PlayerPrefs.DeleteKey(keys[i]);
                }
                PlayerPrefs.Save();
            }
        }

        [Test]
        public void MicroBatch15_PetSkillSfx_LuckyBoxPacing_SlotStop_And_LobbyBadges()
        {
            // PACK_75: Authentic APK Pet skill SFX table (IDs 3..11, 0 -> empty)
            Assert.AreEqual("", PetSkillController.ResolvePetSkillSfxName(0));
            Assert.AreEqual("shield", PetSkillController.ResolvePetSkillSfxName(3));
            Assert.AreEqual("heal", PetSkillController.ResolvePetSkillSfxName(4));
            Assert.AreEqual("bomb_invisible", PetSkillController.ResolvePetSkillSfxName(6));
            Assert.AreEqual("anti_radar", PetSkillController.ResolvePetSkillSfxName(7));
            Assert.AreEqual("steal_shield", PetSkillController.ResolvePetSkillSfxName(8));
            Assert.AreEqual("popsicle_breaker", PetSkillController.ResolvePetSkillSfxName(9));
            Assert.AreEqual("radar", PetSkillController.ResolvePetSkillSfxName(10));

            // PACK_79: LuckyBox 0.5s card reveal pacing
            Assert.AreEqual(0f, LuckyBoxPanelController.ComputeTotalRevealDuration(1), 0.001f);
            Assert.AreEqual(4.5f, LuckyBoxPanelController.ComputeTotalRevealDuration(10), 0.001f);

            // PACK_80: SlotMachine OnDisable cleanly resets spinning state
            var go = new GameObject("MB15_SlotDisableTest");
            try
            {
                var slot = go.AddComponent<SlotMachinePanelController>();
                go.SetActive(false);
                Assert.IsFalse(slot.IsSpinning);
            }
            finally
            {
                Object.DestroyImmediate(go);
            }

            // PACK_81: Lobby notification badge evaluator runs cleanly without throwing
            bool any = LobbySceneController.EvaluateAnyLobbyNotificationBadge(out bool hasMail, out bool hasMission, out bool hasEvent);
            Assert.AreEqual(hasMail || hasMission || hasEvent, any);
        }

        [Test]
        public void MicroBatch16_Ownership_VipAllTypes_HeroExp_And_CosmeticFragments()
        {
            // PACK_21: Starter ownership defaults + persistent grants
            string keyHero5 = "BoomBa_HeroOwned_5";
            string keyBomb28 = "BoomBa_BombOwned_28";
            bool hadH5 = PlayerPrefs.HasKey(keyHero5); int oldH5 = PlayerPrefs.GetInt(keyHero5, 0);
            bool hadB28 = PlayerPrefs.HasKey(keyBomb28); int oldB28 = PlayerPrefs.GetInt(keyBomb28, 0);
            try
            {
                PlayerPrefs.DeleteKey(keyHero5);
                PlayerPrefs.DeleteKey(keyBomb28);
                Assert.IsTrue(EquipPanelController.IsHeroOwnedStrict(1));
                Assert.IsTrue(EquipPanelController.IsHeroOwnedStrict(3));
                Assert.IsFalse(EquipPanelController.IsHeroOwnedStrict(5));
                EquipPanelController.SetHeroOwned(5, true);
                Assert.IsTrue(EquipPanelController.IsHeroOwnedStrict(5));
                Assert.IsTrue(EquipPanelController.IsBombOwnedStrict(1));
                Assert.IsFalse(EquipPanelController.IsBombOwnedStrict(28));
                EquipPanelController.SetBombOwned(28, true);
                Assert.IsTrue(EquipPanelController.IsBombOwnedStrict(28));
            }
            finally
            {
                if (hadH5) PlayerPrefs.SetInt(keyHero5, oldH5); else PlayerPrefs.DeleteKey(keyHero5);
                if (hadB28) PlayerPrefs.SetInt(keyBomb28, oldB28); else PlayerPrefs.DeleteKey(keyBomb28);
                PlayerPrefs.Save();
            }

            // PACK_33: Hero-specific EXP only changes target hero, keeps remainder, stops at Lv.70
            string[] hKeys = { "BoomBa_HeroLv_2", "BoomBa_HeroExp_2", "BoomBa_HeroLv_4", "BoomBa_HeroExp_4" };
            bool[] hadH = new bool[hKeys.Length]; int[] oldH = new int[hKeys.Length];
            for (int i = 0; i < hKeys.Length; i++) { hadH[i] = PlayerPrefs.HasKey(hKeys[i]); oldH[i] = PlayerPrefs.GetInt(hKeys[i], 0); }
            try
            {
                PlayerPrefs.SetInt("BoomBa_HeroLv_2", 1);
                PlayerPrefs.SetInt("BoomBa_HeroExp_2", 0);
                PlayerPrefs.SetInt("BoomBa_HeroLv_4", 1);
                PlayerPrefs.SetInt("BoomBa_HeroExp_4", 0);
                PlayerPrefs.Save();

                int req1 = PlayerEconomy.ExpHeroUpLevel(1);
                Assert.IsTrue(PlayerEconomy.AddHeroExp(2, req1 + 17));
                Assert.AreEqual(2, PlayerEconomy.GetHeroLevel(2));
                Assert.AreEqual(17, PlayerEconomy.GetHeroExp(2));
                Assert.AreEqual(1, PlayerEconomy.GetHeroLevel(4)); // other hero untouched
                Assert.AreEqual(0, PlayerEconomy.GetHeroExp(4));

                // Cap at 70
                PlayerPrefs.SetInt("BoomBa_HeroLv_2", PlayerEconomy.MaxHeroLevel);
                PlayerPrefs.Save();
                Assert.IsFalse(PlayerEconomy.AddHeroExp(2, 999999));
                Assert.AreEqual(PlayerEconomy.MaxHeroLevel, PlayerEconomy.GetHeroLevel(2));
            }
            finally
            {
                for (int i = 0; i < hKeys.Length; i++)
                {
                    if (hadH[i]) PlayerPrefs.SetInt(hKeys[i], oldH[i]); else PlayerPrefs.DeleteKey(hKeys[i]);
                }
                PlayerPrefs.Save();
            }

            // PACK_34: Cosmetic fragment upgrade rejects when short by 1, upgrades cleanly on milestone 19->20
            string keyCLv = "BoomBa_CosmeticLv_99";
            string keyCFrag = "BoomBa_CosmeticFrag_99";
            bool hadCLv = PlayerPrefs.HasKey(keyCLv); int oldCLv = PlayerPrefs.GetInt(keyCLv, 1);
            bool hadCFrag = PlayerPrefs.HasKey(keyCFrag); int oldCFrag = PlayerPrefs.GetInt(keyCFrag, 0);
            try
            {
                int costR1 = CosmeticBonusManager.GetCosmeticUpgradeFragmentCost(1, 1);
                int costR3 = CosmeticBonusManager.GetCosmeticUpgradeFragmentCost(3, 1);
                Assert.Greater(costR3, costR1);

                int cost19 = CosmeticBonusManager.GetCosmeticUpgradeFragmentCost(2, 19);
                PlayerPrefs.SetInt(keyCLv, 19);
                PlayerPrefs.SetInt(keyCFrag, cost19 - 1);
                PlayerPrefs.Save();
                Assert.IsFalse(CosmeticBonusManager.TryUpgradeCosmeticWithFragments(99, 2, out _, out _));
                Assert.AreEqual(cost19 - 1, CosmeticBonusManager.GetCosmeticFragments(99));

                PlayerPrefs.SetInt(keyCFrag, cost19);
                PlayerPrefs.Save();
                Assert.IsTrue(CosmeticBonusManager.TryUpgradeCosmeticWithFragments(99, 2, out int newLv, out _));
                Assert.AreEqual(20, newLv);
                Assert.AreEqual(0, CosmeticBonusManager.GetCosmeticFragments(99));
            }
            finally
            {
                if (hadCLv) PlayerPrefs.SetInt(keyCLv, oldCLv); else PlayerPrefs.DeleteKey(keyCLv);
                if (hadCFrag) PlayerPrefs.SetInt(keyCFrag, oldCFrag); else PlayerPrefs.DeleteKey(keyCFrag);
                PlayerPrefs.Save();
            }
        }

        [Test]
        public void MicroBatch17_BuffaloSlow_StageSpawn_WaterBlast_WarClanWave_And_SuddenDeath()
        {
            // PACK_17: Buffalo slow aura lasts 2s, hits radius <= 3 (not 4), stronger at star 4+
            Assert.AreEqual(2.0f, PetSkillController.BuffaloSlowDuration, 0.001f);
            Assert.IsTrue(PetSkillController.IsWithinBuffaloSlowRange(3));
            Assert.IsFalse(PetSkillController.IsWithinBuffaloSlowRange(4));
            Assert.Less(PetSkillController.GetBuffaloSlowFactor(4), PetSkillController.GetBuffaloSlowFactor(1));

            // PACK_18: Stage spawn count strictly matches data_monster.Length (never invents 6)
            var st1 = MonsterSpawner.GetStageData(1);
            if (st1 != null && st1.data_monster != null)
                Assert.AreEqual(st1.data_monster.Length, MonsterSpawner.ResolveStageSpawnCount(st1));
            Assert.AreEqual(0, MonsterSpawner.ResolveStageSpawnCount(null));

            // PACK_19: Blast rays pass through Water, only HardWall blocks
            Assert.IsFalse(BoomBa.Grid.GridManager.BlocksExplosion(BoomBa.Grid.CellType.Water));
            Assert.IsTrue(BoomBa.Grid.GridManager.BlocksExplosion(BoomBa.Grid.CellType.HardWall));

            // PACK_57 & PACK_76: WarClan Normal vs Super formations + APK special monsters (13 = Shield, 21 = Crab)
            MonsterSpawner.GetWarClanGateFormation(2, false, out int[] normIds, out float normScale);
            MonsterSpawner.GetWarClanGateFormation(2, true, out int[] supIds, out float supScale);
            Assert.Greater(supScale, normScale);
            Assert.Greater(supIds.Length, normIds.Length);
            Assert.IsTrue(MonsterSpawner.IsShieldGuardMonster(13));
            Assert.IsFalse(MonsterSpawner.IsShieldGuardMonster(14));
            Assert.IsTrue(MonsterSpawner.IsCrabSpecialMonster(21));
            Assert.IsFalse(MonsterSpawner.IsCrabSpecialMonster(20));

            // PACK_63: SuddenDeath drop duration 0.3s and disabled in Zombie mode
            Assert.AreEqual(0.3f, BoomBa.Grid.GridManager.FallingBlockDropDuration, 0.001f);
            Assert.IsFalse(BoomBa.Grid.GridManager.ShouldEnableSuddenDeath(3, 0));
            Assert.IsTrue(BoomBa.Grid.GridManager.ShouldEnableSuddenDeath(0, 0));
        }

        [Test]
        public void MicroBatch18_RoomUfo_TrapHeroSfx_FocusRing_ForgeVfx_And_WarClanDecor()
        {
            // PACK_68: Room UFO preview returns 0 when unequipped, or owned ID immediately
            int oldUfo = UfoManager.SelectedUfoId;
            try
            {
                UfoManager.SelectedUfoId = 0;
                Assert.AreEqual(0, UfoManager.ResolveRoomPreviewUfoId());
                UfoManager.SelectedUfoId = 1;
                Assert.AreEqual(1, UfoManager.ResolveRoomPreviewUfoId());
            }
            finally
            {
                UfoManager.SelectedUfoId = oldUfo;
            }

            // PACK_72+74: Trap idle anims & Hero heal/ATK buff SFX names
            Assert.AreEqual("Idle", AudioManager.ResolveTrapIdleAnim(1));
            Assert.AreEqual("Idle", AudioManager.ResolveTrapIdleAnim(2));
            Assert.AreEqual("cuuthuong", AudioManager.ResolveHeroSkillSfxName(1));
            Assert.AreEqual("lens", AudioManager.ResolveHeroSkillSfxName(2));

            // PACK_73, 78, 82: Focus ring cleanup, Forge VFX single-flight guard, WarClan Super decor toggle
            var go = new GameObject("MB18_PolishTest");
            try
            {
                var stats = go.AddComponent<UnitStats>();
                stats.SetFocusRingActive(true);
                Assert.IsTrue(stats.IsFocusRingActive);

                var upg = go.AddComponent<UpgradePanelController>();
                Assert.IsTrue(upg.TryBeginForgeEffect());
                Assert.IsFalse(upg.TryBeginForgeEffect()); // no duplicate VFX
                upg.StopForgeEffect();
                Assert.IsFalse(upg.IsForgeEffectPlaying);

                var war = go.AddComponent<WarClanMapController>();
                war.SetSuperDecorTheme(true);
                Assert.IsTrue(war.IsSuperDecorActive);
                war.SetSuperDecorTheme(false);
                Assert.IsFalse(war.IsSuperDecorActive);

                stats.SetFocusRingActive(false);
                Assert.IsFalse(stats.IsFocusRingActive);
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void ClosureBatch_B00_To_B09_CriticalFixes()
        {
            string[] keys = {
                EquipPanelController.KeyDevUnlockAll,
                "BoomBa_PetStar_1", "BoomBa_PetFrag_1",
                "BoomBa_BombLv_1", "BoomBa_Gold",
                "BoomBa_PetExpLong_1", "BoomBa_PetExp_1",
                "BoomBa_VipClaimed_4", "BoomBa_GadgetOwned_2", "BoomBa_GadgetLv_2", "BoomBa_TotalGemSpent"
            };
            bool[] had = new bool[keys.Length];
            int[] oldInt = new int[keys.Length];
            string[] oldStr = new string[keys.Length];
            for (int i = 0; i < keys.Length; i++)
            {
                had[i] = PlayerPrefs.HasKey(keys[i]);
                if (keys[i].Contains("Long")) oldStr[i] = PlayerPrefs.GetString(keys[i], "");
                else oldInt[i] = PlayerPrefs.GetInt(keys[i], 0);
            }
            try
            {
                // PACK_21: Dev toggle defaults to false and blocks unowned items
                PlayerPrefs.DeleteKey(EquipPanelController.KeyDevUnlockAll);
                Assert.IsFalse(EquipPanelController.UnlockAllForTesting);
                Assert.IsFalse(EquipPanelController.IsBombOwned(68));
                EquipPanelController.UnlockAllForTesting = true;
                Assert.IsTrue(EquipPanelController.IsBombOwned(68));
                EquipPanelController.UnlockAllForTesting = false;
                Assert.IsFalse(EquipPanelController.IsBombOwned(68));

                // PACK_03: Pet star upgrades past 5 up to config cap 20
                EquipPanelController.SetPetStar(1, 5);
                EquipPanelController.SetPetFragments(1, 5000);
                Assert.IsTrue(EquipPanelController.TryUpgradePetStar(1));
                Assert.AreEqual(6, EquipPanelController.GetPetStar(1));
                EquipPanelController.SetPetStar(1, 19);
                Assert.IsTrue(EquipPanelController.TryUpgradePetStar(1));
                Assert.AreEqual(20, EquipPanelController.GetPetStar(1));
                Assert.IsFalse(EquipPanelController.TryUpgradePetStar(1));

                // PACK_22: TryUpgradeBombWithChance blocks at MaxBombLevel (150) without spending Gold
                PlayerPrefs.SetInt("BoomBa_BombLv_1", PlayerEconomy.MaxBombLevel);
                PlayerPrefs.SetInt("BoomBa_Gold", 500000);
                PlayerPrefs.Save();
                Assert.IsFalse(PlayerEconomy.TryUpgradeBombWithChance(1, 100, out bool upg150, out int lv150, out int cost150));
                Assert.IsFalse(upg150);
                Assert.AreEqual(PlayerEconomy.MaxBombLevel, lv150);
                Assert.AreEqual(0, cost150);
                Assert.AreEqual(500000, PlayerEconomy.Gold);

                // PACK_23: Long EXP handles Lv.46 -> Lv.47 (> int.MaxValue) without overflow
                long req47 = PetFoodPanelController.ExpPetUpLevelLong(47);
                Assert.Greater(req47, (long)int.MaxValue);
                PetFoodPanelController.SimulateLevelAfterFeed(46, req47 - 100L, 150L, out int simLv, out long simExp);
                Assert.AreEqual(47, simLv);
                Assert.AreEqual(50L, simExp);

                // PACK_28: VIP4 real reward [20, 2, 1] grants Gadget #2 ownership
                PlayerPrefs.DeleteKey("BoomBa_VipClaimed_4");
                PlayerPrefs.DeleteKey("BoomBa_GadgetOwned_2");
                PlayerPrefs.SetInt("BoomBa_TotalGemSpent", 999999);
                PlayerPrefs.Save();
                Assert.IsTrue(VipBenefitPanelController.TryClaimVipPackage(4, out string vip4Summary));
                Assert.AreEqual(1, PlayerPrefs.GetInt("BoomBa_GadgetOwned_2", 0));
                Assert.IsFalse(string.IsNullOrEmpty(vip4Summary));
            }
            finally
            {
                for (int i = 0; i < keys.Length; i++)
                {
                    if (!had[i]) PlayerPrefs.DeleteKey(keys[i]);
                    else if (keys[i].Contains("Long")) PlayerPrefs.SetString(keys[i], oldStr[i]);
                    else PlayerPrefs.SetInt(keys[i], oldInt[i]);
                }
                PlayerPrefs.Save();
            }
        }

        [Test]
        public void BattleItemDropWeights_And_ApkSpecialItems()
        {
            // Core items (+1 Bomb/Fire/Speed) dominate drop table (>=60%); Heal is excluded from brick drops
            float coreWeight = PowerUpData.GetApkDropWeight(PowerUpType.ExtraBomb)
                + PowerUpData.GetApkDropWeight(PowerUpType.ExtraFire)
                + PowerUpData.GetApkDropWeight(PowerUpType.ExtraSpeed);
            float rareMaxWeight = PowerUpData.GetApkDropWeight(PowerUpType.MaxPower)
                + PowerUpData.GetApkDropWeight(PowerUpType.MaxSpeed)
                + PowerUpData.GetApkDropWeight(PowerUpType.MaxBomb)
                + PowerUpData.GetApkDropWeight(PowerUpType.RedMonster)
                + PowerUpData.GetApkDropWeight(PowerUpType.Superman);
            Assert.GreaterOrEqual(coreWeight, 60f);
            Assert.LessOrEqual(rareMaxWeight, 12f);
            Assert.AreEqual(0f, PowerUpData.GetApkDropWeight(PowerUpType.Heal));

            // ApplyPowerUp handles APK Item_10 (Violet), Item_11 (Blue), Item_12 (Red), Item_41 (ResetSkill)
            var go = new GameObject("ApkItemsTest");
            try
            {
                var stats = go.AddComponent<UnitStats>();
                stats.InitFromData();

                var violet = ScriptableObject.CreateInstance<PowerUpData>();
                violet.type = PowerUpType.VioletMonster;
                stats.ApplyPowerUp(violet);
                Assert.IsTrue(stats.IsChaotic);

                var blue = ScriptableObject.CreateInstance<PowerUpData>();
                blue.type = PowerUpType.BlueMonster;
                stats.ApplyPowerUp(blue);
                Assert.IsTrue(stats.IsAutoBomb);

                var red = ScriptableObject.CreateInstance<PowerUpData>();
                red.type = PowerUpType.RedMonster;
                stats.ApplyPowerUp(red);
                Assert.IsTrue(stats.CanPushBomb);
                Assert.AreEqual(stats.MaxSpeedUnits, stats.MoveSpeed, 0.01f);

                Object.DestroyImmediate(violet);
                Object.DestroyImmediate(blue);
                Object.DestroyImmediate(red);
            }
            finally
            {
                Object.DestroyImmediate(go);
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
