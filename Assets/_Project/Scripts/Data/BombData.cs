using UnityEngine;

namespace BoomBa.Data
{
    [CreateAssetMenu(fileName = "BombData", menuName = "BoomBa/Bomb Data")]
    public class BombData : ScriptableObject
    {
        public string id;
        public string bombName;
        public string element;
        public int baseAtk = 100;
        public float fuseTime = 3.0f;
        public Sprite bombSprite;
    }
}
