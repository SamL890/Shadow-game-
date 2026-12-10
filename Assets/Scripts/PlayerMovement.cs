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
    public float playerHalfHeight;

    [Header("Movement Settings")]
    public float moveSpeed;
    public float jumpForce;
    public float jumpDamp; // the amount the jump is dampened when a lesser jump is performed
    public float moveInput; // Debug info for movement
    public float gravityForce; // Gravity Value
    public LayerMask interactionLayer;

    [Header("Walljump Settings")]
    public float wallJumpForce; // The force applied to the player when wall jumping
    public float wallJumpTime;
    public float wallJTStatic; // How far the player moves until they regain movement
    public Collider2D lastJumpWall;
    public Collider2D currentWall; // Gets current wall

    [Header("Debug")]
    public bool drawDebug;

    private void Start() => playerHalfHeight = spriteRenderer.bounds.extents.y;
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
        Debug.DrawRay(transform.position, Vector2.down * (playerHalfHeight + 0.1f), Color.green);
        Debug.DrawRay(transform.position, Vector2.left * (playerHalfHeight + 0.1f), Color.green);
        Debug.DrawRay(transform.position, Vector2.right * (playerHalfHeight + 0.1f), Color.green);

        if (wallJumpTime >= 0) wallJumpTime -= Time.deltaTime;

        if (GetComponent<Rigidbody2D>().linearVelocity.magnitude > 0.1f) GetComponent<Animator>().SetBool("isIdle", false);

        else GetComponent<Animator>().SetBool("isIdle", true);

    }

    public void OnMove(InputAction.CallbackContext ctx) // Move Method
    {
        moveInput = ctx.ReadValue<Vector2>().x; // Get the current direction the player is moving, Ex: Pressing Left would return -1, while pressing right would return 1

        if (moveInput > 0) spriteRenderer.flipX = false; // Sprite Flippr 
        else if (moveInput < 0) spriteRenderer.flipX = true;
    }

    public void OnJump(InputAction.CallbackContext ctx)
    {
        if (ctx.performed) // If player holds down the jump button do full power jump
        {
            if (groundCheck() || (groundCheck() && (wallCheckL() || wallCheckR())))
            {
                rb.linearVelocity = new Vector2(rb.linearVelocityY, jumpForce);
                currentWall = null;
                wallJumpTime = 0;
                Debug.Log("ground");
            }
            else if ((wallCheckL() || wallCheckR()) && !groundCheck())
            {
                Debug.Log("Wall");
                WallJump(false);
            }
        }
        /*else if (ctx.canceled) // If player taps the jump button do a dampened jump
        {
            if (groundCheck() || (groundCheck() && (wallCheckL() || wallCheckR())))
            {
                rb.linearVelocity = new Vector2(rb.linearVelocityY, jumpForce * jumpDamp);
                currentWall = null;
                wallJumpTime = 0;
                Debug.Log("ground1");
            }
            else if ((wallCheckL() || wallCheckR()) && !groundCheck())
            {
                Debug.Log("Wall1");
                WallJump(true);
            }
        }*/
    }
    private void WallJump(Boolean can)
    {
        if (!can) rb.linearVelocity = new(-(moveInput -1) * wallJumpForce, jumpForce);
        else if (can) rb.linearVelocity = new(-(moveInput -1) * wallJumpForce, jumpForce * jumpDamp);

        wallJumpTime = wallJTStatic;
    }

    private void FixedUpdate() // Movement
    {
        if (wallJumpTime <= 0) rb.linearVelocityX = moveInput * moveSpeed;
    }

    private bool groundCheck() => Physics2D.Raycast(transform.position, Vector2.down, playerHalfHeight + 0.1f, LayerMask.GetMask("Ground")); 
    private bool wallCheckL() => Physics2D.Raycast(transform.position, Vector2.left, playerHalfHeight + 0.1f, LayerMask.GetMask("Wall")); // Left Wall Check
    private bool wallCheckR() => Physics2D.Raycast(transform.position, Vector2.right, playerHalfHeight + 0.1f, LayerMask.GetMask("Wall")); // Right Wall Check

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Wall")) currentWall = collision.collider;
    }
}
