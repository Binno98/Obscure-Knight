using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthPotion : MonoBehaviour
{
    public GameObject pickupEffect;
    public int healthlPoints;
    AudioManager audioManager;
    PotionsManager potionsManager;

    private void Start()
    {
        audioManager = GameObject.FindGameObjectWithTag("audio").GetComponent<AudioManager>();
        potionsManager = GameObject.Find("Potions").GetComponent<PotionsManager>();

    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PickUp(other);
        }
    }

    void PickUp(Collider2D player)
    {   
        PlayerHealth stats = player.GetComponent<PlayerHealth>();

        if (stats.health < 100)
        {
            Instantiate(pickupEffect, transform.position, transform.rotation);
            audioManager.PlaySfx(audioManager.potionSound);

            if (stats.health > 80)
            {
                stats.Cure(100);
            }
            else
            {
               stats.Cure(potionsManager.HealhPoints);
            }

            Destroy(gameObject);
        }
    }
}
