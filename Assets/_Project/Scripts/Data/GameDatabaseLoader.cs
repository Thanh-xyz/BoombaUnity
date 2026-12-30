using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEngine;

namespace BoomBa.Data
{
    [Serializable]
    public class HeroDbEntry
    {
        public int id;
        public string name;
        public int boom_min = 1;
        public int boom_max = 8;
        public int length_min = 1;
        public int length_max = 7;
        public int speed_min = 4;
        public int speed_max = 9;
        public int hp = 65;
        public int atk = 55;
        public int shp = 55;
        public int satk = 45;
        public int price;
        public string skill_name;

        public int GetTotalHp(int level = 1) => hp + Mathf.Max(0, (level - 1) * shp);
        public int GetTotalAtk(int level = 1) => atk + Mathf.Max(0, (level - 1) * satk);
    }

    [Serializable]
    public class BombDbEntry
    {
        public int id;
        public string name;
        public int atk = 100;
        public int sAtk = 25;
        public int gold;
        public int rank;
        public int lockFlag;
        public int type;
        public int price;

        public int GetTotalAtk(int level = 1) => atk + Mathf.Max(0, (level - 1) * sAtk);
    }

    public static class GameDatabaseLoader
    {
        [Serializable]
        private class HeroListWrapper
        {
            public HeroDbEntry[] items;
        }

        [Serializable]
        private class BombListWrapper
        {
            public BombDbEntry[] items;
        }

        private static bool _loaded;
        private static readonly List<HeroDbEntry> _heroes = new List<HeroDbEntry>();
        private static readonly List<BombDbEntry> _bombs = new List<BombDbEntry>();

        public const float SpeedStepPerLevel = 0.45f;

        /// <summary>
        /// Converts original character.txt speed_min/max (4..10) into Unity cellSize=1f move speed (units/sec).
        /// 4 -> 4.4 u/s, 5 -> 4.85 u/s, 9 -> 6.65 u/s, 10 -> 7.1 u/s.
        /// </summary>
        public static float ConvertSpeedLevelToUnits(int speedLevel)
        {
            return 2.6f + Mathf.Clamp(speedLevel, 1, 15) * SpeedStepPerLevel;
        }

        public static void EnsureLoaded(bool forceReload = false)
        {
            if (_loaded && !forceReload) return;
            _loaded = true;
            _heroes.Clear();
            _bombs.Clear();

            LoadHeroes();
            LoadBombs();
        }

        public static IReadOnlyList<HeroDbEntry> GetAllHeroes()
        {
            EnsureLoaded();
            return _heroes;
        }

        public static IReadOnlyList<BombDbEntry> GetAllBombs()
        {
            EnsureLoaded();
            return _bombs;
        }

        public static HeroDbEntry GetHeroById(int id)
        {
            EnsureLoaded();
            for (int i = 0; i < _heroes.Count; i++)
            {
                if (_heroes[i].id == id) return _heroes[i];
            }
            return _heroes.Count > 0 ? _heroes[0] : null;
        }

        public static BombDbEntry GetBombById(int id)
        {
            EnsureLoaded();
            for (int i = 0; i < _bombs.Count; i++)
            {
                if (_bombs[i].id == id) return _bombs[i];
            }
            return _bombs.Count > 0 ? _bombs[0] : null;
        }

        private static string SanitizeTopLevelArrayJson(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return null;
            if (raw.Length > 0 && raw[0] == '\uFEFF')
                raw = raw.Substring(1);

            raw = raw.Trim();
            // Unquote integer literals like "id": "2" -> "id": 2 so Unity JsonUtility parses mixed int/string fields cleanly
            raw = Regex.Replace(raw, @"(:\s*)""(-?\d+)""", "$1$2");
            return "{\"items\":" + raw + "}";
        }

        private static void LoadHeroes()
        {
            string path = Path.Combine(Application.dataPath, "BoomBaAssets", "Database", "character.txt");
            if (!File.Exists(path))
            {
                Debug.LogWarning($"[GameDatabaseLoader] Missing {path}");
                return;
            }

            try
            {
                string wrapped = SanitizeTopLevelArrayJson(File.ReadAllText(path));
                var wrapper = JsonUtility.FromJson<HeroListWrapper>(wrapped);
                if (wrapper != null && wrapper.items != null)
                {
                    _heroes.AddRange(wrapper.items);
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"[GameDatabaseLoader] Failed to parse character.txt: {ex.Message}");
            }
        }

        private static void LoadBombs()
        {
            string path = Path.Combine(Application.dataPath, "BoomBaAssets", "Database", "bomb.txt");
            if (!File.Exists(path))
            {
                Debug.LogWarning($"[GameDatabaseLoader] Missing {path}");
                return;
            }

            try
            {
                string wrapped = SanitizeTopLevelArrayJson(File.ReadAllText(path));
                var wrapper = JsonUtility.FromJson<BombListWrapper>(wrapped);
                if (wrapper != null && wrapper.items != null)
                {
                    _bombs.AddRange(wrapper.items);
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"[GameDatabaseLoader] Failed to parse bomb.txt: {ex.Message}");
            }
        }
    }
}
