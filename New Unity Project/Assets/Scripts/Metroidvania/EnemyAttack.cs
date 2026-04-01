using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    public int damage = 10; 
    public float attackRange = 2f; 
    public float attackCooldown = 2f; 
    public float delay;

    PlayerHealth healthOfPlayer;
    Enemy enemyDead;
    private Animator myAnimator;
    private Transform target;
    public GameObject shield;
    private GameObject enemyType;

    AudioManager audioManager;

    private void Start()
    {
        myAnimator = GetComponent<Animator>();
        target = GameObject.FindWithTag("Player").transform; 
        audioManager = GameObject.FindGameObjectWithTag("audio").GetComponent<AudioManager>();
        healthOfPlayer = target.GetComponent<PlayerHealth>();
        enemyDead = GetComponent<Enemy>();
        enemyType = this.gameObject;
        InvokeRepeating("DelayedAttack", delay, attackCooldown);
    }

    private void DelayedAttack()
    {
        float healthPlayer = healthOfPlayer.health;
        bool isDead = enemyDead.isDead;

        if (isDead == false)
        {
            if (healthPlayer > 0)
            {
                float distanceToTarget = Vector3.Distance(transform.position, target.position);

                if (distanceToTarget <= attackRange)
                {
                    Attack();
                }
            }
        }
    }

    private void Attack()
    {


        myAnimator.SetTrigger("Attack");

        if (enemyType.tag == "slime")
        {
            audioManager.PlaySfx(audioManager.slimeAttack);
        }
        else 
        {
           audioManager.PlaySfx(audioManager.attackBigSwordSkeleton);
        }


        PlayerHealth playerHealth = target.GetComponent<PlayerHealth>();
        if (playerHealth != null && shield.activeSelf == false)
        {
            playerHealth.TakeDamage(damage);
        }


    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
