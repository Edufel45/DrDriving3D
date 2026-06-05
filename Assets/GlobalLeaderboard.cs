using UnityEngine;
using System.Collections.Generic;

public class GlobalLeaderboard : MonoBehaviour
{
    [System.Serializable]
    public class Entry
    {
        public string name;
        public int score;
        public int rank;
        public float bestTime;
        public string country;
    }
    
    private List<Entry> leaderboard = new List<Entry>();
    
    void Start()
    {
        LoadLeaderboard();
        Debug.Log("🌍 Leaderboard ready! Press 'L' to view");
    }
    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.L)) ShowLeaderboard();
    }
    
    public void SubmitScore(string name, int score, float time)
    {
        leaderboard.Add(new Entry { name = name, score = score, bestTime = time, 
            country = new[]{"🇺🇸","🇬🇧","🇧🇷","🇮🇳","🇯🇵","🇩🇪","🇫🇷","🇰🇷"}[Random.Range(0,8)] });
        
        leaderboard.Sort((a, b) => b.score.CompareTo(a.score));
        
        for (int i = 0; i < leaderboard.Count; i++)
            leaderboard[i].rank = i + 1;
        
        if (leaderboard.Count > 100)
            leaderboard.RemoveRange(100, leaderboard.Count - 100);
        
        SaveLeaderboard();
        Debug.Log($"📊 Submitted! Rank: #{leaderboard.Find(e => e.name == name).rank}");
    }
    
    void ShowLeaderboard()
    {
        Debug.Log("=== 🌍 TOP 10 GLOBAL ===");
        for (int i = 0; i < Mathf.Min(10, leaderboard.Count); i++)
            Debug.Log($"{leaderboard[i].rank}. {leaderboard[i].country} {leaderboard[i].name} - {leaderboard[i].score}pts");
    }
    
    void SaveLeaderboard()
    {
        PlayerPrefs.SetString("Leaderboard", JsonUtility.ToJson(leaderboard));
        PlayerPrefs.Save();
    }
    
    void LoadLeaderboard()
    {
        string json = PlayerPrefs.GetString("Leaderboard", "");
        if (!string.IsNullOrEmpty(json))
            leaderboard = JsonUtility.FromJson<List<Entry>>(json);
    }
}