using UnityEngine;
using System.Collections.Generic;
using System;

public class DailyChallenges : MonoBehaviour
{
    [System.Serializable]
    public class Challenge
    {
        public string id;
        public string description;
        public int target;
        public int progress;
        public int reward;
        public bool completed;
        public bool claimed;
    }
    
    private List<Challenge> dailyChallenges = new List<Challenge>();
    private DateTime lastUpdate;
    
    void Start()
    {
        LoadChallenges();
        if (lastUpdate.Date != DateTime.Now.Date)
            GenerateDailyChallenges();
        
        Debug.Log("📅 Daily challenges ready! New challenges every day!");
        ShowChallenges();
    }
    
    void GenerateDailyChallenges()
    {
        dailyChallenges.Clear();
        
        string[][] pool = {
            new[]{"win_3", "Win 3 races", "3", "200"},
            new[]{"drift_500", "Drift 500 meters", "500", "150"},
            new[]{"collect_50", "Collect 50 coins", "50", "100"},
            new[]{"nitro_10", "Use nitro 10 times", "10", "175"},
            new[]{"race_5", "Complete 5 races", "5", "125"},
            new[]{"multi_3", "3 multiplayer races", "3", "300"},
            new[]{"speed_5", "Reach 200 km/h 5 times", "5", "200"}
        };
        
        List<int> used = new List<int>();
        for (int i = 0; i < 5; i++)
        {
            int idx;
            do { idx = UnityEngine.Random.Range(0, pool.Length); } while (used.Contains(idx));
            used.Add(idx);
            
            dailyChallenges.Add(new Challenge {
                id = pool[idx][0],
                description = pool[idx][1],
                target = int.Parse(pool[idx][2]),
                reward = int.Parse(pool[idx][3])
            });
        }
        
        lastUpdate = DateTime.Now;
        SaveChallenges();
    }
    
    public void UpdateProgress(string id, int progress = 1)
    {
        Challenge ch = dailyChallenges.Find(c => c.id == id);
        if (ch != null && !ch.completed)
        {
            ch.progress += progress;
            if (ch.progress >= ch.target)
            {
                ch.completed = true;
                Debug.Log($"🎯 Complete: {ch.description}!");
            }
        }
    }
    
    public void ClaimReward(int index)
    {
        if (index < dailyChallenges.Count)
        {
            Challenge ch = dailyChallenges[index];
            if (ch.completed && !ch.claimed)
            {
                ch.claimed = true;
                GameManager.instance.coins += ch.reward;
                Debug.Log($"💰 Claimed {ch.reward} coins!");
            }
        }
    }
    
    void ShowChallenges()
    {
        Debug.Log("=== TODAY'S CHALLENGES ===");
        for (int i = 0; i < dailyChallenges.Count; i++)
        {
            string status = dailyChallenges[i].completed ? "✅" : "⬜";
            Debug.Log($"{status} {dailyChallenges[i].description} ({dailyChallenges[i].progress}/{dailyChallenges[i].target}) - {dailyChallenges[i].reward}💰");
        }
    }
    
    void SaveChallenges()
    {
        PlayerPrefs.SetString("LastUpdate", lastUpdate.ToString());
        PlayerPrefs.SetString("DailyChallenges", JsonUtility.ToJson(dailyChallenges));
        PlayerPrefs.Save();
    }
    
    void LoadChallenges()
    {
        string dateStr = PlayerPrefs.GetString("LastUpdate", DateTime.MinValue.ToString());
        DateTime.TryParse(dateStr, out lastUpdate);
        
        string json = PlayerPrefs.GetString("DailyChallenges", "");
        if (!string.IsNullOrEmpty(json))
            dailyChallenges = JsonUtility.FromJson<List<Challenge>>(json);
    }
}