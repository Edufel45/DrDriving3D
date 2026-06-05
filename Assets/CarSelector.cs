using UnityEngine;

public class CarSelector : MonoBehaviour
{
    [System.Serializable]
    public class CarInfo
    {
        public string carName;
        public GameObject carPrefab;
        public int unlockCost;
        public bool isUnlocked;
        public Color carColor;
    }
    
    [Header("Available Cars")]
    public CarInfo[] cars;
    public int selectedCarIndex = 0;
    
    [Header("Spawn Point")]
    public Transform spawnPoint;
    
    private GameObject currentCar;
    
    void Start()
    {
        // Unlock first car by default
        if (cars.Length > 0)
        {
            cars[0].isUnlocked = true;
        }
        
        LoadUnlockedCars();
        SpawnSelectedCar();
    }
    
    void SpawnSelectedCar()
    {
        // Destroy old car
        if (currentCar != null)
        {
            Destroy(currentCar);
        }
        
        // Spawn new car
        if (cars[selectedCarIndex].carPrefab != null)
        {
            Vector3 spawnPos = spawnPoint != null ? spawnPoint.position : Vector3.zero;
            currentCar = Instantiate(cars[selectedCarIndex].carPrefab, spawnPos, Quaternion.identity);
            
            // Add all necessary scripts
            if (currentCar.GetComponent<CarController>() == null)
                currentCar.AddComponent<CarController>();
            
            if (currentCar.GetComponent<ScoreManager>() == null)
                currentCar.AddComponent<ScoreManager>();
            
            Debug.Log("Spawned: " + cars[selectedCarIndex].carName);
        }
        else
        {
            Debug.LogError("No car prefab assigned! Create a cube car first.");
        }
    }
    
    public void SelectCar(int index)
    {
        if (index < cars.Length && cars[index].isUnlocked)
        {
            selectedCarIndex = index;
            SpawnSelectedCar();
        }
        else
        {
            Debug.Log("Car locked! Need " + cars[index].unlockCost + " coins");
        }
    }
    
    public void UnlockCar(int index)
    {
        if (GameManager.instance.coins >= cars[index].unlockCost)
        {
            GameManager.instance.coins -= cars[index].unlockCost;
            cars[index].isUnlocked = true;
            Debug.Log("Unlocked: " + cars[index].carName);
        }
    }
    
    void LoadUnlockedCars()
    {
        for (int i = 0; i < cars.Length; i++)
        {
            cars[i].isUnlocked = PlayerPrefs.GetInt("CarUnlocked_" + i, i == 0 ? 1 : 0) == 1;
        }
    }
}