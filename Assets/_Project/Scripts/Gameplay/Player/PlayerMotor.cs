using UnityEngine;

namespace GreyboxGames.PlayerController
{
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(PlayerInputReader))]
    public class PlayerMotor : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform cameraTransform;

        [Header("Movement")]
        [SerializeField] private float walkSpeed = 5f;
        [SerializeField] private float sprintSpeed = 8f;
        [SerializeField] private float acceleration = 40f;
        [SerializeField] private float rotationSpeed = 720f;

        [Header("Jump and gravity")]
        [SerializeField] private float jumpHeight = 1.5f;
        [SerializeField] private float gravity = -25f;
        [SerializeField] private float coyoteTime = 0.1f;

        [Header("Ground check")]
        [SerializeField] private LayerMask groundLayers = ~0;
        [SerializeField] private float groundCheckDistance = 0.15f;

        private CharacterController controller;
        private PlayerInputReader input;
        private Vector3 horizontalVelocity;
        private float verticalVelocity;
        private float lastGroundedTime = float.NegativeInfinity;

        public Vector3 Velocity => horizontalVelocity + Vector3.up * verticalVelocity;
        public bool IsGrounded { get; private set; }

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            input = GetComponent<PlayerInputReader>();

            if (cameraTransform == null && Camera.main != null)
                cameraTransform = Camera.main.transform;
        }

        private void Update()
        {
            float dt = Time.deltaTime;

            // Only count as grounded when not moving upward (prevents double jump right after takeoff)
            IsGrounded = verticalVelocity <= 0.1f && CheckGrounded();
            if (IsGrounded) lastGroundedTime = Time.time;

            // Camera-relative input direction
            Vector2 move = input.Move;
            Vector3 forward = cameraTransform != null ? cameraTransform.forward : transform.forward;
            Vector3 right = cameraTransform != null ? cameraTransform.right : transform.right;
            forward.y = 0f;
            right.y = 0f;
            forward.Normalize();
            right.Normalize();

            Vector3 desired = Vector3.ClampMagnitude(forward * move.y + right * move.x, 1f);
            float targetSpeed = input.SprintHeld ? sprintSpeed : walkSpeed;

            horizontalVelocity = Vector3.MoveTowards(horizontalVelocity, desired * targetSpeed, acceleration * dt);

            // Face movement direction
            if (desired.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(desired, Vector3.up);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * dt);
            }

            // Gravity and jump
            if (IsGrounded && verticalVelocity < 0f)
                verticalVelocity = -2f;

            if (input.JumpPressed && Time.time - lastGroundedTime <= coyoteTime)
            {
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
                lastGroundedTime = float.NegativeInfinity;
                IsGrounded = false;
            }

            verticalVelocity += gravity * dt;

            CollisionFlags flags = controller.Move(Velocity * dt);

            // Bonk head on a ceiling: stop moving upward
            if ((flags & CollisionFlags.Above) != 0 && verticalVelocity > 0f)
                verticalVelocity = 0f;
        }

        private bool CheckGrounded()
        {
            if (controller.isGrounded) return true;

            float radius = controller.radius * 0.95f;
            Vector3 center = transform.TransformPoint(controller.center);
            float feetOffset = controller.height * 0.5f - controller.radius;
            Vector3 origin = center + Vector3.down * feetOffset;

            return Physics.SphereCast(
                origin,
                radius,
                Vector3.down,
                out _,
                groundCheckDistance + controller.skinWidth,
                groundLayers,
                QueryTriggerInteraction.Ignore);
        }

        private void OnDrawGizmosSelected()
        {
            CharacterController cc = controller != null ? controller : GetComponent<CharacterController>();
            if (cc == null) return;

            float feetOffset = cc.height * 0.5f - cc.radius;
            Vector3 origin = transform.TransformPoint(cc.center) + Vector3.down * feetOffset;
            Vector3 end = origin + Vector3.down * (groundCheckDistance + cc.skinWidth);

            Gizmos.color = IsGrounded ? Color.green : Color.red;
            Gizmos.DrawWireSphere(end, cc.radius * 0.95f);
        }
    }
}