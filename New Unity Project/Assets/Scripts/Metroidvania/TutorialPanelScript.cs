using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class TutorialPanelScript : MonoBehaviour
{
    public GameObject tutorialPanel;
    public static bool isPaused;



    public void PauseGame()
    {
        tutorialPanel.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;

        AudioSource[] audios = FindObjectsOfType<AudioSource>();
        foreach (AudioSource a in audios)
        {
            a.Pause();
        }

        EventSystem.current.SetSelectedGameObject(null);

    }
}
