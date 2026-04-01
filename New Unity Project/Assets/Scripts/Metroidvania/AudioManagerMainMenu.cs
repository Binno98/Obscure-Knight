using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class AudioManagerMainMenu : MonoBehaviour
{
    [SerializeField] AudioMixer mixer;
    public const string MIXER_KEY = "volume";
    [SerializeField] AudioSource musicSource;
    public AudioClip background;

    // Aggiunto il Toggle
    public Toggle musicToggle;
    private bool isMusicEnabled = true; // Inizializzato a true come valore di default

    void Awake()
    {
        LoadVolume();
        InitializeToggle();
    }

    private void Start()
    {
        musicSource.clip = background;
        // Verifica se la musica è abilitata prima di riprodurla
        if (isMusicEnabled)
        {
            musicSource.Play();
        }
    }

    void LoadVolume()
    {
        float musicVolume = PlayerPrefs.GetFloat(MIXER_KEY, 1f);
        mixer.SetFloat(VolumeSettings.MIXER_VOLUME, Mathf.Log10(musicVolume) * 20);
    }

    // Aggiunta della funzione per inizializzare il Toggle
    void InitializeToggle()
    {
        if (musicToggle != null)
        {
            // Carica lo stato del Toggle dai PlayerPrefs o imposta il valore di default
            isMusicEnabled = PlayerPrefs.GetInt("MusicEnabled", 1) == 1;
            musicToggle.isOn = isMusicEnabled;

            // Aggiungi un listener per il cambiamento di stato del Toggle
            musicToggle.onValueChanged.AddListener(OnMusicToggleChanged);
        }
    }

    // Aggiunta della funzione per gestire il cambiamento di stato del Toggle
    void OnMusicToggleChanged(bool isEnabled)
    {
        isMusicEnabled = isEnabled;

        // Memorizza lo stato del Toggle nei PlayerPrefs
        PlayerPrefs.SetInt("MusicEnabled", isMusicEnabled ? 1 : 0);

        // Controlla se la musica deve essere riprodotta o fermata in base allo stato del Toggle
        if (isMusicEnabled)
        {
            musicSource.Play();
        }
        else
        {
            musicSource.Stop();
        }
    }
}