using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class HighScore : MonoBehaviour
{

    public TextMeshProUGUI PlayerText;
    public TextMeshProUGUI BestTimeText;

    private const string playerNameKey = "PlayerName";
    private const string highScoreKey = "HighScore";

    void Start()
    {
        PlayerText.text = "Best Player: " + PlayerPrefs.GetString(playerNameKey);
        //BestTimeText.text = "Time: " + PlayerPrefs.GetFloat(highScoreKey).ToString();

        int minutes = Mathf.FloorToInt(PlayerPrefs.GetFloat(highScoreKey) / 60);
        int seconds = Mathf.FloorToInt(PlayerPrefs.GetFloat(highScoreKey) % 60);
        BestTimeText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }


}
