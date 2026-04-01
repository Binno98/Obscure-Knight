using UnityEngine;

[RequireComponent(typeof(Animator))]

public class PlayerAttack : MonoBehaviour
{
    [Header("Attack details")]
    public float startTimeBtAttack;
    public int damage;
    public Transform attackPos;
    public float attackRange;
    public LayerMask whatIsEnemyes;
    public GameObject AttackBuffSprite;

    AudioManager audioManager;

    PlayerHealth playerHealth;

    public float timeBtwattack;
    PlayerMovement2 read;
    private Animator myAnimator;

    PotionsManager Potions;

    private void Awake()
    {
        Potions = GameObject.Find("Potions").GetComponent<PotionsManager>();
        audioManager = GameObject.FindGameObjectWithTag("audio").GetComponent<AudioManager>();
    }
    private void Start()
    {
        myAnimator = GetComponent<Animator>();
        read = gameObject.GetComponent<PlayerMovement2>();
        playerHealth = GetComponent<PlayerHealth>();
    }

    private void Update()
    {
        int AttackBoost = Potions.AttackBoost;
        float health = playerHealth.health;



        if (health > 0 && PauseMenu.isPaused == false)
        {
            if (timeBtwattack <= 0)
            {
                if (UserInput.instance.AttackInput && read.runLevel == 1)
                {

                    myAnimator.SetTrigger("attack");
                    audioManager.PlaySfx(audioManager.attackPlayer);

                    Collider2D[] enemiesToDamage = Physics2D.OverlapCircleAll(attackPos.position, attackRange, whatIsEnemyes);

                    for (int i = 0; i < enemiesToDamage.Length; i++)
                    {

                        if (AttackBuffSprite.activeSelf == true)
                        {
                            enemiesToDamage[i].GetComponent<Enemy>().TakeDamage(damage + AttackBoost);
                        }
                        else
                        {
                            enemiesToDamage[i].GetComponent<Enemy>().TakeDamage(damage);
                        }
                    }
                    timeBtwattack = startTimeBtAttack;
                }

            }
            else
            {
                timeBtwattack -= Time.deltaTime;
            }
        }


    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPos.position, attackRange);
    }


}
