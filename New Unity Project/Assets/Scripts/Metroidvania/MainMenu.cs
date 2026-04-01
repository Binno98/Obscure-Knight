using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.EventSystems;

public class MainMenu : MonoBehaviour
{

    [Header("Resolution Settings")]
    public TMPro.TMP_Dropdown resolutionDropdown;
    private Resolution[] resolutions;

    public const string RESOLUTION_WIDTH = "Resolution_width";
    public const string RESOLUTION_HEIGHT = "Resolution_height";


    public GameObject OptionsMenu, mainMenu, tutorial;
    public GameObject OptionsFisrtButton, MainMenuFirstButton, tutorialClose;

    private void Start()
    {

        resolutions = Screen.resolutions;
        resolutionDropdown.ClearOptions();


        List<string> options = new List<string>();

        int currentResolutionindex=0;

        for(int i = 0; i < resolutions.Length; i++)
        {
            string option = resolutions[i].width + "x" +resolutions[i].height;
            options.Add(option);

            if(resolutions[i].width==Screen.width && resolutions[i].height == Screen.height && 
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


    public void SelectOptionsMenu()
    {
        tutorial.SetActive(false);
        OptionsMenu.SetActive(true);
        mainMenu.SetActive(false);
        if (!mainMenu.activeInHierarchy)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(OptionsFisrtButton);
        }
    }

    public void SelectMainMenu()
    {
        tutorial.SetActive(false);
        OptionsMenu.SetActive(false);
        mainMenu.SetActive(true);

        if (!OptionsMenu.activeInHierarchy)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(MainMenuFirstButton);
        }
    }

    public void SelectTutorial()
    {
        tutorial.SetActive(true);
        OptionsMenu.SetActive(false);
        mainMenu.SetActive(false);

        if(!OptionsMenu.activeInHierarchy && !mainMenu.activeInHierarchy)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(tutorialClose);
        }
    }

    public void PlayGame()
    {
        SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex+1);
    }

    public void QuitGame()
    {
        Debug.Log("quit");
        Application.Quit();
    }


    public void SetResolution(int resolutionIndex)
    {
        Resolution resolution = resolutions[resolutionIndex];
        Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreen);

        PlayerPrefs.SetInt(RESOLUTION_WIDTH, resolution.width);
        PlayerPrefs.SetInt(RESOLUTION_HEIGHT, resolution.height);
    }


}
