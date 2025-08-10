#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

namespace HikuProject.Editor
{
    public class CollisionDebugger : EditorWindow
    {
        [MenuItem("Tools/Hiku Project/Collision Debugger")]
        public static void ShowWindow()
        {
            GetWindow<CollisionDebugger>("Collision Debugger");
        }
        
        private void OnGUI()
        {
            GUILayout.Label("Collision Debug Info", EditorStyles.boldLabel);
            GUILayout.Space(10);
            
            if (GUILayout.Button("Check Player Collider", GUILayout.Height(30)))
            {
                CheckPlayerCollider();
            }
            
            if (GUILayout.Button("Check Robot Colliders", GUILayout.Height(30)))
            {
                CheckRobotColliders();
            }
            
            if (GUILayout.Button("Check GameManager", GUILayout.Height(30)))
            {
                CheckGameManager();
            }
        }
        
        private void CheckPlayerCollider()
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player == null)
            {
                player = GameObject.Find("Player");
            }
            
            if (player == null)
            {
                Debug.LogError("Player not found!");
                return;
            }
            
            Debug.Log($"=== Player Info ===");
            Debug.Log($"Name: {player.name}");
            Debug.Log($"Tag: {player.tag}");
            Debug.Log($"Position: {player.transform.position}");
            Debug.Log($"Layer: {LayerMask.LayerToName(player.layer)} ({player.layer})");
            
            Collider2D collider = player.GetComponent<Collider2D>();
            if (collider != null)
            {
                Debug.Log($"Collider Type: {collider.GetType().Name}");
                Debug.Log($"Is Trigger: {collider.isTrigger}");
                Debug.Log($"Enabled: {collider.enabled}");
                Debug.Log($"Bounds: {collider.bounds}");
            }
            else
            {
                Debug.LogError("Player has no Collider2D!");
            }
        }
        
        private void CheckRobotColliders()
        {
            GameObject[] robots = GameObject.FindGameObjectsWithTag("Enemy");
            if (robots.Length == 0)
            {
                // Try finding by name
                robots = new GameObject[0];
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
            
            if (robots.Length == 0)
            {
                Debug.LogError("No robots found!");
                return;
            }
            
            Debug.Log($"=== Found {robots.Length} Robot(s) ===");
            
            foreach (GameObject robot in robots)
            {
                Debug.Log($"Robot Name: {robot.name}");
                Debug.Log($"Tag: {robot.tag}");
                Debug.Log($"Position: {robot.transform.position}");
                Debug.Log($"Layer: {LayerMask.LayerToName(robot.layer)} ({robot.layer})");
                
                Collider2D collider = robot.GetComponent<Collider2D>();
                if (collider != null)
                {
                    Debug.Log($"Collider Type: {collider.GetType().Name}");
                    Debug.Log($"Is Trigger: {collider.isTrigger}");
                    Debug.Log($"Enabled: {collider.enabled}");
                    Debug.Log($"Bounds: {collider.bounds}");
                }
                else
                {
                    Debug.LogError($"{robot.name} has no Collider2D!");
                }
                Debug.Log("---");
            }
        }
        
        private void CheckGameManager()
        {
            GameObject gm = GameObject.Find("GameManager");
            if (gm != null)
            {
                Debug.Log($"GameManager found: {gm.name}");
                var manager = gm.GetComponent<HikuProject.Core.GameManager>();
                if (manager != null)
                {
                    Debug.Log($"GameManager Instance: {HikuProject.Core.GameManager.Instance != null}");
                    Debug.Log($"Current State: {manager.currentState}");
                }
                else
                {
                    Debug.LogError("GameManager component not found!");
                }
            }
            else
            {
                Debug.LogError("GameManager GameObject not found!");
            }
        }
    }
}
#endif