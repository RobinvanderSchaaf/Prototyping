using System.Collections.Generic;
using Proto.Combat;
using Proto.Enemies;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

namespace Proto.DebugTools
{
    /// <summary>
    /// B = spawn a ring of enemies around the player, N = remove them all,
    /// M = kill the nearest enemy. Temporary until WaveSpawner exists.
    /// </summary>
    public class EnemyDebugSpawner : MonoBehaviour
    {
        [SerializeField]
        private GameObject enemyPrefab;

        [SerializeField]
        private Transform center;

        [SerializeField, Min(1)]
        private int count = 10;

        [SerializeField]
        private float radius = 15f;

        private readonly List<GameObject> spawned = new List<GameObject>();

        private void Start()
        {
            if (center != null)
                return;

            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
                center = player.transform;
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
                return;

            if (keyboard.bKey.wasPressedThisFrame)
                SpawnRing();
            if (keyboard.nKey.wasPressedThisFrame)
                ClearAll();
            if (keyboard.mKey.wasPressedThisFrame)
                KillNearest();
        }

        private void SpawnRing()
        {
            if (enemyPrefab == null || center == null)
                return;

            float startAngle = Random.value * Mathf.PI * 2f;

            for (int i = 0; i < count; i++)
            {
                float angle = startAngle + i * Mathf.PI * 2f / count;
                Vector3 position =
                    center.position + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * radius;

                // Agents can only be created on the NavMesh
                if (!NavMesh.SamplePosition(position, out NavMeshHit hit, 5f, NavMesh.AllAreas))
                    continue;

                spawned.Add(Instantiate(enemyPrefab, hit.position, Quaternion.identity));
            }
        }

        private void ClearAll()
        {
            foreach (GameObject enemy in spawned)
            {
                if (enemy != null)
                    Destroy(enemy);
            }

            spawned.Clear();
        }

        private void KillNearest()
        {
            if (center == null)
                return;

            Health nearest = null;
            float best = float.MaxValue;
            var enemies = EnemyRegistry.Enemies;

            for (int i = 0; i < enemies.Count; i++)
            {
                if (enemies[i].IsDead)
                    continue;

                float sqr = (enemies[i].transform.position - center.position).sqrMagnitude;
                if (sqr < best)
                {
                    best = sqr;
                    nearest = enemies[i];
                }
            }

            if (nearest != null)
                nearest.Kill();
        }
    }
}
