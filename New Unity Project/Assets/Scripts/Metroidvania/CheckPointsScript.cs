using UnityEngine;

public class CheckPointsScript : MonoBehaviour
{
    private MasterCheckPoint mcp;

    void Start()
    {
        mcp = GameObject.FindGameObjectWithTag("mcp").GetComponent<MasterCheckPoint>();
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            mcp.LastCheckPointPos = transform.position;
        }
    }
}
