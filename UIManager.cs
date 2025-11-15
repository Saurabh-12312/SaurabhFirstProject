using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("In-Game UI")]
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI speedText;
    [SerializeField] private TextMeshProUGUI coinsText;
    
    [Header("Game Over UI")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TextMeshProUGUI finalScoreText;
    [SerializeField] private TextMeshProUGUI finalCoinsText;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button quitButton;
    
    [Header("Pause UI")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button pauseQuitButton;
    
    private GameManager gameManager;
    
    private void Start()
    {
        gameManager = GameManager.Instance;
        
        // Initialize UI
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
        if (pausePanel != null)
            pausePanel.SetActive(false);
        
        // Setup button listeners
        if (restartButton != null)
            restartButton.onClick.AddListener(() => gameManager.RestartGame());
        if (quitButton != null)
            quitButton.onClick.AddListener(() => gameManager.QuitGame());
        if (resumeButton != null)
            resumeButton.onClick.AddListener(() => gameManager.TogglePause());
        if (pauseQuitButton != null)
            pauseQuitButton.onClick.AddListener(() => gameManager.QuitGame());
    }
    
    public void UpdateScore(int score)
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score.ToString();
    }
    
    public void UpdateSpeed(int speed)
    {
        if (speedText != null)
            speedText.text = "Speed: " + speed.ToString() + " km/h";
    }
    
    public void UpdateCoins(int coins)
    {
        if (coinsText != null)
            coinsText.text = "Coins: " + coins.ToString();
    }
    
    public void ShowGameOverScreen(int finalScore)
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            
            if (finalScoreText != null)
                finalScoreText.text = "Final Score: " + finalScore.ToString();
            
            if (finalCoinsText != null)
                finalCoinsText.text = "Coins Collected: " + gameManager.GetCoinsCollected().ToString();
            
            // Save high score
            SaveHighScore(finalScore);
        }
    }
    
    public void SetPauseUI(bool isPaused)
    {
        if (pausePanel != null)
            pausePanel.SetActive(isPaused);
    }
    
    private void SaveHighScore(int score)
    {
        int currentHighScore = PlayerPrefs.GetInt("HighScore", 0);
        if (score > currentHighScore)
        {
            PlayerPrefs.SetInt("HighScore", score);
            PlayerPrefs.Save();
            Debug.Log("New High Score: " + score);
        }
    }
    
    public int GetHighScore()
    {
        return PlayerPrefs.GetInt("HighScore", 0);
    }
}
