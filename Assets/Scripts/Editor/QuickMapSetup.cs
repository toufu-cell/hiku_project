#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEngine.Tilemaps;

namespace HikuProject.Editor
{
    public class QuickMapSetup : EditorWindow
    {
        [MenuItem("Tools/Hiku Project/Quick Map Setup")]
        public static void ShowWindow()
        {
            GetWindow<QuickMapSetup>("Quick Map Setup");
        }
        
        private void OnGUI()
        {
            GUILayout.Label("Quick Map Setup", EditorStyles.boldLabel);
            GUILayout.Space(10);
            
            if (GUILayout.Button("Create Grid with Tilemaps", GUILayout.Height(40)))
            {
                CreateGridWithTilemaps();
            }
            
            GUILayout.Space(10);
            
            if (GUILayout.Button("Create Sample Map (10x10)", GUILayout.Height(40)))
            {
                CreateSampleMap(10);
            }
            
            GUILayout.Space(5);
            
            if (GUILayout.Button("Create Large Map (40x30)", GUILayout.Height(40)))
            {
                CreateSampleMap(40, 30);
            }
            
            GUILayout.Space(5);
            
            if (GUILayout.Button("Add Goal to Map", GUILayout.Height(30)))
            {
                CreateGoalObject();
            }
            
            GUILayout.Space(5);
            
            if (GUILayout.Button("Add Robot to Map", GUILayout.Height(30)))
            {
                CreateRobotObject();
            }
            
            GUILayout.Space(10);
            GUILayout.Label("Instructions:", EditorStyles.boldLabel);
            GUILayout.Label("1. Click 'Create Grid with Tilemaps' first", EditorStyles.helpBox);
            GUILayout.Label("2. Use Tools > Hiku Project > Create Basic Tiles", EditorStyles.helpBox);
            GUILayout.Label("3. Open Tile Palette and paint your map", EditorStyles.helpBox);
            GUILayout.Label("4. Or click 'Create Sample Map' for auto-generation", EditorStyles.helpBox);
        }
        
        private void CreateGridWithTilemaps()
        {
            // Check if Grid already exists
            GameObject existingGrid = GameObject.Find("Grid");
            if (existingGrid != null)
            {
                Debug.LogWarning("Grid already exists in the scene!");
                return;
            }
            
            // Create Grid
            GameObject grid = new GameObject("Grid");
            Grid gridComponent = grid.AddComponent<Grid>();
            gridComponent.cellLayout = GridLayout.CellLayout.Rectangle;
            gridComponent.cellSize = new Vector3(1, 1, 0);
            
            // Create Floor Tilemap
            GameObject floor = new GameObject("Floor");
            floor.transform.SetParent(grid.transform);
            Tilemap floorTilemap = floor.AddComponent<Tilemap>();
            TilemapRenderer floorRenderer = floor.AddComponent<TilemapRenderer>();
            floorRenderer.sortingOrder = 0;
            
            // Create Walls Tilemap
            GameObject walls = new GameObject("Walls");
            walls.transform.SetParent(grid.transform);
            Tilemap wallsTilemap = walls.AddComponent<Tilemap>();
            TilemapRenderer wallsRenderer = walls.AddComponent<TilemapRenderer>();
            wallsRenderer.sortingOrder = 1;
            walls.AddComponent<TilemapCollider2D>();
            
            // Create Objects Tilemap
            GameObject objects = new GameObject("Objects");
            objects.transform.SetParent(grid.transform);
            Tilemap objectsTilemap = objects.AddComponent<Tilemap>();
            TilemapRenderer objectsRenderer = objects.AddComponent<TilemapRenderer>();
            objectsRenderer.sortingOrder = 2;
            
            Debug.Log("Created Grid with Tilemaps: Floor, Walls, Objects");
            
            // Try to find and setup GridManager
            SetupGridManager(floorTilemap, wallsTilemap, objectsTilemap);
        }
        
        private void SetupGridManager(Tilemap floor, Tilemap walls, Tilemap objects)
        {
            GameObject gridManager = GameObject.Find("GridManager");
            if (gridManager == null)
            {
                gridManager = new GameObject("GridManager");
                gridManager.AddComponent<HikuProject.Map.GridManager>();
                Debug.Log("Created GridManager GameObject");
            }
            
            HikuProject.Map.GridManager manager = gridManager.GetComponent<HikuProject.Map.GridManager>();
            if (manager != null)
            {
                manager.grid = floor.layoutGrid;
                manager.floorTilemap = floor;
                manager.wallTilemap = walls;
                manager.objectTilemap = objects;
                
                EditorUtility.SetDirty(manager);
                Debug.Log("GridManager tilemaps assigned!");
            }
        }
        
        private void CreateSampleMap(int width = 10, int height = 0)
        {
            if (height == 0) height = width; // 正方形の場合
            
            GameObject gridObj = GameObject.Find("Grid");
            if (gridObj == null)
            {
                Debug.LogError("Please create Grid first!");
                return;
            }
            
            Tilemap floorTilemap = gridObj.transform.Find("Floor")?.GetComponent<Tilemap>();
            Tilemap wallsTilemap = gridObj.transform.Find("Walls")?.GetComponent<Tilemap>();
            
            if (floorTilemap == null || wallsTilemap == null)
            {
                Debug.LogError("Floor or Walls tilemap not found!");
                return;
            }
            
            // 既存のタイルをクリア
            floorTilemap.CompressBounds();
            BoundsInt bounds = floorTilemap.cellBounds;
            TileBase[] emptyTiles = new TileBase[bounds.size.x * bounds.size.y * bounds.size.z];
            floorTilemap.SetTilesBlock(bounds, emptyTiles);
            wallsTilemap.SetTilesBlock(bounds, emptyTiles);
            
            // Load tiles from Assets/Tiles
            Tile floorTile = AssetDatabase.LoadAssetAtPath<Tile>("Assets/Tiles/FloorTile.asset");
            Tile wallTile = AssetDatabase.LoadAssetAtPath<Tile>("Assets/Tiles/WallTile.asset");
            
            if (floorTile == null || wallTile == null)
            {
                Debug.LogError("Tiles not found! Please create tiles first using Tools > Hiku Project > Create Basic Tiles");
                return;
            }
            
            // Create a room with walls
            int offsetX = -width / 2;
            int offsetY = -height / 2;
            
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    Vector3Int position = new Vector3Int(x + offsetX, y + offsetY, 0);
                    
                    // Place floor everywhere
                    floorTilemap.SetTile(position, floorTile);
                    
                    // Place walls on edges
                    if (x == 0 || x == width - 1 || y == 0 || y == height - 1)
                    {
                        wallsTilemap.SetTile(position, wallTile);
                    }
                }
            }
            
            Debug.Log($"Created {width}x{height} sample map!");
            
            // Refresh the scene view
            UnityEditor.SceneView.RepaintAll();
        }
        
        private void CreateGoalObject()
        {
            // 既存のGoalを削除
            GameObject existingGoal = GameObject.Find("Goal");
            if (existingGoal != null)
            {
                DestroyImmediate(existingGoal);
            }
            
            // 新しいGoal作成
            GameObject goal = new GameObject("Goal");
            
            // コンポーネント追加
            SpriteRenderer spriteRenderer = goal.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
            spriteRenderer.color = Color.green;
            spriteRenderer.sortingOrder = 5;
            
            CircleCollider2D collider = goal.AddComponent<CircleCollider2D>();
            collider.isTrigger = true;
            collider.radius = 1.2f;
            
            goal.AddComponent<HikuProject.Goal.Goal>();
            goal.tag = "Goal";
            
            // スケールを4x4に拡大してより見やすくする
            goal.transform.localScale = new Vector3(4f, 4f, 1f);
            
            // 位置設定（プレイヤーから少し離れた場所）
            goal.transform.position = new Vector3(5f, 5f, 0f);
            
            Debug.Log("Goal created at (5, 5)");
            UnityEditor.Selection.activeGameObject = goal;
        }
        
        private void CreateRobotObject()
        {
            // 既存のロボット数を名前でカウント（より安全）
            int robotCount = 1;
            while (GameObject.Find($"Robot_{robotCount}") != null)
            {
                robotCount++;
            }
            
            string robotName = $"Robot_{robotCount}";
            
            // 新しいロボット作成
            GameObject robot = new GameObject(robotName);
            
            // コンポーネント追加
            SpriteRenderer spriteRenderer = robot.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
            spriteRenderer.color = Color.red;
            spriteRenderer.sortingOrder = 3;
            
            CircleCollider2D collider = robot.AddComponent<CircleCollider2D>();
            collider.isTrigger = true;
            collider.radius = 0.4f;
            
            robot.AddComponent<HikuProject.Robot.Robot>();
            
            // Enemyタグを安全に設定（失敗した場合はUntaggedのまま）
            try 
            {
                SetTagSafely(robot, "Enemy");
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"Could not set Enemy tag: {e.Message}. Using 'Untagged' instead.");
                // タグ設定に失敗してもロボットは作成される
            }
            
            // スケール設定（ゴールと同じサイズ）
robot.transform.localScale = new Vector3(4f, 4f, 1f);
            
            // 位置設定（プレイヤーから離れた場所、複数ロボットの場合は散らす）
            Vector3 robotPosition = new Vector3(-10f + ((robotCount - 1) * 5f), 0f, 0f);
            robot.transform.position = robotPosition;
            
            Debug.Log($"{robotName} created at {robotPosition}");
            UnityEditor.Selection.activeGameObject = robot;
        }
        
        private void SetTagSafely(GameObject obj, string tagName)
        {
            // タグが存在するかチェック
            if (!TagExists(tagName))
            {
                Debug.Log($"Tag '{tagName}' does not exist. Creating it...");
                CreateTag(tagName);
            }
            
            // タグを設定
            obj.tag = tagName;
        }
        
        private bool TagExists(string tagName)
        {
            // UnityEditorInternalを使ってタグの存在をチェック
            string[] tags = UnityEditorInternal.InternalEditorUtility.tags;
            foreach (string tag in tags)
            {
                if (tag == tagName)
                    return true;
            }
            return false;
        }
        
        private void CreateTag(string tagName)
        {
            // TagManagerを取得してタグを追加
            UnityEditor.SerializedObject tagManager = new UnityEditor.SerializedObject(
                UnityEditor.AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            UnityEditor.SerializedProperty tagsProp = tagManager.FindProperty("tags");
            
            // 既にタグが存在するかチェック
            for (int i = 0; i < tagsProp.arraySize; i++)
            {
                if (tagsProp.GetArrayElementAtIndex(i).stringValue == tagName)
                    return; // 既に存在する
            }
            
            // 新しいタグを追加
            tagsProp.InsertArrayElementAtIndex(0);
            tagsProp.GetArrayElementAtIndex(0).stringValue = tagName;
            tagManager.ApplyModifiedProperties();
            
            Debug.Log($"Created new tag: {tagName}");
        }
    }
}
#endif