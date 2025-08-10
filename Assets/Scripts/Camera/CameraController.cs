using UnityEngine;

namespace HikuProject.Camera
{
    public class CameraController : MonoBehaviour
    {
        [Header("Camera Settings")]
        [SerializeField] private float orthographicSize = 10f;  // カメラの視野サイズ
        [SerializeField] private bool followPlayer = false;      // プレイヤーを追従するか
        [SerializeField] private float smoothSpeed = 5f;        // 追従の滑らかさ
        
        private Transform playerTransform;
        private UnityEngine.Camera mainCamera;
        
        private void Awake()
        {
            mainCamera = GetComponent<UnityEngine.Camera>();
            if (mainCamera != null)
            {
                mainCamera.orthographicSize = orthographicSize;
            }
        }
        
        private void Start()
        {
            // プレイヤーを見つける
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerTransform = player.transform;
            }
            
            // カメラの初期位置を設定（マップの中心）
            if (!followPlayer)
            {
                transform.position = new Vector3(0, 0, -10);
            }
        }
        
        private void LateUpdate()
        {
            if (followPlayer && playerTransform != null)
            {
                Vector3 targetPosition = new Vector3(
                    playerTransform.position.x,
                    playerTransform.position.y,
                    transform.position.z  // Z座標は維持
                );
                
                transform.position = Vector3.Lerp(
                    transform.position,
                    targetPosition,
                    smoothSpeed * Time.deltaTime
                );
            }
        }
        
        // エディタから呼び出せるメソッド
        public void SetOrthographicSize(float size)
        {
            orthographicSize = size;
            if (mainCamera != null)
            {
                mainCamera.orthographicSize = size;
            }
        }
    }
}