using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEngine;

namespace BoomBa.Data
{
    [Serializable]
    public class PetDbEntry
    {
        public int id;
        public string name;
        public int hp = 45;
        public int sHp = 14;
        public int atk = 55;
        public int sAtk = 16;
        public int[] food;
        public int[] lstFly;
        public int[] lstBike;
        public int[] evolutionAvatar;
        public string skill_name_1;
        public string skill_1;
        public string skill_name_15;
        public string skill_15;
        public string skill_name_30;
        public string skill_30;
        public PetSkillJson[] skills;
    }

    [Serializable]
    public class PetSkillJson
    {
        public float time_recover = 30f;
        public int effect;
        public PetSkillEffectJson[] data;
    }

    [Serializable]
    public class PetSkillEffectJson
    {
        public int id;
        public float duration;
    }

    public static class HeroDatabaseLoader
    {
        [Serializable]
        private class PetListWrapper
        {
            public PetDbEntry[] items;
        }

        private static bool _petsLoaded;
        private static readonly List<PetDbEntry> _pets = new List<PetDbEntry>();

        public static IReadOnlyList<HeroDbEntry> GetAllHeroes() => GameDatabaseLoader.GetAllHeroes();
        public static HeroDbEntry GetHeroById(int id) => GameDatabaseLoader.GetHeroById(id);

        public static IReadOnlyList<PetDbEntry> GetAllPets()
        {
            EnsurePetsLoaded();
            return _pets;
        }

        public static PetDbEntry GetPetById(int id)
        {
            EnsurePetsLoaded();
            for (int i = 0; i < _pets.Count; i++)
            {
                if (_pets[i].id == id) return _pets[i];
            }
            return _pets.Count > 0 ? _pets[0] : null;
        }

        public static void EnsurePetsLoaded(bool forceReload = false)
        {
            if (_petsLoaded && !forceReload) return;
            _petsLoaded = true;
            _pets.Clear();

            string path = Path.Combine(Application.dataPath, "BoomBaAssets", "Database", "pet.txt");
            if (!File.Exists(path))
            {
                Debug.LogWarning($"[HeroDatabaseLoader] Missing {path}");
                return;
            }

            try
            {
                string raw = File.ReadAllText(path);
                if (raw.Length > 0 && raw[0] == '\uFEFF') raw = raw.Substring(1);
                raw = Regex.Replace(raw.Trim(), @"(:\s*)""(-?\d+)""", "$1$2");
                string wrapped = "{\"items\":" + raw + "}";
                var wrapper = JsonUtility.FromJson<PetListWrapper>(wrapped);
                if (wrapper != null && wrapper.items != null)
                    _pets.AddRange(wrapper.items);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[HeroDatabaseLoader] Failed to parse pet.txt: {ex.Message}");
            }
        }
    }
}
