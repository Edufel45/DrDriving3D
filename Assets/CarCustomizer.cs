using UnityEngine;

public class CarCustomizer : MonoBehaviour
{
    [Header("🎨 Colors")]
    public Color[] paintColors = { Color.red, Color.blue, Color.green, Color.yellow, Color.black, Color.white };
    public string[] colorNames = { "Red", "Blue", "Green", "Yellow", "Black", "White" };
    
    [Header("Parts")]
    public GameObject spoiler;
    public GameObject frontBumper;
    public GameObject sideSkirts;
    
    private int currentColor = 0;
    private bool spoilerOn = false;
    private Renderer carRenderer;
    
    void Start()
    {
        carRenderer = GetComponent<Renderer>();
        Debug.Log("🎨 Customization ready! 1-6:Colors 7:Spoiler 8:Bumper 9:Skirts");
    }
    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) ChangeColor(0);
        if (Input.GetKeyDown(KeyCode.Alpha2)) ChangeColor(1);
        if (Input.GetKeyDown(KeyCode.Alpha3)) ChangeColor(2);
        if (Input.GetKeyDown(KeyCode.Alpha4)) ChangeColor(3);
        if (Input.GetKeyDown(KeyCode.Alpha5)) ChangeColor(4);
        if (Input.GetKeyDown(KeyCode.Alpha6)) ChangeColor(5);
        if (Input.GetKeyDown(KeyCode.Alpha7)) ToggleSpoiler();
        if (Input.GetKeyDown(KeyCode.Alpha8)) ToggleBumper();
        if (Input.GetKeyDown(KeyCode.Alpha9)) ToggleSkirts();
    }
    
    void ChangeColor(int index)
    {
        currentColor = index;
        if (carRenderer != null)
            carRenderer.material.color = paintColors[index];
        Debug.Log($"🎨 Color: {colorNames[index]}");
    }
    
    void ToggleSpoiler()
    {
        spoilerOn = !spoilerOn;
        if (spoiler != null) spoiler.SetActive(spoilerOn);
        Debug.Log(spoilerOn ? "Spoiler: ON" : "Spoiler: OFF");
    }
    
    void ToggleBumper()
    {
        if (frontBumper != null)
        {
            frontBumper.SetActive(!frontBumper.activeSelf);
            Debug.Log("Bumper toggled!");
        }
    }
    
    void ToggleSkirts()
    {
        if (sideSkirts != null)
        {
            sideSkirts.SetActive(!sideSkirts.activeSelf);
            Debug.Log("Side skirts toggled!");
        }
    }
}