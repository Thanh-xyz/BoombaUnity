using UnityEngine;

namespace BoomBa.Data
{
    public enum PowerUpType
    {
        ExtraBomb,
        ExtraFire,
        ExtraSpeed,
        Heal,
        MaxPower,
        MaxSpeed,
        MaxBomb,
        Shield,
        PushBomb,
        Gloves,
        Superman
    }

    [CreateAssetMenu(fileName = "PowerUpData", menuName = "BoomBa/PowerUp Data")]
    public class PowerUpData : ScriptableObject
    {
        public PowerUpType type;
        public string displayName;
        public float amount = 1f;
        public Sprite iconSprite;
    }
}
