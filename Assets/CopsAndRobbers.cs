using UnityEngine;
using System.Collections;

public class CopsAndRobbers : MonoBehaviour
{
    [Header("🚔 Cops & Robbers Mode")]
    public bool isCop = false;
    public float copSpeed = 30f;
    public float robberSpeed = 25f;
    public float escapeDistance = 100f;
    public float captureDistance = 5f;
    
    [Header("Power-ups")]
    public bool hasSpikeStrip = false;
    public bool hasSmokeScreen = false;
    public bool hasSpeedBoost = false;
    
    private GameObject target;
    private bool isCaptured = false;
    private bool hasEscaped = false;
    
    void Start()
    {
        Debug.Log("🚔 Cops & Robbers ready! Press 'C' to toggle role");
        Debug.Log(isCop ? "You are the COP - Catch the robber!" : "You are the ROBBER - Escape!");
    }
    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.C)) ToggleRole();
        if (Input.GetKeyDown(KeyCode.Alpha1) && hasSpikeStrip) DeploySpikeStrip();
        if (Input.GetKeyDown(KeyCode.Alpha2) && hasSmokeScreen) DeploySmokeScreen();
        if (Input.GetKeyDown(KeyCode.Alpha3) && hasSpeedBoost) ActivateSpeedBoost();
        
        if (target != null)
        {
            float distance = Vector3.Distance(transform.position, target.transform.position);
            
            if (isCop && distance < captureDistance && !isCaptured)
            {
                CaptureRobber();
            }
            else if (!isCop && distance > escapeDistance && !hasEscaped)
            {
                Escape();
            }
        }
    }
    
    void ToggleRole()
    {
        isCop = !isCop;
        Debug.Log(isCop ? "🚔 Now: COP" : "💰 Now: ROBBER");
    }
    
    void CaptureRobber()
    {
        isCaptured = true;
        Debug.Log("🚨 ROBBER CAPTURED! You win!");
        GameManager.instance.coins += 500;
    }
    
    void Escape()
    {
        hasEscaped = true;
        Debug.Log("🏃 ESCAPED! You win!");
        GameManager.instance.coins += 1000;
    }
    
    void DeploySpikeStrip()
    {
        hasSpikeStrip = false;
        Debug.Log("🔧 Spike strip deployed behind you!");
        
        GameObject spikes = GameObject.CreatePrimitive(PrimitiveType.Cube);
        spikes.transform.position = transform.position - transform.forward * 10;
        spikes.transform.localScale = new Vector3(5, 0.1f, 0.5f);
        spikes.GetComponent<Renderer>().material.color = Color.red;
        
        Destroy(spikes, 10f);
    }
    
    void DeploySmokeScreen()
    {
        hasSmokeScreen = false;
        Debug.Log("💨 Smoke screen deployed!");
    }
    
    void ActivateSpeedBoost()
    {
        hasSpeedBoost = false;
        StartCoroutine(SpeedBoostRoutine());
    }
    
    IEnumerator SpeedBoostRoutine()
    {
        CarController car = GetComponent<CarController>();
        float originalSpeed = car.maxSpeed;
        car.maxSpeed *= 1.5f;
        Debug.Log("💥 SPEED BOOST!");
        yield return new WaitForSeconds(5f);
        car.maxSpeed = originalSpeed;
        Debug.Log("Speed boost ended");
    }
}