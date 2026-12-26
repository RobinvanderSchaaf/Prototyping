using System.Collections;
using Proto.Combat;
using UnityEngine;
using UnityEngine.AI;

namespace Proto.Enemies
{
    /// <summary>
    /// Chases the target over the baked NavMesh. The NavMeshAgent handles pathing around
    /// walls and spreading out in a crowd; this component sets it up, retargets it on a
    /// timer and faces the target.
    /// </summary>
    [RequireComponent(typeof(Health))]
    [RequireComponent(typeof(NavMeshAgent))]
    public class EnemyChaser : MonoBehaviour
    {
        [Header("Target")]
        [Tooltip("Leave empty to find the object tagged 'Player'.")]
        [SerializeField]
        private Transform target;

        [SerializeField]
        private float stopDistance = 1.2f;

        [Header("Movement")]
        [SerializeField]
        private float moveSpeed = 3.5f;

        [Tooltip("Random speed difference per enemy, so a swarm does not move in lockstep.")]
        [SerializeField, Range(0f, 0.5f)]
        private float speedVariance = 0.15f;

        [SerializeField]
        private float acceleration = 20f;

        [SerializeField]
        private float turnSpeed = 540f;

        [Header("Avoidance")]
        [SerializeField]
        private float agentRadius = 0.4f;

        [SerializeField]
        private float agentHeight = 2f;

        [Tooltip(
            "Each enemy gets a random priority in this range. Different priorities stop agents deadlocking in a crowd."
        )]
        [SerializeField]
        private Vector2Int avoidancePriorityRange = new Vector2Int(30, 70);

        [SerializeField]
        private ObstacleAvoidanceType avoidanceQuality =
            ObstacleAvoidanceType.HighQualityObstacleAvoidance;

        [Header("Pathing")]
        [Tooltip("Seconds between destination updates. Raise it if big waves cost too much.")]
        [SerializeField]
        private float repathInterval = 0.25f;

        [Header("Links")]
        [Tooltip("Speed while jumping or falling across an off-mesh link.")]
        [SerializeField]
        private float linkSpeed = 6f;

        [Tooltip("Extra height of the jump arc, on top of the height difference.")]
        [SerializeField]
        private float jumpArcHeight = 0.8f;

        [Tooltip(
            "How far from the target to look for the nearest walkable point (for example when the player jumps)."
        )]
        [SerializeField]
        private float targetSampleRadius = 2f;

        [Header("Death")]
        [Tooltip("Temporary until pooling exists: hide the enemy when it dies.")]
        [SerializeField]
        private bool deactivateOnDeath = true;

        [Header("Debug")]
        [SerializeField]
        private bool showGizmos = true;

        private Health health;
        private NavMeshAgent agent;
        private float nextRepathTime;
        private bool traversingLink;

        public Transform Target => target;
        public float StopDistance => stopDistance;

        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
        }

        /// <summary>Moves the enemy to a position on the NavMesh. Use this when reusing a pooled enemy.</summary>
        public void Warp(Vector3 position)
        {
            if (agent.enabled && agent.isOnNavMesh)
                agent.Warp(position);
            else
                transform.position = position;
        }

        private void Awake()
        {
            health = GetComponent<Health>();
            agent = GetComponent<NavMeshAgent>();
        }

        private void Start()
        {
            if (target != null)
                return;

            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
                target = player.transform;
            else
                Debug.LogWarning(
                    "EnemyChaser: no target assigned and no object tagged 'Player' found.",
                    this
                );
        }

        private void OnEnable()
        {
            ConfigureAgent();

            // Spread the first path requests over the interval so they do not all land on one frame
            nextRepathTime = Time.time + Random.value * repathInterval;

            health.Died += OnDied;
            EnemyRegistry.Register(health);
        }

        private void OnDisable()
        {
            health.Died -= OnDied;
            EnemyRegistry.Unregister(health);
            StopAllCoroutines();
            traversingLink = false;
        }

        private void ConfigureAgent()
        {
            agent.speed = moveSpeed * (1f + Random.Range(-speedVariance, speedVariance));
            agent.acceleration = acceleration;
            agent.stoppingDistance = stopDistance;
            agent.autoBraking = true;
            agent.radius = agentRadius;
            agent.height = agentHeight;
            agent.obstacleAvoidanceType = avoidanceQuality;
            agent.avoidancePriority = Random.Range(
                avoidancePriorityRange.x,
                avoidancePriorityRange.y + 1
            );
            agent.autoTraverseOffMeshLink = false;

            // Rotation is handled below so enemies keep facing the target when they stop
            agent.updateRotation = false;
        }

        private void Update()
        {
            if (target == null || health.IsDead || !agent.enabled) return;
            
            if (agent.isOnOffMeshLink)
            {
                if (!traversingLink) StartCoroutine(TraverseLink());
                return;
            }

            if (!agent.isOnNavMesh) return;


            if (Time.time >= nextRepathTime)
            {
                nextRepathTime = Time.time + repathInterval * Random.Range(0.8f, 1.2f);
                UpdateDestination();
            }

            FaceTarget();
        }

        private void UpdateDestination()
        {
            if (
                NavMesh.SamplePosition(
                    target.position,
                    out NavMeshHit hit,
                    targetSampleRadius,
                    agent.areaMask
                )
            )
                agent.SetDestination(hit.position);
        }

        private void FaceTarget()
        {
            Vector3 look = target.position - transform.position;
            look.y = 0f;
            if (look.sqrMagnitude < 0.0001f)
                return;

            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                Quaternion.LookRotation(look),
                turnSpeed * Time.deltaTime
            );
        }

        private void OnDied(DamageInfo info)
        {
            if (agent.enabled && agent.isOnNavMesh)
                agent.ResetPath();
            if (deactivateOnDeath)
                gameObject.SetActive(false);
        }

        private void OnDrawGizmos()
        {
            if (!showGizmos)
                return;

            Vector3 feet = transform.position + Vector3.up * 0.05f;

            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(feet, stopDistance);

            if (agent != null && agent.enabled && agent.hasPath)
            {
                Gizmos.color = Color.magenta;
                Vector3[] corners = agent.path.corners;
                for (int i = 0; i < corners.Length - 1; i++)
                    Gizmos.DrawLine(corners[i], corners[i + 1]);
            }
        }

        private IEnumerator TraverseLink()
        {
            traversingLink = true;

            OffMeshLinkData link= agent.currentOffMeshLinkData;
            Vector3 start = transform.position;
            Vector3 end = link.endPos + Vector3.up * agent.baseOffset;

            bool dropping = end.y < start.y - 0.25f;
            float duration = Mathf.Max(0.15f, Vector3.Distance(start, end) / linkSpeed);
            float arc = jumpArcHeight + Mathf.Max(0f, end.y - start.y);

            Vector3 flat = end - start;
            flat.y = 0f;
            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime / duration;
                float p = Mathf.Clamp01(t);

                Vector3 position = Vector3.Lerp(start, end, p);

                // Falling speeds up like gravity; jumping goes up and over
                if (dropping) position.y = Mathf.Lerp(start.y, end.y, p * p);
                else position.y += 4f * arc * p * (1f - p);

                transform.position = position;

                if (flat.sqrMagnitude > 0.0001f)
                {
                    transform.rotation = Quaternion.RotateTowards(
                        transform.rotation,
                        Quaternion.LookRotation(flat),
                        turnSpeed * Time.deltaTime);
                }

                yield return null;
            }

            agent.CompleteOffMeshLink();
            traversingLink = false;
        }
    }
}
