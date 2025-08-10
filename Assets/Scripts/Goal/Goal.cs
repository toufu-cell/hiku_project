using UnityEngine;
using HikuProject.Core;

namespace HikuProject.Goal
{
    public class Goal : MonoBehaviour
    {
        private void Awake()
        {
            // 基本設定
            SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                spriteRenderer.color = Color.green;
                spriteRenderer.sortingOrder = 5;
            }
            
            // タグ設定
            gameObject.tag = "Goal";
        }
        
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                Debug.Log("🎯 Goal reached!");
                
                // GameManagerに通知
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.OnPlayerReachedGoal();
                }
            }
        }
    }
}