using System;
using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
{
    public TextMeshProUGUI m_TimerText;

    // Starting value
    public float time = 300f;
    
    // Timer state
    public bool isRunning = false;


    void Start()
    {
        // Set initial time text 
        m_TimerText.text = TimeSpan.FromSeconds(time).ToString(@"mm\:ss");
    }

    void Update()
    {
        if (isRunning && time > 0)
        {
            // Decrease timer
            time -= Time.deltaTime;
            if (time < 0) time = 0;

            // Set time text to the UI to the correct format (minutes and seconds)
            m_TimerText.text = TimeSpan.FromSeconds(time).ToString(@"mm\:ss");
        }
    }

    // Toggle between pause and resume
    public void TogglePause()
    {
        isRunning = !isRunning;
    }
}
