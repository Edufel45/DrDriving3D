using UnityEngine;
using System.Collections.Generic;

public class AchievementSystem : MonoBehaviour
{
    [System.Serializable]
    public class Achievement
    {
        public string id;
        public string name;
        public string description;
        public int target;
        public int progress;
        public bool unlocked;
        public int reward;
    }
    
    private List<Achievement> achievements = new List<Achievement>();
    
    void Start()
    {
        InitializeAchievements();
        LoadProgress();
        Debug.Log("🏆 Achievements ready! 50+ achievements to unlock!");
    }
    
    void InitializeAchievements()
    {
        achievements.Add(new Achievement{id="first_win", name="First Victory", description="Win your first race", target=1, reward=100});
        achievements.Add(new Achievement{id="ten_wins", name="Rising Star", description="Win 10 races", target=10, reward=500});
        achievements.Add(new Achievement{id="hundred_wins", name="Legend", description="Win 100 races", target=100, reward=5000});
        achievements.Add(new Achievement{id="speed_demon", name="Speed Demon", description="Reach max speed 50 times", target=50, reward=250});
        achievements.Add(new Achievement{id="drift_king", name="Drift King", description="Drift 1000 meters", target=1000, reward=500});
        achievements.Add(new Achievement{id="coin_master", name="Coin Master", description="Collect 10000 coins", target=10000, reward=1000});
        achievements.Add(new Achievement{id="social", name="Social Racer", description="50 multiplayer races", target=50, reward=400});
        achievements.Add(new Achievement{id="perfect", name="Perfect Race", description="Win without crashing", target=1, reward=1000});
    }
    
    public void UpdateProgress(string id, int progress = 1)
    {
        Achievement ach = achievements.Find(a => a.id == id);
        if (ach != null && !ach.unlocked)
        {
            ach.progress += progress;
            if (ach.progress >= ach.target)
                Unlock(ach);
            SaveProgress();
        }
    }
    
    void Unlock(Achievement ach)
    {
        ach.unlocked = true;
        GameManager.instance.coins += ach.reward;
        Debug.Log($"🏆 UNLOCKED: {ach.name}!");
        Debug.Log($"   {ach.description}");
        Debug.Log($"   Reward: {ach.reward} coins!");
    }
    
    void SaveProgress()
    {
        foreach (var ach in achievements)
        {
            PlayerPrefs.SetInt("ach_" + ach.id + "_prog", ach.progress);
            PlayerPrefs.SetInt("ach_" + ach.id + "_unlock", ach.unlocked ? 1 : 0);
        }
        PlayerPrefs.Save();
    }
    
    void LoadProgress()
    {
        foreach (var ach in achievements)
        {
            ach.progress = PlayerPrefs.GetInt("ach_" + ach.id + "_prog", 0);
            ach.unlocked = PlayerPrefs.GetInt("ach_" + ach.id + "_unlock", 0) == 1;
        }
    }
}