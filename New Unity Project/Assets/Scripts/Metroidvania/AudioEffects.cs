using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioEffects : MonoBehaviour
{
    public AudioSource src;
    public AudioClip selectSound;

    public void SelectButton()
    {
        src.clip = selectSound;
        src.Play();
    }
}
