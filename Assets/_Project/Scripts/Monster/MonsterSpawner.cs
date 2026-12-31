using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using BoomBa.Core;
using BoomBa.Grid;
using BoomBa.UI;
using Spine.Unity;
using UnityEngine;

namespace BoomBa.Monster
{
    [Serializable]
    public class StageDbEntry
    {
        public int id;
        public int gold;
        public int exp;
        public int energy = 1;
        public int times_atk = -1;
        public string name;
        public GateBossMonsterJson[] data_monster;
        public StageDropItemEntry[] drop_item;
    }

    [Serializable]
    public class StageDropItemEntry
    {
        public int type;
        public int id;
        public int percent;
    }

    [Serializable]
    public class GateBossMonsterJson
    {
        public int id;
        public int atk;
        public int hp;
    }

    public class MonsterSpawner : MonoBehaviour
    {
        [Serializable]
        private class MapTxtWrapper { public StageDbEntry[] gate_boss; }

        [Header("28 Verified Spine 3.4.02 Monsters (monster/1..28)")]
        public SkeletonDataAsset[] monsterSkeletons;
        public SkeletonDataAsset shieldVfxAsset;
        public bool spawnTestMonsters = false;
        public int testMonsterCount = 3;

        private static List<StageDbEntry> _stages;

        public static IReadOnlyList<StageDbEntry> LoadCampaignStages()
        {
            if (_stages != null) return _stages;
            _stages = new List<StageDbEntry>();
            string path = BoomBa.Core.BoomBaAssetPaths.ResolveAssetPath("Database", "map.txt");
            if (!File.Exists(path)) return _stages;
            try
            {
                string raw = File.ReadAllText(path);
                if (raw.Length > 0 && raw[0] == '\uFEFF') raw = raw.Substring(1);
                raw = Regex.Replace(raw.Trim(), @"(:\s*)""(-?\d+)""", "$1$2");
                var w = JsonUtility.FromJson<MapTxtWrapper>(raw);
                if (w != null && w.gate_boss != null)
                    _stages.AddRange(w.gate_boss);
            }
            catch (Exception ex) { Debug.LogWarning($"[MonsterSpawner] map.txt parse error: {ex.Message}"); }
            return _stages;
        }

        public static int ResolveStageSpawnCount(StageDbEntry stage)
        {
            if (stage == null || stage.data_monster == null) return 0;
            return stage.data_monster.Length;
        }

        public static void GetWarClanGateFormation(int gateId, bool isSuper, out int[] monsterIds, out float hpScale)
        {
            int g = Mathf.Clamp(gateId, 1, 11);
            int baseId = 1 + ((g - 1) * 2) % 20;
            if (isSuper)
            {
                monsterIds = new[] { baseId, baseId + 1, 13, 21 };
                hpScale = 1.6f + g * 0.08f;
            }
            else
            {
                monsterIds = new[] { baseId, baseId + 1, baseId + 2 };
                hpScale = 1.0f + g * 0.05f;
            }
        }

        // Authentic APK: Monster_13.prefab uses Protect_dark (Shield), Monster_21.prefab uses sound_Atk=crab_attack
        public static bool IsShieldGuardMonster(int monsterId) => monsterId == 13;
        public static bool IsCrabSpecialMonster(int monsterId) => monsterId == 21;

        public static StageDbEntry GetStageData(int stageId)
        {
            var list = LoadCampaignStages();
            for (int i = 0; i < list.Count; i++)
                if (list[i].id == stageId) return list[i];
            return null;
        }

        private void Start()
        {
            int levelModeId = GameSessionConfig.UseSessionInBattle ? GameSessionConfig.SelectedLevelModeId : 0;
            int campStage = GameSessionConfig.UseSessionInBattle ? GameSessionConfig.SelectedCampaignStageId : 0;
            int warGateId = GameSessionConfig.UseSessionInBattle ? GameSessionConfig.SelectedWarClanGateId : 0;
            if (levelModeId > 0)
            {
                SpawnLevelModeWave(levelModeId);
            }
            else if (campStage == 200)
            {
                var validCells = GetValidSpawnCells();
                if (validCells.Count > 0)
                    SpawnBossInternal(15, "BOSS THẾ GIỚI (60s)", PopRandomCell(validCells), 50000, 26);
            }
            else if (campStage >= 100 && campStage < 1000)
            {
                SpawnBossChallenge(campStage - 100);
            }
            else if ((campStage >= 1 && campStage <= 70) || (campStage >= 1001 && campStage <= 1070))
            {
                SpawnStageFromMapTxt(campStage);
            }
            else if (warGateId > 0)
            {
                SpawnWarClanGateWave(warGateId, GameSessionConfig.IsWarClanSuperMode);
            }
            else if (GameSessionConfig.UseSessionInBattle && GameSessionConfig.SelectedActivityType == 1)
            {
                SpawnHuntingWave(GameSessionConfig.SelectedActivityLevel);
            }
            else if (GameSessionConfig.UseSessionInBattle && GameSessionConfig.SelectedActivityType == 2)
            {
                SpawnMaterialWave(GameSessionConfig.SelectedActivityLevel);
            }
            else if (spawnTestMonsters || (GameSessionConfig.UseSessionInBattle && GameSessionConfig.SelectedMode == 1))
            {
                SpawnTestWave(testMonsterCount);
            }
        }

        public int SpawnLevelModeWave(int levelId)
        {
            var validCells = GetValidSpawnCells();
            if (validCells.Count == 0 || monsterSkeletons == null || monsterSkeletons.Length == 0) return 0;
            int[] ids = LevelModeManager.GetStarterMonsterIds(levelId);
            int hpBase = 160 + Mathf.Max(0, levelId - 1) * 18;
            int atkBase = 12 + Mathf.Max(0, levelId - 1);
            int spawned = 0;
            for (int i = 0; i < ids.Length && validCells.Count > 0; i++)
            {
                int mId = Mathf.Clamp(ids[i], 1, monsterSkeletons.Length);
                if (SpawnNormalInternal(mId, PopRandomCell(validCells), hpBase, atkBase) != null)
                    spawned++;
            }
            return spawned;
        }

        public int SpawnWarClanGateWave(int gateId, bool isSuper)
        {
            var validCells = GetValidSpawnCells();
            if (validCells.Count == 0 || monsterSkeletons == null || monsterSkeletons.Length == 0) return 0;
            GetWarClanGateFormation(gateId, isSuper, out int[] ids, out float hpScale);
            int spawned = 0;
            for (int i = 0; i < ids.Length && validCells.Count > 0; i++)
            {
                int mId = Mathf.Clamp(ids[i], 1, monsterSkeletons.Length);
                int hp = Mathf.RoundToInt(320f * hpScale);
                int atk = Mathf.RoundToInt(18f * hpScale);
                if (SpawnNormalInternal(mId, PopRandomCell(validCells), hp, atk) != null)
                    spawned++;
            }
            return spawned;
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.M))
            {
                if (MonsterController.AllMonsters.Count > 0)
                    ClearAllMonsters();
                else
                    SpawnTestWave(testMonsterCount);
            }
        }

        public int SpawnStageFromMapTxt(int stageId)
        {
            var stage = GetStageData(stageId);
            var validCells = GetValidSpawnCells();
            if (validCells.Count == 0 || monsterSkeletons == null || monsterSkeletons.Length == 0) return 0;

            int spawned = 0;
            bool isBossStage = (stageId % 10 == 0);
            int island = Mathf.Clamp(((stageId >= 1000 ? stageId - 1000 : stageId) - 1) / 10, 0, 6);
            float superMult = (GameSessionConfig.IsSuperBossMode || stageId >= 1001) ? 1.6f : 1f;

            if (stage != null && stage.data_monster != null && stage.data_monster.Length > 0)
            {
                bool hasExplicitBoss = false;
                for (int k = 0; k < stage.data_monster.Length; k++)
                    if (IsBossMonsterId(stage.data_monster[k].id)) { hasExplicitBoss = true; break; }

                for (int i = 0; i < stage.data_monster.Length && validCells.Count > 0; i++)
                {
                    var m = stage.data_monster[i];
                    int rawId = m.id;
                    int mId = Mathf.Clamp(rawId, 1, monsterSkeletons.Length);

                    bool isBoss = IsBossMonsterId(rawId) || (isBossStage && !hasExplicitBoss && i == stage.data_monster.Length - 1);
                    int scaledHp = m.hp > 0
                        ? m.hp
                        : Mathf.RoundToInt((isBoss ? (240 + island * 220) : (60 + island * 45)) * superMult);
                    int scaledAtk = m.atk > 0
                        ? m.atk
                        : Mathf.RoundToInt((isBoss ? (20 + island * 6) : (12 + island * 4)) * superMult);

                    Vector2Int cell = PopRandomCell(validCells);
                    bool ok = isBoss
                        ? SpawnBossInternal(mId, stage.name, cell, scaledHp, scaledAtk) != null
                        : SpawnNormalInternal(mId, cell, scaledHp, scaledAtk) != null;
                    if (ok) spawned++;
                }
            }
            else
            {
                if (isBossStage)
                {
                    int bossId = Mathf.Clamp(3 + island * 3, 1, monsterSkeletons.Length);
                    if (SpawnBossInternal(bossId, $"Boss Ải {stageId}", PopRandomCell(validCells), Mathf.RoundToInt((240 + island * 220) * superMult), 22) != null)
                        spawned = 1;
                }
                else
                {
                    spawned = SpawnTestWave(3);
                }
            }

            if (spawned > 0)
            {
                string stageBanner = $"ẢI {stageId}: {(stage != null ? stage.name : "PvE")}";
                if (BattleHUD.Instance != null)
                    BattleHUD.Instance.PushKillFeed(stageBanner);
                else
                    FloatingText.Spawn(Vector3.zero, stageBanner + "!", Color.yellow);
            }
            return spawned;
        }

        public int SpawnHuntingWave(int lv)
        {
            var validCells = GetValidSpawnCells();
            if (validCells.Count == 0 || monsterSkeletons == null || monsterSkeletons.Length == 0) return 0;
            int level = Mathf.Clamp(lv, 1, 5);
            int count = 2 + level;
            int spawned = 0;
            for (int i = 0; i < count && validCells.Count > 0; i++)
            {
                int mId = Mathf.Clamp(1 + (i % 10), 1, monsterSkeletons.Length);
                if (SpawnNormalInternal(mId, PopRandomCell(validCells), 60 + level * 35, 10 + level * 3) != null)
                    spawned++;
            }
            if (validCells.Count > 0)
            {
                if (SpawnBossInternal(Mathf.Clamp(3, 1, monsterSkeletons.Length), $"Thủ Lĩnh Đi Săn Lv.{level}", PopRandomCell(validCells), 220 + level * 120, 18 + level * 4) != null)
                    spawned++;
            }
            FloatingText.Spawn(Vector3.zero, $"ĐI SĂN VÀNG CẤP {level}!", Color.yellow);
            return spawned;
        }

        public int SpawnMaterialWave(int lv)
        {
            var validCells = GetValidSpawnCells();
            if (validCells.Count == 0 || monsterSkeletons == null || monsterSkeletons.Length == 0) return 0;
            int level = Mathf.Clamp(lv, 1, 5);
            int count = 2 + level;
            int spawned = 0;
            for (int i = 0; i < count && validCells.Count > 0; i++)
            {
                int mId = Mathf.Clamp(4 + (i % 10), 1, monsterSkeletons.Length);
                if (SpawnNormalInternal(mId, PopRandomCell(validCells), 70 + level * 40, 12 + level * 3) != null)
                    spawned++;
            }
            if (validCells.Count > 0)
            {
                if (SpawnBossInternal(Mathf.Clamp(6, 1, monsterSkeletons.Length), $"Thủ Lĩnh Tinh Thạch Lv.{level}", PopRandomCell(validCells), 240 + level * 130, 20 + level * 4) != null)
                    spawned++;
            }
            FloatingText.Spawn(Vector3.zero, $"ĐẢO TINH THẠCH CẤP {level} (ĐỘC)!", new Color(0.49f, 0.92f, 0.24f, 1f));
            return spawned;
        }

        public BossController SpawnBossChallenge(int bossMonsterId)
        {
            var validCells = GetValidSpawnCells();
            if (validCells.Count == 0 || monsterSkeletons == null || monsterSkeletons.Length == 0) return null;
            int id = Mathf.Clamp(bossMonsterId, 1, monsterSkeletons.Length);
            string bossName = GetBossDisplayName(id);
            var boss = SpawnBossInternal(id, bossName, PopRandomCell(validCells), 260, 24);
            FloatingText.Spawn(Vector3.zero, $"THỬ THÁCH BOSS: {bossName}!", new Color(1f, 0.5f, 0.1f, 1f));
            return boss;
        }

        public int SpawnTestWave(int count = 3)
        {
            var validCells = GetValidSpawnCells();
            if (validCells.Count == 0 || monsterSkeletons == null || monsterSkeletons.Length == 0) return 0;

            int spawned = 0;
            for (int i = 0; i < count && validCells.Count > 0; i++)
            {
                int mId = (i % monsterSkeletons.Length) + 1;
                if (SpawnNormalInternal(mId, PopRandomCell(validCells), 35, 18) != null)
                    spawned++;
            }

            if (spawned > 0)
                FloatingText.Spawn(Vector3.zero, $"SPAWNED {spawned} MONSTERS!", Color.yellow);
            return spawned;
        }

        public void ClearAllMonsters()
        {
            for (int i = MonsterController.AllMonsters.Count - 1; i >= 0; i--)
            {
                if (MonsterController.AllMonsters[i] != null)
                    Destroy(MonsterController.AllMonsters[i].gameObject);
            }
        }

        private MonsterController SpawnNormalInternal(int mId, Vector2Int cell, int hp, int atk)
        {
            var skel = monsterSkeletons[Mathf.Clamp(mId - 1, 0, monsterSkeletons.Length - 1)];
            if (skel == null) return null;
            var go = new GameObject($"Monster_{mId}");
            var mc = go.AddComponent<MonsterController>();
            mc.Initialize(mId, skel, cell, hp, atk);
            return mc;
        }

        private BossController SpawnBossInternal(int mId, string title, Vector2Int cell, int hp, int atk)
        {
            var skel = monsterSkeletons[Mathf.Clamp(mId - 1, 0, monsterSkeletons.Length - 1)];
            if (skel == null) return null;
            var go = new GameObject($"Boss_{mId}");
            var boss = go.AddComponent<BossController>();
            boss.InitializeBoss(mId, title, skel, cell, hp, atk, shieldVfxAsset);
            return boss;
        }

        private static bool IsBossMonsterId(int id) => id == 3 || id == 6 || id == 9 || id == 12 || id == 15 || id == 25 || id == 28;

        public static string GetBossDisplayName(int id)
        {
            switch (id)
            {
                case 3: return "Boss01 (Rừng Xanh)";
                case 6: return "Boss Beast (Bắc Cực)";
                case 15: return "Boss Dark (Hắc Ám)";
                case 12: return "Boss04 Jelly (Kẹo Ngọt)";
                case 9: return "Golem 03 (Núi Lửa)";
                case 25: return "Boss 25";
                case 28: return "Boss Earless";
                default: return $"Boss #{id}";
            }
        }

        private List<Vector2Int> GetValidSpawnCells()
        {
            var list = new List<Vector2Int>();
            var grid = GridManager.Instance;
            if (grid == null) return list;
            Vector2Int pSpawn = grid.GetSpawnCell(0);
            for (int x = 1; x < grid.width - 1; x++)
            {
                for (int y = 1; y < grid.height - 1; y++)
                {
                    var c = new Vector2Int(x, y);
                    if (grid.IsWalkable(c, ignoreBombs: true) && Vector2Int.Distance(c, pSpawn) >= 2.5f)
                        list.Add(c);
                }
            }
            return list;
        }

        private static Vector2Int PopRandomCell(List<Vector2Int> list)
        {
            int idx = UnityEngine.Random.Range(0, list.Count);
            Vector2Int c = list[idx];
            list.RemoveAt(idx);
            return c;
        }
    }
}
