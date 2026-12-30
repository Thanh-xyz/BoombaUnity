using Spine.Unity;
using UnityEngine;

namespace BoomBa.Data
{
    [CreateAssetMenu(fileName = "CharacterData", menuName = "BoomBa/Character Data")]
    public class CharacterData : ScriptableObject
    {
        public string id;
        public int heroId = 1;
        public string characterName;
        public int baseHp = 65;
        public int hpPerLv = 55;
        public int baseAtk = 55;
        public int atkPerLv = 45;

        [Header("Caps from character.txt")]
        public int boomMin = 1;
        public int boomMax = 8;
        public int lengthMin = 1;
        public int lengthMax = 7;
        public int speedMin = 4;
        public int speedMax = 9;

        [Header("Skill (Key Z)")]
        public int skillId;
        public string skillName;
        [TextArea] public string skillDesc;
        public float cooldownSec = 15f;
        public float skillDuration = 4f;
        public float skillValue = 50f;

        [Header("Gameplay Defaults")]
        public float moveSpeed = 4.4f;
        public int startBombCount = 1;
        public int startBombRange = 2;

        [Header("Visuals")]
        public Sprite characterSprite;
        public Sprite portraitSprite;
        public Sprite skillIcon;
        public SkeletonDataAsset skeletonDataAsset;
    }
}
