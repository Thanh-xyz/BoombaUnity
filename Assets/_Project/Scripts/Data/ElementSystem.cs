using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEngine;

namespace BoomBa.Data
{
    [Serializable]
    public class MonsterElementEntry
    {
        public int id;
        public int type;
    }

    public static class ElementSystem
    {
        [Serializable]
        private class ElementWrapper
        {
            public MonsterElementEntry[] dataElementMonster;
        }

        private static bool _loaded;
        private static readonly Dictionary<int, int> _monsterElements = new Dictionary<int, int>();

        public static void EnsureLoaded()
        {
            if (_loaded) return;
            _loaded = true;
            _monsterElements.Clear();

            string path = Path.Combine(Application.dataPath, "BoomBaAssets", "Database", "element_monster.json");
            if (!File.Exists(path)) return;

            try
            {
                string raw = File.ReadAllText(path);
                if (raw.Length > 0 && raw[0] == '\uFEFF') raw = raw.Substring(1);
                raw = Regex.Replace(raw.Trim(), @"(:\s*)""(-?\d+)""", "$1$2");
                var w = JsonUtility.FromJson<ElementWrapper>(raw);
                if (w != null && w.dataElementMonster != null)
                {
                    foreach (var e in w.dataElementMonster)
                        _monsterElements[e.id] = e.type;
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[ElementSystem] Failed to parse element_monster.json: {ex.Message}");
            }
        }

        public static int GetMonsterElement(int monsterId)
        {
            EnsureLoaded();
            return _monsterElements.TryGetValue(monsterId, out int t) ? t : 0;
        }

        public static string GetElementName(int type)
        {
            switch (type)
            {
                case 1: return "Sét";
                case 2: return "Cây";
                case 3: return "Nước";
                case 4: return "Lửa";
                case 5: return "Đất";
                default: return "Thường";
            }
        }

        public static Color GetElementColor(int type)
        {
            string hex;
            switch (type)
            {
                case 1: hex = "#FFFF00FF"; break; // Set
                case 2: hex = "#00FF00FF"; break; // Cay
                case 3: hex = "#00FFFFFF"; break; // Nuoc
                case 4: hex = "#FF0000FF"; break; // Lua
                case 5: hex = "#D68900FF"; break; // Dat
                default: hex = "#FFFFFFFF"; break;
            }
            ColorUtility.TryParseHtmlString(hex, out Color c);
            return c;
        }

        /// <summary>
        /// Cycle: Set(1) > Nuoc(3) > Lua(4) > Cay(2) > Dat(5) > Set(1)
        /// Advantage: +25% (1.25f), Disadvantage: -15% (0.85f), Neutral: 1.0f
        /// </summary>
        public static float GetElementMultiplier(int atkType, int defType)
        {
            if (atkType <= 0 || defType <= 0 || atkType == defType) return 1.0f;

            if (IsCounter(atkType, defType)) return 1.25f;
            if (IsCounter(defType, atkType)) return 0.85f;
            return 1.0f;
        }

        private static bool IsCounter(int a, int b)
        {
            return (a == 1 && b == 3) || // Set > Nuoc
                   (a == 3 && b == 4) || // Nuoc > Lua
                   (a == 4 && b == 2) || // Lua > Cay
                   (a == 2 && b == 5) || // Cay > Dat
                   (a == 5 && b == 1);   // Dat > Set
        }
    }
}
