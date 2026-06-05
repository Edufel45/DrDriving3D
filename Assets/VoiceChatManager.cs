using UnityEngine;
using System.Collections.Generic;

public class VoiceChatManager : MonoBehaviour
{
    [Header("🎙️ Voice Chat - FREE P2P")]
    public bool voiceChatEnabled = true;
    public float voiceThreshold = 0.1f;
    public int sampleRate = 16000;
    
    private AudioClip microphoneInput;
    private AudioSource audioSource;
    private float[] audioData;
    private bool isTransmitting = false;
    
    void Start()
    {
        if (Microphone.devices.Length > 0)
        {
            microphoneInput = Microphone.Start(Microphone.devices[0], true, 1, sampleRate);
            audioSource = gameObject.AddComponent<AudioSource>();
            audioData = new float[sampleRate];
            Debug.Log("🎙️ Voice chat ready! Hold 'V' to talk");
        }
        else
        {
            Debug.LogWarning("No microphone found");
        }
    }
    
    void Update()
    {
        if (!voiceChatEnabled) return;
        
        if (Input.GetKey(KeyCode.V))
        {
            if (!isTransmitting) StartTransmitting();
            TransmitVoice();
        }
        else if (isTransmitting)
        {
            StopTransmitting();
        }
    }
    
    void StartTransmitting()
    {
        isTransmitting = true;
        Debug.Log("🎙️ Talking...");
    }
    
    void StopTransmitting()
    {
        isTransmitting = false;
        Debug.Log("🎙️ Muted");
    }
    
    void TransmitVoice()
    {
        microphoneInput.GetData(audioData, Microphone.GetPosition(Microphone.devices[0]));
        float sum = 0;
        for (int i = 0; i < audioData.Length; i++) sum += Mathf.Abs(audioData[i]);
        
        if (sum / audioData.Length > voiceThreshold)
        {
            AudioClip clip = AudioClip.Create("Voice", sampleRate, 1, sampleRate, false);
            clip.SetData(audioData, 0);
            audioSource.clip = clip;
            audioSource.Play();
        }
    }
}