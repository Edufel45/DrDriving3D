using UnityEngine;

public class BettingSystem : MonoBehaviour
{
    [Header("💰 Betting System")]
    public int minimumBet = 50;
    public int maximumBet = 5000;
    public int currentBet = 0;
    public int opponentBet = 0;
    public int totalPot = 0;
    public bool betsLocked = false;
    
    void Start()
    {
        Debug.Log("💰 Betting ready! Press 'B' to place bet");
    }
    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.B) && !betsLocked)
        {
            PlaceBet(100);
        }
    }
    
    public void PlaceBet(int amount)
    {
        if (betsLocked) { Debug.Log("Bets locked!"); return; }
        if (amount < minimumBet || amount > maximumBet) 
        { 
            Debug.Log($"Bet {minimumBet}-{maximumBet} coins!"); 
            return; 
        }
        if (GameManager.instance.coins < amount) 
        { 
            Debug.Log("Not enough coins!"); 
            return; 
        }
        
        GameManager.instance.coins -= amount;
        currentBet = amount;
        totalPot += amount;
        
        Debug.Log($"💰 Bet: {amount} coins | Pot: {totalPot} coins");
        
        if (currentBet > 0 && opponentBet > 0)
        {
            LockBets();
        }
    }
    
    public void SetOpponentBet(int amount)
    {
        opponentBet = amount;
        totalPot += amount;
        
        if (currentBet > 0 && opponentBet > 0)
        {
            LockBets();
        }
    }
    
    void LockBets()
    {
        betsLocked = true;
        Debug.Log($"🔒 Bets locked! Pot: {totalPot} coins - Winner takes all!");
    }
    
    public void PayWinner(bool isPlayerWinner)
    {
        if (isPlayerWinner)
        {
            GameManager.instance.coins += totalPot;
            Debug.Log($"🎉 YOU WIN {totalPot} coins!");
        }
        else
        {
            Debug.Log($"😢 You lost {currentBet} coins");
        }
        
        currentBet = 0;
        opponentBet = 0;
        totalPot = 0;
        betsLocked = false;
    }
}