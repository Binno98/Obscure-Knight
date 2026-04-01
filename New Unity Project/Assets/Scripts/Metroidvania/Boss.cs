using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss : MonoBehaviour
{
    [Header("Enemy details")]
    public int health;
    public float speed;
    public bool flip;
    public GameObject footstep;
    private bool isTriggerActivated = false;

    public GameObject player;
    PlayerHealth healthOfPlayer;

    private Animator myAnimator;
    private Transform target;

    public bool isDead = false;

    private Collider2D enemyCollider;
    private Rigidbody2D rb2d; // Riferimento al componente Rigidbody2D

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        healthOfPlayer = player.GetComponent<PlayerHealth>();
        footstep.SetActive(false);

        myAnimator = GetComponent<Animator>();
        target = GameObject.FindGameObjectWithTag("Player").transform;
        enemyCollider = GetComponent<Collider2D>();
        rb2d = GetComponent<Rigidbody2D>(); // Ottieni il componente Rigidbody2D
    }

    private void Update()
    {
        float healthPlayer = healthOfPlayer.health;

        if (healthPlayer <= 0)
        {
            myAnimator.SetBool("walk", false);
        }

        if (healthPlayer > 0)
        {
            if (isDead)
                return;
            else
            {
                if (PauseMenu.isPaused == false && isTriggerActivated)
                {
                    Moovment(healthPlayer);
                }

            }

            if (health <= 0)
            {
                Die();
            }
        }
    }

    private void Moovment(float playerHealth)
    {
        if (isDead)
            return;


        Vector3 scale = transform.localScale;

        if (player.transform.position.x > transform.position.x)
        {
            scale.x = Mathf.Abs(scale.x) * (flip ? -1 : 1);
        }
        else
        {
            scale.x = Mathf.Abs(scale.x) * -1 * (flip ? -1 : 1);
        }


        transform.localScale = scale;

        // Si ferma
        if (playerHealth == 0)
        {
            myAnimator.SetBool("walk", false);
            transform.position = this.transform.position;
            footstep.SetActive(false);
        }
        else
        {
            // Si avvicina
            myAnimator.SetBool("walk", true);
            transform.position = Vector2.MoveTowards(transform.position, target.position, speed * Time.deltaTime);
            footstep.SetActive(true);
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead)
            return;

        myAnimator.SetTrigger("damage");
        health -= damage;
    }

    private void Die()
    {
        Debug.Log("Dead");
        isDead = true; //vediamo se modifica bene
        myAnimator.SetTrigger("dead");

        // Disabilita la fisica del collider, rendendolo intangibile
        enemyCollider.isTrigger = true;

        // Disattiva la gravità
        rb2d.gravityScale = 0f;
    }


    private void OnTriggerEnter2D(Collider2D other)
    {
        // Verifica se l'oggetto entrato nel trigger ha il tag "Player"
        if (other.CompareTag("Player"))
        {
            Debug.Log("Il giocatore è entrato nel collider con trigger!");

            // Imposta il valore booleano su true quando il trigger viene attivato
            isTriggerActivated = true;

            // Puoi eseguire altre azioni o chiamare funzioni qui in risposta all'entrata del giocatore nel trigger.
        }
    }

    // Metodo per ottenere lo stato di attivazione del trigger
    public bool IsTriggerActivated()
    {
        return isTriggerActivated;
    }

}