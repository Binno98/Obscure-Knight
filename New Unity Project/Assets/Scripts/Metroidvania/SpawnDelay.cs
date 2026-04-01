using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnDelay : MonoBehaviour
{

    public GameObject text;
    public float Time;

    void Start()
    {
        Invoke("SpawnDelayFunction", Time);
    }

    private void SpawnDelayFunction()
    {
        text.SetActive(true);
    }
}
