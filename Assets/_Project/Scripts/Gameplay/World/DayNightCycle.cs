using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Proto.World
{
    /// <summary>
    /// Drives a single directional light (sun by day, moon by night), flat ambient light,
    /// optional fog and a blended skybox from one time-of-day value (0-24).
    /// </summary>
    public class DayNightCycle : MonoBehaviour
    {
        [Serializable]
        public class SkyKey
        {
            public string name = "Sky";

            [Range(0f, 24f)]
            public float hour;
            public Cubemap cubemap;
            public Color tint = new Color(0.5f, 0.5f, 0.5f, 1f);

            [Range(0f, 4f)]
            public float exposure = 1f;
        }

        private static readonly int TexA = Shader.PropertyToID("_TexA");
        private static readonly int TexB = Shader.PropertyToID("_TexB");
        private static readonly int BlendId = Shader.PropertyToID("_Blend");
        private static readonly int TintId = Shader.PropertyToID("_TintColor");
        private static readonly int ExposureId = Shader.PropertyToID("_Exposure");
        private static readonly int RotationId = Shader.PropertyToID("_Rotation");

        [Header("Time")]
        [SerializeField, Range(0f, 24f)]
        private float timeOfDay = 9f;

        [Tooltip("Real seconds for a full 24 hour cycle.")]
        [SerializeField]
        private float dayLengthSeconds = 300f;

        [SerializeField]
        private bool running = true;

        [Header("Sun and moon")]
        [SerializeField]
        private Light sun;

        [SerializeField, Range(0f, 360f)]
        private float sunYaw = 30f;

        [Tooltip("Degrees north of the equator. Noon sun height = 90 minus latitude. Keep it above 15 so the sun never passes straight overhead.")]
        [SerializeField, Range(15f, 70f)]
        private float latitude = 40f;

        [Tooltip("Season. 0 = equinox (12 h day, 12 h night). Positive = summer, negative = winter.")]
        [SerializeField, Range(-23.44f, 23.44f)]
        private float declination = 0f;

        [SerializeField]
        private Gradient lightColor;

        [SerializeField]
        private AnimationCurve lightIntensity;

        [Header("Ambient and fog")]
        [SerializeField]
        private Gradient ambientColor;

        [SerializeField]
        private bool useFog;

        [SerializeField]
        private Gradient fogColor;

        [SerializeField]
        private float fogDensity = 0.01f;

        [Header("Sky")]
        [SerializeField]
        private Material skyMaterial;

        [SerializeField]
        private SkyKey[] skyKeys;

        [SerializeField]
        private float skyRotationSpeed = 1f;

        private Material runtimeSky;
        private SkyKey[] sortedKeys;

        public float TimeOfDay => timeOfDay;

        /// <summary>True while the sun is below the horizon.</summary>
        public bool isNight { get; private set; }

        /// <summary>Raised when day turns to night (true) or night to day (false).</summary>
        public event Action<bool> NightChanged;

        public void SetTime(float hour)
        {
            timeOfDay = Mathf.Repeat(hour, 24f);
        }

        private void Awake()
        {
            RenderSettings.ambientMode = AmbientMode.Flat;

            if (skyMaterial != null)
            {
                runtimeSky = new Material(skyMaterial);
                RenderSettings.skybox = runtimeSky;
            }

            if (skyKeys != null)
            {
                sortedKeys = (SkyKey[])skyKeys.Clone();
                Array.Sort(sortedKeys, (a, b) => a.hour.CompareTo(b.hour));
            }
        }

        private void OnDestroy()
        {
            if (runtimeSky != null)
                Destroy(runtimeSky);
        }

        private void Update()
        {
            if (running && dayLengthSeconds > 0f)
                timeOfDay = Mathf.Repeat(timeOfDay + 24f * Time.deltaTime / dayLengthSeconds, 24f);

            Apply();
        }

        private void Apply()
        {
            float t = timeOfDay / 24f;

            // Sun: east at 6:00, highest at 12:00, west at 18:00
            Vector3 lightDir = GetLightDirection(t);
            bool night = lightDir.y > 0f;

            // At night the same light acts as the moon: mirror it above the horizon
            if (night)
                lightDir.y = -lightDir.y;

            if (night != isNight)
            {
                isNight = night;
                NightChanged?.Invoke(night);
            }

            if (sun != null)
            {
                sun.transform.rotation = Quaternion.LookRotation(lightDir);
                sun.color = lightColor.Evaluate(t);
                sun.intensity = lightIntensity.Evaluate(t);
            }

            RenderSettings.ambientLight = ambientColor.Evaluate(t);

            RenderSettings.fog = useFog;
            if (useFog)
            {
                RenderSettings.fogMode = FogMode.ExponentialSquared;
                RenderSettings.fogDensity = fogDensity;
                RenderSettings.fogColor = fogColor.Evaluate(t);
            }

            ApplySky();
        }

        private Vector3 GetLightDirection(float t)
        {
            float hourAngle = (t - 0.5f) * 2f * Mathf.PI; // 0 at noon, -90 degrees at 6:00, +90 degrees at 18:00
            float lat = latitude * Mathf.Deg2Rad;
            float dec = declination * Mathf.Deg2Rad;

            float east = -Mathf.Cos(dec) * Mathf.Sin(hourAngle);
            float north =
                Mathf.Sin(dec) * Mathf.Cos(lat)
                - Mathf.Cos(dec) * Mathf.Cos(hourAngle) * Mathf.Sin(lat);
            float up =
                Mathf.Sin(dec) * Mathf.Sin(lat)
                + Mathf.Cos(dec) * Mathf.Cos(hourAngle) * Mathf.Cos(lat);

            // Direction from the scene toward the sun (Unity: +X = east, +Z = north)
            Vector3 toSun = Quaternion.Euler(0f, sunYaw, 0f) * new Vector3(east, up, north);

            // The light travels from the sun toward the scene
            return -toSun;
        }

        private void ApplySky()
        {
            if (runtimeSky == null || sortedKeys == null || sortedKeys.Length == 0)
                return;

            int count = sortedKeys.Length;
            int prevIndex = -1;

            // Latest key at or before the current hour
            for (int i = 0; i < count; i++)
            {
                if (sortedKeys[i] == null)
                    continue;
                if (sortedKeys[i].hour <= timeOfDay)
                    prevIndex = i;
            }

            // Before the first key of the day: wrap around from the last key
            if (prevIndex < 0)
                prevIndex = count - 1;

            SkyKey prev = sortedKeys[prevIndex];
            SkyKey next = sortedKeys[(prevIndex + 1) % count];
            if (prev == null || next == null)
                return;

            float prevHour = prev.hour;
            float nextHour = next.hour;
            float now = timeOfDay;

            if (nextHour <= prevHour)
                nextHour += 24f;
            if (now < prevHour)
                now += 24f;

            float blend = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(prevHour, nextHour, now));

            if (prev.cubemap != null)
                runtimeSky.SetTexture(TexA, prev.cubemap);
            if (next.cubemap != null)
                runtimeSky.SetTexture(TexB, next.cubemap);

            runtimeSky.SetFloat(BlendId, blend);
            runtimeSky.SetColor(TintId, Color.Lerp(prev.tint, next.tint, blend));
            runtimeSky.SetFloat(ExposureId, Mathf.Lerp(prev.exposure, next.exposure, blend));
            runtimeSky.SetFloat(RotationId, Time.time * skyRotationSpeed % 360f);
        }

        // Called when the component is added: fills in sensible defaults.
        private void Reset()
        {
            foreach (Light l in FindObjectsByType<Light>(FindObjectsSortMode.None))
            {
                if (l.type == LightType.Directional)
                {
                    sun = l;
                    break;
                }
            }

            lightIntensity = new AnimationCurve(
                new Keyframe(0.00f, 0.15f),
                new Keyframe(0.20f, 0.15f),
                new Keyframe(0.27f, 0.80f),
                new Keyframe(0.50f, 1.20f),
                new Keyframe(0.73f, 0.80f),
                new Keyframe(0.80f, 0.15f),
                new Keyframe(1.00f, 0.15f)
            );

            Color moon = new Color(0.45f, 0.55f, 1.00f);
            Color orange = new Color(1.00f, 0.60f, 0.35f);
            Color warm = new Color(1.00f, 0.96f, 0.88f);

            lightColor = MakeGradient(
                (0.00f, moon),
                (0.22f, moon),
                (0.27f, orange),
                (0.35f, warm),
                (0.65f, warm),
                (0.73f, orange),
                (0.78f, moon),
                (1.00f, moon)
            );

            ambientColor = MakeGradient(
                (0.00f, new Color(0.04f, 0.05f, 0.10f)),
                (0.22f, new Color(0.04f, 0.05f, 0.10f)),
                (0.27f, new Color(0.35f, 0.30f, 0.30f)),
                (0.35f, new Color(0.45f, 0.50f, 0.55f)),
                (0.65f, new Color(0.45f, 0.50f, 0.55f)),
                (0.73f, new Color(0.35f, 0.30f, 0.30f)),
                (0.78f, new Color(0.04f, 0.05f, 0.10f)),
                (1.00f, new Color(0.04f, 0.05f, 0.10f))
            );

            fogColor = MakeGradient(
                (0.00f, new Color(0.03f, 0.04f, 0.08f)),
                (0.22f, new Color(0.03f, 0.04f, 0.08f)),
                (0.27f, new Color(0.60f, 0.45f, 0.40f)),
                (0.35f, new Color(0.70f, 0.80f, 0.90f)),
                (0.65f, new Color(0.70f, 0.80f, 0.90f)),
                (0.73f, new Color(0.60f, 0.45f, 0.40f)),
                (0.78f, new Color(0.03f, 0.04f, 0.08f)),
                (1.00f, new Color(0.03f, 0.04f, 0.08f))
            );

            skyKeys = new[]
            {
                new SkyKey { name = "Night", hour = 0f },
                new SkyKey { name = "Dawn", hour = 6f },
                new SkyKey { name = "Day", hour = 12f },
                new SkyKey { name = "Dusk", hour = 18f },
            };
        }

        private static Gradient MakeGradient(params (float time, Color color)[] stops)
        {
            var colorKeys = new GradientColorKey[stops.Length];
            for (int i = 0; i < stops.Length; i++)
                colorKeys[i] = new GradientColorKey(stops[i].color, stops[i].time);

            var gradient = new Gradient();
            gradient.SetKeys(
                colorKeys,
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) }
            );
            return gradient;
        }
    }
}
