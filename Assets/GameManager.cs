using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("Game State")]
    public int score = 0;
    public int coins = 0;
    public bool isGameOver = false;
    public bool isPaused = false;
    
    public static GameManager instance;
    
    void Awake()
    {
        // Singleton pattern - only one GameManager
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    void Start()
    {
        Debug.Log("Game Manager Ready!");
        StartGame();
    }
    
    public void StartGame()
    {
        isGameOver = false;
        score = 0;
        Debug.Log("Game Started! Drive!");
    }
    
    public void GameOver()
    {
        isGameOver = true;
        Debug.Log("Game Over! Score: " + score);
        // Restart after 2 seconds
        Invoke("RestartGame", 2f);
    }
    
    public void AddScore(int points)
    {
        score += points;
        Debug.Log("Score: " + score);
    }
    
    public void AddCoins(int amount)
    {
        coins += amount;
        Debug.Log("Coins: " + coins);
    }
    
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    
    public void PauseGame()
    {
        isPaused = !isPaused;
        Time.timeScale = isPaused ? 0 : 1;
    }
}