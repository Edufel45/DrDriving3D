using UnityEngine;

public class RoadGenerator : MonoBehaviour
{
    [Header("Road Pieces")]
    public GameObject[] roadPrefabs;
    public int roadLength = 20;
    public int numberOfRoads = 10;
    
    private GameObject player;
    private int lastRoadIndex = 0;
    
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        
        // Generate initial roads
        for (int i = 0; i < numberOfRoads; i++)
        {
            SpawnRoad(i * roadLength);
        }
    }
    
    void Update()
    {
        // Check if we need to spawn more road
        if (player != null)
        {
            float distance = Vector3.Distance(player.transform.position, 
                new Vector3(0, 0, lastRoadIndex * roadLength - 100));
            
            if (distance > (numberOfRoads - 2) * roadLength)
            {
                SpawnRoad(lastRoadIndex * roadLength);
            }
        }
    }
    
    void SpawnRoad(float zPosition)
    {
        int randomIndex = Random.Range(0, roadPrefabs.Length);
        
        GameObject road = Instantiate(roadPrefabs[randomIndex], 
            new Vector3(0, 0, zPosition), 
            Quaternion.identity);
        
        road.transform.SetParent(transform);
        lastRoadIndex++;
        
        Debug.Log("Spawned road at z: " + zPosition);
    }
}