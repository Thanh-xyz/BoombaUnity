using System;
using System.Collections;
using System.Collections.Generic;
using BoomBa.Monster;
using BoomBa.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BoomBa.Core
{
    public enum MatchState
    {
        Playing,
        Win,
        Lose,
        Draw
    }

    public class GameManager : MonoBehaviour
    {
        public static List<int> RollStageFruitDrops(BoomBa.Monster.StageDbEntry stage, float roll01)
        {
            var fruitIds = new List<int>();
            if (stage == null || stage.drop_item == null) return fruitIds;

            for (int i = 0; i < stage.drop_item.Length; i++)
            {
                var item = stage.drop_item[i];
                if (item != null && item.type == 9 && roll01 * 100f < item.percent)
                    fruitIds.Add(item.id);
            }
            return fruitIds;
        }

        public static GameManager Instance { get; private set; }

        // Keyboard, HUD, skills and AI must observe the same match gate.
        public static bool CanResolveHazards => Time.timeScale > 0f &&
            (Instance == null || (Instance.State == MatchState.Playing &&
             !Instance.IsCountdownActive));
        public static bool CanRunGameplay => CanResolveHazards && (Instance == null || !Instance._endingPending);

        [Header("Match Settings")]
        public float matchDurationSeconds = 180f;
        public float endMatchDelay = 0.8f;
        public bool enableIntroCountdown = true;

        [Header("References")]
        public UnitStats playerStats;
        public UnitStats botStats;
        public GameObject botPrefab;

        public MatchState State { get; private set; } = MatchState.Playing;
        public float TimeRemaining { get; private set; }
        public float TotalDuration { get; private set; }
        public int StarCount { get; private set; }
        public int LastRewardGold { get; private set; }
        public int LastRewardExp { get; private set; }
        public int LastRewardGem { get; private set; }
        public string LastRewardItemsSummary { get; private set; } = "";

        public static string FormatMaterialDropSummary(int tier, int qty)
        {
            int clampedTier = Mathf.Clamp(tier, 1, 3);
            int clampedQty = Mathf.Max(0, qty);
            if (clampedQty <= 0) return "";
            string matName = clampedTier switch
            {
                1 => "Khoáng sản Bạc",
                2 => "Khoáng sản Vàng",
                _ => "Khoáng sản Kim Cương"
            };
            return $"+{clampedQty} {matName}";
        }

        public static string FormatFruitDropSummary(List<int> fruitIds)
        {
            if (fruitIds == null || fruitIds.Count == 0) return "";
            var counts = new Dictionary<int, int>();
            var order = new List<int>();
            for (int i = 0; i < fruitIds.Count; i++)
            {
                int id = fruitIds[i];
                if (!counts.ContainsKey(id))
                {
                    counts[id] = 0;
                    order.Add(id);
                }
                counts[id]++;
            }

            var parts = new List<string>(order.Count);
            for (int i = 0; i < order.Count; i++)
            {
                int id = order[i];
                string name = BoomBa.UI.PetFoodPanelController.GetFruitName(id);
                parts.Add($"+{counts[id]} {name}");
            }
            return string.Join(", ", parts);
        }
        public int LastTrophyDelta { get; private set; }
        public string RestartFailureReason { get; private set; }

        public bool IsCountdownActive { get; private set; }
        public float CountdownRemaining { get; private set; }
        public bool IsSuddenDeathActive { get; private set; }
        public int SuddenDeathBlocksDropped { get; private set; }

        public event Action<MatchState> OnMatchEnded;
        public event Action<string> OnCountdownTick;
        public event Action OnSuddenDeathStarted;

        private bool _endingPending;
        private bool _eliminationCheckPending;
        private bool _restartRequested;
        private Coroutine _countdownCo;
        private float _suddenDeathDropTimer;
        private float _toxicTickTimer;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            TotalDuration = ResolveMatchDuration(0,
                GameSessionConfig.UseSessionInBattle ? GameSessionConfig.SelectedCampaignStageId : 0,
                GameSessionConfig.UseSessionInBattle ? GameSessionConfig.SelectedMode : 0);
            TimeRemaining = TotalDuration;
        }

        private void Start()
        {
            // GridManager loads the selected JSON map in Awake, so resolve the final timer here.
            int mapTime = BoomBa.Grid.GridManager.Instance != null
                ? BoomBa.Grid.GridManager.Instance.CurrentMapTime
                : 0;
            int campStage = GameSessionConfig.UseSessionInBattle ? GameSessionConfig.SelectedCampaignStageId : 0;
            int selectedMode = GameSessionConfig.UseSessionInBattle ? GameSessionConfig.SelectedMode : 0;
            matchDurationSeconds = ResolveMatchDuration(mapTime, campStage, selectedMode);
            TotalDuration = matchDurationSeconds;
            TimeRemaining = TotalDuration;

            if (playerStats != null)
            {
                playerStats.OnDied += HandleUnitDied;
                // PACK_47: Authentic APK GameOfflineScene rules for 100-Level Mode (500 HP, 1 bomb, range 1)
                if (GameSessionConfig.UseSessionInBattle && GameSessionConfig.SelectedLevelModeId > 0)
                {
                    playerStats.ApplyLevelModeOverride(
                        LevelModeManager.LevelPlayerBaseHp,
                        LevelModeManager.LevelPlayerBaseBombs,
                        LevelModeManager.LevelPlayerBaseRange);
                }
            }

            // LOGIC_01 / DUNGEON_01: Disable enemy PvP bot in pure PvE Campaign / Boss / WorldBoss / Activities / LevelMode
            bool isPurePve = GameSessionConfig.UseSessionInBattle &&
                             (GameSessionConfig.SelectedCampaignStageId > 0 || GameSessionConfig.SelectedLevelModeId > 0 || GameSessionConfig.SelectedMode == 1 || GameSessionConfig.SelectedActivityType > 0);
            if (isPurePve && botStats != null)
            {
                botStats.OnDied -= HandleUnitDied;
                botStats.gameObject.SetActive(false);
            }
            else if (botStats != null)
            {
                botStats.OnDied += HandleUnitDied;
                if (GameSessionConfig.UseSessionInBattle)
                {
                    if (GameSessionConfig.MatchedOpponentHeroId >= 1 && GameSessionConfig.MatchedOpponentHeroId <= 7)
                    {
                        botStats.heroDbId = GameSessionConfig.MatchedOpponentHeroId;
                        botStats.InitFromData();
                    }
                    if (GameSessionConfig.SelectedWarClanGateId > 0 && GameSessionConfig.IsWarClanSuperMode)
                    {
                        botStats.ScaleMaxHp(1.35f);
                    }
                }
            }

            // P09: 2v2 Team Mode (SelectedMode == 2), P12: Zombie Survival (SelectedMode == 3)
            if (GameSessionConfig.UseSessionInBattle && GameSessionConfig.SelectedMode == 2 && botPrefab != null)
            {
                Spawn2v2Bots();
            }
            else if (GameSessionConfig.UseSessionInBattle && GameSessionConfig.SelectedMode == 3 && botPrefab != null)
            {
                SpawnZombieMode();
            }

            if (enableIntroCountdown)
            {
                StartIntroCountdown();
            }
        }

        public void StartIntroCountdown()
        {
            if (_countdownCo != null) StopCoroutine(_countdownCo);
            _countdownCo = StartCoroutine(IntroCountdownRoutine());
        }

        public static float ResolveIntroCountdownDuration(int selectedMode, int campStage)
        {
            // Authentic APK GameScene.cs:170-176: TEAM (mode 2) = 5s, all other modes = 3s
            if (campStage == 0 && selectedMode == 2) return 5f;
            return 3f;
        }

        private IEnumerator IntroCountdownRoutine()
        {
            IsCountdownActive = true;
            int campStage = GameSessionConfig.UseSessionInBattle ? GameSessionConfig.SelectedCampaignStageId : 0;
            float totalSec = ResolveIntroCountdownDuration(GameSessionConfig.SelectedMode, campStage);
            CountdownRemaining = totalSec;

            string[] steps = totalSec >= 5f
                ? new[] { "5", "4", "3", "2", "1", "CHIẾN!" }
                : new[] { "3", "2", "1", "CHIẾN!" };
            float[] durs = totalSec >= 5f
                ? new[] { 0.9f, 0.9f, 0.9f, 0.9f, 0.9f, 0.5f }
                : new[] { 0.85f, 0.85f, 0.85f, 0.45f };

            for (int i = 0; i < steps.Length; i++)
            {
                OnCountdownTick?.Invoke(steps[i]);
                float t = durs[i];
                while (t > 0f)
                {
                    if (!IsCountdownActive) yield break;
                    t -= Time.deltaTime;
                    CountdownRemaining = Mathf.Max(0f, CountdownRemaining - Time.deltaTime);
                    yield return null;
                }
            }

            IsCountdownActive = false;
            CountdownRemaining = 0f;
            _countdownCo = null;
            OnCountdownTick?.Invoke("");
        }

        public void SkipIntroCountdown()
        {
            if (_countdownCo != null)
            {
                StopCoroutine(_countdownCo);
                _countdownCo = null;
            }
            IsCountdownActive = false;
            CountdownRemaining = 0f;
            OnCountdownTick?.Invoke("");
        }

        public void TriggerSuddenDeathNow()
        {
            if (!IsSuddenDeathActive)
            {
                IsSuddenDeathActive = true;
                _suddenDeathDropTimer = 0.45f;
                AudioManager.Instance?.PlayAlert();
                OnSuddenDeathStarted?.Invoke();
            }
            if (BoomBa.Grid.GridManager.Instance != null && BoomBa.Grid.GridManager.Instance.DropNextSuddenDeathBlock())
                SuddenDeathBlocksDropped++;
        }

        private void SpawnZombieMode()
        {
            if (playerStats != null) playerStats.teamId = 0;
            // Existing bot becomes Patient Zero Zombie!
            if (botStats != null)
            {
                botStats.InfectAsZombie();
                var bc = botStats.GetComponent<BoomBa.AI.BotController>();
                if (bc != null) bc.spawnSlotIndex = 2;
                if (BoomBa.Grid.GridManager.Instance != null)
                    botStats.transform.position = BoomBa.Grid.GridManager.Instance.GridToWorld(BoomBa.Grid.GridManager.Instance.GetSpawnCell(2));
            }
            // Spawn 2 Survivor Ally Bots
            SpawnExtraBot("Survivor_Bot_1", teamId: 0, spawnSlot: 1);
            SpawnExtraBot("Survivor_Bot_2", teamId: 0, spawnSlot: 3);
        }

        private void Spawn2v2Bots()
        {
            if (botStats != null)
            {
                botStats.teamId = 1;
                var bc = botStats.GetComponent<BoomBa.AI.BotController>();
                if (bc != null) bc.spawnSlotIndex = 2;
                if (BoomBa.Grid.GridManager.Instance != null)
                    botStats.transform.position = BoomBa.Grid.GridManager.Instance.GridToWorld(BoomBa.Grid.GridManager.Instance.GetSpawnCell(2));
            }

            SpawnExtraBot("Ally_Bot", teamId: 0, spawnSlot: 1);
            SpawnExtraBot("Enemy_Bot_2", teamId: 1, spawnSlot: 3);
        }

        private void SpawnExtraBot(string objName, int teamId, int spawnSlot)
        {
            Vector3 pos = BoomBa.Grid.GridManager.Instance != null
                ? BoomBa.Grid.GridManager.Instance.GridToWorld(BoomBa.Grid.GridManager.Instance.GetSpawnCell(spawnSlot))
                : Vector3.zero;
            var go = Instantiate(botPrefab, pos, Quaternion.identity);
            go.name = objName;
            var st = go.GetComponent<UnitStats>();
            if (st != null)
            {
                st.isPlayer = false;
                st.teamId = teamId;
                st.enableRescueState = (teamId == 0 || GameSessionConfig.SelectedMode == 2);
                st.OnDied += HandleUnitDied;
            }
            var bc = go.GetComponent<BoomBa.AI.BotController>();
            if (bc != null) bc.spawnSlotIndex = spawnSlot;
        }

        private void OnDestroy()
        {
            for (int i = 0; i < UnitStats.AllUnits.Count; i++)
            {
                if (UnitStats.AllUnits[i] != null)
                    UnitStats.AllUnits[i].OnDied -= HandleUnitDied;
            }
        }

        private void Update()
        {
            if (State != MatchState.Playing || _endingPending) return;
            if (IsCountdownActive) return;

            // DUNGEON_01: Periodic Toxic damage in Material Action (SelectedActivityType == 2)
            if (GameSessionConfig.UseSessionInBattle && GameSessionConfig.SelectedActivityType == 2)
            {
                _toxicTickTimer += Time.deltaTime;
                if (_toxicTickTimer >= 4.0f)
                {
                    _toxicTickTimer = 0f;
                    int level = Mathf.Clamp(GameSessionConfig.SelectedActivityLevel, 1, 5);
                    for (int i = 0; i < UnitStats.AllUnits.Count; i++)
                    {
                        UnitStats u = UnitStats.AllUnits[i];
                        if (u == null || u.teamId != 0 || !u.IsAlive) continue;
                        u.TakeDamage(ComputeMaterialPoisonDamage(u.MaxHp, level));
                        BoomBa.UI.FloatingText.Spawn(u.transform.position + Vector3.up * 0.6f, "ĐỘC!", new Color(0.49f, 0.92f, 0.24f, 1f));
                    }
                }
            }

            // P12 Zombie infection check on contact (<= 0.85f)
            if (GameSessionConfig.UseSessionInBattle && GameSessionConfig.SelectedMode == 3)
            {
                for (int i = 0; i < UnitStats.AllUnits.Count; i++)
                {
                    var z = UnitStats.AllUnits[i];
                    if (z == null || !z.IsAlive || !z.isZombie) continue;
                    for (int j = 0; j < UnitStats.AllUnits.Count; j++)
                    {
                        var s = UnitStats.AllUnits[j];
                        if (s == null || !s.IsAlive || s.isZombie) continue;
                        if (Vector2.Distance(z.transform.position, s.transform.position) <= 0.85f)
                        {
                            s.InfectAsZombie();
                            HandleUnitDied(s);
                        }
                    }
                }
            }

            TimeRemaining -= Time.deltaTime;

            // BATTLE_01: Sudden Death in final 30s of PvP (1v1 & 2v2 ONLY — NOT PvE, Zombie, or Activities)
            int curCampStage = GameSessionConfig.UseSessionInBattle ? GameSessionConfig.SelectedCampaignStageId : 0;
            int curMode = GameSessionConfig.UseSessionInBattle ? GameSessionConfig.SelectedMode : 0;
            int curActivity = GameSessionConfig.UseSessionInBattle ? GameSessionConfig.SelectedActivityType : 0;
            int curWarClan = GameSessionConfig.UseSessionInBattle ? GameSessionConfig.SelectedWarClanGateId : 0;
            bool isPvpSuddenDeathMode = curCampStage == 0 && curActivity == 0 && curWarClan == 0 && (curMode == 0 || curMode == 2);
            if (isPvpSuddenDeathMode)
            {
                if (!IsSuddenDeathActive && TimeRemaining <= 30f && TimeRemaining > 0f)
                {
                    TriggerSuddenDeathNow();
                }
                else if (IsSuddenDeathActive)
                {
                    _suddenDeathDropTimer -= Time.deltaTime;
                    if (_suddenDeathDropTimer <= 0f)
                    {
                        _suddenDeathDropTimer = 0.45f;
                        if (BoomBa.Grid.GridManager.Instance != null && BoomBa.Grid.GridManager.Instance.DropNextSuddenDeathBlock())
                            SuddenDeathBlocksDropped++;
                    }
                }
            }

            if (TimeRemaining <= 0f)
            {
                TimeRemaining = 0f;
                int campStage = GameSessionConfig.UseSessionInBattle ? GameSessionConfig.SelectedCampaignStageId : 0;
                int mode = GameSessionConfig.UseSessionInBattle ? GameSessionConfig.SelectedMode : 0;

                if (campStage == 200)
                {
                    // World Boss 60s ends in Win (records damage & awards rewards)
                    ScheduleEndMatch(MatchState.Win);
                }
                else if ((campStage > 0 && campStage != 200) || mode == 1)
                {
                    // PvE Campaign / Boss timeout without clearing = Lose
                    ScheduleEndMatch(MatchState.Lose);
                }
                else if (mode == 3)
                {
                    // Zombie survival: Win if any non-zombie team 0 survivor is still alive
                    bool anySurvivor = false;
                    for (int i = 0; i < UnitStats.AllUnits.Count; i++)
                    {
                        var u = UnitStats.AllUnits[i];
                        if (u != null && u.teamId == 0 && !u.isZombie && u.IsAlive) { anySurvivor = true; break; }
                    }
                    ScheduleEndMatch(anySurvivor ? MatchState.Win : MatchState.Lose);
                }
                else
                {
                    // PvP (1v1 / 2v2): compare total remaining HP of teamId 0 vs teamId 1
                    int team0Hp = 0, team1Hp = 0;
                    for (int i = 0; i < UnitStats.AllUnits.Count; i++)
                    {
                        var u = UnitStats.AllUnits[i];
                        if (u == null || !u.IsAlive) continue;
                        if (u.teamId == 0) team0Hp += u.CurrentHp;
                        else team1Hp += u.CurrentHp;
                    }
                    if (team0Hp == team1Hp) ScheduleEndMatch(MatchState.Draw);
                    else ScheduleEndMatch(team0Hp > team1Hp ? MatchState.Win : MatchState.Lose);
                }
            }
        }

        private void HandleUnitDied(UnitStats unit)
        {
            if (State != MatchState.Playing || _endingPending) return;
            _eliminationCheckPending = true;
        }

        private void LateUpdate()
        {
            if (!_eliminationCheckPending || State != MatchState.Playing || _endingPending) return;
            _eliminationCheckPending = false;
            MatchState? result = GetEliminationResult();
            if (result.HasValue) ScheduleEndMatch(result.Value, recheckEliminations: true);
        }

        private MatchState? GetEliminationResult()
        {
            bool anyTeam0Alive = false;
            bool anyTeam1Alive = false;
            for (int i = 0; i < UnitStats.AllUnits.Count; i++)
            {
                var u = UnitStats.AllUnits[i];
                if (u == null || (!u.IsAlive && !u.IsBurning)) continue;
                if (u.teamId == 0) anyTeam0Alive = true;
                else anyTeam1Alive = true;
            }

            bool isPurePve = GameSessionConfig.UseSessionInBattle &&
                (GameSessionConfig.SelectedCampaignStageId > 0 || GameSessionConfig.SelectedMode == 1 ||
                 GameSessionConfig.SelectedActivityType > 0);
            if (!anyTeam0Alive)
                return !isPurePve && !anyTeam1Alive ? MatchState.Draw : MatchState.Lose;
            if (!anyTeam1Alive && MonsterController.AllMonsters.Count == 0)
                return MatchState.Win;
            return null;
        }

        public void NotifyMonsterDied()
        {
            if (State != MatchState.Playing || _endingPending) return;
            _eliminationCheckPending = true;
        }

        public static int ComputeStars(MatchState result, float timeRemaining, float totalDuration = 180f)
        {
            if (result != MatchState.Win) return 0;
            int campStage = GameSessionConfig.UseSessionInBattle ? GameSessionConfig.SelectedCampaignStageId : 0;
            if (campStage == 200) return 3;
            float ratio = timeRemaining / Mathf.Max(1f, totalDuration);
            if (ratio >= 0.60f) return 3;
            if (ratio >= 0.30f) return 2;
            return 1;
        }

        public static float ResolveMatchDuration(int mapTimeSeconds, int campStageId, int selectedMode)
        {
            if (mapTimeSeconds > 0) return mapTimeSeconds;
            if (campStageId == 200) return 60f;
            if (selectedMode == 3) return 120f;
            return 180f;
        }

        public static int ComputeMaterialPoisonDamage(int maxHp, int level)
        {
            int percent;
            switch (Mathf.Clamp(level, 1, 5))
            {
                case 1: percent = 2; break;
                case 2: percent = 4; break;
                case 3: percent = 7; break;
                case 4: percent = 10; break;
                default: percent = 14; break;
            }
            return Mathf.Max(1, Mathf.RoundToInt(Mathf.Max(0, maxHp) * (percent / 100f)));
        }

        public void ForceEndMatch(MatchState result, bool immediate = false)
        {
            if (immediate)
                FinalizeEndMatch(result);
            else
                ScheduleEndMatch(result);
        }

        private void ScheduleEndMatch(MatchState result, bool recheckEliminations = false)
        {
            if (State != MatchState.Playing || _endingPending) return;
            _endingPending = true;
            StartCoroutine(EndMatchDelayedRoutine(result, recheckEliminations));
        }

        private IEnumerator EndMatchDelayedRoutine(MatchState result, bool recheckEliminations)
        {
            yield return new WaitForSeconds(endMatchDelay);
            // Lingering flames/chain reactions may finish another unit during the end delay.
            if (recheckEliminations)
            {
                MatchState? currentResult = GetEliminationResult();
                if (!currentResult.HasValue)
                {
                    _endingPending = false;
                    yield break;
                }
                result = currentResult.Value;
            }
            FinalizeEndMatch(result);
        }

        private void FinalizeEndMatch(MatchState result)
        {
            if (State != MatchState.Playing) return;
            State = result;
            StarCount = ComputeStars(result, TimeRemaining, TotalDuration);
            LastRewardGem = 0;
            LastTrophyDelta = 0;
            LastRewardItemsSummary = "";

            // P07/P08/P16/DUNGEON_01: Award Gold & EXP (WorldBoss, 140 Campaign stages, Hunting, Material, 100-Level)
            int campStage = GameSessionConfig.UseSessionInBattle ? GameSessionConfig.SelectedCampaignStageId : 0;
            int levelModeStage = GameSessionConfig.UseSessionInBattle ? GameSessionConfig.SelectedLevelModeId : 0;
            int actType = GameSessionConfig.UseSessionInBattle ? GameSessionConfig.SelectedActivityType : 0;
            int actLv = Mathf.Clamp(GameSessionConfig.SelectedActivityLevel, 1, 5);

            if (levelModeStage > 0)
            {
                int score = Mathf.RoundToInt(Mathf.Max(0f, TimeRemaining) * 100f);
                LevelModeManager.RecordLevelResult(levelModeStage, result == MatchState.Win, TimeRemaining, score, out int lvlStars, out _);
                StarCount = lvlStars;
                LastRewardGold = (result == MatchState.Win) ? (500 + levelModeStage * 25) : 100;
                LastRewardExp = (result == MatchState.Win) ? (50 + levelModeStage * 5) : 15;
            }
            else if (campStage == 200)
            {
                WorldBossManager.RecordBattleDamage(WorldBossManager.CurrentSessionDamage, out int wbGold, out int wbGem);
                LastRewardGold = wbGold;
                LastRewardGem = wbGem;
                LastRewardExp = 120;
                LastRewardItemsSummary = "Thưởng đã gửi vào Hộp thư";
            }
            else if (actType == 1)
            {
                int[] huntGold = { 80000, 120000, 180000, 260000, 400000 };
                LastRewardGold = (result == MatchState.Win) ? huntGold[actLv - 1] : 0;
                LastRewardExp = (result == MatchState.Win) ? (80 + actLv * 25) : 20;
            }
            else if (actType == 2)
            {
                LastRewardGold = (result == MatchState.Win) ? (actLv * 15000) : 0;
                LastRewardExp = (result == MatchState.Win) ? (80 + actLv * 25) : 20;
                if (result == MatchState.Win)
                {
                    int tier = Mathf.Clamp((actLv + 1) / 2, 1, 3);
                    BoomBa.UI.CraftPanelController.AddMatQty(tier, 3);
                    LastRewardItemsSummary = FormatMaterialDropSummary(tier, 3);
                }
            }
            else if ((campStage >= 1 && campStage <= 70) || (campStage >= 1001 && campStage <= 1070))
            {
                var stData = MonsterSpawner.GetStageData(campStage);
                int baseGold = (result == MatchState.Win) ? (stData != null && stData.gold > 0 ? stData.gold : 1000) : 200;
                int baseExp = (result == MatchState.Win) ? (stData != null && stData.exp > 0 ? stData.exp : 100) : 30;
                LastRewardGold = baseGold;
                LastRewardExp = baseExp;
                if (result == MatchState.Win)
                {
                    GameSessionConfig.SetStageStars(campStage, StarCount);
                    List<int> fruitDrops = RollStageFruitDrops(stData, UnityEngine.Random.value);
                    for (int i = 0; i < fruitDrops.Count; i++)
                    {
                        string fruitKey = "BoomBa_FruitQty_" + fruitDrops[i];
                        PlayerPrefs.SetInt(fruitKey, PlayerPrefs.GetInt(fruitKey, 10) + 1);
                    }
                    if (fruitDrops.Count > 0)
                    {
                        PlayerPrefs.Save();
                        LastRewardItemsSummary = FormatFruitDropSummary(fruitDrops);
                    }
                }
            }
            else
            {
                LastRewardGold = (result == MatchState.Win) ? 1000 : 200;
                LastRewardExp = (result == MatchState.Win) ? 100 : 30;
            }
            if (campStage != 200)
                PlayerEconomy.AddGold(LastRewardGold);
            PlayerEconomy.AddUserExp(LastRewardExp);
            MissionManager.ReportEvent(MissionEventType.PlayMatch, 1);
            if (result == MatchState.Win) MissionManager.ReportEvent(MissionEventType.WinMatch, 1);
            if ((GameSessionConfig.SelectedMode == 0 || GameSessionConfig.SelectedMode == 2 || GameSessionConfig.SelectedMode == 3)
                && !GameSessionConfig.IsPracticeMode && campStage == 0 && result != MatchState.Draw)
                LastTrophyDelta = RankSystem.RecordPvpResult(result == MatchState.Win);

            if (GameSessionConfig.IsArenaMatch)
            {
                ArenaTournamentManager.RecordArenaMatchResult(result == MatchState.Win);
                GameSessionConfig.IsArenaMatch = false;
            }

            if (GameSessionConfig.SelectedWarClanGateId > 0)
            {
                ClanManager.RecordWarClanBattle(GameSessionConfig.SelectedWarClanGateId, result == MatchState.Win);
                GameSessionConfig.SelectedWarClanGateId = 0;
            }

            if (BoomBa.Grid.GridManager.Instance != null)
                GameSessionConfig.SetMapBestStars(BoomBa.Grid.GridManager.Instance.mapId, StarCount);

            if (result == MatchState.Win)
            {
                if (campStage > 0) AudioManager.Instance?.PlayClearStage();
                else AudioManager.Instance?.PlayWin();
            }
            else
                AudioManager.Instance?.PlayLose();

            OnMatchEnded?.Invoke(result);
        }

        public bool RestartMatch()
        {
            if (_restartRequested) return true;
            RestartFailureReason = null;
            if (GameSessionConfig.UseSessionInBattle)
            {
                int activity = GameSessionConfig.SelectedActivityType;
                int stage = GameSessionConfig.SelectedCampaignStageId;
                if (stage == 200 && !WorldBossManager.TryConsumeAttempt())
                {
                    RestartFailureReason = "Hết lượt Boss Thế Giới hôm nay!";
                    return false;
                }
                if (stage == 200)
                    WorldBossManager.ResetCurrentMatchDamage();
                if (activity > 0 && !BoomBa.UI.ExplorationActivitiesController.TryConsumeActivityAttempt(activity))
                {
                    RestartFailureReason = "Hết lượt hoạt động hôm nay!";
                    return false;
                }
                bool isCampaignStage = (stage >= 1 && stage <= 70) || (stage >= 1001 && stage <= 1070);
                if (activity == 0 && isCampaignStage &&
                    !BoomBa.UI.CampaignPanelController.TryPayStageEntry(stage, out string failure))
                {
                    RestartFailureReason = failure;
                    return false;
                }
            }
            _restartRequested = true;
            if (GameSessionConfig.UseSessionInBattle
                && GameSessionConfig.SelectedCampaignStageId <= 0
                && GameSessionConfig.SelectedActivityType == 0
                && GameSessionConfig.SelectedWarClanGateId <= 0)
            {
                GameSessionConfig.SelectedMapId = BoomBa.UI.SearchArenaOverlay.PickRandomPvpMapId(GameSessionConfig.SelectedMapId);
            }
            Time.timeScale = 1f;
            BoomBa.UI.SceneLoadingOverlay.LoadScene(SceneManager.GetActiveScene().name);
            return true;
        }
    }
}
