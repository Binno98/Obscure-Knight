using UnityEngine;
using TMPro;

public class SaveGame : MonoBehaviour
{
    public TMP_InputField nameInputField;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI yourTime;

    private string playerName;
    private float highScore;

    private const string playerNameKey = "PlayerName";
    private const string highScoreKey = "HighScore";
    private const string currentScore = "ElapsedTime";

    void Start()
    {
        LoadData();

        nameInputField.text = playerName;
        int minutes = Mathf.FloorToInt(PlayerPrefs.GetFloat(currentScore) / 60);
        int seconds = Mathf.FloorToInt(PlayerPrefs.GetFloat(currentScore) % 60);
        yourTime.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        //yourTime.text = "Your Time"+ PlayerPrefs.GetFloat(currentScore).ToString();

        UpdateScoreText();


    }
    public void LoadData()
    {
        playerName = PlayerPrefs.GetString(playerNameKey, "Player");
        highScore = PlayerPrefs.GetFloat(highScoreKey);
    }
    private void UpdateScoreText()
    {
        //scoreText.text = "Best time: " + highScore.ToString();
        int minutes = Mathf.FloorToInt(highScore / 60);
        int seconds = Mathf.FloorToInt(highScore % 60);
        scoreText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    public void SaveData()
    {
        PlayerPrefs.SetString(playerNameKey, playerName);
        PlayerPrefs.SetFloat(highScoreKey, highScore);
    }

    public void UpdateScore()
    {
        if (PlayerPrefs.GetFloat(currentScore) < PlayerPrefs.GetFloat(highScoreKey))
        {
            OnNameInputEndEdit();
            highScore = PlayerPrefs.GetFloat(currentScore);
            SaveData();
            UpdateScoreText();
            Debug.Log(highScore + "dopo salvataggio");
        }

        if (PlayerPrefs.GetFloat(highScoreKey) == 0)
        {
            OnNameInputEndEdit();
            highScore = PlayerPrefs.GetFloat(currentScore);
            SaveData();
            UpdateScoreText();
            Debug.Log(highScore + "dopo salvataggio");
        }

    }



    public void OnNameInputEndEdit()
    {
        playerName = nameInputField.text;
        SaveData();
    }


}
