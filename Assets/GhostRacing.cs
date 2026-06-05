using UnityEngine;
using System.Collections.Generic;

public class GhostRacing : MonoBehaviour
{
    [Header("👻 Ghost Racing")]
    public bool ghostMode = false;
    public Color ghostColor = new Color(1, 1, 1, 0.3f);
    
    [System.Serializable]
    public class GhostData
    {
        public List<Vector3> positions = new List<Vector3>();
        public List<Quaternion> rotations = new List<Quaternion>();
        public float totalTime;
        public string playerName;
    }
    
    private GhostData currentGhost;
    private GameObject ghostCar;
    private GhostData recordingGhost;
    private bool isRecording = false;
    private int ghostIndex = 0;
    private float ghostTimer = 0f;
    
    void Start()
    {
        Debug.Log("👻 Ghost mode ready! Press 'G' to toggle");
    }
    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.G)) ToggleGhostMode();
        if (ghostMode && ghostCar != null) PlayGhost();
        if (isRecording) RecordFrame();
    }
    
    void ToggleGhostMode()
    {
        ghostMode = !ghostMode;
        if (ghostMode) LoadFriendGhost();
        else if (ghostCar != null) Destroy(ghostCar);
    }
    
    void LoadFriendGhost()
    {
        string ghostJson = PlayerPrefs.GetString("FriendGhost", "");
        if (!string.IsNullOrEmpty(ghostJson))
        {
            currentGhost = JsonUtility.FromJson<GhostData>(ghostJson);
            ghostCar = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ghostCar.transform.localScale = new Vector3(1.5f, 0.5f, 3);
            ghostCar.GetComponent<Renderer>().material.color = ghostColor;
            Destroy(ghostCar.GetComponent<Collider>());
            ghostIndex = 0;
            ghostTimer = 0f;
            Debug.Log($"👻 Racing against: {currentGhost.playerName}");
        }
    }
    
    void PlayGhost()
    {
        if (currentGhost == null || ghostCar == null) return;
        ghostTimer += Time.deltaTime;
        
        while (ghostIndex < currentGhost.positions.Count - 1 && 
               ghostTimer > ghostIndex * 0.05f)
            ghostIndex++;
        
        if (ghostIndex < currentGhost.positions.Count)
        {
            ghostCar.transform.position = currentGhost.positions[ghostIndex];
            ghostCar.transform.rotation = currentGhost.rotations[ghostIndex];
        }
    }
    
    public void StartRecording()
    {
        recordingGhost = new GhostData();
        recordingGhost.playerName = "You";
        isRecording = true;
    }
    
    void RecordFrame()
    {
        recordingGhost.positions.Add(transform.position);
        recordingGhost.rotations.Add(transform.rotation);
    }
    
    public void StopRecording()
    {
        isRecording = false;
        recordingGhost.totalTime = Time.time;
        string ghostJson = JsonUtility.ToJson(recordingGhost);
        PlayerPrefs.SetString("MyGhost", ghostJson);
        PlayerPrefs.Save();
        Debug.Log($"💾 Ghost saved! Time: {recordingGhost.totalTime:F2}s");
    }
    
    public void ShareGhost()
    {
        string ghostJson = PlayerPrefs.GetString("MyGhost", "");
        string shareCode = System.Convert.ToBase64String(
            System.Text.Encoding.UTF8.GetBytes(ghostJson)).Substring(0, 8);
        GUIUtility.systemCopyBuffer = shareCode;
        Debug.Log($"📤 Share code: {shareCode} (copied!)");
    }
}