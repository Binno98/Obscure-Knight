using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.UI;


public class PauseMenu : MonoBehaviour
{

    public GameObject pauseMenu, pauseMenuOptions, tutorial;
    public GameObject pauseMenuFirstButton, pauseMenuOptionsFirstButton, tutorialClose;
    public static bool isPaused;


    [Header("Resolution Settings")]
    public TMPro.TMP_Dropdown resolutionDropdown;
    private Resolution[] resolutions;

    [Header("Toggle Settings")]
    public Toggle musicToggle; 
    private bool isMusicEnabled;

    public const string RESOLUTION_WIDTH = "Resolution_width";
    public const string RESOLUTION_HEIGHT = "Resolution_height";

    void Start()
    {
        pauseMenu.SetActive(false);

        resolutions = Screen.resolutions;
        resolutionDropdown.ClearOptions();


        List<string> options = new List<string>();

        int currentResolutionindex = 0;

        for (int i = 0; i < resolutions.Length; i++)
        {
            string option = resolutions[i].width + "x" + resolutions[i].height;
            options.Add(option);

            if (resolutions[i].width == Screen.width && resolutions[i].height == Screen.height &&
               PlayerPrefs.GetInt(RESOLUTION_WIDTH) == 0 && PlayerPrefs.GetInt(RESOLUTION_HEIGHT) == 0)
            {
                currentResolutionindex = i;
            }
            else if (resolutions[i].width == PlayerPrefs.GetInt(RESOLUTION_WIDTH) && resolutions[i].height == PlayerPrefs.GetInt(RESOLUTION_HEIGHT))
            {
                currentResolutionindex = i;
            }
        }



        resolutionDropdown.AddOptions(options);
        resolutionDropdown.value = currentResolutionindex;
        resolutionDropdown.RefreshShownValue();



    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused && pauseMenu.activeInHierarchy==true)
            {
                ResumeGame();
            }
            else if (isPaused && pauseMenu.activeInHierarchy == false)
            {
                SelectPauseMenu();
            }
            else if(!isPaused && pauseMenu.activeInHierarchy == false && pauseMenuOptions.activeInHierarchy == false)
            {
                PauseGame();
            }
        }
        isMusicEnabled = PlayerPrefs.GetInt("MusicEnabled", 1) == 1;
        musicToggle.isOn = isMusicEnabled;
    }

    public void PauseGame()
    {
        pauseMenu.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;

        AudioSource[] audios = FindObjectsOfType<AudioSource>();
        foreach(AudioSource a in audios)
        {
            a.Pause();
        }

        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(pauseMenuFirstButton);
    }

    public void ResumeGame()
    {
        pauseMenu.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;

        AudioSource[] audios = FindObjectsOfType<AudioSource>();
        foreach (AudioSource a in audios)
        {
            if (a.gameObject.name == "music" && isMusicEnabled)
                a.Play();
        }

    }

    public void ResumeButton()
    {
        ResumeGame();
    }

    public void ReturnMainMenu()
    {
        pauseMenu.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;
        SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex - 1);
        PlayerPrefs.SetFloat("ElapsedTime", 0);
       
    }


    public void SelectPauseMenuOptions()
    {
        tutorial.SetActive(false);
        pauseMenuOptions.SetActive(true);
        pauseMenu.SetActive(false);
        if (!pauseMenu.activeInHierarchy)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(pauseMenuOptionsFirstButton);
        }
    }

    public void SelectPauseMenu()
    {
        tutorial.SetActive(false);
        pauseMenuOptions.SetActive(false);
        pauseMenu.SetActive(true);
        if (!pauseMenuOptions.activeInHierarchy)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(pauseMenuFirstButton);
        }
    }
    public void SelectTutorial()
    {
        tutorial.SetActive(true);
        pauseMenu.SetActive(false);
        pauseMenuOptions.SetActive(false);

        if (!pauseMenu.activeInHierarchy && !pauseMenuOptions.activeInHierarchy)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(tutorialClose);
        }
    }

    public void SetResolution(int resolutionIndex)
    {
        Resolution resolution = resolutions[resolutionIndex];
        Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreen);

        PlayerPrefs.SetInt(RESOLUTION_WIDTH, resolution.width);
        PlayerPrefs.SetInt(RESOLUTION_HEIGHT, resolution.height);
    }
}
