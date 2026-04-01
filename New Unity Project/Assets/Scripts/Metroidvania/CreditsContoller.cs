using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CreditsContoller : MonoBehaviour
{
    public GameObject creditsScreen;
    public GameObject saveScreen;


    public void MainMenu()
    {
        SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex-2);
    }

    public void QuitGame()
    {
        Debug.Log("quit");
        Application.Quit();
    }

    public void SaveGame()
    {
        creditsScreen.SetActive(false);
        saveScreen.SetActive(true);

    }

    public void BackToCredits()
    {
        creditsScreen.SetActive(true);
        saveScreen.SetActive(false);

    }
}
