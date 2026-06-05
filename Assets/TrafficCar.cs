using UnityEngine;

public class TrafficCar : MonoBehaviour
{
    [Header("Traffic Settings")]
    public float speed = 8f;
    public float waypointRadius = 2f;
    public Transform[] waypoints;
    
    private int currentWaypoint = 0;
    private Rigidbody rb;
    
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        
        if (waypoints.Length == 0)
        {
            Debug.LogWarning("Traffic car needs waypoints! Going straight.");
        }
    }
    
    void Update()
    {
        MoveCar();
    }
    
    void MoveCar()
    {
        if (waypoints.Length > 0)
        {
            // Move towards waypoint
            Vector3 direction = waypoints[currentWaypoint].position - transform.position;
            transform.Translate(Vector3.forward * speed * Time.deltaTime);
            
            // Rotate towards waypoint
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 3f * Time.deltaTime);
            
            // Check if reached waypoint
            if (direction.magnitude < waypointRadius)
            {
                currentWaypoint = (currentWaypoint + 1) % waypoints.Length;
            }
        }
        else
        {
            // Just go straight
            transform.Translate(Vector3.forward * speed * Time.deltaTime);
        }
    }
    
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("CRASH! Player hit traffic car!");
            GameManager.instance.GameOver();
        }
    }
}