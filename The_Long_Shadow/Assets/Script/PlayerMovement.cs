using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using JetBrains.Annotations;

public class SpriteAnimator : MonoBehaviour
{
    public CharacterController2D controller;
    public Animator animator;
    public Rigidbody2D rb;
    public float runspeed = 40f;

    [Header("Double Jump")]
    public int maxJumps = 2;
    public float doubleJumpForce = 7f;
    private int jumpsRemaining;

    //avoid landing misdetect
    private float landCooldown = 0f;

    float horizontalMove = 0f;
    bool jump = false;
    bool crouch = false;

    void Start()
    {
        jumpsRemaining = maxJumps;
    }

    // Update is called once per frame
    void Update()
    {
        if (landCooldown > 0f)
        {
            landCooldown -= Time.deltaTime;
        }

        horizontalMove = Input.GetAxisRaw("Horizontal") * runspeed;
        bool isWalking = Mathf.Abs(horizontalMove) > 0.01f && !animator.GetBool("IsJumping");
        animator.SetBool("IsWalking", isWalking);

        if (landCooldown <= 0f && rb.linearVelocity.y < -4f && !animator.GetBool("IsJumping"))
        {
            animator.SetBool("IsJumping", true);
            if (jumpsRemaining == maxJumps)
            {
                jumpsRemaining--;
            }
        }

        if (Input.GetButtonDown("Jump"))
        {
            if (jumpsRemaining == maxJumps)
            {
                jump = true;
                jumpsRemaining--;
                landCooldown = 0.1f;
                animator.SetBool("IsJumping", true);
            }
            else if (jumpsRemaining > 0)
            {
                jumpsRemaining--;
                animator.SetBool("IsJumping", true);
                //rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, doubleJumpForce);

                //-1 means any layer
                //0f means start form begining of the animation
                //--> normalizedTime (start 0f -> half 0.5f -> end 1f)
                //force the jump animation to play from the beginning when double jumping
                animator.Play("Jump P1 (Start)", -1, 0f);
            }

        }
        if (Input.GetButtonDown("Crouch"))
        {
            crouch = true;
            Debug.Log("有偵測到蹲下按鍵！");
        }
        else if (Input.GetButtonUp("Crouch"))
        {
            crouch = false;
        }
        animator.SetFloat("yVelocity", rb.linearVelocity.y);
    }

    public void OnLanding()
    {
        if (landCooldown > 0f) return;

        animator.SetBool("IsJumping", false);
        jumpsRemaining = maxJumps;
        landCooldown = 0.1f;
    }
     public void OnCrouching(bool isCrouching)
     {
         animator.SetBool("IsCrouching", isCrouching);
     }
    

    void FixedUpdate()
    {
        controller.Move(horizontalMove * Time.fixedDeltaTime, crouch, jump);
        jump = false;
    }
}
