using UnityEngine;
using System.Collections.Generic;

public class RaceReplay : MonoBehaviour
{
    [System.Serializable]
    public class Frame
    {
        public Vector3 pos;
        public Quaternion rot;
        public float speed;
        public float time;
    }
    
    private List<Frame> recording = new List<Frame>();
    private bool isRecording = false;
    private bool isPlaying = false;
    private int playIndex = 0;
    private float playTimer = 0f;
    
    void Start()
    {
        Debug.Log("🎥 Replay system ready! R=Record P=Play");
    }
    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R)) StartRecording();
        if (Input.GetKeyDown(KeyCode.P)) PlayReplay();
        if (Input.GetKeyDown(KeyCode.S)) StopReplay();
        
        if (isRecording) RecordFrame();
        if (isPlaying) PlayFrame();
    }
    
    public void StartRecording()
    {
        recording.Clear();
        isRecording = true;
        Debug.Log("🔴 Recording...");
    }
    
    void RecordFrame()
    {
        recording.Add(new Frame
        {
            pos = transform.position,
            rot = transform.rotation,
            speed = GetComponent<CarController>()?.currentSpeed ?? 0,
            time = Time.time
        });
    }
    
    public void StopReplay()
    {
        if (isRecording)
        {
            isRecording = false;
            SaveReplay();
            Debug.Log($"💾 Saved {recording.Count} frames");
        }
        isPlaying = false;
    }
    
    void PlayReplay()
    {
        if (recording.Count == 0) LoadReplay();
        if (recording.Count == 0) { Debug.Log("No replay!"); return; }
        
        isPlaying = true;
        playIndex = 0;
        playTimer = 0f;
        Debug.Log("▶️ Playing replay...");
    }
    
    void PlayFrame()
    {
        if (playIndex >= recording.Count) { StopReplay(); return; }
        
        playTimer += Time.deltaTime;
        while (playIndex < recording.Count && recording[playIndex].time < playTimer)
            playIndex++;
        
        if (playIndex < recording.Count)
        {
            transform.position = recording[playIndex].pos;
            transform.rotation = recording[playIndex].rot;
        }
    }
    
    void SaveReplay()
    {
        PlayerPrefs.SetString("LastReplay", JsonUtility.ToJson(recording));
        PlayerPrefs.Save();
    }
    
    void LoadReplay()
    {
        string json = PlayerPrefs.GetString("LastReplay", "");
        if (!string.IsNullOrEmpty(json))
            recording = JsonUtility.FromJson<List<Frame>>(json);
    }
}