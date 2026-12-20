using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Proto.DebugTools
{
    /// <summary>
    /// Sandbox hotkeys for testing purposes.
    /// R = reload scene T = toggle slow motion, Escape = unlock cursor.
    /// </summary>
    
    public class SandboxHotkeys : MonoBehaviour
    {
        [SerializeField, Range(0.05f, 1f)] private float slowMotionScale = 0.25f;

        private bool slowMotion;

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null) return;

            if(keyboard.rKey.wasPressedThisFrame)
            {
                Time.timeScale = 1f;
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }

            if (keyboard.tKey.wasPressedThisFrame)
            {
                slowMotion = !slowMotion;
                Time.timeScale = slowMotion ? slowMotionScale : 1f;               
            }

            if (keyboard.escapeKey.wasPressedThisFrame)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
        }

        private void OnDisable()
        {
            Time.timeScale = 1f;
        }
    }
}