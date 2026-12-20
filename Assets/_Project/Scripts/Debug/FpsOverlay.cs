using UnityEngine;

namespace Proto.DebugTools
{
    /// <summary>
    /// Displays FPS information in the debug overlay.
    /// </summary>
    
    public class FpsOverlay : MonoBehaviour
    {
        [SerializeField] private int fontSize = 18;

        private float smoothedDelta;
        private GUIStyle style;

        private void Update()
        {
            smoothedDelta += (Time.unscaledDeltaTime - smoothedDelta) * 0.1f;
        }

        private void OnGUI()
        {
            style ??= new GUIStyle(GUI.skin.label)
            {
                fontSize = fontSize,
                normal = { textColor = Color.white }
            };

            float fps = smoothedDelta > 0f ? 1f / smoothedDelta : 0f;
            GUI.Label(new Rect(10, 10, 300, 30), $"{fps:0} FPS | timescale {Time.timeScale:0.00}", style);
        }
    }
    
}
