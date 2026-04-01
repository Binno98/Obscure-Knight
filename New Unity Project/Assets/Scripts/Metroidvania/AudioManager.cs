using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{

    [SerializeField] AudioMixer mixer;
    public const string MIXER_KEY = "volume";
    [SerializeField] AudioSource musicSource;
    [SerializeField] AudioSource sfxSource;

    public AudioClip jump;
    public AudioClip attackPlayer;
    public AudioClip attackBigSwordSkeleton;
    public AudioClip background;
    public AudioClip potionSound;
    public AudioClip slimeAttack;
    public AudioClip DoorOpen;
    public AudioClip BossAttackBoom;



    void Awake()
    {
        LoadVolume();
    }

    private void Start()
    {
        musicSource.clip = background;
        musicSource.Play();
    }

    void LoadVolume()
    {
        float musicVolume = PlayerPrefs.GetFloat(MIXER_KEY,1f);
        mixer.SetFloat(VolumeSettings.MIXER_VOLUME, Mathf.Log10(musicVolume) * 20);
    }

    public void PlaySfx(AudioClip clip)
    {
        sfxSource.PlayOneShot(clip);
    }

}

