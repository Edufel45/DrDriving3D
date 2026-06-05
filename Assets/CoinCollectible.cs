using UnityEngine;

public class CoinCollectible : MonoBehaviour
{
    [Header("Coin Settings")]
    public int coinValue = 10;
    public float rotateSpeed = 100f;
    public float bobSpeed = 2f;
    public float bobAmount = 0.5f;
    
    private Vector3 startPosition;
    
    void Start()
    {
        startPosition = transform.position;
        // Make coin spin
        GetComponent<Collider>().isTrigger = true;
    }
    
    void Update()
    {
        // Rotate coin
        transform.Rotate(Vector3.up * rotateSpeed * Time.deltaTime);
        
        // Bob up and down
        Vector3 newPosition = startPosition;
        newPosition.y += Mathf.Sin(Time.time * bobSpeed) * bobAmount;
        transform.position = newPosition;
    }
    
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Collect();
        }
    }
    
    void Collect()
    {
        GameManager.instance.AddCoins(coinValue);
        Debug.Log("Coin collected! +" + coinValue);
        
        // Play collection effect (optional)
        Destroy(gameObject);
    }
}