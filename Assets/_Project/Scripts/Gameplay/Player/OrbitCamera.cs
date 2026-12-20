using UnityEngine;

namespace GreyboxGames.PlayerController
{
    /// <summary>
    /// Third-person orbit camera. Orbits a pivot above the target, pulls in when
    /// geometry is in the way, and never rotates the target.
    /// </summary>
    
    [RequireComponent(typeof(CameraInputReader))]
    public class orbitCamera : MonoBehaviour
    {
        [Header("Target")]
        [Tooltip("Leave empty to auto-find the PlayerMotor in the scene.")]
        [SerializeField] private Transform target;
        [Tooltip("World-space offset from the target's position to the orbit pivot.")]
        [SerializeField] private Vector3 pivotOffset = new Vector3(0f, 1f, 0f);

        [Header("Orbit")]
        [SerializeField] private float distance = 7f;
        [SerializeField, Range(-89f, 89f)] private float startPitch = 25f;
        [SerializeField, Range(-89f, 89f)] private float minPitch = -10f;
        [SerializeField, Range(-89f, 89f)] private float maxPitch = 70f;

        [Header("Follow")]
        [SerializeField] private float followSmoothTime = 0.05f;

        [Header("Collision")]
        [SerializeField] private LayerMask collisionLayers = ~0;
        [SerializeField] private float collisionRadius = 0.3f;
        [SerializeField] private float minDistance = 0.8f;
        [SerializeField] private float returnSpeed = 8f;

        private readonly RaycastHit[] hits = new RaycastHit[16];

        private CameraInputReader input;
        private float yaw;
        private float pitch;
        private float currentDistance;
        private Vector3 smoothedPivot;
        private Vector3 pivotVelocity;

        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
            if(target != null) smoothedPivot = target.position + pivotOffset;
        }

        private void Awake()
        {
            input = GetComponent<CameraInputReader>();
        }

        private void Start()
        {
            if(target == null)
            {
                PlayerMotor motor = FindAnyObjectByType<PlayerMotor>();
                if(motor != null) target = motor.transform;
            }

            yaw = target != null ? target.eulerAngles.y : transform.eulerAngles.y;
            pitch = startPitch;
            currentDistance = distance;

            if (target != null) smoothedPivot = target.position + pivotOffset;
        }

        private void LateUpdate()
        {
            if (target == null) return;

            Vector2 look = input.LookDelta;
            yaw += look.x;
            pitch = Mathf.Clamp(pitch - look.y, minPitch, maxPitch);

            smoothedPivot = Vector3.SmoothDamp(
                smoothedPivot,
                target.position + pivotOffset,
                ref pivotVelocity,
                followSmoothTime);

                Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
                Vector3 direction = rotation * Vector3.back;

                //Snap in when blocked, ease back out when clear
                float allowed = ResolveDistance(smoothedPivot, direction);
                currentDistance = allowed < currentDistance
                    ? allowed
                    : Mathf.MoveTowards(currentDistance, allowed, returnSpeed * Time.deltaTime);

                transform.SetPositionAndRotation(smoothedPivot + direction * currentDistance, rotation);
        }

        private float ResolveDistance(Vector3 pivot, Vector3 direction)
        {
            int count = Physics.SphereCastNonAlloc(
            pivot,
            collisionRadius,
            direction,
            hits,
            distance,
            collisionLayers,
            QueryTriggerInteraction.Ignore);

            float closest = distance;

            for (int i = 0; i < count; i++)
            {
                //Ignore the player's own colliders
                if (hits[i].transform.IsChildOf(target)) continue;
                closest = Mathf.Min(closest, hits[i].distance);
            }

            return Mathf.Max(minDistance, closest);
        }
    }
}