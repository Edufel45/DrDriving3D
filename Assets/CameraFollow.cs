using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform carTarget;
    public Vector3 offset = new Vector3(0, 5, -10);
    public float smoothSpeed = 10f;
    
    void LateUpdate()
    {
        if (carTarget != null)
        {
            Vector3 desiredPosition = carTarget.position + offset;
            Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
            transform.position = smoothedPosition;
            transform.LookAt(carTarget);
        }
    }
}