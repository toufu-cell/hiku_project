using UnityEngine;
using HikuProject.Map;
using HikuProject.Core;

namespace HikuProject.Robot
{
    public class Robot : MonoBehaviour
    {
        [Header("Movement Settings")]
        [SerializeField] private float moveSpeed = 2f;
        
        [Header("Patrol Settings")]
        [SerializeField] private Vector3Int[] patrolPoints = new Vector3Int[4];
        [SerializeField] private float waitTime = 1f;
        
        private Vector3Int currentGridPosition;
        private Vector3Int targetGridPosition;
        private bool isMoving = false;
        private bool isWaiting = false;
        private float waitTimer = 0f;
        private int currentPatrolIndex = 0;
        
        private SpriteRenderer spriteRenderer;
        
        private void Awake()
{
    // 基本設定
    spriteRenderer = GetComponent<SpriteRenderer>();
    if (spriteRenderer != null)
    {
        spriteRenderer.color = Color.red;
        spriteRenderer.sortingOrder = 3;
    }
    
    // タグ設定（安全に）
    try
    {
        gameObject.tag = "Enemy";
    }
    catch (System.Exception)
    {
        Debug.LogWarning($"Enemy tag not found for {gameObject.name}. Robot collision detection will use name-based fallback.");
        // タグ設定に失敗してもロボットは動作する（PlayerControllerで名前ベースの判定を実装済み）
    }
    
    // コライダー設定
    CircleCollider2D robotCollider = GetComponent<CircleCollider2D>();
    if (robotCollider == null)
    {
        robotCollider = gameObject.AddComponent<CircleCollider2D>();
        robotCollider.isTrigger = true;
        robotCollider.radius = 0.4f;
    }
}
        
        private void Start()
        {
            // 現在位置を取得
            currentGridPosition = GridManager.Instance.WorldToGrid(transform.position);
            
            // デフォルト巡回ポイントを設定（現在位置を中心とした四角形）
            if (patrolPoints[0] == Vector3Int.zero)
            {
                SetupDefaultPatrolPoints();
            }
            
            // 最初のターゲットを設定
            SetNextPatrolTarget();
            
            Debug.Log($"Robot initialized at {currentGridPosition} with {patrolPoints.Length} patrol points");
        }
        
        private void SetupDefaultPatrolPoints()
        {
            Vector3Int basePos = currentGridPosition;
            patrolPoints[0] = basePos + new Vector3Int(0, 0, 0);   // 現在位置
            patrolPoints[1] = basePos + new Vector3Int(3, 0, 0);   // 右
            patrolPoints[2] = basePos + new Vector3Int(3, 3, 0);   // 右上
            patrolPoints[3] = basePos + new Vector3Int(0, 3, 0);   // 上
        }
        
        private void Update()
        {
            if (isWaiting)
            {
                HandleWaiting();
            }
            else if (isMoving)
            {
                HandleMovement();
            }
            else
            {
                SetNextPatrolTarget();
            }
        }
        
        private void HandleWaiting()
        {
            waitTimer += Time.deltaTime;
            if (waitTimer >= waitTime)
            {
                waitTimer = 0f;
                isWaiting = false;
                currentPatrolIndex = (currentPatrolIndex + 1) % patrolPoints.Length;
            }
        }
        
        private void HandleMovement()
        {
            Vector3 targetWorldPosition = GridManager.Instance.GridToWorld(targetGridPosition);
            transform.position = Vector3.MoveTowards(transform.position, targetWorldPosition, moveSpeed * Time.deltaTime);
            
            if (Vector3.Distance(transform.position, targetWorldPosition) < 0.01f)
            {
                transform.position = targetWorldPosition;
                currentGridPosition = targetGridPosition;
                isMoving = false;
                isWaiting = true;
            }
        }
        
        private void SetNextPatrolTarget()
        {
            if (patrolPoints.Length == 0) return;
            
            targetGridPosition = patrolPoints[currentPatrolIndex];
            
            // 目標位置が歩行可能かチェック
            if (GridManager.Instance.IsWalkable(targetGridPosition))
            {
                isMoving = true;
            }
            else
            {
                Debug.LogWarning($"Robot patrol point {targetGridPosition} is not walkable, skipping");
                currentPatrolIndex = (currentPatrolIndex + 1) % patrolPoints.Length;
                isWaiting = true;
            }
        }
        
        private void OnTriggerEnter2D(Collider2D other)
{
    Debug.Log($"[Robot] Trigger detected! Object: {other.name}, Tag: {other.tag}");
    
    // プレイヤーの検知（タグまたは名前で判定）
    bool isPlayer = other.CompareTag("Player") || other.name.Contains("Player");
    
    if (isPlayer)
    {
        Debug.Log("🚨 Robot caught the player!");
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnPlayerCaught();
        }
        else
        {
            Debug.LogError("GameManager.Instance is null!");
        }
    }
    else
    {
        Debug.Log($"[Robot] Object {other.name} is not a player (tag: {other.tag})");
    }
}
        
        // エディタから巡回ポイントを設定するためのメソッド
        public void SetPatrolPoints(Vector3Int[] newPatrolPoints)
        {
            patrolPoints = newPatrolPoints;
            currentPatrolIndex = 0;
        }
        
        // デバッグ用：現在の状態を取得
        public string GetCurrentState()
        {
            if (isWaiting) return "Waiting";
            if (isMoving) return "Moving";
            return "Idle";
        }
    }
}