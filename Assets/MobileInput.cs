using UnityEngine;

public class MobileInput : MonoBehaviour
{
    [Header("Touch Controls")]
    public float acceleration = 0f;
    public float steering = 0f;
    public bool isBraking = false;
    
    void Update()
    {
        // Reset values
        acceleration = 0f;
        steering = 0f;
        isBraking = false;
        
        if (Input.touchCount > 0)
        {
            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch touch = Input.GetTouch(i);
                
                // Left half of screen = Steering
                if (touch.position.x < Screen.width / 2)
                {
                    // Top-left = steer right, Bottom-left = steer left
                    if (touch.position.y > Screen.height / 2)
                        steering = 1f;
                    else
                        steering = -1f;
                }
                // Right half of screen = Gas/Brake
                else
                {
                    // Top-right = gas, Bottom-right = brake
                    if (touch.position.y > Screen.height / 2)
                        acceleration = 1f;
                    else
                    {
                        acceleration = -1f;
                        isBraking = true;
                    }
                }
            }
        }
        
        // Keyboard fallback for testing
        if (Input.GetKey(KeyCode.W)) acceleration = 1f;
        if (Input.GetKey(KeyCode.S)) acceleration = -1f;
        if (Input.GetKey(KeyCode.A)) steering = -1f;
        if (Input.GetKey(KeyCode.D)) steering = 1f;
    }
}