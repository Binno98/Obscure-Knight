using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class PlayerMovement2BackUp : MonoBehaviour
{

    private Rigidbody2D rb2D;
    private Animator myAnimator;
    private bool facingRight = true;
    PlayerHealth playerHealth;
    private float horizontalMovement;
    public int runLevel = 1;
    private float speed = 0;

    [Header("Run Details")]
    public float walkSpeed;
    public float runSpeed;

    void Start()
    {
        rb2D = GetComponent<Rigidbody2D>();
        myAnimator = GetComponent<Animator>();
        playerHealth = GetComponent<PlayerHealth>();
    }

    void Update()
    {
        float health = playerHealth.health;
        if (speed == 0)
        {
            speed = walkSpeed;
            myAnimator.SetInteger("speedLevel", 1);

        }

        if (health > 0 && PauseMenu.isPaused == false)
        {
            horizontalMovement = Input.GetAxisRaw("Horizontal");
            myAnimator.SetFloat("move", Mathf.Abs(horizontalMovement));

            if (Input.GetKeyDown(KeyCode.LeftShift) && runLevel == 1)
            {
                speed = runSpeed;
                runLevel = 2;
                myAnimator.SetInteger("speedLevel", 2);
            }

            else if (Input.GetKeyUp(KeyCode.LeftShift) && runLevel == 2)
            {
                speed = walkSpeed;
                runLevel = 1;
                myAnimator.SetInteger("speedLevel", 1);
            }

            rb2D.velocity = new Vector2(horizontalMovement * speed, rb2D.velocity.y);
            Flip(horizontalMovement);
        }
    }

    private void Flip(float horizontal)
    {
        if (horizontal < 0 && facingRight || horizontal > 0 && !facingRight)
        {
            facingRight = !facingRight;

            Vector3 theScale = transform.localScale;
            theScale.x *= -1;
            transform.localScale = theScale;
        }
    }
}

