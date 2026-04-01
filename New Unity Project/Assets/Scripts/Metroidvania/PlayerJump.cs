using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(Rigidbody2D))]

public class PlayerJump:MonoBehaviour
{

    [Header("Components")]
    private Animator myAnimator;
    private Rigidbody2D rb;
    PlayerHealth playerHealth;


    [Header("Ground Details")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask whatIsGround;
    [SerializeField] private float radOCircle;
    public bool grounded;


    [Header("Jump Details")]
    public float jumpForce;
    public float jumpTime;
    private float jumpTimeCounter;
    private bool stoppedJumping;

    AudioManager audioManager;

    private void Awake()
    {
        audioManager = GameObject.FindGameObjectWithTag("audio").GetComponent<AudioManager>();
    }

    private void Start()
    {
        playerHealth = GetComponent<PlayerHealth>();
        rb = GetComponent<Rigidbody2D>();
        myAnimator = GetComponent<Animator>();
        jumpTimeCounter = jumpTime;
    }

    private void Update()
    {

        
        if (grounded && !UserInput.instance.IsJumping)
        {
            jumpTimeCounter = jumpTime;
        }

        float health = playerHealth.health;
        if (health>0 && !PauseMenu.isPaused)
        {

            grounded = Physics2D.OverlapCircle(groundCheck.position, radOCircle, whatIsGround);
            myAnimator.SetBool("grounded", grounded);


            if (UserInput.instance.JumpPressed && grounded)
            {
                audioManager.PlaySfx(audioManager.jump);
                rb.velocity = new Vector2(rb.velocity.x, jumpForce);
                myAnimator.SetTrigger("jump");
                stoppedJumping = false;
            }


            if (UserInput.instance.IsJumping && !stoppedJumping && (jumpTimeCounter>0))
            {
                rb.velocity = new Vector2(rb.velocity.x, jumpForce);
                jumpTimeCounter -= Time.deltaTime;
                myAnimator.SetTrigger("jump");
            }

            if (!UserInput.instance.IsJumping && !grounded)
            {
                jumpTimeCounter = 0;
                stoppedJumping = true;
            }
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawSphere(groundCheck.position, radOCircle); ;
    }

}

