using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorsTrigger : MonoBehaviour
{
    public GameObject doors;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            AutomaticDoorClosing();
        }
    }

    void AutomaticDoorClosing()
    {
        doors.SetActive(true);
    }
    
}
