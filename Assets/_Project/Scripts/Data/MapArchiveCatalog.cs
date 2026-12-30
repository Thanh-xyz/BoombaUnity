using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEngine;

namespace BoomBa.Data
{
    [Serializable]
    public class MapArchiveEntry
    {
        public int mapId;
        public string theme;
        public bool hasSpecialTerrain;
        public bool isPvpEligible;
    }

    public static class MapArchiveCatalog
    {
        public static readonly string[] ThemeOrderArray =
        {
            "grass", "ice", "desert", "candy", "volcano", "boat", "sea", "angcovat", "gold1", "gold"
        };

        private static bool _loaded;
        private static readonly List<MapArchiveEntry> _allMaps = new List<MapArchiveEntry>();
        private static readonly Dictionary<string, List<MapArchiveEntry>> _byTheme = new Dictionary<string, List<MapArchiveEntry>>(StringComparer.OrdinalIgnoreCase);
        private static readonly Dictionary<int, MapArchiveEntry> _byId = new Dictionary<int, MapArchiveEntry>();
        private static readonly List<MapArchiveEntry> _specialMaps = new List<MapArchiveEntry>();

        private static readonly HashSet<int> ExcludedTestMapIds = new HashSet<int> { 999, 9000, 9998, 9999, 10000, 10001 };
        private static readonly Regex RxBg = new Regex(@"""background""\s*:\s*""([^""]+)""", RegexOptions.Compiled | RegexOptions.IgnoreCase);
        private static readonly Regex RxSpecial = new Regex(@"""type""\s*:\s*(8|9|15|16|17|18|19)\b", RegexOptions.Compiled);
        private static readonly Regex RxMonsters = new Regex(@"""monsters""\s*:\s*\[\s*\{", RegexOptions.Compiled);
        private static readonly Regex RxPlayerPos = new Regex(@"""player_pos""\s*:\s*\[\s*\{", RegexOptions.Compiled);

        public static IReadOnlyList<string> ThemeOrder => ThemeOrderArray;

        public static int TotalMapCount
        {
            get { EnsureLoaded(); return _allMaps.Count; }
        }

        public static void EnsureLoaded()
        {
            if (_loaded) return;
            _loaded = true;
            _allMaps.Clear();
            _byTheme.Clear();
            _byId.Clear();
            _specialMaps.Clear();

            foreach (var t in ThemeOrderArray)
                _byTheme[t] = new List<MapArchiveEntry>();

            string dir = Path.Combine(Application.dataPath, "BoomBaAssets", "Database", "map");
            if (!Directory.Exists(dir)) return;

            string[] files = Directory.GetFiles(dir, "map_*.json");
            Array.Sort(files, StringComparer.Ordinal);

            for (int i = 0; i < files.Length; i++)
            {
                string fname = Path.GetFileNameWithoutExtension(files[i]);
                if (!fname.StartsWith("map_")) continue;
                if (!int.TryParse(fname.Substring(4), out int mapId)) continue;

                string raw = "";
                try { raw = File.ReadAllText(files[i]); }
                catch { continue; }

                string theme = "grass";
                var mBg = RxBg.Match(raw);
                if (mBg.Success) theme = mBg.Groups[1].Value.Trim().ToLowerInvariant();
                if (!_byTheme.ContainsKey(theme)) theme = "grass";

                bool special = RxSpecial.IsMatch(raw);
                bool isExcluded = ExcludedTestMapIds.Contains(mapId);
                bool pvpEligible = !isExcluded && !RxMonsters.IsMatch(raw) && RxPlayerPos.IsMatch(raw);
                var entry = new MapArchiveEntry
                {
                    mapId = mapId,
                    theme = theme,
                    hasSpecialTerrain = special,
                    isPvpEligible = pvpEligible
                };

                _allMaps.Add(entry);
                if (!isExcluded)
                    _byTheme[theme].Add(entry);
                _byId[mapId] = entry;
                if (special) _specialMaps.Add(entry);
            }
        }

        public static string GetThemeDisplayName(string theme)
        {
            return (theme ?? "").ToLowerInvariant() switch
            {
                "grass" => "Rừng Cỏ",
                "ice" => "Băng Giá",
                "desert" => "Sa Mạc",
                "candy" => "Xứ Kẹo",
                "volcano" => "Núi Lửa",
                "boat" => "Chiến Thuyền",
                "sea" => "Đại Dương",
                "angcovat" => "Đền Cổ",
                "gold1" => "Sân Vàng 1",
                "gold" => "Kho Báu",
                _ => "Rừng Cỏ"
            };
        }

        public static IReadOnlyList<MapArchiveEntry> GetMapsByTheme(string theme)
        {
            EnsureLoaded();
            if (!string.IsNullOrEmpty(theme) && _byTheme.TryGetValue(theme, out var list))
                return list;
            return Array.Empty<MapArchiveEntry>();
        }

        public static MapArchiveEntry GetEntryById(int mapId)
        {
            EnsureLoaded();
            return _byId.TryGetValue(mapId, out var e) ? e : null;
        }

        public static int GetRandomPvpMapInTheme(string theme)
        {
            var list = GetMapsByTheme(theme);
            if (list.Count == 0) return 1;

            var pvpList = new List<MapArchiveEntry>();
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].isPvpEligible) pvpList.Add(list[i]);
            }
            if (pvpList.Count > 0)
                return pvpList[UnityEngine.Random.Range(0, pvpList.Count)].mapId;

            var cleanList = new List<MapArchiveEntry>();
            for (int i = 0; i < list.Count; i++)
            {
                if (!ExcludedTestMapIds.Contains(list[i].mapId)) cleanList.Add(list[i]);
            }
            if (cleanList.Count > 0)
                return cleanList[UnityEngine.Random.Range(0, cleanList.Count)].mapId;

            return 1;
        }

        public static int GetRandomMapInTheme(string theme)
        {
            return GetRandomPvpMapInTheme(theme);
        }

        public static IReadOnlyList<MapArchiveEntry> GetSpecialTerrainMaps()
        {
            EnsureLoaded();
            return _specialMaps;
        }
    }
}
