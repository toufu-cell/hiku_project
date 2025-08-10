#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEngine.Tilemaps;
using System.IO;

namespace HikuProject.Editor
{
    public class TileCreator : EditorWindow
    {
        [MenuItem("Tools/Hiku Project/Create Basic Tiles")]
        public static void ShowWindow()
        {
            GetWindow<TileCreator>("Tile Creator");
        }

        private void OnGUI()
        {
            GUILayout.Label("Basic Tile Creator", EditorStyles.boldLabel);
            GUILayout.Space(10);
            
            GUILayout.Label("This will create basic colored tiles for testing.", EditorStyles.helpBox);
            GUILayout.Space(10);

            if (GUILayout.Button("Create Floor Tile (White)", GUILayout.Height(30)))
            {
                CreateTile("FloorTile", Color.white);
            }
            
            if (GUILayout.Button("Create Wall Tile (Dark Gray)", GUILayout.Height(30)))
            {
                CreateTile("WallTile", new Color(0.3f, 0.3f, 0.3f));
            }
            
            if (GUILayout.Button("Create Goal Tile (Green)", GUILayout.Height(30)))
            {
                CreateTile("GoalTile", Color.green);
            }
            
            GUILayout.Space(10);
            GUILayout.Label("After creating tiles:", EditorStyles.helpBox);
            GUILayout.Label("1. Open Window > 2D > Tile Palette");
            GUILayout.Label("2. Create a new palette");
            GUILayout.Label("3. Drag the created tiles into the palette");
            GUILayout.Label("4. Paint tiles on your tilemaps");
        }
        
        private void CreateTile(string tileName, Color color)
        {
            // Create directories if they don't exist
            string spritePath = "Assets/Sprites";
            string tilePath = "Assets/Tiles";
            
            if (!AssetDatabase.IsValidFolder(spritePath))
            {
                AssetDatabase.CreateFolder("Assets", "Sprites");
            }
            
            if (!AssetDatabase.IsValidFolder(tilePath))
            {
                AssetDatabase.CreateFolder("Assets", "Tiles");
            }
            
            // Create a simple texture
            Texture2D texture = new Texture2D(32, 32);
            Color[] pixels = new Color[32 * 32];
            
            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] = color;
            }
            
            texture.SetPixels(pixels);
            texture.Apply();
            
            // Save the texture as PNG
            byte[] bytes = texture.EncodeToPNG();
            string texturePath = $"{spritePath}/{tileName}_Sprite.png";
            File.WriteAllBytes(texturePath, bytes);
            
            AssetDatabase.Refresh();
            
            // Configure the texture as sprite
            TextureImporter importer = AssetImporter.GetAtPath(texturePath) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spritePixelsPerUnit = 32;
                importer.filterMode = FilterMode.Point;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                AssetDatabase.ImportAsset(texturePath);
            }
            
            // Load the sprite
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(texturePath);
            
            if (sprite != null)
            {
                // Create a Tile asset
                Tile tile = ScriptableObject.CreateInstance<Tile>();
                tile.sprite = sprite;
                
                string tileAssetPath = $"{tilePath}/{tileName}.asset";
                AssetDatabase.CreateAsset(tile, tileAssetPath);
                AssetDatabase.SaveAssets();
                
                Debug.Log($"Created tile: {tileAssetPath}");
                
                // Select the created tile
                Selection.activeObject = tile;
            }
            
            // Clean up
            DestroyImmediate(texture);
        }
    }
}
#endif