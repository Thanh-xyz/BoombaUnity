using System.IO;
using BoomBa.Data;
using UnityEngine;

namespace BoomBa.Grid
{
    public static class MapJsonLoader
    {
        public static MapJsonData LoadById(int mapId, TextAsset overrideAsset = null)
        {
            string json = null;

            if (overrideAsset != null && !string.IsNullOrEmpty(overrideAsset.text))
            {
                json = overrideAsset.text;
            }
            else
            {
                string filePath = Path.Combine(Application.dataPath, "BoomBaAssets", "Database", "map", $"map_{mapId}.json");
                if (File.Exists(filePath))
                {
                    json = File.ReadAllText(filePath);
                }
            }

            if (string.IsNullOrEmpty(json))
            {
                Debug.LogWarning($"[MapJsonLoader] Could not find map_{mapId}.json");
                return null;
            }

            // Strip UTF-8 BOM if present
            if (json.Length > 0 && json[0] == '\uFEFF')
                json = json.Substring(1);

            try
            {
                return JsonUtility.FromJson<MapJsonData>(json);
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"[MapJsonLoader] Failed to parse map_{mapId}.json: {ex.Message}");
                return null;
            }
        }
    }
}
