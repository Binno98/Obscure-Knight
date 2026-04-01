using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(Rigidbody2D))]

public class PlayerMovement : MonoBehaviour
{
    [Header("Components")]
    private Rigidbody2D rb2D;
    private Animator myAnimator;
    private bool facingRight=true;
    public int runLevel=1;
    PlayerHealth playerHealth;

    [Header("Run Details")]
    public float speed;
    public float walkSpeed;
    public float runSpeed;
    public float horizontalMovement;

    private void Start()
    {
        rb2D = GetComponent<Rigidbody2D>();
        myAnimator = GetComponent<Animator>();
        playerHealth = GetComponent<PlayerHealth>();
    }

    private void Update()
    {        
        float health = playerHealth.health;
        if (health > 0)
        {

        horizontalMovement = Input.GetAxisRaw("Horizontal");
        myAnimator.SetFloat("move", Mathf.Abs(horizontalMovement));


        if (Input.GetKeyDown(KeyCode.LeftShift)&&runLevel == 1)
        {
            speed = runSpeed;
            runLevel = 2;
        }

        else if(Input.GetKeyUp(KeyCode.LeftShift) && runLevel == 2)
        {
            speed = walkSpeed;
            runLevel = 1;
        }

        myAnimator.SetFloat("speed", speed);


            rb2D.velocity = new Vector2(horizontalMovement * speed, rb2D.velocity.y);
            Flip(horizontalMovement);
        }


        
    }


    private void Flip(float horizontal)
    {
        if (horizontal<0 && facingRight  || horizontal>0 && !facingRight)
        {
            facingRight = !facingRight;

            Vector3 theScale = transform.localScale;
            theScale.x *= -1;
            transform.localScale = theScale;
        }
    }
}


