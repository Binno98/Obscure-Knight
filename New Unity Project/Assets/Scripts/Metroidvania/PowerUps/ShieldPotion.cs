using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShieldPotion : MonoBehaviour
{
    public GameObject pickupEffect;
    public GameObject shieldSprite;
    public GameObject slider;

    AudioManager audioManager;
    PotionsManager potionsManager;
    PowerUpBar powerUpBar;
    PlayerHealth playerHealth;

    private float time;
    private bool countDowndStarted=false;

    private void Start()
    {
        audioManager = GameObject.FindGameObjectWithTag("audio").GetComponent<AudioManager>();
        potionsManager = GameObject.Find("Potions").GetComponent<PotionsManager>();
        playerHealth = GameObject.Find("Player").GetComponent<PlayerHealth>();
        powerUpBar = slider.GetComponent<PowerUpBar>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
           StartCoroutine (PickUp(other));
           powerUpBar.SetMaxValue(potionsManager.ShieldPotionDuration);
           countDowndStarted = true;
        }
    }

    private void Update()
    {

        if (countDowndStarted)
        {
            time += Time.deltaTime;
            int timeConverted = (int)time;
            powerUpBar.SetValue(potionsManager.ShieldPotionDuration-timeConverted);
        }

    }

    IEnumerator PickUp(Collider2D player)
    {

        Instantiate(pickupEffect, transform.position, transform.rotation);
        audioManager.PlaySfx(audioManager.potionSound);

        shieldSprite.SetActive(true);
        slider.SetActive(true);

        GetComponent<SpriteRenderer>().enabled = false;
        GetComponent<Collider2D>().enabled = false;

        yield return new WaitForSeconds(potionsManager.ShieldPotionDuration);

        shieldSprite.SetActive(false);
        slider.SetActive(false);

        Destroy(gameObject);

    }


}

