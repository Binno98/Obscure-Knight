using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerPos : MonoBehaviour
{
    private MasterCheckPoint mcp;

    void Start()
    {
        mcp = GameObject.FindGameObjectWithTag("mcp").GetComponent<MasterCheckPoint>();
        transform.position = mcp.LastCheckPointPos;
    }

}
