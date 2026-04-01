using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MasterCheckPoint : MonoBehaviour
{
    private static MasterCheckPoint instance;
    public Vector3 LastCheckPointPos;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(instance);
        }
        else
        {
            Destroy(gameObject);
        }

    }
}
