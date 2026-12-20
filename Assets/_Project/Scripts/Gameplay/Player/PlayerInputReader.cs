using UnityEngine;
using UnityEngine.InputSystem;

namespace GreyboxGames.PlayerController
{
    ///<summary>
    /// Wraps the Input System actions so other components never touch input directly.
    ///</summary>
    

    public class PlayerInputReader : MonoBehaviour
    {
        [SerializeField] private InputActionReference moveAction;
        [SerializeField] private InputActionReference jumpAction;
        [SerializeField] private InputActionReference sprintAction;

        public Vector2 Move => moveAction != null ? moveAction.action.ReadValue<Vector2>() : Vector2.zero;
        public bool JumpPressed => jumpAction != null && jumpAction.action.WasPressedThisFrame();
        public bool SprintHeld => sprintAction != null && sprintAction.action.IsPressed();


        private void OnEnable()
        {
            moveAction?.action.Enable();
            jumpAction?.action.Enable();
            sprintAction?.action.Enable();
        }

        private void OnDisable()
        {
            moveAction?.action.Disable();
            jumpAction?.action.Disable();
            sprintAction?.action.Disable();
        }
    }
}
