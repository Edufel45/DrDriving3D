using UnityEngine;
using System.Collections.Generic;

public class MissionManager : MonoBehaviour
{
    [System.Serializable]
    public class Mission
    {
        public string name;
        public string description;
        public int targetScore;
        public int timeLimit; // seconds
        public int reward;
        public bool isCompleted;
    }
    
    [Header("Missions")]
    public List<Mission> missions;
    public Mission currentMission;
    
    [Header("Timer")]
    public float timeRemaining;
    public bool isTimed = false;
    
    private GameManager gameManager;
    
    void Start()
    {
        gameManager = GameManager.instance;
        CreateMissions();
        StartNewMission();
    }
    
    void CreateMissions()
    {
        missions = new List<Mission>();
        
        // Mission 1: Basic Driving
        Mission m1 = new Mission();
        m1.name = "First Drive";
        m1.description = "Drive 100 meters without crashing!";
        m1.targetScore = 100;
        m1.timeLimit = 60;
        m1.reward = 50;
        missions.Add(m1);
        
        // Mission 2: Speed Run
        Mission m2 = new Mission();
        m2.name = "Speed Demon";
        m2.description = "Drive 200 meters in 30 seconds!";
        m2.targetScore = 200;
        m2.timeLimit = 30;
        m2.reward = 100;
        missions.Add(m2);
        
        // Mission 3: Traffic Dodger
        Mission m3 = new Mission();
        m3.name = "Traffic Dodger";
        m3.description = "Navigate through traffic for 150 meters!";
        m3.targetScore = 150;
        m3.timeLimit = 45;
        m3.reward = 150;
        missions.Add(m3);
    }
    
    void Update()
    {
        if (isTimed)
        {
            timeRemaining -= Time.deltaTime;
            
            if (timeRemaining <= 0)
            {
                Debug.Log("Time's up!");
                gameManager.GameOver();
            }
        }
        
        // Check mission completion
        if (currentMission != null && !currentMission.isCompleted)
        {
            if (gameManager.score >= currentMission.targetScore)
            {
                CompleteMission();
            }
        }
    }
    
    public void StartNewMission()
    {
        if (missions.Count > 0)
        {
            currentMission = missions[0];
            timeRemaining = currentMission.timeLimit;
            isTimed = true;
            Debug.Log("New Mission: " + currentMission.name);
            Debug.Log(currentMission.description);
        }
    }
    
    void CompleteMission()
    {
        currentMission.isCompleted = true;
        isTimed = false;
        gameManager.AddCoins(currentMission.reward);
        Debug.Log("MISSION COMPLETE! Earned " + currentMission.reward + " coins!");
        
        // Load next mission
        missions.RemoveAt(0);
        if (missions.Count > 0)
        {
            Invoke("StartNewMission", 2f);
        }
        else
        {
            Debug.Log("ALL MISSIONS COMPLETE! You're the best driver!");
        }
    }
}