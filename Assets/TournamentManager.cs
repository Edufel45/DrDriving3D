using UnityEngine;
using System.Collections.Generic;

public class TournamentManager : MonoBehaviour
{
    [Header("🏆 Tournament")]
    public int entryFee = 200;
    public int firstPrize = 1000;
    public int secondPrize = 500;
    public int thirdPrize = 250;
    
    [System.Serializable]
    public class Bracket
    {
        public List<string> players = new List<string>();
        public List<string> winners = new List<string>();
        public int round = 1;
    }
    
    private Bracket bracket;
    private bool isRegistered = false;
    
    void Start()
    {
        Debug.Log("🏆 Tournament ready! Press 'T' to enter");
    }
    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.T) && !isRegistered)
            RegisterForTournament();
    }
    
    void RegisterForTournament()
    {
        if (GameManager.instance.coins < entryFee)
        {
            Debug.Log($"Need {entryFee} coins!");
            return;
        }
        
        GameManager.instance.coins -= entryFee;
        isRegistered = true;
        
        if (bracket == null) bracket = new Bracket();
        bracket.players.Add("Player" + bracket.players.Count);
        
        Debug.Log($"🏆 Registered! Players: {bracket.players.Count}/8");
        
        if (bracket.players.Count >= 4)
        {
            FillWithAI();
            StartBracket();
        }
    }
    
    void FillWithAI()
    {
        while (bracket.players.Count < 8)
            bracket.players.Add($"AI_Racer_{bracket.players.Count}");
    }
    
    void StartBracket()
    {
        Debug.Log("=== TOURNAMENT BRACKET ===");
        for (int i = 0; i < 4; i++)
        {
            Debug.Log($"Match {i+1}: {bracket.players[i*2]} vs {bracket.players[i*2+1]}");
        }
    }
    
    public void ReportWin(string winner)
    {
        bracket.winners.Add(winner);
        
        if (bracket.winners.Count == 4 && bracket.round == 1)
        {
            bracket.round = 2;
            Debug.Log("=== SEMI-FINALS ===");
        }
        else if (bracket.winners.Count == 6 && bracket.round == 2)
        {
            Debug.Log("=== FINALS ===");
        }
    }
    
    public void AwardPrize(int position)
    {
        int prize = position == 1 ? firstPrize : position == 2 ? secondPrize : thirdPrize;
        GameManager.instance.coins += prize;
        Debug.Log($"🏆 Place #{position}! Won {prize} coins!");
    }
}