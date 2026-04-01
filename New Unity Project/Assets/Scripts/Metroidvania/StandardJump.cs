using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]

public class StandardJump : MonoBehaviour
{
    public float jumpForce = 5f;          
    public Transform groundCheck;       
    public LayerMask groundLayer;         
    public Animator animator;    
    public string jumpTrigger = "Jump";   
    private Rigidbody2D rb;
    private bool isGrounded;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayer);

        if (isGrounded && Input.GetButtonDown("Jump"))
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);

            animator.SetTrigger(jumpTrigger);
        }
    }
}




