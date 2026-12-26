using System.Collections.Generic;
using Proto.Combat;
using UnityEngine;

namespace Proto.Enemies
{
    /// <summary>
    /// List of every active enemy. Used for separation steering now and for auto-aim
    /// later, so nothing needs physics queries to find enemies.
    /// </summary>
    public static class EnemyRegistry
    {
        private static readonly List<Health> enemies = new List<Health>(256);

        public static IReadOnlyList<Health> Enemies => enemies;
        public static int Count => enemies.Count;

        public static void Register(Health enemy)
        {
            if (enemy != null && !enemies.Contains(enemy))
                enemies.Add(enemy);
        }

        public static void Unregister(Health enemy)
        {
            enemies.Remove(enemy);
        }

        // Domain Reload is disabled, so statics must be cleared when Play mode starts.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            enemies.Clear();
        }
    }
}
