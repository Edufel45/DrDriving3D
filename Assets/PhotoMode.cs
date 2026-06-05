using UnityEngine;

public class PhotoMode : MonoBehaviour
{
    [Header("📸 Photo Mode")]
    public bool photoModeActive = false;
    public float zoomSpeed = 5f;
    public float rotationSpeed = 100f;
    public float minZoom = 2f;
    public float maxZoom = 20f;
    
    private Camera photoCamera;
    private float currentZoom = 10f;
    private Vector3 rotation;
    private float timeScale;
    
    void Start()
    {
        Debug.Log("📸 Photo mode ready! Press 'F' to activate");
    }
    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
            TogglePhotoMode();
        
        if (photoModeActive)
            HandlePhotoControls();
    }
    
    void TogglePhotoMode()
    {
        photoModeActive = !photoModeActive;
        
        if (photoModeActive)
        {
            timeScale = Time.timeScale;
            Time.timeScale = 0; // Freeze game
            
            if (photoCamera == null)
            {
                GameObject camGO = new GameObject("PhotoCamera");
                photoCamera = camGO.AddComponent<Camera>();
                photoCamera.transform.position = transform.position + Vector3.up * 5 - Vector3.forward * 10;
                photoCamera.transform.LookAt(transform);
            }
            
            photoCamera.gameObject.SetActive(true);
            Camera.main.gameObject.SetActive(false);
            
            Debug.Log("📸 Photo Mode ON - Game frozen!");
            Debug.Log("WASD:Move Camera | QE:Rotate | Scroll:Zoom | F:Exit | Space:Take Photo");
        }
        else
        {
            Time.timeScale = timeScale;
            photoCamera.gameObject.SetActive(false);
            Camera.main.gameObject.SetActive(true);
            Debug.Log("Photo Mode OFF");
        }
    }
    
    void HandlePhotoControls()
    {
        // Zoom
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        currentZoom = Mathf.Clamp(currentZoom - scroll * zoomSpeed, minZoom, maxZoom);
        
        // Move camera
        Vector3 move = Vector3.zero;
        if (Input.GetKey(KeyCode.W)) move += photoCamera.transform.forward;
        if (Input.GetKey(KeyCode.S)) move -= photoCamera.transform.forward;
        if (Input.GetKey(KeyCode.A)) move -= photoCamera.transform.right;
        if (Input.GetKey(KeyCode.D)) move += photoCamera.transform.right;
        if (Input.GetKey(KeyCode.Q)) move -= photoCamera.transform.up;
        if (Input.GetKey(KeyCode.E)) move += photoCamera.transform.up;
        
        photoCamera.transform.position += move * Time.unscaledDeltaTime * 10f;
        
        // Rotate camera
        if (Input.GetMouseButton(1))
        {
            rotation.x += Input.GetAxis("Mouse Y") * rotationSpeed * Time.unscaledDeltaTime;
            rotation.y += Input.GetAxis("Mouse X") * rotationSpeed * Time.unscaledDeltaTime;
            photoCamera.transform.rotation = Quaternion.Euler(rotation);
        }
        
        // Take photo
        if (Input.GetKeyDown(KeyCode.Space))
            TakePhoto();
    }
    
    void TakePhoto()
    {
        RenderTexture rt = new RenderTexture(1920, 1080, 24);
        photoCamera.targetTexture = rt;
        
        Texture2D photo = new Texture2D(1920, 1080, TextureFormat.RGB24, false);
        photoCamera.Render();
        RenderTexture.active = rt;
        photo.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0);
        photo.Apply();
        
        photoCamera.targetTexture = null;
        RenderTexture.active = null;
        Destroy(rt);
        
        // Save photo
        byte[] bytes = photo.EncodeToPNG();
        System.IO.File.WriteAllBytes(Application.persistentDataPath + "/photo_" + System.DateTime.Now.Ticks + ".png", bytes);
        
        Debug.Log("📸 Photo saved to: " + Application.persistentDataPath);
        Debug.Log("📱 Share this photo with friends!");
    }
}