using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    
    [Header("Game Settings")]
    [SerializeField] private float initialGameSpeed = 15f;
    [SerializeField] private float maxGameSpeed = 50f;
    [SerializeField] private float speedIncreaseRate = 0.5f;
    [SerializeField] private float speedIncreaseInterval = 10f;
    
    [Header("Scoring")]
    [SerializeField] private float scoreMultiplier = 10f;
    
    private PlayerController playerController;
    private UIManager uiManager;
    private ObstacleSpawner obstacleSpawner;
    
    private float currentGameSpeed;
    private float gameDistance = 0f;
    private int score = 0;
    private int coinsCollected = 0;
    private float timeSinceLastSpeedIncrease = 0f;
    private bool isGameOver = false;
    private bool isPaused = false;
    
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    
    private void Start()
    {
        playerController = FindObjectOfType<PlayerController>();
        uiManager = FindObjectOfType<UIManager>();
        obstacleSpawner = FindObjectOfType<ObstacleSpawner>();
        
        currentGameSpeed = initialGameSpeed;
        
        if (obstacleSpawner != null)
        {
            obstacleSpawner.SetGameSpeed(currentGameSpeed);
        }
    }
    
    private void Update()
    {
        if (isGameOver || isPaused) return;
        
        // Update game distance and score
        gameDistance += currentGameSpeed * Time.deltaTime;
        score = Mathf.RoundToInt(gameDistance * scoreMultiplier);
        
        // Update UI
        if (uiManager != null)
        {
            uiManager.UpdateScore(score);
            uiManager.UpdateSpeed(Mathf.RoundToInt(currentGameSpeed));
        }
        
        // Increase speed over time
        timeSinceLastSpeedIncrease += Time.deltaTime;
        if (timeSinceLastSpeedIncrease >= speedIncreaseInterval)
        {
            IncreaseSpeed();
            timeSinceLastSpeedIncrease = 0f;
        }
        
        // Handle pause input
        if (Input.GetKeyDown(KeyCode.Space))
        {
            TogglePause();
        }
    }
    
    private void IncreaseSpeed()
    {
        if (currentGameSpeed < maxGameSpeed)
        {
            currentGameSpeed = Mathf.Min(currentGameSpeed + speedIncreaseRate, maxGameSpeed);
            
            if (obstacleSpawner != null)
            {
                obstacleSpawner.SetGameSpeed(currentGameSpeed);
            }
        }
    }
    
    public void OnPlayerCollision()
    {
        isGameOver = true;
        playerController.DisableMovement();
        
        if (uiManager != null)
        {
            uiManager.ShowGameOverScreen(score);
        }
    }
    
    public void AddCoins(int amount)
    {
        coinsCollected += amount;
        
        if (uiManager != null)
        {
            uiManager.UpdateCoins(coinsCollected);
        }
    }
    
    public void TogglePause()
    {
        isPaused = !isPaused;
        Time.timeScale = isPaused ? 0f : 1f;
        
        if (uiManager != null)
        {
            uiManager.SetPauseUI(isPaused);
        }
    }
    
    public void RestartGame()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }
    
    public void QuitGame()
    {
        Time.timeScale = 1f;
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
    
    public float GetGameSpeed()
    {
        return currentGameSpeed;
    }
    
    public int GetScore()
    {
        return score;
    }
    
    public int GetCoinsCollected()
    {
        return coinsCollected;
    }
    
    public bool IsGameOver()
    {
        return isGameOver;
    }
}
