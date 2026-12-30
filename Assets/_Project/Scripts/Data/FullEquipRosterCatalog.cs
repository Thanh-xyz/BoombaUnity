using System;
using System.Collections.Generic;
using Spine.Unity;
using UnityEngine;

namespace BoomBa.Data
{
    [CreateAssetMenu(menuName = "BoomBa/Full Equip Roster Catalog", fileName = "FullEquipRosterCatalog")]
    public class FullEquipRosterCatalog : ScriptableObject
    {
        [Serializable]
        public struct SpineEntry
        {
            public int id;
            public SkeletonDataAsset skeleton;
        }

        [Serializable]
        public struct SpriteEntry
        {
            public int id;
            public Sprite sprite;
        }

        public List<SpineEntry> heroSpines = new List<SpineEntry>();
        public List<SpineEntry> bombSpines = new List<SpineEntry>();
        public List<SpineEntry> petSpines = new List<SpineEntry>();
        public List<SpineEntry> symbolSpines = new List<SpineEntry>();

        public List<SpriteEntry> heroIcons = new List<SpriteEntry>();
        public List<SpriteEntry> bombIcons = new List<SpriteEntry>();
        public List<SpriteEntry> petIcons = new List<SpriteEntry>();

        private Dictionary<int, SkeletonDataAsset> _heroMap;
        private Dictionary<int, SkeletonDataAsset> _bombMap;
        private Dictionary<int, SkeletonDataAsset> _petMap;
        private Dictionary<int, SkeletonDataAsset> _symbolMap;
        private Dictionary<int, Sprite> _heroIconMap;
        private Dictionary<int, Sprite> _bombIconMap;
        private Dictionary<int, Sprite> _petIconMap;

        private void EnsureMaps()
        {
            if (_heroMap != null) return;
            _heroMap = ToMap(heroSpines);
            _bombMap = ToMap(bombSpines);
            _petMap = ToMap(petSpines);
            _symbolMap = ToMap(symbolSpines);
            _heroIconMap = ToMap(heroIcons);
            _bombIconMap = ToMap(bombIcons);
            _petIconMap = ToMap(petIcons);
        }

        private static Dictionary<int, SkeletonDataAsset> ToMap(List<SpineEntry> list)
        {
            var d = new Dictionary<int, SkeletonDataAsset>();
            if (list != null) foreach (var e in list) if (e.skeleton != null) d[e.id] = e.skeleton;
            return d;
        }

        private static Dictionary<int, Sprite> ToMap(List<SpriteEntry> list)
        {
            var d = new Dictionary<int, Sprite>();
            if (list != null) foreach (var e in list) if (e.sprite != null) d[e.id] = e.sprite;
            return d;
        }

        public SkeletonDataAsset GetHeroSkeleton(int id)
        {
            EnsureMaps();
            return _heroMap.TryGetValue(id, out var s) ? s : null;
        }

        public SkeletonDataAsset GetBombSkeleton(int id)
        {
            EnsureMaps();
            if (_bombMap.TryGetValue(id, out var s)) return s;
            // Fallback to Boom1 for incompatible 53/54
            return _bombMap.TryGetValue(1, out var fb) ? fb : null;
        }

        public SkeletonDataAsset GetPetSkeleton(int id)
        {
            EnsureMaps();
            return _petMap.TryGetValue(id, out var s) ? s : null;
        }

        public SkeletonDataAsset GetSymbolSkeleton(int id)
        {
            EnsureMaps();
            return _symbolMap.TryGetValue(id, out var s) ? s : null;
        }

        public Sprite GetHeroIcon(int id)
        {
            EnsureMaps();
            return _heroIconMap.TryGetValue(id, out var s) ? s : null;
        }

        public Sprite GetBombIcon(int id)
        {
            EnsureMaps();
            return _bombIconMap.TryGetValue(id, out var s) ? s : null;
        }

        public Sprite GetPetIcon(int id)
        {
            EnsureMaps();
            return _petIconMap.TryGetValue(id, out var s) ? s : null;
        }
    }
}
