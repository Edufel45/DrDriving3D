using UnityEngine;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    [Header("UI")]
    public Text scoreText;
    public Text speedText;
    
    private float distanceTraveled = 0f;
    private Vector3 lastPosition;
    private CarController carController;
    
    void Start()
    {
        lastPosition = transform.position;
        carController = GetComponent<CarController>();
        
        // Create UI if not assigned
        if (scoreText == null)
            CreateScoreUI();
    }
    
    void Update()
    {
        // Calculate distance
        float distance = Vector3.Distance(transform.position, lastPosition);
        distanceTraveled += distance;
        lastPosition = transform.position;
        
        // Update UI
        if (scoreText != null)
            scoreText.text = "Distance: " + Mathf.FloorToInt(distanceTraveled) + "m";
        
        if (speedText != null && carController != null)
            speedText.text = "Speed: " + Mathf.Abs(Mathf.FloorToInt(carController.maxSpeed)) + " km/h";
    }
    
    void CreateScoreUI()
    {
        // Create Canvas
        GameObject canvasGO = new GameObject("GameCanvas");
        Canvas canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGO.AddComponent<CanvasScaler>();
        canvasGO.AddComponent<GraphicRaycaster>();
        
        // Score Text
        GameObject scoreGO = new GameObject("ScoreText");
        scoreGO.transform.parent = canvasGO.transform;
        scoreText = scoreGO.AddComponent<Text>();
        scoreText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        scoreText.fontSize = 40;
        scoreText.color = Color.white;
        scoreText.rectTransform.anchoredPosition = new Vector2(20, -20);
        scoreText.rectTransform.sizeDelta = new Vector2(400, 60);
        scoreText.rectTransform.anchorMin = new Vector2(0, 1);
        scoreText.rectTransform.anchorMax = new Vector2(0, 1);
        
        // Speed Text
        GameObject speedGO = new GameObject("SpeedText");
        speedGO.transform.parent = canvasGO.transform;
        speedText = speedGO.AddComponent<Text>();
        speedText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        speedText.fontSize = 60;
        speedText.color = Color.yellow;
        speedText.rectTransform.anchoredPosition = new Vector2(0, -60);
        speedText.rectTransform.sizeDelta = new Vector2(300, 80);
        speedText.rectTransform.anchorMin = new Vector2(0.5f, 1);
        speedText.rectTransform.anchorMax = new Vector2(0.5f, 1);
    }
}