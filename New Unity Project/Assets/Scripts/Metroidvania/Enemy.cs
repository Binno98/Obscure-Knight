using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Enemy details")]
    public int health;
    public float speed;
    public float agroRange;
    public float retreatSpeed;
    public float stoppingDistance;
    public float retreatDistance;
    public bool flip;

    public GameObject player;
    PlayerHealth healthOfPlayer;

    private Animator myAnimator;
    private Transform target;

    public bool isDead = false;

    private Collider2D enemyCollider;
    private Rigidbody2D rb2d; 

    private GameObject enemy;
    private GameObject footSteps;

    GameObject enemyController;
    EnemyController enemyControllerScript;
    private void Start()
    {
        enemyController = GameObject.FindGameObjectWithTag("EnemyController");
        enemyControllerScript = enemyController.GetComponent<EnemyController>();

        player = GameObject.FindGameObjectWithTag("Player");
        healthOfPlayer = player.GetComponent<PlayerHealth>();

        enemy = this.gameObject;
        footSteps = enemy.transform.Find("EnemyFootSteps").gameObject;
        footSteps.SetActive(false);

        myAnimator = GetComponent<Animator>();
        target = GameObject.FindGameObjectWithTag("Player").transform;
        enemyCollider = GetComponent<Collider2D>();
        rb2d = GetComponent<Rigidbody2D>(); 

        Physics2D.IgnoreLayerCollision(7, 9);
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
                if (PauseMenu.isPaused == false)
                {
                    Moovment();
                }

            }

            if (health <= 0)
            {
                StartCoroutine(Die());
            }
        }
    }

    private void Moovment()
    {
        if (isDead)
            return;

        float playerDistance = Vector2.Distance(transform.position, target.position);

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


        if (playerDistance > stoppingDistance && playerDistance <= agroRange)
        {
            myAnimator.SetBool("walk", true);
            transform.position = Vector2.MoveTowards(transform.position, target.position, speed * Time.deltaTime);
            footSteps.SetActive(true);
        }
        else if (playerDistance < stoppingDistance || playerDistance > agroRange)
        {
            myAnimator.SetBool("walk", false);
            transform.position = this.transform.position;
            footSteps.SetActive(false);
        }
        else if (playerDistance < retreatDistance)
        {
            myAnimator.SetBool("walk", true);
            transform.position = Vector2.MoveTowards(transform.position, target.position, -retreatSpeed * Time.deltaTime);
            footSteps.SetActive(true);
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead)
            return;

        myAnimator.SetTrigger("damage");
        health -= damage;
    }

    IEnumerator Die()
    {
        enemyControllerScript.CountUpdate();
        isDead = true; 
        myAnimator.SetTrigger("dead");
        enemyCollider.isTrigger = true;

        rb2d.gravityScale = 0f;

        yield return new WaitForSeconds(2);

        Destroy(gameObject);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, agroRange);
    }

}
