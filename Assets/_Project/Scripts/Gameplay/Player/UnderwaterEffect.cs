using UnityEngine;

public class UnderwaterEffect : MonoBehaviour
{
    public Transform waterPlane;
    public Color underwaterFogColor = new Color(0.05f, 0.28f, 0.42f, 1f);
    public float underwaterFogDensity = 0.04f;

    //Stores your normal above-water fog settings
    private bool defaultFogEnabled;
    private Color defaultFogColor;
    private float defaultFogDensity;
    private FogMode defaultFogMode;
    private bool isUnderwater;

    private void Start()
    {
        defaultFogEnabled = RenderSettings.fog;
        defaultFogColor = RenderSettings.fogColor;
        defaultFogDensity = RenderSettings.fogDensity;
        defaultFogMode = RenderSettings.fogMode;
    }

    private void Update()
    {
        if (waterPlane == null)
            return;

        bool currentlyUnder = transform.position.y < waterPlane.position.y;

        if (currentlyUnder && !isUnderwater)
        {
            isUnderwater = true;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = underwaterFogColor;
            RenderSettings.fogDensity = underwaterFogDensity;
        }
        else if (!currentlyUnder && isUnderwater)
        {
            isUnderwater = false;
            RenderSettings.fog = defaultFogEnabled;
            RenderSettings.fogMode = defaultFogMode;
            RenderSettings.fogColor = defaultFogColor;
            RenderSettings.fogDensity = defaultFogDensity;
        }
    }
}
