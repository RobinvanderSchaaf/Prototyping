using Proto.Combat;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Proto.DebugTools
{
    /// <summary>
    /// Z = damage, X = heal, C = kill, V = reset. Shows health on screen and logs events.
    /// </summary>
    public class HealthDebugTester : MonoBehaviour
    {
        [SerializeField]
        private Health target;

        [SerializeField]
        private float amount = 10f;

        [SerializeField]
        private int fontSize = 18;

        private GUIStyle style;

        private void OnEnable()
        {
            if (target == null)
                return;

            target.Damaged += OnDamaged;
            target.Healed += OnHealed;
            target.Died += OnDied;
        }

        private void OnDisable()
        {
            if (target == null)
                return;

            target.Damaged -= OnDamaged;
            target.Healed -= OnHealed;
            target.Died -= OnDied;
        }

        private void Update()
        {
            if (target == null || Keyboard.current == null)
                return;

            Keyboard keyboard = Keyboard.current;

            if (keyboard.zKey.wasPressedThisFrame)
                target.TakeDamage(amount);
            if (keyboard.xKey.wasPressedThisFrame)
                target.Heal(amount);
            if (keyboard.cKey.wasPressedThisFrame)
                target.Kill();
            if (keyboard.vKey.wasPressedThisFrame)
                target.ResetHealth();
        }

        private void OnGUI()
        {
            if (target == null)
                return;

            style ??= new GUIStyle(GUI.skin.label)
            {
                fontSize = fontSize,
                normal = { textColor = Color.white },
            };

            string state = target.IsDead ? " (dead)" : string.Empty;
            GUI.Label(
                new Rect(10, 40, 400, 30),
                $"HP {target.Current:0} / {target.MaxHealth:0}{state}",
                style
            );
        }

        private void OnDamaged(DamageInfo info) => Debug.Log($"Damaged: {info.Amount}");

        private void OnHealed(float healed) => Debug.Log($"Healed: {healed}");

        private void OnDied(DamageInfo info) => Debug.Log("Died");
    }
}
