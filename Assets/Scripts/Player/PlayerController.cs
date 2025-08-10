using UnityEngine;
using UnityEngine.InputSystem;
using HikuProject.Map;
using HikuProject.Core;

namespace HikuProject.Player
{
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement Settings")]
        public float moveSpeed = 5f;
        private Vector3Int currentGridPosition;
        private Vector3Int targetGridPosition;
        private bool isMoving = false;
        
        [Header("Visual Settings")]
        public Color playerColor = new Color(0.2f, 0.6f, 1f, 1f); // 青色デフォルト
        private SpriteRenderer spriteRenderer;
        
        [Header("Input")]
        private PlayerInput playerInput;
        private InputAction moveAction;
        
        private bool hasReachedGoal = false;
        
        private void Awake()
{
    playerInput = GetComponent<PlayerInput>();
    if (playerInput == null)
    {
        Debug.LogWarning("PlayerInput component not found. Please add it manually in the Unity Editor.");
    }
    
    // SpriteRendererを取得して色と描画順を設定
    spriteRenderer = GetComponent<SpriteRenderer>();
    if (spriteRenderer != null)
    {
        spriteRenderer.color = playerColor;
        
        // プレイヤーを前面に表示（タイルマップより前）
        spriteRenderer.sortingLayerName = "Default"; // または "Player" レイヤーを作成
        spriteRenderer.sortingOrder = 10; // タイルマップより大きい値に設定
    }
    
    // Collider2Dがない場合は追加（Triggerに設定）
    Collider2D playerCollider = GetComponent<Collider2D>();
    if (playerCollider == null)
    {
        CircleCollider2D circleCollider = gameObject.AddComponent<CircleCollider2D>();
        circleCollider.radius = 0.4f;
        circleCollider.isTrigger = true; // Triggerに設定
        Debug.Log("[Player] Added CircleCollider2D to Player as Trigger");
    }
    else
    {
        // 既存のColliderもTriggerに設定
        playerCollider.isTrigger = true;
        Debug.Log("[Player] Set existing Collider2D as Trigger");
    }
    
    // タグが設定されていない場合は設定
    if (!gameObject.CompareTag("Player"))
    {
        gameObject.tag = "Player";
        Debug.Log("[Player] Set Player tag");
    }
}
        
        private void Start()
{
    // GridManagerの存在確認
    if (GridManager.Instance == null)
    {
        Debug.LogError("[Player] GridManager.Instance is null! Make sure GridManager exists in the scene.");
        return;
    }
    
    // 現在の位置をグリッド座標に変換
    currentGridPosition = GridManager.Instance.WorldToGrid(transform.position);
    targetGridPosition = currentGridPosition;
    
    // ワールド座標をグリッド中心に合わせる
    transform.position = GridManager.Instance.GridToWorld(currentGridPosition);
    
    // 初期位置を占有状態にする
    GridManager.Instance.SetOccupied(currentGridPosition, true);
    
    Debug.Log($"Player initialized at grid position: {currentGridPosition}");
}
        
        private Vector3Int FindNearestWalkablePosition(Vector3Int startPos)
        {
            // 原点(0,0,0)から開始を試みる
            if (GridManager.Instance.IsWalkable(Vector3Int.zero))
            {
                return Vector3Int.zero;
            }
            
            // 螺旋状に検索して最寄りの歩行可能な位置を見つける
            int maxRadius = 20;
            for (int radius = 1; radius <= maxRadius; radius++)
            {
                for (int x = -radius; x <= radius; x++)
                {
                    for (int y = -radius; y <= radius; y++)
                    {
                        // 境界のみチェック（内側は既にチェック済み）
                        if (Mathf.Abs(x) == radius || Mathf.Abs(y) == radius)
                        {
                            Vector3Int checkPos = startPos + new Vector3Int(x, y, 0);
                            if (GridManager.Instance.IsWalkable(checkPos))
                            {
                                Debug.Log($"Found walkable position at {checkPos}");
                                return checkPos;
                            }
                        }
                    }
                }
            }
            
            // 歩行可能な位置が見つからない場合は、強制的に既知の歩行可能位置を返す
            Debug.LogError("No walkable position found! Using known walkable position.");
            return new Vector3Int(-19, -14, 0); // ログで確認された歩行可能位置
        }
        
        private void OnEnable()
        {
            if (playerInput != null)
            {
                moveAction = playerInput.actions["Move"];
                moveAction.performed += OnMove;
            }
        }
        
        private void OnDisable()
        {
            if (moveAction != null)
            {
                moveAction.performed -= OnMove;
            }
        }
        
        private void OnMove(InputAction.CallbackContext context)
        {
            if (isMoving || GameManager.Instance.currentState != GameState.Playing)
                return;
            
            Vector2 input = context.ReadValue<Vector2>();
            Vector3Int moveDirection = Vector3Int.zero;
            
            if (Mathf.Abs(input.x) > Mathf.Abs(input.y))
            {
                moveDirection = input.x > 0 ? Vector3Int.right : Vector3Int.left;
            }
            else if (Mathf.Abs(input.y) > 0.1f)
            {
                moveDirection = input.y > 0 ? Vector3Int.up : Vector3Int.down;
            }
            
            if (moveDirection != Vector3Int.zero)
            {
                TryMove(moveDirection);
            }
        }
        
        private void TryMove(Vector3Int direction)
        {
            Vector3Int newPosition = currentGridPosition + direction;
            
            if (GridManager.Instance.IsWalkable(newPosition))
            {
                targetGridPosition = newPosition;
                isMoving = true;
                
                GridManager.Instance.SetOccupied(currentGridPosition, false);
                GridManager.Instance.SetOccupied(targetGridPosition, true);
            }
            else
            {
                Debug.Log("Cannot move to: " + newPosition + " - tile is not walkable");
            }
        }
        
        private void Update()
{
    // GridManagerの存在確認
    if (GridManager.Instance == null)
    {
        Debug.LogError("[Player] GridManager.Instance is null! Make sure GridManager exists in the scene.");
        return;
    }
    
    if (isMoving)
    {
        Vector3 targetWorldPosition = GridManager.Instance.GridToWorld(targetGridPosition);
        transform.position = Vector3.MoveTowards(transform.position, targetWorldPosition, moveSpeed * Time.deltaTime);
        
        if (Vector3.Distance(transform.position, targetWorldPosition) < 0.01f)
        {
            transform.position = targetWorldPosition;
            currentGridPosition = targetGridPosition;
            isMoving = false;
        }
    }
    
    // ゴール検知（距離ベース - OnTriggerEnter2Dの代替）
    CheckGoalProximity();
    
    // ロボット検知（距離ベース - OnTriggerEnter2Dの代替）
    CheckRobotProximity();
    
    #if UNITY_EDITOR
    if (!isMoving && GameManager.Instance != null && GameManager.Instance.currentState == GameState.Playing)
    {
        HandleKeyboardInput();
    }
    #endif
}
        
        private void CheckGoalProximity()
        {
            GameObject goal = GameObject.FindGameObjectWithTag("Goal");
            if (goal != null)
            {
                float distance = Vector3.Distance(transform.position, goal.transform.position);
                if (distance < 1.5f) // 1.5ユニット以内でゴール判定（大きなゴールに合わせて調整）
                {
                    if (!hasReachedGoal) // 重複防止
                    {
                        hasReachedGoal = true;
                        Debug.Log("🎯 Goal reached via distance check!");
                        if (GameManager.Instance != null)
                        {
                            GameManager.Instance.OnPlayerReachedGoal();
                        }
                    }
                }
                else if (distance > 2.0f)
                {
                    hasReachedGoal = false; // リセット
                }
            }
        }

private bool hasCaughtByRobot = false;

private void CheckRobotProximity()
{
    // Enemyタグでロボットを検索
    GameObject[] robots = GameObject.FindGameObjectsWithTag("Enemy");
    
    // タグで見つからない場合は名前で検索
    if (robots.Length == 0)
    {
        // 名前ベースでロボットを検索
        for (int i = 1; i <= 10; i++)
        {
            GameObject robot = GameObject.Find($"Robot_{i}");
            if (robot != null)
            {
                System.Array.Resize(ref robots, robots.Length + 1);
                robots[robots.Length - 1] = robot;
            }
        }
    }
    
    bool isNearRobot = false;
    
    foreach (GameObject robot in robots)
    {
        if (robot != null)
        {
            float distance = Vector3.Distance(transform.position, robot.transform.position);
            if (distance < 1.2f) // 1.2ユニット以内でロボット接触判定
            {
                isNearRobot = true;
                if (!hasCaughtByRobot) // 重複防止
                {
                    hasCaughtByRobot = true;
                    Debug.Log($"🚨 Player caught by {robot.name} via distance check!");
                    if (GameManager.Instance != null)
                    {
                        GameManager.Instance.OnPlayerCaught();
                    }
                }
                break; // 一つのロボットに捕まったら終了
            }
        }
    }
    
    if (!isNearRobot && hasCaughtByRobot)
    {
        hasCaughtByRobot = false; // リセット（ロボットから離れた場合）
    }
}
        
        private void HandleKeyboardInput()
        {
            Vector3Int moveDirection = Vector3Int.zero;
            
            if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
                moveDirection = Vector3Int.up;
            else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
                moveDirection = Vector3Int.down;
            else if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
                moveDirection = Vector3Int.left;
            else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
                moveDirection = Vector3Int.right;
            
            if (moveDirection != Vector3Int.zero)
                TryMove(moveDirection);
        }
        
        private void OnTriggerEnter2D(Collider2D other)
{
    Debug.Log($"[Player] Trigger detected! Object: {other.name}, Tag: {other.tag}");
    
    if (other.CompareTag("Goal"))
    {
        Debug.Log("🎯 Player reached goal!");
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnPlayerReachedGoal();
        }
        else
        {
            Debug.LogError("GameManager not found!");
        }
    }
    else if (other.CompareTag("Enemy") || other.name.Contains("Robot"))
    {
        Debug.Log("🚨 Player caught by robot!");
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnPlayerCaught();
        }
        else
        {
            Debug.LogError("GameManager not found!");
        }
    }
    else
    {
        Debug.Log($"[Player] Object {other.name} with tag '{other.tag}' detected");
    }
}
        
        public Vector3Int GetCurrentGridPosition()
        {
            return currentGridPosition;
        }
    }
}