using UnityEngine;

namespace Proto.Combat
{
    /// <summary>
    /// Describes one hit: how much damage, who dealt it, and in which direction it travelled.
    /// </summary>
    
    public readonly struct DamageInfo
    {
        public readonly float Amount;
        public readonly GameObject Source;

        /// <summary>From the attacker toward the victim. Zero if unknown.</summary>
        public readonly Vector3 Direction;

        public DamageInfo(float amount, GameObject source = null, Vector3 direction = default)
        {
            Amount = amount;
            Source = source;
            Direction = direction;
        } 
    }
}