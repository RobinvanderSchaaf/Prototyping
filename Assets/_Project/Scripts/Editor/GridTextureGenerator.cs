using System.IO;
using UnityEditor;
using UnityEngine;

namespace Proto.EditorTools
{
    ///<Summary>
    /// Tools > Proto > Generate Grid Textures
    /// Creates Grid_Dark.png and Grid_Light.png in Assets/_Project/Art.
    /// </summary>
    public static class GridTextureGenerator
    {
        private const int Size = 512;
        private const int LineWidth = 4;
        private const string Folder = "Assets/_Project/Art";

        [MenuItem("Tools/Proto/Generate Grid Textures")]
        private static void GenerateAll()
        {
            Directory.CreateDirectory(Folder);
            Create("Grid_Dark", new Color(0.22f, 0.22f, 0.24f), new Color(0.36f, 0.36f, 0.40f));
            Create("Grid_Light", new Color(0.72f, 0.72f, 0.74f), new Color(0.35f, 0.35f, 0.54f));    
        }

        private static void Create(string textureName, Color fill, Color line)
        {
            var texture = new Texture2D(Size, Size, TextureFormat.RGBA32, false);
            var pixels = new Color[Size * Size];

            for (int y = 0; y < Size; y++)
            {
                for (int x = 0; x < Size; x++)
                {
                    bool isLine = x < LineWidth || y < LineWidth;
                    pixels[y * Size + x] = isLine ? line : fill;
                }
            }

            texture.SetPixels(pixels);
            texture.Apply();
            
            string path = Path.Combine(Folder, textureName + ".png");
            File.WriteAllBytes(path, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);

            AssetDatabase.ImportAsset(path);

            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.wrapMode = TextureWrapMode.Repeat;
            importer.mipmapEnabled = true;
            importer.anisoLevel = 16;
            importer.SaveAndReimport();
        }
    }
}
