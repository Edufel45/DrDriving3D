using UnityEngine;

public class SaveLoadManager : MonoBehaviour
{
    private string coinKey = "TotalCoins";
    private string highScoreKey = "HighScore";
    private string carUnlockedKey = "CarsUnlocked";
    
    void Start()
    {
        LoadGame();
    }
    
    public void SaveGame()
    {
        // Save coins
        PlayerPrefs.SetInt(coinKey, GameManager.instance.coins);
        
        // Save high score
        if (GameManager.instance.score > GetHighScore())
        {
            PlayerPrefs.SetInt(highScoreKey, GameManager.instance.score);
        }
        
        PlayerPrefs.Save();
        Debug.Log("Game saved!");
    }
    
    public void LoadGame()
    {
        if (PlayerPrefs.HasKey(coinKey))
        {
            int savedCoins = PlayerPrefs.GetInt(coinKey);
            GameManager.instance.coins = savedCoins;
            Debug.Log("Loaded coins: " + savedCoins);
        }
        
        Debug.Log("High Score: " + GetHighScore());
    }
    
    public int GetHighScore()
    {
        return PlayerPrefs.GetInt(highScoreKey, 0);
    }
    
    public void ResetProgress()
    {
        PlayerPrefs.DeleteAll();
        Debug.Log("All progress reset!");
    }
    
    void OnApplicationQuit()
    {
        SaveGame();
    }
}