using UnityEngine;

namespace BoomBa.Core
{
    public static class GameSessionConfig
    {
        public const string LoginSceneName = "LoginScene";
        public const string LobbySceneName = "LobbyScene";
        public const string BattleSceneName = "BattleScene";

        private const string KeyPlayerName = "BoomBa_PlayerName";
        private const string KeyHeroId = "BoomBa_SelectedHeroId";
        private const string KeyBombId = "BoomBa_SelectedBombId";
        private const string KeyPetId = "BoomBa_SelectedPetId";
        private const string KeyMapId = "BoomBa_SelectedMapId";
        private const string KeyMode = "BoomBa_SelectedMode";
        private const string KeyMapStarsPrefix = "BoomBa_MapStars_";
        private const string KeyCampaignStage = "BoomBa_CampaignStage";
        private const string KeyCampaignUnlocked = "BoomBa_CampaignUnlocked";
        private const string KeySuperCampaignUnlocked = "BoomBa_SuperCampaignUnlocked";
        private const string KeyStageStarsPrefix = "BoomBa_StageStars_";
        private const string KeyAvatarIconId = "BoomBa_AvatarIconId";

        /// <summary>
        /// Set true when entering BattleScene from LobbyScene so BattleScene applies session selections.
        /// Remains false when hitting Play directly inside BattleScene in Editor for quick default testing.
        /// </summary>
        public static bool UseSessionInBattle = false;
        /// <summary>True only when the player just picked a specific map manually for the upcoming battle.</summary>
        public static bool UserManuallyPickedMap = false;
        public static bool IsSuperBossMode = false;
        public static bool IsPracticeMode = false;
        public static bool IsArenaMatch = false;
        public static bool ReturnToArenaOnLobbyLoad = false;
        public static string MatchedOpponentName = "";
        public static int MatchedOpponentHeroId = 1;
        public static int SelectedWarClanGateId = 0;
        public static bool IsWarClanSuperMode = false;
        /// <summary>0 = None, 1 = Hunting (Đi Săn), 2 = Material (Tinh Thạch)</summary>
        public static int SelectedActivityType = 0;
        public static int SelectedActivityLevel = 1; // 1..5

        /// <summary>0 = normal PvP/PvE, 1..15 = Campaign Stage, 100+bossId = Boss Challenge</summary>
        public static int SelectedCampaignStageId
        {
            get => PlayerPrefs.GetInt(KeyCampaignStage, 0);
            set { PlayerPrefs.SetInt(KeyCampaignStage, value); PlayerPrefs.Save(); }
        }

        public static int CampaignUnlockedStage
        {
            get => Mathf.Clamp(PlayerPrefs.GetInt(KeyCampaignUnlocked, 15), 1, 70);
            set { PlayerPrefs.SetInt(KeyCampaignUnlocked, Mathf.Clamp(value, 1, 70)); PlayerPrefs.Save(); }
        }

        public static int SuperCampaignUnlockedStage
        {
            get => Mathf.Clamp(PlayerPrefs.GetInt(KeySuperCampaignUnlocked, 1001), 1001, 1070);
            set { PlayerPrefs.SetInt(KeySuperCampaignUnlocked, Mathf.Clamp(value, 1001, 1070)); PlayerPrefs.Save(); }
        }

        public static int GetStageStars(int stageId) => Mathf.Clamp(PlayerPrefs.GetInt(KeyStageStarsPrefix + stageId, 0), 0, 3);

        public static void SetStageStars(int stageId, int stars)
        {
            int c = Mathf.Clamp(stars, 0, 3);
            if (c > GetStageStars(stageId))
            {
                PlayerPrefs.SetInt(KeyStageStarsPrefix + stageId, c);
                PlayerPrefs.Save();
            }
            if (c > 0 && stageId >= 1 && stageId < 70 && stageId >= CampaignUnlockedStage)
                CampaignUnlockedStage = stageId + 1;
            else if (c > 0 && stageId >= 1001 && stageId < 1070 && stageId >= SuperCampaignUnlockedStage)
                SuperCampaignUnlockedStage = stageId + 1;
        }

        public static int GetIslandTotalStars(int islandIdx, bool isSuper)
        {
            int baseId = (isSuper ? 1000 : 0) + Mathf.Clamp(islandIdx, 0, 6) * 10;
            int sum = 0;
            for (int i = 1; i <= 10; i++) sum += GetStageStars(baseId + i);
            return sum;
        }

        public static int GetChapter1TotalStars()
        {
            int sum = 0;
            for (int i = 1; i <= 10; i++) sum += GetStageStars(i);
            return sum;
        }

        public static string PlayerName
        {
            get => PlayerPrefs.GetString(KeyPlayerName, "");
            set { PlayerPrefs.SetString(KeyPlayerName, value ?? ""); PlayerPrefs.Save(); }
        }

        public static int SelectedAvatarIconId
        {
            get => Mathf.Clamp(PlayerPrefs.GetInt(KeyAvatarIconId, 0), 0, 32);
            set { PlayerPrefs.SetInt(KeyAvatarIconId, Mathf.Clamp(value, 0, 32)); PlayerPrefs.Save(); }
        }

        public static int SelectedHeroId
        {
            get => Mathf.Clamp(PlayerPrefs.GetInt(KeyHeroId, 5), 1, 17);
            set { PlayerPrefs.SetInt(KeyHeroId, Mathf.Clamp(value, 1, 17)); PlayerPrefs.Save(); }
        }

        public static int SelectedBombId
        {
            get => Mathf.Clamp(PlayerPrefs.GetInt(KeyBombId, 1), 1, 69);
            set { PlayerPrefs.SetInt(KeyBombId, Mathf.Clamp(value, 1, 69)); PlayerPrefs.Save(); }
        }

        public static int SelectedPetId
        {
            get => Mathf.Clamp(PlayerPrefs.GetInt(KeyPetId, 1), 0, 11);
            set { PlayerPrefs.SetInt(KeyPetId, Mathf.Clamp(value, 0, 11)); PlayerPrefs.Save(); }
        }

        public static int SelectedMapId
        {
            get => PlayerPrefs.GetInt(KeyMapId, 1);
            set { PlayerPrefs.SetInt(KeyMapId, value); PlayerPrefs.Save(); }
        }

        /// <summary>0 = inactive, 1..100 = offline Level mode stage (PACK_45..48).</summary>
        public static int SelectedLevelModeId { get; set; }

        /// <summary>0 = PvP Bot, 1 = PvE Monsters, 2 = 2v2 Team, 3 = Zombie Survival</summary>
        public static int SelectedMode
        {
            get => Mathf.Clamp(PlayerPrefs.GetInt(KeyMode, 0), 0, 3);
            set { PlayerPrefs.SetInt(KeyMode, Mathf.Clamp(value, 0, 3)); PlayerPrefs.Save(); }
        }

        public static int GetMapBestStars(int mapId)
        {
            return Mathf.Clamp(PlayerPrefs.GetInt(KeyMapStarsPrefix + mapId, 0), 0, 3);
        }

        public static void SetMapBestStars(int mapId, int stars)
        {
            int clamped = Mathf.Clamp(stars, 0, 3);
            int prev = GetMapBestStars(mapId);
            if (clamped > prev)
            {
                PlayerPrefs.SetInt(KeyMapStarsPrefix + mapId, clamped);
                PlayerPrefs.Save();
            }
        }
    }
}
