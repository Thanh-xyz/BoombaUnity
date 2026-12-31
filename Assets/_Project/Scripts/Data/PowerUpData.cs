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
        Superman,
        VioletMonster, // APK Item_10: Yểm bùa đảo phím (CHAOTIC 5s)
        BlueMonster,   // APK Item_11: Yểm bùa tự đặt bom (AUTO_BOOMB 5s)
        RedMonster,    // APK Item_12: Speed Max + Đá bom
        ResetSkill     // APK Item_41: Hồi chiêu Hero & Pet ngay lập tức
    }

    [CreateAssetMenu(fileName = "PowerUpData", menuName = "BoomBa/PowerUp Data")]
    public class PowerUpData : ScriptableObject
    {
        public PowerUpType type;
        public string displayName;
        public float amount = 1f;
        public Sprite iconSprite;

        /// <summary>
        /// Authentic BoomBa weighted drop distribution (total = 100):
        /// Core (+1 Bomb/Fire/Speed) ~66%, Utility (Shield/Push/Gloves/Reset) ~17%,
        /// Rare Max/Buff ~11%, Curses (Violet/Blue Monster) ~6%. Heal is 0 (not a brick drop in APK Item.cs).
        /// </summary>
        public static float GetApkDropWeight(PowerUpType t)
        {
            switch (t)
            {
                case PowerUpType.ExtraBomb:     return 24f;
                case PowerUpType.ExtraFire:     return 24f;
                case PowerUpType.ExtraSpeed:    return 18f;
                case PowerUpType.Shield:        return 5f;
                case PowerUpType.PushBomb:      return 5f;
                case PowerUpType.Gloves:        return 4f;
                case PowerUpType.ResetSkill:    return 3f;
                case PowerUpType.MaxPower:      return 3f;
                case PowerUpType.MaxSpeed:      return 3f;
                case PowerUpType.MaxBomb:       return 2.5f;
                case PowerUpType.RedMonster:    return 1.5f;
                case PowerUpType.Superman:      return 1f;
                case PowerUpType.VioletMonster: return 3f;
                case PowerUpType.BlueMonster:   return 3f;
                case PowerUpType.Heal:          return 0f; // APK Item.cs has no brick-dropped Heal item
                default:                        return 0f;
            }
        }
    }
}
