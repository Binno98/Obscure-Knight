using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI timerText;
    float elapsedTime;
    private const string elapsedTimeKey = "ElapsedTime";
    private const string justDiedKey = "JustDied"; // 1 dead, 0 alive

    void Start()
    {
        LoadElapsedTime();
        PlayerPrefs.SetInt(justDiedKey, 0); // Resetta il flag di morte all'avvio
    }

    void Update()
    {
        if (!PauseMenu.isPaused)
        {
            TimerFunction();
        }
    }

    void TimerFunction()
    {
        if (PlayerPrefs.GetInt(justDiedKey) == 1)
        {
            PlayerPrefs.SetInt(justDiedKey, 0);
            PlayerPrefs.Save();
        }
        else
        {
            elapsedTime += Time.deltaTime;
            UpdateTimerDisplay();
        }
    }

    void UpdateTimerDisplay()
    {
        int minutes = Mathf.FloorToInt(elapsedTime / 60);
        int seconds = Mathf.FloorToInt(elapsedTime % 60);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    void LoadElapsedTime()
    {
        if (PlayerPrefs.HasKey(elapsedTimeKey))
        {
            elapsedTime = PlayerPrefs.GetFloat(elapsedTimeKey);
            UpdateTimerDisplay();
        }
    }

    public void SaveTime()
    {
        PlayerPrefs.SetFloat(elapsedTimeKey, elapsedTime);
        PlayerPrefs.Save();
    }

    public void Death()
    {
        PlayerPrefs.SetInt(justDiedKey, 1);
        PlayerPrefs.Save();
    }

    void OnApplicationQuit()
    {
        ResetElapsedTime();
    }

    void ResetElapsedTime()
    {
        elapsedTime = 0f;
        PlayerPrefs.SetFloat(elapsedTimeKey, elapsedTime);
        PlayerPrefs.Save();
    }
}


