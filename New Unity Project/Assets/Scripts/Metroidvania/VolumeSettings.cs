using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;



public class VolumeSettings : MonoBehaviour
{
    [Header("Volume Settings")]
    [SerializeField] private Slider volumeSlider = null;
    [SerializeField] private AudioMixer audioMixer = null;
    [SerializeField] private Toggle musicToggle = null;

    public AudioSource musicSource;


    public const string MIXER_VOLUME = "Volume";
    public const string MUSIC_PREF_KEY = "MusicEnabled"; 

    private void Start()
    {
        volumeSlider.value = PlayerPrefs.GetFloat(AudioManager.MIXER_KEY, 1f);
        musicToggle.isOn = PlayerPrefs.GetInt(MUSIC_PREF_KEY, 1) == 1; 
        SetMusicState(musicToggle.isOn);
    }

    private void Awake()
    {
        volumeSlider.onValueChanged.AddListener(SetVolume);
        musicToggle.onValueChanged.AddListener(SetMusicState); 
    }


    void OnDisable()
    {
        PlayerPrefs.SetFloat(AudioManager.MIXER_KEY, volumeSlider.value);
    }

    public void SetVolume(float value)
    {
        audioMixer.SetFloat(MIXER_VOLUME, Mathf.Log10(value) * 20);
    }

    public void SetMusicState(bool isEnabled)
    {
        if (isEnabled && !PauseMenu.isPaused)
        {
            musicSource.Play();
        }
        else
        {
            musicSource.Pause();
        }

        PlayerPrefs.SetInt(MUSIC_PREF_KEY, isEnabled ? 1 : 0); 
    }
}

