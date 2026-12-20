using UnityEngine;
using UnityEngine.InputSystem;
using GreyboxGames.PlayerController;

namespace Proto.DebugTools
{
    public class MotorDebugTester : MonoBehaviour
    {
        [SerializeField] private PlayerMotor motor;

        private void Update()
        {
            if (motor == null || Keyboard.current == null) return;

            if (Keyboard.current.kKey.wasPressedThisFrame)
                motor.AddImpulse(-motor.transform.forward * 10f + Vector3.up * 5f);

            if (Keyboard.current.lKey.wasPressedThisFrame)
                motor.ControlEnabled = !motor.ControlEnabled;

            if (Keyboard.current.pKey.wasPressedThisFrame)
                motor.Teleport(new Vector3(0f, 1.1f, 0f), Quaternion.identity);
        }
    }
}