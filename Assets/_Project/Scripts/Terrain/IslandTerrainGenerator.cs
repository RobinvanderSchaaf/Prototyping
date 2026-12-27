using Unity.Android.Gradle.Manifest;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.TerrainTools;
#if UNITY_EDITOR
using UnityEditor;
using System.IO;
#endif

[RequireComponent(typeof(Terrain))]
public class IslandTerrainGenerator : MonoBehaviour
{
    [Header("World Dimensions")]
    public int resolution = 2049; //1025, 2049, or 4097
    public Vector2 worldSize = new Vector2(3000f, 3000f); // Size in meters
    public float maxTerrainHeight = 180f;
    public float waterLevel = 25f;
    public float maxExpectedNoise = 0.72f;

    [Header("Perlin Noise Settings")]
    public int seed = 42;
    public float noiseScale = 250f;

    [Range(1, 8)]
    public int octaves = 5;

    [Range(0f, 1f)]
    public float persistence = 0.5f;
    public float lacunarity = 2.0f;

    [Header("Island shape")]
    [Range(1f, 10f)]
    public float fallOffSteepness = 3f;

    [Range(0.1f, 5f)]
    public float islandSize = 3.5f;

    [Header("Flat Shores and Plains")]
    [Tooltip("How wide and flat the shoreline/beach shelf is just above water")]
    [Range(0.05f, 0.4f)]
    public float flatShoreWidth = 0.22f;

    [Tooltip("How much height variation is allowed on the flat shore (lower = flatter).")]
    [Range(0.001f, 0.05f)]
    public float shoreSlope = 0.008f;

    [Tooltip("Flattens inland valleys into buildable plains.")]
    [Range(0.01f, 5f)]
    public float inlandFlatness = 3.5f;

    [Header("Colored Heightmap Preview")]
    public Texture2D coloredHeightmapPreview;

    [Header("Optional Water Plane")]
    public Transform waterPlane;

    [ContextMenu("Generate & Bake Island")]
    public void GenerateIsland()
    {
        Terrain terrain = GetComponent<Terrain>();
        TerrainData data = terrain.terrainData;

#if UNITY_EDITOR
        Undo.RecordObject(data, "Generate Island Terrain");
#endif

        data.heightmapResolution = resolution;
        data.size = new Vector3(worldSize.x, maxTerrainHeight, worldSize.y);

        float[,] heights = new float[resolution, resolution];
        Color[] colorPixels = new Color[resolution * resolution];
        System.Random prng = new System.Random(seed);
        Vector2[] octaveOffsets = new Vector2[octaves];

        for (int i = 0; i < octaves; i++)
        {
            octaveOffsets[i] = new Vector2(prng.Next(-100000, 100000), prng.Next(-100000, 100000));
        }

        float seaLevelNorm = waterLevel / maxTerrainHeight;

        for (int y = 0; y < resolution; y++)
        {
            for (int x = 0; x < resolution; x++)
            {
                float rawNoise = CalculatePerlin(x, y, octaveOffsets);
                float falloff = CalculateFalloff(x, y);
                float baseLand = Mathf.Clamp01(rawNoise - falloff);

                float finalHeight = ApplyFlatShoreCurve(baseLand, seaLevelNorm);
                heights[y, x] = finalHeight;

                colorPixels[y * resolution + x] = EvaluateHeightColor(finalHeight, seaLevelNorm);
            }
        }

        heights = SmoothHeights(heights, passes: 2);

        data.SetHeights(0, 0, heights);

        coloredHeightmapPreview = new Texture2D(
            resolution,
            resolution,
            TextureFormat.RGBA32,
            false
        );
        coloredHeightmapPreview.SetPixels(colorPixels);
        coloredHeightmapPreview.Apply();

        if (waterPlane != null)
        {
            waterPlane.position = new Vector3(
                transform.position.x + worldSize.x / 2f,
                transform.position.y + waterLevel,
                transform.position.z + worldSize.y / 2f
            );
            // Scale water plane fat beyond the island borders
            waterPlane.localScale = new Vector3(worldSize.x * 0.5f, 1f, worldSize.y * 0.5f);
        }

#if UNITY_EDITOR
        EditorUtility.SetDirty(data);
        AssetDatabase.SaveAssets();
#endif
    }

    private float[,] SmoothHeights(float[,] heights, int passes)
    {
        int res = heights.GetLength(0);
        float[,] current = heights;

        for (int p = 0; p < passes; p++)
        {
            float[,] next = new float[res, res];
            for (int y = 0; y < res; y++)
            {
                for (int x = 0; x < res; x++)
                {
                    float sum = 0f;
                    int count = 0;
                    for (int dy = -1; dy <= 1; dy++)
                    {
                        for (int dx = -1; dx <= 1; dx++)
                        {
                            int nx = x + dx;
                            int ny = y + dy;
                            if (nx >= 0 && nx < res && ny >= 0 && ny < res)
                            {
                                sum += current[ny, nx];
                                count++;
                            }
                        }
                    }
                    next[y, x] = sum / count;
                }
            }
            current = next;
        }
        return current;
    }

    private float ApplyFlatShoreCurve(float baseVal, float seaLevel)
    {
        if (baseVal <= seaLevel)
            return baseVal;

        float aboveWater = baseVal - seaLevel;

        if (aboveWater < flatShoreWidth)
        {
            float shoreProgress = aboveWater / flatShoreWidth;
            return seaLevel + (shoreProgress * shoreSlope);
        }

        float inlandStart = seaLevel + shoreSlope;
        float remainingInput =
            (baseVal - (seaLevel + flatShoreWidth))
            / Mathf.Max(0.05f, maxExpectedNoise - (seaLevel + flatShoreWidth));
        float shapedInland = Mathf.Pow(Mathf.Clamp01(remainingInput), inlandFlatness);

        return Mathf.Lerp(inlandStart, 1f, shapedInland);
    }

    private Color EvaluateHeightColor(float h, float seaLevel)
    {
        if (h < seaLevel * 0.6f)
            return new Color(0.05f, 0.18f, 0.45f); // Deep Ocean
        if (h < seaLevel)
            return new Color(0.12f, 0.42f, 0.75f); // Shallow Water
        if (h < seaLevel + shoreSlope * 1.1f)
            return new Color(0.92f, 0.85f, 0.62f); // Flat Sand Shore
        if (h < seaLevel + 0.15f)
            return new Color(0.32f, 0.62f, 0.25f); // Flat Grass Plains
        if (h < seaLevel + 0.45f)
            return new Color(0.22f, 0.45f, 0.18f); // Highlands
        if (h < seaLevel + 0.72f)
            return new Color(0.48f, 0.45f, 0.42f); // Rock Mountains
        return new Color(0.95f, 0.96f, 0.98f); // Snow Peaks
    }

#if UNITY_EDITOR
    [ContextMenu("Export Colored Heightmap PNG")]
    public void ExportColoredMapPNG()
    {
        if (coloredHeightmapPreview == null)
            GenerateIsland();
        byte[] bytes = coloredHeightmapPreview.EncodeToPNG();
        string path = UnityEngine.Application.dataPath + "/ColoredIslandMap.png";
        File.WriteAllBytes(path, bytes);
        AssetDatabase.Refresh();
        Debug.Log("Saved colored heightmap to: " + path);
    }
#endif

    private float CalculatePerlin(int x, int y, Vector2[] octaveOffsets)
    {
        float amplitude = 1f;
        float frequency = 1f;
        float noiseHeight = 0f;
        float maxPossibleHeight = 0f;

        for (int i = 0; i < octaves; i++)
        {
            float sampleX = (x / noiseScale) * frequency + octaveOffsets[i].x;
            float sampleY = (y / noiseScale) * frequency + octaveOffsets[i].y;

            noiseHeight += Mathf.PerlinNoise(sampleX, sampleY) * amplitude;
            maxPossibleHeight += amplitude;

            amplitude *= persistence;
            frequency *= lacunarity;
        }

        return noiseHeight / maxPossibleHeight;
    }

    private float CalculateFalloff(int x, int y)
    {
        float nx = (x / (float)resolution) * 2f - 1f;
        float ny = (y / (float)resolution) * 2f - 1f;
        float value = Mathf.Max(nx * nx + ny * ny);

        float a = fallOffSteepness;
        float b = islandSize;
        return Mathf.Pow(value, a) / (Mathf.Pow(value, a) + Mathf.Pow(b - b * value, a));
    }
}
