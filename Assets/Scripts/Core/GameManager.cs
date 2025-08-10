using UnityEngine;
using UnityEngine.SceneManagement;

namespace HikuProject.Core
{
    public class GameManager : MonoBehaviour
    {
        private static GameManager _instance;
        public static GameManager Instance => _instance;

        [Header("Game State")]
        public GameState currentState = GameState.Playing;
        
        [Header("Level Settings")]
        public int currentLevel = 1;
        public int maxGadgets = 2;
        public int robotCount = 1;
        
        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }
        
        private void Start()
        {
            InitializeGame();
        }
        
        private void InitializeGame()
        {
            currentState = GameState.Playing;
            UpdateLevelSettings();
        }
        
        private void UpdateLevelSettings()
        {
            switch (currentLevel)
            {
                case 1:
                    robotCount = 1;
                    maxGadgets = 2;
                    break;
                case 2:
                    robotCount = 2;
                    maxGadgets = 2;
                    break;
                case 3:
                    robotCount = 3;
                    maxGadgets = 3;
                    break;
            }
        }
        
        public void OnPlayerReachedGoal()
        {
            currentState = GameState.Victory;
            Debug.Log($"Level {currentLevel} Clear!");
            
            // UI表示（将来的にUIManagerで処理）
            ShowVictoryMessage();
            
            // 少し遅延してから次のレベルへ
            Invoke(nameof(LoadNextLevel), 3f);
        }
        
        private void ShowVictoryMessage()
        {
            Debug.Log("🎉 ゴール到達！レベルクリア！");
        }
        
        public void OnPlayerCaught()
        {
            currentState = GameState.GameOver;
            Debug.Log("Game Over - Player was caught!");
            
            Invoke(nameof(RestartLevel), 2f);
        }
        
        private void LoadNextLevel()
        {
            currentLevel++;
            if (currentLevel > 3)
            {
                Debug.Log("All levels completed!");
                currentLevel = 1;
            }
            
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            InitializeGame();
        }
        
        private void RestartLevel()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            InitializeGame();
        }
    }
    
    public enum GameState
    {
        Playing,
        Paused,
        Victory,
        GameOver
    }
}