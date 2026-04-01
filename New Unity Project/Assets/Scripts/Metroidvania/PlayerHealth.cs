using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int health;
    private Animator myAnimator;
    private Rigidbody2D rb2d;
    public HealthBar healthBar;
    private Timer timer;
    private EnemyController enemyController;

    private void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        myAnimator = GetComponent<Animator>();
        health = maxHealth;
        healthBar.SetMaxHealth(maxHealth);
        timer = GameObject.Find("Canvas game").GetComponent<Timer>();
        enemyController = GameObject.Find("EnemyController").GetComponent<EnemyController>();
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
        healthBar.SetHealth(health);

        if (health <= 0)
        {
            Dead();
        }
    }

    public void Cure(int cure)
    {
        if (cure == 100)
        {
            health = maxHealth;
        }
        else
        {
            health += cure;
        }

        healthBar.SetHealth(health);
    }

    public void Dead()
    {
        rb2d.bodyType = RigidbodyType2D.Static;
        myAnimator.SetTrigger("dead");
    }

    private void LevelReset()
    {
        timer.SaveTime();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        timer.Death();
        enemyController.AfterDeath();
    }


}