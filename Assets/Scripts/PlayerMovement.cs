using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    public static Dictionary<string, Vector3> pos = new();

    [Header("Player Objects")]
    public Rigidbody2D rb;
    public SpriteRenderer spriteRenderer;

    [Header("Movement Settings")]
    public float moveSpeed;
    public float jumpForce;
    public float jumpDamp;
    public float moveInput; // Debug info for movement
    public float gravityForce; // Gravity Value
    public LayerMask interactionLayer;

    [Header("Boolean Settings")] // really just debug info for the boolean statements
    public bool isGrounded;
    public bool isTouchingWall;

    [Header("Walljump Settings")]
    public float wallJumpForce; // The force applied to the player when wall jumping
    public float wallJumpTime;
    public float wallJTStatic; // How far the player moves until they regain movement
    public Collider2D lastJumpWall;
    public Collider2D currentWall; // Gets current wall

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        Scene scene = SceneManager.GetActiveScene();
        if (pos.TryGetValue(scene.name, out Vector3 position))
        {
            transform.position = position;
        }
    }

    private void OnDestroy()
    {
        Scene scene = SceneManager.GetActiveScene();
        pos[scene.name] = transform.position;
    }

    private void Update()
    {
        if (wallJumpTime >= 0) wallJumpTime -= Time.deltaTime;

        if (GetComponent<Rigidbody2D>().linearVelocity.magnitude > 0.1f) GetComponent<Animator>().SetBool("isIdle", false);

        //if (/*(!isGrounded && isTouchingWall) ||*/ !(isGrounded && isTouchingWall)) rb.linearVelocityY = -gravityForce;
        else GetComponent<Animator>().SetBool("isIdle", true);

    }

    public void OnMove(InputAction.CallbackContext ctx) // Move Method
    {
        moveInput = ctx.ReadValue<Vector2>().x; // Get the current direction the player is moving, Ex: Pressing Left would return -1, while pressing right would return 1

        if (moveInput > 0) // Flip Sprite if facing a certain direction
            spriteRenderer.flipX = false;
        else if (moveInput < 0)
            spriteRenderer.flipX = true;
    }

    public void OnJump(InputAction.CallbackContext ctx)
    {
        if (ctx.performed) // If player holds down the jump button do full power jump
        {
            if (isGrounded) 
            {
                rb.linearVelocity = new Vector2(rb.linearVelocityY, jumpForce);
                isGrounded = false;
            }
            else if (isTouchingWall)
                WallJump(true);
        }
        else if (ctx.canceled) // If player taps the jump button do a dampened jump
        {
            if (isGrounded)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocityY, jumpForce * jumpDamp);
                isGrounded = false;
            }
            else if (isTouchingWall)
                WallJump(false);
        }
    }

    public void OnInteract(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed)
            return;

        var hit = Physics2D.OverlapBox(transform.position, transform.localScale * .5f, 0, interactionLayer);
        if (hit && hit.TryGetComponent(out Interactable I))
        {
            I.interact();
        }
    }   
    private void WallJump(Boolean can)
    {
        float x = Mathf.Sign(currentWall.transform.position.x - transform.position.x);

        if (!can) rb.linearVelocity = new(-x * wallJumpForce , jumpForce);
        else if (can) rb.linearVelocity = new(-x * wallJumpForce * jumpDamp, jumpForce * jumpDamp);
        isTouchingWall = false;
        currentWall = null;

        wallJumpTime = wallJTStatic;
    }

    private void FixedUpdate() // Movement
    {
        if (isGrounded) //if grounded disable walljump settings
        {
            isTouchingWall = false;
            currentWall = null;
            wallJumpTime = 0;
        }

        if (wallJumpTime <= 0)
        {
            rb.linearVelocityX = moveInput * moveSpeed;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
        if (collision.gameObject.CompareTag("Wall"))
        {
            isTouchingWall = true;
            currentWall = collision.collider;
        }
    }
}
