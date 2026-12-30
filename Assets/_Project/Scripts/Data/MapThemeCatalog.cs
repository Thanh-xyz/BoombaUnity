using System;
using System.Collections.Generic;
using UnityEngine;

namespace BoomBa.Data
{
    [CreateAssetMenu(fileName = "MapThemeCatalog", menuName = "BoomBa/Map Theme Catalog")]
    public class MapThemeCatalog : ScriptableObject
    {
        [Serializable]
        public class TileSpriteEntry
        {
            public string kind; // "Stone" or "Wood"
            public int imgId;
            public Sprite sprite;
        }

        [Serializable]
        public class ThemeEntry
        {
            public string themeName; // grass, ice, desert, candy, volcano, boat
            public Color cameraBgColor = Color.black;
            public Sprite bgrSprite;
            public Sprite bgrLeftSprite;
            public Sprite bgrRightSprite;
            public List<TileSpriteEntry> tiles = new List<TileSpriteEntry>();

            public Sprite GetTile(string kind, int imgId)
            {
                if (tiles == null || tiles.Count == 0) return null;
                Sprite fallback = null;
                for (int i = 0; i < tiles.Count; i++)
                {
                    var t = tiles[i];
                    if (t == null || t.sprite == null) continue;
                    if (!string.Equals(t.kind, kind, StringComparison.OrdinalIgnoreCase)) continue;
                    if (fallback == null) fallback = t.sprite;
                    if (t.imgId == imgId) return t.sprite;
                }
                return fallback;
            }
        }

        public List<ThemeEntry> themes = new List<ThemeEntry>();
        public Sprite conveyorSprite;
        public Sprite pitSprite;
        public Sprite caltropsSprite;

        public ThemeEntry GetTheme(string backgroundName)
        {
            if (themes == null || themes.Count == 0) return null;
            string key = string.IsNullOrEmpty(backgroundName) ? "grass" : backgroundName.Trim().ToLowerInvariant();
            for (int i = 0; i < themes.Count; i++)
            {
                if (themes[i] != null && string.Equals(themes[i].themeName, key, StringComparison.OrdinalIgnoreCase))
                    return themes[i];
            }
            return themes[0];
        }

        public static Color GetCameraColor(string backgroundName)
        {
            string key = string.IsNullOrEmpty(backgroundName) ? "grass" : backgroundName.Trim().ToLowerInvariant();
            string hex;
            switch (key)
            {
                case "grass":
                case "desert":
                    hex = "#C1AD73FF";
                    break;
                case "ice":
                    hex = "#E0E9EDFF";
                    break;
                case "candy":
                    hex = "#EEE794FF";
                    break;
                case "volcano":
                    hex = "#F36400FF";
                    break;
                case "boat":
                    hex = "#634725FF";
                    break;
                case "angcovat":
                    hex = "#60755BFF";
                    break;
                case "sea":
                    hex = "#5BCAFEFF";
                    break;
                case "gold":
                case "gold1":
                    hex = "#334E59FF";
                    break;
                default:
                    hex = "#C1AD73FF";
                    break;
            }
            ColorUtility.TryParseHtmlString(hex, out Color color);
            color.a = 1f;
            return color;
        }
    }
}
