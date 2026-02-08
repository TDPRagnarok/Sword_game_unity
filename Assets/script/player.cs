    using System;
using UnityEngine;

public class script : MonoBehaviour
{
    private float xinput;
    private Rigidbody2D rb;
    private Animator anim;

    
    [Header("Attack details")]
    [SerializeField] private float AttackRadius;
    [SerializeField] private Transform AttackPoint;
    [SerializeField] private LayerMask WhatIsEnemy;

    private float movespeed = 8f;
    private float jumpforce = 12f;
    private bool isGrounded ;   
    private bool facingRight = true;
    private bool canMove = true; 
    private bool canJump = false;


    [SerializeField] private float groundCheckDistance;
    [SerializeField] private LayerMask groundLayer;
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponentInChildren<Animator>();
    }


    void Update()
    {
        HandleCollision();
        HandleInput();
        HandleMovement();
        HandleAnimations();
        HandleFlip();
    }

    public void DamageEnemies()
    {
        Collider2D[] enemyColiders= Physics2D.OverlapCircleAll(AttackPoint.position, AttackRadius, WhatIsEnemy);
        foreach(Collider2D enemy in enemyColiders)
        {
            enemy.GetComponent<Enemy>().TakeDamage();
        }
    }
    private void HandleInput()
    {
        xinput = Input.GetAxisRaw("Horizontal");

        if (Input.GetKeyDown (KeyCode.Space))
        {
            TryToJump();
        }
        if(Input.GetKeyDown (KeyCode.Mouse0))
        {
            TryToAttack();
        }
    }
    private void TryToJump()
    {
        if(isGrounded && canJump)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpforce);
    }


    private void TryToAttack()
    {
        if(isGrounded)
        {    
            anim.SetTrigger("attack");
        }
    }


    private void HandleCollision()
    {
        isGrounded = Physics2D.Raycast(transform.position, new Vector2(0,-1), groundCheckDistance, groundLayer);
    }

    private void HandleFlip()
    {
        if (rb.linearVelocityX > 0 && facingRight == false)
        {
            Flip();
        }
        else if (rb.linearVelocityX < 0 && facingRight == true)
        {
            Flip();
        }
    }

    private void HandleAnimations()
    {
 
        anim.SetFloat("xvelocity",rb.linearVelocityX);
        anim.SetBool("isGrounded", isGrounded);
        anim.SetFloat(("yVelocity"), rb.linearVelocityY);
    }


    private void HandleMovement()
    {
        if(canMove)
            rb.linearVelocity = new Vector2(xinput * movespeed, rb.linearVelocity.y);
        else
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
    }

    private void Flip()
    {
        transform.Rotate(0f, 180f, 0f);
        facingRight = !facingRight;
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawLine(transform.position, transform.position + new Vector3(0,-groundCheckDistance));
        Gizmos.DrawWireSphere(AttackPoint.position, AttackRadius);
    }

    public void EnableMovementAndJump(bool enable)
    {
        canMove = enable;
        canJump = enable;
    }

}
