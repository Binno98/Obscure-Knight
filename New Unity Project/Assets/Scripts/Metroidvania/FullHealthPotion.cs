using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FullHealthPotion : MonoBehaviour
{
    public GameObject pickupEffect;
    AudioManager audioManager;

    private void Start()
    {
        audioManager = GameObject.FindGameObjectWithTag("audio").GetComponent<AudioManager>();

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
            audioManager.PlaySfx(audioManager.potionSound);
            Instantiate(pickupEffect, transform.position, transform.rotation);
            stats.Cure(100);
            Destroy(gameObject);
        }
    }
}
