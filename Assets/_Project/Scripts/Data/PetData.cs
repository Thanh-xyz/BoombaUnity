using Spine.Unity;
using UnityEngine;

namespace BoomBa.Data
{
    [CreateAssetMenu(fileName = "PetData", menuName = "BoomBa/Pet Data")]
    public class PetData : ScriptableObject
    {
        public int id = 1;
        public string petName = "Cánh cụt";
        public int hp = 45;
        public int sHp = 14;
        public int atk = 55;
        public int sAtk = 16;
        public bool isBike;
        public bool isFly;

        [Header("Active Skill (Key X)")]
        public string skillName1 = "Tinh mắt";
        [TextArea] public string skillDesc1;
        public float skillCooldown = 30f;
        public float skillDuration = 30f;

        [Header("Passives (Lv15 / Lv30)")]
        public string lv15Bonuses;
        public string lv30Bonuses;

        [Header("Visuals")]
        public Sprite icon;
        public Sprite skillIcon;
        public SkeletonDataAsset skeletonDataAsset;

        public int GetTotalHp(int level = 1) => hp + Mathf.Max(0, (level - 1) * sHp);
        public int GetTotalAtk(int level = 1) => atk + Mathf.Max(0, (level - 1) * sAtk);
    }
}
