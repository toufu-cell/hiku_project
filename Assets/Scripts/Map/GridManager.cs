using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

namespace HikuProject.Map
{
    public class GridManager : MonoBehaviour
    {
        private static GridManager _instance;
        public static GridManager Instance => _instance;
        
        [Header("Grid Settings")]
        public Grid grid;
        public Tilemap floorTilemap;
        public Tilemap wallTilemap;
        public Tilemap objectTilemap;
        
        [Header("Grid Properties")]
        public int gridWidth = 40;  // マップの幅を拡大
        public int gridHeight = 30;  // マップの高さを拡大
        
        private HashSet<Vector3Int> walkableTiles = new HashSet<Vector3Int>();
        private HashSet<Vector3Int> occupiedTiles = new HashSet<Vector3Int>();
        
        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            
            _instance = this;
            
            if (grid == null)
                grid = GetComponent<Grid>();
        }
        
        private void Start()
        {
            InitializeWalkableGrid();
        }
        
        private void InitializeWalkableGrid()
        {
            // デバッグ：現在の設定値を表示
            Debug.Log($"[GridManager] Initializing grid with size: {gridWidth}x{gridHeight}");
            
            // Tilemapが設定されていない場合は、デフォルトのグリッドを作成
            if (floorTilemap == null)
            {
                Debug.LogWarning("Floor tilemap not assigned! Creating default walkable grid for testing.");
                CreateDefaultWalkableGrid();
                return;
            }
            
            if (wallTilemap == null)
            {
                Debug.LogWarning("Wall tilemap not assigned! Treating all floor tiles as walkable.");
            }
            
            // CompressBounds()を使用して実際にタイルが存在する範囲を取得
            floorTilemap.CompressBounds();
            BoundsInt bounds = floorTilemap.cellBounds;
            
            // デバッグ情報を追加
            Debug.Log($"Floor tilemap bounds: {bounds} (size: {bounds.size})");
            Debug.Log($"Floor tilemap origin: {floorTilemap.origin}, size: {floorTilemap.size}");
            
            // すべてのタイルを取得して確認
            TileBase[] allTiles = floorTilemap.GetTilesBlock(bounds);
            int tileCount = 0;
            for (int i = 0; i < allTiles.Length; i++)
            {
                if (allTiles[i] != null) tileCount++;
            }
            Debug.Log($"Total tiles found in floor tilemap: {tileCount}");
            
            // boundsが空の場合もデフォルトグリッドを作成
            if (bounds.size.x == 0 || bounds.size.y == 0 || tileCount == 0)
            {
                Debug.LogWarning("Floor tilemap is empty! No tiles have been painted on it.");
                Debug.LogWarning("Please use the Tile Palette to paint tiles on the Floor tilemap, or the default grid will be used.");
                CreateDefaultWalkableGrid();
                return;
            }
            
            // タイルをスキャンして歩行可能なタイルを追加（<= を使用して境界を含める）
            for (int x = bounds.xMin; x <= bounds.xMax; x++)
            {
                for (int y = bounds.yMin; y <= bounds.yMax; y++)
                {
                    Vector3Int cellPosition = new Vector3Int(x, y, 0);
                    TileBase floorTile = floorTilemap.GetTile(cellPosition);
                    
                    if (floorTile != null)
                    {
                        // 壁タイルマップがない場合、または壁タイルがない場合は歩行可能
                        if (wallTilemap == null || !wallTilemap.HasTile(cellPosition))
                        {
                            walkableTiles.Add(cellPosition);
                        }
                    }
                }
            }
            
            // 歩行可能なタイルが見つからない場合もデフォルトグリッドを作成
            if (walkableTiles.Count == 0)
            {
                Debug.LogWarning("No walkable tiles found! Creating default walkable grid for testing.");
                CreateDefaultWalkableGrid();
            }
            else
            {
                Debug.Log($"Initialized {walkableTiles.Count} walkable tiles from tilemap");
                // 最初の数個の歩行可能タイルを表示
                int displayCount = 0;
                foreach (Vector3Int tile in walkableTiles)
                {
                    Debug.Log($"Walkable tile: {tile}");
                    displayCount++;
                    if (displayCount >= 5) break;
                }
            }
        }
        
        // テスト用のデフォルトグリッドを作成
        private void CreateDefaultWalkableGrid()
        {
            int halfWidth = gridWidth / 2;
            int halfHeight = gridHeight / 2;
            
            // グリッドの中心を(0,0)として、周辺にタイルを配置
            for (int x = -halfWidth; x < halfWidth; x++)
            {
                for (int y = -halfHeight; y < halfHeight; y++)
                {
                    Vector3Int cellPosition = new Vector3Int(x, y, 0);
                    
                    // 境界に壁を作る（オプション）- 外周2マス分を壁にする
                    bool isWall = (x <= -halfWidth + 1 || x >= halfWidth - 2 || 
                                 y <= -halfHeight + 1 || y >= halfHeight - 2);
                    
                    if (!isWall)
                    {
                        walkableTiles.Add(cellPosition);
                    }
                }
            }
            
            Debug.Log($"Created default walkable grid: {gridWidth}x{gridHeight} with {walkableTiles.Count} walkable tiles");
            Debug.Log($"Walkable area: X from {-halfWidth + 2} to {halfWidth - 3}, Y from {-halfHeight + 2} to {halfHeight - 3}");
        }
        
        public bool IsWalkable(Vector3Int gridPosition)
        {
            // フロアタイルマップが設定されている場合は、フロアタイルの存在で判定
            if (floorTilemap != null)
            {
                bool hasFloorTile = floorTilemap.HasTile(gridPosition);
                bool hasWallTile = wallTilemap != null && wallTilemap.HasTile(gridPosition);
                bool isOccupied = occupiedTiles.Contains(gridPosition);
                
                return hasFloorTile && !hasWallTile && !isOccupied;
            }
            
            // フロアタイルマップがない場合は従来のHashSet方式
            return walkableTiles.Contains(gridPosition) && !occupiedTiles.Contains(gridPosition);
        }
        
        public bool IsWalkable(Vector3 worldPosition)
        {
            Vector3Int gridPosition = WorldToGrid(worldPosition);
            return IsWalkable(gridPosition);
        }
        
        public Vector3Int WorldToGrid(Vector3 worldPosition)
        {
            return grid.WorldToCell(worldPosition);
        }
        
        public Vector3 GridToWorld(Vector3Int gridPosition)
        {
            return grid.GetCellCenterWorld(gridPosition);
        }
        
        public void SetOccupied(Vector3Int gridPosition, bool occupied)
        {
            if (occupied)
                occupiedTiles.Add(gridPosition);
            else
                occupiedTiles.Remove(gridPosition);
        }
        
        public List<Vector3Int> GetNeighbors(Vector3Int position)
        {
            List<Vector3Int> neighbors = new List<Vector3Int>();
            
            Vector3Int[] directions = {
                Vector3Int.up,
                Vector3Int.down,
                Vector3Int.left,
                Vector3Int.right
            };
            
            foreach (var dir in directions)
            {
                Vector3Int neighborPos = position + dir;
                if (IsWalkable(neighborPos))
                {
                    neighbors.Add(neighborPos);
                }
            }
            
            return neighbors;
        }
        
        public Vector3Int GetRandomWalkablePosition()
        {
            if (walkableTiles.Count == 0)
                return Vector3Int.zero;
            
            List<Vector3Int> walkableList = new List<Vector3Int>(walkableTiles);
            return walkableList[Random.Range(0, walkableList.Count)];
        }
        
        // デバッグ用のGizmos描画
        private void OnDrawGizmos()
        {
            if (!Application.isPlaying) return;
            
            // 歩行可能なタイルを緑で表示
            Gizmos.color = new Color(0, 1, 0, 0.3f);
            foreach (var tile in walkableTiles)
            {
                Vector3 worldPos = GridToWorld(tile);
                Gizmos.DrawCube(worldPos, Vector3.one * 0.9f);
            }
            
            // 占有されているタイルを赤で表示
            Gizmos.color = new Color(1, 0, 0, 0.5f);
            foreach (var tile in occupiedTiles)
            {
                Vector3 worldPos = GridToWorld(tile);
                Gizmos.DrawCube(worldPos, Vector3.one * 0.8f);
            }
        }
    }
}