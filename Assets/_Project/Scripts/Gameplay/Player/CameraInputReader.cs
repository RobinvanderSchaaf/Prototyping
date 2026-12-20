using UnityEngine;
using UnityEngine.InputSystem;

namespace GreyboxGames.PlayerController
{
    /// <summary>
    /// Self-contained look input (mouse and gamepad right stick) plus cursor locking.
    /// LookDelta is returned in degrees for this frame.
    /// </summary>
    public class CameraInputReader : MonoBehaviour
    {
        [Header("Sensitivity")]
        [SerializeField] private float mouseSensitivity = 0.1f;  // degrees per pixel
        [SerializeField] private float stickSensitivity = 150f;  // degrees per second
        [SerializeField] private bool invertY;

        [Header("Cursor")]
        [SerializeField] private bool lockCursorOnStart = true;

        private InputAction mouseLookAction;
        private InputAction stickLookAction;

        public Vector2 LookDelta
        {
            get
            {
                Vector2 mouse = Cursor.lockState == CursorLockMode.Locked
                    ? mouseLookAction.ReadValue<Vector2>() * mouseSensitivity
                    : Vector2.zero;

                Vector2 stick = stickLookAction.ReadValue<Vector2>() * (stickSensitivity * Time.deltaTime);

                Vector2 look = mouse + stick;
                if (invertY) look.y = -look.y;
                return look;
            }
        }

        private void Awake()
        {
            mouseLookAction = new InputAction("MouseLook", InputActionType.Value, "<Mouse>/delta");
            stickLookAction = new InputAction("StickLook", InputActionType.Value, "<Gamepad>/rightStick");
        }

        private void OnEnable()
        {
            mouseLookAction.Enable();
            stickLookAction.Enable();
        }

        private void Start()
        {
            if (lockCursorOnStart) LockCursor();
        }

        private void Update()
        {
            // Click to re-lock after pressing Escape
            if (Cursor.lockState != CursorLockMode.Locked
                && Mouse.current != null
                && Mouse.current.leftButton.wasPressedThisFrame)
            {
                LockCursor();
            }
        }

        private void OnDisable()
        {
            mouseLookAction.Disable();
            stickLookAction.Disable();
        }

        private void OnDestroy()
        {
            mouseLookAction.Dispose();
            stickLookAction.Dispose();
        }

        private static void LockCursor()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}