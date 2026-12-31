using System.Reflection;
using System.Collections.Generic;
using BoomBa.Core;
using BoomBa.Data;
using BoomBa.Monster;
using BoomBa.Player;
using BoomBa.UI;
using NUnit.Framework;
using UnityEngine;

namespace BoomBa.Editor.Tests
{
    // Isolate static registries so these checks never alter the loaded battle or save data.
    public class GameplayFlowRegressionTests
    {
        private const BindingFlags PrivateInstance = BindingFlags.Instance | BindingFlags.NonPublic;
        private GameObject _root;
        private GameManager _manager;
        private GameManager _previousManager;
        private UnitStats _player;
        private UnitStats _enemy;
        private UnitStats[] _previousUnits;
        private MonsterController[] _previousMonsters;
        private bool _previousUseSession;
        private int _previousActivity;
        private float _previousTimeScale;
        private HashSet<FloatingText> _previousFloaters;

        [SetUp]
        public void SetUp()
        {
            _previousManager = GameManager.Instance;
            _previousUnits = UnitStats.AllUnits.ToArray();
            _previousMonsters = MonsterController.AllMonsters.ToArray();
            _previousUseSession = GameSessionConfig.UseSessionInBattle;
            _previousActivity = GameSessionConfig.SelectedActivityType;
            _previousTimeScale = Time.timeScale;
            _previousFloaters = new HashSet<FloatingText>(Object.FindObjectsByType<FloatingText>(FindObjectsSortMode.None));
            GameSessionConfig.UseSessionInBattle = false;
            Time.timeScale = 1f;
            UnitStats.AllUnits.Clear();
            MonsterController.AllMonsters.Clear();
            _root = new GameObject("GameplayFlowRegression");
            _manager = _root.AddComponent<GameManager>();
            SetManager(_manager);
            _player = MakeUnit("Player", 0);
            _enemy = MakeUnit("Enemy", 1);
        }

        [TearDown]
        public void TearDown()
        {
            foreach (var text in Object.FindObjectsByType<FloatingText>(FindObjectsSortMode.None))
                if (!_previousFloaters.Contains(text)) Object.DestroyImmediate(text.gameObject);
            Object.DestroyImmediate(_root);
            UnitStats.AllUnits.Clear();
            UnitStats.AllUnits.AddRange(_previousUnits);
            MonsterController.AllMonsters.Clear();
            MonsterController.AllMonsters.AddRange(_previousMonsters);
            SetManager(_previousManager);
            GameSessionConfig.UseSessionInBattle = _previousUseSession;
            GameSessionConfig.SelectedActivityType = _previousActivity;
            Time.timeScale = _previousTimeScale;
        }

        [TestCase(0, 0, MatchState.Draw)]
        [TestCase(0, 100, MatchState.Lose)]
        [TestCase(100, 0, MatchState.Win)]
        public void Elimination_UsesBothTeamsFinalHealth(int playerHp, int enemyHp, MatchState expected)
        {
            SetProperty(_player, "CurrentHp", playerHp);
            SetProperty(_enemy, "CurrentHp", enemyHp);
            Assert.AreEqual(expected, ResolveEliminations());
        }

        [Test]
        public void Elimination_LivingOrRescuableTeamsKeepMatchOpen()
        {
            Assert.IsNull(ResolveEliminations());
            SetProperty(_player, "CurrentHp", 0);
            SetProperty(_player, "IsBurning", true);
            Assert.IsNull(ResolveEliminations(), "A burning teammate can still be rescued.");
        }

        [Test]
        public void Elimination_PveMutualDefeatIsLoss()
        {
            GameSessionConfig.UseSessionInBattle = true;
            GameSessionConfig.SelectedActivityType = 1;
            SetProperty(_player, "CurrentHp", 0);
            SetProperty(_enemy, "CurrentHp", 0);
            Assert.AreEqual(MatchState.Lose, ResolveEliminations());
        }

        [Test]
        public void DeathCallbacks_DoNotLockResultBeforeRemainingBlastHits()
        {
            SetProperty(_enemy, "CurrentHp", 0);
            typeof(GameManager).GetMethod("HandleUnitDied", PrivateInstance).Invoke(_manager, new object[] { _enemy });
            Assert.IsFalse((bool)typeof(GameManager).GetField("_endingPending", PrivateInstance).GetValue(_manager));
            SetProperty(_player, "CurrentHp", 0);
            typeof(GameManager).GetMethod("HandleUnitDied", PrivateInstance).Invoke(_manager, new object[] { _player });
            Assert.AreEqual(MatchState.Draw, ResolveEliminations());
        }

        [Test]
        public void GameplayGate_RejectsPauseCountdownPendingAndEndedMatch()
        {
            Assert.IsTrue(GameManager.CanRunGameplay);
            Time.timeScale = 0f;
            Assert.IsFalse(GameManager.CanRunGameplay);
            Time.timeScale = 1f;
            SetProperty(_manager, "IsCountdownActive", true);
            Assert.IsFalse(GameManager.CanRunGameplay);
            SetProperty(_manager, "IsCountdownActive", false);
            typeof(GameManager).GetField("_endingPending", PrivateInstance).SetValue(_manager, true);
            Assert.IsFalse(GameManager.CanRunGameplay);
            Assert.IsTrue(GameManager.CanResolveHazards, "Existing flames and delayed chains must settle before finalization.");
            typeof(GameManager).GetField("_endingPending", PrivateInstance).SetValue(_manager, false);
            SetProperty(_manager, "State", MatchState.Win);
            Assert.IsFalse(GameManager.CanRunGameplay);
        }

        [TestCase(PowerUpType.ExtraBomb)]
        [TestCase(PowerUpType.MaxBomb)]
        [TestCase(PowerUpType.ExtraFire)]
        [TestCase(PowerUpType.MaxPower)]
        [TestCase(PowerUpType.ExtraSpeed)]
        [TestCase(PowerUpType.MaxSpeed)]
        public void PermanentPickup_SurvivesTemporaryMaxBuffExpiry(PowerUpType type)
        {
            SetProperty(_player, "MaxBombs", 1);
            SetProperty(_player, "BombRange", 1);
            SetProperty(_player, "MoveSpeed", 3f);
            _player.ApplyTempMaxBombs(0.1f);
            _player.ApplyRadarMaxRange(0.1f);
            _player.ApplyInvisibilityMaxSpeed(0.1f);
            var pickup = ScriptableObject.CreateInstance<PowerUpData>();
            try
            {
                pickup.type = type;
                _player.ApplyPowerUp(pickup);
                typeof(UnitStats).GetMethod("TickStatuses", PrivateInstance).Invoke(_player, new object[] { 1f });
                int expectedBombs = type == PowerUpType.MaxBomb ? _player.MaxBombsCap : type == PowerUpType.ExtraBomb ? 2 : 1;
                int expectedRange = type == PowerUpType.MaxPower ? _player.MaxRangeCap : type == PowerUpType.ExtraFire ? 2 : 1;
                float expectedSpeed = type == PowerUpType.MaxSpeed ? _player.MaxSpeedUnits :
                    type == PowerUpType.ExtraSpeed ? 3f + GameDatabaseLoader.SpeedStepPerLevel : 3f;
                Assert.AreEqual(expectedBombs, _player.MaxBombs);
                Assert.AreEqual(expectedRange, _player.BombRange);
                Assert.AreEqual(expectedSpeed, _player.MoveSpeed, 0.0001f);
            }
            finally { Object.DestroyImmediate(pickup); }
        }

        [TestCase(1, "Hunt")]
        [TestCase(2, "Mat")]
        public void ActivityAttempts_RetryCannotBypassLastAttempt(int type, string keyPart)
        {
            string key = $"BoomBa_{keyPart}Attempts_{System.DateTime.Now:yyyyMMdd}";
            WithSavedInt(key, () =>
            {
                PlayerPrefs.SetInt(key, 1);
                Assert.IsTrue(ExplorationActivitiesController.TryConsumeActivityAttempt(type));
                Assert.AreEqual(0, PlayerPrefs.GetInt(key));
                Assert.IsFalse(ExplorationActivitiesController.TryConsumeActivityAttempt(type));
                GameSessionConfig.UseSessionInBattle = true;
                GameSessionConfig.SelectedActivityType = type;
                Assert.IsFalse(_manager.RestartMatch());
                Assert.AreEqual(type, GameSessionConfig.SelectedActivityType);
                Assert.IsNotEmpty(_manager.RestartFailureReason);
            });
        }

        [Test]
        public void CampaignEntry_ChargesEnergyAndAttempt_AndRejectsExhaustion()
        {
            const int stage = 1001;
            string attemptKey = $"BoomBa_StageAttempts_{System.DateTime.Now:yyyyMMdd}_{stage}";
            WithSavedInt("BoomBa_Stamina", () => WithSavedInt(attemptKey, () =>
            {
                const string tsKey = "BoomBa_StaminaLastRegenUtc";
                bool hadTs = PlayerPrefs.HasKey(tsKey);
                string oldTs = PlayerPrefs.GetString(tsKey, "");
                try
                {
                    PlayerPrefs.SetString(tsKey, "0");
                    PlayerPrefs.SetInt("BoomBa_Stamina", 10);
                    PlayerPrefs.SetInt(attemptKey, 0);
                    Assert.IsTrue(CampaignPanelController.TryPayStageEntry(stage, out _));
                    Assert.AreEqual(5, PlayerEconomy.Stamina);
                    Assert.AreEqual(1, CampaignPanelController.GetStageAttemptsToday(stage));
                    PlayerPrefs.SetInt(attemptKey, CampaignPanelController.GetStageMaxAttempts(stage));
                    Assert.IsFalse(CampaignPanelController.TryPayStageEntry(stage, out _));
                    Assert.AreEqual(5, PlayerEconomy.Stamina);
                    PlayerPrefs.SetInt(attemptKey, 0);
                    PlayerPrefs.SetInt("BoomBa_Stamina", 0);
                    Assert.IsFalse(CampaignPanelController.TryPayStageEntry(stage, out _));
                    Assert.AreEqual(0, CampaignPanelController.GetStageAttemptsToday(stage));
                }
                finally
                {
                    if (hadTs) PlayerPrefs.SetString(tsKey, oldTs);
                    else PlayerPrefs.DeleteKey(tsKey);
                }
            }));
        }

        private static void WithSavedInt(string key, System.Action action)
        {
            bool hadKey = PlayerPrefs.HasKey(key);
            int value = PlayerPrefs.GetInt(key);
            try { action(); }
            finally
            {
                if (hadKey) PlayerPrefs.SetInt(key, value);
                else PlayerPrefs.DeleteKey(key);
                PlayerPrefs.Save();
            }
        }

        private UnitStats MakeUnit(string name, int team)
        {
            var go = new GameObject(name);
            go.transform.SetParent(_root.transform);
            var stats = go.AddComponent<UnitStats>();
            stats.teamId = team;
            SetProperty(stats, "CurrentHp", 100);
            if (!UnitStats.AllUnits.Contains(stats)) UnitStats.AllUnits.Add(stats);
            return stats;
        }

        private MatchState? ResolveEliminations() => (MatchState?)typeof(GameManager)
            .GetMethod("GetEliminationResult", PrivateInstance).Invoke(_manager, null);

        private static void SetProperty(object target, string name, object value) => target.GetType()
            .GetProperty(name, BindingFlags.Instance | BindingFlags.Public).SetValue(target, value);

        private static void SetManager(GameManager manager) => typeof(GameManager)
            .GetField("<Instance>k__BackingField", BindingFlags.Static | BindingFlags.NonPublic).SetValue(null, manager);
    }
}
