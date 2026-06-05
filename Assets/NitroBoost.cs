using UnityEngine;
using System.Collections;

public class NitroBoost : MonoBehaviour
{
    [Header("💥 Nitro System")]
    public float nitroForce = 50f;
    public float nitroDuration = 2f;
    public float nitroCooldown = 10f;
    public int maxCharges = 3;
    
    private int currentCharges;
    private float nitroTimer = 0f;
    private float cooldownTimer = 0f;
    private bool isNitroActive = false;
    private CarController carController;
    
    void Start()
    {
        carController = GetComponent<CarController>();
        currentCharges = maxCharges;
        Debug.Log("💥 Nitro ready! Press 'N' to boost!");
    }
    
    void Update()
    {
        if (cooldownTimer > 0) cooldownTimer -= Time.deltaTime;
        
        if (Input.GetKeyDown(KeyCode.N) && currentCharges > 0 && !isNitroActive)
            ActivateNitro();
        
        if (isNitroActive)
        {
            nitroTimer -= Time.deltaTime;
            if (carController != null)
                carController.currentSpeed += nitroForce * Time.deltaTime;
            
            if (nitroTimer <= 0)
                DeactivateNitro();
        }
    }
    
    void ActivateNitro()
    {
        isNitroActive = true;
        currentCharges--;
        nitroTimer = nitroDuration;
        cooldownTimer = nitroCooldown;
        
        Camera.main.GetComponent<CameraFollow>()?.ShakeCamera(0.3f, 0.1f);
        Debug.Log($"💥 NITRO! {currentCharges} charges left");
    }
    
    void DeactivateNitro()
    {
        isNitroActive = false;
        Debug.Log("Nitro depleted");
    }
    
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("NitroPickup"))
        {
            currentCharges = Mathf.Min(currentCharges + 1, maxCharges);
            Destroy(other.gameObject);
            Debug.Log($"💊 Nitro collected! Charges: {currentCharges}");
        }
    }
}