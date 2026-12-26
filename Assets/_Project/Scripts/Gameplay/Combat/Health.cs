using System;
using UnityEngine;
using UnityEngine.Assemblies;

namespace Proto.Combat
{
    /// <summary>
    /// Hit points for anything that can be damaged: the player, enemies, the shrine.
    /// Raises events; other components decide what damage and death mean.
    /// </summary>
    
    public class Health : MonoBehaviour
    {
        [SerializeField, Min(1f)] private float maxHealth = 100f;

        [Tooltip("Seconds of immunity after taking a hit. 0 = none.")]
        [SerializeField, Min(0f)] private float invulnerabilityTime;

        private float invulnerableUntil;

        public float Current {get; private set;}
        public float MaxHealth => maxHealth;
        public float Normalized => maxHealth > 0f ? Current / maxHealth : 0f;
        public bool IsDead {get; private set;}

        /// <summary>Manual immunity switch, e.g. during a dash or a cutscene.</summary>
        public bool Invulnerable { get; set; }

        /// <summary>A hit landed. Raised before death.</summary>
        public event Action<DamageInfo> Damaged;

        /// <summary>Health was restored. The value is the amount actually healed.</summary>
        public event Action<float> Healed;

        /// <summary>Current or maximum health changed. Values are (current, max).</summary>
        public event Action<float, float> HealthChanged;

        /// <summary>Health reached zero. Carries the killing hit.</summary>
        public event Action<DamageInfo> Died;

        private void Awake()
        {
            Current = MaxHealth;
        }

        public float TakeDamage(float amount)
        {
            return TakeDamage(new DamageInfo(amount));
        }

        /// <summary>Applies a hit. Returns the damage actually dealt (0 if ignored).</summary>
        
        public float TakeDamage(DamageInfo info)
        {
            if (IsDead || Invulnerable || info.Amount <= 0f) return 0f;
            if (Time.time < invulnerableUntil) return 0f;

            float dealt = Mathf.Min(info.Amount, Current);
            Current -= dealt;

            if(invulnerabilityTime > 0f)
                invulnerableUntil = Time.time + invulnerabilityTime;

            Damaged?.Invoke(info);
            HealthChanged?.Invoke(Current, maxHealth);

            if (Current <= 0f)
            {
                IsDead = true;
                Died?.Invoke(info);
            }

            return dealt;
        }


        /// <summary>Restores health up to the maximum. Returns the amount healed.</summary>
        
        public float Heal(float amount)
        {
            if (IsDead || amount <= 0f) return 0f;

            float healed = Mathf.Min(amount, maxHealth - Current);
            if (healed <= 0f) return 0f;

            Current += healed;
            Healed?.Invoke(healed);
            HealthChanged?.Invoke(Current, maxHealth);
            return healed;
        }

        /// <summary>Kills instantly, ignoring immunity.</summary>
        
        public void Kill(GameObject source = null)
        {
            if (IsDead) return;

            Current = 0f;
            IsDead = true;

            HealthChanged?.Invoke(Current, maxHealth);
            Died?.Invoke(new DamageInfo(0f, source));
        }


        /// <summary>
        /// Back to full health and alive. Call this when reusing a pooled enemy
        /// or restarting a run.
        /// </summary>
        
        public void ResetHealth()
        {
            Current = maxHealth;
            IsDead = false;
            invulnerableUntil = 0f;
            HealthChanged?.Invoke(Current, maxHealth);
        }

        /// <summary>For upgrades and permanent stats. Optionally heals by the increase.</summary>
        
        public void SetMaxHealth(float value, bool healByIncrease = true)
        {
            value = Mathf.Max(1f, value);
            float increase = value - maxHealth;
            maxHealth = value;

            if (!IsDead)
            {
                Current = healByIncrease && increase > 0f
                    ? Current + increase
                    : Mathf.Min(Current, maxHealth);
            }

            HealthChanged?.Invoke(Current, maxHealth);
        }
    }
}
